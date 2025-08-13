using CapaDatosDocumentos;
using CapaDeDatosReimpresionComprobantes;
using CapaModelo;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosReimpresionComprobantes
/// </summary>
public class RecursosReimpresionComprobantes : RecursosBaseService
{
    public RecursosReimpresionComprobantes() : base() { }

    //----Estilos Header & Footer de los Comprobantes
    public class PDFFooter : PdfPageEventHelper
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
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Página " + pageN + " ";
            float len = bf.GetWidthPoint(text, 10);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(254, 190, 41);
            cb.BeginText();
            cb.SetFontAndSize(bf, 10);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            //---Cuando se coloca toda la cabecera
            head.TotalWidth = page.Width;
            //--cuando se quiere colocar la imagen a la izquierda centro o derecha
            //head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\Images\logo_transferencia.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //----toda la cabecera--
            head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 10);
            template.SetTextMatrix(0, 0);
            template.ShowText("/" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    //----Para Reimprimir Comprobante SPI
    public clsRespuestasJSON<clsDatosComprobante> _GenerarComprobanteSPI(string sTipo, string sCodigoMovimiento, string codigoSocio, out string rutaComprobante, string fechaTrx = "")
    {
        clsRespuestasJSON<clsDatosComprobante> respuesta = new clsRespuestasJSON<clsDatosComprobante> { sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" } };
        clsDatosComprobante datosComprobante;
        rutaComprobante = "";

        DataSet ds;
        try
        {
            if (sCodigoMovimiento.Length == 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se puede imprimir el comprobante debido a que no se ha ingresado el código de Movimiento...";
                return respuesta;
            }

            try
            {
                var datosConexionBD = DatosConexionBD;
                var ps = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = ps.DatosImprimeSPI("C", sCodigoMovimiento, codigoSocio, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                            Mensaje = "BD_ERROR: GENERAR COMPROBANTE SPI",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR_BD";
                        respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos del Comprobante SPI...";
                        return respuesta;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                        Mensaje = "ERROR: GENERAR COMPROBANTE SPI",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos del Comprobante SPI...";
                    return respuesta;
                }
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex,
                    Mensaje = "EXCEPTION: GENERAR COMPROBANTE SPI",
                    Forma = "RECURSOS REIMPRESION COMPROBANTES"
                });
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante SPI";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos del Comprobante SPI...";
                return respuesta;
            }

            clsTexto t = new clsTexto();
            string sUnidad = "C";
            string sNombreDirectorio = "ReimpresionComprobantesTransferencias";
            //string fic = r.pathTemp + @"temp\ImpCom_" + sIP + ".pdf";
            string sNombreArchivo = "";
            if (fechaTrx != "")
                sNombreArchivo = "ComprobanteSPI_" + sCodigoMovimiento + "_" + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString() + "_" + fechaTrx;
            else
                sNombreArchivo = "ComprobanteSPI_" + sCodigoMovimiento;
            string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
            string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";
            Directory.CreateDirectory(sRutaPrincipal);
            File.Delete(fic);

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Adrian Carchipulla");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(20.0f, 20.0f, 80.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            var FontColor1 = new BaseColor(0, 127, 199);
            var FontColor2 = new BaseColor(254, 190, 41);
            Font letraTitulos = FontFactory.GetFont("Tahoma", 11, Font.BOLD, FontColor1);
            Font letraTitulos2 = FontFactory.GetFont("Tahoma", 11, Font.BOLD, FontColor2);

            //-----DATOS CABECERA TABLA---
            PdfPTable tcab0 = new PdfPTable(2);
            tcab0.WidthPercentage = 100;
            tcab0.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab0.HorizontalAlignment = 0;
            float[] widthstcab0 = new float[] { .4f, .4f, };
            tcab0.SetWidths(widthstcab0);
            tcab0.SpacingBefore = 10f;

            PdfPCell celT = new PdfPCell(new Phrase("\n" + "Comprobante de Transferencia Interbancaria", letraTitulos));
            celT.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celT.HorizontalAlignment = Element.ALIGN_CENTER;
            celT.Colspan = 2;
            tcab0.AddCell(celT);

            PdfPCell celT1 = new PdfPCell(new Phrase("CREA en línea\n\n", letraTitulos2));
            celT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celT1.HorizontalAlignment = Element.ALIGN_CENTER;
            celT1.Colspan = 2;
            tcab0.AddCell(celT1);

            Doc.Add(tcab0);

            /*-----------------------------------------------------------------------
             *          FECHA TRANSACCION Y NUMERO DE COMPROBANTE INICIO
             * **********************************************************************/
            PdfPTable tDatosFTNC = new PdfPTable(5);
            tDatosFTNC.WidthPercentage = 100;
            tDatosFTNC.TotalWidth = page.Width - 820;
            tDatosFTNC.HorizontalAlignment = 0;
            float[] widthstDatosFTNC = new float[] { .2f, .2f, .2f, .3f, .1f };
            tDatosFTNC.SetWidths(widthstDatosFTNC);
            tDatosFTNC.SpacingBefore = 1f;

            //----Fecha Transacción 
            PdfPCell celFTLabel1 = new PdfPCell(new Phrase("Fecha transacción: ", letraTitulos));
            celFTLabel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFTLabel1.PaddingBottom = 5f;
            celFTLabel1.HorizontalAlignment = Element.ALIGN_LEFT;
            celFTLabel1.PaddingRight = 1f;

            PdfPCell celFT1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_TRANSACCION"].ToString()).ToString("dd/MM/yyyy"), letraTitulos2));
            celFT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFT1.PaddingBottom = 5f;
            celFT1.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celdvaciaFTrxC = new PdfPCell(new Phrase("", letraTitulos2));
            celdvaciaFTrxC.UseVariableBorders = true;
            celdvaciaFTrxC.BorderColorLeft = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorRight = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorTop = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorBottom = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.HorizontalAlignment = Element.ALIGN_CENTER;

            //----Número de Comprobante
            PdfPCell celCompLabel1 = new PdfPCell(new Phrase("Comprobante No.: ", letraTitulos));
            celCompLabel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCompLabel1.PaddingBottom = 5f;
            celCompLabel1.HorizontalAlignment = Element.ALIGN_RIGHT;
            celFTLabel1.PaddingRight = 1f;

            PdfPCell celMov1 = new PdfPCell(new Phrase(sCodigoMovimiento, letraTitulos2));
            celMov1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celMov1.PaddingBottom = 5f;
            celMov1.HorizontalAlignment = Element.ALIGN_RIGHT;

            tDatosFTNC.AddCell(celFTLabel1);
            tDatosFTNC.AddCell(celFT1);
            tDatosFTNC.AddCell(celdvaciaFTrxC);
            tDatosFTNC.AddCell(celCompLabel1);
            tDatosFTNC.AddCell(celMov1);

            Doc.Add(tDatosFTNC);
            /*-----------------------------------------------------------------------
             *           FECHA TRANSACCION Y NUMERO DE COMPROBANTE FIN
             * **********************************************************************/

            /////**************INICIO CABECERA******************************
            var FontColor3 = new BaseColor(0, 127, 199);

            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraCajas = FontFactory.GetFont("Tahoma", 11, Font.BOLD, BaseColor.WHITE);

            //-----DATOS CABECERA TABLA---
            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f, 0.01f, .3f };
            tcab.SetWidths(widthstcab);
            tcab.SpacingBefore = 10f;

            PdfPCell celd = new PdfPCell(new Phrase("Datos del Ordenante", letraCajas));
            celd.BorderColor = new BaseColor(0, 127, 199);
            celd.BackgroundColor = new BaseColor(0, 127, 199);
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd);

            PdfPCell celdvacia = new PdfPCell(new Phrase("", letravalorPat));
            celdvacia.UseVariableBorders = true;
            celdvacia.BorderColorLeft = new BaseColor(0, 127, 199);
            celdvacia.BorderColorRight = new BaseColor(0, 127, 199);
            celdvacia.BorderColorTop = new BaseColor(255, 255, 255);
            celdvacia.BorderColorBottom = new BaseColor(255, 255, 255);
            celdvacia.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celdvacia);

            PdfPCell celd1 = new PdfPCell(new Phrase("Datos de Beneficiario", letraCajas));
            celd1.BorderColor = new BaseColor(0, 127, 199);
            celd1.BackgroundColor = new BaseColor(254, 190, 41);
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd1);
            //-------------FIN DATOS CABECERA TABLA


            //******DATOS DE LA CUENTA ORIGEN****
            Font letraSubtitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenido = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            var FontColor4 = new BaseColor(0, 127, 199);
            Font letraSubTit = FontFactory.GetFont("Tahoma", 9, Font.BOLD, FontColor4);

            PdfPTable tDatosOrigen = new PdfPTable(2);
            tDatosOrigen.WidthPercentage = 100;
            tDatosOrigen.TotalWidth = page.Width - 120;
            tDatosOrigen.HorizontalAlignment = 0;
            float[] widthstDatosOrigen = new float[] { .3f, .4f, };
            tDatosOrigen.SetWidths(widthstDatosOrigen);
            tDatosOrigen.SpacingBefore = 1f;

            PdfPCell celDO1 = new PdfPCell(new Phrase("Socio:", letraSubTit));
            celDO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO1.PaddingBottom = 5f;
            celDO1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO1);

            PdfPCell celDO2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraSubtContenido));
            celDO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO2.PaddingBottom = 5f;
            celDO2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO2);

            //---------------

            PdfPCell celDO3 = new PdfPCell(new Phrase("Cédula:", letraSubTit));
            celDO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO3.PaddingBottom = 5f;
            celDO3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO3);

            PdfPCell celDO4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letraSubtContenido));
            celDO4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO4.PaddingBottom = 5f;
            celDO4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO4);

            //---------------

            PdfPCell celDO5 = new PdfPCell(new Phrase("Cuenta:", letraSubTit));
            celDO5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO5.PaddingBottom = 5f;
            celDO5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO5);

            PdfPCell celDO6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_nombre"].ToString(), letraSubtContenido));
            celDO6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO6.PaddingBottom = 5f;
            celDO6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO6);

            //---------------

            PdfPCell celDO7 = new PdfPCell(new Phrase("Número de Cuenta:", letraSubTit));
            celDO7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO7.PaddingBottom = 5f;
            celDO7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO7);

            PdfPCell celDO8 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString()), letraSubtContenido));
            celDO8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO8.PaddingBottom = 5f;
            celDO8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO8);

            //-------------------

            /*PdfPCell celDO9 = new PdfPCell(new Phrase("Saldo Disponible:", letraSubtitulo));
            celDO9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO9.PaddingBottom = 5f;
            celDO9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO9);

            PdfPCell celDO10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_saldo_disp"].ToString(), letraSubtContenido));
            celDO10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO10.PaddingBottom = 5f;
            celDO10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO10);*/


            //******DATOS DE LA CUENTA DESTINO****
            Font letraSubtituloCD = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoCD = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            PdfPTable tDatosDestino = new PdfPTable(2);
            tDatosDestino.WidthPercentage = 100;
            tDatosDestino.TotalWidth = page.Width - 120;
            tDatosDestino.HorizontalAlignment = 0;
            float[] widthstDatosDestino = new float[] { .3f, .4f, };
            tDatosDestino.SetWidths(widthstDatosDestino);
            tDatosDestino.SpacingBefore = 1f;


            //---------------------
            PdfPCell celCD1 = new PdfPCell(new Phrase("Alias:", letraSubTit));
            celCD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD1.PaddingBottom = 5f;
            celCD1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD1);

            PdfPCell celCD2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["alias_cuenta_destino"].ToString(), letraSubtContenidoCD));
            celCD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD2.PaddingBottom = 5f;
            celCD2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD2);

            //---------------------
            PdfPCell celCD3 = new PdfPCell(new Phrase("Tipo Ins.Financiera:", letraSubTit));
            celCD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD3.PaddingBottom = 5f;
            celCD3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD3);

            PdfPCell celCD4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_institucion_financiera"].ToString() + " " +
                                                         ds.Tables[0].Rows[0]["descripcion_tipo_ins_finan"].ToString(), letraSubtContenidoCD));
            celCD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD4.PaddingBottom = 5f;
            celCD4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD4);

            //---------------------
            PdfPCell celCD5 = new PdfPCell(new Phrase("Institución Financiera:", letraSubTit));
            celCD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD5.PaddingBottom = 5f;
            celCD5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD5);

            PdfPCell celCD6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_ins_financiera"].ToString(), letraSubtContenidoCD));
            celCD6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD6.PaddingBottom = 5f;
            celCD6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD6);

            //---------------------
            PdfPCell celCD7 = new PdfPCell(new Phrase("Cuenta Corriente:", letraSubTit));
            celCD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD7.PaddingBottom = 5f;
            celCD7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD7);

            PdfPCell celCD8 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["cuenta_dep"].ToString()), letraSubtContenidoCD));
            celCD8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD8.PaddingBottom = 5f;
            celCD8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD8);

            //---------------------
            PdfPCell celCD9 = new PdfPCell(new Phrase("Tipo Cuenta:", letraSubTit));
            celCD9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD9.PaddingBottom = 5f;
            celCD9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD9);

            PdfPCell celCD10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipcue_dep"].ToString() + " " +
                                                       ds.Tables[0].Rows[0]["descripcion_tipo_cuenta"].ToString(), letraSubtContenidoCD));
            celCD10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD10.PaddingBottom = 5f;
            celCD10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD10);

            //---------------------
            PdfPCell celCD11 = new PdfPCell(new Phrase("Nro.Cuenta:", letraSubTit));
            celCD11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD11.PaddingBottom = 5f;
            celCD11.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD11);

            PdfPCell celCD12 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["codigo_banco"].ToString()), letraSubtContenidoCD));
            celCD12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD12.PaddingBottom = 5f;
            celCD12.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD12);

            //---------------------
            PdfPCell celCD13 = new PdfPCell(new Phrase("Nombre:", letraSubTit));
            celCD13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD13.PaddingBottom = 5f;
            celCD13.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD13);

            PdfPCell celCD14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["duenio_dep"].ToString(), letraSubtContenidoCD));
            celCD14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD14.PaddingBottom = 5f;
            celCD14.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD14);

            //---------------------
            PdfPCell celCD15 = new PdfPCell(new Phrase("Identificación:", letraSubTit));
            celCD15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD15.PaddingBottom = 5f;
            celCD15.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD15);

            PdfPCell celCD16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cedula_destino"].ToString(), letraSubtContenidoCD));
            celCD16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD16.PaddingBottom = 5f;
            celCD16.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD16);

            //---------------------
            PdfPCell celCD17 = new PdfPCell(new Phrase("E-mail:", letraSubTit));
            celCD17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD17.PaddingBottom = 5f;
            celCD17.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD17);

            PdfPCell celCD18 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["e_mail"].ToString(), letraSubtContenidoCD));
            celCD18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD18.PaddingBottom = 5f;
            celCD18.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD18);


            //*****AGREGAMOS LOS DATOS ORIGEN A LA TABLA***
            //------
            PdfPCell celd3 = new PdfPCell(tDatosOrigen);
            celd3.BorderColor = new BaseColor(0, 127, 199);
            celd3.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3.PaddingRight = 1f;
            celd3.PaddingLeft = 1f;
            celd3.PaddingBottom = 1f;
            tcab.AddCell(celd3);

            //*****AGREGAMOS ESPACIO***
            //------
            PdfPCell celd3a = new PdfPCell();
            celd3a.UseVariableBorders = true;
            celd3a.BorderColorLeft = new BaseColor(0, 127, 199);
            celd3a.BorderColorRight = new BaseColor(0, 127, 199);
            celd3a.BorderColorTop = new BaseColor(255, 255, 255);
            celd3a.BorderColorBottom = new BaseColor(255, 255, 255);
            //celd3a.BorderColor = new BaseColor(255, 255, 255);
            celd3a.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3a.PaddingRight = 1f;
            celd3a.PaddingLeft = 1f;
            celd3a.PaddingBottom = 1f;
            tcab.AddCell(celd3a);


            //*****AGREGAMOS LOS DATOS DESTINO A LA TABLA***
            //------
            PdfPCell celd4 = new PdfPCell(tDatosDestino);
            celd4.BorderColor = new BaseColor(0, 127, 199);
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            celd4.PaddingRight = 1f;
            celd4.PaddingLeft = 1f;
            celd4.PaddingBottom = 1f;
            tcab.AddCell(celd4);


            //******OBSSERVACIONES****
            Font letraSubtituloOB = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoOB = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            var FontColor5 = new BaseColor(0, 127, 199);

            Font letraSubTitOB = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContOB = FontFactory.GetFont("Tahoma", 11, FontColor5);

            PdfPTable tDatosObs = new PdfPTable(2);
            tDatosObs.WidthPercentage = 100;
            tDatosObs.TotalWidth = page.Width - 120;
            tDatosObs.HorizontalAlignment = 0;
            float[] widthstDatosObs = new float[] { .3f, .4f, };
            tDatosObs.SetWidths(widthstDatosObs);
            tDatosObs.SpacingBefore = 1f;

            //---------------------
            PdfPCell celOB1 = new PdfPCell(new Phrase("Observaciones:", letraSubTit));
            celOB1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB1.PaddingBottom = 5f;
            celOB1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosObs.AddCell(celOB1);

            PdfPCell celOB2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones"].ToString().ToUpper(), letraSubtContenidoOB));
            celOB2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB2.PaddingBottom = 5f;
            celOB2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosObs.AddCell(celOB2);

            //******VALOR DE LA TRANSACCION****
            Font letraSubtituloVAL = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContenidoVAL = FontFactory.GetFont("Tahoma", 11, Font.BOLD);

            PdfPTable tDatosVAL = new PdfPTable(2);
            tDatosVAL.WidthPercentage = 100;
            tDatosVAL.TotalWidth = page.Width - 120;
            tDatosVAL.HorizontalAlignment = 0;
            float[] widthstDatosVAL = new float[] { .3f, .4f, };
            tDatosVAL.SetWidths(widthstDatosVAL);
            tDatosVAL.SpacingBefore = 1f;

            //---------------------
            PdfPCell celVAL1 = new PdfPCell(new Phrase("Costo Transferencia:", letraSubTit));
            celVAL1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL1.PaddingBottom = 5f;
            celVAL1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL1);

            PdfPCell celVAL2 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["costo_transferencia"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL2.PaddingBottom = 5f;
            celVAL2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL2);

            PdfPCell celVAL3 = new PdfPCell(new Phrase("Valor a Transferir:", letraSubTit));
            celVAL3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL3.PaddingBottom = 5f;
            celVAL3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL3);

            PdfPCell celVAL4 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["movi_total_efec"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL4.PaddingBottom = 5f;
            celVAL4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL4);

            PdfPCell celVAL5 = new PdfPCell(new Phrase("Total a Debitar:", letraSubTit));
            celVAL5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL5.PaddingBottom = 5f;
            celVAL5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL5);

            PdfPCell celVAL6 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["total_debita"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL6.PaddingBottom = 5f;
            celVAL6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL6);


            //*****AGREGAMOS LAS OBSERVACIONES A LA TABLA***
            //------
            PdfPCell celd5 = new PdfPCell(tDatosObs);
            celd5.BorderColor = new BaseColor(0, 127, 199);
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.PaddingRight = 1f;
            celd5.PaddingLeft = 1f;
            celd5.PaddingBottom = 1f;
            tcab.AddCell(celd5);

            //*****AGREGAMOS cela vacia***
            //------
            PdfPCell celd5a = new PdfPCell();
            celd5a.UseVariableBorders = true;
            celd5a.BorderColorLeft = new BaseColor(0, 127, 199);
            celd5a.BorderColorRight = new BaseColor(0, 127, 199);
            celd5a.BorderColorTop = new BaseColor(255, 255, 255);
            celd5a.BorderColorBottom = new BaseColor(255, 255, 255);
            celd5a.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5a.PaddingRight = 1f;
            celd5a.PaddingLeft = 1f;
            celd5a.PaddingBottom = 1f;
            tcab.AddCell(celd5a);

            //*****AGREGAMOS EL VALOR TOTAL A LA TABLA***
            //------
            PdfPCell celd6 = new PdfPCell(tDatosVAL);
            celd6.BorderColor = new BaseColor(0, 127, 199);
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.PaddingRight = 1f;
            celd6.PaddingLeft = 1f;
            celd6.PaddingBottom = 1f;
            tcab.AddCell(celd6);

            Doc.Add(tcab);

            iTextSharp.text.Chunk c14 = new iTextSharp.text.Chunk
            ("CREAenlínea 01H1 " + DateTime.Now + " SEC " + sCodigoMovimiento + " " + "\n" +
            "Transacción exitosa", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p14 = new iTextSharp.text.Paragraph();
            p14.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p14.Font.IsBold();
            p14.Add(c14);
            Doc.Add(p14);

            Doc.Close();
            rutaComprobante = fic;
            //WebClient client = new WebClient();
            //Byte[] buffer = client.DownloadData(path);

            //if (buffer != null)
            //{
            //    Response.ContentType = "application/pdf";

            //    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

            //    Response.TransmitFile(path);
            //}
            datosComprobante = new clsDatosComprobante();
            datosComprobante.nombreArchivo = sNombreArchivo + ".pdf";
            datosComprobante.rutaArchivo = fic;
            datosComprobante.comprobanteBase64 = RecursosCommonsService.getFileBase64(fic);
            datosComprobante.tipoComprobante = "Comprobante SPI";

            respuesta.sPayload = datosComprobante;
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "OK";
            respuesta.sRespuesta.DescripcionError = "Comprobante generado correctamente";
            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "EXCEPTION: GENERAR COMPROBANTE SPI",
                Forma = "RECURSOS COMMONS SERVICE"
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante SPI";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el comprobante SPI...";
            return respuesta;
        }
    }

    //----Para Reimprimir Comprobante Pago TC Externo
    public clsRespuestasJSON<clsDatosComprobante> _GenerarComprobantePagoTCExterno(string sTipo, string sCodigoMovimiento, string codigoSocio, out string rutaComprobante)
    {
        clsRespuestasJSON<clsDatosComprobante> respuesta = new clsRespuestasJSON<clsDatosComprobante> { sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" } };
        clsDatosComprobante datosComprobante;
        rutaComprobante = "";

        DataSet ds;
        try
        {
            if (sCodigoMovimiento.Length == 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "No se puede imprimir el comprobante debido a que no se ha ingresado el código de Movimiento...";
                return respuesta;
            }

            try
            {
                var datosConexionBD = DatosConexionBD;
                var ps = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = ps.DatosImprimeSPI("T", sCodigoMovimiento, codigoSocio, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                            Mensaje = "BD_ERROR: GENERAR COMPROBANTE PAGO TC EXTERNO",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR_BD";
                        respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos de comprobante Pago TC Externo...";
                        return respuesta;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL: RECURSOS REIMPRESION COMPROBANTES",
                        Mensaje = "BD_ERROR: GENERAR COMPROBANTE PAGO TC EXTERNO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos de comprobante Pago TC Externo...";
                    return respuesta;
                }
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex,
                    Mensaje = "EXCEPTION: GENERAR COMPROBANTE PAGO TC EXTERNO",
                    Forma = "RECURSOS REIMPRESION COMPROBANTES"
                });
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante Pago TC Externo";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos de comprobante Pago TC Externo...";
                return respuesta;
            }

            clsTexto t = new clsTexto();
            string sUnidad = "C";
            string sNombreDirectorio = "ReimpresionComprobantesPagoTCExterno";
            //string fic = r.pathTemp + @"temp\ImpCom_" + sIP + ".pdf";
            string sNombreArchivo = "ImpCom_" + sCodigoMovimiento;
            string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
            string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";
            Directory.CreateDirectory(sRutaPrincipal);
            File.Delete(fic);

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Adrian Carchipulla");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(20.0f, 20.0f, 80.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            ("\n" + "Comprobante de Pago de Tarjeta" + "\n" +
             "CREAenlínea" + "\n" +
            "Comprobante No. " + sCodigoMovimiento + "", iTextSharp.text.FontFactory.GetFont("Tahoma", 11, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p1.Font.IsBold();
            p1.Add(c1);
            Doc.Add(p1);

            /////**************INICIO CABECERA******************************
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);

            //-----DATOS CABECERA TABLA---
            PdfPTable tcab = new PdfPTable(2);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f, .3f, };
            tcab.SetWidths(widthstcab);
            tcab.SpacingBefore = 10f;

            PdfPCell celd = new PdfPCell(new Phrase("Datos del Ordenante", letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Datos de Beneficiario", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd1);
            //-------------FIN DATOS CABECERA TABLA


            //******DATOS DE LA CUENTA ORIGEN****
            Font letraSubtitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            PdfPTable tDatosOrigen = new PdfPTable(2);
            tDatosOrigen.WidthPercentage = 100;
            tDatosOrigen.TotalWidth = page.Width - 120;
            tDatosOrigen.HorizontalAlignment = 0;
            float[] widthstDatosOrigen = new float[] { .2f, .4f, };
            tDatosOrigen.SetWidths(widthstDatosOrigen);
            tDatosOrigen.SpacingBefore = 1f;

            PdfPCell celDO1 = new PdfPCell(new Phrase("Socio:", letraSubtitulo));
            celDO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO1.PaddingBottom = 5f;
            celDO1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO1);

            PdfPCell celDO2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraSubtContenido));
            celDO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO2.PaddingBottom = 5f;
            celDO2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO2);

            //---------------

            PdfPCell celDO3 = new PdfPCell(new Phrase("Cédula:", letraSubtitulo));
            celDO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO3.PaddingBottom = 5f;
            celDO3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO3);

            PdfPCell celDO4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letraSubtContenido));
            celDO4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO4.PaddingBottom = 5f;
            celDO4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO4);

            //---------------

            PdfPCell celDO5 = new PdfPCell(new Phrase("Cuenta:", letraSubtitulo));
            celDO5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO5.PaddingBottom = 5f;
            celDO5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO5);

            PdfPCell celDO6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_nombre"].ToString(), letraSubtContenido));
            celDO6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO6.PaddingBottom = 5f;
            celDO6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO6);

            //---------------

            PdfPCell celDO7 = new PdfPCell(new Phrase("Número de Cuenta:", letraSubtitulo));
            celDO7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO7.PaddingBottom = 5f;
            celDO7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO7);

            PdfPCell celDO8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), letraSubtContenido));
            celDO8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO8.PaddingBottom = 5f;
            celDO8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO8);

            //-------------------

            /*PdfPCell celDO9 = new PdfPCell(new Phrase("Saldo Disponible:", letraSubtitulo));
            celDO9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO9.PaddingBottom = 5f;
            celDO9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO9);

            PdfPCell celDO10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_saldo_disp"].ToString(), letraSubtContenido));
            celDO10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO10.PaddingBottom = 5f;
            celDO10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO10);*/


            //******DATOS DE LA CUENTA DESTINO****
            Font letraSubtituloCD = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoCD = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            PdfPTable tDatosDestino = new PdfPTable(2);
            tDatosDestino.WidthPercentage = 100;
            tDatosDestino.TotalWidth = page.Width - 120;
            tDatosDestino.HorizontalAlignment = 0;
            float[] widthstDatosDestino = new float[] { .2f, .4f, };
            tDatosDestino.SetWidths(widthstDatosDestino);
            tDatosDestino.SpacingBefore = 1f;


            //---------------------
            PdfPCell celCD1 = new PdfPCell(new Phrase("Alias:", letraSubtituloCD));
            celCD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD1.PaddingBottom = 5f;
            celCD1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD1);

            PdfPCell celCD2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["alias_cuenta_destino"].ToString(), letraSubtContenidoCD));
            celCD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD2.PaddingBottom = 5f;
            celCD2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD2);

            //---------------------
            PdfPCell celCD3 = new PdfPCell(new Phrase("Tipo Ins.Financiera:", letraSubtituloCD));
            celCD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD3.PaddingBottom = 5f;
            celCD3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD3);

            PdfPCell celCD4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_institucion_financiera"].ToString() + " " +
                                                      ds.Tables[0].Rows[0]["descripcion_tipo_ins_finan"].ToString(), letraSubtContenidoCD));
            celCD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD4.PaddingBottom = 5f;
            celCD4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD4);

            //---------------------
            PdfPCell celCD5 = new PdfPCell(new Phrase("Institución Financiera:", letraSubtituloCD));
            celCD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD5.PaddingBottom = 5f;
            celCD5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD5);

            PdfPCell celCD6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_ins_financiera"].ToString(), letraSubtContenidoCD));
            celCD6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD6.PaddingBottom = 5f;
            celCD6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD6);

            //---------------------
            PdfPCell celCD7 = new PdfPCell(new Phrase("Cuenta Corriente:", letraSubtituloCD));
            celCD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD7.PaddingBottom = 5f;
            celCD7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD7);

            PdfPCell celCD8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuenta_dep"].ToString(), letraSubtContenidoCD));
            celCD8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD8.PaddingBottom = 5f;
            celCD8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD8);

            //---------------------
            PdfPCell celCD9 = new PdfPCell(new Phrase("Tipo Cuenta:", letraSubtituloCD));
            celCD9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD9.PaddingBottom = 5f;
            celCD9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD9);

            PdfPCell celCD10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipcue_dep"].ToString() + " " +
                                                       ds.Tables[0].Rows[0]["descripcion_tipo_cuenta"].ToString(), letraSubtContenidoCD));
            celCD10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD10.PaddingBottom = 5f;
            celCD10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD10);

            //---------------------
            PdfPCell celCD11 = new PdfPCell(new Phrase("Nro.Cuenta:", letraSubtituloCD));
            celCD11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD11.PaddingBottom = 5f;
            celCD11.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD11);

            PdfPCell celCD12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_banco"].ToString(), letraSubtContenidoCD));
            celCD12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD12.PaddingBottom = 5f;
            celCD12.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD12);

            //---------------------
            PdfPCell celCD13 = new PdfPCell(new Phrase("Nombre:", letraSubtituloCD));
            celCD13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD13.PaddingBottom = 5f;
            celCD13.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD13);

            PdfPCell celCD14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["duenio_dep"].ToString(), letraSubtContenidoCD));
            celCD14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD14.PaddingBottom = 5f;
            celCD14.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD14);

            //---------------------
            PdfPCell celCD15 = new PdfPCell(new Phrase("Identificación:", letraSubtituloCD));
            celCD15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD15.PaddingBottom = 5f;
            celCD15.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD15);

            PdfPCell celCD16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cedula_destino"].ToString(), letraSubtContenidoCD));
            celCD16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD16.PaddingBottom = 5f;
            celCD16.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD16);

            //---------------------
            PdfPCell celCD17 = new PdfPCell(new Phrase("E-mail:", letraSubtituloCD));
            celCD17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD17.PaddingBottom = 5f;
            celCD17.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD17);

            PdfPCell celCD18 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["e_mail"].ToString(), letraSubtContenidoCD));
            celCD18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD18.PaddingBottom = 5f;
            celCD18.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD18);


            //*****AGREGAMOS LOS DATOS ORIGEN A LA TABLA***
            //------
            PdfPCell celd3 = new PdfPCell(tDatosOrigen);
            celd3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3.PaddingRight = 1f;
            celd3.PaddingLeft = 1f;
            celd3.PaddingBottom = 1f;
            tcab.AddCell(celd3);


            //*****AGREGAMOS LOS DATOS DESTINO A LA TABLA***
            //------
            PdfPCell celd4 = new PdfPCell(tDatosDestino);
            celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            celd4.PaddingRight = 1f;
            celd4.PaddingLeft = 1f;
            celd4.PaddingBottom = 1f;
            tcab.AddCell(celd4);


            //******OBSSERVACIONES****
            Font letraSubtituloOB = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoOB = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            PdfPTable tDatosObs = new PdfPTable(2);
            tDatosObs.WidthPercentage = 100;
            tDatosObs.TotalWidth = page.Width - 120;
            tDatosObs.HorizontalAlignment = 0;
            float[] widthstDatosObs = new float[] { .2f, .4f, };
            tDatosObs.SetWidths(widthstDatosObs);
            tDatosObs.SpacingBefore = 1f;

            //---------------------
            PdfPCell celOB1 = new PdfPCell(new Phrase("Observaciones:", letraSubtituloOB));
            celOB1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB1.PaddingBottom = 5f;
            celOB1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosObs.AddCell(celOB1);

            PdfPCell celOB2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones"].ToString(), letraSubtContenidoOB));
            celOB2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB2.PaddingBottom = 5f;
            celOB2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosObs.AddCell(celOB2);

            //******VALOR DE LA TRANSACCION****
            Font letraSubtituloVAL = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContenidoVAL = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);

            PdfPTable tDatosVAL = new PdfPTable(2);
            tDatosVAL.WidthPercentage = 100;
            tDatosVAL.TotalWidth = page.Width - 120;
            tDatosVAL.HorizontalAlignment = 0;
            float[] widthstDatosVAL = new float[] { .6f, .2f, };
            tDatosVAL.SetWidths(widthstDatosVAL);
            tDatosVAL.SpacingBefore = 1f;

            //---------------------
            PdfPCell celVAL1 = new PdfPCell(new Phrase("Costo Transferencia:", letraSubtituloVAL));
            celVAL1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL1.PaddingBottom = 5f;
            celVAL1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL1);

            PdfPCell celVAL2 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["costo_transferencia"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL2.PaddingBottom = 5f;
            celVAL2.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL2);

            PdfPCell celVAL3 = new PdfPCell(new Phrase("Valor a Transferir:", letraSubtituloVAL));
            celVAL3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL3.PaddingBottom = 5f;
            celVAL3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL3);

            PdfPCell celVAL4 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["movi_total_efec"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL4.PaddingBottom = 5f;
            celVAL4.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL4);

            PdfPCell celVAL5 = new PdfPCell(new Phrase("Total a Debitar:", letraSubtituloVAL));
            celVAL5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL5.PaddingBottom = 5f;
            celVAL5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL5);

            PdfPCell celVAL6 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["total_debita"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL6.PaddingBottom = 5f;
            celVAL6.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL6);


            //*****AGREGAMOS LAS OBSERVACIONES A LA TABLA***
            //------
            PdfPCell celd5 = new PdfPCell(tDatosObs);
            celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.PaddingRight = 1f;
            celd5.PaddingLeft = 1f;
            celd5.PaddingBottom = 1f;
            tcab.AddCell(celd5);

            //*****AGREGAMOS EL VALOR TOTAL A LA TABLA***
            //------
            PdfPCell celd6 = new PdfPCell(tDatosVAL);
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.PaddingRight = 1f;
            celd6.PaddingLeft = 1f;
            celd6.PaddingBottom = 1f;
            tcab.AddCell(celd6);

            Doc.Add(tcab);

            iTextSharp.text.Chunk c14 = new iTextSharp.text.Chunk
            ("CREAenlínea 01H1 " + DateTime.Now + " SEC " + sCodigoMovimiento + " " + "\n" +
            "Transacción exitosa", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p14 = new iTextSharp.text.Paragraph();
            p14.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p14.Font.IsBold();
            p14.Add(c14);
            Doc.Add(p14);

            iTextSharp.text.Chunk c15 = new iTextSharp.text.Chunk
           ("Fecha transacción " + DateTime.Now + " SEC " + sCodigoMovimiento + " " + "\n" +
           "Transacción exitosa", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p15 = new iTextSharp.text.Paragraph();
            p15.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p15.Font.IsBold();
            p15.Add(c15);
            Doc.Add(p15);

            //img.ScaleToFit(385f, 60F); //para icapar y sumicompu

            //img.SetAbsolutePosition(130, 0);
            //Doc.Add(img);

            Doc.Close();
            rutaComprobante = fic;
            //string path = fic;
            //WebClient client = new WebClient();
            //Byte[] buffer = client.DownloadData(path);

            //if (buffer != null)
            //{
            //    Response.ContentType = "application/pdf";

            //    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

            //    Response.TransmitFile(path);
            //}

            datosComprobante = new clsDatosComprobante();
            datosComprobante.nombreArchivo = sNombreArchivo + ".pdf";
            datosComprobante.rutaArchivo = fic;
            datosComprobante.comprobanteBase64 = RecursosCommonsService.getFileBase64(fic);
            datosComprobante.tipoComprobante = "Comprobante SPI - Pago TC";

            respuesta.sPayload = datosComprobante;
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "OK";
            respuesta.sRespuesta.DescripcionError = "Comprobante generado correctamente";
            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "EXCEPTION: GENERAR COMPROBANTE PAGO TC EXTERNO",
                Forma = "RECURSOS COMMONS SERVICE"
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante Pago TC Externo";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el comprobante Pago TC Externo...";
            return respuesta;
        }
    }

    //----Para Reimprimir Comprobante Pago Directo
    public clsRespuestasJSON<clsDatosComprobante> _GenerarComprobantePagoDirecto(string sTipo, string sCodigoMovimiento, out string rutaComprobante, string fechaTrx = "")
    {
        clsRespuestasJSON<clsDatosComprobante> respuesta = new clsRespuestasJSON<clsDatosComprobante> { sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" } };
        clsDatosComprobante datosComprobante;
        rutaComprobante = null;
        DataSet ds;
        try
        {
            if (sCodigoMovimiento.Length == 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "No se puede imprimir el comprobante debido a que no se ha ingresado el código de Movimiento...";
                return respuesta;
            }

            try
            {
                var datosConexionBD = DatosConexionBD;
                var ps = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = ps.DatosImprimePD(sTipo, sCodigoMovimiento, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL: RECURSOS REIMPRESION DE COMPROBANTES",
                            Mensaje = "BD_ERROR: GENERAR COMPROBANTE PAGO DIRECTO",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR_BD";
                        respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos del comprobante Pago Directo (Banred)...";
                        return respuesta;
                    }
                    else
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            respuesta.sRespuesta.CodigoError = "1";
                            respuesta.sRespuesta.TipoError = "EMPTY";
                            respuesta.sRespuesta.DescripcionError = "No se encontraron datos para generar el comprobante Pago Directo (Banred)...";
                            return respuesta;
                        }
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL: RECURSOS REIMPRESION COMPROBANTES",
                        Mensaje = "BD_ERROR: GENERAR COMPROBANTE PAGO DIRECTO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos del comprobante Pago Directo (Banred)...";
                    return respuesta;
                }
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex,
                    Mensaje = "EXCEPTION: GENERAR COMPROBANTE PAGO DIRECTO",
                    Forma = "RECURSOS REIMPRESION COMPROBANTES"
                });
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante Pago Directo (Banred)";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos del comprobante Pago Directo (Banred)...";
                return respuesta;
            }

            clsTexto t = new clsTexto();
            string sUnidad = "C";
            string sNombreDirectorio = "ReimpresionComprobantesTransferencias";
            //string fic = r.pathTemp + @"temp\ImpCom_" + sIP + ".pdf";
            string sNombreArchivo = "";
            if (fechaTrx != "")
                sNombreArchivo = "ComprobantePD_" + sCodigoMovimiento + "_" + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString() + "_" + fechaTrx;
            else
                sNombreArchivo = "ComprobantePD_" + sCodigoMovimiento + "_" + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
            string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";
            Directory.CreateDirectory(sRutaPrincipal);
            File.Delete(fic);

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Adrian Carchipulla");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(20.0f, 20.0f, 80.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            var FontColor1 = new BaseColor(0, 127, 199);
            var FontColor2 = new BaseColor(254, 190, 41);
            Font letraTitulos = FontFactory.GetFont("Tahoma", 11, Font.BOLD, FontColor1);
            Font letraTitulos2 = FontFactory.GetFont("Tahoma", 11, Font.BOLD, FontColor2);


            //-----DATOS CABECERA TABLA---
            PdfPTable tcab0 = new PdfPTable(2);
            tcab0.WidthPercentage = 100;
            tcab0.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab0.HorizontalAlignment = 0;
            float[] widthstcab0 = new float[] { .4f, .4f, };
            tcab0.SetWidths(widthstcab0);
            tcab0.SpacingBefore = 10f;

            PdfPCell celT = new PdfPCell(new Phrase("\n" + "Comprobante de Transferencia Interbancaria", letraTitulos));
            celT.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celT.HorizontalAlignment = Element.ALIGN_CENTER;
            celT.Colspan = 2;
            tcab0.AddCell(celT);

            PdfPCell celT1 = new PdfPCell(new Phrase("CREA en línea\n\n", letraTitulos2));
            celT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celT1.HorizontalAlignment = Element.ALIGN_CENTER;
            celT1.Colspan = 2;
            tcab0.AddCell(celT1);

            Doc.Add(tcab0);

            /*-----------------------------------------------------------------------
             *          FECHA TRANSACCION Y NUMERO DE COMPROBANTE INICIO
             * **********************************************************************/
            PdfPTable tDatosFTNC = new PdfPTable(5);
            tDatosFTNC.WidthPercentage = 100;
            tDatosFTNC.TotalWidth = page.Width - 820;
            tDatosFTNC.HorizontalAlignment = 0;
            float[] widthstDatosFTNC = new float[] { .2f, .2f, .2f, .3f, .1f };
            tDatosFTNC.SetWidths(widthstDatosFTNC);
            tDatosFTNC.SpacingBefore = 1f;

            //----Fecha Transacción 
            PdfPCell celFTLabel1 = new PdfPCell(new Phrase("Fecha transacción: ", letraTitulos));
            celFTLabel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFTLabel1.PaddingBottom = 5f;
            celFTLabel1.HorizontalAlignment = Element.ALIGN_LEFT;
            celFTLabel1.PaddingRight = 1f;

            PdfPCell celFT1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_TRANSACCION"].ToString()).ToString("dd/MM/yyyy"), letraTitulos2));
            celFT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFT1.PaddingBottom = 5f;
            celFT1.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celdvaciaFTrxC = new PdfPCell(new Phrase("", letraTitulos2));
            celdvaciaFTrxC.UseVariableBorders = true;
            celdvaciaFTrxC.BorderColorLeft = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorRight = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorTop = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorBottom = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.HorizontalAlignment = Element.ALIGN_CENTER;

            //----Número de Comprobante
            PdfPCell celCompLabel1 = new PdfPCell(new Phrase("Comprobante No.: ", letraTitulos));
            celCompLabel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCompLabel1.PaddingBottom = 5f;
            celCompLabel1.HorizontalAlignment = Element.ALIGN_RIGHT;
            celFTLabel1.PaddingRight = 1f;

            PdfPCell celMov1 = new PdfPCell(new Phrase(sCodigoMovimiento, letraTitulos2));
            celMov1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celMov1.PaddingBottom = 5f;
            celMov1.HorizontalAlignment = Element.ALIGN_RIGHT;

            tDatosFTNC.AddCell(celFTLabel1);
            tDatosFTNC.AddCell(celFT1);
            tDatosFTNC.AddCell(celdvaciaFTrxC);
            tDatosFTNC.AddCell(celCompLabel1);
            tDatosFTNC.AddCell(celMov1);

            Doc.Add(tDatosFTNC);
            /*-----------------------------------------------------------------------
             *           FECHA TRANSACCION Y NUMERO DE COMPROBANTE FIN
             * **********************************************************************/

            /////**************INICIO CABECERA******************************
            var FontColor3 = new BaseColor(0, 127, 199);

            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraCajas = FontFactory.GetFont("Tahoma", 11, Font.BOLD, BaseColor.WHITE);

            //-----DATOS CABECERA TABLA---
            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f, 0.01f, .3f };
            tcab.SetWidths(widthstcab);
            tcab.SpacingBefore = 10f;

            PdfPCell celd = new PdfPCell(new Phrase("Datos del Ordenante", letraCajas));
            celd.BorderColor = new BaseColor(0, 127, 199);
            celd.BackgroundColor = new BaseColor(0, 127, 199);
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd);

            PdfPCell celdvacia = new PdfPCell(new Phrase("", letravalorPat));
            celdvacia.UseVariableBorders = true;
            celdvacia.BorderColorLeft = new BaseColor(0, 127, 199);
            celdvacia.BorderColorRight = new BaseColor(0, 127, 199);
            celdvacia.BorderColorTop = new BaseColor(255, 255, 255);
            celdvacia.BorderColorBottom = new BaseColor(255, 255, 255);
            celdvacia.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celdvacia);

            PdfPCell celd1 = new PdfPCell(new Phrase("Datos de Beneficiario", letraCajas));
            celd1.BorderColor = new BaseColor(0, 127, 199);
            celd1.BackgroundColor = new BaseColor(254, 190, 41);
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd1);
            //-------------FIN DATOS CABECERA TABLA


            //******DATOS DE LA CUENTA ORIGEN****
            Font letraSubtitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenido = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            var FontColor4 = new BaseColor(0, 127, 199);
            Font letraSubTit = FontFactory.GetFont("Tahoma", 9, Font.BOLD, FontColor4);

            PdfPTable tDatosOrigen = new PdfPTable(2);
            tDatosOrigen.WidthPercentage = 100;
            tDatosOrigen.TotalWidth = page.Width - 120;
            tDatosOrigen.HorizontalAlignment = 0;
            float[] widthstDatosOrigen = new float[] { .3f, .4f, };
            tDatosOrigen.SetWidths(widthstDatosOrigen);
            tDatosOrigen.SpacingBefore = 1f;

            PdfPCell celDO1 = new PdfPCell(new Phrase("Socio:", letraSubTit));
            celDO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO1.PaddingBottom = 5f;
            celDO1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO1);

            PdfPCell celDO2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraSubtContenido));
            celDO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO2.PaddingBottom = 5f;
            celDO2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO2);

            //---------------

            PdfPCell celDO3 = new PdfPCell(new Phrase("Cédula:", letraSubTit));
            celDO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO3.PaddingBottom = 5f;
            celDO3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO3);

            PdfPCell celDO4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letraSubtContenido));
            celDO4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO4.PaddingBottom = 5f;
            celDO4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO4);

            //---------------

            PdfPCell celDO5 = new PdfPCell(new Phrase("Cuenta:", letraSubTit));
            celDO5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO5.PaddingBottom = 5f;
            celDO5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO5);

            PdfPCell celDO6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_nombre"].ToString(), letraSubtContenido));
            celDO6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO6.PaddingBottom = 5f;
            celDO6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO6);

            //---------------

            PdfPCell celDO7 = new PdfPCell(new Phrase("Número de Cuenta:", letraSubTit));
            celDO7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO7.PaddingBottom = 5f;
            celDO7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO7);

            PdfPCell celDO8 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString()), letraSubtContenido));
            celDO8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO8.PaddingBottom = 5f;
            celDO8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO8);

            //-------------------

            /*PdfPCell celDO9 = new PdfPCell(new Phrase("Saldo Disponible:", letraSubtitulo));
            celDO9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO9.PaddingBottom = 5f;
            celDO9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO9);

            PdfPCell celDO10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_saldo_disp"].ToString(), letraSubtContenido));
            celDO10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO10.PaddingBottom = 5f;
            celDO10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO10);*/


            //******DATOS DE LA CUENTA DESTINO****
            Font letraSubtituloCD = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoCD = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            PdfPTable tDatosDestino = new PdfPTable(2);
            tDatosDestino.WidthPercentage = 100;
            tDatosDestino.TotalWidth = page.Width - 120;
            tDatosDestino.HorizontalAlignment = 0;
            float[] widthstDatosDestino = new float[] { .3f, .4f, };
            tDatosDestino.SetWidths(widthstDatosDestino);
            tDatosDestino.SpacingBefore = 1f;


            //---------------------
            PdfPCell celCD1 = new PdfPCell(new Phrase("Alias:", letraSubTit));
            celCD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD1.PaddingBottom = 5f;
            celCD1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD1);

            PdfPCell celCD2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["alias_cuenta_destino"].ToString(), letraSubtContenidoCD));
            celCD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD2.PaddingBottom = 5f;
            celCD2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD2);

            //---------------------
            //PdfPCell celCD3 = new PdfPCell(new Phrase("Tipo Ins.Financiera:", letraSubTit));
            //celCD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celCD3.PaddingBottom = 5f;
            //celCD3.HorizontalAlignment = Element.ALIGN_RIGHT;
            //tDatosDestino.AddCell(celCD3);

            //PdfPCell celCD4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_institucion_financiera"].ToString() + " " +
            //                                             ds.Tables[0].Rows[0]["descripcion_tipo_ins_finan"].ToString(), letraSubtContenidoCD));
            //celCD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celCD4.PaddingBottom = 5f;
            //celCD4.HorizontalAlignment = Element.ALIGN_LEFT;
            //tDatosDestino.AddCell(celCD4);

            //---------------------
            PdfPCell celCD5 = new PdfPCell(new Phrase("Institución Financiera:", letraSubTit));
            celCD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD5.PaddingBottom = 5f;
            celCD5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD5);

            PdfPCell celCD6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_ins_financiera"].ToString(), letraSubtContenidoCD));
            celCD6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD6.PaddingBottom = 5f;
            celCD6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD6);

            //---------------------
            //PdfPCell celCD7 = new PdfPCell(new Phrase("Cuenta Corriente:", letraSubTit));
            //celCD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celCD7.PaddingBottom = 5f;
            //celCD7.HorizontalAlignment = Element.ALIGN_RIGHT;
            //tDatosDestino.AddCell(celCD7);

            //PdfPCell celCD8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuenta_dep"].ToString(), letraSubtContenidoCD));
            //celCD8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celCD8.PaddingBottom = 5f;
            //celCD8.HorizontalAlignment = Element.ALIGN_LEFT;
            //tDatosDestino.AddCell(celCD8);

            //---------------------
            PdfPCell celCD9 = new PdfPCell(new Phrase("Tipo Cuenta:", letraSubTit));
            celCD9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD9.PaddingBottom = 5f;
            celCD9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD9);

            PdfPCell celCD10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipcue_dep"].ToString() + " " +
                                                       ds.Tables[0].Rows[0]["descripcion_tipo_cuenta"].ToString(), letraSubtContenidoCD));
            celCD10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD10.PaddingBottom = 5f;
            celCD10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD10);

            //---------------------
            PdfPCell celCD11 = new PdfPCell(new Phrase("Nro.Cuenta:", letraSubTit));
            celCD11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD11.PaddingBottom = 5f;
            celCD11.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD11);

            PdfPCell celCD12 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["cuenta_dep"].ToString()), letraSubtContenidoCD));
            celCD12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD12.PaddingBottom = 5f;
            celCD12.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD12);

            //---------------------
            PdfPCell celCD13 = new PdfPCell(new Phrase("Nombre:", letraSubTit));
            celCD13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD13.PaddingBottom = 5f;
            celCD13.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD13);

            PdfPCell celCD14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["duenio_dep"].ToString(), letraSubtContenidoCD));
            celCD14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD14.PaddingBottom = 5f;
            celCD14.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD14);

            //---------------------
            PdfPCell celCD15 = new PdfPCell(new Phrase("Identificación:", letraSubTit));
            celCD15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD15.PaddingBottom = 5f;
            celCD15.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD15);

            PdfPCell celCD16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cedula_destino"].ToString(), letraSubtContenidoCD));
            celCD16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD16.PaddingBottom = 5f;
            celCD16.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD16);

            //---------------------
            PdfPCell celCD17 = new PdfPCell(new Phrase("E-mail:", letraSubTit));
            celCD17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD17.PaddingBottom = 5f;
            celCD17.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD17);

            PdfPCell celCD18 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["e_mail"].ToString(), letraSubtContenidoCD));
            celCD18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD18.PaddingBottom = 5f;
            celCD18.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD18);


            //*****AGREGAMOS LOS DATOS ORIGEN A LA TABLA***
            //------
            PdfPCell celd3 = new PdfPCell(tDatosOrigen);
            celd3.BorderColor = new BaseColor(0, 127, 199);
            celd3.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3.PaddingRight = 1f;
            celd3.PaddingLeft = 1f;
            celd3.PaddingBottom = 1f;
            tcab.AddCell(celd3);

            //*****AGREGAMOS ESPACIO***
            //------
            PdfPCell celd3a = new PdfPCell();
            celd3a.UseVariableBorders = true;
            celd3a.BorderColorLeft = new BaseColor(0, 127, 199);
            celd3a.BorderColorRight = new BaseColor(0, 127, 199);
            celd3a.BorderColorTop = new BaseColor(255, 255, 255);
            celd3a.BorderColorBottom = new BaseColor(255, 255, 255);
            //celd3a.BorderColor = new BaseColor(255, 255, 255);
            celd3a.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3a.PaddingRight = 1f;
            celd3a.PaddingLeft = 1f;
            celd3a.PaddingBottom = 1f;
            tcab.AddCell(celd3a);


            //*****AGREGAMOS LOS DATOS DESTINO A LA TABLA***
            //------
            PdfPCell celd4 = new PdfPCell(tDatosDestino);
            celd4.BorderColor = new BaseColor(0, 127, 199);
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            celd4.PaddingRight = 1f;
            celd4.PaddingLeft = 1f;
            celd4.PaddingBottom = 1f;
            tcab.AddCell(celd4);


            //******OBSSERVACIONES****
            Font letraSubtituloOB = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoOB = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            var FontColor5 = new BaseColor(0, 127, 199);

            Font letraSubTitOB = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContOB = FontFactory.GetFont("Tahoma", 11, FontColor5);

            PdfPTable tDatosObs = new PdfPTable(2);
            tDatosObs.WidthPercentage = 100;
            tDatosObs.TotalWidth = page.Width - 120;
            tDatosObs.HorizontalAlignment = 0;
            float[] widthstDatosObs = new float[] { .3f, .4f, };
            tDatosObs.SetWidths(widthstDatosObs);
            tDatosObs.SpacingBefore = 1f;

            //---------------------
            PdfPCell celOB1 = new PdfPCell(new Phrase("Observaciones:", letraSubTit));
            celOB1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB1.PaddingBottom = 5f;
            celOB1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosObs.AddCell(celOB1);

            PdfPCell celOB2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones"].ToString().ToUpper(), letraSubtContenidoOB));
            celOB2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB2.PaddingBottom = 5f;
            celOB2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosObs.AddCell(celOB2);

            //******VALOR DE LA TRANSACCION****
            Font letraSubtituloVAL = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContenidoVAL = FontFactory.GetFont("Tahoma", 11, Font.BOLD);

            PdfPTable tDatosVAL = new PdfPTable(2);
            tDatosVAL.WidthPercentage = 100;
            tDatosVAL.TotalWidth = page.Width - 120;
            tDatosVAL.HorizontalAlignment = 0;
            float[] widthstDatosVAL = new float[] { .3f, .4f, };
            tDatosVAL.SetWidths(widthstDatosVAL);
            tDatosVAL.SpacingBefore = 1f;

            //---------------------
            PdfPCell celVAL1 = new PdfPCell(new Phrase("Costo Transferencia:", letraSubTit));
            celVAL1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL1.PaddingBottom = 5f;
            celVAL1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL1);

            PdfPCell celVAL2 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["costo_transferencia"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL2.PaddingBottom = 5f;
            celVAL2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL2);

            PdfPCell celVAL3 = new PdfPCell(new Phrase("Valor a Transferir:", letraSubTit));
            celVAL3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL3.PaddingBottom = 5f;
            celVAL3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL3);

            PdfPCell celVAL4 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["movi_total_efec"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL4.PaddingBottom = 5f;
            celVAL4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL4);

            PdfPCell celVAL5 = new PdfPCell(new Phrase("Total a Debitar:", letraSubTit));
            celVAL5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL5.PaddingBottom = 5f;
            celVAL5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL5);

            PdfPCell celVAL6 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["total_debita"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL6.PaddingBottom = 5f;
            celVAL6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL6);


            //*****AGREGAMOS LAS OBSERVACIONES A LA TABLA***
            //------
            PdfPCell celd5 = new PdfPCell(tDatosObs);
            celd5.BorderColor = new BaseColor(0, 127, 199);
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.PaddingRight = 1f;
            celd5.PaddingLeft = 1f;
            celd5.PaddingBottom = 1f;
            tcab.AddCell(celd5);

            //*****AGREGAMOS celda vacia***
            //------
            PdfPCell celd5a = new PdfPCell();
            celd5a.UseVariableBorders = true;
            celd5a.BorderColorLeft = new BaseColor(0, 127, 199);
            celd5a.BorderColorRight = new BaseColor(0, 127, 199);
            celd5a.BorderColorTop = new BaseColor(255, 255, 255);
            celd5a.BorderColorBottom = new BaseColor(255, 255, 255);
            celd5a.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5a.PaddingRight = 1f;
            celd5a.PaddingLeft = 1f;
            celd5a.PaddingBottom = 1f;
            tcab.AddCell(celd5a);

            //*****AGREGAMOS EL VALOR TOTAL A LA TABLA***
            //------
            PdfPCell celd6 = new PdfPCell(tDatosVAL);
            celd6.BorderColor = new BaseColor(0, 127, 199);
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.PaddingRight = 1f;
            celd6.PaddingLeft = 1f;
            celd6.PaddingBottom = 1f;
            tcab.AddCell(celd6);

            Doc.Add(tcab);

            iTextSharp.text.Chunk c14 = new iTextSharp.text.Chunk
            ("CREAenlínea 01H1 " + DateTime.Now + " SEC " + sCodigoMovimiento + " " + "\n" +
            "Transacción exitosa", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p14 = new iTextSharp.text.Paragraph();
            p14.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p14.Font.IsBold();
            p14.Add(c14);
            Doc.Add(p14);

            //img.ScaleToFit(385f, 60F); //para icapar y sumicompu

            //img.SetAbsolutePosition(130, 0);
            //Doc.Add(img);

            rutaComprobante = fic;
            Doc.Close();
            //string path = fic;
            //WebClient client = new WebClient();
            //Byte[] buffer = client.DownloadData(path);

            //if (buffer != null)
            //{
            //    Response.ContentType = "application/pdf";

            //    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

            //    Response.TransmitFile(path);
            //}

            datosComprobante = new clsDatosComprobante();
            datosComprobante.nombreArchivo = sNombreArchivo + ".pdf";
            datosComprobante.rutaArchivo = fic;
            datosComprobante.comprobanteBase64 = RecursosCommonsService.getFileBase64(fic);
            datosComprobante.tipoComprobante = "Comprobante Pago Directo";

            respuesta.sPayload = datosComprobante;
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "OK";
            respuesta.sRespuesta.DescripcionError = "Comprobante generado correctamente";
            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "EXCEPTION: GENERAR COMPROBANTE PAGO DIRECTO",
                Forma = "RECURSOS COMMONS SERVICE"
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante Pago Directo";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el comprobante de Pago Directo...";
            return respuesta;
        }
    }

    //-----Para generar el comprobante de Transferencia Interna
    public clsRespuestasJSON<clsDatosComprobante> _GenerarComprobanteTrxInterna(string sCodigoMovimiento, string codigoSocio, out string rutaComprobante, string fechaTrx = "")
    {
        clsRespuestasJSON<clsDatosComprobante> respuesta = new clsRespuestasJSON<clsDatosComprobante> { sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" } };
        clsDatosComprobante datosComprobante;
        rutaComprobante = "";

        DataSet ds;
        try
        {
            if (sCodigoMovimiento.Length == 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "No se puede imprimir el comprobante debido a que no se ha ingresado el código de Movimiento...";
                return respuesta;
            }

            try
            {
                var datosConexionBD = DatosConexionBD;
                var ps = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = ps.DatosIpresionComprobantesTrxInt(codigoSocio, sCodigoMovimiento, "1", "1", out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_GENERAL: RECURSOS REIMPRESION COMPROBANTES",
                            Mensaje = "BD_ERROR: GENERAR COMPROBANTE TRX INTERNA",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR_BD";
                        respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos de la Transferencia Interna...";
                        return respuesta;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL: RECURSOS REIMPRESION COMPROBANTES",
                        Mensaje = "BD_ERROR: DATOS TRANSFERENCIA INTERNA",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos de la Transferencia Interna...";
                    return respuesta;
                }
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex,
                    Mensaje = "EXCEPTION: DATOS TRANSFERENCIA INTERNA",
                    Forma = "RECURSOS REIMPRESION COMPROBANTES"
                });
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.TipoError = "Exception: Obtiene Datos Transfencia Interna";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los datos de la Transferencia Interna...";
                return respuesta;
            }

            clsTexto t = new clsTexto();
            string sUnidad = "C";
            string sNombreDirectorio = "ReimpresionComprobantesTransferencias";
            string sNombreArchivo = "";
            if (fechaTrx != "")
                sNombreArchivo = "ComprobanteTrxInterna_" + sCodigoMovimiento + "_" + ds.Tables[0].Rows[0]["identificacion_socio"].ToString() + "_" + fechaTrx;
            else
                sNombreArchivo = "ComprobanteTrxInterna_" + sCodigoMovimiento;
            string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
            string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";
            Directory.CreateDirectory(sRutaPrincipal);
            File.Delete(fic);

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Adrian Carchipulla");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(20.0f, 20.0f, 80.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            var FontColor1 = new BaseColor(0, 127, 199);
            var FontColor2 = new BaseColor(254, 190, 41);
            Font letraTitulos = FontFactory.GetFont("Tahoma", 11, Font.BOLD, FontColor1);
            Font letraTitulos2 = FontFactory.GetFont("Tahoma", 11, Font.BOLD, FontColor2);

            /////**************INICIO CABECERA******************************

            var FontColor3 = new BaseColor(0, 127, 199);

            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraCajas = FontFactory.GetFont("Tahoma", 11, Font.BOLD, BaseColor.WHITE);

            //-----DATOS CABECERA TABLA---
            PdfPTable tcab0 = new PdfPTable(2);
            tcab0.WidthPercentage = 100;
            tcab0.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab0.HorizontalAlignment = 0;
            float[] widthstcab0 = new float[] { .4f, .4f, };
            tcab0.SetWidths(widthstcab0);
            tcab0.SpacingBefore = 10f;

            PdfPCell celT = new PdfPCell(new Phrase("\n\n\n" + "Comprobante de Transferencia Interna", letraTitulos));
            celT.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celT.HorizontalAlignment = Element.ALIGN_CENTER;
            celT.Colspan = 4;
            tcab0.AddCell(celT);

            PdfPCell celT1 = new PdfPCell(new Phrase("CREA en línea\n\n", letraTitulos2));
            celT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celT1.HorizontalAlignment = Element.ALIGN_CENTER;
            celT1.Colspan = 2;
            tcab0.AddCell(celT1);

            Doc.Add(tcab0);

            /*-----------------------------------------------------------------------
             *         OPCION 1 FECHA TRANSACCION Y NUMERO DE COMPROBANTE INICIO
             * **********************************************************************/
            //------Cabecera Fecha Transacción y Número de Comprobante
            /*PdfPTable tcabA = new PdfPTable(1);
            tcabA.WidthPercentage = 100;
            tcabA.TotalWidth = page.Width - 550;
            //tcabA.LockedWidth = true;
            float[] widthstcabA = new float[] { .2f };
            tcabA.SetWidths(widthstcabA);
            tcabA.SpacingBefore = 1f;

            //--Cabecera para Fecha Transacción y Número de Comprobante
            PdfPTable tDatosFTranNumComp = new PdfPTable(2);
            tDatosFTranNumComp.WidthPercentage = 100;
            tDatosFTranNumComp.TotalWidth = page.Width - 120;
            //tDatosFTranNumComp.HorizontalAlignment = 0;
            //float[] widthsttDatosFTranNumComp = new float[] { .3f, .4f, };
            //tDatosFTranNumComp.SetWidths(widthsttDatosFTranNumComp);
            tDatosFTranNumComp.SpacingBefore = 1f;

            //----Fecha Transacción 
            PdfPCell celFTLabel = new PdfPCell(new Phrase("Fecha transacción: ", letraTitulos));
            celFTLabel.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFTLabel.PaddingBottom = 5f;
            celFTLabel.HorizontalAlignment = Element.ALIGN_RIGHT;
            celFTLabel.PaddingRight = 1f;
            tDatosFTranNumComp.AddCell(celFTLabel);

            PdfPCell celFT = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_TRANSACCION"].ToString()).ToString("dd/MM/yyyy"), letraTitulos2));
            celFT.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFT.PaddingBottom = 5f;
            celFT.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosFTranNumComp.AddCell(celFT);

            //----Número de Comprobante
            PdfPCell celCompLabel = new PdfPCell(new Phrase("Comprobante No.: ", letraTitulos));
            celCompLabel.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCompLabel.PaddingBottom = 5f;
            celCompLabel.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosFTranNumComp.AddCell(celCompLabel);

            PdfPCell celMov = new PdfPCell(new Phrase(sCodigoMovimiento, letraTitulos2));
            celMov.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFTLabel.PaddingRight = 5f;
            celMov.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosFTranNumComp.AddCell(celMov);

            //--Dibujo la Cabecera
            PdfPCell celdCabCFT = new PdfPCell(tDatosFTranNumComp);
            celdCabCFT.BorderColor = new BaseColor(255, 255, 255);
            celdCabCFT.HorizontalAlignment = Element.ALIGN_CENTER;
            celdCabCFT.PaddingRight = 1f;
            celdCabCFT.PaddingLeft = 1f;
            celdCabCFT.PaddingBottom = 1f;
            celdCabCFT.Colspan = 4;
            tcabA.AddCell(celdCabCFT);

            Doc.Add(tcabA);*/

            /*-----------------------------------------------------------------------
             *         OPCION 1 FECHA TRANSACCION Y NUMERO DE COMPROBANTE FIN
             * **********************************************************************/

            /*-----------------------------------------------------------------------
             *         OPCION 2 FECHA TRANSACCION Y NUMERO DE COMPROBANTE INICIO
             * **********************************************************************/
            PdfPTable tDatosFTNC = new PdfPTable(5);
            tDatosFTNC.WidthPercentage = 100;
            tDatosFTNC.TotalWidth = page.Width - 820;
            tDatosFTNC.HorizontalAlignment = 0;
            //float[] widthstDatosFTNC = new float[] { .2f, .1f, .1f, .3f, .1f };
            float[] widthstDatosFTNC = new float[] { .2f, .2f, .2f, .3f, .1f };
            tDatosFTNC.SetWidths(widthstDatosFTNC);
            tDatosFTNC.SpacingBefore = 1f;

            //----Fecha Transacción 
            PdfPCell celFTLabel1 = new PdfPCell(new Phrase("Fecha transacción: ", letraTitulos));
            celFTLabel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFTLabel1.PaddingBottom = 5f;
            celFTLabel1.HorizontalAlignment = Element.ALIGN_LEFT;
            celFTLabel1.PaddingRight = 1f;

            PdfPCell celFT1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_TRANSACCION"].ToString()).ToString("dd/MM/yyyy"), letraTitulos2));
            celFT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celFT1.PaddingBottom = 5f;
            celFT1.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celdvaciaFTrxC = new PdfPCell(new Phrase("", letraCajas));
            celdvaciaFTrxC.UseVariableBorders = true;
            celdvaciaFTrxC.BorderColorLeft = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorRight = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorTop = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.BorderColorBottom = new BaseColor(255, 255, 255);
            celdvaciaFTrxC.HorizontalAlignment = Element.ALIGN_CENTER;

            //----Número de Comprobante
            PdfPCell celCompLabel1 = new PdfPCell(new Phrase("Comprobante No.: ", letraTitulos));
            celCompLabel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCompLabel1.PaddingBottom = 5f;
            celCompLabel1.HorizontalAlignment = Element.ALIGN_RIGHT;
            celFTLabel1.PaddingRight = 1f;

            PdfPCell celMov1 = new PdfPCell(new Phrase(sCodigoMovimiento, letraTitulos2));
            celMov1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celMov1.PaddingBottom = 5f;
            celMov1.HorizontalAlignment = Element.ALIGN_RIGHT;

            tDatosFTNC.AddCell(celFTLabel1);
            tDatosFTNC.AddCell(celFT1);
            tDatosFTNC.AddCell(celdvaciaFTrxC);
            tDatosFTNC.AddCell(celCompLabel1);
            tDatosFTNC.AddCell(celMov1);

            Doc.Add(tDatosFTNC);
            /*-----------------------------------------------------------------------
             *         OPCION 2 FECHA TRANSACCION Y NUMERO DE COMPROBANTE FIN
             * **********************************************************************/

            //-----DATOS CABECERA TABLA---
            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 120;
            //tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f, 0.01f, .3f };
            tcab.SetWidths(widthstcab);
            tcab.SpacingBefore = 10f;

            PdfPCell celd = new PdfPCell(new Phrase("Datos del Ordenante", letraCajas));
            celd.BorderColor = new BaseColor(0, 127, 199);
            celd.BackgroundColor = new BaseColor(0, 127, 199);
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd);

            PdfPCell celdvacia = new PdfPCell(new Phrase("", letraCajas));
            celdvacia.UseVariableBorders = true;
            celdvacia.BorderColorLeft = new BaseColor(0, 127, 199);
            celdvacia.BorderColorRight = new BaseColor(0, 127, 199);
            celdvacia.BorderColorTop = new BaseColor(255, 255, 255);
            celdvacia.BorderColorBottom = new BaseColor(255, 255, 255);
            celdvacia.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celdvacia);

            PdfPCell celd1 = new PdfPCell(new Phrase("Datos de Beneficiario", letraCajas));
            celd1.BorderColor = new BaseColor(0, 127, 199);
            celd1.BackgroundColor = new BaseColor(254, 190, 41);
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd1);
            //-------------FIN DATOS CABECERA TABLA



            //******DATOS DE LA CUENTA ORIGEN****
            Font letraSubtitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenido = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            var FontColor4 = new BaseColor(0, 127, 199);
            Font letraSubTit = FontFactory.GetFont("Tahoma", 9, Font.BOLD, FontColor4);

            PdfPTable tDatosOrigen = new PdfPTable(2);
            tDatosOrigen.WidthPercentage = 100;
            tDatosOrigen.TotalWidth = page.Width - 120;
            tDatosOrigen.HorizontalAlignment = 0;
            float[] widthstDatosOrigen = new float[] { .3f, .4f, };
            tDatosOrigen.SetWidths(widthstDatosOrigen);
            tDatosOrigen.SpacingBefore = 1f;

            PdfPCell celDO1 = new PdfPCell(new Phrase("Socio:", letraSubTit));
            celDO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO1.PaddingBottom = 5f;
            celDO1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO1);

            PdfPCell celDO2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraSubtContenido));
            celDO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO2.PaddingBottom = 5f;
            celDO2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO2);

            //---------------

            PdfPCell celDO3 = new PdfPCell(new Phrase("Cédula:", letraSubTit));
            celDO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO3.PaddingBottom = 5f;
            celDO3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO3);

            PdfPCell celDO4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString(), letraSubtContenido));
            celDO4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO4.PaddingBottom = 5f;
            celDO4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO4);

            //---------------

            PdfPCell celDO5 = new PdfPCell(new Phrase("Cuenta:", letraSubTit));
            celDO5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO5.PaddingBottom = 5f;
            celDO5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO5);

            PdfPCell celDO6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString(), letraSubtContenido));
            celDO6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO6.PaddingBottom = 5f;
            celDO6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO6);

            //---------------

            PdfPCell celDO7 = new PdfPCell(new Phrase("Número de Cuenta:", letraSubTit));
            celDO7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO7.PaddingBottom = 5f;
            celDO7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO7);

            PdfPCell celDO8 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["NUM_CUENTA_ORI"].ToString()), letraSubtContenido));
            celDO8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO8.PaddingBottom = 5f;
            celDO8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO8);

            //-------------------

            /*PdfPCell celDO9 = new PdfPCell(new Phrase("Saldo Disponible:", letraSubtitulo));
            celDO9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO9.PaddingBottom = 5f;
            celDO9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosOrigen.AddCell(celDO9);

            PdfPCell celDO10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CUEN_SALDO_DISP"].ToString(), letraSubtContenido));
            celDO10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDO10.PaddingBottom = 5f;
            celDO10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosOrigen.AddCell(celDO10);*/

            //***********FIN DATOS DE LA CUENTA ORIGEN****************


            //******DATOS DE LA CUENTA DESTINO****
            Font letraSubtituloCD = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoCD = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            PdfPTable tDatosDestino = new PdfPTable(2);
            tDatosDestino.WidthPercentage = 100;
            tDatosDestino.TotalWidth = page.Width - 120;
            tDatosDestino.HorizontalAlignment = 0;
            float[] widthstDatosDestino = new float[] { .3f, .4f, };
            tDatosDestino.SetWidths(widthstDatosDestino);
            tDatosDestino.SpacingBefore = 1f;

            //---------------------
            PdfPCell celCD1 = new PdfPCell(new Phrase("Nombre:", letraSubTit));
            celCD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD1.PaddingBottom = 5f;
            celCD1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD1);

            PdfPCell celCD2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NOMBRES_BENEFICIARIO"].ToString(), letraSubtContenidoCD));
            celCD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD2.PaddingBottom = 5f;
            celCD2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD2);


            //---------------------
            PdfPCell celCD3 = new PdfPCell(new Phrase("Cédula:", letraSubTit));
            celCD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD3.PaddingBottom = 5f;
            celCD3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD3);

            PdfPCell celCD4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["IDENTIFICACION_BENEFICIARIO"].ToString(), letraSubtContenidoCD));
            celCD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD4.PaddingBottom = 5f;
            celCD4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD4);

            //---------------------
            PdfPCell celCD5 = new PdfPCell(new Phrase("E-mail:", letraSubTit));
            celCD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD5.PaddingBottom = 5f;
            celCD5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD5);

            PdfPCell celCD6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["EMAIL_BENEFICIARIO"].ToString(), letraSubtContenidoCD));
            celCD6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD6.PaddingBottom = 5f;
            celCD6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD6);

            //---------------------
            PdfPCell celCD7 = new PdfPCell(new Phrase("Número de Cuenta:", letraSubTit));
            celCD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD7.PaddingBottom = 5f;
            celCD7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosDestino.AddCell(celCD7);

            PdfPCell celCD8 = new PdfPCell(new Phrase(this.emascararCuentas(ds.Tables[0].Rows[0]["NUM_CUENTA_D"].ToString()), letraSubtContenidoCD));
            celCD8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celCD8.PaddingBottom = 5f;
            celCD8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosDestino.AddCell(celCD8);

            //*******FIN DATOS DESTINO*****


            //*****AGREGAMOS LOS DATOS ORIGEN A LA TABLA***
            //------
            PdfPCell celd3 = new PdfPCell(tDatosOrigen);
            celd3.BorderColor = new BaseColor(0, 127, 199);
            celd3.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3.PaddingRight = 1f;
            celd3.PaddingLeft = 1f;
            celd3.PaddingBottom = 1f;
            tcab.AddCell(celd3);

            //*****AGREGAMOS ESPACIO***
            //------
            PdfPCell celd3a = new PdfPCell();
            celd3a.UseVariableBorders = true;
            celd3a.BorderColorLeft = new BaseColor(0, 127, 199);
            celd3a.BorderColorRight = new BaseColor(0, 127, 199);
            celd3a.BorderColorTop = new BaseColor(255, 255, 255);
            celd3a.BorderColorBottom = new BaseColor(255, 255, 255);
            //celd3a.BorderColor = new BaseColor(255, 255, 255);
            celd3a.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3a.PaddingRight = 1f;
            celd3a.PaddingLeft = 1f;
            celd3a.PaddingBottom = 1f;
            tcab.AddCell(celd3a);

            //*****AGREGAMOS LOS DATOS DESTINO A LA TABLA***
            //------
            PdfPCell celd4 = new PdfPCell(tDatosDestino);
            celd4.BorderColor = new BaseColor(0, 127, 199);
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            celd4.PaddingRight = 1f;
            celd4.PaddingLeft = 1f;
            celd4.PaddingBottom = 1f;
            tcab.AddCell(celd4);



            //******OBSSERVACIONES****
            Font letraSubtituloOB = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraSubtContenidoOB = FontFactory.GetFont("Tahoma", 9, Font.NORMAL);

            var FontColor5 = new BaseColor(0, 127, 199);
            Font letraSubTitOB = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContOB = FontFactory.GetFont("Tahoma", 11, FontColor5);

            PdfPTable tDatosObs = new PdfPTable(2);
            tDatosObs.WidthPercentage = 100;
            tDatosObs.TotalWidth = page.Width - 120;
            tDatosObs.HorizontalAlignment = 0;
            float[] widthstDatosObs = new float[] { .3f, .4f, };
            tDatosObs.SetWidths(widthstDatosObs);
            tDatosObs.SpacingBefore = 1f;

            //---------------------
            PdfPCell celOB1 = new PdfPCell(new Phrase("Observaciones:", letraSubTit));
            celOB1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB1.PaddingBottom = 5f;
            celOB1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosObs.AddCell(celOB1);

            PdfPCell celOB2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString().ToUpper(), letraSubtContenidoOB));
            celOB2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celOB2.PaddingBottom = 5f;
            celOB2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosObs.AddCell(celOB2);


            //******VALOR DE LA TRANSACCION****
            Font letraSubtituloVAL = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraSubtContenidoVAL = FontFactory.GetFont("Tahoma", 11, Font.BOLD);

            PdfPTable tDatosVAL = new PdfPTable(2);
            tDatosVAL.WidthPercentage = 100;
            tDatosVAL.TotalWidth = page.Width - 120;
            tDatosVAL.HorizontalAlignment = 0;
            float[] widthstDatosVAL = new float[] { .3f, .4f, };
            tDatosVAL.SetWidths(widthstDatosVAL);
            tDatosVAL.SpacingBefore = 1f;

            //---------------------
            PdfPCell celVAL1 = new PdfPCell(new Phrase("VALOR:", letraSubTit));
            celVAL1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL1.PaddingBottom = 5f;
            celVAL1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDatosVAL.AddCell(celVAL1);

            PdfPCell celVAL2 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_TRANSACCION"].ToString()).ToString("###,##0.00"), letraSubtContenidoVAL));
            celVAL2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celVAL2.PaddingBottom = 5f;
            celVAL2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatosVAL.AddCell(celVAL2);


            //*****AGREGAMOS LAS OBSERVACIONES A LA TABLA***
            //------
            PdfPCell celd5 = new PdfPCell(tDatosObs);
            celd5.BorderColor = new BaseColor(0, 127, 199);
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.PaddingRight = 1f;
            celd5.PaddingLeft = 1f;
            celd5.PaddingBottom = 1f;
            tcab.AddCell(celd5);

            //*****AGREGAMOS cela vacia***
            //------
            PdfPCell celd5a = new PdfPCell();
            celd5a.UseVariableBorders = true;
            celd5a.BorderColorLeft = new BaseColor(0, 127, 199);
            celd5a.BorderColorRight = new BaseColor(0, 127, 199);
            celd5a.BorderColorTop = new BaseColor(255, 255, 255);
            celd5a.BorderColorBottom = new BaseColor(255, 255, 255);
            celd5a.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5a.PaddingRight = 1f;
            celd5a.PaddingLeft = 1f;
            celd5a.PaddingBottom = 1f;
            tcab.AddCell(celd5a);

            //*****AGREGAMOS EL VALOR TOTAL A LA TABLA***
            //------
            PdfPCell celd6 = new PdfPCell(tDatosVAL);
            celd6.BorderColor = new BaseColor(0, 127, 199);
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.PaddingRight = 1f;
            celd6.PaddingLeft = 1f;
            celd6.PaddingBottom = 1f;
            tcab.AddCell(celd6);

            Doc.Add(tcab);

            iTextSharp.text.Chunk c14 = new iTextSharp.text.Chunk
            ("CREAenlínea 01H1 " + DateTime.Now + " SEC " + sCodigoMovimiento + " " + "\n" +
            "Transacción exitosa", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p14 = new iTextSharp.text.Paragraph();
            p14.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p14.Font.IsBold();
            p14.Add(c14);
            Doc.Add(p14);

            Doc.Close();

            rutaComprobante = fic;

            datosComprobante = new clsDatosComprobante();
            datosComprobante.nombreArchivo = sNombreArchivo + ".pdf";
            datosComprobante.rutaArchivo = fic;
            datosComprobante.comprobanteBase64 = RecursosCommonsService.getFileBase64(fic);
            datosComprobante.tipoComprobante = "Comprobante Transferencia Interna";

            respuesta.sPayload = datosComprobante;
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "OK";
            respuesta.sRespuesta.DescripcionError = "Comprobante generado correctamente";
            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "EXCEPTION: GENERAR COMPROBANTE TRANSFERENCIA INTERNA",
                Forma = "RECURSOS REIMPRESION DE COMPROBANTES"
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "Exception: Genera Comprobante Transferencia Interna";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el comprobante de Transferencia Interna...";
            return respuesta;
        }
    }

    //-----Generacion de comprobantes Masivos
    public clsRespuestasJSON _GenerarComprobantesMasivo(string sCodigoSocio, string sFechaInicio, string sFechaFinal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };
        DataSet ds;
        try
        {
            string rutaComprobante = "";
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ds = ps.ObtenerTransaccionesSocio(sCodigoSocio, sFechaInicio, sFechaFinal, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    int contador = 0;

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        string sCodigoMovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                        string sCedulaRuc = ds.Tables[0].Rows[i]["CEDULA_RUC"].ToString();
                        string fechaTrx = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_SISTEMA"]).ToString("ddMMyyyy");

                        if (ds.Tables[0].Rows[i]["TIPO_TRANSFERENCIA"].ToString().Trim() == "TransferenciaSPI")
                        {
                            this._GenerarComprobanteSPI("C", sCodigoMovimiento, sCodigoSocio, out rutaComprobante, fechaTrx);
                        }
                        else if (ds.Tables[0].Rows[i]["TIPO_TRANSFERENCIA"].ToString().Trim() == "TransferenciaPD")
                        {
                            this._GenerarComprobantePagoDirecto("C", sCodigoMovimiento, out rutaComprobante, fechaTrx);

                        }
                        else if (ds.Tables[0].Rows[i]["TIPO_TRANSFERENCIA"].ToString().Trim() == "TransferenciaInterna")
                        {
                            this._GenerarComprobanteTrxInterna(sCodigoMovimiento, sCodigoSocio, out rutaComprobante, fechaTrx);
                        }

                        contador++;
                    }

                    respuesta.CodigoError = "0";
                    respuesta.TipoError = "OK";
                    respuesta.DescripcionError = "Total de comprobantes generados son: " + contador;
                    return respuesta;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodigoSocio,
                        Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                        Mensaje = "EMPTY: GENERAR COMPROBANTES MASIVO DE TRANSFERENCIAS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "EMPTY";
                    respuesta.DescripcionError = "No se ha encontrado transacciones para las fechas ingresadas...";
                    return respuesta;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                    Mensaje = "ERROR: GENERAR COMPROBANTES MASIVO DE TRANSFERENCIAS",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                respuesta.CodigoError = "2";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = "Ha ocurrido un error al generar los comprobantes...";
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "EXCEPTION: GENERAR COMPROBANTES MASIVO DE TRANSFERENCIAS",
                Forma = "RECURSOS COMMONS SERVICE"
            });
            respuesta.CodigoError = "3";
            respuesta.TipoError = "Exception: Genera Comprobantes Masivo de Transacciones";
            respuesta.DescripcionError = "Ha ocurrido un error al momento de recuperar los datos de las transacciones...";
            return respuesta;
        }
    }

    /**
     * Metodo para enmascarar cuentas bancarias y número de tarjetas.
     */
    public string emascararCuentas(string cta)
    {
        string ctaenmascarada = "";
        try
        {
            //Variables Generales
            string ctaAux = cta;
            int tamanioCtaAux = cta.Length;
            string startCta = "";
            string endCta = "";
            int tamanioMainCta = 0;
            string mainCta = "";

            if (tamanioCtaAux >= 14) //--OK
            {
                startCta = ctaAux.Substring(0, 4);
                endCta = ctaAux.Substring(ctaAux.Length - 4, 4);
                tamanioMainCta = tamanioCtaAux - startCta.Length - endCta.Length;
            }
            else if (tamanioCtaAux >= 10 && tamanioCtaAux < 14) //--OK
            {
                startCta = ctaAux.Substring(0, 3);
                endCta = ctaAux.Substring(ctaAux.Length - 3, 3);
                tamanioMainCta = tamanioCtaAux - startCta.Length - endCta.Length;
            }
            else if (tamanioCtaAux >= 6 && tamanioCtaAux < 10) //--OK
            {
                startCta = ctaAux.Substring(0, 2);
                endCta = ctaAux.Substring(ctaAux.Length - 2, 2);

                if (tamanioCtaAux == 6)
                {
                    tamanioMainCta = tamanioCtaAux - startCta.Length;

                }
                else if (tamanioCtaAux == 7)
                {
                    tamanioMainCta = tamanioCtaAux - startCta.Length - 1;
                }
                else if (tamanioCtaAux == 8)
                {
                    tamanioMainCta = tamanioCtaAux - startCta.Length - endCta.Length;
                }
                else if (tamanioCtaAux == 9)
                {
                    tamanioMainCta = tamanioCtaAux - startCta.Length - 2;
                }
            }
            else if (tamanioCtaAux >= 4 && tamanioCtaAux < 6) //--OK
            {
                startCta = ctaAux.Substring(0, 1);
                endCta = ctaAux.Substring(ctaAux.Length - 2, 2);

                if (tamanioCtaAux == 4)
                    tamanioMainCta = tamanioCtaAux - startCta.Length + 2;

                if (tamanioCtaAux == 5)
                    tamanioMainCta = tamanioCtaAux - startCta.Length + 1;
            }
            else if (tamanioCtaAux >= 3 && tamanioCtaAux < 4)//--OK
            {
                startCta = ctaAux.Substring(0, 2);
                endCta = ctaAux.Substring(ctaAux.Length - 1, 1);
                tamanioMainCta = tamanioCtaAux - endCta.Length + 3;
            }
            else if (tamanioCtaAux <= 2 && tamanioCtaAux > 0) //--OK
            {
                if (tamanioCtaAux == 2)
                {
                    startCta = ctaAux.Substring(0, 1);
                    endCta = ctaAux.Substring(ctaAux.Length - 1, 1);
                    tamanioMainCta = tamanioCtaAux - endCta.Length + 5;
                }

                if (tamanioCtaAux == 1)
                {
                    tamanioMainCta = 7;
                    for (int j = 0; j < tamanioMainCta; j++)
                    {
                        mainCta += "X";
                    }

                    ctaenmascarada = mainCta + cta;
                    return ctaenmascarada;
                }
            }
            else
            {
                ctaenmascarada = "00000000";
                return ctaenmascarada;
            }

            for (int j = 0; j < tamanioMainCta; j++)
            {
                mainCta += "X";
            }

            ctaenmascarada = startCta + mainCta + endCta;

            return ctaenmascarada;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : ENMASCARAR CUENTAS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE ENMASCARAR LA CUENTA",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return ctaenmascarada;
        }
    }
}