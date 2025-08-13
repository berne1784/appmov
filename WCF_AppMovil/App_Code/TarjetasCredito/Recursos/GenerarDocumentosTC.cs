using CapaDatosDocumentos;
using CapaDatosTarjetasDeCredito;
using CapaModelo;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de GenerarDocumentosTC
/// </summary>
public class GenerarDocumentosTC : RecursosBaseService
{
    const string codEmpresa = "1";
    public GenerarDocumentosTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public clsRespuestasJSON ImpresionSolicitud(string sNroSolicitud, string codigoSocio, out string rutaArchivo)
    {
        string sLugarnacimiento = "", sLugarnacimientoGar = "", sProfesion = "", sProfesionGar = "", sTipoPersona = "",
            sTipoIdentificacion = "", sTipoIdentificacionGar = "", sEstadoCivil = "", sGenero = "", sEstadoCivilGar = "", sGeneroGar = "";
        DataSet dt = null, dtGar = null, dtn = null, dtnGar = null, dtj, dti, dtiGar = null, dtc = null, dtb = null, dtgen = null, dtFluFin = null, dtfirmas = null;
        DataSet dtipcGar = null, dtfirmanteGar = null;

        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" };
        rutaArchivo = "";

        try
        {
            string sUnidad = "C";
            string sNombreDirectorio = "SolicitudesTCTemp";
            string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
            string fic = sRutaPrincipal + @"\" + "SolIngTarjetaCred_" + sNroSolicitud + ".pdf";

            Directory.CreateDirectory(sRutaPrincipal);
            File.Delete(fic);

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new Document(PageSize.A4, 15f, 15f, 80f, 185f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter pdfWriter = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            pdfWriter.PageEvent = new HeaderFooterSolicitud();
            Doc.Open();
            try
            {
                //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letravaItalic = FontFactory.GetFont(FontFactory.TIMES, 10, Font.ITALIC);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letraTitulos1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


                PdfPTable tTitulo = new PdfPTable(1);
                tTitulo.WidthPercentage = 100;
                tTitulo.TotalWidth = page.Width;
                //tTitulo.LockedWidth = true;
                tTitulo.HorizontalAlignment = 0;
                float[] widthstTitulo = new float[] { .6f };
                tTitulo.SetWidths(widthstTitulo);
                tTitulo.SpacingBefore = .10f;

                PdfPTable tcab0 = new PdfPTable(2);
                tcab0.WidthPercentage = 100;
                tcab0.TotalWidth = page.Width;
                tcab0.LockedWidth = true;
                tcab0.HorizontalAlignment = 0;
                float[] widthstcab0 = new float[] { .5f, .1f };
                tcab0.SetWidths(widthstcab0);

                PdfPTable tcab1 = new PdfPTable(2);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width;
                tcab1.LockedWidth = true;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .5f, .1f };
                tcab1.SetWidths(widthstcab1);


                PdfPTable tcab2 = new PdfPTable(2);
                tcab2.WidthPercentage = 100;
                tcab2.TotalWidth = page.Width;
                tcab2.HorizontalAlignment = 0;
                tcab2.LockedWidth = true;
                float[] widthstcab2 = new float[] { .5f, .1f };
                tcab2.SetWidths(widthstcab2);


                PdfPTable tcab3 = new PdfPTable(2);
                tcab3.WidthPercentage = 100;
                tcab3.TotalWidth = page.Width;
                tcab3.HorizontalAlignment = 0;
                tcab3.LockedWidth = true;
                float[] widthstcab3 = new float[] { .5f, .1f };
                tcab3.SetWidths(widthstcab3);

                PdfPTable tcab4 = new PdfPTable(2);
                tcab4.WidthPercentage = 100;
                tcab4.TotalWidth = page.Width;
                tcab4.HorizontalAlignment = 0;
                tcab4.LockedWidth = true;
                float[] widthstcab4 = new float[] { .5f, .1f };
                tcab4.SetWidths(widthstcab4);

                PdfPTable tcab5 = new PdfPTable(2);
                tcab5.WidthPercentage = 100;
                tcab5.TotalWidth = page.Width;
                tcab5.HorizontalAlignment = 0;
                tcab5.LockedWidth = true;
                float[] widthstcab5 = new float[] { .5f, .1f };
                tcab5.SetWidths(widthstcab5);

                PdfPTable tcab6 = new PdfPTable(2);
                tcab6.WidthPercentage = 100;
                tcab6.TotalWidth = page.Width;
                tcab6.HorizontalAlignment = 0;
                tcab6.LockedWidth = true;
                float[] widthstcab6 = new float[] { .5f, .1f };
                tcab6.SetWidths(widthstcab6);

                PdfPTable tcab7 = new PdfPTable(2);
                tcab7.WidthPercentage = 100;
                tcab7.TotalWidth = page.Width;
                tcab7.HorizontalAlignment = 0;
                tcab7.LockedWidth = true;
                float[] widthstcab7 = new float[] { .5f, .1f };
                tcab7.SetWidths(widthstcab7);

                PdfPTable tcab8 = new PdfPTable(2);
                tcab8.WidthPercentage = 100;
                tcab8.TotalWidth = page.Width;
                tcab8.HorizontalAlignment = 0;
                tcab8.LockedWidth = true;
                float[] widthstcab8 = new float[] { .5f, .1f };
                tcab8.SetWidths(widthstcab8);

                PdfPTable tcab9 = new PdfPTable(2);
                tcab9.WidthPercentage = 100;
                tcab9.TotalWidth = page.Width;
                tcab9.HorizontalAlignment = 0;
                tcab9.LockedWidth = true;
                float[] widthstcab9 = new float[] { .5f, .1f };
                tcab9.SetWidths(widthstcab9);

                PdfPTable tcab10 = new PdfPTable(2);
                tcab10.WidthPercentage = 100;
                tcab10.TotalWidth = page.Width;
                tcab10.HorizontalAlignment = 0;
                tcab10.LockedWidth = true;
                float[] widthstcab10 = new float[] { .5f, .1f };
                tcab10.SetWidths(widthstcab10);

                PdfPTable tcab11 = new PdfPTable(2);
                tcab11.WidthPercentage = 100;
                tcab11.TotalWidth = page.Width;
                tcab11.HorizontalAlignment = 0;
                tcab11.LockedWidth = true;
                float[] widthstcab11 = new float[] { .5f, .1f };
                tcab11.SetWidths(widthstcab11);

                PdfPTable tcab12 = new PdfPTable(2);
                tcab12.WidthPercentage = 100;
                tcab12.TotalWidth = page.Width;
                tcab12.HorizontalAlignment = 0;
                tcab12.LockedWidth = true;
                float[] widthstcab12 = new float[] { .5f, .1f };
                tcab12.SetWidths(widthstcab12);

                PdfPTable tcab13 = new PdfPTable(2);
                tcab13.WidthPercentage = 100;
                tcab13.TotalWidth = page.Width;
                tcab13.HorizontalAlignment = 0;
                tcab13.LockedWidth = true;
                float[] widthstcab13 = new float[] { .5f, .1f };
                tcab13.SetWidths(widthstcab13);

                PdfPTable tcab14 = new PdfPTable(2);
                tcab14.WidthPercentage = 100;
                tcab14.TotalWidth = page.Width - 90;
                tcab14.HorizontalAlignment = 0;
                tcab14.LockedWidth = true;
                float[] widthstcab14 = new float[] { .5f, .1f };
                tcab14.SetWidths(widthstcab14);

                PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng.TotalWidth = page.Width;                 //Le damos el tamaño de la tabla
                                                                 // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng.HorizontalAlignment = 0;
                float[] widthstsolIng = new float[] { .1f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

                PdfPTable tsolIng0 = new PdfPTable(3);
                tsolIng0.WidthPercentage = 100;
                tsolIng0.TotalWidth = page.Width;
                tsolIng0.HorizontalAlignment = 0;
                float[] widthstsolIng0 = new float[] { .3f, .4f, .3f };
                tsolIng0.SetWidths(widthstsolIng0);
                //tsolIng1.SpacingBefore = 10f;

                PdfPTable tsolIng1 = new PdfPTable(3);
                tsolIng1.WidthPercentage = 100;
                tsolIng1.TotalWidth = page.Width;
                tsolIng1.HorizontalAlignment = 0;
                float[] widthstsolIng1 = new float[] { .3f, .4f, .3f };
                tsolIng1.SetWidths(widthstsolIng1);
                //tsolIng1.SpacingBefore = 10f;

                PdfPTable tsolIng2 = new PdfPTable(2);
                tsolIng2.WidthPercentage = 100;
                tsolIng2.TotalWidth = page.Width;
                tsolIng2.HorizontalAlignment = 0;
                float[] widthstsolIng2 = new float[] { .3f, .5f };
                tsolIng2.SetWidths(widthstsolIng2);
                tsolIng2.SpacingAfter = 10f;

                PdfPTable tsolIng3 = new PdfPTable(3);
                tsolIng3.WidthPercentage = 100;
                tsolIng3.TotalWidth = page.Width;
                tsolIng3.HorizontalAlignment = 0;
                float[] widthstsolIng3 = new float[] { .3f, .4f, .3f };
                tsolIng3.SetWidths(widthstsolIng3);

                PdfPTable tsolIng4 = new PdfPTable(2);
                tsolIng4.WidthPercentage = 100;
                tsolIng4.TotalWidth = page.Width;
                tsolIng4.HorizontalAlignment = 0;
                float[] widthstsolIng4 = new float[] { .3f, .5f };
                tsolIng4.SetWidths(widthstsolIng4);

                PdfPTable tsolIng5a = new PdfPTable(2);
                tsolIng5a.WidthPercentage = 100;
                tsolIng5a.TotalWidth = page.Width;
                tsolIng5a.HorizontalAlignment = 0;
                float[] widthstsolIng5a = new float[] { .3f, .5f };
                tsolIng5a.SetWidths(widthstsolIng5a);

                PdfPTable tsolIng5b = new PdfPTable(3);
                tsolIng5b.WidthPercentage = 100;
                tsolIng5b.TotalWidth = page.Width;
                tsolIng5b.HorizontalAlignment = 0;
                float[] widthstsolIng5b = new float[] { .3f, .4f, .3f };
                tsolIng5b.SetWidths(widthstsolIng5b);

                PdfPTable tsolIng5c = new PdfPTable(2);
                tsolIng5c.WidthPercentage = 100;
                tsolIng5c.TotalWidth = page.Width;
                tsolIng5c.HorizontalAlignment = 0;
                float[] widthstsolIng5c = new float[] { .3f, .5f };
                tsolIng5c.SetWidths(widthstsolIng5c);

                PdfPTable tsolIng5d = new PdfPTable(2);
                tsolIng5d.WidthPercentage = 100;
                tsolIng5d.TotalWidth = page.Width;
                tsolIng5d.HorizontalAlignment = 0;
                float[] widthstsolIng5d = new float[] { .3f, .5f };
                tsolIng5d.SetWidths(widthstsolIng5d);

                PdfPTable tsolIng5e = new PdfPTable(2);
                tsolIng5e.WidthPercentage = 100;
                tsolIng5e.TotalWidth = page.Width;
                tsolIng5e.HorizontalAlignment = 0;
                float[] widthstsolIng5e = new float[] { .3f, .5f };
                tsolIng5e.SetWidths(widthstsolIng5e);

                PdfPTable tsolIng5f = new PdfPTable(2);
                tsolIng5f.WidthPercentage = 100;
                tsolIng5f.TotalWidth = page.Width;
                tsolIng5f.HorizontalAlignment = 0;
                float[] widthstsolIng5f = new float[] { .3f, .5f };
                tsolIng5f.SetWidths(widthstsolIng5f);

                PdfPTable tsolIng5g = new PdfPTable(2);
                tsolIng5g.WidthPercentage = 100;
                tsolIng5g.TotalWidth = page.Width;
                tsolIng5g.HorizontalAlignment = 0;
                float[] widthstsolIng5g = new float[] { .3f, .5f };
                tsolIng5g.SetWidths(widthstsolIng5g);

                PdfPTable tsolIng5h = new PdfPTable(2);
                tsolIng5h.WidthPercentage = 100;
                tsolIng5h.TotalWidth = page.Width;
                tsolIng5h.HorizontalAlignment = 0;
                float[] widthstsolIng5h = new float[] { .3f, .5f };
                tsolIng5h.SetWidths(widthstsolIng5h);

                PdfPTable tsolIng5i = new PdfPTable(2);
                tsolIng5i.WidthPercentage = 100;
                tsolIng5i.TotalWidth = page.Width;
                tsolIng5i.HorizontalAlignment = 0;
                float[] widthstsolIng5i = new float[] { .5f, .5f };
                tsolIng5i.SetWidths(widthstsolIng5i);

                PdfPTable tsolIng5j = new PdfPTable(2);
                tsolIng5j.WidthPercentage = 100;
                tsolIng5j.TotalWidth = page.Width;
                tsolIng5j.HorizontalAlignment = 0;
                float[] widthstsolIng5j = new float[] { .3f, .5f };
                tsolIng5j.SetWidths(widthstsolIng5j);

                PdfPTable tsolIng5 = new PdfPTable(6);
                tsolIng5.WidthPercentage = 100;
                tsolIng5.HorizontalAlignment = 0;
                float[] widthstsolIng5 = new float[] { .04f, .04f, .03f, .03f, .03f, .02f };
                tsolIng5.SetWidths(widthstsolIng5);

                PdfPTable tsolIng6 = new PdfPTable(6);
                tsolIng6.WidthPercentage = 100;
                tsolIng6.HorizontalAlignment = 0;
                float[] widthstsolIng6 = new float[] { .04f, .04f, .03f, .03f, .03f, .02f };
                tsolIng6.SetWidths(widthstsolIng6);

                PdfPTable tbenefi = new PdfPTable(3);
                tbenefi.WidthPercentage = 100;
                tbenefi.HorizontalAlignment = 0;
                float[] widthstbenefi = new float[] { .04f, .04f, .03f };
                tbenefi.SetWidths(widthstbenefi);



                ////---------------Tablas Flujo de Informacion Socios----------------////

                PdfPTable tfinf = new PdfPTable(2);
                tfinf.WidthPercentage = 20;
                tfinf.HorizontalAlignment = 0;
                float[] widths = new float[] { .3f, .3f };
                tfinf.SetWidths(widths);
                //tfinf.SpacingBefore = 20f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tfinf1 = new PdfPTable(2);
                tfinf1.WidthPercentage = 20;
                tfinf1.HorizontalAlignment = 1;
                float[] widths1 = new float[] { .3f, .3f };
                tfinf1.SetWidths(widths1);

                PdfPTable tfinf2 = new PdfPTable(2);
                tfinf2.WidthPercentage = 100;
                tfinf2.TotalWidth = page.Width - 20;
                tfinf2.HorizontalAlignment = 0;
                float[] widths2 = new float[] { .3f, .3f };
                tfinf2.SetWidths(widths2);

                PdfPTable tfinf3 = new PdfPTable(2);
                tfinf3.WidthPercentage = 100;
                tfinf3.TotalWidth = page.Width - 20;
                //tfinf3.LockedWidth = true;
                tfinf3.HorizontalAlignment = 1;
                float[] widths3 = new float[] { .3f, .3f };
                tfinf3.SetWidths(widths3);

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

                PdfPTable tfinf6 = new PdfPTable(4);
                tfinf6.WidthPercentage = 100;
                tfinf6.TotalWidth = page.Width;
                tfinf6.HorizontalAlignment = 0;
                float[] widths6 = new float[] { .3f, .3f, .3f, .3f };
                tfinf6.SetWidths(widths6);
                //tfinf6.SpacingAfter = 20f;


                PdfPTable tfinf7 = new PdfPTable(4);
                tfinf7.WidthPercentage = 100;
                tfinf7.TotalWidth = page.Width;
                tfinf7.HorizontalAlignment = 0;
                float[] widths7 = new float[] { .3f, .3f, .3f, .3f };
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

                PdfPTable tTit1 = new PdfPTable(1);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .2f };
                tTit1.SetWidths(widthsTit1);

                ////----------------------------------------------------------------////

                string sError = "";
                string Mensaje;

                var datosConexionBD = DatosConexionBD;
                clsProceduresDocsTC tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                DataSet dtSo = tcDocs.CargarDatosP_RECUPERA_SOCIOS(codigoSocio, codEmpresa, out Mensaje, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR DATOS SOCIO";
                    respuesta.DescripcionError = sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dt = tcDocs.p_obtiene_socios_gen(codigoSocio, codEmpresa, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR DATOS GENERALES";
                    respuesta.DescripcionError = "p_obtiene_socios_gen: " + sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dtn = tcDocs.p_bsolingre_natural(codigoSocio, codEmpresa, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR DATOS SOCIO NATURAL";
                    respuesta.DescripcionError = "p_bsolingre_natural: " + sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dtj = tcDocs.p_bsolingre_juridica(codEmpresa, codigoSocio, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR DATOS SOCIO JURIDICO";
                    respuesta.DescripcionError = "p_bsolingre_juridica: " + sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dti = tcDocs.p_obtiene_ref_personales(codigoSocio, codEmpresa, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR REFERENCIAS PERSONALES";
                    respuesta.DescripcionError = "p_obtiene_ref_personales: " + sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dtc = tcDocs.p_obtiene_ref_comerciales(codigoSocio, codEmpresa, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR REFERENCIAS COMERCIALES";
                    respuesta.DescripcionError = "p_obtiene_ref_comerciales: " + sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dtb = tcDocs.p_obtiene_ref_bancarias(codigoSocio, codEmpresa, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR REFERENCIAS BANCARIAS";
                    respuesta.DescripcionError = "p_obtiene_ref_bancarias: " + sError;
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dtgen = tcDocs.p_bsolingre(codigoSocio, codEmpresa, out sError);
                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR SOCIO NATURAL";
                    respuesta.DescripcionError = "p_bsolingre: " + sError;
                    return respuesta;
                }

                //--Para obtener la edad del Socio
                string sqlFecNacSocio = String.Format(@"SELECT
                                                            f_calcula_edad_anios(pn.fecha_nacimiento, sysdate) anios,
                                                            f_calcula_edad_meses(pn.fecha_nacimiento, sysdate) meses,
                                                            f_calcula_edad_dias(pn.fecha_nacimiento, sysdate)  dias
                                                        FROM
                                                            vimacoop.pers_personas           s
                                                            LEFT JOIN vimacoop.pers_personas_naturales pn ON pn.codigo_persona = s.codigo_persona
                                                        WHERE
                                                            s.codigo_persona = {0}", codigoSocio);


                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtEdadSocio = tcDocs.CargarDatosSql(sqlFecNacSocio, out sError);
                if (sError.Length == 0)
                {
                    if (dtEdadSocio.Tables[0].Rows.Count == 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "Informacion Edad Socio";
                        respuesta.DescripcionError = "No se encontro información del Socio";
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "Informacion Edad Socio";
                    respuesta.DescripcionError = sError;
                    return respuesta;
                }



                //dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, txtNroSocio.Text, out sActivos, out sPasivos,
                //														out sPatrimonio, out sIngresos, out Egresos, out sError);

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dtFluFin = tcDocs.recuperaDatosSolicitud("1", codigoSocio, sNroSolicitud, out sError);

                decimal dPasivoPatrimonio = 0;// Convert.ToDecimal(sPasivos) + Convert.ToDecimal(sPatrimonio);
                decimal dIngresosEgresos = 0;//Convert.ToDecimal(sIngresos) - Convert.ToDecimal(Egresos);

                decimal dActivos = 0, dPasivos = 0, dIngresos = 0, dEgresos = 0, dPatrimonio = 0, dSueldoPromedio = 0;

                if (sError.Length != 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR INFORMACION FLUJO";
                    respuesta.DescripcionError = sError;
                    return respuesta;
                }
                else
                {
                    for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                    {
                        dIngresos = dIngresos + Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
                        /*if (dtFluFin.Tables[2].Rows[i]["CODIGO"].ToString() == "4.01")
                        {
                            dSueldoPromedio = Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
                        }*/
                    }
                    for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                    {
                        dEgresos = dEgresos + Convert.ToDecimal(dtFluFin.Tables[3].Rows[i]["VALOR"].ToString());
                    }
                    for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                    {
                        dActivos = dActivos + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                    }
                    for (int p = 0; p < dtFluFin.Tables[5].Rows.Count; p++)
                    {
                        dPasivos = dPasivos + Convert.ToDecimal(dtFluFin.Tables[5].Rows[p]["VALOR"].ToString());
                    }

                    dPatrimonio = dActivos - dPasivos;
                }

                dPasivoPatrimonio = dPasivos + dPatrimonio;

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtipc = tcDocs.CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                            + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                            + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                            + "from capta_cuentas_socios cs "
                                                                            + "where cs.codigo_socio=" + codigoSocio
                                                                            + "and codigo_producto in (1,9,10,12) and rownum=1", out sError);

                if (dtipc.Tables[0].Rows.Count == 0)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "Información";
                    respuesta.DescripcionError = "El socio aun no tiene Cuentas Asignadas";
                    return respuesta;
                }

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtfirmante = tcDocs.CargarDatosCuentasFirmantes(dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), "1", "1", "1",
                                                                                          "1", out sError);

                //Ciudad del Ejecutivo
                //DataSet d1 = tcDocs.CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError);
                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet d1 = tcDocs.CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + dtFluFin.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString(), out sError);
                string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet d2 = tcDocs.CargarDatosSql("select parroquia from VIMACOOP.vista_lugares where codigo_lugar = '" + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString()+"'", out sError);
                    if (d2.Tables[0].Rows.Count == 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "Información";
                        respuesta.DescripcionError = "Verificar el Lugar de Nacimiento";
                        return respuesta;
                    }
                    sLugarnacimiento = d2.Tables[0].Rows[0]["parroquia"].ToString();

                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet d3 = tcDocs.CargarDatosSql("select nombre from VIMACOOP.SIFV_PROFESIONES where codigo_profesion =" + dtSo.Tables[0].Rows[0]["codigo_profesion"].ToString(), out sError);
                    if (d3.Tables[0].Rows.Count == 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "Información";
                        respuesta.DescripcionError = "Verificar la Profesion del Socio";
                        return respuesta;
                    }
                    sProfesion = d3.Tables[0].Rows[0]["nombre"].ToString();
                }

                string sExpoPolitica = "";

                if (dtSo.Tables[0].Rows.Count != 0)
                {
                    if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                    {
                        sExpoPolitica = "SI";
                    }
                    else
                    {
                        sExpoPolitica = "NO";
                    }

                }

                DataSet dtJefeAge = null;
                //validacion necesaria solo para el caso de la sucursal Terminal Terrestre
                //toma los datos del jefe de agencia de la sucursal Totoracocha
                if (dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() == "18")
                {
                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtJefeAge = tcDocs.CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                    "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                    "where v.codigo_ventanilla = 9 union " +
                                                                                    "select  9 codigo_ventanilla from dual )) and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                    "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = 9 ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                    "end and estado = 'A'", out sError);
                }
                else
                {
                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtJefeAge = tcDocs.CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                        "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                        "where v.codigo_ventanilla = " + dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " union " +
                                                                                        "select  " + dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                        "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                        "end and estado = 'A'", out sError);
                }


                if (sError.Length == 0)
                {
                    if (dtJefeAge.Tables[0].Rows.Count == 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "ERROR : DATOS JEFE DE AGENCIA";
                        respuesta.DescripcionError = "No existe los datos del Jefe de Agencia o Supervisor Ventanilla.<br>" +
                                                  "Sucursal: " + dtFluFin.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR : DATOS JEFE DE AGENCIA";
                    respuesta.DescripcionError = sError;
                    return respuesta;
                }


                ///// TIPO PERSONA /////
                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    sTipoPersona = "PERSONA NATURAL";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2"))
                {
                    sTipoPersona = "PERSONA JURÍDICA";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))
                {
                    sTipoPersona = "PATRONO";
                }

                ///// TIPO DE IDENTIFICACION /////
                if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
                {
                    sTipoIdentificacion = "CÉDULA";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
                {
                    sTipoIdentificacion = "PASAPORTE";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
                {
                    sTipoIdentificacion = "RUC";
                }

                ////// ESTADO CIVIL /////

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                    {
                        sEstadoCivil = "CASADO(A)";
                    }
                    else
                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("2"))
                    {
                        sEstadoCivil = "SOLTERO(A)";
                    }
                    else
                            if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("4"))
                    {
                        sEstadoCivil = "VIUDO(A)";
                    }
                    else
                                if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("3"))
                    {
                        sEstadoCivil = "DIVORCIADO(A)";
                    }
                    else
                                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                    {
                        sEstadoCivil = "UNIÓN LIBRE";
                    }

                    ///// GENERO /////

                    if (dtn.Tables[0].Rows[0]["SING_SEXO"].ToString().Trim().Equals("M"))
                    {
                        sGenero = "MASCULINO";
                    }
                    else
                    {
                        sGenero = "FEMENINO";
                    }
                }

                PdfPCell celdDivisoria = new PdfPCell(new Phrase("", letravalor));


                PdfPCell celdvacia = new PdfPCell(new Phrase("", letravalor));
                celdvacia.Border = Rectangle.NO_BORDER;
                celdvacia.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdvacia.Colspan = 1;

                tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dstjc = tcDocs.recuperaDatosSolicitud("1", codigoSocio, sNroSolicitud, out sError);


                PdfPCell cellcab1 = new PdfPCell(new Phrase("DATOS DE LA TARJETA\n\n", letraTabla));
                cellcab1.Border = Rectangle.NO_BORDER;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab1.Colspan = 3;
                tcab0.AddCell(cellcab1);

                Doc.Add(tcab0);


                PdfPCell celd = new PdfPCell(new Phrase("Cupo Solicitado:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Nombre en la Tarjeta:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["NOMBRE_PLASTICO"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Notificación Estado de Cuenta:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Lugar de Entrega:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["LUGAR_DIRECCION"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Agencia/Dirección de Entrega:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase(" ", letravalor));
                celd.Border = Rectangle.NO_BORDER;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celd);


                Doc.Add(tsolIng0);

                celdDivisoria = new PdfPCell(new Phrase("", letravalor));
                celdDivisoria.Border = Rectangle.BOTTOM_BORDER;
                celdDivisoria.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDivisoria.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdDivisoria.Colspan = 2;

                tcab1.AddCell(celdDivisoria);

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    cellcab1 = new PdfPCell(new Phrase("\nINFORMACIÓN DEL SOLICITANTE\n\n", letraTabla));
                }
                else
                {
                    cellcab1 = new PdfPCell(new Phrase("\nINFORMACIÓN DE LA EMPRESA\n\n", letraTabla));
                }

                cellcab1.Border = Rectangle.NO_BORDER;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab1.Colspan = 3;
                tcab1.AddCell(cellcab1);

                Doc.Add(tcab1);

                #region Informacion Tutular

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    PdfPCell celda0 = new PdfPCell(new Phrase("Número Solicitud:", letravalorTot));
                    celda0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda0.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celda0a = new PdfPCell(new Phrase(sNroSolicitud, letraTitulos));
                    celda0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda0a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio:", letravalorTot));
                    celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd0.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd0a = new PdfPCell(new Phrase(codigoSocio, letraTitulos));
                    celd0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd4 = new PdfPCell(new Phrase("Nombres Completos:", letravalorTot));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd4a = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letravalor));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd5 = new PdfPCell(new Phrase("Nro. Cédula:", letravalorTot));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd5a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                    celd5a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación:", letravalorTot));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd6.Colspan = 1;

                    PdfPCell celd6a = new PdfPCell(new Phrase(sTipoIdentificacion, letravalor));
                    celd6a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd7 = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento:", letravalorTot));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd7.Colspan = 1;

                    PdfPCell celd7a = new PdfPCell(new Phrase(sLugarnacimiento + " " + Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), letravalor));
                    celd7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7a.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celd7a.Colspan = 2;

