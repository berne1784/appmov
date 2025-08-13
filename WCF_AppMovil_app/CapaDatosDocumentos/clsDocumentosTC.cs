using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using CapaDatos;
using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using System.Data;
using System.Globalization;

namespace CapaDatosDocumentos
{
    public class clsDocumentosTC
    {
        string[] datosConexionBD = new string[3];
        r2d2 r = new r2d2();
        Numalet let = new Numalet();
        clsTexto t = new clsTexto();

        public void GeneraDocSolicitudTC(string sCodigoCliente, string sCodigoSocio, string codigoSucursal, string cupo, string nombrePlastico, string tipoLugarEntrega, string direccionEntrega,
                                         out clsRespuestasJSON sRespuesta, out string sRuta)
        {

            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";
            sRuta = "";

            string sLugarnacimiento = "", sProfesion = "", sTipoIdentificacion = "", sEstadoCivil = "", sGenero = "";

            try
            {
                clsTexto t = new clsTexto();
                string sUnidad = "C";
                string sNombreDirectorio = "SolicitudesTC";
                string sNombreArchivo = "Solicitud_" + sCodigoCliente;
                string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
                string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";

                Directory.CreateDirectory(sRutaPrincipal);
                File.Delete(fic);

                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.A4);

                Doc.AddAuthor("Adrian Carchipulla");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

                //Estos valores dimensionan el margen de la pagina
                Doc.SetMargins(30.0f, 30.0f, 100.0f, 70f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
                PDFFooterTC pdf = new PDFFooterTC();
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
                pdf.sRutaEncabezado = @"\Images\tc\header_SOL_TC.png";
                pdf.sRutaPiePagina = @"\Images\tc\footer_SOL_TC.png";
                pdf.sTitulo = "SOLICITUD DE TARJETA DE CRÉDITO MASTERCARD";
                writer.PageEvent = pdf;

                Doc.Open();

                BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font letraNegrita = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font letravalorblanco = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD, BaseColor.WHITE);

                PdfPTable tcAut = new PdfPTable(2);
                tcAut.WidthPercentage = 100;
                tcAut.TotalWidth = page.Width - 90;
                tcAut.HorizontalAlignment = 0;
                float[] widthstcAut = new float[] { .3f, .3f };
                tcAut.SetWidths(widthstcAut);

                PdfPTable tcAut2 = new PdfPTable(2);
                tcAut2.WidthPercentage = 100;
                tcAut2.TotalWidth = page.Width - 90;
                tcAut2.HorizontalAlignment = 0;
                float[] widthstcAut2 = new float[] { .3f, .3f };
                tcAut2.SetWidths(widthstcAut2);

                //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letraTitulos1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


                //PdfPTable tTitulo = new PdfPTable(1);
                //tTitulo.WidthPercentage = 100;
                //tTitulo.TotalWidth = page.Width - 90;
                ////tTitulo.LockedWidth = true;
                //tTitulo.HorizontalAlignment = 0;
                //float[] widthstTitulo = new float[] { .6f };
                //tTitulo.SetWidths(widthstTitulo);
                //tTitulo.SpacingBefore = .10f;

                /*******************************************************************
                 *                CABECERA SECCIONES DOCUMENTO
                 ******************************************************************/

                //DATOS DE LA TARJETA
                PdfPTable tcab1 = new PdfPTable(2);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 90;
                tcab1.LockedWidth = true;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .5f, .1f };
                tcab1.SetWidths(widthstcab1);

                //INFORMACION DEL SOLICITANTE
                PdfPTable tcab2 = new PdfPTable(2);
                tcab2.WidthPercentage = 100;
                tcab2.TotalWidth = page.Width - 90;
                tcab2.HorizontalAlignment = 0;
                tcab2.LockedWidth = true;
                float[] widthstcab2 = new float[] { .5f, .1f };
                tcab2.SetWidths(widthstcab2);

                //OCUPACION DEL SOLICITANTE EN CASO DE SER EMPLEADO
                PdfPTable tcab3 = new PdfPTable(2);
                tcab3.WidthPercentage = 100;
                tcab3.TotalWidth = page.Width - 90;
                tcab3.HorizontalAlignment = 0;
                tcab3.LockedWidth = true;
                float[] widthstcab3 = new float[] { .5f, .1f };
                tcab3.SetWidths(widthstcab3);

                //INFORMACION FINANCIERA SOCIO
                PdfPTable tcab4 = new PdfPTable(2);
                tcab4.WidthPercentage = 100;
                tcab4.TotalWidth = page.Width - 90;
                tcab4.HorizontalAlignment = 0;
                tcab4.LockedWidth = true;
                float[] widthstcab4 = new float[] { .5f, .1f };
                tcab4.SetWidths(widthstcab4);

                //REFERNCIAS PERSONALES
                PdfPTable tcab5 = new PdfPTable(2);
                tcab5.WidthPercentage = 100;
                tcab5.TotalWidth = page.Width - 90;
                tcab5.HorizontalAlignment = 0;
                tcab5.LockedWidth = true;
                float[] widthstcab5 = new float[] { .5f, .1f };
                tcab5.SetWidths(widthstcab5);

                //DECLARACIONES Y AUTORIZACIONES
                PdfPTable tcab6 = new PdfPTable(2);
                tcab6.WidthPercentage = 100;
                tcab6.TotalWidth = page.Width - 90;
                tcab6.HorizontalAlignment = 0;
                tcab6.LockedWidth = true;
                float[] widthstcab6 = new float[] { .5f, .1f };
                tcab6.SetWidths(widthstcab6);

                //FIRMA
                PdfPTable tcab7 = new PdfPTable(2);
                tcab7.WidthPercentage = 100;
                tcab7.TotalWidth = page.Width - 90;
                tcab7.HorizontalAlignment = 0;
                tcab7.LockedWidth = true;
                float[] widthstcab7 = new float[] { .5f, .1f };
                tcab7.SetWidths(widthstcab7);

