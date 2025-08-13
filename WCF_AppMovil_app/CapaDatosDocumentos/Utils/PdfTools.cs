using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaDatosDocumentos.Utils
{
    public class PdfTools
    {    

        public static byte[] DataTableToBytesPdf(DataTable dt, string title)
        {
            Document document = new Document(PageSize.A4.Rotate(), 15, 15, 17, 17);
            Rectangle page = document.PageSize; //Obtenemos el tamaño total 
            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, ms);
            //MARCA DE AGUA
            PdfWriterEvents writerEvent = new PdfWriterEvents();
            writer.PageEvent = writerEvent;
            //NUMEROS DE PAGINA
            writer.PageEvent = new PdfFooter();
            document.Open();

            Font fontTitulo = FontFactory.GetFont(FontFactory.COURIER_BOLD, 12);
            Font fontCabecera = FontFactory.GetFont(FontFactory.COURIER_BOLD, 10, BaseColor.WHITE);
            Font fontContenido = FontFactory.GetFont(FontFactory.COURIER, 8);

            // IMAGEN Y TITULO
            PdfPTable tableCabecera = new PdfPTable(2);
            tableCabecera.WidthPercentage = 100;
            tableCabecera.TotalWidth = page.Width - 120;
            tableCabecera.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .6f };
            tableCabecera.SetWidths(widthstcab);
            tableCabecera.SpacingAfter = 5;
            //Imagen
            //Image imagen = Image.GetInstance(pathServer + @"/wwwroot/img/CreaLogo.png");
            //imagen.BorderWidth = 0;
            //imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            //float percentage = 0.0f;
            //percentage = 100 / imagen.Width;
            //imagen.ScalePercent(percentage * 100);
            //imagen.ScaleAbsolute(90, 48);

            //PdfPCell celdaImg = new PdfPCell((imagen));
            //celdaImg.BorderColor = BaseColor.WHITE;
            //celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
            //tableCabecera.AddCell(celdaImg);
            //Titulo
            PdfPTable tNomReporte = new PdfPTable(1);
            tNomReporte.WidthPercentage = 100;
            tNomReporte.HorizontalAlignment = 0;
            PdfPCell cel = new PdfPCell(new Phrase("\n" + title.ToUpper(), fontTitulo));
            cel.BorderColor = BaseColor.WHITE;
            cel.HorizontalAlignment = Element.ALIGN_LEFT;
            tableCabecera.AddCell(cel);
            document.Add(tableCabecera);
            //REPORTE
            float[] columnDefinitionSize = new float[dt.Columns.Count];

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                columnDefinitionSize.SetValue(2f, i);
            }

            IEnumerable<string> columnNames = dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName);

            PdfPTable table;
            table = new PdfPTable(columnDefinitionSize)
            {
                WidthPercentage = 100,
                HorizontalAlignment = 0
            };

            foreach (var item in columnNames)
            {
                PdfPCell celda = new PdfPCell(new Phrase(item, fontCabecera));
                celda.BorderColor = BaseColor.BLACK;
                celda.BackgroundColor = new BaseColor(0, 100, 191);
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(celda);
            }

            table.HeaderRows = 1;
            foreach (DataRow row in dt.Rows)
            {
                foreach (var item in columnNames)
                {
                    table.AddCell(new Phrase(row[item].ToString(), fontContenido));
                }
            }

            document.Add(table);
            document.Close();
            //document.CloseDocument();
            //document.Dispose();
            writer.Close();
            //writer.Dispose();
            byte[] getContent = ms.ToArray();
            return getContent;
        }

        private class PdfFooter : PdfPageEventHelper
        {
            // This is the contentbyte object of the writer
            PdfContentByte cb;
            // we will put the final number of pages in a template
            PdfTemplate template;
            // this is the BaseFont we are going to use for the header / footer
            BaseFont bf = null;
            // This keeps track of the creation time
            DateTime PrintTime = DateTime.Now;

            private string _Title;
            public string Title
            {
                get { return _Title; }
                set { _Title = value; }
            }

            private string _HeaderLeft;
            public string HeaderLeft
            {
                get { return _HeaderLeft; }
                set { _HeaderLeft = value; }
            }
            private string _HeaderRight;
            public string HeaderRight
            {
                get { return _HeaderRight; }
                set { _HeaderRight = value; }
            }
            private Font _HeaderFont;
            public Font HeaderFont
            {
                get { return _HeaderFont; }
                set { _HeaderFont = value; }
            }
            private Font _FooterFont;
            public Font FooterFont
            {
                get { return _FooterFont; }
                set { _FooterFont = value; }
            }

            // write on top of document
            public override void OnOpenDocument(PdfWriter writer, Document document)
            {
                try
                {
                    PrintTime = DateTime.Now;
                    bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    cb = writer.DirectContent;
                    template = cb.CreateTemplate(50, 50);
                }
                catch (DocumentException de)
                {
                }
                catch (System.IO.IOException ioe)
                {
                }

            }

            // write on start of each page
            public override void OnStartPage(PdfWriter writer, Document Doc)
            {

                base.OnStartPage(writer, Doc);
                Rectangle pageSize = Doc.PageSize;

                if (HeaderLeft + HeaderRight != string.Empty)
                {
                    PdfPTable HeaderTable = new PdfPTable(2);
                    HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    HeaderTable.TotalWidth = pageSize.Width - 80;
                    HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                    PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                    HeaderLeftCell.Padding = 5;
                    HeaderLeftCell.PaddingBottom = 8;
                    HeaderLeftCell.BorderWidthRight = 0;
                    HeaderTable.AddCell(HeaderLeftCell);
                    PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                    HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    HeaderRightCell.Padding = 5;
                    HeaderRightCell.PaddingBottom = 8;
                    HeaderRightCell.BorderWidthLeft = 0;
                    HeaderTable.AddCell(HeaderRightCell);
                    cb.SetRGBColorFill(0, 0, 0);
                    HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
                }
            }

            // write on end of each page
            int cont, suma;

            public override void OnEndPage(PdfWriter writer, Document Doc)
            {
                base.OnEndPage(writer, Doc);
                int pageN = writer.PageNumber;
                String text = "Pagina " + pageN + " de ";
                float len = bf.GetWidthPoint(text, 8);
                Rectangle pageSize = Doc.PageSize;
                cb.SetRGBColorFill(100, 100, 100);
                cb.BeginText();
                cb.SetFontAndSize(bf, 8);
                cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(10));
                cb.ShowText(text);
                cb.EndText();
                cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(10));

            }

            //write on close of document
            public override void OnCloseDocument(PdfWriter writer, Document document)
            {
                //base.OnCloseDocument(writer, document);
                base.OnCloseDocument(writer, document);
                template.BeginText();
                template.SetFontAndSize(bf, 8);
                template.SetTextMatrix(0, 0);
                template.ShowText("" + (writer.PageNumber - 1));
                template.EndText();

            }
        }

        private class PdfWriterEvents : IPdfPageEvent
        {
            string watermarkText = string.Empty;

            public PdfWriterEvents()
            {
                watermarkText = "COOP. CREA LTDA.";
            }

            public void OnOpenDocument(PdfWriter writer, Document document) { }
            public void OnCloseDocument(PdfWriter writer, Document document) { }
            public void OnStartPage(PdfWriter writer, Document document)
            {
                float fontSize = 60;
                float xPosition = 350;
                float yPosition = 270;
                float angle = 45;
                try
                {
                    PdfContentByte under = writer.DirectContentUnder;
                    BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.EMBEDDED);
                    under.BeginText();
                    under.SetColorFill(new BaseColor(237, 237, 237));
                    under.SetFontAndSize(baseFont, fontSize);
                    under.ShowTextAligned(PdfContentByte.ALIGN_CENTER, watermarkText, xPosition, yPosition, angle);
                    under.EndText();
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(ex.Message);
                }
            }
            public void OnEndPage(PdfWriter writer, Document document) { }
            public void OnParagraph(PdfWriter writer, Document document, float paragraphPosition) { }
            public void OnParagraphEnd(PdfWriter writer, Document document, float paragraphPosition) { }
            public void OnChapter(PdfWriter writer, Document document, float paragraphPosition, Paragraph title) { }
            public void OnChapterEnd(PdfWriter writer, Document document, float paragraphPosition) { }
            public void OnSection(PdfWriter writer, Document document, float paragraphPosition, int depth, Paragraph title) { }
            public void OnSectionEnd(PdfWriter writer, Document document, float paragraphPosition) { }
            public void OnGenericTag(PdfWriter writer, Document document, Rectangle rect, String text) { }
        }


    }
}
