using CapaDatos;
using CapaDeDatosCommons;
using CapaFirmaElectronica;
using CapaModelo;
using CapaProductosSmart;
using iTextSharp.text;
using iTextSharp.text.pdf;
using log4net;
using SelectPdf;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Web;
using System.Diagnostics;
using Newtonsoft.Json;

namespace CapaDatosDocumentos
{
    public class clsDocumentosAhorroSmart
    {
        string[] datosConexionBD = new string[3];
        r2d2 r = new r2d2();
        Numalet let = new Numalet();
        clsTexto t = new clsTexto();
        string sError = "", sPVError = "";

        private readonly CultureInfo _culture;
        private static readonly int ambienteFirmaQr = 1;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsDocumentosAhorroSmart()
        {
            _culture = new CultureInfo("es-EC");
        }

        public void GenerarNewContratoAhorroSmart(string sCodigoSocio, string sNumeroContrato, string sContrato, out string sEtiqueta, out string sMensajeError)
        {
            
            string sPv_Error = "";

            sEtiqueta = "";
            sMensajeError = "";

            DateTime fechaActual = DateTime.Now;
            clsAhorroSmart smart;
            DataSet ds = null;
            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                /*ds = smart.CargarDatosSql($@"
                        SELECT CASE WHEN s.SING_TIPOPERSONA=1 THEN s.MCLI_APELLIDO_PAT || ' ' || s.MCLI_APELLIDO_MAT || ' ' || s.MCLI_NOMBRES 
                        ELSE s.MCLI_RAZON_SOCIAL END NOMBRE, 
                        s.MCLI_NUMERO_ID,
                        s.EMAIL,
                        s.CODIGO_IDENTIFICACION,
                        c.NUMERO
                        FROM SOCIOS s
                        INNER JOIN  COOPCREA.SOCIOS_NUMEROS_CEL c ON
			    		s.CODIGO_SOCIO = c.CODIGO_SOCIO
                       	WHERE s.CODIGO_SOCIO = {sCodigoSocio}
                       AND c.num_reg = 1", out sError); */
                ds = smart.CargarDatosSql($@" SELECT 
                        coopcrea.f_nombre_socio(pp.CODIGO_PERSONA) NOMBRE,
                        pp.NUMERO_IDENTIFICACION MCLI_NUMERO_ID,
                        pce.CORREO_ELECTRONICO  EMAIL,
                        sti.ABREVIADO CODIGO_IDENTIFICACION,
                        PP.CODIGO_PERSONA CODIGO_SOCIO,
                        ptm.NUMERO
                        FROM VIMACOOP.PERS_PERSONAS pp
                        LEFT JOIN VIMACOOP.PERS_PERSONAS_NATURALES ppn ON
                        PPn.CODIGO_PERSONA = pp.CODIGO_PERSONA 
                       LEFT JOIN VIMACOOP.PERS_PERSONAS_NO_NATURALES ppnn ON
                       ppnn.CODIGO_PERSONA = pp.CODIGO_PERSONA
                       LEFT JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti 
                       ON PP.CODIGO_TIPO_IDENTIFICACION = STI.CODIGO_TIPO_IDENTIFICACION
                       LEFT JOIN VIMACOOP.PERS_TELEFONOS_MOVIL ptm ON
                       PTM.CODIGO_PERSONA = pp.CODIGO_PERSONA
                       LEFT JOIN VIMACOOP.PERS_CORREOS_ELECTRONICOS pce
                       ON PCe.CODIGO_PERSONA = pp.CODIGO_PERSONA 
	                   WHERE pp.CODIGO_PERSONA  = {sCodigoSocio}", out sError);
                if (sError.Length > 0)
                {
                    sMensajeError = sError;
                    return;
                }

                if (ds.Tables[0].Rows.Count <= 0)
                {
                    sMensajeError = "[Ahorro Smart] No se han podido encontrar los datos del socio. Socio:" + sCodigoSocio;
                    return;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace(ex, true);
                System.Diagnostics.StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sEtiqueta = "Exception";
                sMensajeError = "[Ahorro Smart] Ha ocurrido un error al momento de obtener los datos del socio para el contrato... Socio:" + sCodigoSocio + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
                return;
            }

            try
            {
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length == 0)
                    {
                        string fic = @"C:\temp\ContratoAhorroSmart_" + sNumeroContrato + ".pdf";

                        string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                        String dir = Path.GetDirectoryName(path);
                        string comprobanteTemplate = dir + "\\ContratoGenerico.html";
                        if (Directory.Exists(dir))
                        {

                            //Transformar el PDF
                            FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            var stream = new StreamReader(fileStream, Encoding.UTF8);
                            string contratoAhorroSmart = stream.ReadToEnd();

                            contratoAhorroSmart = contratoAhorroSmart.Replace("&CONTRATO&", sContrato);
                          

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

                            PdfHtmlSection headerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/headerdocumento1.png");
                            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                            htmlToPdf.Header.Add(headerHtml);
                          
                            PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                            htmlToPdf.Footer.Add(footerHtml);

                            SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(contratoAhorroSmart);

                            byte[] fileContents = null;
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                doc.Save(memoryStream);
                                fileContents = memoryStream.ToArray();
                                doc.Close();
                            }
                            // Graba el contrato en disco del server
                            File.WriteAllBytes(fic, fileContents);


                            string sAsunto, sEmail, sCuerpo;

                            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                            smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            DataSet dsDatosEmail = smart.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=4", out sError);
                            if (sError.Length == 0)
                            {
                                if (dsDatosEmail.Tables[0].Rows.Count == 0)
                                {
                                    sMensajeError = "Ha ocurrido un inconveniente al generar el documento PDF.";
                                    return;
                                }
                            }
                            else
                            {
                                sMensajeError = sError;
                                return;
                            }

                            sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
                            sAsunto = sAsunto.Replace("r¿d", "réd");

                            sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("encabezado", dsDatosEmail.Tables[0].Rows[0]["imagen_encabezado_empresa"].ToString());
                            sCuerpo = sCuerpo.Replace("pagina_web", dsDatosEmail.Tables[0].Rows[0]["pagina_web"].ToString());
                            sCuerpo = sCuerpo.Replace("email_contactenos", dsDatosEmail.Tables[0].Rows[0]["email_contactenos"].ToString());
                            sCuerpo = sCuerpo.Replace("pv_titulo", "Generación Contrato Ahorro Smart");
                            sEmail = ds.Tables[0].Rows[0]["EMAIL"].ToString();

                            string base64String = Convert.ToBase64String(fileContents, 0, fileContents.Length);
                            var notificacionApp = new NotificacionEmailContrato();
                            // Correo para socio Correo de respaldo productosmart@crea.fin.ec
                            notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec," + ds.Tables[0].Rows[0]["EMAIL"].ToString(),
                                                       dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                                       dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Contrato Ahorro Smart",
                                                       sCuerpo, base64String, out sMensajeError);
                       
                            // Auditoria de envio de correo
                            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                            smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            smart.GrabarAuditoriaEnvioCorreo(sEmail, sAsunto, "Generación Contrato Ahorro Smart", sCuerpo, "4", out sPVError, out sError);
                            if (sMensajeError.Length != 0)
                            {
                                return;
                            }
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE BD";
                            sMensajeError = sPVError;
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE BD";
                        sMensajeError = sPVError;

                    }
                }
                else
                {
                    sEtiqueta = "ERROR";
                    sMensajeError = sError;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace(ex, true);
                System.Diagnostics.StackFrame frame = st.GetFrame(st.FrameCount - 1);

                int linea = frame.GetFileLineNumber();

                sEtiqueta = "Exception";
                sMensajeError = "Ha ocurrido un error al momento de generar el contrato..." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            }

        }

