using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;

namespace CapaDatosDocumentos
{
    public class TerminosCondicionesPagosCredito
    {
        private readonly long _numeroCredito;
        private readonly string _fechaCredito;
        private readonly string _fechaSolicitudCredito;
        private readonly string _nombresPersonaPaga;
        private readonly string _apellidosPersonaPaga;
        private readonly string _idPersonaPaga;
        private readonly decimal _ahorroEncaje;
        private readonly decimal _valorAnticipo;

        public TerminosCondicionesPagosCredito(
            long numeroCredito, 
            string fechaCredito, 
            string fechaSolicitudCredito,
            string nombresPersonaPaga,
            string apellidosPersonaPaga,
            string idPersonaPaga,
            decimal ahorroEncaje,
            decimal valorAnticipo
        )
        {
            _numeroCredito = numeroCredito;
            _fechaCredito = fechaCredito;
            _fechaSolicitudCredito = fechaSolicitudCredito;
            _nombresPersonaPaga = nombresPersonaPaga;
            _apellidosPersonaPaga = apellidosPersonaPaga;
            _idPersonaPaga = idPersonaPaga;
            _ahorroEncaje = ahorroEncaje;
            _valorAnticipo = valorAnticipo;
        }

        /// <summary>
        /// Retorna el documento pdf en base64, si ocurrio un error retorna una cadena vacia
        /// </summary>
        /// <returns></returns>
        public string GenerarTerminosAnticipoCuotas()
        {
            string base64Pdf = string.Empty;
            Document Doc = null;
            string fichero = string.Empty;

            try
            {
                fichero = ArmarRutaFichero(false);

                Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Walter Acevedo");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                Doc.SetMargins(80.0f, 80.0f, 150.0f, 50f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                //PDFFooterPagosCred pdf = new PDFFooterPagosCred();
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fichero, FileMode.Create));

                //pdf.sRutaEncabezado = @"\Images\pagosCredito\header.png";
                //pdf.sRutaPiePagina = @"\Images\pagosCredito\footer.png";

                //writer.PageEvent = pdf;

                Doc.Open();

                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font letraNegrita = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraTitulo = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);

                iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
                        ("\n" + "SOLICITUD DE ADELANTO DE CUOTAS DE CRÉDITO", letraTitulo);
                iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
                p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p1.Add(c1);
                Doc.Add(p1);

                PdfPTable tCabecera = new PdfPTable(2);
                tCabecera.WidthPercentage = 100;
                tCabecera.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                float[] widthsCabecera = new float[] { .6f, .3f, };
                tCabecera.SetWidths(widthsCabecera);
                tCabecera.SpacingBefore = 20f;

                PdfPCell celDO1 = new PdfPCell(new Phrase("GERENTE GENERAL CREA LTDA", letraNormal));
                celDO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDO1.PaddingBottom = 5f;
                celDO1.HorizontalAlignment = Element.ALIGN_LEFT;
                //celDO1.BorderColor = new BaseColor(System.Drawing.Color.Green);
                //celDO1.Border = 1;
                tCabecera.AddCell(celDO1);

                PdfPCell celDO2 = new PdfPCell(new Phrase("Fecha: " + _fechaSolicitudCredito, letraNormal));
                celDO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDO2.PaddingBottom = 5f;
                celDO2.HorizontalAlignment = Element.ALIGN_LEFT;
                //celDO2.BorderColor = new BaseColor(System.Drawing.Color.Red);
                //celDO2.Border = 1;
                tCabecera.AddCell(celDO2);

                Doc.Add(tCabecera);

                Paragraph p2 = new Paragraph();
                p2.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                p2.Add(new Chunk("Por medio del presente yo ", letraNormal));
                p2.Add(new Chunk(_apellidosPersonaPaga, letraNegrita));
                p2.Add(new Chunk(". Socio de la Cooperativa de Ahorro y Crédito CREA Ltda., solicito realizar el pago anticipado de $" + _valorAnticipo.ToString("#####0.00") + " a mi crédito N° " + _numeroCredito + " que mantengo en la institución.", letraNormal));
                p2.SpacingBefore = 10f;
                Doc.Add(p2);

                Paragraph p3 = new Paragraph();
                p3.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p3.Add(new Chunk("Atentamente,", letraNormal));
                p3.SpacingBefore = 10f;
                Doc.Add(p3);

                Paragraph p4 = new Paragraph();
                p4.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p4.Add(new Chunk(_nombresPersonaPaga + " " + _apellidosPersonaPaga, letraNegrita));
                Doc.Add(p4);

                Paragraph p5 = new Paragraph();
                p5.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p5.Add(new Chunk("ID: " + _idPersonaPaga, letraNegrita));
                Doc.Add(p5);

