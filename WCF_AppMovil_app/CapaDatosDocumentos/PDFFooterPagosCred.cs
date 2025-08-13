using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosDocumentos
{
    public class PDFFooterPagosCred : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;

        private r2d2 rRuta;

        public PDFFooterPagosCred() : base()
        {
            rRuta = new r2d2();
        }

        #region Properties
        private string _Title;
        public string sRutaEncabezado;
        public string sRutaPiePagina;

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

            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(rRuta.pathTemp + sRutaEncabezado);

            PdfPCell imghead = new PdfPCell(img, true);
            imghead.HorizontalAlignment = Element.ALIGN_CENTER;           

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, 0, page.Height, writer.DirectContent);

        }

        // write on end of each page
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //**************************DATOS PIE DE PAGINA******************
            ///   PARA IMAGEN EN PIE PAGINA
            Rectangle pagePiePagina = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable Footer = new PdfPTable(1);
            Footer.TotalWidth = pagePiePagina.Width;

            //PdfPCell image = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\Images\piePaginaDoc.jpg"), true);
            PdfPCell image = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + sRutaPiePagina), true);
            image.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celda1 = new PdfPCell((image));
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
