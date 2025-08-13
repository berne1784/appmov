using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Web.UI.WebControls;
using System.Data;
using System.Windows;
using System.IO;
using SmartXLS;
using System.Net;
using System.Web;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Net.Mime;

namespace CapaDeValidacion
{
    public class clsValidacion
    {
        public string ValidaFecha(string sNumFecha, string sFechaIni, string sFechaFinal, out string sMensajeError)
        {
            DateTime date;
            sMensajeError = "";

            if (sNumFecha == "1")
            {
                if (sFechaIni.Length != 0)
                {
                    if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "La fecha ingresada no tiene el formato correcto...(dd/MM/yyyy)";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar la Fecha...";
                }
            }
            else
            {
                if (sFechaIni.Length != 0 && sFechaFinal.Length != 0)
                {
                    if (Convert.ToDateTime(sFechaIni) <= Convert.ToDateTime(sFechaFinal))
                    {
                        if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(sFechaFinal, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date))
                        {
                            sMensajeError = "Una de las fecha no tiene el formato correcto...(dd/MM/yyyy)";
                        }
                    }
                    else
                    {
                        sMensajeError = "La fecha inicial no puede ser mayor a la fecha final...";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar las Fechas...";
                }
            }
            return sMensajeError;
        }

        public string ValidaCedulaRUC(string CedulaRUC, objGeneral objGen, out string sMensajeError)
        {
            string spverr, sError;
            sMensajeError = "";

            if (CedulaRUC == "9999999999999")
            {
                return sMensajeError = "";
            }

            if (CedulaRUC.Length != 0)
            {
                if (CedulaRUC.Trim().Length <= 10)
                {
                    try
                    {
                        bool b = (new clsProcedimientosValidacion(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);
                        if (spverr.Trim().Length != 0)
                        {
                            return sMensajeError = "MENSAJE BD : VALIDA CÉDULA <br>" + spverr;
                        }

                        if (sError.Length != 0)
                        {
                            return sMensajeError = "ERROR : VALIDA CÉDULA <br>" + sError;
                        }
                    }
                    catch (Exception ex)
                    {
                        return sMensajeError = "Exception : VALIDA IDENTIFICACIÓN CEDULA <br>" + ex;
                    }
                }
                else
                {
                    try
                    {
                        //VALIDA RUC
                        bool b = (new clsProcedimientosValidacion(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);

                        if (spverr.Trim().Length != 0)
                        {
                            return sMensajeError = "MENSAJE BD : VALIDA RUC <br>" + spverr;
                        }

                        if (sError.Length != 0)
                        {
                            return sMensajeError = "ERROR : VALIDA RUC <br>" + sError;
                        }
                    }
                    catch (Exception ex)
                    {
                        return sMensajeError = "Exception : VALIDA IDENTIFICACIÓN RUC<br>" + ex;
                    }
                }
            }
            else
            {
                return sMensajeError = "Tiene que ingresar le Número de la Cédula...";
            }
            return sMensajeError;
        }

        public string sValidaEmail(string email, out string sMensajeError)
        {
            sMensajeError = "";
            try
            {
                String expresion;
                expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
                if (Regex.IsMatch(email, expresion))
                {
                    if (Regex.Replace(email, expresion, String.Empty).Length != 0)
                    {
                        return sMensajeError = "El Correo ingresado es incorrecto...";
                    }
                }
                else
                {
                    return sMensajeError = "El Correo ingresado es incorrecto...";
                }

                return sMensajeError;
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

                return sMensajeError = "Ha ocurrido un error al momento de Validar el Email." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName;
            }
        }

        public void CargarArchivo(FileUpload FileUpLoad, string sFormatoArchivo, string ruta, out DataTable dt, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";
            dt = null;

            try
            {
                if (FileUpLoad.HasFile)
                {
                    string ext = FileUpLoad.PostedFile.FileName;
                    ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                    string[] formatos = new string[] { sFormatoArchivo };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "El archivo no tiene el formato correcto. El Formato requerido es " + "." + sFormatoArchivo;
                    }
                    else
                    { 
                        if (!Directory.Exists(ruta))
                            Directory.CreateDirectory(ruta);

                        string archivo = String.Format("{0}\\{1}", ruta, FileUpLoad.FileName);

                        FileUpLoad.SaveAs(archivo);

                        WorkBook m_book = new WorkBook();
                        m_book.readXLSX(archivo);

                        dt = m_book.ExportDataTable();

                        dt.Rows.RemoveAt(0);
                        for (int i = 0; i < dt.Columns.Count; i++)
                            dt.Columns[i].ColumnName = "C" + (i + 1).ToString();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "Tiene que seleccionar un archivo para realizar la carga";
                }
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

                sEtiqueta = "Exception : CARGAR ARCHIVO";
                sMensajeError = "Ha ocurrido un error al momento de cargar el archivo" + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }

        public void EnvioCorreoElectronico(string sCorreoEnvia,string sRemitente,string sEmailDestino,string sSerCorreoSaliente, string sPuerto,
                                           string sSSL, string sWebMailPass,string sAsunto, string sEstructurasMensaje, string sRutasArchivos, 
                                           out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(sCorreoEnvia, sRemitente, Encoding.UTF8);

                char[] delimiterCharsD = { ',' };
                string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

                for (int i = 0; i < wordsDes.Length; i++)
                {
                    mail.To.Add(wordsDes[i]);
                }

                //Configurando el cliente SMTP
                SmtpClient client = new SmtpClient();
                client.Host = sSerCorreoSaliente;
                client.Port = Convert.ToInt16(sPuerto);
                client.EnableSsl = Convert.ToBoolean(sSSL);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(sCorreoEnvia, sWebMailPass);
                MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

                //Enviando correo
                mail.Subject = sAsunto;
                mail.IsBodyHtml = true;

                string IMG = sEstructurasMensaje;

                AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);
                AlternateView ImagePiePag = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);

                mail.AlternateViews.Add(ImageEn);
                mail.AlternateViews.Add(ImagePiePag);

                if (sRutasArchivos.Length != 0)
                {
                    char[] delimiterChars = { ',' };
                    string[] words = sRutasArchivos.Split(delimiterChars);

                    for (int i = 0; i < words.Length; i++)
                    {
                        //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                        mail.Attachments.Add(new Attachment(words[i]));
                    }
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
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

                sEtiqueta = "Exception : ENVIAR CORREO";
                sMensajeError = "Ha ocurrido un error al momento de enviar el correo electrónico" + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea;
            }
        }

        public void _envioCorreoDocumento(string sEmailDestino, string sAsunto, string sMensaje, string sTelefono, string sWebMail, string sWebMailPass,
                                           string sRemitente, string sSerCorreoSaliente, string sPuerto, string sSSL, string sRutasArchivos,
                                           string sRutaEncabezado, string sRutaPiePagina, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(sWebMail, sRemitente, Encoding.UTF8);

                char[] delimiterCharsD = { ',' };
                string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

                for (int i = 0; i < wordsDes.Length; i++)
                {
                    mail.To.Add(wordsDes[i]);
                }

                //Configurando el cliente SMTP
                SmtpClient client = new SmtpClient();
                client.Host = sSerCorreoSaliente;
                client.Port = Convert.ToInt16(sPuerto);
                client.EnableSsl = Convert.ToBoolean(sSSL);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(sWebMail, sWebMailPass);
                MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

                //Enviando correo
                mail.Subject = sAsunto;
                mail.IsBodyHtml = true;

                LinkedResource ImgEncabezado = new LinkedResource(sRutaEncabezado, MediaTypeNames.Image.Jpeg);
                ImgEncabezado.ContentId = "ImagenEncabezado";

                /*LinkedResource ImgPiePagina = null;

                if (sRutaPiePagina.Length != 0)
                {
                    ImgPiePagina = new LinkedResource(sRutaPiePagina, MediaTypeNames.Image.Jpeg);
                    ImgPiePagina.ContentId = "ImagenPiePagina";
                }*/

                string IMG = "<table style=" + "width:100%" + "> " +
                                 "<tr> " +
                                   "<td style=" + "text-align:center" + "> " +
                                      "<img src='cid:ImagenEncabezado'  width='100%' height='150'/> " +
                                   "</td> " +
                                 "</tr> " +
                              "</table>" +
                              " <br><br><br>" +
                              "<table>" +
                                  "<tr> " +
                                      "<td style=" + "text-align:justify" + "> " +
                                         sMensaje + "<br><br>" +
                                      "</td> " +
                                  "</tr>" +
                                  "<tr>" +
                                      "<td> " +
                                         "Telefono: " + sTelefono + "<br><br>" +
                                      "</td> " +
                                  "</tr>" +
                                  "<tr>" +
                                      "<td> " +
                                         "Fecha de Envio: " + System.DateTime.Now +
                                      "</td> " +
                                  "</tr> " +
                              "</table>" +
                              "<br><br><br>" +
                              "<table style=" + "width:100%" + "> " +
                              "<tr> " +
                                   "<td style=" + "text-align:center" + "> " +
                                      "<img src='cid:ImagenPiePagina' width='100%' height='300' /> " +
                                      "<p>Desarrollado por <a href='http://www.vimasistem.com/'><img src='http://vimasistem.com/imgs/logoVima.png' width='10%'></a></p>" +
                                      "</td> " +
                                 "</tr> " +
                              "</table>";


                /*AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);
                mail.AlternateViews.Add(ImageEn);*/

                AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);
                //AlternateView ImagePiePag = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);


                ImageEn.LinkedResources.Add(ImgEncabezado);
                //ImagePiePag.LinkedResources.Add(ImgPiePagina);

                //mail.AlternateViews.Add(Text);
                mail.AlternateViews.Add(ImageEn);

                /*if (sRutaPiePagina.Length != 0)
                    mail.AlternateViews.Add(ImagePiePag);*/


                if (sRutasArchivos.Length != 0)
                {
                    char[] delimiterChars = { ',' };
                    string[] words = sRutasArchivos.Split(delimiterChars);

                    for (int i = 0; i < words.Length; i++)
                    {
                        //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                        mail.Attachments.Add(new Attachment(words[i]));
                    }
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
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

                sEtiqueta = "Exception : ENVIAR CORREO";
                sMensajeError = "Ha ocurrido un error al momento de enviar el correo electrónico" + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea;
            }
        }
    }
}