                PdfPTable tcab8 = new PdfPTable(2);
                tcab8.WidthPercentage = 100;
                tcab8.TotalWidth = page.Width - 90;
                tcab8.HorizontalAlignment = 0;
                tcab8.LockedWidth = true;
                float[] widthstcab8 = new float[] { .5f, .1f };
                tcab8.SetWidths(widthstcab8);

                PdfPTable tcab9 = new PdfPTable(2);
                tcab9.WidthPercentage = 100;
                tcab9.TotalWidth = page.Width - 90;
                tcab9.HorizontalAlignment = 0;
                tcab9.LockedWidth = true;
                float[] widthstcab9 = new float[] { .5f, .1f };
                tcab9.SetWidths(widthstcab9);


                /*******************************************************************
                 *                DETALLE SECCIONES DOCUMENTO
                 ******************************************************************/
                PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
                                                                      // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng.HorizontalAlignment = 0;
                float[] widthstsolIng = new float[] { .1f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

                PdfPTable tsolIng1 = new PdfPTable(2);
                tsolIng1.WidthPercentage = 100;
                tsolIng1.TotalWidth = page.Width - 90;
                tsolIng1.HorizontalAlignment = 0;
                float[] widthstsolIng1 = new float[] { .3f, .5f };
                tsolIng1.SetWidths(widthstsolIng1);
                tsolIng1.SpacingAfter = 10f;

                PdfPTable tsolIng2 = new PdfPTable(2);
                tsolIng2.WidthPercentage = 100;
                tsolIng2.TotalWidth = page.Width - 90;
                tsolIng2.HorizontalAlignment = 0;
                float[] widthstsolIng2 = new float[] { .3f, .5f };
                tsolIng2.SetWidths(widthstsolIng2);
                tsolIng2.SpacingAfter = 10f;

                PdfPTable tsolIng3 = new PdfPTable(2);
                tsolIng3.WidthPercentage = 100;
                tsolIng3.TotalWidth = page.Width - 90;
                tsolIng3.HorizontalAlignment = 0;
                float[] widthstsolIng3 = new float[] { .3f, .5f };
                tsolIng3.SetWidths(widthstsolIng3);

                PdfPTable tsolIng4 = new PdfPTable(2);
                tsolIng4.WidthPercentage = 100;
                tsolIng4.TotalWidth = page.Width - 90;
                tsolIng4.HorizontalAlignment = 0;
                float[] widthstsolIng4 = new float[] { .3f, .5f };
                tsolIng4.SetWidths(widthstsolIng4);

                PdfPTable tsolIng5 = new PdfPTable(2);
                tsolIng5.WidthPercentage = 100;
                tsolIng5.TotalWidth = page.Width - 90;
                tsolIng5.HorizontalAlignment = 0;
                float[] widthstsolIng5 = new float[] { .3f, .5f };
                tsolIng5.SetWidths(widthstsolIng5);

                PdfPTable tsolIng6 = new PdfPTable(2);
                tsolIng6.WidthPercentage = 100;
                tsolIng6.TotalWidth = page.Width - 90;
                tsolIng6.HorizontalAlignment = 0;
                float[] widthstsolIng6 = new float[] { .3f, .5f };
                tsolIng6.SetWidths(widthstsolIng6);

                PdfPTable tsolIng7 = new PdfPTable(2);
                tsolIng7.WidthPercentage = 100;
                tsolIng7.TotalWidth = page.Width - 90;
                tsolIng7.HorizontalAlignment = 0;
                float[] widthstsolIng7 = new float[] { .3f, .5f };
                tsolIng7.SetWidths(widthstsolIng7);

                PdfPTable tsolIng8 = new PdfPTable(2);
                tsolIng8.WidthPercentage = 100;
                tsolIng8.TotalWidth = page.Width - 90;
                tsolIng8.HorizontalAlignment = 0;
                float[] widthstsolIng8 = new float[] { .3f, .5f };
                tsolIng8.SetWidths(widthstsolIng8);

                PdfPTable tbenefi = new PdfPTable(3);
                tbenefi.WidthPercentage = 100;
                tbenefi.HorizontalAlignment = 0;
                float[] widthstbenefi = new float[] { .04f, .04f, .03f };
                tbenefi.SetWidths(widthstbenefi);



                ////---------------Tablas Flujo de Informacion Socios----------------////

                //ACTIVOS
                PdfPTable tfinfA = new PdfPTable(2);
                tfinfA.WidthPercentage = 20;
                tfinfA.HorizontalAlignment = 0;
                float[] widths = new float[] { .3f, .1f };
                tfinfA.SetWidths(widths);
                //tfinf.SpacingBefore = 20f
                //tfinf.SpacingAfter = 30f;

                //PASIVOS
                PdfPTable tfinfP = new PdfPTable(2);
                tfinfP.WidthPercentage = 20;
                tfinfP.HorizontalAlignment = 1;
                float[] widths1 = new float[] { .3f, .1f };
                tfinfP.SetWidths(widths1);

                //INGRESOS
                PdfPTable tfinfI = new PdfPTable(2);
                tfinfI.WidthPercentage = 100;
                tfinfI.TotalWidth = page.Width - 20;
                tfinfI.HorizontalAlignment = 0;
                float[] widths2 = new float[] { .3f, .1f };
                tfinfI.SetWidths(widths2);

                //EGRESOS
                PdfPTable tfinfE = new PdfPTable(2);
                tfinfE.WidthPercentage = 100;
                tfinfE.TotalWidth = page.Width - 20;
                //tfinf3.LockedWidth = true;
                tfinfE.HorizontalAlignment = 1;
                float[] widths3 = new float[] { .3f, .1f };
                tfinfE.SetWidths(widths3);

                PdfPTable tfinf4 = new PdfPTable(1);
                tfinf4.WidthPercentage = 100;
                tfinf4.TotalWidth = page.Width - 330;
                //tfinf3.LockedWidth = true;
                tfinf4.HorizontalAlignment = 1;
                float[] widths4 = new float[] { .2f };
                tfinf4.SetWidths(widths4);
                tfinf4.SpacingAfter = 20f;


                PdfPTable tfinf4a = new PdfPTable(1);
                tfinf4a.WidthPercentage = 100;
                tfinf4a.TotalWidth = page.Width - 330;
                //tfinf3.LockedWidth = true;
                tfinf4a.HorizontalAlignment = 1;
                float[] widths4a = new float[] { .2f };
                tfinf4a.SetWidths(widths4a);
                tfinf4a.SpacingAfter = 20f;

                PdfPTable tfinf6 = new PdfPTable(2);
                tfinf6.WidthPercentage = 100;
                tfinf6.TotalWidth = page.Width - 90;
                tfinf6.HorizontalAlignment = 0;
                float[] widths6 = new float[] { .3f, .3f };
                tfinf6.SetWidths(widths6);
                //tfinf6.SpacingAfter = 20f;

                PdfPTable tfinf7 = new PdfPTable(2);
                tfinf7.WidthPercentage = 100;
                tfinf7.TotalWidth = page.Width - 90;
                tfinf7.HorizontalAlignment = 0;
                float[] widths7 = new float[] { .3f, .3f };
                tfinf7.SetWidths(widths7);
                //tfinf7.SpacingBefore = 40f;
                //tfinf7.SpacingAfter = 20f;

                PdfPTable tfinf8 = new PdfPTable(2);
                tfinf8.WidthPercentage = 100;
                tfinf8.TotalWidth = page.Width - 90;
                tfinf8.HorizontalAlignment = 2;
                float[] widths8 = new float[] { .3f, .3f };
                tfinf8.SetWidths(widths8);
                tfinf8.SpacingAfter = 20f;

                PdfPTable tfinf9 = new PdfPTable(2);
                tfinf9.WidthPercentage = 100;
                tfinf9.TotalWidth = page.Width - 90;
                tfinf9.HorizontalAlignment = 2;
                float[] widths9 = new float[] { .3f, .3f };
                tfinf9.SetWidths(widths9);
                tfinf9.SpacingAfter = 20f;


                /////PARA IMAGEN---
                PdfPTable tTitCuadro = new PdfPTable(2);
                tTitCuadro.WidthPercentage = 100;
                tTitCuadro.TotalWidth = page.Width - 90;
                tTitCuadro.HorizontalAlignment = 0;
                float[] widthsTitCuadro = new float[] { .1f, .1f };
                tTitCuadro.SetWidths(widthsTitCuadro);

                /////PARA TITULO---
                PdfPTable tTit1 = new PdfPTable(1);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .2f };
                tTit1.SetWidths(widthsTit1);