                Doc.Close();
                byte[] picArray1 = File.ReadAllBytes(fichero);
                base64Pdf = Convert.ToBase64String(picArray1);
            }
            catch(Exception ex)
            {
                base64Pdf = "";
            }
            finally
            {
                if(Doc != null)
                {
                    if (Doc.IsOpen())
                    {
                        Doc.Close();                        
                    }
                }
            }

            return base64Pdf;
        }

        /// <summary>
        /// Retorna el documento pdf en base64, si ocurrio un error retorna una cadena vacia
        /// </summary>
        /// <returns></returns>
        public string GenerarTerminosPrecancelacion()
        {
            string base64Pdf = string.Empty;
            Document Doc = null;
            string fichero = string.Empty;

            try
            {
                fichero = ArmarRutaFichero(true);

                Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Walter Acevedo");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                Doc.SetMargins(80.0f, 80.0f, 150.0f, 50f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                //PDFFooterPagosCred pdf = new PDFFooterPagosCred();
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fichero, FileMode.Create));

                //pdf.sRutaEncabezado = @"\Images\pagosCredito\header.png";
                //pdf.sRutaPiePagina = @"\Images\pagosCredito\footer.png";

                //writer.PageEvent = pdf;
                Doc.Open();

                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font letraNegrita = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraTitulo = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);

                iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
                        ("\n" + "SOLICITUD DE PRECANCELACIÓN DE CRÉDITO", letraTitulo);
                iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
                p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p1.Add(c1);
                Doc.Add(p1);

                PdfPTable tCabecera = new PdfPTable(2);
                tCabecera.WidthPercentage = 100;
                tCabecera.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                float[] widthsCabecera = new float[] { .6f, .3f, };
                tCabecera.SetWidths(widthsCabecera);
                tCabecera.SpacingBefore = 20f;

                PdfPCell celDO1 = new PdfPCell(new Phrase("GERENTE GENERAL CREA LTDA", letraNormal));
                celDO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDO1.PaddingBottom = 5f;
                celDO1.HorizontalAlignment = Element.ALIGN_LEFT;
                //celDO1.BorderColor = new BaseColor(System.Drawing.Color.Green);
                //celDO1.Border = 1;
                tCabecera.AddCell(celDO1);

                PdfPCell celDO2 = new PdfPCell(new Phrase("Fecha: " + _fechaSolicitudCredito, letraNormal));
                celDO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDO2.PaddingBottom = 5f;
                celDO2.HorizontalAlignment = Element.ALIGN_LEFT;
                //celDO2.BorderColor = new BaseColor(System.Drawing.Color.Red);
                //celDO2.Border = 1;
                tCabecera.AddCell(celDO2);

                Doc.Add(tCabecera);

                Paragraph p2 = new Paragraph();
                p2.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                p2.Add(new Chunk("Por medio del presente yo ", letraNormal));
                p2.Add(new Chunk(_apellidosPersonaPaga + " " + _nombresPersonaPaga + " ", letraNegrita));
                p2.Add(new Chunk("ante usted, solicito la pre-cancelación del crédito (s) N°", letraNormal));
                p2.Add(new Chunk(_numeroCredito + " ", letraNegrita));
                p2.Add(new Chunk("otorgado en la fecha ", letraNormal));
                p2.Add(new Chunk(_fechaCredito + " ", letraNegrita));
                p2.Add(new Chunk("que mantengo en esta institución, además solicito la devolución (en caso de tenerlas), de los valores correspondientes a Ahorro Encaje por $ ", letraNormal));
                p2.Add(new Chunk(_ahorroEncaje.ToString("#####0.00"), letraNegrita));
                p2.Add(new Chunk(".", letraNormal));
                p2.SpacingBefore = 10f;
                Doc.Add(p2);

                Paragraph p3 = new Paragraph();
                p3.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p3.Add(new Chunk("Atentamente,", letraNormal));
                p3.SpacingBefore = 10f;
                Doc.Add(p3);

                Paragraph p4 = new Paragraph();
                p4.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p4.Add(new Chunk(_nombresPersonaPaga + " " + _apellidosPersonaPaga, letraNegrita));
                Doc.Add(p4);

                Paragraph p5 = new Paragraph();
                p5.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p5.Add(new Chunk("ID: " + _idPersonaPaga, letraNegrita));
                Doc.Add(p5);

                Doc.Close();
                byte[] picArray1 = File.ReadAllBytes(fichero);
                base64Pdf = Convert.ToBase64String(picArray1);
            }
            catch (Exception ex)
            {
                base64Pdf = string.Empty;
            }
            finally
            {
                if (Doc != null)
                {
                    if (Doc.IsOpen())
                    {
                        Doc.Close();
                    }
                }
            }

            return base64Pdf;
        }
        

        private string ArmarRutaFichero(bool precancelacion)
        {
            if (precancelacion)
            {
                return @"C:\temp\TerminosPrecancelaCred_" + _numeroCredito + "_" + _fechaSolicitudCredito.Replace("/", "") + ".pdf";
            }

            return @"C:\temp\TerminosAnticipoCuotasCred_" + _numeroCredito + "_" + _fechaSolicitudCredito.Replace("/", "") + ".pdf";
        }
    }
}
