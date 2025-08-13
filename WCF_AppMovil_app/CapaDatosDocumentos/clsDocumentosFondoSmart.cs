using CapaDatos;
using CapaFirmaElectronica;
using CapaModelo;
using CapaProductosSmart;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using log4net;
using CapaDeDatosCommons;

namespace CapaDatosDocumentos
{
    public class clsDocumentosFondoSmart
    {
        string[] datosConexionBD = new string[3];
        r2d2 r = new r2d2();
        Numalet let = new Numalet();
        clsTexto t = new clsTexto();

        private readonly CultureInfo _culture;
        public clsDocumentosFondoSmart()
        {
            _culture = new CultureInfo("es-EC");
        }

        private static readonly int ambienteFirmaQr = 1;

        public void GenerarDocumento(string sCodigoSocio, string sCodigoFondoSmart, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            string sNombreDocumento = "";
            string sRuta = "";

            ImprimirNuevoDocumento(sCodigoFondoSmart, out sNombreDocumento, out sRuta, out sRespuesta);
            if (sRespuesta.CodigoError == "0")
            {
                FirmarDocumento(sCodigoFondoSmart, sCodigoSocio, sNombreDocumento, sRuta, out sDocumentoFirmado, out sRespuesta);
            }
        }

        private void ImprimirNuevoDocumento(string sCodigoFondoSmart, out string sNombreDocumento, out string sRuta, out clsRespuestasJSON sRespuesta)
        {
            sNombreDocumento = "";
            sRuta = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            clsFondoSmart smart;

            string sError;

            DataSet ds = null;

            if (sCodigoFondoSmart.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Para imprimir el certificado tiene que guardar la información...";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                return;
            }

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                smart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = smart.DatosImpresion("1", sCodigoFondoSmart, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    return;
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

                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
            }
            try
            {
                DateTime fechaActual = DateTime.Now;
                string fic = r.pathTemp + @"FondoSmart_" + sCodigoFondoSmart + ".pdf";
                sNombreDocumento = "FondoSmart_" + sCodigoFondoSmart + ".pdf";


                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\ContratosProductosSmart\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ContratoFondoSmart.html";
                if (Directory.Exists(dir))
                {

                    // Recibe el contrato
                    // var dsContrato = procFondSmart.ObtenerTerminosCondiciones(codigoSocio, cuentaSocio, plazoMeses, ds.Tables[0].Rows[0]["tasa_interes"].ToString(), out sPVError, out sError);

                    //Transformar el PDF
                    FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string contratoAhorroSmart = stream.ReadToEnd();

                    contratoAhorroSmart = contratoAhorroSmart.Replace("&DIA&", fechaActual.Day.ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&MES&", fechaActual.ToString("MMMM", _culture));
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&ANIO&", fechaActual.Year.ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&NOMBRESAPELLIDOS&", ds.Tables[0].Rows[0]["nombres"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&CEDULA&", ds.Tables[0].Rows[0]["identificacion"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&EMAIL&", ds.Tables[0].Rows[0]["email"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&CELULAR&", ds.Tables[0].Rows[0]["numero_celular"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&TASAINTERES&", ds.Tables[0].Rows[0]["tasa_interes"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&TOTALMESES&", ds.Tables[0].Rows[0]["plazo_meses"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&CUENTAVISTA&", ds.Tables[0].Rows[0]["cuen_numero_cuenta_av"].ToString());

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
                    File.WriteAllBytes(fic, fileContents);
                    sRuta = fic;
                }
                else
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = "Ha ocurrido un error al momento de Imprimir el comprobante.";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de Imprimir el comprobante." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
            }

        }

        private void ImprimirDocumentoQR(string sCodigoFondoSmart, out string sNombreDocumento, out string sRuta, out string sDocumentoSinFirma, out clsRespuestasJSON sRespuesta)
        {
            sNombreDocumento = "";
            sRuta = "";
            sDocumentoSinFirma = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            clsFondoSmart smart;

            string sError;

            DataSet ds = null;

            if (sCodigoFondoSmart.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Para imprimir el certificado tiene que guardar la información...";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                return;
            }

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                smart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = smart.DatosImpresion("1", sCodigoFondoSmart, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    return;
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

                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
            }
            try
            {
                DateTime fechaActual = DateTime.Now;
                string fic = r.pathTemp + @"documentosQR" + @"FondoSmart_" + sCodigoFondoSmart + ".pdf";
                sNombreDocumento = "FondoSmart_" + sCodigoFondoSmart + ".pdf";


                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\ContratosProductosSmart\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ContratoFondoSmart.html";
                if (Directory.Exists(dir))
                {

                    // Recibe el contrato
                    // var dsContrato = procFondSmart.ObtenerTerminosCondiciones(codigoSocio, cuentaSocio, plazoMeses, ds.Tables[0].Rows[0]["tasa_interes"].ToString(), out sPVError, out sError);

                    //Transformar el PDF
                    FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string contratoAhorroSmart = stream.ReadToEnd();

                    contratoAhorroSmart = contratoAhorroSmart.Replace("&DIA&", fechaActual.Day.ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&MES&", fechaActual.ToString("MMMM", _culture));
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&ANIO&", fechaActual.Year.ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&NOMBRESAPELLIDOS&", ds.Tables[0].Rows[0]["nombres"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&CEDULA&", ds.Tables[0].Rows[0]["identificacion"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&EMAIL&", ds.Tables[0].Rows[0]["email"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&CELULAR&", ds.Tables[0].Rows[0]["numero_celular"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&TASAINTERES&", ds.Tables[0].Rows[0]["tasa_interes"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&TOTALMESES&", ds.Tables[0].Rows[0]["plazo_meses"].ToString());
                    contratoAhorroSmart = contratoAhorroSmart.Replace("&CUENTAVISTA&", ds.Tables[0].Rows[0]["cuen_numero_cuenta_av"].ToString());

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

                    File.WriteAllBytes(fic, fileContents);
                    sRuta = fic;
                }
                else
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = "Ha ocurrido un error al momento de Imprimir el comprobante.";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de Imprimir el comprobante." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
            }

        }

        private void ImprimirDocumento(string sCodigoFondoSmart, out string sNombreDocumento, out string sRuta, out clsRespuestasJSON sRespuesta)
        {
            sNombreDocumento = "";
            sRuta = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            clsFondoSmart smart;

            string sError;

            DataSet ds = null;

            if (sCodigoFondoSmart.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Para imprimir el certificado tiene que guardar la información...";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                return;
            }

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                smart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = smart.DatosImpresion("1", sCodigoFondoSmart, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    return;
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

                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
            }


            try
            {
                string fic = r.pathTemp + @"FondoSmart_" + sCodigoFondoSmart + ".pdf";
                sNombreDocumento = "FondoSmart_" + sCodigoFondoSmart + ".pdf";

                //********INICIO PDF*******
                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Walter Acevedo");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                Doc.SetMargins(35.0f, 30.0f, 36.0f, 10f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

                Doc.Open();

                Chunk c = new Chunk
                ("CONTRATO DE TÉRMINOS Y CONDICIONES DE USO DE FONDO SMART.", FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p = new Paragraph();
                p.Alignment = Element.ALIGN_CENTER;
                p.Add(c);
                Doc.Add(p);

                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
                Font letraTablaTit = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);

                PdfPTable tabContenido = new PdfPTable(1);
                tabContenido.WidthPercentage = 100;
                tabContenido.TotalWidth = page.Width - 100;
                float[] widthTabCon = new float[] { .3f };
                tabContenido.SetWidths(widthTabCon);
                tabContenido.SpacingBefore = 5;

                //-----
                PdfPCell celdCC1 = new PdfPCell(new Phrase("En la ciudad de Cuenca, a los " + System.DateTime.Now.ToString("dd") + " días del. mes de " + System.DateTime.Now.ToString("MMMM") + " del año " + System.DateTime.Now.ToString("yyyy") + " comparece por una " +
                                                           "parte la Cooperativa de Ahorro y Crédito CREA en adelante CREA; y por otra parte comparece el señor(a) " + ds.Tables[0].Rows[0]["nombres"].ToString() + " con cédula de ciudadanía número " + ds.Tables[0].Rows[0]["identificacion"].ToString() + " en adelante El SOCIO.\n" +
                                                           "El presente instrumento regula los términos y condiciones para el manejo y responsabilidada del producto denominado fondo smart;  " +
                                                           "al continuar y aceptar el presente instrumento habrá confirmado que revisó y aprobó los términos y condiciones de este acuerdo íntegramente " +
                                                           "los cuales se emiten de forma electrónica.  Con esta aceptación declara que  esta de acuerdo a cumplir con todas las obligaciones que se generen del fondo smart.\n" +
                                                           "El socio autoriza a CREA a que pueda utilizar  y guardar sus datos personales y consiente para que en caso de ser necesario sean consultados o verificados; de igual " +
                                                           "manera autoriza a realizar cualquier llamada o enviar mensajes en orden de consultarle cualquier información adicional en caso de ser necesario.", letraTabla));
                celdCC1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC1);
                //---

                //---
                PdfPCell celdCC2 = new PdfPCell(new Phrase("\nPRIMERA: ANTECEDENTES", letraTablaTit));
                celdCC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC2);
                //---

                //---
                PdfPCell celdCC3 = new PdfPCell(new Phrase("CREA con el fin de ampliar sus servicios ha decidido brindar a los socios la oportunidad de ahorrar por medio de sus plataformas virtuales  " +
                "CREA MOVIL Y CREA EN LINEA que en adelante se denominarán como servicios electrónicos. Para dicho fin CREA declara que es una entidad financiera que cuenta con las " +
                "certificaciones de seguridad requeridas por la Superintendencia de Economía Popular y Solidaria. ", letraTabla));
                celdCC3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC3);
                //---

                //---
                PdfPCell celdCC4 = new PdfPCell(new Phrase("\nSEGUNDA: COMUNICACIONES ELECTRÓNICAS ENTRE CREA Y EL SOCIO", letraTablaTit));
                celdCC4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC4);
                //---

                //---
                PdfPCell celdCC5 = new PdfPCell(new Phrase("El socio acepta que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos " +
                "así como movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica, considerando que entiende que los términos y condiciones de este " +
                "acuerdo son en su totalidad de manera electrónica.", letraTabla));
                celdCC5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC5);
                //---

                //---
                PdfPCell celdCC6 = new PdfPCell(new Phrase("\nTERCERA: CONDICIONES", letraTablaTit));
                celdCC6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC6);
                //---

                //---
                PdfPCell celdCC7 = new PdfPCell(new Phrase("Al iniciar el fondo smart el socio necesita depositar el valor de DIEZ DÓLARES con 00/100 por primera vez, desde ese momento en adelante podrá realizar " +
               "los depósitos que requiera sin limitación alguna en monto y periodicidad.  El socio declara que conoce que el plazo mínimo de ahorro es de 12 meses y despúes de este plazo " +
               "el socio podrá retirar los ahorros los cuales serán transferidos automáticamente a su cuenta de ahorros.\n" +
               "El socio conoce y acepta que el interés que se generará de 12 a 48 meses será del 8% y de 48 meses en adelante será del 9%\n" +
               "El socio conoce y acepta que en caso de no depositar valor alguno durante 180 días la cuenta será inactiva.", letraTabla));
                celdCC7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC7);
                //---

                //---
                PdfPCell celdCC8 = new PdfPCell(new Phrase("\nCUARTA: DURACIÓN DEL CONTRATO", letraTablaTit));
                celdCC8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC8);
                //---

                //---
                PdfPCell celdCC9 = new PdfPCell(new Phrase("El presente contrato tendrá una duración de" + ds.Tables[0].Rows[0]["plazo_meses"].ToString() + " meses contados a partir de la fecha de suscripción del presente instrumento.", letraTabla));
                celdCC9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC9);
                //---

