using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosDocumentos
{
    public class PDFFooterTC : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string sRutaEncabezado;
        public string sRutaPiePagina;
        public string sTitulo;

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
        #endregion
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
            r2d2 rRuta = new r2d2();

            //********************DATOS CABECERA**********************************************
            //***Ruta del Encabezado 
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\Images\cabeceraPagare.jpg"), true);
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + sRutaEncabezado), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + sRutaEncabezado), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(2);
            head.TotalWidth = page.Width;
            //head.TotalWidth = page.Width / 8;

            imghead.Border = Rectangle.NO_BORDER;
            imghead.FixedHeight = 20;
            imghead.HorizontalAlignment = Element.ALIGN_LEFT;
            head.AddCell(imghead);

            //head.DefaultCell.Border = 0;
            //head.AddCell(new Paragraph());

            Font letraTitulos1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            PdfPCell celltit = new PdfPCell(new Phrase(sTitulo, letraTitulos1));
            celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celltit.HorizontalAlignment = Element.ALIGN_RIGHT;
            head.AddCell(celltit);


            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            
            head.TotalWidth = Doc.PageSize.Width - Doc.LeftMargin - Doc.RightMargin;
            head.WriteSelectedRows(0, -1, Doc.LeftMargin, writer.PageSize.GetTop(Doc.TopMargin)+ 50, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************


            //**************************DATOS PIE DE PAGINA******************
            ///   PARA IMAGEN EN PIE PAGINA
            Rectangle pagePiePagina = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable Footer = new PdfPTable(1);
            Footer.TotalWidth = pagePiePagina.Width;

            PdfPCell image = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + sRutaPiePagina), true);
            image.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celda1 = new PdfPCell((image));
            celda1.FixedHeight = 250;
            celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celda1.HorizontalAlignment = Element.ALIGN_CENTER;
            celda1.PaddingLeft = 0f;
            celda1.PaddingRight = 0f;

            image.Border = Rectangle.NO_BORDER;
            Footer.HorizontalAlignment = Element.ALIGN_CENTER;
            Footer.AddCell(celda1);//--image
            Footer.WriteSelectedRows(0, 10, 0, 70, writer.DirectContent);


            //******************NUMERACION  DE PAGINAS*************************

            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(70));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(70));

            //********************FIN NUMERACION DE PAGINA************************************

            //**************************DATOS PIE DE PAGINA******************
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
}
