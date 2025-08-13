using CapaDatosEquifax360;
using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosCommons;
using CapaModelo;
using Newtonsoft.Json;
using RestSharp;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Web;

/// <summary>
/// Descripción breve de RecursosSolicitudTC
/// </summary>
public class RecursosNotificacionSeguroDesgravamen : RecursosBaseService
{
    public RecursosNotificacionSeguroDesgravamen() : base() { }

    string sEtiqueta, sMensajeError;

    RecursosSolicitudTC recursos = new RecursosSolicitudTC();
    private object datosConexionBD;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public void notificarConstanciaSeguroDesgravamen(string codigoSocio, string canal, string dispositivo, out string sEtiqueta, out string sMensajeError)
    {
        log.Info("Proceso para notificar seguro de desgramavane SOCIO: " + codigoSocio);
        sEtiqueta = "";
        sMensajeError = "";
        RespConsentimiento respConsentimiento = recursos.ConsultaSeguroDesgravamen(codigoSocio);

        if (respConsentimiento.registro == "S")
        {
            string instructivo = ConsumeWSInstructivo(out sEtiqueta, out sMensajeError);

            ReponseDocSeguro reponseDoc = JsonConvert.DeserializeObject<ReponseDocSeguro>(instructivo);

            if (sEtiqueta == "OK")
            {
                // Obtener la informacion del socio
                RecursosSocios recursosSocios = new RecursosSocios();
                Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);

                if (socio == null)
                {
                    log.Error("No se encuentra informacion de socio en notificacion seguro desgravamen : " + codigoSocio);
                    sMensajeError = "No se encuentra informacion del socio";
                    sEtiqueta = "ERROR";
                    return;
                }


                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ContratoGenerico.html";
                if (Directory.Exists(dir))
                {
                    // Logica para noificar
                    //Transformar el PDF
                    FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string contratoLeyDatos = stream.ReadToEnd();
                    contratoLeyDatos = contratoLeyDatos.Replace("&CONTRATO&", respConsentimiento.contato);

                    fileStream.Close();

                    // Combertir de HTML a PDF
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    htmlToPdf.Options.DisplayHeader = true;
                    htmlToPdf.Header.DisplayOnFirstPage = true;
                    htmlToPdf.Header.DisplayOnOddPages = true;
                    htmlToPdf.Header.DisplayOnEvenPages = true;
                    htmlToPdf.Header.Height = 75;

                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 50;

                    PdfHtmlSection headerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/headerdocumentotc.png");
                    headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Header.Add(headerHtml);

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);

                    SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(contratoLeyDatos);
                    byte[] fileContents = null;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        doc.Save(memoryStream);
                        fileContents = memoryStream.ToArray();
                        doc.Close();
                    }

                    // Datos para envio de correo electronico
                    string sAsunto, sEmail, sCuerpo;
                    var datosConexionBD = DatosConexionBD;
                    var ps1 = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsDatosEmail = ps1.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=15", out sError);
                    if (sError.Length == 0)
                    {
                        if (dsDatosEmail.Tables[0].Rows.Count == 0)
                        {
                            sEtiqueta = "ERROR";
                            sMensajeError = "Ha ocurrido un inconveniente al envair correo.";
                            log.Error("Ha ocurrido un inconveniente obtener plantilla correo LEY PROTECCION DATOS DE SOCIO : " + codigoSocio);
                            return;
                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR";
                        log.Error("Ha ocurrido un inconveniente obtener plantilla correo LEY PROTECCION DATOS DE SOCIO : " + sError + " " + codigoSocio);
                        sMensajeError = sError;
                        return;
                    }

                    // datos canal
                    string sCanal = "CREA VIRTUAL";
                    string sDispositivo = " la máquina <b>" + dispositivo + "/<b>";

                    if (canal == "1") {
                        sCanal = "CREA MOVIL";
                        sDispositivo = " el móvil <b>" + dispositivo + "/<b>";
                    }

                    if (canal == "6")
                    {
                        sCanal = "PÁGINA WEB";
                        sDispositivo = " <b>" + dispositivo + "/<b>";
                    }

                    // Nombres
                    string nomSocio = socio.Apellidos + " " + socio.Nombres;

                    // fecha hora
                    string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");

                    // Envio de correo

                    sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
                    sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("NOMBRESAPELLIDOS", nomSocio);
                    sCuerpo = sCuerpo.Replace("sCanal", sCanal);
                    sCuerpo = sCuerpo.Replace("sDispositivo", sDispositivo);
                    sCuerpo = sCuerpo.Replace("fechahora", fechahora);

                    string base64String = Convert.ToBase64String(fileContents, 0, fileContents.Length);
                    var notificacionApp = new NotificacionEmailContrato();

                    EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec," + socio.Email,
                                        dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                        dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), sAsunto,
                                        sCuerpo, base64String, reponseDoc.data.PDF_BASE64, out sMensajeError);
                    