                ////----------------------------------------------------------------////

                string sError = "";
                string Mensaje;
                string sPVError;

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsProcedimientosSolicitudTC clsProceduresTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                DataSet dsSolTC = clsProceduresTC.ConsultaDatosSolicitudTC(sCodigoSocio, "1", out sPVError, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : DATOS SOLICITUD TC";
                    sRespuesta.DescripcionError = sError;
                    return;
                }

                DatosSolcitudTC datosSolicitud = new DatosSolcitudTC();
                if (dsSolTC.Tables[0].Rows.Count > 0)
                {
                    datosSolicitud.sFechaSistema = Convert.ToDateTime(dsSolTC.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString()).ToString("dd/MMMM/yyyy");
                    datosSolicitud.sEmail = dsSolTC.Tables[0].Rows[0]["EMAIL"].ToString();
                    datosSolicitud.sCupo = cupo;
                    datosSolicitud.sNombrePlastico = nombrePlastico;
                    datosSolicitud.sTipoLugarEntrega = tipoLugarEntrega;
                    datosSolicitud.sDireccionEntrega = direccionEntrega;
                }

                clsProceduresTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtSocio = clsProceduresTC.ConsultaInformacionSocio(sCodigoSocio, "1", out Mensaje, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : DATOS SOCIO";
                    sRespuesta.DescripcionError = sError;
                    return;
                }

                string sTotActivos, sTotPasivos, sTotPatriminio, sTotIngreso, sTotEgresos;
                clsProceduresTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtInfoFinanSocio = clsProceduresTC.ConsultaInfoFinancieraSocio("1", sCodigoSocio, out sTotActivos, out sTotPasivos, out sTotPatriminio,
                                                                                       out sTotIngreso, out sTotEgresos, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : INFORMACIÓN FINANCIERA SOCIO";
                    sRespuesta.DescripcionError = "Error al obtener la Información Financiera del Socio";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsProceduresTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet d1 = clsProceduresTC.CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + codigoSucursal, out sError);
                string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsProceduresTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet d2 = clsProceduresTC.CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtSocio.Tables[0].Rows[0]["MCLI_LUGNACI"].ToString(), out sError);
                if (d2.Tables[0].Rows.Count == 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "Verificar el Lugar de Nacimiento";
                    sRespuesta.DescripcionError = sError;
                    return;
                }
                sLugarnacimiento = d2.Tables[0].Rows[0]["descripcion"].ToString();

                sProfesion = dtSocio.Tables[0].Rows[0]["NOMBRE_PROFESION"].ToString();

                ///// TIPO DE IDENTIFICACION /////
                if (dtSocio.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString().Trim().Equals("C"))
                {
                    sTipoIdentificacion = "CÉDULA";
                }
                if (dtSocio.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString().Trim().Equals("P"))
                {
                    sTipoIdentificacion = "PASAPORTE";
                }
                if (dtSocio.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString().Trim().Equals("R"))
                {
                    sTipoIdentificacion = "RUC";
                }

                ////// ESTADO CIVIL /////
                sEstadoCivil = dtSocio.Tables[0].Rows[0]["NOMBRE_ESTADO_CIVIL"].ToString().Trim();