        public void GenerarDocumentoQr(string sCodigoSocio, string sCodigoFondoSmart, string sContratoGenerado, string host, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            
            GenerarContratoAhorroSmartQR(sCodigoSocio, sCodigoFondoSmart, sContratoGenerado, out string sNombreDocumento, out string sRuta, out string sDocumentoSinFirma, out sRespuesta);
            
            if (sRespuesta.CodigoError == "0")
            {
                FirmarAhorroSmartDocumentoQr(sCodigoFondoSmart, sCodigoSocio, sNombreDocumento, sDocumentoSinFirma, host, out sDocumentoFirmado, out sRespuesta);
            }
        }


        public void GenerarContratoAhorroSmartQR(string sCodigoSocio, string sNumeroContrato, string sContrato, out string sNombreDocumento, out string sRuta, out string sDocumentoSinFirma, out clsRespuestasJSON sRespuesta)
        {
            string sPv_Error = "";

            sNombreDocumento = "";
            sRuta = "";
            sDocumentoSinFirma = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };

            DateTime fechaActual = DateTime.Now;
            clsAhorroSmart smart;
            DataSet ds = null;
            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                ds = smart.CargarDatosSql($@" SELECT 
                        coopcrea.f_nombre_socio(pp.CODIGO_PERSONA) NOMBRE,
                        pp.NUMERO_IDENTIFICACION MCLI_NUMERO_ID,
                        pce.CORREO_ELECTRONICO  EMAIL,
                        sti.ABREVIADO CODIGO_IDENTIFICACION,
                        PP.CODIGO_PERSONA CODIGO_SOCIO,
                        ptm.NUMERO
                        FROM VIMACOOP.PERS_PERSONAS pp
                        LEFT JOIN VIMACOOP.PERS_PERSONAS_NATURALES ppn ON
                        PPn.CODIGO_PERSONA = pp.CODIGO_PERSONA 
                       LEFT JOIN VIMACOOP.PERS_PERSONAS_NO_NATURALES ppnn ON
                       ppnn.CODIGO_PERSONA = pp.CODIGO_PERSONA
                       LEFT JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti 
                       ON PP.CODIGO_TIPO_IDENTIFICACION = STI.CODIGO_TIPO_IDENTIFICACION
                       LEFT JOIN VIMACOOP.PERS_TELEFONOS_MOVIL ptm ON
                       PTM.CODIGO_PERSONA = pp.CODIGO_PERSONA
                       LEFT JOIN VIMACOOP.PERS_CORREOS_ELECTRONICOS pce
                       ON PCe.CODIGO_PERSONA = pp.CODIGO_PERSONA 
	                   WHERE pp.CODIGO_PERSONA  = {sCodigoSocio}", out sError);
                if (sError.Length > 0)
                {
                    sPv_Error = sError;
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    return;
                }

                if (ds.Tables[0].Rows.Count <= 0)
                {
                    sPv_Error = "[Ahorro Smart] No se han podido encontrar los datos del socio. Socio:" + sCodigoSocio;
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    return;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace(ex, true);
                System.Diagnostics.StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sPv_Error = "[Ahorro Smart] Ha ocurrido un error al momento de obtener los datos del socio para el contrato... Socio:" + sCodigoSocio + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;

                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = sPv_Error;
                sRespuesta.TipoError = "Exception";
                return;
            }

            try
            {
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length == 0)
                    {
                        string fic = @"C:\temp\ContratoAhorroSmart_" + sNumeroContrato + ".pdf";
                        sNombreDocumento= "ContratoAhorroSmart_" + sNumeroContrato + ".pdf";

                        string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                        String dir = Path.GetDirectoryName(path);
                        string comprobanteTemplate = dir + "\\ContratoGenerico.html";
                        if (Directory.Exists(dir))
                        {

                            //Transformar el PDF
                            FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            var stream = new StreamReader(fileStream, Encoding.UTF8);
                            string contratoAhorroSmart = stream.ReadToEnd();

                            contratoAhorroSmart = contratoAhorroSmart.Replace("&CONTRATO&", sContrato);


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

                            PdfHtmlSection headerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/headerdocumento1.png");
                            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                            htmlToPdf.Header.Add(headerHtml);

                            PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                            htmlToPdf.Footer.Add(footerHtml);

                            SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(contratoAhorroSmart);

                            byte[] fileContents = null;
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                doc.Save(memoryStream);
                                fileContents = memoryStream.ToArray();
                                doc.Close();
                            }


                            //Para obtener el documento en base64 y retornar
                            try
                            {
                                string base64Doc = Convert.ToBase64String(fileContents);
                                sDocumentoSinFirma = base64Doc;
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

                                sRespuesta.CodigoError = "3";
                                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de recuperar el documento." + "<br>" +
                                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                                          "Número Línea: " + linea;
                                sRespuesta.TipoError = "EXCEPTION DOC_BASE64";
                                return;
                            }

                            // Graba el contrato en disco del server
                            File.WriteAllBytes(fic, fileContents);
                            sRuta = fic;
                        }
                        else
                        {
                            sPv_Error = sPVError;
                            sRespuesta.CodigoError = "3";
                            sRespuesta.DescripcionError = sPVError;
                            sRespuesta.TipoError = "MENSAJE BD";
                        }
                    }
                    else
                    {
                        sPv_Error = sPVError;
                        sRespuesta.CodigoError = "3";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD";

                    }
                }
                else
                {
                    sPv_Error = sError;
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = sPVError;
                    sRespuesta.TipoError = "ERROR";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace(ex, true);
                System.Diagnostics.StackFrame frame = st.GetFrame(st.FrameCount - 1);

                int linea = frame.GetFileLineNumber();

                sPv_Error = "Ha ocurrido un error al momento de generar el contrato..." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = sPv_Error;
                sRespuesta.TipoError = "Exception";
            }

        }
        

        private void FirmarAhorroSmartDocumentoQr(string sCodigoFondoSmart, string sCodigoSocio, string sNombreDocumento, string sDocumentoSinFirma, string host, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            const string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el FondoSmart. 
                                               Por favor comunicarse a cualquier oficina de la institución.";

            try
            {
                string sPVError = "", sError;
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsFondoSmart smart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                //**--NOTA: VERIFICAR  SI HAY QUE CREAR UN NUEVO REGISTRO PARA OBTENER LOS DATOS O ENVIAR EL MISMO CODIGO = 2
                DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodigoSocio, "3", out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : OBTENER LOS DATOS PARA LA FIRMA";
                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : OBTENER LOS DATOS PARA LA FIRMA";
                    return;
                }

                string sDireccionIP, sNumeroCedula, sEmail, sNombre, sApellido1, sApellido2, sDireccion, sTelefono, sCiudad, sPais, sNombreArchivo, sUsuario, sProvincia,
                    sCorreoFirma, sCopiaCorreoFirma;
                //byte[] picArray1 = System.IO.File.ReadAllBytes(sRuta);
                //string documentoBase64PorFirmar = Convert.ToBase64String(picArray1);
                try
                {
                    sDireccionIP = ds.Tables[0].Rows[0]["URL"].ToString();
                    sNumeroCedula = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString());
                    sEmail = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["email"].ToString());
                    sNombre = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_nombres"].ToString());
                    sApellido1 = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString());
                    sApellido2 = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString());
                    sDireccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    sDireccion = HttpUtility.UrlEncode(sDireccion);
                    sTelefono = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["numero"].ToString());
                    sCiudad = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["ciudad"].ToString());
                    sPais = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["pais"].ToString());
                    sNombreArchivo = sNombreDocumento;
                    sUsuario = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["usuario"].ToString());
                    sProvincia = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["provincia"].ToString());
                    sCorreoFirma = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString());
                    sCopiaCorreoFirma = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString());
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = @"[FIRMA DIGITAL] Estimado socio(a) sus datos no se encuentran actualizados. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                    sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                    return;
                }

                var requestUploadSignDocument = new RequestSignDocumentQr();

                string sUrl;
                string jsonRequest = "";
                sError = "";

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsProcedimientosCommons commons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsCredenciales = commons.GetCredencialesProducto(ambienteFirmaQr, 8, out sError);

                if (!string.IsNullOrEmpty(sError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "";
                }

                try
                {
                    requestUploadSignDocument = new RequestSignDocumentQr()
                    {
                        nombre_documento = sNombreDocumento,
                        id_documento = "1",
                        identificacion = sNumeroCedula,
                        usuario = sUsuario,
                        nombre_dispositivo = host,
                        ip_dispositivo = "10.10.198.112",
                        validez_documento = "10.10.198.112",
                        documento_base64 = sDocumentoSinFirma,
                        descripcion_documento = "CONTRATO AHORRO SMART"

                    };

                    sUrl = dsCredenciales.Tables[0].Rows[0]["URL"].ToString();
                    jsonRequest = new JavaScriptSerializer().Serialize(requestUploadSignDocument);
                }
                catch (Exception e)
                {
                    log.Error(String.Format("Exception: Error al generar Request Firmar Documento Fondo Smart con QR. |Error: {0}. |Socio: {1} \n", e.Message, sCodigoSocio));
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = @"Ha ocurrido un error al generar documento de contrato";
                    sRespuesta.TipoError = "ERROR GENERAR REQUEST FIRMA QR";
                    return;
                }

                log.Info($"SOCIO: {sCodigoSocio}. |DESC: Se construye JSON para petición al microservicio. |JSON_REQUEST: {jsonRequest} \n");

                clsCertificadoElectronico.uploadAndSignDocumentQr(sUrl, jsonRequest, out string sJsonResponse, out sPVError);

                if (sPVError.Length == 0)
                {

                    if (String.IsNullOrEmpty(sJsonResponse))
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = "No existe respuesta del servicio de firma por Código QR.";
                        sRespuesta.TipoError = "ERROR AL FIRMAR DOCUMENTO";
                        return;
                    }

                    log.Info($"SOCIO: {sCodigoSocio}. |DESC: JSON respuesta firma código QR. |JSON_RESPONSE: {sJsonResponse}\n");

                    var entity = new JavaScriptSerializer().Deserialize<ResponseSignDocumentQr>(sJsonResponse);
                    sDocumentoFirmado = entity.data.documento_base64;

                    //***Se verifica que el documento fue firmado con Código QR
                    if (!ClsUtilitariosFirmaQr.IsDocSignedQr(sUrl, entity, sCodigoFondoSmart, "FONDOSMART", out string errorFirma))
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = "ERROR AL FIRMAR DOCUMENTO";
                        sRespuesta.TipoError = "ERROR AL FIRMAR DOCUMENTO";
                        log.Error("Documento Fondo Smart, verifica firma " + entity.data.documento_base64 + " # " + sCodigoSocio + "\n");
                        log.Error("Error Firma FondoSmart despues de subir Url=" + sUrl + "# " + sCodigoSocio + "\n");
                        return;
                    }

                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    smart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    bool grabarDocs = smart.GrabarDocumentosFirmadosFondoSmart(sCodigoFondoSmart, sDocumentoFirmado, out sPVError, out sError);

                    if (grabarDocs)
                    {
                        if (sPVError.Length != 0)
                        {
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = "ERROR AL FIRMAR DOCUMENTO";
                            sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                            return;
                        }
                    }
                    else
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                        sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                        return;
                    }

                    // Envia correo de notificación

                    string sAsunto, sCuerpo, sMensajeError;

                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsAhorroSmart smartCorreo = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsDatosEmail = smartCorreo.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=4", out sError);
                    if (sError.Length == 0)
                    {
                        if (dsDatosEmail.Tables[0].Rows.Count == 0)
                        {
                            return;
                        }
                    }
                    else
                    {
                        return;
                    }

                    sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
                    sAsunto = sAsunto.Replace("r¿d", "réd");

                    sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("encabezado", dsDatosEmail.Tables[0].Rows[0]["imagen_encabezado_empresa"].ToString());
                    sCuerpo = sCuerpo.Replace("pagina_web", dsDatosEmail.Tables[0].Rows[0]["pagina_web"].ToString());
                    sCuerpo = sCuerpo.Replace("email_contactenos", dsDatosEmail.Tables[0].Rows[0]["email_contactenos"].ToString());
                    sCuerpo = sCuerpo.Replace("pv_titulo", "Contrato Ahorro Smart");

                    var notificacionApp = new NotificacionEmailContrato();

                    // Correo de respaldo productosmart@crea.fin.ec
                    notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec",
                                               dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                               dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Contrato Ahorro Smart",
                                               sCuerpo, sDocumentoFirmado, out sMensajeError);
                    log.Error("---------------mensaje error ahorro smart "  + sMensajeError);
                }
                else
                {
                    sRespuesta.TipoError = "ERROR : FIRMA PAGARE";
                    sRespuesta.DescripcionError = "ERROR AL FIRMAR DOCUMENTO"; ;
                    sRespuesta.CodigoError = "2";
                    log.Error("Documento Fondo Smart " + sDocumentoSinFirma + " # " + sCodigoSocio);
                    log.Error("Error Firma FondoSmart al subir doc con Url=" + sUrl + " # " + sCodigoSocio);
                    return;
                }
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Error al generar fondo smart. " + ex.Message;
                sRespuesta.TipoError = mensajeErrorFirma;
                log.Error("Error firma FondoSmart: " + mensajeErrorFirma + "# " + sCodigoSocio);

                return;
            }
        }
    }
}