using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HtmlAgilityPack;
using SelectPdf;
using QRCoder;
using System.Drawing.Imaging;
using System.Xml;
using Newtonsoft.Json;
using CapaDatos;
using System.Data.SqlClient;
using System.Windows;

namespace CapaDeDatosReimpresionComprobantes
{
    public class ComprobantePagoServiciosPDF
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        string[] datosConexionBD = new string[3];

        public void Conexion()
        {
            /*
             * datosConexionBD[0] --> sUsuario
             * datosConexionBD[1] --> sContrasena
             * datosConexionBD[2] --> sServer
             */
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
        }

        public byte[] generatePdf(string codigoCliente, string cliente, string titularCta, string plataforma, string subtotal,
                                         string comision, string total, string fpago, string detallePago, string canal, string nroAutorizacion, string codigoMovimiento)
        {
            CultureInfo cultures = new CultureInfo("en-US");
            try
            {
                string tipoPago;
                if (plataforma == "M" || plataforma == "W" || plataforma == "A")
                    tipoPago = "DÉBITO A LA CUENTA";
                else
                    tipoPago = "EFECTIVO";

                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobantePagosServicios.html";

                if (Directory.Exists(dir))
                {
                    //--Cambio para agregar número autorización MCUENCA
                    string[] arrayCodCliente = codigoCliente.Split(new char[] { '/' });
                    bool mcuenca = false;
                    bool emov = false;

                    //--Se carga la plantilla [ComprobantePagoServicios.html] para modificar su estructura.
                    HtmlDocument htmlDocPS = new HtmlDocument();
                    htmlDocPS.Load(comprobanteTemplate);

                    //--Si existe el campo Numero Autorización MCUENCA lo elimina
                    var trAut = htmlDocPS.GetElementbyId("autmcuenca");
                    if (trAut != null && trAut.HasAttributes)
                        trAut.Remove();

                    if (arrayCodCliente[0].Trim().Equals("MCUENCA"))
                    {
                        //--Agrego campo Numero Autorización MCUENCA
                        mcuenca = true;
                        var htmlTable = htmlDocPS.DocumentNode.SelectSingleNode("//table");
                        HtmlNode refChild = htmlTable.ChildNodes[1];

                        string trAutMcuenca = "<tr id=\"autmcuenca\"><th class = \"left th-header\">N.Aut.Municipal:</th><td class=\"left\">[autmcuenca]</td></tr>";
                        HtmlNode newChild = HtmlNode.CreateNode(trAutMcuenca);

                        htmlTable.InsertAfter(newChild, refChild);
                        //trAut.AddClass("display: none");
                    }
                    else
                    {
                        mcuenca = false;
                    }

                    //--Si existe el campo Tipo de Servicio EMOV lo elimina
                    var tipoServicioEmov = htmlDocPS.GetElementbyId("tipoServicioEmov");
                    if (tipoServicioEmov != null && tipoServicioEmov.HasAttributes)
                        tipoServicioEmov.Remove();

                    if (arrayCodCliente[0].Trim().Equals("EMOV"))
                    {
                        //--Agrego campo Tipo de Servicio EMOV
                        emov = true;
                        var htmlTable = htmlDocPS.DocumentNode.SelectSingleNode("//table");
                        HtmlNode refChild = htmlTable.ChildNodes[12];//Indica en que posicion se va a ubicar el nuevo elemento

                        string servicioEmov = "<tr id=\"tipoServicioEmov\"><th class = \"left th-header\">Tipo de Servicio:</th><td class=\"left\">[tipoServicioEmov]</td></tr>";
                        HtmlNode newChild = HtmlNode.CreateNode(servicioEmov);

                        htmlTable.InsertAfter(newChild, refChild);
                        //trAut.AddClass("display: none");
                    }
                    else
                    {
                        emov = false;
                    }

                    //Guarda los cambios de la plantilla
                    htmlDocPS.Save(comprobanteTemplate);

                    //--Se lee la plantilla [ComprobantePagoServicios.html] para reemplazar los campos
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var sr = new StreamReader(fs, Encoding.UTF8);
                    string templatePagoServicios = sr.ReadToEnd();

                    //--Si es Municipio de Cuenca se agrega Número de Autorización
                    if (mcuenca)
                        templatePagoServicios = templatePagoServicios.Replace("[autmcuenca]", nroAutorizacion);

                    templatePagoServicios = templatePagoServicios.Replace("[codigo]", codigoCliente);
                    templatePagoServicios = templatePagoServicios.Replace("[cliente]", titularCta);
                    templatePagoServicios = templatePagoServicios.Replace("[titularCuenta]", cliente);
                    templatePagoServicios = templatePagoServicios.Replace("[tipoPago]", tipoPago);
                    templatePagoServicios = templatePagoServicios.Replace("[fechaPago]", fpago);
                    templatePagoServicios = templatePagoServicios.Replace("[canal]", canal);

                    //--Si es EMOV se agrega Tipo de Servicio
                    if (emov)
                    {
                        Conexion();
                        clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        string serviciosEmov = prc.ObtenerServiciosPagadosEMOV(codigoMovimiento) ?? "ND";

                        templatePagoServicios = templatePagoServicios.Replace("[tipoServicioEmov]", serviciosEmov);
                    }

                    templatePagoServicios = templatePagoServicios.Replace("[vservicio]", Convert.ToDouble(subtotal, cultures).ToString("###,##0.00"));
                    templatePagoServicios = templatePagoServicios.Replace("[vcomision]", Convert.ToDouble(comision, cultures).ToString("###,##0.00"));
                    templatePagoServicios = templatePagoServicios.Replace("[vtotal]", Convert.ToDouble(total, cultures).ToString("###,##0.00"));

                    fs.Close();

                    // instantiate a html to pdf converter object
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    //--Tamaño página
                    htmlToPdf.Options.PdfPageSize = PdfPageSize.A4;
                    htmlToPdf.Options.PdfPageOrientation = PdfPageOrientation.Landscape;

                    htmlToPdf.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    //htmlToPdf.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;

                    //--Margenes
                    htmlToPdf.Options.MarginTop = 0;
                    htmlToPdf.Options.MarginRight = 0;
                    htmlToPdf.Options.MarginBottom = 0;
                    htmlToPdf.Options.MarginLeft = 0;

                    //--Estilos Footer
                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 80;

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    footerHtml.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);

                    // create a new pdf document converting an url
                    SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(templatePagoServicios);

                    byte[] fileContents = null;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        doc.Save(stream);
                        fileContents = stream.ToArray();
                        doc.Close();
                    }

                    return fileContents;
                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }
        }

        public static byte[] generatePdfVehiculos(string codigoCliente, string cliente, string titularCta, string plataforma, string subtotal, string comision, string total, string fpago, string detallePago, string canal, string nroAutorizacion, string xml_reply_pagos)
        {
            CultureInfo cultures = new CultureInfo("en-US");
            try
            {
                string tipoPago;
                if (plataforma == "M" || plataforma == "W" || plataforma == "A" || plataforma == "ANDROID" || plataforma == "IOS")
                    tipoPago = "DÉBITO A LA CUENTA";
                else
                    tipoPago = "EFECTIVO";

                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobantePagoMatricula.html";

                if (Directory.Exists(dir))
                {
                    bool isWellFormed = false;
                    string xml = xml_reply_pagos;

                    var xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(xml);
                    if (isWellFormed)
                    {
                        xmlDocument.RemoveChild(xmlDocument.FirstChild);
                    }

                    var serializedXmlNode = JsonConvert.SerializeXmlNode(
                                xmlDocument,
                                Newtonsoft.Json.Formatting.Indented,
                                true
                                );

                    var theDesiredObject = JsonConvert.DeserializeObject<PagoXml>(serializedXmlNode);
                    //--Se lee la plantilla [ComprobantePagoServicios.html] para reemplazar los campos
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var sr = new StreamReader(fs, Encoding.UTF8);
                    string templatePagoServicios = sr.ReadToEnd();
                    templatePagoServicios = templatePagoServicios.Replace("[fechaPago]", fpago);
                    templatePagoServicios = templatePagoServicios.Replace("[canal]", canal);

                    int cont = 0;
                    foreach (String linea in theDesiredObject.RECIBO.LINEA)
                    {
                        log.Info("|LINEA...:" + cont + " |XML_PAGO_VEHICULAR_SRI...:" + linea);

                        if (linea.Trim().Contains("TIPO RECAUDACION:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[6]]", theDesiredObject.RECIBO.LINEA[6]);
                            string[] lineaTipoRecuadacion = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[TIPORECAUDACION]", "MATRICULACIÓN VEHICULAR");
                        }

                        if (linea.Trim().Contains("IDENTIFICACION:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[9]]", theDesiredObject.RECIBO.LINEA[9]);
                            string[] lineaIdentificacion = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[IDENTIFICACION]", lineaIdentificacion[1]);
                        }

                        if (linea.Trim().Contains("REFERENCIA:"))
                        {
                            //Para obtener la PLACA
                            string[] lineaReferecia = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[PLACA]", lineaReferecia[1]);
                        }

                        if (linea.Trim().Contains("NOMBRE:"))
                        {
                            string[] lineaNombre = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[cliente]", lineaNombre[1]);
                        }

                        if (linea.Trim().Contains("SRI:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[12]]", theDesiredObject.RECIBO.LINEA[12]);
                            string[] lineaAutSri = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[AUTSRI]", lineaAutSri[1]);
                        }

                        if (linea.Trim().Contains("CHASIS:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[10]]", theDesiredObject.RECIBO.LINEA[10]);
                            string[] lineaChasis = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[CHASIS]", lineaChasis[1]);
                        }

                        if (linea.Trim().Contains("AVALUO:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[11]]", theDesiredObject.RECIBO.LINEA[11]);
                            string[] lineaAvaluo = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[AVALUO]", lineaAvaluo[1]);
                        }

                        if (linea.Trim().Contains("TASAS ANT:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[16]]", theDesiredObject.RECIBO.LINEA[16]);
                            string[] lineaTasasAnt = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[TASAANT]", lineaTasasAnt[1]);
                        }

                        if (linea.Trim().Contains("IMPUESTO A LA PROPIEDAD:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[14]]", theDesiredObject.RECIBO.LINEA[14]);
                            string[] lineaImpuestoPropiedad = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[IMPUESTOPROPIEDAD]", lineaImpuestoPropiedad[1]);
                        }

                        if (linea.Trim().Contains("IMPUESTO RODAJE:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[LINEA[15]]", theDesiredObject.RECIBO.LINEA[15]);
                            string[] lineaImpuestoRodaje = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[IMPUESTORODAJE]", lineaImpuestoRodaje[1]);
                        }

                        if (linea.Trim().Contains("VALOR TRANSACCION:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[vservicio]", theDesiredObject.RECIBO.LINEA[24]);
                            string[] lineaValorServicio = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[vservicio]", Convert.ToDouble(lineaValorServicio[1], cultures).ToString("###,##0.00"));
                        }

                        if (linea.Trim().Contains("COMISION:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[vcomision]", theDesiredObject.RECIBO.LINEA[25]);
                            string[] lineaValorComision = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[vcomision]", Convert.ToDouble(lineaValorComision[1], cultures).ToString("###,##0.00"));
                        }

                        if (linea.Trim().Contains("TOTAL:"))
                        {
                            //templatePagoServicios = templatePagoServicios.Replace("[vtotal]", theDesiredObject.RECIBO.LINEA[26]);
                            string[] lineaValorTotal = theDesiredObject.RECIBO.LINEA[cont].Split(':');
                            templatePagoServicios = templatePagoServicios.Replace("[vtotal]", Convert.ToDouble(lineaValorTotal[1], cultures).ToString("###,##0.00"));
                        }

                        cont++;
                    }

                    //--Si en la trama de Facilito no contiene información de TASAS ANT y IMPUESTO AL RODAJE
                    if (templatePagoServicios.Contains("[TASAANT]"))
                    {
                        templatePagoServicios = templatePagoServicios.Replace("[TASAANT]", "0.00");
                    }

                    if (templatePagoServicios.Contains("[IMPUESTORODAJE]"))
                    {
                        templatePagoServicios = templatePagoServicios.Replace("[IMPUESTORODAJE]", "0.00");
                    }

                    templatePagoServicios = templatePagoServicios.Replace("[tipoPago]", tipoPago);

                    ///Version anterior
                    //templatePagoServicios = templatePagoServicios.Replace("[LINEA[13]]", theDesiredObject.RECIBO.LINEA[13]);
                    // templatePagoServicios = templatePagoServicios.Replace("[codigo]", codigoCliente);
                    //templatePagoServicios = templatePagoServicios.Replace("[titularCuenta]", cliente);

                    fs.Close();

                    // instantiate a html to pdf converter object
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    //--Tamaño página
                    htmlToPdf.Options.PdfPageSize = PdfPageSize.A4;
                    htmlToPdf.Options.PdfPageOrientation = PdfPageOrientation.Landscape;

                    htmlToPdf.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    //htmlToPdf.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;

                    //--Margenes
                    htmlToPdf.Options.MarginTop = 0;
                    htmlToPdf.Options.MarginRight = 0;
                    htmlToPdf.Options.MarginBottom = 0;
                    htmlToPdf.Options.MarginLeft = 0;

                    //--Estilos Footer
                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 80;

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    footerHtml.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);

                    // create a new pdf document converting an url
                    SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(templatePagoServicios);

                    byte[] fileContents = null;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        doc.Save(stream);
                        fileContents = stream.ToArray();
                        doc.Close();
                    }

                    return fileContents;
                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }
        }

        public static byte[] generarPdfComprobanteTranvia(ComprobanteTranvia comprobanteTranvia)
        {
            // Generar codigo QR y transformar en base64


            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(comprobanteTranvia.qr, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            // this option will print a logo in the middle of the bar code
            //Bitmap qrCodeImage = qrCode.GetGraphic(20, Color.Black, Color.White, (Bitmap)Bitmap.FromFile("E:\\logo.png"));

            MemoryStream memoryStream = new MemoryStream();
            qrCodeImage.Save(memoryStream, ImageFormat.Png);

            // converting to base64
            memoryStream.Position = 0;
            byte[] byteBuffer = memoryStream.ToArray();

            memoryStream.Close();

            string base64String = Convert.ToBase64String(byteBuffer);
            byteBuffer = null;



            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\ComprobantesTransferenciasAPP\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobanteTranvia.html";

                if (Directory.Exists(dir))
                {
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    var sr = new StreamReader(fs, Encoding.UTF8);
                    string templateTransferencias = sr.ReadToEnd();

                    fs.Close();
                    CultureInfo cultures = new CultureInfo("en-US");

                    var imageQR = "<img width='200px' src='data:image/png;base64, " + base64String + "' />";

                    var tarifas = "";
                    for (int i = 0; comprobanteTranvia.tarifas.Count > i; i++)
                    {
                        tarifas = tarifas + "<p style='text-align: left;'>" + comprobanteTranvia.tarifas[i].tar_descripcion + " " + comprobanteTranvia.tarifas[i].tar_cantidad + "</p>";
                    }

                    templateTransferencias = templateTransferencias.Replace("[IMAGE_QR]", imageQR);
                    templateTransferencias = templateTransferencias.Replace("[FECHA_DESDE]", comprobanteTranvia.fechaDesde);
                    templateTransferencias = templateTransferencias.Replace("[FECHA_HASTA]", comprobanteTranvia.fechaHasta);
                    templateTransferencias = templateTransferencias.Replace("[TARIFAS]", tarifas);
                    templateTransferencias = templateTransferencias.Replace("[NUMERO_PASAJEROS]", comprobanteTranvia.totalTickets.ToString());
                    templateTransferencias = templateTransferencias.Replace("[TARIFAS]", tarifas);
                    templateTransferencias = templateTransferencias.Replace("[NUMERO_TICKET]", comprobanteTranvia.numeroTicket);
                    templateTransferencias = templateTransferencias.Replace("[MENSAJE_INFORMATIVO]", comprobanteTranvia.msgInfo);

                    // instantiate a html to pdf converter object
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    //--Tamaño página
                    htmlToPdf.Options.PdfPageSize = PdfPageSize.A4;
                    htmlToPdf.Options.PdfPageOrientation = PdfPageOrientation.Portrait;

                    htmlToPdf.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    //htmlToPdf.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;

                    //--Margenes
                    htmlToPdf.Options.MarginTop = 0;
                    htmlToPdf.Options.MarginRight = 0;
                    htmlToPdf.Options.MarginBottom = 0;
                    htmlToPdf.Options.MarginLeft = 0;

                    //--Estilos Footer
                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 60;

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    footerHtml.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);


                    // create a new pdf document converting an url
                    SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(templateTransferencias);

                    byte[] fileContents = null;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        doc.Save(stream);
                        fileContents = stream.ToArray();
                        doc.Close();
                    }

                    return fileContents;
                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }

        }



        public static byte[] generateTransferenciaPdf(string nomOrdenante, string ctaOrigen, string entidadOrigen, string nomBeneficiario, string ctaDestino, string entidadDestino,
                                                      string monto, string concepto, string fecha, string maquina)
        {
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobanteTransferencias.html";

                if (Directory.Exists(dir))
                {
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    var sr = new StreamReader(fs, Encoding.UTF8);
                    string templateTransferencias = sr.ReadToEnd();

                    fs.Close();
                    CultureInfo cultures = new CultureInfo("en-US");
                    templateTransferencias = templateTransferencias.Replace("[nombreOrdenante]", nomOrdenante);
                    templateTransferencias = templateTransferencias.Replace("[ctaOrigen]", ctaOrigen);
                    templateTransferencias = templateTransferencias.Replace("[entidadOrigen]", entidadOrigen);
                    templateTransferencias = templateTransferencias.Replace("[nombreBeneficiario]", nomBeneficiario);
                    templateTransferencias = templateTransferencias.Replace("[ctaDestino]", ctaDestino);
                    templateTransferencias = templateTransferencias.Replace("[entidadDestino]", entidadDestino);

                    templateTransferencias = templateTransferencias.Replace("[monto]", Convert.ToDouble(monto, cultures).ToString("###,##0.00"));
                    templateTransferencias = templateTransferencias.Replace("[concepto]", concepto);
                    templateTransferencias = templateTransferencias.Replace("[fecha]", fecha);
                    templateTransferencias = templateTransferencias.Replace("[maquina]", maquina);

                    // instantiate a html to pdf converter object
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    //--Tamaño página
                    htmlToPdf.Options.PdfPageSize = PdfPageSize.A4;
                    htmlToPdf.Options.PdfPageOrientation = PdfPageOrientation.Portrait;

                    htmlToPdf.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    //htmlToPdf.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;

                    //--Margenes
                    htmlToPdf.Options.MarginTop = 0;
                    htmlToPdf.Options.MarginRight = 0;
                    htmlToPdf.Options.MarginBottom = 0;
                    htmlToPdf.Options.MarginLeft = 0;

                    //--Estilos Footer
                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 60;

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    footerHtml.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);


                    // create a new pdf document converting an url
                    SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(templateTransferencias);

                    byte[] fileContents = null;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        doc.Save(stream);
                        fileContents = stream.ToArray();
                        doc.Close();
                    }

                    return fileContents;
                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }
        }

        public static byte[] generarPdfComprobanteApp(ComprobanteAppData comprobanteAppData)
        {
            try
            {
                //Obtener el HTML de la ruta almacenada
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\ComprobantesTransferenciasAPP\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobanteTransferenciasApp.html";
                var fecha = comprobanteAppData.fechaHora;

                if (Directory.Exists(dir))
                {
                    //Transformar el PDF
                    FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string templateTransferenciaInterna = stream.ReadToEnd();

                    var utilsRC = new clsUtilsReimpresionComprobantes();

                    // templateTransferenciaInterna = templateTransferenciaInterna.Replace("[VALOR]", valorTransferencia);


                    if (!string.IsNullOrEmpty(comprobanteAppData.header.code))
                    {
                        string headerWithCode = "<div class='txt'>" +
                                                    "<div class='field'>" +
                                                        "<h2>" + comprobanteAppData.title + "</h2>" +
                                                        "<div class='mensajeNComprobante'>" +
                                                            "<div class='mensaje' style='margin: 0 auto;'>" +
                                                                "<div align = 'center' >" +
                                                                    "<img width='12%' height='12%' src='https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/checkcoprobante.png'>" +
                                                                    "<h1 style = 'font-weight: 800; color: #142f47;' class='center'>" + comprobanteAppData.header.action + "</h1>" +
                                                                    "<h4 style = 'font-weight: 400; color: #8d8d8d;' class='center'>" + comprobanteAppData.header.name + "</h4>" +
                                                                    "<h1 style = 'font-weight: 800; font-size: 2rem; color: #142f47; padding-bottom: 1%;' class='center'>" + comprobanteAppData.header.value + "</h1>" +
                                                                "</div>" +
                                                            "</div>" +
                                                            "<h4 class='center' style='color: white; padding-bottom: 1.2%'>No. " + comprobanteAppData.header.code + "</h4>" +
                                                        "</div>" +
                                                    "</div>" +
                                                "</div>";
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[HEADER]", headerWithCode);
                    }
                    else
                    {
                        string headerWithOutCode = "<div class='txt'>" +
                                                    "<div class='field'>" +
                                                        "<h2>" + comprobanteAppData.title + "</h2>" +
                                                            "<div class='mensaje' style='margin: 0 auto;'>" +
                                                                "<div align = 'center' >" +
                                                                    "<img width='12%' height='12%' src='https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/checkcoprobante.png'>" +
                                                                    "<h1 style = 'font-weight: 800; color: #142f47;' class='center'>" + comprobanteAppData.header.action + "</h1>" +
                                                                    "<h4 style = 'font-weight: 400; color: #8d8d8d;' class='center'>" + comprobanteAppData.header.name + "</h4>" +
                                                                    "<h1 style = 'font-weight: 800; font-size: 2rem; color: #142f47; padding-bottom: 1%;' class='center'>" + comprobanteAppData.header.value + "</h1>" +
                                                                "</div>" +
                                                            "</div>" +
                                                    "</div>" +
                                                "</div>";
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[HEADER]", headerWithOutCode);
                    }

                    if (!string.IsNullOrEmpty(comprobanteAppData.fintech))
                    {
                        string fintechInmediato = "<div class='txt'>" +
                                                    "<div class='imagenFondo'>" +
                                                        "<img width = '100%' height='12%' src='https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/cuadromensaje.png'/>" +
                                                        "<span class='texto1'>Esta acreditación se hizo<br/> efectiva de forma<font color='#fac232'> INMEDIATA</font></span>" +
                                                        "<hr class='hrLine' width=50%>" +
                                                        "<span class='texto2'><em>Vive la verdadera experiencia<font color= '#258cd1ff'> FINTECH </font></em ></span>" +
                                                    "</div>" +
                                                "</div>";
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[FINTECH]", fintechInmediato);
                    }
                    else
                    {
                        string fintech = "<div class='txt'>" +
                                             "<div class='imagenFondo'>" +
                                                 "<img width = '100%' height='12%' src='https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/cuadromensaje.png'/>" +
                                                 "<span class='texto1'><em>Vive la verdadera experiencia<font color= '#fac232'>FINTECH</font></em></span>" +
                                             "</div >" +
                                         "</div>";
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[FINTECH]", fintech);
                    }

                    if (comprobanteAppData.origen != null)
                    {
                        string transferencia = "<div style = 'padding-right: 5%; padding-left: 5%;'>" +
                                                    "<img  src= 'https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/transferencia.png' width= '10%' height= '16%' style= 'position: absolute; transform: translate(24%, 2%)'>" +
                                                           "<div class='field-debito'>" +
                                                       "<div style= 'padding-left: 17%; padding-top: 8px;'>" +
                                                           "<h4 style='font-weight: 300; color: #8d8d8d;'>" + comprobanteAppData.origen.title + "</h4>" +
                                                           "<h3 style = 'font-weight: 700; color: #142f47;'>" + comprobanteAppData.origen.name + "</h3 >" +
                                                           "<h3 style='font-weight: 500; color: #142f47;'>" + comprobanteAppData.origen.textreferencia + "<font style= 'font-weight: 700;' color='#142f47'>" + utilsRC.emascararCuentas(comprobanteAppData.origen.valuereferencia) + "</font></h3>" +
                                                       "</div>" +
                                                   "</div>" +
                                                   "<div class='field-debito'>" +
                                                       "<div style= 'padding-left: 17%'>" +
                                                           "<h4 style='font-weight: 300; color: #8d8d8d;'>" + comprobanteAppData.destino.title + "</h4>" +
                                                           "<h3 style= 'font-weight: 700; color: #142f47;' >" + comprobanteAppData.destino.name + "</h3 >" +
                                                           "<h3 style='font-weight: 500; color: #142f47;'>" + comprobanteAppData.destino.institucion + "</h3>" +
                                                           "<h3 style= 'font-weight: 500; color: #142f47;' >" + comprobanteAppData.destino.textreferencia + "<font style='font-weight: 700;' color='#142f47'>" + utilsRC.emascararCuentas(comprobanteAppData.destino.valuereferencia) + "</font></h3>" +
                                                       "</div>" +
                                                   "</div>" +
                                               "</div>";
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[TRANSFERENCIA]", transferencia);
                    }
                    else
                    {
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[TRANSFERENCIA]", "");
                    }

                    if (comprobanteAppData.data != null)
                    {
                        if (comprobanteAppData.data.Count > 0)
                        {
                            List<string> dataValues = new List<string>();
                            string delim = ",";
                            for (int i = 0; i < comprobanteAppData.data.Count; i++)
                            {
                                dataValues.Add("<div style= 'padding-right: 5%; padding-left: 5%;'>" +
                                                 "<div class= 'field-debito' style='height: auto !important;'>" +
                                                     "<table>" +
                                                         "<tr style='height: 1px;'>" +
                                                              "<th style='text-align: left; font-weight: 600; color: #8d8d8d;'>" + comprobanteAppData.data[i].name + ":</th>" +
                                                              "<td style='text-align: right; font-weight: 800; color: #142f47'>" + comprobanteAppData.data[i].value + "</td>" +
                                                         "</tr>" +
                                                     "</table>" +
                                                 "</div>" +
                                             "</div>");
                            }

                            string dataValuesString = String.Join(delim, dataValues);
                            templateTransferenciaInterna = templateTransferenciaInterna.Replace("[MESSAGES]", dataValuesString.Replace(",", ""));
                        }
                        else
                        {
                            templateTransferenciaInterna = templateTransferenciaInterna.Replace("[MESSAGES]", "");
                        }
                    }
                    else
                    {
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[MESSAGES]", "");
                    }

                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[FECHA]", fecha);

                    //---Detalle Pago (Recaudaciones Varias)
                    if (comprobanteAppData.detallePago != null)
                    {
                        CultureInfo cultures = new CultureInfo("en-US");
                        if (comprobanteAppData.detallePago.Count > 0)
                        {
                            string detailPayment = @"<!-- <div style='page-break-after: always; margin-top: 5%'></div> -->
                                                    <div style='padding-right: 5%; padding-left: 5%;'>
                                                    <div class='field-debito' style='height: auto!important; '>
                                                        <p style='text-align: center; padding-top: 2%; padding-bottom: 2%; font-weight: 600; color: #142f47'>Detalle del Pago</p>
                                                        <table style = 'border: 1px solid gray; !important;'>
                                                            <thead>
                                                                <tr>
                                                                    <th style = 'background: #1277bd; color: white; width: 10px !important; border: 1px solid #f4f4f4; text-align: center' > Id </th>
                                                                    <th style = 'background: #1277bd; color: white; width: 0 !important; border: 1px solid #f4f4f4' > Concepto </th>
                                                                    <th style = 'background: #1277bd; color: white; width: 50px !important; border: 1px solid #f4f4f4' > Valor </th>
                                                                </tr>
                                                            </thead>
                                                            <tbody>";

                            for (int i = 0; i < comprobanteAppData.detallePago.Count; i++)
                            {
                                string valorPago = comprobanteAppData.detallePago[i].valor.ToString();
                                valorPago = valorPago.Replace(".", ",");
                                detailPayment += "<tr>" +
                                                    "<td style = 'text-align: center; border: 1px solid #f4f4f4; height: 30px;' >" + comprobanteAppData.detallePago[i].numeroCarga + "</td > " +
                                                    "<td style = 'text-align: center; border: 1px solid #f4f4f4; height: 30px;' >" + comprobanteAppData.detallePago[i].concepto + "</td> " +
                                                    "<td style = 'text-align: right; border: 1px solid #f4f4f4; height: 30px;' > $" + Convert.ToDouble(valorPago).ToString("###,##0.00") + "</td> " +
                                                 "</tr>";
                            }

                            detailPayment += @"</tbody>
                                                        </table>
                                                    </div>
                                                </div>";

                            templateTransferenciaInterna = templateTransferenciaInterna.Replace("[DETAILPAYMENT]", detailPayment);
                        }
                        else
                        {
                            templateTransferenciaInterna = templateTransferenciaInterna.Replace("[DETAILPAYMENT]", "");
                        }
                    }
                    else
                    {
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[DETAILPAYMENT]", "");
                    }

                    if (!string.IsNullOrEmpty(comprobanteAppData.observaciones))
                    {
                        string observaciones = "<div style= 'padding-right: 5%; padding-left: 5%;'>" +
                                                 "<div class= 'field-debito' style='height: auto !important;'>" +
                                                     "<table>" +
                                                         "<tr style='height: 1px;'>" +
                                                              "<th style='text-align: left; font-weight: 600; color: #8d8d8d;'>Observaciones: </th>" +
                                                              "<td style='text-align: right; font-weight: 800; color: #142f47'>" + comprobanteAppData.observaciones + "</td>" +
                                                         "</tr>" +
                                                     "</table>" +
                                                 "</div>" +
                                             "</div>";
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[OBSERVACIONES]", observaciones);
                    }
                    else
                    {
                        templateTransferenciaInterna = templateTransferenciaInterna.Replace("[OBSERVACIONES]", "");
                    }

                    fileStream.Close();

                    // Comvertir de HTML a PDF
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    //--Tamaño página
                    htmlToPdf.Options.PdfPageSize = PdfPageSize.A4;
                    htmlToPdf.Options.PdfPageOrientation = PdfPageOrientation.Portrait;

                    htmlToPdf.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    //htmlToPdf.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;

                    //--Margenes
                    htmlToPdf.Options.MarginTop = 0;
                    htmlToPdf.Options.MarginRight = 0;
                    htmlToPdf.Options.MarginBottom = 0;
                    htmlToPdf.Options.MarginLeft = 0;

                    //---Estilos Header
                    htmlToPdf.Options.DisplayHeader = true;
                    htmlToPdf.Header.DisplayOnFirstPage = true;
                    htmlToPdf.Header.DisplayOnOddPages = true;
                    htmlToPdf.Header.DisplayOnEvenPages = true;
                    htmlToPdf.Header.Height = 130;

                    //PdfHtmlSection headerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/header2.png");
                    PdfHtmlSection headerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/header.png");
                    headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    headerHtml.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Header.Add(headerHtml);

                    //--Estilos Footer
                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 60;

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    footerHtml.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);

                    PdfDocument doc = htmlToPdf.ConvertHtmlString(templateTransferenciaInterna);


                    byte[] fileContents = null;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        doc.Save(memoryStream);
                        fileContents = memoryStream.ToArray();
                        doc.Close();
                    }

                    return fileContents;

                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }

            }
            catch (Exception exc)
            {
                Trace.WriteLine("Directorio no existe " + exc);
                throw exc;
            }
        }



        public byte[] generatePdfSolicitudAtm(string numeroAutorizacion, string apellidosNombres, string identificacion, string valor, string fechahora, string fechahorafin)
        {

            CultureInfo cultures = new CultureInfo("en-US");
            if (string.IsNullOrEmpty(fechahora))
            {
                fechahora = DateTime.Now.ToString("yyyy/MM/dd");
            }

            try
            {
                string sql = @"select LUGAR_TRANSACCION 
                                FROM coopcrea.CAPTA_TRANSA_AUTORIZA_WEB 
                                WHERE NUMERO_AUTORIZACION=coopcrea.f_encripta_usuario(1, '{0}')";

                String sError;
                Conexion();
                clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsIdTC = prc.CargarDatosSql(String.Format(sql, numeroAutorizacion), out sError);

                String lugarT ="ATM";

                if (dsIdTC.Tables[0].Rows.Count > 0 )
                {
                     lugarT = dsIdTC.Tables[0].Rows[0]["LUGAR_TRANSACCION"].ToString();
                }

                //Obtener el HTML de la ruta almacenada
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\ComprobantesTransferenciasAPP\\";
                String dir = Path.GetDirectoryName(path);

                string comprobanteTemplate = dir + "\\ComprobanteSolicitudCajero.html";
                if (lugarT.Trim()== "VENTANILLA")
                {
                   comprobanteTemplate = dir + "\\ComprobanteSolicitudVentanilla.html";
                }

                if (Directory.Exists(dir))
                {
                    //Transformar el PDF
                    FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string templateTransferenciaInterna = stream.ReadToEnd();

                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[NUMERO_AUTORIZACION]", numeroAutorizacion);
                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[APELLIDOS_NOMBRE_DEBITO]", apellidosNombres);
                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[IDENTIFICACION]", identificacion);
                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[VALOR]", valor);
                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[FECHA]", fechahora);
                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("[FECHAFIN]", fechahorafin);


                    fileStream.Close();

                    // Combertir de HTML a PDF
                    HtmlToPdf htmlToPdf = new HtmlToPdf();
                    PdfDocument doc = htmlToPdf.ConvertHtmlString(templateTransferenciaInterna);

                    byte[] fileContents = null;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        doc.Save(memoryStream);
                        fileContents = memoryStream.ToArray();
                        doc.Close();
                    }

                    return fileContents;

                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }

            }
            catch (Exception exc)
            {
                Trace.WriteLine("Directorio no existe " + exc);
                throw exc;
            }
        }

        public static byte[] generatePdfContrato(string contrato)
        {

            try
            {
                //Obtener el HTML de la ruta almacenada
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ContratoGenerico.html";

                if (Directory.Exists(dir))
                {
                    //Transformar el PDF
                    FileStream fileStream = null;
                    fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string templateTransferenciaInterna = stream.ReadToEnd();

                    templateTransferenciaInterna = templateTransferenciaInterna.Replace("&CONTRATO&", contrato);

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

                    PdfDocument doc = htmlToPdf.ConvertHtmlString(templateTransferenciaInterna);

                    byte[] fileContents = null;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        doc.Save(memoryStream);
                        fileContents = memoryStream.ToArray();
                        doc.Close();
                    }

                    return fileContents;

                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }

            }
            catch (Exception exc)
            {
                Trace.WriteLine("Directorio no existe " + exc);
                throw exc;
            }
        }

    }
}

public class RECIBO
{
    public List<string> LINEA { get; set; }
}

public class PagoXml
{
    public RECIBO RECIBO { get; set; }
}