                    PdfPCell celd8 = new PdfPCell(new Phrase("Nacionalidad:", letravalorTot));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                    // celd8.Colspan = 2;

                    PdfPCell celd8a = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
                    celd8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                    // celd8.Colspan = 2;

                    PdfPCell celd9 = new PdfPCell(new Phrase("Estado Civil:", letravalorTot));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd9a = new PdfPCell(new Phrase(sEstadoCivil, letravalor));
                    celd9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd9b = new PdfPCell(new Phrase("Género:", letravalorTot));
                    celd9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9b.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9b.Colspan = 1;

                    PdfPCell celd9c = new PdfPCell(new Phrase(sGenero, letravalor));
                    celd9c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9c.HorizontalAlignment = Element.ALIGN_LEFT;

                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                    {
                        PdfPCell celd9d = new PdfPCell(new Phrase("Profesión:", letravalorTot));
                        celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9d.Colspan = 1;

                        PdfPCell celd9e = new PdfPCell(new Phrase(sProfesion, letravalor));
                        celd9e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9e.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica:", letravalorTot));
                        celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9f.Colspan = 1;

                        PdfPCell celd9g = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));// txtDescSector.Text
                        celd9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9g.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal:", letravalorTot));
                        celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9j.Colspan = 1;

                        PdfPCell celd9k = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                        celd9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd11 = new PdfPCell(new Phrase("Domicilio:", letravalorTot));
                        celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd11.Colspan = 1;

                        PdfPCell celd11a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                        celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalorTot));
                        celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12.Colspan = 1;

                        PdfPCell celd12a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                        celd12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12a.Colspan = 1;

                        PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional:", letravalorTot));
                        celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12b.Colspan = 1;

                        PdfPCell celd12c = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["numero_telefono"].ToString(), letravalor));
                        celd12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12c.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12c.Colspan = 1;

                        PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalorTot));
                        celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12d.Colspan = 1;

                        PdfPCell celd12e = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString(), letravalor));//txtCelular.Text
                        celd12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12e.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12e.Colspan = 1;

                        PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda:", letravalorTot));
                        celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd30.Colspan = 1;

                        PdfPCell celd30a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));//ddlTipoReesidencia.SelectedItem.ToString()
                        celd30a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd30a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd30a.Colspan = 1;

                        PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia: ", letravalorTot));
                        celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31.Colspan = 1;

                        PdfPCell celd32 = new PdfPCell(new Phrase("Punto Georeferencial:", letravalorTot));
                        celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd32.Colspan = 1;

                        PdfPCell celd33 = new PdfPCell(new Phrase("Edad:", letravalorTot));
                        celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd33.Colspan = 1;

                        /*PdfPCell celd31b = new PdfPCell(new Phrase("Beneficiario en Caso de Muerte", letravalor));
                        celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd31b.Colspan = 1;

                        PdfPCell celd32b = new PdfPCell(new Phrase(dtSo.Tables[0].Rows[0]["BENEF_MUERTE"].ToString(), letravalor));
                        celd32b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32b.HorizontalAlignment = Element.ALIGN_LEFT;*/
                        tsolIng1.AddCell(celda0);
                        tsolIng1.AddCell(celda0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd0);
                        tsolIng1.AddCell(celd0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd4);
                        tsolIng1.AddCell(celd4a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd5);
                        tsolIng1.AddCell(celd5a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd6);
                        tsolIng1.AddCell(celd6a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd7);
                        tsolIng1.AddCell(celd7a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd8);
                        tsolIng1.AddCell(celd8a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9);
                        tsolIng1.AddCell(celd9a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9b);
                        tsolIng1.AddCell(celd9c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9d);
                        tsolIng1.AddCell(celd9e);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9f);
                        tsolIng1.AddCell(celd9g);
                        tsolIng1.AddCell(celdvacia);

                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1") ||
                            dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                        {
                            PdfPCell celd9h = new PdfPCell(new Phrase("Cargas Familiares: ", letravalorTot));
                            celd9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd9h.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd9h.Colspan = 1;

                            PdfPCell celd9i = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                            celd9i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd9i.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd9h);
                            tsolIng1.AddCell(celd9i);
                            tsolIng1.AddCell(celdvacia);
                        }

                        tsolIng1.AddCell(celd9j);
                        tsolIng1.AddCell(celd9k);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd11);
                        tsolIng1.AddCell(celd11a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12);
                        tsolIng1.AddCell(celd12a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12b);
                        tsolIng1.AddCell(celd12c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12d);
                        tsolIng1.AddCell(celd12e);
                        tsolIng1.AddCell(celdvacia);
                        //tsolIng1.AddCell(celd29);
                        //tsolIng1.AddCell(celd29a);
                        tsolIng1.AddCell(celd30);
                        tsolIng1.AddCell(celd30a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd31);

                        if (dtSo.Tables[5].Rows.Count != 0)
                        {
                            PdfPCell celd31a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSo.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                            celd31a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd31a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega el punto Georeferencial
                            string lat = dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim();
                            string lon = dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim();
                            tsolIng1.AddCell(celd32);
                            PdfPCell celd32a = new PdfPCell(new Phrase("Latitud " + lat + " / Longitud " + lon, letravalor));
                            celd32a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd32a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega Edad Socio
                            tsolIng1.AddCell(celd33);
                            PdfPCell celd33a = new PdfPCell(new Phrase(dtEdadSocio.Tables[0].Rows[0]["anios"].ToString() + " años " + dtEdadSocio.Tables[0].Rows[0]["meses"].ToString() + " meses", letravalor));
                            celd33a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd33a);
                            tsolIng1.AddCell(celdvacia);
                        }

                        //tsolIng1.AddCell(celd31b);
                        //tsolIng1.AddCell(celd32b);
                        //tsolIng1.AddCell(celdvacia);

                    }
                    else
                    {
                        PdfPCell celd9d = new PdfPCell(new Phrase("Profesión:", letravalorTot));
                        celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9d.Colspan = 1;

                        PdfPCell celd9e = new PdfPCell(new Phrase(sProfesion, letravalor));
                        celd9e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9e.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica:", letravalorTot));
                        celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9f.Colspan = 1;

                        PdfPCell celd9g = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));
                        celd9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9g.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal:", letravalorTot));
                        celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9j.Colspan = 1;

                        PdfPCell celd9k = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                        celd9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd11 = new PdfPCell(new Phrase("Domicilio:", letravalorTot));
                        celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd11.Colspan = 1;

                        PdfPCell celd11a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                        celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalorTot));
                        celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12.Colspan = 1;

                        PdfPCell celd12a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                        celd12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12a.Colspan = 1;

                        PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional:", letravalorTot));
                        celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12b.Colspan = 1;

                        PdfPCell celd12c = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                        celd12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalorTot));
                        celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12d.Colspan = 1;

                        PdfPCell celd12e = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString(), letravalor));
                        celd12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda:", letravalorTot));
                        celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd30.Colspan = 1;

                        PdfPCell celd30a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["NOMBRE_RESIDENCIA"].ToString(), letravalor));
                        celd30a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd30a.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia:", letravalorTot));
                        celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31.Colspan = 1;

                        PdfPCell celd32 = new PdfPCell(new Phrase("Punto Georeferencial:", letravalorTot));
                        celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd32.Colspan = 1;

                        PdfPCell celd33 = new PdfPCell(new Phrase("Edad:", letravalorTot));
                        celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd33.Colspan = 1;

                        tsolIng1.AddCell(celda0);
                        tsolIng1.AddCell(celda0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd0);
                        tsolIng1.AddCell(celd0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd4);
                        tsolIng1.AddCell(celd4a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd5);
                        tsolIng1.AddCell(celd5a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd6);
                        tsolIng1.AddCell(celd6a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd7);
                        tsolIng1.AddCell(celd7a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd8);
                        tsolIng1.AddCell(celd8a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9);
                        tsolIng1.AddCell(celd9a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9b);
                        tsolIng1.AddCell(celd9c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9d);
                        tsolIng1.AddCell(celd9e);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9f);
                        tsolIng1.AddCell(celd9g);
                        tsolIng1.AddCell(celdvacia);

                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1") ||
                            dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                        {
                            PdfPCell celd9h = new PdfPCell(new Phrase("Cargas Familiares:", letravalorTot));
                            celd9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd9h.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd9h.Colspan = 1;

                            PdfPCell celd9i = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                            celd9i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd9i.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd9h);
                            tsolIng1.AddCell(celd9i);
                            tsolIng1.AddCell(celdvacia);
                        }

                        tsolIng1.AddCell(celd9j);
                        tsolIng1.AddCell(celd9k);
                        tsolIng1.AddCell(celdvacia);

                        tsolIng1.AddCell(celd11);
                        tsolIng1.AddCell(celd11a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12);
                        tsolIng1.AddCell(celd12a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12b);
                        tsolIng1.AddCell(celd12c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12d);
                        tsolIng1.AddCell(celd12e);
                        tsolIng1.AddCell(celdvacia);
                        //tsolIng1.AddCell(celd29);
                        //tsolIng1.AddCell(celd29a);
                        tsolIng1.AddCell(celd30);
                        tsolIng1.AddCell(celd30a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd31);

                        if (dtSo.Tables[5].Rows.Count != 0)
                        {
                            PdfPCell celd31a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSo.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                            celd31a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd31a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega el punto Georeferencial
                            string lat = dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim();
                            string lon = dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim();
                            tsolIng1.AddCell(celd32);
                            PdfPCell celd32a = new PdfPCell(new Phrase("Latitud " + lat + " / Longitud " + lon, letravalor));
                            celd32a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd32a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega Edad Socio
                            tsolIng1.AddCell(celd33);
                            PdfPCell celd33a = new PdfPCell(new Phrase(dtEdadSocio.Tables[0].Rows[0]["anios"].ToString() + " años " + dtEdadSocio.Tables[0].Rows[0]["meses"].ToString() + " meses", letravalor));
                            celd33a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd33a);
                            tsolIng1.AddCell(celdvacia);

                        }

                        //if (ddlEdadSocio.SelectedValue=="2")
                        //{
                        PdfPCell celd31b = new PdfPCell(new Phrase("Nombres Representante legal:", letravalorTot));
                        celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31b.Colspan = 1;

                        PdfPCell celd31c = new PdfPCell(new Phrase(""/*+ txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text*/, letravalor));
                        celd31c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd31c.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd31d = new PdfPCell(new Phrase("CI.: Representante Legal:", letravalorTot));
                        celd31d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31d.Colspan = 1;

                        PdfPCell celd31e = new PdfPCell(new Phrase("" /*+ txtCedulaConyuge.Text*/, letravalor));
                        celd31e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd31e.HorizontalAlignment = Element.ALIGN_LEFT;

                        //tsolIng1.AddCell(celd31b);
                        //tsolIng1.AddCell(celd31c);
                        //tsolIng1.AddCell(celdvacia);
                        //tsolIng1.AddCell(celd31d);
                        tsolIng1.AddCell(celd31e);
                        tsolIng1.AddCell(celdvacia);

                    }

                    Doc.Add(tsolIng1);

                    celdDivisoria = new PdfPCell(new Phrase("\n\n", letravalor));
                    celdDivisoria.Border = Rectangle.BOTTOM_BORDER;
                    celdDivisoria.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdDivisoria.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celdDivisoria.Colspan = 2;

                    tcab3.AddCell(celdDivisoria);

                    PdfPCell cellcab3 = new PdfPCell(new Phrase("\nOCUPACIÓN DEL SOLICITANTE EN CASO DE SER EMPLEADO\n\n", letraTabla));
                    cellcab3.Border = Rectangle.NO_BORDER;
                    cellcab3.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab3.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellcab3.Colspan = 2;
                    tcab3.AddCell(cellcab3);

                    Doc.Add(tcab3);

                    PdfPCell celOcup1 = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalorTot));
                    celOcup1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup1.Colspan = 1;
                    tsolIng3.AddCell(celOcup1);

                    if (dtSo.Tables[6].Rows.Count != 0)
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["razon_social"].ToString(), letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    else
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase("", letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup3 = new PdfPCell(new Phrase("Cargo que desempeña:", letravalorTot));
                    celOcup3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup3.Colspan = 1;
                    tsolIng3.AddCell(celOcup3);

                    if (dtn.Tables[1].Rows.Count != 0)
                    {
                        PdfPCell celOcup4 = new PdfPCell(new Phrase(dtn.Tables[1].Rows[0]["cargo"].ToString(), letravalor));
                        celOcup4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup4.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup4);
                    }
                    else
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase("", letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup5 = new PdfPCell(new Phrase("Fecha de Ingreso:", letravalorTot));
                    celOcup5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup5.Colspan = 1;
                    tsolIng3.AddCell(celOcup5);

                    if (dtSo.Tables[6].Rows.Count != 0)
                    {
                        PdfPCell celOcup6 = new PdfPCell(new Phrase(Convert.ToDateTime(dtSo.Tables[6].Rows[0]["fecha_ingreso"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                        celOcup6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup6.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng3.AddCell(celOcup6);
                    }
                    else
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase("", letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup7 = new PdfPCell(new Phrase("Ingresos:", letravalorTot));
                    celOcup7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup7.Colspan = 1;
                    tsolIng3.AddCell(celOcup7);

                    PdfPCell celOcup8 = new PdfPCell(new Phrase(dIngresos.ToString("###,##0.00"), letravalor));
                    celOcup8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup8);
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup9 = new PdfPCell(new Phrase("Actividad de la Empresa:", letravalorTot));
                    celOcup9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup9.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup9.Colspan = 1;
                    tsolIng3.AddCell(celOcup9);

                    PdfPCell celOcup10 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["observaciones"].ToString(), letravalor));
                    celOcup10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup10);
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup11 = new PdfPCell(new Phrase("Teléfono:", letravalorTot));
                    celOcup11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup11.Colspan = 1;
                    tsolIng3.AddCell(celOcup11);

                    PdfPCell celOcup12 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["telefono"].ToString(), letravalor));
                    celOcup12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup12.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup12);
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup13 = new PdfPCell(new Phrase("Dirección:", letravalorTot));
                    celOcup13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup13.Colspan = 1;
                    tsolIng3.AddCell(celOcup13);

                    PdfPCell celOcup14 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["direccion"].ToString(), letravalor));
                    celOcup14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup14.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup14);
                    tsolIng3.AddCell(celdvacia);

                    Doc.Add(tsolIng3);

                }
                else if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))//juridica
                {
                    string sTipoIdenRepLegal = "";
                    //if (txtCedulaRepEmp1.Text.Trim().Length == 13)
                    //{
                    sTipoIdenRepLegal = "RUC";
                    //}
                    //if (txtCedulaRepEmp1.Text.Trim().Length == 10)
                    //{
                    //    sTipoIdenRepLegal = "CEDULA";
                    //}

                    PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio:", letravalor));
                    celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd0.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd0a = new PdfPCell(new Phrase(codigoSocio, letraTitulos));
                    celd0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd4 = new PdfPCell(new Phrase("Nombre o Razón Social:", letravalor));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd4a = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString(), letravalor));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd5 = new PdfPCell(new Phrase("RUC:", letravalor));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd5a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                    celd5a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación:", letravalor));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd6.Colspan = 1;

                    PdfPCell celd6a = new PdfPCell(new Phrase(sTipoIdentificacion, letravalor));
                    celd6a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd8 = new PdfPCell(new Phrase("País/Ciudad de la Empresa:", letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                    // celd8.Colspan = 2;

                    PdfPCell celd8a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PAIS"].ToString() + " - " + dt.Tables[0].Rows[0]["CANTON"].ToString(), letravalor));
                    celd8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                    // celd8.Colspan = 2;

                    PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica:", letravalor));
                    celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9f.Colspan = 1;

                    PdfPCell celd9g = new PdfPCell(new Phrase("" /*+ txtDescSectorJur.Text*/, letravalor));
                    celd9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9g.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico:", letravalor));
                    celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9j.Colspan = 1;

                    PdfPCell celd9k = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));//
                    celd9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd11 = new PdfPCell(new Phrase("Dirección Matriz:", letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd11.Colspan = 1;

                    PdfPCell celd11a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString() + " " + dt.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString() + " " + dt.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString(), letravalor));
                    celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd12.Colspan = 1;

                    //PdfPCell celd12a = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["PAIS"].ToString()
                    // + " / " + dtn.Tables[0].Rows[0]["CANTON"].ToString() + " / " + dtn.Tables[0].Rows[0]["PARROQUIA"].ToString(), letravalor));
                    //celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celd12a.Colspan = 4;

                    PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono:", letravalor));
                    celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd12b.Colspan = 1;

                    PdfPCell celd12c = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                    celd12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalor));
                    celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd12d.Colspan = 1;

                    PdfPCell celd12e = new PdfPCell(new Phrase(" " /*+ txtCelular.Text*/, letravalor));
                    celd12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng1.AddCell(celd0);
                    tsolIng1.AddCell(celd0a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd4);
                    tsolIng1.AddCell(celd4a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd6);
                    tsolIng1.AddCell(celd6a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd5);
                    tsolIng1.AddCell(celd5a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd11);
                    tsolIng1.AddCell(celd11a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd8);
                    tsolIng1.AddCell(celd8a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd12b);
                    tsolIng1.AddCell(celd12c);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd12d);
                    tsolIng1.AddCell(celd12e);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd9f);
                    tsolIng1.AddCell(celd9g);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd9j);
                    tsolIng1.AddCell(celd9k);
                    tsolIng1.AddCell(celdvacia);

                    Doc.Add(tsolIng1);

                    tcab3.AddCell(celdDivisoria);

                    PdfPCell cellRep1 = new PdfPCell(new Phrase("\nDATOS DEL REPRESENTANTE LEGAL\n\n", letraTabla));
                    cellRep1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellRep1.Colspan = 2;
                    tcab3.AddCell(cellRep1);

                    Doc.Add(tcab3);

                    PdfPCell cellRep1b = new PdfPCell(new Phrase("Nombres Completos:", letravalorTot));
                    cellRep1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1b.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1b.Colspan = 1;

                    string snombre = "", sFecha = "", sCedula = "";

                    if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2"))
                    {
                        snombre = " "; //txtApeRepEmp1.Text + " " + txtNomRepEmp1.Text;
                        sFecha = " "; //dpFechaNacRep1.Text;
                        sCedula = " "; //txtCedulaRepEmp1.Text;
                    }
                    else
                    {
                        snombre = " ";  //txtApeRepEmp3.Text + " " + txtNomRepEmp3.Text;
                        sFecha = " ";  //dpNacRep4.Text;
                        sCedula = " "; //txtCedulaRep3.Text;
                    }

                    PdfPCell cellRep1c = new PdfPCell(new Phrase(snombre, letravalor));
                    cellRep1c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellRep1d = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento:", letravalorTot));
                    cellRep1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1d.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1d.Colspan = 1;

                    PdfPCell cellRep1e = new PdfPCell(new Phrase(sFecha, letravalor));
                    cellRep1e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1e.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell cellRep1f = new PdfPCell(new Phrase("Tipo de ID:", letravalorTot));
                    cellRep1f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1f.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1f.Colspan = 1;

                    PdfPCell cellRep1g = new PdfPCell(new Phrase(sTipoIdenRepLegal, letravalor));
                    cellRep1g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1g.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellRep1h = new PdfPCell(new Phrase("Nro :", letravalorTot));
                    cellRep1h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1h.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1h.Colspan = 1;

                    PdfPCell cellRep1i = new PdfPCell(new Phrase(sCedula, letravalor));
                    cellRep1i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1i.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellRep1j = new PdfPCell(new Phrase("Teléfono:", letravalorTot));
                    cellRep1j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1j.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1j.Colspan = 1;


                    PdfPCell cellRep1l = new PdfPCell(new Phrase("Dirección:", letravalorTot));
                    cellRep1l.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1l.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1l.Colspan = 1;

                    PdfPCell cellRep1m = new PdfPCell(new Phrase(" " /*+ txtDirecComercialSocio2.Text*/, letravalor));
                    cellRep1m.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1m.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng3.AddCell(cellRep1b);
                    tsolIng3.AddCell(cellRep1c);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1d);
                    tsolIng3.AddCell(cellRep1e);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1f);
                    tsolIng3.AddCell(cellRep1g);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1h);
                    tsolIng3.AddCell(cellRep1i);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1j);

                    //if (txtTelefono.Text.Trim().Length != 0)
                    //{
                    //    PdfPCell cellRep1k = new PdfPCell(new Phrase(txtTelefono.Text, letravalor));
                    //    cellRep1k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    cellRep1k.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    tsolIng3.AddCell(cellRep1k);
                    //}
                    //else
                    //{
                    PdfPCell cellRep1k = new PdfPCell(new Phrase("SIN TELÉFONO", letravalor));
                    cellRep1k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1k.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(cellRep1k);
                    tsolIng3.AddCell(celdvacia);
                    //}

                    tsolIng3.AddCell(cellRep1l);
                    tsolIng3.AddCell(cellRep1m);
                    tsolIng3.AddCell(celdvacia);

                    Doc.Add(tsolIng3);
                    //////
                }

                Doc.NewPage();

                PdfPCell cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DEL SOCIO\n\n", letraTabla));

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))//juridica
                {
                    cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DE LA EMPRESA\n\n", letraTabla));

                }
                cellcab6.Border = Rectangle.NO_BORDER;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab6.Colspan = 2;
                tcab6.AddCell(cellcab6);

                Doc.Add(tcab6);

                //PATRIMONIO
                PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(dPatrimonio).ToString("###,##0.00"), letravalorTot)); cellPat.Border = Rectangle.NO_BORDER;
                PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(dPasivoPatrimonio).ToString("###,##0.00"), letravalorTot)); cellPasPat.Border = Rectangle.NO_BORDER;

                //INGRESOS-EGRESOS
                PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(dIngresos - dEgresos).ToString("###,##0.00"), letravalorTot)); cellIngEgr.Border = Rectangle.NO_BORDER;

                //ACTIVOS
                foreach (DataRow fila in dtFluFin.Tables[4].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letraTitulos));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf.AddCell(cellDetalle);
                    tfinf.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;

                }

                //PASIVOS 
                foreach (DataRow fila in dtFluFin.Tables[5].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letraTitulos));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf1.AddCell(cellDetalle);
                    tfinf1.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;

                }

                //INGRESOS
                foreach (DataRow fila in dtFluFin.Tables[2].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letravalor));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf2.AddCell(cellDetalle);
                    tfinf2.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;
                }

                //GASTOS
                foreach (DataRow fila in dtFluFin.Tables[3].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letravalor));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf3.AddCell(cellDetalle);
                    tfinf3.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;
                }

                PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letravalorTot));
                PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letravalorTot));

                PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", letravalorTot));
                PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", letravalorTot));

                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell1.Border = Rectangle.NO_BORDER;
                cell1.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell2.Border = Rectangle.NO_BORDER;
                cell2.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell3.Border = Rectangle.NO_BORDER;
                cell3.HorizontalAlignment = Element.ALIGN_RIGHT;

                tfinf6.AddCell(cell);
                tfinf6.AddCell(celdvacia);
                tfinf6.AddCell(cell1);
                tfinf6.AddCell(celdvacia);

                PdfPCell celdDivisoria4 = new PdfPCell(new Phrase("", letravalor));
                celdDivisoria4.Border = Rectangle.TOP_BORDER;
                celdDivisoria4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDivisoria4.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdDivisoria4.Colspan = 4;
                tfinf7.AddCell(celdDivisoria4);

                tfinf7.AddCell(cell2);
                tfinf7.AddCell(celdvacia);
                tfinf7.AddCell(cell3);
                tfinf7.AddCell(celdvacia);
                tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celda = new PdfPCell((tfinf));
                celda.Border = Rectangle.NO_BORDER;
                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                celda.Colspan = 2;
                tfinf6.AddCell(celda);

                PdfPCell celda1 = new PdfPCell((tfinf1));
                celda1.Border = Rectangle.NO_BORDER;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda1.Colspan = 2;
                tfinf6.AddCell(celda1);

                PdfPCell cellTotA = new PdfPCell(new Paragraph("TOTAL ACTIVOS", letravalorTot));
                cellTotA.Border = Rectangle.NO_BORDER;
                cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(cellTotA);
                cellTotA = new PdfPCell(new Paragraph(Convert.ToDecimal(dActivos).ToString("###,##0.00"), letravalorTot));
                cellTotA.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf6.AddCell(cellTotA);

                PdfPCell cellTotP = new PdfPCell(new Paragraph("TOTAL PASIVOS", letravalorTot));
                cellTotP.Border = Rectangle.NO_BORDER;
                cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(cellTotP);
                cellTotP = new PdfPCell(new Paragraph(Convert.ToDecimal(dPasivos).ToString("###,##0.00"), letravalorTot));
                cellTotP.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf6.AddCell(cellTotP);

                PdfPCell celda2 = new PdfPCell((tfinf2));
                celda2.Border = Rectangle.NO_BORDER;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                celda2.Colspan = 2;
                tfinf7.AddCell(celda2);

                PdfPCell celda3 = new PdfPCell((tfinf3));
                celda3.Border = Rectangle.NO_BORDER;
                celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda3.Colspan = 2;
                tfinf7.AddCell(celda3);

                PdfPCell cellTotI = new PdfPCell(new Paragraph("TOTAL INGRESOS", letravalorTot));
                cellTotI.Border = Rectangle.NO_BORDER;
                cellTotI.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(cellTotI);
                cellTotI = new PdfPCell(new Paragraph(Convert.ToDecimal(dIngresos).ToString("###,##0.00"), letravalorTot));
                cellTotI.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf7.AddCell(cellTotI);

                PdfPCell cellTotG = new PdfPCell(new Paragraph("TOTAL EGRESOS", letravalorTot));
                cellTotG.Border = Rectangle.NO_BORDER;
                cellTotG.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(cellTotG);
                cellTotG = new PdfPCell(new Paragraph(Convert.ToDecimal(dEgresos).ToString("###,##0.00"), letravalorTot));
                cellTotG.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf7.AddCell(cellTotG);

                Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);

                if (dti.Tables[0].Rows.Count > 0)
                {
                    PdfPCell cellcab7 = new PdfPCell(new Phrase("\nREFERENCIAS PERSONALES\n\n", letraTabla));
                    cellcab7.Border = Rectangle.TOP_BORDER;
                    cellcab7.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab7.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellcab7.Colspan = 2;
                    tcab7.AddCell(cellcab7);

                    Doc.Add(tcab7);

                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell celRefPer = new PdfPCell(new Phrase("Nombre:", letravalorTot));
                        celRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celRefPer.Colspan = 2;

                        PdfPCell celRefPer1 = new PdfPCell(new Phrase(dti.Tables[0].Rows[i]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                        celRefPer1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celRefPer2 = new PdfPCell(new Phrase("Dirección", letravalorTot));
                        celRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celRefPer4.Colspan = 2;

                        PdfPCell celRefPer3 = new PdfPCell(new Phrase(dti.Tables[0].Rows[i]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                        celRefPer3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalorTot));
                        celRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer4.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celRefPer8.Colspan = 2;

                        PdfPCell celRefPer5 = new PdfPCell(new Phrase(dti.Tables[0].Rows[i]["RPER_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
                        celRefPer5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celRefPer5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5b.AddCell(celRefPer);
                        tsolIng5b.AddCell(celRefPer1);
                        tsolIng5b.AddCell(celdvacia);
                        tsolIng5b.AddCell(celRefPer2);
                        tsolIng5b.AddCell(celRefPer3);
                        tsolIng5b.AddCell(celdvacia);
                        tsolIng5b.AddCell(celRefPer4);
                        tsolIng5b.AddCell(celRefPer5);
                        tsolIng5b.AddCell(celdvacia);
                    }
                }

                Doc.Add(tsolIng5b);
                #endregion


                #region Informacion Garantias
                if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Equals("S"))
                {
                    Doc.NewPage();

                    #region Consumo de datos
                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dtSoGar = tcDocs.CargarDatosP_RECUPERA_SOCIOS(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), codEmpresa, out Mensaje, out sError);
                    if (sError.Length != 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "ERROR DATOS SOCIO";
                        respuesta.DescripcionError = sError;
                        return respuesta;
                    }

                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtGar = tcDocs.p_obtiene_socios_gen(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), codEmpresa, out sError);
                    if (sError.Length != 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "ERROR DATOS GENERALES GARANTE";
                        respuesta.DescripcionError = sError;
                        return respuesta;
                    }

                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtiGar = tcDocs.p_obtiene_ref_personales(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), codEmpresa, out sError);
                    if (sError.Length != 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "ERROR REFERENCIAS PERSONALES";
                        respuesta.DescripcionError = sError;
                        return respuesta;
                    }
                    ////// ESTADO CIVIL GARANTE
                    if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                    {
                        if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                        {
                            sEstadoCivilGar = "CASADO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("2"))
                        {
                            sEstadoCivilGar = "SOLTERO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("4"))
                        {
                            sEstadoCivilGar = "VIUDO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("3"))
                        {
                            sEstadoCivilGar = "DIVORCIADO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                        {
                            sEstadoCivilGar = "UNIÓN LIBRE";
                        }
                    }

                    //TIPO IDENTIFICACION GARANTE
                    if (dtGar.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
                    {
                        sTipoIdentificacionGar = "CÉDULA";
                    }
                    if (dtGar.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
                    {
                        sTipoIdentificacionGar = "PASAPORTE";
                    }
                    if (dtGar.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
                    {
                        sTipoIdentificacionGar = "RUC";
                    }

                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtnGar = tcDocs.p_bsolingre_natural(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), codEmpresa, out sError);
                    if (sError.Length != 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "ERROR DATOS SOCIO NATURAL GARANTE";
                        respuesta.DescripcionError = sError;
                        return respuesta;
                    }

                    ///// GENERO  GARANTE 
                    if (dtnGar.Tables[0].Rows[0]["SING_SEXO"].ToString().Trim().Equals("M"))
                    {
                        sGeneroGar = "MASCULINO";
                    }
                    else
                    {
                        sGeneroGar = "FEMENINO";
                    }

                    //LUGAR NACIMIENTO PROFESION GARANTE
                    if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                    {
                        tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet d2Gar = tcDocs.CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtnGar.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), out sError);
                        if (d2Gar.Tables[0].Rows.Count == 0)
                        {
                            respuesta.CodigoError = "1";
                            respuesta.TipoError = "Informacion";
                            respuesta.DescripcionError = "Verificar el Lugar de Nacimiento";
                            return respuesta;
                        }
                        sLugarnacimientoGar = d2Gar.Tables[0].Rows[0]["descripcion"].ToString();

                        tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet d3Gar = tcDocs.CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtSoGar.Tables[0].Rows[0]["codigo_profesion"].ToString(), out sError);
                        if (d3Gar.Tables[0].Rows.Count == 0)
                        {
                            respuesta.CodigoError = "1";
                            respuesta.TipoError = "Informacion";
                            respuesta.DescripcionError = "Verificar la Profesion del Socio";
                            return respuesta;
                        }
                        sProfesionGar = d3Gar.Tables[0].Rows[0]["descripcion"].ToString();
                    }

                    ///FLUJO DE INFORMACION FINANCIERA DEL GARANTE
                    string sActivosGar, sPasivosGar, sPatrimonioGar, sIngresosGar, EgresosGar;
                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dtFluFinGar = tcDocs.p_FlujoInfoFin(codEmpresa, dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), out sActivosGar, out sPasivosGar,
                                                                             out sPatrimonioGar, out sIngresosGar, out EgresosGar, out sError);

                    decimal dActivosGar = 0, dPasivosGar = 0, dIngresosGar = 0, dEgresosGar = 0, dPatrimonioGar = 0, dSueldoPromedioGar = 0, dPasivoPatrimonioGar = 0;

                    for (int i = 0; i < dtFluFinGar.Tables[2].Rows.Count; i++)
                    {
                        dIngresosGar = dIngresosGar + Convert.ToDecimal(dtFluFinGar.Tables[2].Rows[i]["VALOR_INGRESO"].ToString());
                        if (dtFluFinGar.Tables[2].Rows[i]["CODIGO"].ToString() == "4.01")
                        {
                            dSueldoPromedioGar = Convert.ToDecimal(dtFluFinGar.Tables[2].Rows[i]["VALOR_INGRESO"].ToString());
                        }
                    }

                    for (int i = 0; i < dtFluFinGar.Tables[3].Rows.Count; i++)
                    {
                        dEgresosGar = dEgresosGar + Convert.ToDecimal(dtFluFinGar.Tables[3].Rows[i]["VALOR_EGRESO"].ToString());
                    }
                    for (int i = 0; i < dtFluFinGar.Tables[0].Rows.Count; i++)
                    {
                        dActivosGar = dActivosGar + Convert.ToDecimal(dtFluFinGar.Tables[0].Rows[i]["VALOR"].ToString());
                    }
                    for (int p = 0; p < dtFluFinGar.Tables[1].Rows.Count; p++)
                    {
                        dPasivosGar = dPasivosGar + Convert.ToDecimal(dtFluFinGar.Tables[1].Rows[p]["VALOR"].ToString());
                    }
                    dPatrimonioGar = dActivosGar - dPasivosGar;
                    dPasivoPatrimonioGar = dPasivos + dPatrimonio;

                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtipcGar = tcDocs.CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                                + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                                + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                                + "from capta_cuentas_socios cs "
                                                                                + "where cs.codigo_socio=" + dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString()
                                                                                + " and codigo_producto in (1,9,10,12) and rownum=1", out sError);

                    if (dtipcGar.Tables[0].Rows.Count == 0)
                    {
                        respuesta.CodigoError = "1";
                        respuesta.TipoError = "Informacion";
                        respuesta.DescripcionError = "El socio aun no tiene Cuentas Asignadas";
                        return respuesta;
                    }

                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    dtfirmanteGar = tcDocs.CargarDatosCuentasFirmantes(dtipcGar.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), "1", "1", "1",
                                                                                              "1", out sError);

                    #endregion

                    PdfPCell celgvacia = new PdfPCell(new Phrase("", letravalor));
                    celgvacia.Border = Rectangle.NO_BORDER;
                    celgvacia.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celgvacia.Colspan = 1;

                    PdfPCell celgDivisoria = new PdfPCell(new Phrase("", letravalor));
                    try
                    {
                        PdfPTable tGarTCred = new PdfPTable(2);
                        tGarTCred.WidthPercentage = 100;
                        tGarTCred.TotalWidth = page.Width;
                        tGarTCred.LockedWidth = true;
                        tGarTCred.HorizontalAlignment = 0;
                        float[] widthstGarTCred = new float[] { .5f, .1f };
                        tGarTCred.SetWidths(widthstGarTCred);

                        PdfPTable tGarTC = new PdfPTable(3);
                        tGarTC.WidthPercentage = 100;
                        tGarTC.TotalWidth = page.Width;
                        tGarTC.HorizontalAlignment = 0;
                        float[] widthstGarTC = new float[] { .3f, .4f, .3f };
                        tGarTC.SetWidths(widthstGarTC);
                        //tGarTC.SpacingBefore = 10f;

                        if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                        {
                            cellcab1 = new PdfPCell(new Phrase("\nINFORMACIÓN DEL GARANTE\n\n", letraTabla));
                        }

                        cellcab1.Border = Rectangle.NO_BORDER;
                        cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab1.HorizontalAlignment = Element.ALIGN_CENTER;
                        cellcab1.Colspan = 3;
                        tGarTCred.AddCell(cellcab1);

                        Doc.Add(tGarTCred);

                        if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                        {
                            PdfPCell celga0 = new PdfPCell(new Phrase("Número Solicitud:", letravalorTot));
                            celga0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celga0.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celga0);

                            PdfPCell celga0a = new PdfPCell(new Phrase(sNroSolicitud, letraTitulos));
                            celga0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celga0a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celga0a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg0 = new PdfPCell(new Phrase("Código de Garante:", letravalorTot));
                            celg0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg0.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg0);

                            PdfPCell celg0a = new PdfPCell(new Phrase(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), letraTitulos));
                            celg0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg0a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg0a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg4 = new PdfPCell(new Phrase("Nombres Completos:", letravalorTot));
                            celg4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg4.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg4);

                            PdfPCell celg4a = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letravalor));
                            celg4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg4a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg4a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg5 = new PdfPCell(new Phrase("Nro. Cédula:", letravalorTot));
                            celg5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg5.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg5);

                            PdfPCell celg5a = new PdfPCell(new Phrase(dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                            celg5a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg5a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg5a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg6 = new PdfPCell(new Phrase("Tipo identificación:", letravalorTot));
                            celg6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg6.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg6.Colspan = 1;
                            tGarTC.AddCell(celg6);

                            PdfPCell celg6a = new PdfPCell(new Phrase(sTipoIdentificacionGar, letravalor));
                            celg6a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg6a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg6a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg7 = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento:", letravalorTot));
                            celg7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg7.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg7.Colspan = 1;
                            tGarTC.AddCell(celg7);

                            PdfPCell celg7a = new PdfPCell(new Phrase(sLugarnacimientoGar + " " + Convert.ToDateTime(dtnGar.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), letravalor));
                            celg7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg7a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg7a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg8 = new PdfPCell(new Phrase("Nacionalidad:", letravalorTot));
                            celg8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg8.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg8);

                            PdfPCell celg8a = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
                            celg8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg8a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg8a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg9 = new PdfPCell(new Phrase("Estado Civil:", letravalorTot));
                            celg9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg9);

                            PdfPCell celg9a = new PdfPCell(new Phrase(sEstadoCivilGar, letravalor));
                            celg9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg9b = new PdfPCell(new Phrase("Género:", letravalorTot));
                            celg9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9b.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg9b.Colspan = 1;
                            tGarTC.AddCell(celg9b);

                            PdfPCell celg9c = new PdfPCell(new Phrase(sGeneroGar, letravalor));
                            celg9c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9c.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9c);
                            tGarTC.AddCell(celgvacia);

                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                            {
                                PdfPCell celg9d = new PdfPCell(new Phrase("Profesión:", letravalorTot));
                                celg9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg9d.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg9d.Colspan = 1;
                                tGarTC.AddCell(celg9d);

                                PdfPCell celg9e = new PdfPCell(new Phrase(sProfesionGar, letravalor));
                                celg9e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg9e.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC.AddCell(celg9e);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg9f = new PdfPCell(new Phrase("Actividad Económica:", letravalorTot));
                                celg9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg9f.Colspan = 1;
                                tGarTC.AddCell(celg9f);

                                PdfPCell celg9g = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));
                                celg9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg9g.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC.AddCell(celg9g);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg9j = new PdfPCell(new Phrase("Correo Electrónico Personal:", letravalorTot));
                                celg9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg9j.Colspan = 1;
                                tGarTC.AddCell(celg9j);

                                PdfPCell celg9k = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                                celg9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg9k.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC.AddCell(celg9k);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg11 = new PdfPCell(new Phrase("Domicilio:", letravalorTot));
                                celg11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg11.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg11.Colspan = 1;
                                tGarTC.AddCell(celg11);

                                PdfPCell celg11a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSoGar.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSoGar.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                                celg11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg11a.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC.AddCell(celg11a);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalorTot));
                                celg12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg12.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg12.Colspan = 1;
                                tGarTC.AddCell(celg12);

                                PdfPCell celg12a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                                celg12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg12a.HorizontalAlignment = Element.ALIGN_LEFT;
                                celg12a.Colspan = 1;
                                tGarTC.AddCell(celg12a);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg12b = new PdfPCell(new Phrase("Teléfono Convencional:", letravalorTot));
                                celg12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg12b.Colspan = 1;
                                tGarTC.AddCell(celg12b);

                                PdfPCell celg12c = new PdfPCell(new Phrase(dtGar.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                                celg12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg12c.HorizontalAlignment = Element.ALIGN_LEFT;
                                celg12c.Colspan = 1;
                                tGarTC.AddCell(celg12c);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalorTot));
                                celg12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg12d.Colspan = 1;
                                tGarTC.AddCell(celg12d);

                                PdfPCell celg12e = new PdfPCell(new Phrase(dtGar.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString(), letravalor));
                                celg12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg12e.HorizontalAlignment = Element.ALIGN_LEFT;
                                celg12e.Colspan = 1;
                                tGarTC.AddCell(celg12e);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg30 = new PdfPCell(new Phrase("Tipo de Vivienda:", letravalorTot));
                                celg30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg30.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg30.Colspan = 1;
                                tGarTC.AddCell(celg30);

                                PdfPCell celg30a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));
                                celg30a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg30a.HorizontalAlignment = Element.ALIGN_LEFT;
                                celg30a.Colspan = 1;
                                tGarTC.AddCell(celg30a);
                                tGarTC.AddCell(celgvacia);

                                PdfPCell celg31 = new PdfPCell(new Phrase("Tiempo de Residencia: ", letravalorTot));
                                celg31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg31.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg31.Colspan = 1;
                                tGarTC.AddCell(celg31);

                                if (dtSoGar.Tables[5].Rows.Count != 0)
                                {
                                    PdfPCell celg31a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSoGar.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                                    celg31a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                    celg31a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    tGarTC.AddCell(celg31a);
                                }
                                tGarTC.AddCell(celgvacia);

                                if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1") ||
                                    dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                                {
                                    PdfPCell celg9h = new PdfPCell(new Phrase("Cargas Familiares: ", letravalorTot));
                                    celg9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celg9h.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    celg9h.Colspan = 1;
                                    tGarTC.AddCell(celg9h);

                                    PdfPCell celg9i = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                                    celg9i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                    celg9i.HorizontalAlignment = Element.ALIGN_LEFT;
                                    tGarTC.AddCell(celg9i);
                                    tGarTC.AddCell(celgvacia);
                                }
                            }

                            Doc.Add(tGarTC);

                            PdfPTable tGarTC1 = new PdfPTable(2);
                            tGarTC1.WidthPercentage = 100;
                            tGarTC1.TotalWidth = page.Width;
                            tGarTC1.HorizontalAlignment = 0;
                            tGarTC1.LockedWidth = true;
                            float[] widthstGarTC1 = new float[] { .5f, .1f };
                            tGarTC1.SetWidths(widthstGarTC1);

                            celgDivisoria = new PdfPCell(new Phrase("\n\n", letravalor));
                            celgDivisoria.Border = Rectangle.BOTTOM_BORDER;
                            celgDivisoria.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgDivisoria.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgDivisoria.Colspan = 2;

                            tGarTC1.AddCell(celgDivisoria);

                            PdfPCell cellcab3 = new PdfPCell(new Phrase("\nOCUPACIÓN DEL GARANTE EN CASO DE SER EMPLEADO\n\n", letraTabla));
                            cellcab3.Border = Rectangle.NO_BORDER;
                            cellcab3.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            cellcab3.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellcab3.Colspan = 2;
                            tGarTC1.AddCell(cellcab3);

                            Doc.Add(tGarTC1);


                            PdfPTable tGarTC2 = new PdfPTable(3);
                            tGarTC2.WidthPercentage = 100;
                            tGarTC2.TotalWidth = page.Width;
                            tGarTC2.HorizontalAlignment = 0;
                            float[] widthstGarTC2 = new float[] { .3f, .4f, .3f };
                            tGarTC2.SetWidths(widthstGarTC2);

                            PdfPCell celgOcup1 = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalorTot));
                            celgOcup1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup1.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup1.Colspan = 1;
                            tGarTC2.AddCell(celgOcup1);

                            if (dtSoGar.Tables[6].Rows.Count != 0)
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["razon_social"].ToString(), letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC2.AddCell(celgOcup2);
                            }
                            else
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase("", letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup2);
                            }
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup3 = new PdfPCell(new Phrase("Cargo que desempeña:", letravalorTot));
                            celgOcup3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup3.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup3.Colspan = 1;
                            tGarTC2.AddCell(celgOcup3);

                            if (dtnGar.Tables[1].Rows.Count != 0)
                            {
                                PdfPCell celgOcup4 = new PdfPCell(new Phrase(dtnGar.Tables[1].Rows[0]["cargo"].ToString(), letravalor));
                                celgOcup4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup4.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup4);
                            }
                            else
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase("", letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup2);
                            }
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup5 = new PdfPCell(new Phrase("Fecha de Ingreso:", letravalorTot));
                            celgOcup5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup5.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup5.Colspan = 1;
                            tGarTC2.AddCell(celgOcup5);

                            if (dtSoGar.Tables[6].Rows.Count != 0)
                            {
                                PdfPCell celgOcup6 = new PdfPCell(new Phrase(Convert.ToDateTime(dtSoGar.Tables[6].Rows[0]["fecha_ingreso"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                                celgOcup6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup6.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC2.AddCell(celgOcup6);
                            }
                            else
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase("", letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup2);
                            }
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup7 = new PdfPCell(new Phrase("Sueldo:", letravalorTot));
                            celgOcup7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup7.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup7.Colspan = 1;
                            tGarTC2.AddCell(celgOcup7);

                            PdfPCell celgOcup8 = new PdfPCell(new Phrase(dSueldoPromedioGar.ToString("###,##0.00"), letravalor));
                            celgOcup8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup8.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup8);
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup9 = new PdfPCell(new Phrase("Actividad de la Empresa:", letravalorTot));
                            celgOcup9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup9.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup9.Colspan = 1;
                            tGarTC2.AddCell(celgOcup9);

                            PdfPCell celgOcup10 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["observaciones"].ToString(), letravalor));
                            celgOcup10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup10.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup10);
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup11 = new PdfPCell(new Phrase("Teléfono:", letravalorTot));
                            celgOcup11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup11.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup11.Colspan = 1;
                            tGarTC2.AddCell(celgOcup11);

                            PdfPCell celgOcup12 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["telefono"].ToString(), letravalor));
                            celgOcup12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup12.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup12);
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup13 = new PdfPCell(new Phrase("Dirección:", letravalorTot));
                            celgOcup13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup13.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup13.Colspan = 1;
                            tGarTC2.AddCell(celgOcup13);

                            PdfPCell celgOcup14 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["direccion"].ToString(), letravalor));
                            celgOcup14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup14.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup14);
                            tGarTC2.AddCell(celgvacia);

                            Doc.Add(tGarTC2);

                        }

                        Doc.NewPage();

                        //------------------------SITUACION FINANCIERA ECONOMICA DEL GARANTE-----------------------
                        PdfPTable tInfoFinanGarante = new PdfPTable(4);
                        tInfoFinanGarante.WidthPercentage = 100;
                        tInfoFinanGarante.TotalWidth = page.Width - 90;
                        tInfoFinanGarante.HorizontalAlignment = 0;
                        float[] widthsInfoFinanGarante = new float[] { .1f, .1f, .1f, .1f };
                        tInfoFinanGarante.SetWidths(widthsInfoFinanGarante);

                        try
                        {
                            PdfPTable tInfoActivosGar = new PdfPTable(2);
                            tInfoActivosGar.WidthPercentage = 100;
                            tInfoActivosGar.TotalWidth = page.Width - 90;
                            tInfoActivosGar.HorizontalAlignment = 0;
                            float[] widthsActivosGar = new float[] { .3f, .1f };
                            tInfoActivosGar.SetWidths(widthsActivosGar);

                            PdfPTable tInfoPasivosGar = new PdfPTable(2);
                            tInfoPasivosGar.WidthPercentage = 100;
                            tInfoPasivosGar.TotalWidth = page.Width - 90;
                            tInfoPasivosGar.HorizontalAlignment = 0;
                            float[] widthsPasivosGar = new float[] { .3f, .1f };
                            tInfoPasivosGar.SetWidths(widthsPasivosGar);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DEL GARANTE\n\n", letravalorTot));
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celdG1.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG1.Colspan = 4;
                            tInfoFinanGarante.AddCell(celdG1);

                            //---------------------------------------ACTIVOS Y PASIVOS-------------------

                            PdfPCell celdG2 = new PdfPCell(new Phrase("ACTIVOS", letraTitulos));
                            celdG2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG2.BackgroundColor = new BaseColor(198, 224, 180);
                            celdG2.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG2.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG2);

                            PdfPCell celdG3 = new PdfPCell(new Phrase("PASIVOS", letraTitulos));
                            celdG3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG3.BackgroundColor = new BaseColor(198, 224, 180);
                            celdG3.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG3.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG3);

                            //*****ACTIVOS
                            for (int a = 0; a < dtFluFinGar.Tables[0].Rows.Count; a++)
                            {
                                PdfPCell celdA1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[0].Rows[a]["DESCRIPCION"].ToString(), letravalor));
                                celdA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdA1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoActivosGar.AddCell(celdA1);

                                PdfPCell celdA2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[0].Rows[a]["VALOR"].ToString()).ToString("###,##0.00"), letravalor));
                                celdA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdA2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoActivosGar.AddCell(celdA2);
                            }


                            PdfPCell celda4 = new PdfPCell((tInfoActivosGar));
                            celda4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda4.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda4.Colspan = 2;
                            celda4.PaddingRight = 10;
                            celda4.PaddingLeft = 10f;
                            celda4.PaddingTop = 10f;
                            celda4.PaddingBottom = 10f;
                            tInfoFinanGarante.AddCell(celda4);

                            //*****PASIVOS
                            for (int p = 0; p < dtFluFinGar.Tables[1].Rows.Count; p++)
                            {
                                PdfPCell celdP1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[1].Rows[p]["DESCRIPCION"].ToString(), letravalor));
                                celdP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdP1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoPasivosGar.AddCell(celdP1);

                                PdfPCell celdP2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[1].Rows[p]["VALOR"].ToString()).ToString("###,##0.00"), letravalor));
                                celdP2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdP2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoPasivosGar.AddCell(celdP2);
                            }

                            PdfPCell celda5 = new PdfPCell((tInfoPasivosGar));
                            celda5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda5.PaddingRight = 10;
                            celda5.Colspan = 2;
                            celda5.PaddingLeft = 10f;
                            celda5.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celda5);

                            //------------------------------
                            PdfPCell celd26 = new PdfPCell(new Phrase("" + "TOTAL ACTIVOS", letravalorTot));
                            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd26.UseVariableBorders = true;
                            celd26.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd26.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd26.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd26.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd26);

                            PdfPCell celd27 = new PdfPCell(new Phrase("" + Convert.ToDecimal(dActivosGar).ToString("###,##0.00"), letravalorTot));
                            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd27.UseVariableBorders = true;
                            celd27.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd27.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd27.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd27.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd27);

                            PdfPCell celd28 = new PdfPCell(new Phrase("TOTAL PASIVOS", letravalorTot));
                            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd28.UseVariableBorders = true;
                            celd28.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd28.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd28.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd28.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd28);

                            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(dPasivosGar).ToString("###,##0.00"), letravalorTot));
                            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd29.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd29.UseVariableBorders = true;
                            celd29.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd29.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd29.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd29.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd29);

                            //-----------------------------------------
                            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
                            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd30.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd30.UseVariableBorders = true;
                            celd30.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd30.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd30.Colspan = 2;
                            tInfoFinanGarante.AddCell(celd30);

                            PdfPCell celd30a = new PdfPCell(new Phrase("PATRIMONIO(Activos - Pasivos) $", letravalorTot));
                            celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd30a.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd30a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd30a.UseVariableBorders = true;
                            celd30a.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd30a.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd30a);

                            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(dPatrimonioGar).ToString("###,##0.00"), letravalorTot));
                            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd31.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd31.UseVariableBorders = true;
                            celd31.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd31.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd31);

                            PdfPCell celd32 = new PdfPCell(new Phrase(" ", letraTitulos));
                            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd32.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd32.UseVariableBorders = true;
                            celd32.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd32.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd32.Colspan = 2;
                            tInfoFinanGarante.AddCell(celd32);

                            PdfPCell celd32a = new PdfPCell(new Phrase("TOTAL PASIVO + PATRIMONIO $", letravalorTot));
                            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd32a.UseVariableBorders = true;
                            celd32a.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd32a.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd32a);

                            PdfPCell celd38 = new PdfPCell(new Phrase(Convert.ToDecimal(dPasivoPatrimonioGar).ToString("###,##0.00"), letravalorTot));
                            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd38.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd38.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd38.UseVariableBorders = true;
                            celd38.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd38.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd38);


                            //-------------------------------INGRESOS ESGRESOS GARANTE---------------------------------

                            PdfPTable tInfoIngresosGar = new PdfPTable(2);
                            tInfoIngresosGar.WidthPercentage = 100;
                            tInfoIngresosGar.TotalWidth = page.Width - 90;
                            tInfoIngresosGar.HorizontalAlignment = 0;
                            float[] widthsIngresosGar = new float[] { .3f, .1f };
                            tInfoIngresosGar.SetWidths(widthsIngresosGar);

                            PdfPTable tInfoEgresosGar = new PdfPTable(2);
                            tInfoEgresosGar.WidthPercentage = 100;
                            tInfoEgresosGar.TotalWidth = page.Width - 90;
                            tInfoEgresosGar.HorizontalAlignment = 0;
                            float[] widthsEgresosGar = new float[] { .3f, .1f };
                            tInfoEgresosGar.SetWidths(widthsEgresosGar);

                            PdfPCell celdGI = new PdfPCell(new Phrase("INGRESOS", letravalorTot));
                            celdGI.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdGI.BackgroundColor = new BaseColor(198, 224, 180);
                            celdGI.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdGI.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdGI);

                            PdfPCell celdGE = new PdfPCell(new Phrase("EGRESOS", letravalorTot));
                            celdGE.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdGE.BackgroundColor = new BaseColor(198, 224, 180);
                            celdGE.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdGE.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdGE);


                            //*****INGRESOS
                            for (int g = 0; g < dtFluFinGar.Tables[2].Rows.Count; g++)
                            {
                                PdfPCell celdIG1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[2].Rows[g]["DESCRIPCION"].ToString(), letravalor));
                                celdIG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdIG1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoIngresosGar.AddCell(celdIG1);

                                PdfPCell celdIG2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[2].Rows[g]["VALOR_INGRESO"].ToString()).ToString("###,##0.00"), letravalor));
                                celdIG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdIG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoIngresosGar.AddCell(celdIG2);
                            }

                            PdfPCell celdaIGI1 = new PdfPCell((tInfoIngresosGar));
                            celdaIGI1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdaIGI1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdaIGI1.UseVariableBorders = true;
                            celdaIGI1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celdaIGI1.PaddingRight = 10;
                            celdaIGI1.Colspan = 2;
                            celdaIGI1.PaddingLeft = 10f;
                            celdaIGI1.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celdaIGI1);

                            //*****EGRESOS
                            for (int eg = 0; eg < dtFluFinGar.Tables[3].Rows.Count; eg++)
                            {
                                PdfPCell celdEG1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[3].Rows[eg]["DESCRIPCION"].ToString(), letravalor));
                                celdEG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdEG1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoEgresosGar.AddCell(celdEG1);

                                PdfPCell celdEG2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[3].Rows[eg]["VALOR_EGRESO"].ToString()).ToString("###,##0.00"), letravalor));
                                celdEG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdEG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoEgresosGar.AddCell(celdEG2);
                            }

                            PdfPCell celdaIGE1 = new PdfPCell((tInfoEgresosGar));
                            celdaIGE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdaIGE1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdaIGE1.UseVariableBorders = true;
                            celdaIGE1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celdaIGE1.Colspan = 2;
                            celdaIGE1.PaddingLeft = 10f;
                            celdaIGE1.PaddingRight = 10;
                            celdaIGE1.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celdaIGE1);

                            //-----------------------------------------------

                            PdfPCell celd34 = new PdfPCell(new Phrase("TOTAL INGRESOS", letravalorTot));
                            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd34.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd34.UseVariableBorders = true;
                            celd34.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd34.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd34.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd34.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd34);

                            PdfPCell celd35 = new PdfPCell(new Phrase("" + Convert.ToDecimal(dIngresos).ToString("###,##0.00"), letravalorTot));
                            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd35.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd35.UseVariableBorders = true;
                            celd35.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd35.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd35.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd35.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd35);

                            PdfPCell celd36 = new PdfPCell(new Phrase("TOTAL EGRESOS", letravalorTot));
                            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd36.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd36.UseVariableBorders = true;
                            celd36.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd36.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd36.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd36.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd36);

                            PdfPCell celd37 = new PdfPCell(new Phrase("" + Convert.ToDecimal(dEgresos).ToString("###,##0.00"), letravalorTot));
                            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd37.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd37.UseVariableBorders = true;
                            celd37.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd37.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd37.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd37.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd37);

                            //----------------------------------------

                            PdfPCell celd39 = new PdfPCell(new Phrase(" ", letraTitulos));
                            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd39.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd39.UseVariableBorders = true;
                            celd39.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd39.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd39.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd39.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                            celd39.Colspan = 2;
                            tInfoFinanGarante.AddCell(celd39);

                            PdfPCell celd40 = new PdfPCell(new Phrase("TOTAL INGRESOS - EGRESOS $", letravalorTot));
                            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd40.UseVariableBorders = true;
                            celd40.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd40.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd40.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd40);

                            PdfPCell celd41 = new PdfPCell(new Phrase(Convert.ToDecimal(dIngresosGar - dEgresosGar).ToString("###,##0.00"), letravalorTot));
                            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd41.UseVariableBorders = true;
                            celd41.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd41.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd41.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd41.BorderColorTop = iTextSharp.text.BaseColor.WHITE;

                            tInfoFinanGarante.AddCell(celd41);
                        }
                        catch (Exception ex)
                        {

                        }

                        PdfPTable tInfoGarante = new PdfPTable(7);
                        tInfoGarante.WidthPercentage = 100;
                        tInfoGarante.TotalWidth = page.Width - 90;
                        tInfoGarante.HorizontalAlignment = 0;
                        float[] widthsInfoGarante = new float[] { .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                        tInfoGarante.SetWidths(widthsInfoGarante);

                        PdfPCell celd20 = new PdfPCell((tInfoFinanGarante));
                        celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.Colspan = 7;
                        tInfoGarante.AddCell(celd20);

                        Doc.Add(tInfoGarante);

                        PdfPTable tGarTCIF9 = new PdfPTable(2);
                        tGarTCIF9.WidthPercentage = 100;
                        tGarTCIF9.TotalWidth = page.Width;
                        tGarTCIF9.HorizontalAlignment = 0;
                        tGarTCIF9.LockedWidth = true;
                        float[] widthstGarTCIF9 = new float[] { .5f, .1f };
                        tGarTCIF9.SetWidths(widthstGarTCIF9);

                        PdfPTable tGarTCIF10 = new PdfPTable(3);
                        tGarTCIF10.WidthPercentage = 100;
                        tGarTCIF10.TotalWidth = page.Width;
                        tGarTCIF10.HorizontalAlignment = 0;
                        float[] widthstGarTCIF10 = new float[] { .3f, .4f, .3f };
                        tGarTCIF10.SetWidths(widthstGarTCIF10);

                        if (dtiGar.Tables[0].Rows.Count > 0)
                        {
                            PdfPCell celdag7 = new PdfPCell(new Phrase("\nREFERENCIAS PERSONALES GARANTE\n\n", letraTabla));
                            celdag7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdag7.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celdag7.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdag7.Colspan = 2;
                            tGarTCIF9.AddCell(celdag7);

                            Doc.Add(tGarTCIF9);

                            for (int i = 0; i < dtiGar.Tables[0].Rows.Count; i++)
                            {
                                PdfPCell celgRefPer = new PdfPCell(new Phrase("Nombre:", letravalorTot));
                                celgRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celgRefPer.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tGarTCIF10.AddCell(celgRefPer);

                                PdfPCell celgRefPer1 = new PdfPCell(new Phrase(dtiGar.Tables[0].Rows[i]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                                celgRefPer1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTCIF10.AddCell(celgRefPer1);
                                tGarTCIF10.AddCell(celgvacia);

                                PdfPCell celgRefPer2 = new PdfPCell(new Phrase("Dirección", letravalorTot));
                                celgRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celgRefPer2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tGarTCIF10.AddCell(celgRefPer2);

                                PdfPCell celgRefPer3 = new PdfPCell(new Phrase(dtiGar.Tables[0].Rows[i]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                                celgRefPer3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTCIF10.AddCell(celgRefPer3);
                                tGarTCIF10.AddCell(celgvacia);

                                PdfPCell celgRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalorTot));
                                celgRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celgRefPer4.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tGarTCIF10.AddCell(celgRefPer4);

                                PdfPCell celgRefPer5 = new PdfPCell(new Phrase(dtiGar.Tables[0].Rows[i]["RPER_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
                                celgRefPer5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgRefPer5.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTCIF10.AddCell(celgRefPer5);
                                tGarTCIF10.AddCell(celgvacia);
                            }
                        }

                        Doc.Add(tGarTCIF10);
                    }
                    catch (Exception ex)
                    {
                        sMensajeError = "Error: Revise los datos. " + ex;
                        //Doc.Close();
                    }

                }
                #endregion

                Doc.NewPage();

                PdfPTable tGarTC10 = new PdfPTable(2);
                tGarTC10.WidthPercentage = 100;
                tGarTC10.TotalWidth = page.Width;
                tGarTC10.HorizontalAlignment = 0;
                float[] widthstGarTC10 = new float[] { .5f, .1f };
                tGarTC10.SetWidths(widthstGarTC10);

                PdfPCell cellcab11 = new PdfPCell(new Phrase("DECLARACIONES Y AUTORIZACIONES\n\n", letraTabla));
                cellcab11.Border = Rectangle.NO_BORDER;
                cellcab11.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab11.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab11.Colspan = 2;
                tGarTC10.AddCell(cellcab11);

                Doc.Add(tGarTC10);

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    if (dtn.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "2")
                    {
                        PdfPCell celMenor = new PdfPCell(new Phrase(" ‟ Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString()
                        + ",CC. " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + ", mayor de edad, domiciliado en la ciudad de "
                        + sCiudad + " en calidad de Tutor y/o Representante legal del menor " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString()
                        + " con C.I. Nro. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + ", titular de la cuenta Infanto-Juvenil Nro." + dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString()
                        + ", declaro expresamente que previo a suscribir la " +
                            "presente solicitud; he sido completamente instruida e informada de los planes de recompensa, servicios, costos, cargos, " +
                            "servicios adicionales, beneficios y los términos y condiciones respecto al uso, manejo y mantenimiento de la tarjeta de " +
                            "crédito emitida por la COOPERATIVA DE AHORRO Y CREDITO CREA LTDA.\n", letravalor));
                        celMenor.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celMenor.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        celMenor.Colspan = 2;
                        tsolIng5h.AddCell(celMenor);
                    }
                }

                PdfPCell celDecAut6 = new PdfPCell(new Phrase("Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString()
                + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + " CC. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                + ", declaro expresamente que previo a suscribir la " +
                "presente solicitud; he sido completamente instruida e informada de los planes de recompensa, servicios, costos, cargos, " +
                "servicios adicionales, beneficios y los términos y condiciones respecto al uso, manejo y mantenimiento de la tarjeta de " +
                "crédito emitida por la COOPERATIVA DE AHORRO Y CREDITO CREA LTDA.\n\n", letravalor));
                celDecAut6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut6.Colspan = 2;
                tsolIng5h.AddCell(celDecAut6);

                PdfPCell celDecAut7 = new PdfPCell(new Phrase("Declaro que conozco y acepto que, en caso de que requiera utilizar la tarjeta de crédito en el exterior de manera física deberé " +
                "solicitar una autorización a la Cooperativa y asumiré los costos de prestaciones en el exterior de tarjetas de crédito; valores que " +
                "deberán ajustarse al tarifario que me ha sido informado y entregado a la firma del contrato.\n\n", letravalor));
                celDecAut7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut7.Colspan = 2;
                tsolIng5h.AddCell(celDecAut7);

                PdfPCell celDecAut8 = new PdfPCell(new Phrase("Declaro que toda la información contenida en esta solicitud es verdadera y en caso de que se presenten inconsistencias de " +
                "cualquier tipo acudiré a la Cooperativa inmediatamente a modificar o regularizar conforme sea oportuno.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("Autorizo a la Cooperativa CREA a solicitar, recabar, acceder y obtener en cualquier momento, las veces que sean necesarias y, " +
                "a través de cualquier fuente, los datos e información personal que repose, este contenida, o pudiera ser prevista o brindada, " +
                "por el Sistema Nacional de Registros de Datos Públicos, burós de información de crédito, servicios de información " +
                "estadísticas, sociodemográfica, comportamiento e historial crediticio, información económica y/o financiera, y de " +
                "contabilidad y cualquier otra que se necesite o se encuentre en cualquier institución pública o privada y declara que se " +
                "somete al tratamiento de los datos establecidos e informados por la Cooperativa.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("El socio solicita y autoriza que en caso de requerir de cambio de clave de la tarjeta de crédito pueda realizar por medio del " +
                "servicio de Chatbot de la Cooperativa.La Cooperativa no será responsable del uso y manipulación que tenga el socio para " +
                "acceder y manipular este servicio por medio de su aplicativo de Whatsaap.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información transacciones y otras pérdidas causadas por fallos " +
                "en su computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es responsable por " +
                "daños ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, malware, hackers u otros daños " +
                "que puedan introducirse en su equipo en el transcurso de la interacción por internet.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("Al utilizar los servicios electrónicos, el SOCIO conoce que las interacciones por internet nunca serán totalmente privadas ni " +
                "seguras, y que el nivel de seguridad de su dispositivo es de su responsabilidad.Aunque la Cooperativa CREA interponga todas " +
                "las medidas de seguridad necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace " +
                "responsable por cualquier acceso por terceros o violaciones que se pudiera presentar en el transcurso de la manipulación de " +
                "los servicios electrónicos.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("El tarjetahabiente autoriza para que la Cooperativa por medio de su chatbot “Mari” así como por los demás canales " +
                "electrónicos oficiales de la Cooperativa CREA realice llamadas informativas, le envíe publicidad, por gestión de cobro, " +
                "promocionales, encuestas de servicios, o notificaciones, información de sus movimientos transaccionales o cualquier " +
                "información sobre su tarjeta a los números telefónicos y / o correo(s) electrónico(s) por mi registrados en la Cooperativa y, los " +
                "que se actualicen en el futuro.Así mismo, autorizo para que se utilice mi dirección de domicilio o laboral registrada para las " +
                "gestiones contenidas en esta cláusula.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("De conformidad con lo previsto en la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy expresamente " +
                "mi consentimiento a fin de que los documentos generados puedan ser materializados en cualquier momento a elección del " +
                "acreedor, para el uso que estime conveniente.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);


                Doc.Add(tsolIng5h);

                Doc.NewPage();

                PdfPCell cellcab12 = new PdfPCell(new Phrase("REGISTRO DE FIRMAS\n\n", letraTabla));
                cellcab12.Border = Rectangle.NO_BORDER;
                cellcab12.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab12.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab12.Colspan = 2;
                tcab12.AddCell(cellcab12);

                Doc.Add(tcab12);
                string existeSocio = "N";
                try
                {
                    //--Esta validacion es solo para ciertos socios que generaron la solicitud desde la APP pero no tiene el documento impreso
                    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsFirma = tcDocs.CargarDatosSql("select * from temp_tc_tarjetas_cam_fecha where codigo_socio = " + codigoSocio, out sError);
                    if (sError.Length == 0)
                    {
                        if (dsFirma.Tables[0].Rows.Count != 0)
                            existeSocio = "S";
                        else
                            existeSocio = "N";
                    }
                    else
                    {
                        existeSocio = "N";
                    }
                }
                catch (Exception ex)
                {
                    existeSocio = "N";
                }


                if (dtn.Tables[0].Rows.Count > 0)
                {
                    if (dtipc.Tables[0].Rows.Count > 0)
                    {
                        var phraseAux = new Phrase();
                        phraseAux.Add(new Chunk("Tipo de Cuenta : ", letravalorTot));
                        phraseAux.Add(new Chunk(dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString() + "  \n\n\n\n\n", letravalor));
                        PdfPCell celfirmas = new PdfPCell(phraseAux);
                        celfirmas.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celfirmas.HorizontalAlignment = Element.ALIGN_LEFT;
                        celfirmas.Colspan = 2;
                        tsolIng5i.AddCell(celfirmas);

                        if (dtn.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "1")//***VALIDA SI EL SOCIO ES MAYOR DE EDAD PARA LAS FIRMAS
                        {
                            string[] arrayNombres = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(' ');
                            string nombreFirma = arrayNombres[0].ToLower();
                            string apellidoFirma = dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString().ToLower();
                            Font letraFirma = FontFactory.GetFont(FontFactory.TIMES_ITALIC, 09, Font.NORMAL);

                            if (dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                            {
                                if (dtfirmante.Tables[0].Rows.Count > 1)
                                {
                                    if (existeSocio == "N")
                                    {
                                        PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(clsDocumentosTC.UppercaseFirst(nombreFirma) + " " + clsDocumentosTC.UppercaseFirst(apellidoFirma), letraFirma));
                                        celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmaTitularCursiva.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmaTitularCursiva);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                    else
                                    {
                                        PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(clsDocumentosTC.UppercaseFirst(nombreFirma) + " " + clsDocumentosTC.UppercaseFirst(apellidoFirma), letraFirma));
                                        celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmaTitularCursiva.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmaTitularCursiva);

                                        char[] delimiterChars = { ' ' };
                                        string[] words = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(delimiterChars);

                                        PdfPCell celfirCU = new PdfPCell(new Phrase("" + words[0] + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + "\n\n", letravaItalic));
                                        celfirCU.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirCU.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirCU.Colspan = 2;
                                        tsolIng5i.AddCell(celfirCU);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                }
                                else
                                {
                                    if (existeSocio == "N")
                                    {
                                        PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(clsDocumentosTC.UppercaseFirst(nombreFirma) + " " + clsDocumentosTC.UppercaseFirst(apellidoFirma), letraFirma));
                                        celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmaTitularCursiva.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmaTitularCursiva);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                    + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                    else
                                    {
                                        PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(clsDocumentosTC.UppercaseFirst(nombreFirma) + " " + clsDocumentosTC.UppercaseFirst(apellidoFirma), letraFirma));
                                        celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmaTitularCursiva.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmaTitularCursiva);

                                        char[] delimiterChars = { ' ' };
                                        string[] words = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(delimiterChars);

                                        PdfPCell celfirCU = new PdfPCell(new Phrase("" + words[0] + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + "\n\n", letravaItalic));
                                        celfirCU.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirCU.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirCU.Colspan = 2;
                                        tsolIng5i.AddCell(celfirCU);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                }
                            }
                            else
                            {
                                if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL TITULAR MAS INTERDICTO
                                    PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Titular\n " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "CURADOR : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                    celfirmasa.Colspan = 2;
                                    tsolIng5i.AddCell(celfirmasa);
                                }

                                if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL TITULAR MAS APODERADO
                                    PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "APODERADO : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                    celfirmasa.Colspan = 2;
                                    tsolIng5i.AddCell(celfirmasa);
                                }

                                if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                                {
                                    if (existeSocio == "N")
                                    {
                                        PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(clsDocumentosTC.UppercaseFirst(nombreFirma) + " " + clsDocumentosTC.UppercaseFirst(apellidoFirma), letraFirma));
                                        celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmaTitularCursiva.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmaTitularCursiva);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                    + "Firma Titular \n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + " " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                    else
                                    {
                                        PdfPCell celfirmaTitularCursiva = new PdfPCell(new Phrase(clsDocumentosTC.UppercaseFirst(nombreFirma) + " " + clsDocumentosTC.UppercaseFirst(apellidoFirma), letraFirma));
                                        celfirmaTitularCursiva.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmaTitularCursiva.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmaTitularCursiva.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmaTitularCursiva);

                                        char[] delimiterChars = { ' ' };
                                        string[] words = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(delimiterChars);

                                        PdfPCell celfirCU = new PdfPCell(new Phrase("" + words[0] + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + "\n\n", letravaItalic));
                                        celfirCU.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirCU.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirCU.Colspan = 2;
                                        tsolIng5i.AddCell(celfirCU);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                            {
                                //***FIRMAS DEL TITULAR MAS INTERDICTO
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                //+ "Firma Representante\n"
                                + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "CURADOR: " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }

                            if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                            {
                                //***FIRMAS DEL TITULAR MAS APODERADO
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                //+ "Firma Representante\n"
                                + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "APODERADO: " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }

                            if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                            {
                                //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                //+ "Firma Representante\n"
                                + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "R.L.: " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n"
                                + "C.I.: " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n\n", letravalorTot));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }
                        }


                        PdfPCell celFecSoli = new PdfPCell(new Phrase("Fecha de solicitud: " + sCiudad + ", " + Convert.ToDateTime(dstjc.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString()).ToString("dd/MMMM/yyyy") + "\n\n", letravalorTot));
                        celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFecSoli.Colspan = 2;
                        tsolIng5i.AddCell(celFecSoli);
                    }
                }
                else
                {

                    PdfPCell celfirmas0 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                    //+ "              Firma Representante 1\n"
                    + "Firma Titular \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                    + "RUC: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                    + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n\n", letravalorTot));
                    celfirmas0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas0.HorizontalAlignment = Element.ALIGN_CENTER;
                    tsolIng5i.AddCell(celfirmas0);

                    PdfPCell celfirmas01 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                    //+ "              Firma Representante 2\n"
                    + "Firma Titular \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                    + "RUC: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString() + "\n"
                    + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "  \n\n\n", letravalorTot));
                    celfirmas01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas01.HorizontalAlignment = Element.ALIGN_CENTER;
                    tsolIng5i.AddCell(celfirmas01);

                    PdfPCell celFecSoli = new PdfPCell(new Phrase("Fecha de la solicitud" + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy") + "\n\n", letravalorTot));
                    celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFecSoli.Colspan = 2;
                    tsolIng5i.AddCell(celFecSoli);

                    //  tsolIng5i.AddCell(celfirmasa);


                }

                Doc.Add(tsolIng5i);

                if (existeSocio == "N")
                {
                    #region Registro firma Garantes

                    PdfPTable tfirmasGarantes = new PdfPTable(2);
                    tfirmasGarantes.WidthPercentage = 100;
                    tfirmasGarantes.TotalWidth = page.Width - 90;
                    tfirmasGarantes.HorizontalAlignment = 0;
                    float[] widtfirmasGarantes = new float[] { .3f, .3f };
                    tfirmasGarantes.SetWidths(widtfirmasGarantes);

                    Font letraFirmas1 = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);

                    PdfPCell cfirmagrvacia = new PdfPCell(new Phrase("\n\n", letravalorTot));
                    cfirmagrvacia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cfirmagrvacia.HorizontalAlignment = Element.ALIGN_CENTER;
                    cfirmagrvacia.Colspan = 2;
                    tfirmasGarantes.AddCell(cfirmagrvacia);

                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Equals("S"))
                    {
                        if (dtnGar.Tables[0].Rows.Count > 0)
                        {
                            if (dtnGar.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "1")//***VALIDA SI EL SOCIO ES MAYOR DE EDAD PARA LAS FIRMAS GARANTES
                            {
                                if (dtipcGar.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipcGar.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                                {
                                    if (dtfirmante.Tables[0].Rows.Count > 1)
                                    {
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Garante\n" + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }
                                    else
                                    {
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Garante\n" + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }

                                    //if (dtfirmanteGar.Tables[0].Rows.Count > 0)
                                    //{
                                    //    if (dtfirmanteGar.Tables[0].Rows.Count > 1)
                                    //    {
                                    //        for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                                    //        {
                                    //            if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                    //            {
                                    //                PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n"
                                    //                //+ "Firma Adicional \n"
                                    //                + "Firma Adicional Garante\n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    //                + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    //                + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                    //                + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                                    //                cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    //                cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                                    //                tfirmasGarantes.AddCell(cfirmagrb);
                                    //            }
                                    //        }

                                    //    }
                                    //    else
                                    //    {
                                    //        for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                                    //        {
                                    //            if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                    //            {
                                    //                PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n"
                                    //                //+ "Firma Adicional \n"
                                    //                + "Firma Adicional Garante\n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    //                + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    //                + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                    //                + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                                    //                cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    //                cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                                    //                tfirmasGarantes.AddCell(cfirmagrb);
                                    //            }
                                    //        }
                                    //    }

                                    //}
                                    //else
                                    //{
                                    //    OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                                    //    return;
                                    //}
                                }
                                else
                                {
                                    if (dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                                    {
                                        //***FIRMAS DEL Garante MAS INTERDICTO
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                        //+ "Firma Representante\n"
                                        + "Firma Garante\n " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                        + "CURADOR : " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                        + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }

                                    if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                                    {
                                        //***FIRMAS DEL Garante MAS APODERADO
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                        //+ "Firma Representante\n"
                                        + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                        + "APODERADO : " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                        + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }

                                    if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                                    {
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                        + "Firma Garante \n" + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + "C.I.: " + " " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;

                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }
                                }
                            }
                            else
                            {
                                if (dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL Garante MAS INTERDICTO
                                    PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "CURADOR: " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cfirmagr.Colspan = 2;
                                    tfirmasGarantes.AddCell(cfirmagr);
                                }

                                if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL Garante MAS APODERADO
                                    PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "APODERADO: " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cfirmagr.Colspan = 2;
                                    tfirmasGarantes.AddCell(cfirmagr);
                                }

                                if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                                {
                                    //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
                                    PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "R.L.: " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n"
                                    + "C.I.: " + dtnGar.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n\n", letravalorTot));
                                    cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cfirmagr.Colspan = 2;
                                    tfirmasGarantes.AddCell(cfirmagr);
                                }
                            }
                        }
                        else
                        {

                            PdfPCell cfirmagr0 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                            //+ "              Firma Representante 1\n"
                            + "Firma Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            + "RUC: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                            + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n\n", letravalorTot));
                            cfirmagr0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cfirmagr0.HorizontalAlignment = Element.ALIGN_CENTER;
                            tfirmasGarantes.AddCell(cfirmagr0);

                            PdfPCell cfirmagr01 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                            //+ "              Firma Representante 2\n"
                            + "Firma Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            + "RUC: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString() + "\n"
                            + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "  \n\n\n", letravalorTot));
                            cfirmagr01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cfirmagr01.HorizontalAlignment = Element.ALIGN_CENTER;
                            tfirmasGarantes.AddCell(cfirmagr01);

                            //if (dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                            //{

                            //    PdfPCell cfirmagr1 = new PdfPCell(new Phrase("Tipo de Cuenta :     " + dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString() + "  \n\n\n\n\n", letravalor));
                            //    cfirmagr1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //    cfirmagr1.HorizontalAlignment = Element.ALIGN_LEFT;
                            //    cfirmagr1.Colspan = 2;
                            //    tfirmasGarantes.AddCell(cfirmagr1);

                            //    if (dtfirmanteGar.Tables[0].Rows.Count > 0)
                            //    {
                            //        if (dtfirmanteGar.Tables[0].Rows.Count > 1)
                            //        {
                            //            for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                            //            {
                            //                if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                            //                {
                            //                    PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n\n"
                            //                    //+ "              Firma Adicional \n"
                            //                    + "Firma Adicional Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            //                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            //                    + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                            //                    + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                            //                    cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //                    cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                            //                    tfirmasGarantes.AddCell(cfirmagrb);
                            //                }
                            //            }

                            //        }
                            //        else
                            //        {
                            //            for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                            //            {
                            //                if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                            //                {
                            //                    PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n\n"
                            //                    //+ "              Firma Adicional \n"
                            //                    + "Firma Adicional Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            //                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            //                    + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                            //                    + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                            //                    cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //                    cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                            //                    tfirmasGarantes.AddCell(cfirmagrb);
                            //                }
                            //            }
                            //        }
                            //    }
                            //    else
                            //    {
                            //        OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                            //        return;
                            //    }
                            //}
                        }

                        Doc.Add(tfirmasGarantes);
                    }
                    #endregion

                    //PdfPCell cellcab13 = new PdfPCell(new Phrase("\n\nPARA USO EXCLUSIVO DE LA COOPERATIVA", letraTabla));
                    //cellcab13.Border = Rectangle.TOP_BORDER;
                    //cellcab13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //cellcab13.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    //cellcab13.HorizontalAlignment = Element.ALIGN_CENTER;
                    //cellcab13.Colspan = 2;
                    //tcab13.AddCell(cellcab13);

                    //Doc.Add(tcab13);

                    //DataSet dtCargoOf = null;

                    //if (dstjc.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                    //{
                    //    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    //    dtCargoOf = tcDocs.CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                    //                                + "from sifv_usuarios_sistema us, act_cargos ac "
                    //                                + "where us.codigo_usuario=" + dstjc.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError);
                    //}
                    //else
                    //{
                    //    tcDocs = new clsProceduresDocsTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    //    dtCargoOf = tcDocs.CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                    //                                + "from sifv_usuarios_sistema us, act_cargos ac "
                    //                                + "where us.codigo_usuario=" + dstjc.Tables[0].Rows[0]["codigo_usuario_ejecutivo"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError);

                    //}
                    //string sCargoOf = "";
                    //string sNombreUsr = "";

                    //if (dtCargoOf.Tables[0].Rows.Count != 0)
                    //{
                    //    sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                    //    sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
                    //}


                    //PdfPCell celUsoCoop = new PdfPCell(new Phrase("Declaro que se ha revisado la razonabilidad de la información proporcionada por la persona"
                    //+ " natural y que he verificado la documentación e información ortorgada.\n\n\n\n\n", letravalor));
                    //celUsoCoop.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celUsoCoop.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celUsoCoop.Colspan = 2;

                    //PdfPTable tfrmasUsr = new PdfPTable(2);
                    //tfrmasUsr.WidthPercentage = 100;
                    //tfrmasUsr.HorizontalAlignment = 0;
                    //float[] widthstfrmasUsr = new float[] { .4f, .4f };
                    //tfrmasUsr.SetWidths(widthstfrmasUsr);

                    //PdfPCell celdFirUsr2 = new PdfPCell(new Phrase("-------------------------------------------------\n"
                    //+ "Nombre   :  " + sNombreUsr + "\n"
                    //+ "Cargo      :  " + sCargoOf, letravalorTot));
                    //celdFirUsr2.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdFirUsr2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //tfrmasUsr.AddCell(celdFirUsr2);

                    //string nombre = "";
                    //if (codigoSocio == "2018")
                    //    nombre = "Caguana Vintimilla Jessica Gabriela";
                    //else
                    //    nombre = dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString();

                    //if (dstjc.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                    //{
                    //    PdfPCell celdFirUsr3 = new PdfPCell(new Phrase("-------------------------------------------------\n"
                    //    + "Nombre   :  " + nombre + "\n"
                    //    + "Cargo      :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n\n\n", letravalorTot));
                    //    celdFirUsr3.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    celdFirUsr3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    tfrmasUsr.AddCell(celdFirUsr3);
                    //}
                    //else
                    //{
                    //    DataSet dtCargoUsuario = tcDocs.CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                    //                + "from sifv_usuarios_sistema us, act_cargos ac "
                    //                + "where us.codigo_usuario= 16 and ac.codigo_cargo=us.codigo_cargo", out sError);
                    //    string sCargoUsuario = "";

                    //    string sNombreUsuario = "";

                    //    if (dtCargoOf.Tables[0].Rows.Count != 0)
                    //    {
                    //        sCargoUsuario = dtCargoUsuario.Tables[0].Rows[0]["descripcion"].ToString();
                    //        sNombreUsuario = dtCargoUsuario.Tables[0].Rows[0]["nombre"].ToString();
                    //    }

                    //    if (codigoSocio == "2018")
                    //    {
                    //        sNombreUsuario = "Caguana Vintimilla Jessica Gabriela";
                    //        sCargoUsuario = "Coordinador de Servicios Electrónicos";
                    //    }


                    //    PdfPCell celdFirUsr3 = new PdfPCell(new Phrase("-------------------------------------------------\n"
                    //    + "Nombre   :  " + sNombreUsuario + "\n"
                    //    + "Cargo      :  " + sCargoUsuario + "\n\n\n\n", letravalorTot));
                    //    celdFirUsr3.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    celdFirUsr3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    tfrmasUsr.AddCell(celdFirUsr3);
                    //}

                    //PdfPCell celUsoCoop2 = new PdfPCell(new Phrase("Fecha Impresión: " + DateTime.Now.ToString("dddd, dd MMMM/yyyy HH:mm:ss"), letravalorTot));
                    //celUsoCoop2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celUsoCoop2.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celUsoCoop2.Colspan = 2;
                    //tfrmasUsr.AddCell(celUsoCoop2);

                    //tsolIng5j.AddCell(celUsoCoop);

                    Doc.Add(tsolIng5j);
                    //Doc.Add(tfrmasUsr);
                }



                //System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
                Doc.Close();
                rutaArchivo = fic;
                //string path = fic;
                //WebClient client = new WebClient();
                //Byte[] buffer = client.DownloadData(path);

                //if (buffer != null)
                //{
                //    Response.ContentType = "application/pdf";
                //    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                //    Response.TransmitFile(path);
                //}

                respuesta.CodigoError = "0";
                respuesta.TipoError = "OK";
                respuesta.DescripcionError = "Solicitud generado correctamente";
                return respuesta;
            }
            catch (Exception ex)
            {
                Doc.Close();
                respuesta.CodigoError = "3";
                respuesta.TipoError = "Error: Revise los datos";
                respuesta.DescripcionError = ex.ToString();
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : GENERAR SOLICITUD TC.",
                Mensaje = "ERROR AL GENERAR DOC SOLICITUD, NRO SOLICITUD: " + sNroSolicitud,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "Error: Revise los datos";
            respuesta.DescripcionError = ex.ToString();
            return respuesta;
        }

    }

    public class HeaderFooterSolicitud : PdfPageEventHelper
    {

        r2d2 r = new r2d2();

        // This is the contentbyte object of the writer
        PdfContentByte cb;

        // we will put the final number of pages in a template
        PdfTemplate template;

        // we will put the final number of pages in a template
        PdfTemplate headerTemplate, footerTemplate;

        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;

        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;


        #region Fields
        private string _header;
        #endregion

        #region Properties
        public string Header
        {
            get { return _header; }
            set { _header = value; }
        }
        #endregion


        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                headerTemplate = cb.CreateTemplate(100, 100);
                footerTemplate = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
                //handle exception here
            }
            catch (System.IO.IOException ioe)
            {
                //handle exception here
            }
        }

        public override void OnStartPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
        {
            base.OnEndPage(writer, document);

            iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

            iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD | Font.UNDERLINE, iTextSharp.text.BaseColor.BLACK);

            PdfPTable tablaCabecera = new PdfPTable(2);
            tablaCabecera.WidthPercentage = 100;
            tablaCabecera.TotalWidth = document.PageSize.Width;
            tablaCabecera.HorizontalAlignment = 0;
            float[] widthstablaCabecera = new float[] { .2f, .5f };
            tablaCabecera.SetWidths(widthstablaCabecera);

            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
            imagen.BorderWidth = 0;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            imagen.UseVariableBorders = true;
            imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            float percentage = 0.0f;
            percentage = 100 / imagen.Width;
            imagen.ScalePercent(percentage * 100);

            PdfPCell celdaImg = new PdfPCell((imagen));
            celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
            celdaImg.UseVariableBorders = true;
            celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg.PaddingTop = 10f;
            celdaImg.PaddingBottom = 0f;
            celdaImg.PaddingLeft = 10f;
            celdaImg.PaddingRight = 10f;
            celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tablaCabecera.AddCell(celdaImg);

            // A gregar tabla para titulo

            PdfPTable tTitIni = new PdfPTable(1);
            tTitIni.WidthPercentage = 100;
            tTitIni.TotalWidth = document.PageSize.Width - 90;
            tTitIni.HorizontalAlignment = 0;
            float[] widthstTitIni = new float[] { .5f };
            tTitIni.SetWidths(widthstTitIni);

            PdfPCell celd = new PdfPCell(new Phrase("SOLICITUD DE TARJETA DE CRÉDITO MASTERCARD\n\n", baseFontBig));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.VerticalAlignment = Element.ALIGN_BOTTOM;
            tTitIni.AddCell(celd);

            PdfPCell celdaImg1 = new PdfPCell((tTitIni));
            celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaImg1.UseVariableBorders = true;
            celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.PaddingTop = 0f;
            celdaImg1.PaddingBottom = 0f;
            celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tablaCabecera.AddCell(celdaImg1);

            String text = " " + writer.PageNumber + " ";

            //Add paging to header
            /*{
                cb.BeginText();
                cb.SetFontAndSize(bf, 12);
                cb.SetTextMatrix(document.PageSize.GetRight(200), document.PageSize.GetTop(45));
                cb.ShowText(text);
                cb.EndText();
                float len = bf.GetWidthPoint(text, 12);
                //Adds "12" in Page 1 of 12
                cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len, document.PageSize.GetTop(45));
            }*/
            //Add paging to footer
            {
                cb.BeginText();
                cb.SetFontAndSize(bf, 10);
                cb.SetTextMatrix(document.PageSize.GetRight(30), document.PageSize.GetBottom(200));
                cb.ShowText(text);
                cb.EndText();
                float len = bf.GetWidthPoint(text, 10);
                cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
            }


            //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
            //first param is start row. -1 indicates there is no end row and all the rows to be included to write
            //Third and fourth param is x and y position to start writing
            tablaCabecera.WriteSelectedRows(0, -1, 0, document.PageSize.Height - 10, writer.DirectContent);


            PdfPTable tablaFooter = new PdfPTable(1); //2
            tablaFooter.WidthPercentage = 100;
            tablaFooter.TotalWidth = document.PageSize.Width;
            tablaFooter.HorizontalAlignment = 0;


            iTextSharp.text.Image imagenFooter = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\EntregaTC_footer.png");
            imagenFooter.BorderWidth = 0;
            imagenFooter.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            imagenFooter.UseVariableBorders = true;
            imagenFooter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

            PdfPCell celdaImgFootter = new PdfPCell((imagenFooter));
            celdaImgFootter.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdaImgFootter.UseVariableBorders = true;
            celdaImgFootter.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImgFootter.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImgFootter.PaddingTop = 0f;
            celdaImgFootter.PaddingBottom = 0f;
            celdaImgFootter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImgFootter.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tablaFooter.AddCell(celdaImgFootter);

            tablaFooter.WriteSelectedRows(0, -1, 0, document.PageSize.GetBottom(200), writer.DirectContent);
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            base.OnCloseDocument(writer, document);

            headerTemplate.BeginText();
            headerTemplate.SetFontAndSize(bf, 12);
            headerTemplate.SetTextMatrix(0, 0);
            headerTemplate.ShowText((writer.PageNumber - 1).ToString());
            headerTemplate.EndText();

            footerTemplate.BeginText();
            footerTemplate.SetFontAndSize(bf, 12);
            footerTemplate.SetTextMatrix(0, 0);
            footerTemplate.ShowText((writer.PageNumber - 1).ToString());
            footerTemplate.EndText();

        }


    }
}