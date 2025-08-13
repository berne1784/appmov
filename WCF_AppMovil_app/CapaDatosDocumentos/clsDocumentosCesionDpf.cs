using CapaDatos;
using CapaFirmaElectronica;
using CapaProductosSmart;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CapaDatosDocumentos
{
    public class clsDocumentosCesionDpf : clsConectar
    {
        public clsDocumentosCesionDpf(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public bool AutorizaCesionDPF(decimal codigoSolicitudDPF, decimal codigoSocio, string plataforma, string idDispositivo, out string sPVError, out string mensajeUsuario, out string sError)
        {
            mensajeUsuario = string.Empty;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_AUTORIZA_CESION_CERTIFICADO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Solicitud", OracleDbType.Decimal)).Value = codigoSolicitudDPF;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2, 100)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2, 100)).Value = idDispositivo;


            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                mensajeUsuario = "Ha ocurrido un inconveniente al autorizar solicitud cesion del DPF. Por favor intentelo mas tarde.";
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            // Obtencion codigo de plazo
            string codigoPlazo = this.ObtenerCodigoPlazo(myTrans, cn, codigoSolicitudDPF, out sPVError, out sError);
            if(!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "No se pudo obtener el codigo de plazo fijo para autorizar la solicitud.";
                return false;
            }

            // Cargando el documento anterior
            string documento = this.ObtenerDocumentoDpf(myTrans, cn, codigoPlazo, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "No se pudo obtener el documento del plazo fijo para autorizar la solicitud.";
                return false;
            }


            // Obtener datos cesion impresion
            CesionDpfImpresion cesionDpfImpresion = this.ObtenerDatosImpresion(myTrans, cn, codigoPlazo, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "No se pudieron obtener los datos para la generacion del documento de cesion.";
                return false;
            }

            // Cargar datos certificado
            DatosCertPlazoFijo certPlazoFijo = this.ObtenerDatosCertificado(myTrans, cn, codigoPlazo, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "No se pudieron obtener los datos del certificado para la generacion del documento de cesion.";
                return false;
            }

            string rutaDocumentoCesion = string.Empty;
            try
            {
                rutaDocumentoCesion = this.GenerarDocumentoCesion(codigoPlazo, cesionDpfImpresion, certPlazoFijo, documento);
            }
            catch(Exception ex)
            {
                mensajeUsuario = "Proceso fallido. No se pudo generar el documento de la cesion.";
                sError = "Error al generar documento de cesion..." + ex;
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            

            // Obtener Datos Firmas
            string[] datosConexionBD = new string[3];
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosFirmaCedente = clsUtilitariosFirma.ObtenerDatosFirma(cesionDpfImpresion.CesanteCodigo, "2", out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "Ocurrio un problema al obtener los datos para la firma del usuario cesante.";
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            var datosFirmaCesionario = clsUtilitariosFirma.ObtenerDatosFirma(cesionDpfImpresion.CesionarioCodigo, "2", out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "Ocurrio un problema al obtener los datos para la firma del usuario cesionario.";
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            string documentoFirmado = this.FirmarDocumentoCesion(datosFirmaCedente, datosFirmaCesionario, @"DPF_CESION" + codigoPlazo + ".pdf", rutaDocumentoCesion, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "Proceso fallido. No se pudo firmar el documento de cesion.";
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            smart.GrabarDocumentosFirmadosDPF(myTrans, cn, codigoPlazo, documentoFirmado, 2, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
            {
                mensajeUsuario = "Proceso fallido. No se pudo guardar el documento firmado de la cesion.";
                return false;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        private string ObtenerCodigoPlazo(OracleTransaction myTrans, OracleConnection cn, decimal codigoSolicitudDPF, out string sPVError, out string sError)
        {
            // Obtencion codigo de plazo
            string codigoPlazo = "0";
            sError = string.Empty;
            sPVError = string.Empty;

            try
            {
                string sql = "select c.codigo_plazo, c.numero_certificado ";
                sql += "from CAPTA_DEPCERT_SOLICITUD_CESION csc ";
                sql += "inner join CAPTA_CERTIFICADOS_DEPOSITO c ";
                sql += "on c.codigo_plazo=csc.codigo_plazo ";
                sql += "where codigo_solicitud_cesion=:codigoSolicitudCesionDPF";

                OracleCommand myCMD = new OracleCommand(sql, cn);
                myCMD.CommandType = CommandType.Text;
                myCMD.Parameters.Add("codigoSolicitudCesionDPF", codigoSolicitudDPF);
                OracleDataAdapter da = new OracleDataAdapter(myCMD);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    sPVError = "No se pudo obtener el codigo de plazo fijo.";
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                codigoPlazo = ds.Tables[0].Rows[0]["codigo_plazo"].ToString();
                return codigoPlazo;
            }
            catch (Exception ex)
            {
                sError = "Excepcion al obtener codigo de plazo fijo." + ex.ToString();
                myTrans.Rollback();
                cn.Close();
                return "";
            }
        }

        private string ObtenerDocumentoDpf(OracleTransaction myTrans, OracleConnection cn, string codigoPlazo, out string sPVError, out string sError)
        {
            // Cargando el documento anterior
            string documento = "";
            sError = string.Empty;
            sPVError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_DOCUMENTOS_DPF_SMART", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_num_dpf", OracleDbType.Decimal)).Value = codigoPlazo;
                myCMD.Parameters.Add(new OracleParameter("pn_cod_documento", OracleDbType.Decimal)).Value = "1";

                myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                OracleDataAdapter da = new OracleDataAdapter(myCMD);
                DataSet ds = new DataSet();
                da.Fill(ds);

                sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!string.IsNullOrWhiteSpace(sPVError))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    sPVError = "No se pudo obtener el documento dpf.";
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                documento = ds.Tables[0].Rows[0]["documento"].ToString();
                return documento;
            }
            catch (Exception ex)
            {
                sError = "Excepcion al obtener documento dpf smart" + ex.ToString();
                myTrans.Rollback();
                cn.Close();
                return "";
            }
        }

        private CesionDpfImpresion ObtenerDatosImpresion(OracleTransaction myTrans, OracleConnection cn, string codigoPlazo, out string sPVError, out string sError)
        {
            CesionDpfImpresion cesionDpfImpresion = new CesionDpfImpresion();
            sError = string.Empty;
            sPVError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_CESION_IMPRESION", cn);
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = codigoPlazo;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add("C_SOLICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleDataAdapter da = new OracleDataAdapter(myCMD);
                DataSet ds = new DataSet();
                da.Fill(ds);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!string.IsNullOrWhiteSpace(sPVError))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return cesionDpfImpresion;
                }

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    sPVError = "No se pudieron obtener los datos para la impresion de la cesion.";
                    myTrans.Rollback();
                    cn.Close();
                    return cesionDpfImpresion;
                }

                cesionDpfImpresion.FechaSistema = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_SISTEMA"].ToString());
                cesionDpfImpresion.CesanteId = ds.Tables[0].Rows[0]["cesanteid"].ToString();
                cesionDpfImpresion.CesionarioId = ds.Tables[0].Rows[0]["cesionarioid"].ToString();
                cesionDpfImpresion.CesanteCodigo = ds.Tables[0].Rows[0]["cesantecodigo"].ToString();
                cesionDpfImpresion.CesionarioCodigo = ds.Tables[0].Rows[0]["cesionariocodigo"].ToString();
                return cesionDpfImpresion;
            }
            catch (Exception ex)
            {
                sError = "Excepcion al obtener obtener datos para la impresion de la cesion." + ex.ToString();
                myTrans.Rollback();
                cn.Close();
                return cesionDpfImpresion;
            }
        }

        private DatosCertPlazoFijo ObtenerDatosCertificado(OracleTransaction myTrans, OracleConnection cn, string codigoPlazo, out string sPVError, out string sError)
        {
            DatosCertPlazoFijo certPlazoFijo = new DatosCertPlazoFijo();
            sError = string.Empty;
            sPVError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_BUSCA_CERTIFICADO_CESION", cn);
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = codigoPlazo;
                myCMD.Parameters.Add("C_BUSCA_CERTIFICADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                myCMD.Parameters.Add("C_BUSCA_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                myCMD.Parameters.Add("C_BUSCA_BENEFICIARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleDataAdapter da = new OracleDataAdapter(myCMD);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    sPVError = "No se pudieron obtener los datos del certificado de plazo fijo.";
                    myTrans.Rollback();
                    cn.Close();
                    return certPlazoFijo;
                }

                certPlazoFijo.NumeroCertificado = ds.Tables[0].Rows[0]["NUMERO_CERTIFICADO"].ToString();
                certPlazoFijo.Nombres = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                certPlazoFijo.Capital = decimal.Parse(ds.Tables[0].Rows[0]["CAPITAL"].ToString());
                certPlazoFijo.FechaCaptacion = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString());
                certPlazoFijo.TasaInteres = decimal.Parse(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString());
                certPlazoFijo.DiasPlazo = int.Parse(ds.Tables[0].Rows[0]["DIASPLAZO"].ToString());
                certPlazoFijo.FechaVencimiento = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString());
                certPlazoFijo.Interes = decimal.Parse(ds.Tables[0].Rows[0]["INTERES"].ToString());
                certPlazoFijo.Total = decimal.Parse(ds.Tables[0].Rows[0]["TOTAL"].ToString());
                certPlazoFijo.NombresCesionario = ds.Tables[0].Rows[0]["nombres_cesionario"].ToString();
                return certPlazoFijo;

            }
            catch (Exception ex)
            {
                sError = "Excepcion al obtener obtener datos certificado de plazo fijo." + ex.ToString();
                myTrans.Rollback();
                cn.Close();
                return certPlazoFijo;
            }
        }

        private string GenerarDocumentoCesion(string codigoPlazo, CesionDpfImpresion imp, DatosCertPlazoFijo cert, string documentoAnterior)
        {
            try
            {
                string nombre = @"DPF_CESION" + codigoPlazo + ".pdf";

                r2d2 r = new r2d2();
                string fic = r.pathTemp + nombre;

                //********INICIO PDF*******
                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Alexander Peñafiel");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                Doc.SetMargins(35.0f, 30.0f, 36.0f, 10f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

                Doc.Open();
                try
                {

                    PdfContentByte cb = writer.DirectContent;

                    Font letravalorPat = FontFactory.GetFont("Calibri Light", 7, Font.BOLD);
                    Font letraDet = FontFactory.GetFont("Calibri Light", 10, Font.BOLD);
                    Font letraDetFec = FontFactory.GetFont("Calibri Light", 8, Font.BOLD);
                    Font letraDetBlanc = FontFactory.GetFont("Calibri Light", 10, Font.BOLD, BaseColor.WHITE);

                    iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
                   ("", iTextSharp.text.FontFactory.GetFont("TIMES", 11, iTextSharp.text.Font.BOLD));
                    iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
                    p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    p1.Font.IsBold();
                    p1.SpacingAfter = 159f;
                    p1.Add(c1);

                    Doc.Add(p1);


                    // Cambio a font Good Vibrations 07/11/2023 SSEE
                    string fontCuriva = r.pathTemp + @"Fonts\GoodVibrations.ttf";
                    BaseFont customBaseFont = BaseFont.CreateFont(fontCuriva, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    Font letNombres = new Font(customBaseFont, 22);
                    letNombres.Color = new BaseColor(0, 28, 57);

                    //N° de DPF Smrt
                    ColumnText colndpf = new ColumnText(cb);
                    colndpf.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 760,
                        Width = 400,
                        Height = 20
                    });
                    colndpf.AddText(new Phrase("N°. " + Convert.ToDecimal(cert.NumeroCertificado).ToString().PadLeft(7, '0'), letraDetBlanc));
                    colndpf.Go();
                    //---
                    // A favor de
                    Phrase ph1 = new Phrase(CultureInfo.InvariantCulture.TextInfo.ToTitleCase(cert.Nombres.ToLower()), letNombres);
                    Paragraph pp1 = new Paragraph(ph1);
                    ColumnText col1 = new ColumnText(cb);
                    var bounds = new BoundsColumnText
                    {
                        PosX = 100,
                        PosY = 700,
                        Width = 510,
                        Height = 20
                    };
                    col1.SetSimpleColumnExt(bounds);
                    col1.Alignment = Element.ALIGN_CENTER;
                    col1.AddText(pp1);
                    col1.Go();
                    //---


                    //---
                    //Valor Deposito
                    ColumnText col2 = new ColumnText(cb);
                    col2.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 661,
                        Width = 400,
                        Height = 20
                    });
                    col2.AddText(new Phrase(cert.Capital.ToString("#####0.00"), letraDet));
                    col2.Go();


                    // Fecha Deposito
                    ColumnText col3 = new ColumnText(cb);
                    col3.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 639,
                        Width = 420,
                        Height = 20
                    });
                    col3.AddText(new Phrase(cert.FechaCaptacion.ToString("dd") + " de " +
                                                             cert.FechaCaptacion.ToString("MMMM") + " de " +
                                                             cert.FechaCaptacion.ToString("yyyy"), letraDet));
                    col3.Go();


                    //---
                    //Tasa % Anual:
                    ColumnText col4 = new ColumnText(cb);
                    col4.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 618,
                        Width = 400,
                        Height = 20
                    });
                    col4.AddText(new Phrase(cert.TasaInteres.ToString(), letraDet));
                    col4.Go();


                    //---
                    //Plazo en Días
                    ColumnText col5 = new ColumnText(cb);
                    col5.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 596,
                        Width = 400,
                        Height = 20
                    });
                    col5.AddText(new Phrase(cert.DiasPlazo.ToString() + " días", letraDet));
                    col5.Go();

                    //---
                    //Fecha de Vencimiento
                    ColumnText col6 = new ColumnText(cb);
                    col6.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 574,
                        Width = 420,
                        Height = 20
                    });
                    col6.AddText(new Phrase(cert.FechaVencimiento.ToString("dd") + " de " +
                                            cert.FechaVencimiento.ToString("MMMM") + " de " +
                                            cert.FechaVencimiento.ToString("yyyy"), letraDet));
                    col6.Go();

                    //---
                    //Interés a Recibir
                    ColumnText col7 = new ColumnText(cb);
                    col7.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 554,
                        Width = 400,
                        Height = 20
                    });
                    col7.AddText(new Phrase(cert.Interes.ToString("#####0.00"), letraDet));
                    col7.Go();

                    //-----DATOS CABECERA TABLA 7---

                    //---
                    //Total a Recibir
                    ColumnText col8 = new ColumnText(cb);
                    col8.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 265,
                        PosY = 532,
                        Width = 400,
                        Height = 20
                    });
                    col8.AddText(new Phrase(cert.Total.ToString("#####0.00"), letraDet));
                    col8.Go();

                    //-----CONTENIDO---
                    Font letraContenido = FontFactory.GetFont("Calibri Light", 9, Font.NORMAL);

                    //---

                    //-----CONTENIDO FINAL---
                    Font letraContFinal = FontFactory.GetFont("Calibri Light", 6, Font.NORMAL);
                    Font letraContFinalConte = FontFactory.GetFont("Calibri Light", 8, Font.BOLD);

                    ColumnText col100 = new ColumnText(cb);
                    col100.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 250,
                        PosY = 508,
                        Width = 400,
                        Height = 20
                    });
                    col100.AddText(new Phrase(cert.NombresCesionario, letraContFinalConte));
                    col100.Go();

                    //-----CONTENIDO FINAL 2-- -
                    ColumnText col10 = new ColumnText(cb);
                    col10.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 110,
                        PosY = 493,
                        Width = 400,
                        Height = 20
                    });
                    col10.AddText(new Phrase("Cuenca, " + imp.FechaSistema.ToString("dd") + " de " +
                                            imp.FechaSistema.ToString("MMMM") + " de " +
                                            imp.FechaSistema.ToString("yyyy"), letraContFinalConte));
                    col10.Go();


                    //-----FIRMA Cesante-- -
                    Font letraFirma = FontFactory.GetFont("Calibri Light", 10, Font.BOLD);
                    ColumnText col11 = new ColumnText(cb);
                    col11.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 40,
                        PosY = 375,
                        Width = 400,
                        Height = 20
                    });
                    col11.AddText(new Phrase("C.I " + imp.CesanteId, letraFirma));
                    col11.Go();

                    //-----FIRMA Cesionario-- -
                    col11 = new ColumnText(cb);
                    col11.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 255,
                        PosY = 375,
                        Width = 400,
                        Height = 20
                    });
                    col11.AddText(new Phrase("C.I " + imp.CesionarioId, letraFirma));
                    col11.Go();


                    WriteWaterMarkV2(Doc, r.pathTemp + @"\Images\FormatoDPFCesion.png");

                    Doc.Close();
                    byte[] readText = File.ReadAllBytes(fic);

                    string rutapdfUnido = UnirPdfs(documentoAnterior, readText);                    

                    return rutapdfUnido;
                }
                catch (Exception ex)
                {
                    Doc.Close();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void WriteWaterMarkV2(Document objPdfDocument, string strFileImage)
        {
            iTextSharp.text.Image objImagePdf;

            // Crea la imagen
            objImagePdf = iTextSharp.text.Image.GetInstance(strFileImage);
            // Cambia el tamaño de la imagen
            objImagePdf.ScaleToFit(600f, 1000f);
            // Se indica que la imagen debe almacenarse como fondo
            objImagePdf.Alignment = iTextSharp.text.Image.UNDERLYING;
            // Coloca la imagen en una posición absoluta
            objImagePdf.SetAbsolutePosition(0, 0);
            // Imprime la imagen como fondo de página
            objPdfDocument.Add(objImagePdf);
        }

        private string UnirPdfs(string pdfbase, byte[] cesion)
        {
            string outputFileName = Path.GetTempFileName();
            Document document = new Document();

            try
            {
                byte[] byteArray = Convert.FromBase64String(pdfbase);

                byte[][] pdfs = new byte[2][];
                pdfs[0] = byteArray;
                pdfs[1] = cesion;

                using (FileStream newFileStream = new FileStream(outputFileName, FileMode.Create))
                {
                    PdfCopy writer = new PdfCopy(document, newFileStream);
                    document.Open();
                    int cons = 0;
                    for (int j = 0; j < pdfs.Length; j++)
                    {
                        PdfReader reader = new PdfReader(pdfs[j]);
                        reader.ConsolidateNamedDestinations();
                        for (int i = 1; i <= reader.NumberOfPages; i++)
                        {
                            PdfImportedPage page = writer.GetImportedPage(reader, i);
                            PdfCopy.PageStamp stamp = writer.CreatePageStamp(page);
                            // CHANGE THE PAGE,
                            // e.g. by manipulating stamp.GetOverContent()
                            ColumnText.ShowTextAligned(stamp.GetOverContent(), Element.ALIGN_CENTER, new Phrase(String.Format("Página {0} de {1}", i + cons, 2)), 300, 20, 0);
                            //
                            stamp.AlterContents();
                            writer.AddPage(page);
                        }
                        cons = reader.NumberOfPages;

                        PRAcroForm form = reader.AcroForm;
                        if (form != null)
                        {
                            writer.CopyAcroForm(reader);
                        }
                        reader.Close();
                    }
                    writer.Close();
                    document.Close();
                }
            }
            finally
            {
                document.Close();
            }
            return outputFileName;
        }

        private string FirmarDocumentoCesion(DatosSocioFirmaDigital datosFirmaCedente, DatosSocioFirmaDigital datosFirmaCesionario, string nombreDocumento, string ruta, out string sPVError, out string sError)
        {
            sError = sPVError = string.Empty;
            string documentoFirmado = "";
            try
            {
                #region Firma con cedente
                PosicionFirma posicionesFirma = new PosicionFirma
                {
                    Posx = "40",
                    Posy = "395",
                    NumPag = "2",
                    PosxEmp = "450",
                    PosyEmp = "395",
                    NumPagEmp = "2",
                    NomEtiqueta = "",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };

                var payloadFirma = new PayloadFirmaDoc
                {
                    Cedula = datosFirmaCedente.NumeroCedula,
                    Nombre = datosFirmaCedente.Nombre,
                    Ap1 = datosFirmaCedente.Apellido1,
                    Ap2 = datosFirmaCedente.Apellido2,
                    Direccion = datosFirmaCedente.Direccion,
                    Telefono = datosFirmaCedente.Telefono,
                    Provincia = datosFirmaCedente.Provincia,
                    Ciudad = datosFirmaCedente.Ciudad,
                    Pais = datosFirmaCedente.Pais,
                    Email = datosFirmaCedente.Email,
                    Nom = nombreDocumento,
                    Usuario = datosFirmaCedente.Usuario,
                    Password = datosFirmaCedente.Password,
                    ComprobanteBase64 = Convert.ToBase64String(System.IO.File.ReadAllBytes(ruta)),
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = datosFirmaCedente.CorreoFirma,
                    EmailEmpresaCopia = datosFirmaCedente.CopiaCorreoFirma,
                    IdFirmanteEmpresa = datosFirmaCedente.IdFirmante,
                    EnvioMail = "0",
                    Identificador = datosFirmaCedente.Identificador,
                    Firmante = "",
                    Posiciones = posicionesFirma
                };

                clsCertificadoElectronico.subirDocumentoConPosicionFirmas(datosFirmaCedente.Url, payloadFirma, out documentoFirmado, out sPVError);
                if (sPVError.Length != 0)
                {
                    return "";                    
                }
                if (!clsUtilitariosFirma.IsDocSigned(datosFirmaCedente.Url, documentoFirmado, out sPVError))
                {
                    return "";
                }
                #endregion

                var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado);
                documentoFirmado = entity.resp;

                #region Firma con cesionario                
                posicionesFirma = new PosicionFirma
                {
                    Posx = "250",
                    Posy = "395",
                    NumPag = "2",
                    PosxEmp = "0",
                    PosyEmp = "0",
                    NumPagEmp = "0",
                    NomEtiqueta = "",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };

                payloadFirma = new PayloadFirmaDoc
                {
                    Cedula = datosFirmaCesionario.NumeroCedula,
                    Nombre = datosFirmaCesionario.Nombre,
                    Ap1 = datosFirmaCesionario.Apellido1,
                    Ap2 = datosFirmaCesionario.Apellido2,
                    Direccion = datosFirmaCesionario.Direccion,
                    Telefono = datosFirmaCesionario.Telefono,
                    Provincia = datosFirmaCesionario.Provincia,
                    Ciudad = datosFirmaCesionario.Ciudad,
                    Pais = datosFirmaCesionario.Pais,
                    Email = datosFirmaCesionario.Email,
                    Nom = nombreDocumento,
                    Usuario = datosFirmaCesionario.Usuario,
                    Password = datosFirmaCesionario.Password,
                    ComprobanteBase64 = documentoFirmado,
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = datosFirmaCesionario.CorreoFirma,
                    EmailEmpresaCopia = datosFirmaCedente.Email,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "1",
                    Identificador = datosFirmaCesionario.Identificador,
                    Firmante = "",
                    Posiciones = posicionesFirma
                };

                clsCertificadoElectronico.subirDocumentoConPosicionFirmas(datosFirmaCesionario.Url, payloadFirma, out documentoFirmado, out sPVError);
                if (sPVError.Length != 0)
                {
                    return "";
                }
                if (!clsUtilitariosFirma.IsDocSigned(datosFirmaCedente.Url, documentoFirmado, out sPVError))
                {
                    return "";
                }
                #endregion

                entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado);
                documentoFirmado = entity.resp;

                return documentoFirmado;
            }
            catch(Exception ex)
            {
                sError = "Error al firmar documento: " + ex;
                return "";
            }
        }
    }

    public class CesionDpfImpresion
    {
        public DateTime FechaSistema { get; set; }
        public string CesanteId { get; set; }
        public string CesionarioId { get; set; }
        public string CesanteCodigo { get; set; }
        public string CesionarioCodigo { get; set; }
    }

    public class DatosCertPlazoFijo
    {
        public string NumeroCertificado { get; set; }
        public string Nombres { get; set; }
        public decimal Capital { get; set; }
        public DateTime FechaCaptacion { get; set; }
        public decimal TasaInteres { get; set; }
        public int DiasPlazo { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Interes { get; set; }
        public decimal Total { get; set; }
        public string NombresCesionario { get; set; }
    }

}