                //---
                PdfPCell celdCC10 = new PdfPCell(new Phrase("\nQUINTA: OBJETO Y CONDICIONES", letraTablaTit));
                celdCC10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC10);
                //---

                //---
                PdfPCell celdCQ10 = new PdfPCell(new Phrase("EL socio inicia el presente fondo smart  y una vez finalizado solicita que sea transferido a su cuenta de ahorros número " + ds.Tables[0].Rows[0]["cuen_numero_cuenta_av"].ToString() + ".", letraTablaTit));
                celdCQ10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCQ10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCQ10);
                //---

                //---
                PdfPCell celdCQ11 = new PdfPCell(new Phrase("SEXTA: AUTORIZACIÓN DEL SOCIO", letraTablaTit));
                celdCQ11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCQ11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCQ11);
                //---

                //---
                PdfPCell celdCC11 = new PdfPCell(new Phrase("Autorizo expresamente a CREA para que obtenga de cualquier fuente de información autorizado para operar en el país, mi referencia personal y / o patrimonial, anterior, actual y / o posterior a la  aceptación de esta autorización.\n" +
                "AUTORIZO expresamente a CREA que envíe a mi celular o correo electrónico registrado, todas las notificaciones que sean pertinentes.\n" +
                "AUTORIZO  a CREA conservar durante el tiempo que sea necesario  el registro electrónico de las transacciones que sean efectuadas.\n" +
                "AUTORIZO a CREA para que en caso de ser necesario materialice y desmaterialice todo dato que permita determinar el origen , el destino del mensaje, la fecha y la hora en que fue creado, generado, procesado, enviado , recibido y archivado." +
                "AUTORIZO a CREA para que en caso de ser requerido obtenga toda la información de la transferencia realizada a mi cuenta de ahorros en razón de verificación o justificación de los fondos." +
                "DECLARO  que conozco que la aceptación electrónica tiene igual validez y se le reconocen los mismos efectos  juridicos que a una firma manuscrita.", letraTabla));
                celdCC11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdCC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tabContenido.AddCell(celdCC11);

                Doc.Add(tabContenido);

                PdfPTable tab1 = new PdfPTable(2);
                tab1.WidthPercentage = 100;
                tab1.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab1 = new float[] { .01f, .3f };
                tab1.SetWidths(widthTab1);
                tab1.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC01 = new PdfPCell(new Phrase("\nSEPTIMA : OBLIGACIONES DEL SOCIO", letraTablaTit));
                celdCC01.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC01.Colspan = 2;
                tab1.AddCell(celdCC01);
                //---

                //---
                PdfPCell celdC1 = new PdfPCell(new Phrase("1", letraTabla));
                celdC1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC1);

                PdfPCell celdC2 = new PdfPCell(new Phrase("Es obligación del socio tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraTabla));
                celdC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC2);
                //---

                //---
                PdfPCell celdC3 = new PdfPCell(new Phrase("2", letraTabla));
                celdC3.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC3);

                PdfPCell celdC4 = new PdfPCell(new Phrase("Cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraTabla));
                celdC4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC4);
                //---

                //---
                PdfPCell celdC5 = new PdfPCell(new Phrase("3", letraTabla));
                celdC5.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC5);

                PdfPCell celdC6 = new PdfPCell(new Phrase("El socio deberá tener una identificación de usuario (ID) y una contraseña que serán verificados y aceptados por el sistema web o app " +
                                                          "cada vez que el socio desee acceder al servicio electrónico respectivo. La contraseña será la que fue registrada previamente, misma que podrá ser modificada tantas veces como el socio lo requiera", letraTabla));
                celdC6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC6);
                //---

                //---
                PdfPCell celdC7 = new PdfPCell(new Phrase("4", letraTabla));
                celdC7.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC7);

                PdfPCell celdC8 = new PdfPCell(new Phrase("Custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o Token, que permitan el acceso y uso de los servicios electrónicos; siendo de exclusiva " +
                                                          "responsabilidad del socio los efectos que puedan ocasionar el acceso a su usuario, contraseña, clave y o código de seguridad por parte de terceros.", letraTabla));
                celdC8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC8);
                //---

                //---
                PdfPCell celdC9 = new PdfPCell(new Phrase("5", letraTabla));
                celdC9.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC9);

                PdfPCell celdC10 = new PdfPCell(new Phrase("Confirmar que acepta el fondo SMART así como sus condiciones mediante el ingreso de su clave de seguridad confidencial.", letraTabla));
                celdC10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC10);
                //---

                //---
                PdfPCell celdC11 = new PdfPCell(new Phrase("6", letraTabla));
                celdC11.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC11);

                PdfPCell celdC12 = new PdfPCell(new Phrase("Informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados fueron o pudieran estar comprometidos, " +
                                                           "extraviados, sustraidos o vulnerados. De la misma manera en caso de pérdida o hurto de la contraseña el socio tiene la obligación " +
                                                           "de informar a la brevedad posible a CREA de forma escrita o por medio de un mensaje por los canales electrónicos  que su ID y o " +
                                                           "contraseña ha sido usada indebidamente, hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación suspenderá, " +
                                                           "sin respondabilidad de ningún tipo, cualquier instrucción o transacción que haya recibido con el usuario del ID y contraseñas reportados.", letraTabla));
                celdC12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC12);
                //---

                //---
                PdfPCell celdC13 = new PdfPCell(new Phrase("7", letraTabla));
                celdC13.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC13);

                PdfPCell celdC14 = new PdfPCell(new Phrase("A cumplir con las obligaciones que  se generen de este instrumento.", letraTabla));
                celdC14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab1.AddCell(celdC14);

                Doc.Add(tab1);
                //*********

                //*********
                PdfPTable tab2 = new PdfPTable(2);
                tab2.WidthPercentage = 100;
                tab2.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab2 = new float[] { .01f, .3f };
                tab2.SetWidths(widthTab2);
                tab2.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC15 = new PdfPCell(new Phrase("\nOCTAVA : ACEPTACIÓN DE CONDICIONES POR PARTE DEL SOCIO", letraTablaTit));
                celdCC15.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC15.Colspan = 2;
                tab2.AddCell(celdCC15);
                //---

                //---
                PdfPCell celdC15 = new PdfPCell(new Phrase("1", letraTabla));
                celdC15.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC15);

                PdfPCell celdC16 = new PdfPCell(new Phrase("El socio acepta que las notificaciones enviadas en el futuro se enviarán electrónicamente a la " +
                                                           "dirección de correo electrónico y /o al dispositivo móvil registrado con el número de teléfono " +
                                                           "celular y correo electrónico  otorgado durante el proceso de configuración y registro.", letraTabla));
                celdC16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC16);
                //---

                //---
                PdfPCell celdC17 = new PdfPCell(new Phrase("2", letraTabla));
                celdC17.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC17);

                PdfPCell celdC18 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de " +
                                                           "contacto el socio acepta que tiene la obligación de notificar a CREA inmediatamente. " +
                                                           "En caso de que no actualice sus datos o registre cambios  el socio entiende y acepta que las " +
                                                           "comunicaciones y notificaciones enviadas por CREA serán consideradas como enviadas directamente al socio.", letraTabla));
                celdC18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC18);
                //---

                //---
                PdfPCell celdC19 = new PdfPCell(new Phrase("3", letraTabla));
                celdC19.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC19);

                PdfPCell celdC20 = new PdfPCell(new Phrase("El socio acepta que todo acceso y /o cualquier operación y/o transacción " +
                                                           "efectuados con el ID y la contraseña verificada y aceptada por el sistema, será " +
                                                           "considerada válida, auténtica y con la misma fueza legal que si hubiese sido " +
                                                           "realizada y firmada física y personalmente por él.", letraTabla));
                celdC20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC20);
                //---

                //---
                PdfPCell celdC21 = new PdfPCell(new Phrase("4", letraTabla));
                celdC21.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC21);

                PdfPCell celdC22 = new PdfPCell(new Phrase("El socio acepta que fue instruido y conoce que la contraseña es personal e " +
                                                           "intransferible, por lo que tendrá la obligación y responsabilidad exclusiva " +
                                                           "de custodiar la información manteniendo confidencialidad y sigilo; por tal " +
                                                           "razón el socio asume todas las consecuencias de su divulgación a terceros " +
                                                           "y el uso indebido de la misma, liberando a CREA los perjuicios que se deriven del incumplimiento de esta obligación. ", letraTabla));
                celdC22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC22);
                //---

                //---
                PdfPCell celdC23 = new PdfPCell(new Phrase("5", letraTabla));
                celdC23.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC23);

                PdfPCell celdC24 = new PdfPCell(new Phrase("Al utilizar  los servicios electrónicos de CREA el socio conoce que las interacciones por " +
                                                           "internet nunca serán totalmente privadas ni seguras, y que el nivel de seguridad de su " +
                                                           "dispositivo es de su responsabilidad. Aunque CREA interponga todas las medidas de seguridad " +
                                                           "necesarias para proteger el contenido de las transacciones o comunicaciones, " +
                                                           "CREA no se hace responsable por cualquier virus o daño informatico o tecnológico que se pudiera " +
                                                           "presentarse en el transcurso de la manipulación de los servicios electrónicos.", letraTabla));
                celdC24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC24);
                //---

                //---
                PdfPCell celdC25 = new PdfPCell(new Phrase("6", letraTabla));
                celdC25.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC25);

                PdfPCell celdC26 = new PdfPCell(new Phrase("CREA no será responsable directa ni indirectamente por la información, " +
                                                           "las instrucciones, configuraciones y registros incorrectos que el socio entregue. ", letraTabla));
                celdC26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC26);
                //---

                //---
                PdfPCell celdC27 = new PdfPCell(new Phrase("7", letraTabla));
                celdC27.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC27);

                PdfPCell celdC28 = new PdfPCell(new Phrase("El socio acepta y comprende que  CREA depende de la información que el socio de a " +
                                                           "conocer, por lo que autoriza a tomar acción a partir de toda instrucción que provenga " +
                                                           "del usuario y contraseña registrado.", letraTabla));
                celdC28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab2.AddCell(celdC28);

                Doc.Add(tab2);

                PdfPTable tab3 = new PdfPTable(2);
                tab3.WidthPercentage = 100;
                tab3.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab3 = new float[] { .01f, .3f };
                tab3.SetWidths(widthTab3);
                tab3.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC29 = new PdfPCell(new Phrase("\nNOVENA: RESPONSABILIDADES DEL SOCIO", letraTablaTit));
                celdCC29.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC29.Colspan = 2;
                tab3.AddCell(celdCC29);
                //---

                //----
                PdfPCell celdC29 = new PdfPCell(new Phrase("1", letraTabla));
                celdC29.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab3.AddCell(celdC29);

                PdfPCell celdC30 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que estan diseñados " +
                                                           "siguiendo los parámetros e instrucciones establecidos.", letraTabla));
                celdC30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab3.AddCell(celdC30);
                //---

                //---
                PdfPCell celdC31 = new PdfPCell(new Phrase("2", letraTabla));
                celdC31.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab3.AddCell(celdC31);

                PdfPCell celdC32 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos " +
                                                           "por los menores de edad sin la autorización de los padres, representantes, tutores " +
                                                           "legales o quien ejerza la patria potestad o custodia del menor , pues el socio " +
                                                           "acepta que es su responsabilidad velar por los intereses de los menores de edad.", letraTabla));
                celdC32.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab3.AddCell(celdC32);
                //---

                Doc.Add(tab3);

                PdfPTable tab4 = new PdfPTable(2);
                tab4.WidthPercentage = 100;
                tab4.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab4 = new float[] { .01f, .3f };
                tab4.SetWidths(widthTab4);
                tab4.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC33 = new PdfPCell(new Phrase("\nDECIMA : DERECHOS DE CREA", letraTablaTit));
                celdCC33.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC33.Colspan = 2;
                tab4.AddCell(celdCC33);
                //---

                //---
                PdfPCell celdCC033 = new PdfPCell(new Phrase("Son considerados como derechos de CREA, sin limitarse a éstos:", letraTablaTit));
                celdCC033.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC033.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC033.Colspan = 2;
                tab4.AddCell(celdCC033);
                //---

                //---
                PdfPCell celdC33 = new PdfPCell(new Phrase("1", letraTabla));
                celdC33.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC33);

                PdfPCell celdC34 = new PdfPCell(new Phrase("El derecho de ampliar o incluir nuevas operaciones a las disponibles en los servicios electrónicos, " +
                                                           "suspender temporal o indefinidamente, limitar, eliminar y/ o restringir, a su discreción, cualquiera " +
                                                           "de los servicios habilitados . ", letraTabla));
                celdC34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC34);
                //---

                //---
                PdfPCell celdC35 = new PdfPCell(new Phrase("2", letraTabla));
                celdC35.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC35);

                PdfPCell celdC36 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas. ", letraTabla));
                celdC36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC36);
                //---

                //---
                PdfPCell celdC37 = new PdfPCell(new Phrase("3", letraTabla));
                celdC37.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC37);

                PdfPCell celdC38 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el socio pueda realizar por día. ", letraTabla));
                celdC38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC38);
                //---

                //---
                PdfPCell celdC39 = new PdfPCell(new Phrase("4", letraTabla));
                celdC39.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC39);

                PdfPCell celdC40 = new PdfPCell(new Phrase("Las demás establecidas en la ley y en este instrumento.", letraTabla));
                celdC40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab4.AddCell(celdC40);

                Doc.Add(tab4);

                PdfPTable tab5 = new PdfPTable(2);
                tab5.WidthPercentage = 100;
                tab5.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab5 = new float[] { .01f, .3f };
                tab5.SetWidths(widthTab5);
                tab5.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC41 = new PdfPCell(new Phrase("\nDÉCIMA PRIMERA: OBLIGACIONES DE CREA", letraTablaTit));
                celdCC41.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC41.Colspan = 2;
                tab5.AddCell(celdCC41);
                //---

                //---
                PdfPCell celdC41 = new PdfPCell(new Phrase("1", letraTabla));
                celdC41.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab5.AddCell(celdC41);

                PdfPCell celdC42 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución " +
                                                           "de aquellas instrucciones que el socio efectúe con el cumplimiento de los requerimientos " +
                                                           "establecidos en el sistema, salvo que por razones de seguridad y causas ajenas de CREA no " +
                                                           "puedan realizarse. ", letraTabla));
                celdC42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab5.AddCell(celdC42);
                //---

                //---
                PdfPCell celdC43 = new PdfPCell(new Phrase("2", letraTabla));
                celdC43.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC43.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab5.AddCell(celdC43);

                PdfPCell celdC44 = new PdfPCell(new Phrase("CREA mantendrá en estricta confidencialidad la información relacionada con el socio, " +
                                                           "las operaciones que éste realice y el listado de las direcciones de correo electrónico y " +
                                                           "números de celular que han registrado, tomando todas las medidas necesarias para evitar " +
                                                           "que terceras personas accedan a cualquier información del socio. Sin embargo, " +
                                                           "por este medio, el socio autoriza a CREA para que solicite y obtenga cualquier información " +
                                                           "que sea necesaria para la Entidad Financiera.", letraTabla));
                celdC44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC44.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab5.AddCell(celdC44);
                //---

                //---
                PdfPCell celdC45 = new PdfPCell(new Phrase("3", letraTabla));
                celdC45.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC45.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab5.AddCell(celdC45);

                PdfPCell celdC46 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del socio cuando sea por petición de la autoridad " +
                                                           "judicial competente, cuando sea necesario para completar las transferencias.", letraTabla));
                celdC46.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC46.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab5.AddCell(celdC46);

                Doc.Add(tab5);

                PdfPTable tab6 = new PdfPTable(2);
                tab6.WidthPercentage = 100;
                tab6.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab6 = new float[] { .01f, .3f };
                tab6.SetWidths(widthTab6);
                tab6.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC47 = new PdfPCell(new Phrase("\nDÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE", letraTablaTit));
                celdCC47.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC47.Colspan = 2;
                tab6.AddCell(celdCC47);
                //---

                //---
                PdfPCell celdC47 = new PdfPCell(new Phrase("1", letraTabla));
                celdC47.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC47);

                PdfPCell celdC48 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el socio, si éstos son el resultado de interrupciones de los " +
                                                           "servicios financieros, de electricidad, mala manipulación, uso indebido y las demas que se " +
                                                           "establezcan en este acuerdo. ", letraTabla));
                celdC48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC48.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC48);
                //---

                //---
                PdfPCell celdC49 = new PdfPCell(new Phrase("2", letraTabla));
                celdC49.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC49.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC49);

                PdfPCell celdC50 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraTabla));
                celdC50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC50);
                //---

                //---
                PdfPCell celdC51 = new PdfPCell(new Phrase("3", letraTabla));
                celdC51.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC51.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC51);

                PdfPCell celdC52 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones " +
                                                           "del socio que hayan sido procesadas basadas en datos incorrectos incompletos, " +
                                                           "errados o que de alguna forma resulten equivocos. ", letraTabla));
                celdC52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC52.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC52);
                //---

                //---
                PdfPCell celdC53 = new PdfPCell(new Phrase("4", letraTabla));
                celdC53.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC53.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC53);

                PdfPCell celdC54 = new PdfPCell(new Phrase("Por las acciones realizadas, uso indebido , pérdida o robo de la ID y/o contraseñas " +
                                                           "de personas no autorizadas. ", letraTabla));
                celdC54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC54.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC54);
                //---

                //---
                PdfPCell celdC55 = new PdfPCell(new Phrase("5", letraTabla));
                celdC55.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC55.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC55);

                PdfPCell celdC56 = new PdfPCell(new Phrase("Por pérdida o daño por mala manipulación de los servicios electrónicos.", letraTabla));
                celdC56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC56.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab6.AddCell(celdC56);

                Doc.Add(tab6);

                PdfPTable tab7 = new PdfPTable(2);
                tab7.WidthPercentage = 100;
                tab7.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab7 = new float[] { .01f, .3f };
                tab7.SetWidths(widthTab7);
                tab7.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC57 = new PdfPCell(new Phrase("\nDECIMA TERCERA: ACUERDO DE LAS PARTES", letraTablaTit));
                celdCC57.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC57.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC57.Colspan = 2;
                tab7.AddCell(celdCC57);
                //---

                //---
                PdfPCell celdC57 = new PdfPCell(new Phrase("1", letraTabla));
                celdC57.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC57.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab7.AddCell(celdC57);

                PdfPCell celdC58 = new PdfPCell(new Phrase("El socio se compromete a hacer uso correcto del sistema de  web transaccional y App, " +
                                                           "para así disminuir los riesgos de interacciones ilegítima, ilegales o fraudulentas.", letraTabla));
                celdC58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC58.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab7.AddCell(celdC58);
                //---

                //---
                PdfPCell celdC59 = new PdfPCell(new Phrase("2", letraTabla));
                celdC59.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC59.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab7.AddCell(celdC59);

                PdfPCell celdC60 = new PdfPCell(new Phrase("El socio  reconoce que CREA no tiene la obligación de investigar sobre la manipulación " +
                                                           "de contraseñas o usuarios realizados con la id o contraseña del el /ella, tampoco sobre " +
                                                           "transacciones u operaciones realizadas.", letraTabla));
                celdC60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC60.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab7.AddCell(celdC60);
                //---

                //---
                PdfPCell celdC61 = new PdfPCell(new Phrase("3", letraTabla));
                celdC61.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC61.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab7.AddCell(celdC61);

                PdfPCell celdC62 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes " +
                                                           "en caso de que el socio incumpla el presente acuerdo o vulnere los derechos de CREA.", letraTabla));
                celdC62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC62.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab7.AddCell(celdC62);

                Doc.Add(tab7);

                PdfPTable tab8 = new PdfPTable(2);
                tab8.WidthPercentage = 100;
                tab8.TotalWidth = page.Width - 100;
                //tab1.HorizontalAlignment = 1;
                float[] widthTab8 = new float[] { .01f, .3f };
                tab8.SetWidths(widthTab8);
                tab8.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdCC63 = new PdfPCell(new Phrase("\nDECIMA CUARTA: DECLARACIÓN DEL SOCIO", letraTablaTit));
                celdCC63.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCC63.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCC63.Colspan = 2;
                tab8.AddCell(celdCC63);
                //---

                //---
                PdfPCell celdC63 = new PdfPCell(new Phrase("1", letraTabla));
                celdC63.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC63.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab8.AddCell(celdC63);

                PdfPCell celdC64 = new PdfPCell(new Phrase("Declara que ha sido instruido sobre el manejo de los servicios electrónicos que se encuentran a su disposición. ", letraTabla));
                celdC64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC64.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab8.AddCell(celdC64);
                //---

                //---
                PdfPCell celdC65 = new PdfPCell(new Phrase("2", letraTabla));
                celdC65.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC65.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab8.AddCell(celdC65);

                PdfPCell celdC66 = new PdfPCell(new Phrase("El socio reconoce que entiende todas las seguridades que ofrece CREA al manipular dichos servicios electrónicos. ", letraTabla));
                celdC66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC66.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab8.AddCell(celdC66);
                //---

                //---
                PdfPCell celdC67 = new PdfPCell(new Phrase("2", letraTabla));
                celdC67.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdC67.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab8.AddCell(celdC67);

                PdfPCell celdC68 = new PdfPCell(new Phrase("El socio (a), acepta irrevocablemente que todas las instrucciones impartidas a través de los medios " +
                                                           "electrónicos y físicos, bajo su identificación y clave proporcionada por CREA, son emitidos por él y de su exclusiva responsabilidad.", letraTabla));
                celdC68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC68.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab8.AddCell(celdC68);

                Doc.Add(tab8);


                PdfPTable tab9 = new PdfPTable(1);
                tab9.WidthPercentage = 100;
                tab9.TotalWidth = page.Width - 100;
                float[] widthTab9 = new float[] { .3f };
                tab9.SetWidths(widthTab9);
                tab9.SpacingBefore = 5;
                //---

                //---
                PdfPCell celdC69 = new PdfPCell(new Phrase("\nDÉCIMA QUINTA: LAVADO DE ACTIVOS", letraTablaTit));
                celdC69.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC69.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC69);

                PdfPCell celdC70 = new PdfPCell(new Phrase("El socio declara que todas las operaciones y trasferencias enviadas y recibidas proviene de origen " +
                                                           "lícito y de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, " +
                                                           "transporte o tráfico ilícito de sustancias estupefacientes psicotrópicas o delitos tipificados en la " +
                                                           "ley para reprimir el Lavado de Activos o delitos que estuvieran tipificados en el Código Orgánico Integral " +
                                                           "Penal. El socio declara que tiene pleno y claro conocimiento de la normativa vigente que regula el sigilo " +
                                                           "y las responsabilidades civiles y penales que se deriven del Lavado de Activos.", letraTabla));
                celdC70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC70.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC70);
                //---

                //---
                PdfPCell celdC71 = new PdfPCell(new Phrase("\nDÉCIMA SEXTA: CONTROVERSIAS", letraTablaTit));
                celdC71.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC71.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC71);

                PdfPCell celdC72 = new PdfPCell(new Phrase("Las controversias o diferencias derivadas de la ejecución de este convenio, que no " +
                                                           "puedan ser resueltas por mutuo acuerdo, serán sometidas en los cendtros de mediación o " +
                                                           "arbitraje de la Cámara de Producción del Azuay", letraTabla));
                celdC72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC72.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC72);
                //---

                //---
                PdfPCell celdC73 = new PdfPCell(new Phrase("\nDECIMA SEPTIMA: RATIFICACIÓN", letraTablaTit));
                celdC73.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC73.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC73);

                PdfPCell celdC74 = new PdfPCell(new Phrase("El socio acepta y se ratifica en el contenido de este instrumento electrónico por convenir a sus intereses.", letraTabla));
                celdC74.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC74.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC74);

                PdfPCell celdC75 = new PdfPCell(new Phrase("\n\nEl socio declara que ha sido informado y conoce claramente las condiciones del producto solicitado, las mismas que " +
                                                           "de manera libre y voluntaria acepta y autoriza en su totalidad."
                                                           + "\n\n\n\n\n", letraTabla));
                celdC75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdC75.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tab9.AddCell(celdC75);

                Doc.Add(tab9);

                Doc.Close(); sRuta = fic;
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
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de Imprimir el comprobante." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
            }
        }

        private void FirmarDocumento(string sCodigoFondoSmart, string sCodigoSocio, string sNombreDocumento, string sRuta, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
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
                byte[] picArray1 = System.IO.File.ReadAllBytes(sRuta);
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

                string sParametroCorreo = "&emailEmpresa=" + sCorreoFirma + "&emailEmpresaCopia=" + sCopiaCorreoFirma;

                string sUrl = sDireccionIP + "?cedula=" + sNumeroCedula + "&email=" + sEmail + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&ciudad=" + sCiudad + "&pais=" + sPais + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario
                    + "&provincia=" + sProvincia + "&generaFirma=" + "1" + "&nomFirma=" + "" + "&pass=" + "" + sParametroCorreo + "&idFirmanteEmpresa=" + "";

                clsCertificadoElectronico.subirDocumento(sUrl, picArray1, out sDocumentoFirmado, out sPVError);
                if (sPVError.Length == 0)
                {
                    var respuestaFirma = sDocumentoFirmado;
                    string errorFirma = "";
                    if (!clsUtilitariosFirma.IsDocSigned(sUrl, respuestaFirma, out errorFirma))
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = errorFirma;
                        sRespuesta.TipoError = "ERROR AL FIRMAR DOCUMENTO";
                        log.Error("Documento Fondo Smart " + Convert.ToBase64String(picArray1) + " # " + sCodigoSocio);
                        log.Error("Error Firma FondoSmart despues de subir Url=" + sUrl + "# " + sCodigoSocio);
                        return;
                    }

                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sDocumentoFirmado);
                    sDocumentoFirmado = entity.resp;
                    string sNomFirma = entity.nomFirma;
                    string sPass = entity.pass;

                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    smart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    bool grabarDocs = smart.GrabarDocumentosFirmadosFondoSmart(sCodigoFondoSmart, sDocumentoFirmado, out sPVError, out sError);

                    if (grabarDocs)
                    {
                        if (sPVError.Length != 0)
                        {
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = sPVError;
                            sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                            return;
                        }
                    }
                    else
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                        return;
                    }

                    // Envia correo de notificación

                    string sAsunto, sCuerpo, sMensajeError;

                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsAhorroSmart smartCorreo = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsDatosEmail = smartCorreo.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=12", out sError);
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
                    sCuerpo = sCuerpo.Replace("pv_titulo", "Contrato Fondo Smart");

                    var notificacionApp = new NotificacionEmailContrato();

                    // Correo de respaldo productosmart@crea.fin.ec
                    notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec",
                                               dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                               dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Contrato Fondo Smart",
                                               sCuerpo, sDocumentoFirmado, out sMensajeError);
                }
                else
                {
                    sRespuesta.TipoError = "ERROR : FIRMA PAGARE";
                    sRespuesta.DescripcionError = mensajeErrorFirma;
                    sRespuesta.CodigoError = "2";
                    log.Error("Documento Fondo Smart " + Convert.ToBase64String(picArray1) + " # " + sCodigoSocio);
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

        private string CleanString(string str)
        {
            return Regex.Replace(str, @"[^0-9A-Za-z]", "", RegexOptions.None);
        }

        public void GenerarDocumentoQr(string sCodigoSocio, string sCodigoFondoSmart, string host, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";

            ImprimirDocumentoQR(sCodigoFondoSmart, out string sNombreDocumento, out string sRuta, out string sDocumentoSinFirma, out sRespuesta);
            if (sRespuesta.CodigoError == "0")
            {
                FirmarDocumentoQr(sCodigoFondoSmart, sCodigoSocio, sNombreDocumento, sDocumentoSinFirma, host, out sDocumentoFirmado, out sRespuesta);
            }
        }

        private void FirmarDocumentoQr(string sCodigoFondoSmart, string sCodigoSocio, string sNombreDocumento, string sDocumentoSinFirma, string host, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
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
                        descripcion_documento = "CONTRATO FONDO SMART"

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
                        sRespuesta.DescripcionError = errorFirma;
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
                            sRespuesta.DescripcionError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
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
                    DataSet dsDatosEmail = smartCorreo.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=12", out sError);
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
                    sCuerpo = sCuerpo.Replace("pv_titulo", "Contrato Fondo Smart");

                    var notificacionApp = new NotificacionEmailContrato();

                    // Correo de respaldo productosmart@crea.fin.ec
                    notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec",
                                               dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                               dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Contrato Fondo Smart",
                                               sCuerpo, sDocumentoFirmado, out sMensajeError);
                }
                else
                {
                    sRespuesta.TipoError = "ERROR : FIRMA PAGARE";
                    sRespuesta.DescripcionError = "ERROR : FIRMA QR";
                    sRespuesta.CodigoError = "2";
                    //log.Error("Documento Fondo Smart " + sDocumentoSinFirma + " # " + sCodigoSocio);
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