                    if (sError.Length == 0)
                    {
                        if (dsDatosEmail.Tables[0].Rows.Count == 0)
                        {
                            sEtiqueta = "ERROR";
                            sMensajeError = "Ha ocurrido un inconveniente al envair correo.";
                            log.Error("Ha ocurrido un inconveniente obtener plantilla correo SEGURO DESGRAVAMEN : " + codigoSocio);
                            return;
                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR";
                        log.Error("Ha ocurrido un inconveniente obtener plantilla correo SEGURO DESGRAVAMEN : " + sError + " " + codigoSocio);
                        sMensajeError = sError;
                        return;
                    }

                }
                else
            {
                sEtiqueta = "ERROR";
                return;
            }

        }
        else
        {
            log.Error("No genera documento de constacia para seguro: Socio " + codigoSocio);
            sMensajeError = "No genera documento de constacia para seguro";
            sEtiqueta = "ERROR";
            return;
        } 

    }


}

    public string ConsumeWSInstructivo(out string sEtiqueta, out string sMensajeError)
    {

        sMensajeError = "";
        sEtiqueta = "OK";

        string sErrorMensaje;

        string respuesta = "";
        // Configuracion de ruta para instructivo
        string URL = "http://192.168.0.82:6060/pdfgeneration/generation";

        string requestJSON = "{\r\n    \"header\": {\r\n        \"NOMBRE_REPORTE\": \"SeguroDesgravameTC\",\r\n        \"NOMBRE_PDF\": \"reporteEquifaxTC\",\r\n        \"DIRECTORIO_REPORTE\": \"/home/marcaciones-relojes/reporte/modeloTC/\",\r\n        \"GUARDAR_PDF\": \"NO\",\r\n        \"DIRECTORIO_GUARDAR_PDF\": \"/home/marcaciones-relojes/reporte/modeloTC/\",\r\n        \"RETORNAR_BASE64\": \"SI\",\r\n        \"USAR_BASE\": \"NO\",\r\n        \"USAR_PDF\":\"SI\"\r\n    },\r\n    \"body\": {}\r\n}";

        try
        {
            //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var client = new RestClient(URL);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            //request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(usuario + ":" + password)));
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "*/*");
            request.AddParameter("application/json", "" + requestJSON + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            string sContenido = response.Content;

            if (response.ErrorException != null)
                sMensajeError = "Exception: " + response.ErrorException.ToString();

            sErrorMensaje = response.ErrorMessage;

            if (sErrorMensaje != null)
                sMensajeError = sMensajeError + " Mensaje: " + response.ErrorMessage;

            respuesta = sContenido;
            return respuesta;
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            log.Error("Exception: WS INSTRUCTIVO SEGURO DESGRAVAMEN TC | DES.ERROR: " + ex.Message + "|LÍNEA: " + linea + "\n\n");

            sEtiqueta = "Exception: CONSUMO INSTRUCTIVO SEGURO DESGRAVAMEN TC";
            sMensajeError = "Error al momento de realizar el consumo: " + ex.Message + " línea: " + linea;

            return respuesta;
        }
    }


    public void EnvioEmail(string sCorreoEnvia, string sRemitente, string sEmailDestino, string sSerCorreoSaliente, string sPuerto,
                                      string sSSL, string sWebMailPass, string sAsunto, string sEstructurasMensaje, string base64Consentimientopdf, string base64Instructivopdf,
                                      out string sMensajeError)
    {
        sMensajeError = "";
        try
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.From = new System.Net.Mail.MailAddress(sCorreoEnvia, sRemitente, Encoding.UTF8);

            char[] delimiterCharsD = { ',' };
            string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

            for (int i = 0; i < wordsDes.Length; i++)
            {
                mail.To.Add(wordsDes[i]);
            }

            //Configurando el cliente SMTP
            System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            client.Host = sSerCorreoSaliente;
            client.Port = Convert.ToInt16(sPuerto);
            client.EnableSsl = Convert.ToBoolean(sSSL);
            client.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = true;
            client.Credentials = new System.Net.NetworkCredential(sCorreoEnvia, sWebMailPass);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

            //Enviando correo
            mail.Subject = sAsunto;
            mail.IsBodyHtml = true;

            string IMG = sEstructurasMensaje;

            System.Net.Mail.AlternateView ImageEn = System.Net.Mail.AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Text.Html);

            mail.AlternateViews.Add(ImageEn);

            if (!string.IsNullOrEmpty(base64Consentimientopdf))
            {
                byte[] bytes = Convert.FromBase64String(base64Consentimientopdf);
                mail.Attachments.Add(new System.Net.Mail.Attachment(new MemoryStream(bytes), "Consentimiento.pdf", MediaTypeNames.Application.Octet));
            }

            if (!string.IsNullOrEmpty(base64Instructivopdf))
            {
                byte[] bytes = Convert.FromBase64String(base64Instructivopdf);
                mail.Attachments.Add(new System.Net.Mail.Attachment(new MemoryStream(bytes), "Instructivo.pdf", MediaTypeNames.Application.Octet));
            }

            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object s, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };

            client.Send(mail);
        }
        catch (Exception e)
        {
            log.Error("REGISTRO CONTRATO APP WEB: ENVIO DE CORREO Error: Ocurrio un error al intentar enviar correo. " + e.Message);
            sMensajeError = "Ocurrio un error al intentar enviar correo.";
        }
    }

}