                ///// GENERO /////
                sGenero = dtSocio.Tables[0].Rows[0]["NOMBRE_SEXO"].ToString().Trim();

                string nombresCompletoSocio = dtSocio.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " + dtSocio.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " + dtSocio.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();

                ///// CABECERA DOCUMENTO /////
                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"\Images\logo1.png");
                //imagen.BorderWidth = 0;
                //imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                //float percentage = 0.0f;
                //percentage = 100 / imagen.Width;
                //imagen.ScalePercent(percentage * 100);
                //imagen.ScaleAbsolute(80, 40);

                //PdfPCell celdaImg = new PdfPCell((imagen));
                //celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
                //celdaImg.UseVariableBorders = true;
                ////celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                //celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdaImg.PaddingTop = 1f;
                //tTitCuadro.AddCell(celdaImg);

                //PdfPCell celltit = new PdfPCell(new Phrase("SOLICITUD DE TARJETA DE CRÉDITO MASTERCARD", letraTitulos1));
                //celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celltit.HorizontalAlignment = Element.ALIGN_LEFT;
                //tTitulo.AddCell(celltit);

                //PdfPCell celda1 = new PdfPCell((tTitulo));
                //celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                //celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                //tTitCuadro.AddCell(celda1);

                //Doc.Add(tTitCuadro);

                //// DATOS DE LA TARJTA
                PdfPCell cellcab0 = new PdfPCell(new Phrase("DATOS DE LA TARJETA ", letraTabla));
                cellcab0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab0.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab0.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab0);
                tcab1.SpacingAfter = 10f;

                PdfPCell cellcab0b = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab0b.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab0b.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab0b.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab0b);

                Doc.Add(tcab1);

                PdfPCell celdDTa1a = new PdfPCell(new Phrase("Cupo Solicitado: ", letravalor));
                celdDTa1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa1a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa1b = new PdfPCell(new Phrase("  : " + Convert.ToDecimal(datosSolicitud.sCupo).ToString("###,##0.00"), letravalor));
                celdDTa1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa1b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa2a = new PdfPCell(new Phrase("Nombre en la Tarjeta: ", letravalor));
                celdDTa2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa2a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa2b = new PdfPCell(new Phrase("  : " + datosSolicitud.sNombrePlastico, letravalor));
                celdDTa2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa2b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa3a = new PdfPCell(new Phrase("Notificación Estado de Cuenta: ", letravalor));
                celdDTa3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa3a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa3b = new PdfPCell(new Phrase("  : " + datosSolicitud.sEmail, letravalor));
                celdDTa3b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa3b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa4a = new PdfPCell(new Phrase("Lugar de Entrega: ", letravalor));
                celdDTa4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa4a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa4b = new PdfPCell(new Phrase("  : " + datosSolicitud.sTipoLugarEntrega, letravalor));
                celdDTa4b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa4b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa5a = new PdfPCell(new Phrase("Agencia/ Dirección de Entrega:  ", letravalor));
                celdDTa5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa5a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celdDTa5b = new PdfPCell(new Phrase("  : " + datosSolicitud.sDireccionEntrega, letravalor));
                celdDTa5b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDTa5b.HorizontalAlignment = Element.ALIGN_LEFT;

                tsolIng1.AddCell(celdDTa1a);
                tsolIng1.AddCell(celdDTa1b);
                tsolIng1.AddCell(celdDTa2a);
                tsolIng1.AddCell(celdDTa2b);
                tsolIng1.AddCell(celdDTa3a);
                tsolIng1.AddCell(celdDTa3b);
                tsolIng1.AddCell(celdDTa4a);
                tsolIng1.AddCell(celdDTa4b);
                tsolIng1.AddCell(celdDTa5a);
                tsolIng1.AddCell(celdDTa5b);
                Doc.Add(tsolIng1);

                /////INFORMACION DEL SOLICITANTE
                PdfPCell cellcab1 = new PdfPCell(new Phrase("INFORMACIÓN DEL SOLICITANTE ", letraTabla));
                cellcab1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(cellcab1);
                tcab2.SpacingAfter = 10f;

                PdfPCell cellcab1a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab1a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab1a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab1a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(cellcab1a);

                Doc.Add(tcab2);

                PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio", letravalor));
                celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd0a = new PdfPCell(new Phrase("  : " + dtSocio.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), letravalor));
                celd0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd4 = new PdfPCell(new Phrase("Nombres Completos", letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd4a = new PdfPCell(new Phrase("  : " + nombresCompletoSocio, letravalor));
                celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. Cédula", letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd5a = new PdfPCell(new Phrase("  : " + dtSocio.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                celd5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación", letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                celd6.Colspan = 1;

                PdfPCell celd6a = new PdfPCell(new Phrase("  : " + sTipoIdentificacion, letravalor));
                celd6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celd7 = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento", letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                celd7.Colspan = 1;

                PdfPCell celd7a = new PdfPCell(new Phrase("  : " + sLugarnacimiento + " " + Convert.ToDateTime(dtSocio.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToLongDateString(), letravalor));
                celd7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7a.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd7a.Colspan = 2;

                PdfPCell celd8 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd8.Colspan = 2;

                PdfPCell celd8a = new PdfPCell(new Phrase("  : " + dtSocio.Tables[0].Rows[0]["NOMBRE_LUGNACI"].ToString(), letravalor));
                celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd8.Colspan = 2;

                PdfPCell celd9 = new PdfPCell(new Phrase("Estado Civil", letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9a = new PdfPCell(new Phrase("  : " + sEstadoCivil, letravalor));
                celd9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9b = new PdfPCell(new Phrase("Género", letravalor));
                celd9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9b.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9b.Colspan = 1;

                PdfPCell celd9c = new PdfPCell(new Phrase("  : " + sGenero, letravalor));
                celd9c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9c.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9d = new PdfPCell(new Phrase("Profesión", letravalor));
                celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9d.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9d.Colspan = 1;

                PdfPCell celd9e = new PdfPCell(new Phrase("  : " + sProfesion, letravalor));
                celd9e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9e.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica", letravalor));
                celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9f.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9f.Colspan = 1;

                PdfPCell celd9g = new PdfPCell(new Phrase("  : " + dtSocio.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));// txtDescSector.Text
                celd9g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9g.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal", letravalor));
                celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9j.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9j.Colspan = 1;

                PdfPCell celd9k = new PdfPCell(new Phrase("  : " + dtSocio.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                celd9k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9l = new PdfPCell(new Phrase("Domicilio", letravalor));
                celd9l.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9l.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9l.Colspan = 1;

                PdfPCell celd9m = new PdfPCell(new Phrase("  : " + dtSocio.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSocio.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSocio.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                celd9m.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9m.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9n = new PdfPCell(new Phrase("País/Cantón/Ciudad", letravalor));
                celd9n.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9n.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9n.Colspan = 1;

                PdfPCell celd9o = new PdfPCell(new Phrase("  : " + dtSocio.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                celd9o.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9o.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9o.Colspan = 4;

                PdfPCell celd9p = new PdfPCell(new Phrase("Teléfono Convencional", letravalor));
                celd9p.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9p.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9p.Colspan = 1;

                PdfPCell celd9q = new PdfPCell(new Phrase("  : " + dtSocio.Tables[5].Rows[0]["mcli_telefonos"].ToString(), letravalor));
                celd9q.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9q.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9r = new PdfPCell(new Phrase("Teléfono Celular", letravalor));
                celd9r.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9r.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9r.Colspan = 1;

                PdfPCell celd9s = new PdfPCell(new Phrase("  : " + dtSocio.Tables[3].Rows[0]["numero"].ToString(), letravalor));
                celd9s.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9s.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9t = new PdfPCell(new Phrase("Tipo de Vivienda", letravalor));
                celd9t.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9t.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9t.Colspan = 1;

                PdfPCell celd9u = new PdfPCell(new Phrase("  : " + dtSocio.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));
                celd9u.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9u.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9v = new PdfPCell(new Phrase("Tiempo de Residencia", letravalor));
                celd9v.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9v.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9w = new PdfPCell(new Phrase("  : " + dtSocio.Tables[5].Rows[0]["Tiempo_Residencia"].ToString() + " - Año(s)", letravalor));
                celd9w.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9w.HorizontalAlignment = Element.ALIGN_LEFT;

                tsolIng2.AddCell(celd0);
                tsolIng2.AddCell(celd0a);
                tsolIng2.AddCell(celd4);
                tsolIng2.AddCell(celd4a);
                tsolIng2.AddCell(celd5);
                tsolIng2.AddCell(celd5a);
                tsolIng2.AddCell(celd6);
                tsolIng2.AddCell(celd6a);
                tsolIng2.AddCell(celd7);
                tsolIng2.AddCell(celd7a);
                tsolIng2.AddCell(celd8);
                tsolIng2.AddCell(celd8a);
                tsolIng2.AddCell(celd9);
                tsolIng2.AddCell(celd9a);
                tsolIng2.AddCell(celd9b);
                tsolIng2.AddCell(celd9c);
                tsolIng2.AddCell(celd9d);
                tsolIng2.AddCell(celd9e);
                tsolIng2.AddCell(celd9f);
                tsolIng2.AddCell(celd9g);
                tsolIng2.AddCell(celd9j);
                tsolIng2.AddCell(celd9k);
                tsolIng2.AddCell(celd9l);
                tsolIng2.AddCell(celd9m);
                tsolIng2.AddCell(celd9n);
                tsolIng2.AddCell(celd9o);
                tsolIng2.AddCell(celd9p);
                tsolIng2.AddCell(celd9q);
                tsolIng2.AddCell(celd9r);
                tsolIng2.AddCell(celd9s);
                tsolIng2.AddCell(celd9t);
                tsolIng2.AddCell(celd9u);
                tsolIng2.AddCell(celd9v);
                tsolIng2.AddCell(celd9w);
                Doc.Add(tsolIng2);

                //// OCUPACION DEL SOLICITANTE EN CASO DE SER EMPLEADO
                PdfPCell cellcab3 = new PdfPCell(new Phrase("OCUPACIÓN DEL SOLICITANTE EN CASO DE SER EMPLEADO", letraTabla));
                cellcab3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab3.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab3.AddCell(cellcab3);
                tcab3.SpacingBefore = 10f;
                tcab3.SpacingAfter = 10f;

                PdfPCell cellcab3a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab3a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab3a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab3a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab3.AddCell(cellcab3a);

                Doc.Add(tcab3);

                PdfPCell celOcup1a = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalor));
                celOcup1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup1a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup1a.Colspan = 1;

                PdfPCell celOcup1b = new PdfPCell(new Phrase("  : " + dtSocio.Tables[6].Rows[0]["RAZON_SOCIAL"].ToString(), letravalor));
                celOcup1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup1b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup2a = new PdfPCell(new Phrase("Cargo que desempeña", letravalor));
                celOcup2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup2a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup2a.Colspan = 1;

                PdfPCell celOcup2b = new PdfPCell(new Phrase("  : " + dtSocio.Tables[6].Rows[0]["CARGO"].ToString(), letravalor));
                celOcup2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup2b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup3a = new PdfPCell(new Phrase("Fecha de Ingreso", letravalor));
                celOcup3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup3a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup3a.Colspan = 1;

                PdfPCell celOcup3b = new PdfPCell(new Phrase("  : " + dtSocio.Tables[6].Rows[0]["FECHA_INGRESO"].ToString(), letravalor));
                celOcup3b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup3b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup4a = new PdfPCell(new Phrase("Sueldo", letravalor));
                celOcup4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup4a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup4a.Colspan = 1;

                PdfPCell celOcup4b = new PdfPCell(new Phrase("  : " + Convert.ToDecimal(dtSocio.Tables[0].Rows[0]["SUELDO_PROMEDIO_MENSUAL"].ToString()).ToString("###,##0.00"), letravalor));
                celOcup4b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup4b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup5a = new PdfPCell(new Phrase("Actividad de la Empresa", letravalor));
                celOcup5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup5a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup5a.Colspan = 1;

                string actividadEmpresa = dtSocio.Tables[6].Rows[0]["OBSERVACIONES"].ToString() != "" ? dtSocio.Tables[6].Rows[0]["OBSERVACIONES"].ToString() : "S/N";
                PdfPCell celOcup5b = new PdfPCell(new Phrase("  : " + actividadEmpresa, letravalor));
                celOcup5b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup5b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup6a = new PdfPCell(new Phrase("Teléfono", letravalor));
                celOcup6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup6a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup6a.Colspan = 1;

                PdfPCell celOcup6b = new PdfPCell(new Phrase("  : " + dtSocio.Tables[6].Rows[0]["TELEFONO"].ToString(), letravalor));
                celOcup6b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup6b.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup7a = new PdfPCell(new Phrase("Dirección", letravalor));
                celOcup7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup7a.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup7a.Colspan = 1;

                PdfPCell celOcup7b = new PdfPCell(new Phrase("  : " + dtSocio.Tables[6].Rows[0]["DIRECCION"].ToString(), letravalor));
                celOcup7b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup7b.HorizontalAlignment = Element.ALIGN_LEFT;


                tsolIng3.AddCell(celOcup1a);
                tsolIng3.AddCell(celOcup1b);
                tsolIng3.AddCell(celOcup2a);
                tsolIng3.AddCell(celOcup2b);
                tsolIng3.AddCell(celOcup3a);
                tsolIng3.AddCell(celOcup3b);
                tsolIng3.AddCell(celOcup4a);
                tsolIng3.AddCell(celOcup4b);
                tsolIng3.AddCell(celOcup5a);
                tsolIng3.AddCell(celOcup5b);
                tsolIng3.AddCell(celOcup6a);
                tsolIng3.AddCell(celOcup6b);
                tsolIng3.AddCell(celOcup7a);
                tsolIng3.AddCell(celOcup7b);

                Doc.Add(tsolIng3);

                //// INFORMACION FINANCIERA SOCIO
                PdfPCell cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DEL SOCIO", letraTabla));
                cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(cellcab6);
                tcab4.SpacingBefore = 10f;
                tcab4.SpacingAfter = 10f;

                PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(cellcab6a);
                Doc.Add(tcab4);

                CultureInfo cultures = new CultureInfo("en-US");
                //Activos 
                PdfPCell cellDes = new PdfPCell(new Phrase(" ", letraTabla)); cellDes.BorderColor = iTextSharp.text.BaseColor.WHITE; //cellDes.Colspan = 3;
                PdfPCell cellVal = new PdfPCell(new Phrase(" ", letraTabla)); cellVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotA = new PdfPCell(new Paragraph(" TOTAL ACTIVOS    " + Convert.ToDecimal(sTotActivos, cultures).ToString("###,##0.00"), letravalorTot)); cellTotA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotP = new PdfPCell(new Paragraph(" TOTAL PASIVOS    " + Convert.ToDecimal(sTotPasivos, cultures).ToString("###,##0.00"), letravalorTot)); cellTotP.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotI = new PdfPCell(new Paragraph(" TOTAL INGRESOS   " + Convert.ToDecimal(sTotIngreso, cultures).ToString("###,##0.00"), letravalorTot)); cellTotI.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotG = new PdfPCell(new Paragraph(" TOTAL EGRESOS    " + Convert.ToDecimal(sTotEgresos, cultures).ToString("###,##0.00"), letravalorTot)); cellTotG.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //PATRIMONIO
                PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(sTotPatriminio, cultures).ToString("###,##0.00"), letravalorPat)); cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(sTotPatriminio, cultures).ToString("###,##0.00"), letravalorPat)); cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //INGRESOS-EGRESOS
                decimal dIngresosEgresos = 0;
                //creating an object of NumberFormatInfo
                NumberFormatInfo provider = new NumberFormatInfo();
                provider.NumberDecimalSeparator = ".";
                provider.NumberGroupSeparator = ",";
                dIngresosEgresos = Convert.ToDecimal(sTotIngreso, provider) - Convert.ToDecimal(sTotEgresos, provider);
                PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(dIngresosEgresos).ToString("###,##0.00"), letravalorPat)); cellIngEgr.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //ACTIVO
                tfinfA.AddCell(cellDes);
                tfinfA.AddCell(cellVal);
                //PASIVO
                tfinfP.AddCell(cellDes);
                tfinfP.AddCell(cellVal);
                //INGRESO
                tfinfI.AddCell(cellDes);
                tfinfI.AddCell(cellVal);
                //GASTOS
                tfinfE.AddCell(cellDes);
                tfinfE.AddCell(cellVal);

                //ACTIVOS
                foreach (DataRow fila in dtInfoFinanSocio.Tables[0].Rows)
                {
                    //tfinf.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor))); 
                    tfinfA.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinfA.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

                }
                //PASIVOS 
                foreach (DataRow fila in dtInfoFinanSocio.Tables[1].Rows)
                {
                    //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinfP.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinfP.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

                }
                //INGRESOS
                foreach (DataRow fila in dtInfoFinanSocio.Tables[2].Rows)
                {
                    //tfinf2.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinfI.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinfI.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                }
                //EGRESOS
                foreach (DataRow fila in dtInfoFinanSocio.Tables[3].Rows)
                {
                    //tfinf3.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinfE.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinfE.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                }

                tfinf8.AddCell(cellTotA);
                tfinf8.AddCell(cellTotP);
                tfinf9.AddCell(cellTotI);
                tfinf9.AddCell(cellTotG);


                PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
                PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTabla));

                PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", letraTabla));
                PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", letraTabla));

                cell.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell3.BorderColor = iTextSharp.text.BaseColor.WHITE;

                tfinf6.AddCell(cell);
                tfinf6.AddCell(cell1);
                tfinf7.AddCell(cell2);
                tfinf7.AddCell(cell3);
                tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;

                //ACTIVOS
                PdfPCell celdaA = new PdfPCell((tfinfA));
                celdaA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaA.HorizontalAlignment = Element.ALIGN_LEFT;
                tfinf6.AddCell(celdaA);
                //PASIVOS
                PdfPCell celdaP = new PdfPCell((tfinfP));
                celdaP.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(celdaP);
                //INGRESOS
                PdfPCell celdaI = new PdfPCell((tfinfI));
                celdaI.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaI.HorizontalAlignment = Element.ALIGN_LEFT;
                tfinf7.AddCell(celdaI);
                //EGRESOS
                PdfPCell celdaE = new PdfPCell((tfinfE));
                celdaE.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaE.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(celdaE);

                Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);

                //// REFERENCIAS PERSONALES
                if (dtSocio.Tables[10].Rows.Count > 0)
                {
                    PdfPCell cellcab7 = new PdfPCell(new Phrase("REFERENCIAS PERSONALES", letraTabla));
                    cellcab7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellcab7.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab5.AddCell(cellcab7);
                    tcab5.SpacingBefore = 10f;
                    tcab5.SpacingAfter = 10f;

                    PdfPCell cellcab7a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                    cellcab7a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    cellcab7a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                    cellcab7a.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab5.AddCell(cellcab7a);

                    Doc.Add(tcab5);

                    for (int i = 0; i < dtSocio.Tables[10].Rows.Count; i++)
                    {

                        PdfPCell celRefPer = new PdfPCell(new Phrase("Nombre", letravalor));
                        celRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer.Colspan = 2;

                        PdfPCell celRefPer1 = new PdfPCell(new Phrase("  : " + dtSocio.Tables[10].Rows[i]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                        celRefPer1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celRefPer2 = new PdfPCell(new Phrase("Dirección", letravalor));
                        celRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer2.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer4.Colspan = 2;

                        PdfPCell celRefPer3 = new PdfPCell(new Phrase("  : " + dtSocio.Tables[10].Rows[i]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                        celRefPer3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer4.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer8.Colspan = 2;

                        PdfPCell celRefPer5 = new PdfPCell(new Phrase("  : " + dtSocio.Tables[10].Rows[i]["RPER_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
                        celRefPer5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5.AddCell(celRefPer);
                        tsolIng5.AddCell(celRefPer1);
                        tsolIng5.AddCell(celRefPer2);
                        tsolIng5.AddCell(celRefPer3);
                        tsolIng5.AddCell(celRefPer4);
                        tsolIng5.AddCell(celRefPer5);
                    }
                }
                Doc.Add(tsolIng5);

                //// DECLARACIONES Y AUTORIZACIONES
                PdfPCell cellcab11 = new PdfPCell(new Phrase("DECLARACIONES Y AUTORIZACIONES", letraTabla));
                cellcab11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab11.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab6.AddCell(cellcab11);
                tcab6.SpacingBefore = 10f;
                tcab6.SpacingAfter = 10f;

                PdfPCell cellcab11a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab11a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab11a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab11a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab6.AddCell(cellcab11a);
                Doc.Add(tcab6);

                PdfPCell celDecAut1 = new PdfPCell(new Phrase("Yo, " + nombresCompletoSocio + ", "
                + " CC. " + dtSocio.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + " declaro expresamente que previo a suscribir la "
                + "presente solicitud; he sido completamente instruida e informada de los planes de recompensa, servicios, costos, cargos, "
                + "servicios adicionales, beneficios y los términos y condiciones respecto al uso, manejo y mantenimiento de la tarjeta de "
                + "crédito emitida por la COOPERATIVA DE AHORRO Y CREDITO CREA LTDA. \n\n", letravalor));
                celDecAut1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut1.Colspan = 2;
                tsolIng6.AddCell(celDecAut1);

                PdfPCell celDecAut3 = new PdfPCell(new Phrase("Declaro que conozco y acepto que, en caso de que requiera utilizar la tarjeta de crédito en el exterior de manera física "
                + "deberé solicitar una autorización a la Cooperativa y asumiré los costos de prestaciones en el exterior de tarjetas de crédito; "
                + "valores que deberán ajustarse al tarifario que me ha sido informado y entregado a la firma del contrato.\n\n", letravalor));
                celDecAut3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut3.Colspan = 2;
                tsolIng6.AddCell(celDecAut3);

                PdfPCell celDecAut2 = new PdfPCell(new Phrase("Declaro que toda la información contenida en esta solicitud es verdadera y en caso de que se presenten inconsistencias de "
                + "cualquier tipo acudiré a la Cooperativa inmediatamente a modificar o regularizar conforme sea oportuno.\n\n", letravalor));
                celDecAut2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut2.Colspan = 2;
                tsolIng6.AddCell(celDecAut2);

                PdfPCell celDecAut4 = new PdfPCell(new Phrase("Autorizo a la Cooperativa CREA a solicitar, recabar, acceder y obtener en cualquier momento, las veces que sean "
                + "necesarias y, a través de cualquier fuente, los datos e información personal  que repose, este contenida, o pudiera ser "
                + "prevista o brindada, por el Sistema Nacional  de Registros de Datos Públicos, burós de información de crédito, servicios "
                + "de información estadísticas, sociodemográfica, comportamiento e historial crediticio, información económica y/o "
                + "financiera, y de contabilidad y cualquier otra que se necesite o se encuentre en cualquier institución pública o privada y "
                + "declara que se somete al tratamiento de los datos establecidos e informados por la Cooperativa.\n\n", letravalor));
                celDecAut4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut4.Colspan = 2;
                tsolIng6.AddCell(celDecAut4);

                PdfPCell celDecAut5 = new PdfPCell(new Phrase("El socio solicita y autoriza que en caso de requerir de cambio de clave de la tarjeta de crédito  pueda realizar por medio "
                + "del servicio de Chatbot de la Cooperativa. La Cooperativa no será responsable del uso y manipulación que tenga el socio "
                + "para acceder y manipular este servicio por medio de su aplicativo de WhatsApp. \n\n", letravalor));
                celDecAut5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut5.Colspan = 2;
                tsolIng6.AddCell(celDecAut5);

                PdfPCell celDecAut6 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información transacciones y otras pérdidas causadas por "
                + "fallos en su computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es "
                + "responsable por daños ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, "
                + "malware, hackers u otros daños que puedan introducirse en su equipo en el transcurso de la interacción por internet. \n\n", letravalor));
                celDecAut6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut6.Colspan = 2;
                tsolIng6.AddCell(celDecAut6);

                PdfPCell celDecAut7 = new PdfPCell(new Phrase("Al utilizar  los servicios electrónicos, el SOCIO  conoce que las interacciones por internet nunca serán totalmente "
                + "privadas ni seguras, y  que el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa "
                + "CREA interponga todas las medidas de seguridad necesarias para proteger el contenido de las transacciones o "
                + "comunicaciones, CREA no se hace responsable por cualquier acceso por terceros o violaciones que se pudiera presentar "
                + "en el transcurso de la manipulación de los servicios electrónicos. \n\n", letravalor));
                celDecAut7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut7.Colspan = 2;
                tsolIng6.AddCell(celDecAut7);

                PdfPCell celDecAut8 = new PdfPCell(new Phrase("El tarjetahabiente autoriza para que  la Cooperativa por medio de su chatbot “Mari” así como por los demás canales "
                + "electrónicos oficiales de la Cooperativa CREA realice llamadas informativas, le envíe publicidad, por gestión de cobro, "
                + "promocionales, encuestas de servicios, o notificaciones, información de sus movimientos transaccionales o cualquier "
                + "información sobre su tarjeta a los números telefónicos y/o correo(s) electrónico(s) por mi registrados en la Cooperativa y, "
                + "los que se actualicen en el futuro. Así mismo, autorizo para que se utilice mi dirección de domicilio o laboral registrada "
                + "para las gestiones contenidas en esta cláusula. \n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng6.AddCell(celDecAut8);

                PdfPCell celDecAut9 = new PdfPCell(new Phrase("De conformidad con lo previsto en la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy "
                + "expresamente mi consentimiento a fin de que los documentos generados puedan ser materializados en cualquier momento "
                + "a elección del acreedor, para el uso que estime conveniente. \n\n", letravalor));
                celDecAut9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut9.Colspan = 2;
                tsolIng6.AddCell(celDecAut9);

                Doc.Add(tsolIng6);

                //// REGISTRO DE FIRMAS
                PdfPCell cellcab12 = new PdfPCell(new Phrase("REGISTRO DE FIRMAS", letraTabla));
                cellcab12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab12.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab12.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab7.AddCell(cellcab12);
                tcab7.SpacingBefore = 10f;
                tcab7.SpacingAfter = 10f;

                PdfPCell cellcab12a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab12a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab12a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab12a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab7.AddCell(cellcab12a);
                Doc.Add(tcab7);

                PdfPCell celfirmas = new PdfPCell(new Phrase("Tipo de Cuenta :     FIRMA DEL SOLICITANTE" /*+ dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString()*/ + "  \n\n\n\n\n", letravalor));
                celfirmas.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmas.HorizontalAlignment = Element.ALIGN_LEFT;
                celfirmas.Colspan = 2;
                tsolIng7.AddCell(celfirmas);

                string[] arrayNombres = dtSocio.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Split(' ');
                string nombreFirma = arrayNombres[0].ToLower();
                string apellidoFirma = dtSocio.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().ToLower();
                Font letraFirma = FontFactory.GetFont(FontFactory.TIMES_ITALIC, 09, Font.NORMAL);

                PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(UppercaseFirst(nombreFirma) + " " + UppercaseFirst(apellidoFirma), letraFirma));
                celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                celfirmaTitularCursiva.Colspan = 2;
                tsolIng7.AddCell(celfirmaTitularCursiva);

                PdfPCell celfirmaTitular = new PdfPCell(new Phrase("________________________________\n"
                + "Firma Titular" + "\n"
                + nombresCompletoSocio + "\n"
                + dtSocio.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n\n\n", letravalor));
                celfirmaTitular.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmaTitular.HorizontalAlignment = Element.ALIGN_CENTER;
                celfirmaTitular.Colspan = 2;
                tsolIng7.AddCell(celfirmaTitular);

                PdfPCell celFSol = new PdfPCell(new Phrase("Fecha de Solicitud: " + datosSolicitud.sFechaSistema, letravalor));
                celFSol.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFSol.HorizontalAlignment = Element.ALIGN_LEFT;
                celFSol.Colspan = 2;
                tsolIng7.AddCell(celFSol);

                Doc.Add(tsolIng7);


                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

                Doc.Close();
                string path = fic;

                sRuta = path;

                sRespuesta.DescripcionError = "Se genero correctamente el Documento de Solicitud TC";
                sRespuesta.TipoError = "DOCUMENTO SOLICITUD TC : OK";
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "Exception : GENERAR SOLICITUD TC";
                sRespuesta.DescripcionError = ex.Message + "";
                return;
            }
        }

        public static string UppercaseFirst(string s)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            // Return char and concat substring.
            return char.ToUpper(s[0]) + s.Substring(1);
        }
    }
}
