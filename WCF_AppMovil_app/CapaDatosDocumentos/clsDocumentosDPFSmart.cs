using CapaDatos;
using CapaDeDatosCommons;
using CapaFirmaElectronica;
using CapaModelo;
using CapaProductosSmart;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;


namespace CapaDatosDocumentos
{
    public class clsDocumentosDPFSmart
    {
        string[] datosConexionBD = new string[3];
        r2d2 r = new r2d2();
        Numalet let = new Numalet();
        clsTexto t = new clsTexto();

        private static readonly int ambienteFirmaQr = 1;

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public void GenerarDocumento(string sCodigoSocio, string sCodigoPlazo, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            string sNombreDocumento = "";
            string sRuta = "";

            ImprimirDocumentoV2(sCodigoPlazo, out sNombreDocumento, out sRuta, out sRespuesta);
            if (sRespuesta.CodigoError == "0")
            {
                FirmarDocumento(sCodigoPlazo, sCodigoSocio, sNombreDocumento, sRuta, out sDocumentoFirmado, out sRespuesta);
            }
        }
        private void FirmarDocumento(string sNumeroPlazoFijo, string sCodigoSocio, string sNombreDocumento, string sRuta, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };

            const string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el certificado de Plazo Fijo. 
                                            Por favor comunicarse a cualquier oficina de la institución.";

            try
            {
                string sPVError = "", sError;
                var datosFirma = clsUtilitariosFirma.ObtenerDatosFirma(sCodigoSocio, "2", out sPVError, out sError);
                if (!string.IsNullOrEmpty(sError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "";
                    return;
                }
                if (!string.IsNullOrEmpty(sPVError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sPVError;
                    sRespuesta.TipoError = "";
                    return;
                }

                PosicionFirma posicionesFirma = new PosicionFirma
                {
                    Posx = "60",
                    Posy = "95",
                    NumPag = "1",
                    PosxEmp = "450",
                    PosyEmp = "95",
                    NumPagEmp = "1",
                    NomEtiqueta = "",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };

                var payloadFirma = new PayloadFirmaDoc
                {
                    Cedula = datosFirma.NumeroCedula,
                    Nombre = datosFirma.Nombre,
                    Ap1 = datosFirma.Apellido1,
                    Ap2 = datosFirma.Apellido2,
                    Direccion = datosFirma.Direccion,
                    Telefono = datosFirma.Telefono,
                    Provincia = datosFirma.Provincia,
                    Ciudad = datosFirma.Ciudad,
                    Pais = datosFirma.Pais,
                    Email = datosFirma.Email,
                    Nom = sNombreDocumento,
                    Usuario = datosFirma.Usuario,
                    Password = datosFirma.Password,
                    ComprobanteBase64 = Convert.ToBase64String(System.IO.File.ReadAllBytes(sRuta)),
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = datosFirma.CorreoFirma,
                    EmailEmpresaCopia = datosFirma.CopiaCorreoFirma,
                    IdFirmanteEmpresa = datosFirma.IdFirmante,
                    EnvioMail = "1",
                    Identificador = datosFirma.Identificador,
                    Firmante = "",
                    Posiciones = posicionesFirma
                };

                clsCertificadoElectronico.subirDocumentoConPosicionFirmas(datosFirma.Url, payloadFirma, out sDocumentoFirmado, out sPVError);

                if (sPVError.Length == 0)
                {
                    if (!clsUtilitariosFirma.IsDocSigned(datosFirma.Url, sDocumentoFirmado, out sPVError))
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "ERROR AL FIRMAR DOCUMENTO";
                        return;
                    }

                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sDocumentoFirmado);
                    sDocumentoFirmado = entity.resp;
                    string sNomFirma = entity.nomFirma;
                    string sPass = entity.pass;

                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    bool grabarDocs = smart.GrabarDocumentosFirmadosDPF(sNumeroPlazoFijo, sDocumentoFirmado, 1, out sPVError, out sError);

                    if (grabarDocs)
                    {
                        if (sPVError.Length != 0)
                        {
                            log.Info("ERROR AL GUARDAR DOCUMENTO FIRMAD sPVError: " + sPVError);
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = sPVError;
                            sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                        }
                    }
                    else
                    {
                        log.Info("ERROR AL GUARDAR DOCUMENTO FIRMA sError: " + sError);
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                    }
                }
                else
                {
                    log.Info("ERROR FIRMA digital DPF JSON: " + datosFirma.Url + " Data " + JsonConvert.SerializeObject(payloadFirma));
                    log.Info("ERROR FIRMA digital DPF: " + sPVError);
                    sRespuesta.TipoError = "ERROR : FIRMA DPF APP";
                    sRespuesta.DescripcionError = mensajeErrorFirma;
                    sRespuesta.CodigoError = "2";
                }
            }
            catch (Exception ex)
            {
                log.Info("ERROR FIRMA digital DPF SMART Exception: " + ex.Message);
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Error al firmar documento plazo fijo. " + ex.Message;
                sRespuesta.TipoError = mensajeErrorFirma;
            }
        }

        public void GenerarDocumentoQr(string sCodigoSocio, string sCodigoPlazo, string sNombreDispositivo, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            string sNombreDocumento = "";
            string sRuta = "";

            ImprimirDocumentoV2(sCodigoPlazo, out sNombreDocumento, out sRuta, out sRespuesta);
            if (sRespuesta.CodigoError == "0")
            {
                FirmarDocumentoQr(sCodigoPlazo, sCodigoSocio, sNombreDocumento, sRuta, sNombreDispositivo, out sDocumentoFirmado, out sRespuesta);
            }
        }

        private void FirmarDocumentoQr(string sNumeroPlazoFijo, string sCodigoSocio, string sNombreDocumento, string sRuta, string sDispositivo, out string sDocumentoFirmado, out clsRespuestasJSON sRespuesta)
        {
            sDocumentoFirmado = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };

            const string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el certificado de Plazo Fijo. 
                                            Por favor comunicarse a cualquier oficina de la institución.";

            try
            {
                string sPVError = "", sError;
                var datosFirma = clsUtilitariosFirma.ObtenerDatosFirma(sCodigoSocio, "2", out sPVError, out sError);
                if (!string.IsNullOrEmpty(sError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "";
                    return;
                }
                if (!string.IsNullOrEmpty(sPVError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sPVError;
                    sRespuesta.TipoError = "";
                    return;
                }

                var requestUploadSignDocument = new RequestSignDocumentQr();
                string sUrlApiFirmaQr;
                string jsonRequest = "";
                sError = "";

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsProcedimientosCommons commons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsCredenciales = commons.GetCredencialesProducto(ambienteFirmaQr, 8, out sError);

                log.Error("AMBIENTE DE FIRMA"+ ambienteFirmaQr);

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
                        id_documento = "2",
                        identificacion = datosFirma.NumeroCedula,
                        usuario = datosFirma.Usuario,
                        nombre_dispositivo = sDispositivo,
                        ip_dispositivo = "10.10.198.112",
                        validez_documento = "10.10.198.112",
                        documento_base64 = Convert.ToBase64String(System.IO.File.ReadAllBytes(sRuta)),
                        descripcion_documento = "CONTRATO DPF SMART"
                    };

                    sUrlApiFirmaQr = dsCredenciales.Tables[0].Rows[0]["URL"].ToString();
                    log.Error("AMBIENTE DE FIRMA URL" + sUrlApiFirmaQr);
                    jsonRequest = new JavaScriptSerializer().Serialize(requestUploadSignDocument);
                }
                catch (Exception e)
                {
                    log.Error(String.Format("Exception: Error al generar Request Firmar Documento DPF Smart con QR. |Error: {0}. |Socio: {1} \n", e.Message, sCodigoSocio));
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = @"Ha ocurrido un error al generar documento de contrato";
                    sRespuesta.TipoError = "ERROR GENERAR REQUEST FIRMA QR";
                    return;
                }

                clsCertificadoElectronico.uploadAndSignDocumentQr(sUrlApiFirmaQr, jsonRequest, out string sJsonResponse, out sPVError);

                if (sPVError.Length == 0)
                {
                    if (String.IsNullOrEmpty(sJsonResponse))
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = "No existe respuesta del servicio de firma por Código QR.";
                        sRespuesta.TipoError = "ERROR FIRMAR DOCUMENTO DPF";
                        return;
                    }

                    log.Info($"SOCIO: {sCodigoSocio}. |DESC: JSON respuesta firma código QR. |JSON_RESPONSE: {sJsonResponse}\n");

                    var entity = new JavaScriptSerializer().Deserialize<ResponseSignDocumentQr>(sJsonResponse);

                    if (!ClsUtilitariosFirmaQr.IsDocSignedQr(sUrlApiFirmaQr, entity, sNumeroPlazoFijo, "DPF", out sPVError))
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = "ERROR AL FIRMAR DOCUMENTO";
                        sRespuesta.TipoError = "ERROR AL FIRMAR DOCUMENTO";
                        return;
                    }

                    sDocumentoFirmado = entity.data.documento_base64;

                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    bool grabarDocs = smart.GrabarDocumentosFirmadosDPF(sNumeroPlazoFijo, sDocumentoFirmado, 1, out sPVError, out sError);

                    if (grabarDocs)
                    {
                        if (sPVError.Length != 0)
                        {
                            log.Info("ERROR AL GUARDAR DOCUMENTO FIRMAD sPVError: " + sPVError);
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                            sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                        }
                    }
                    else
                    {
                        log.Info("ERROR AL GUARDAR DOCUMENTO FIRMA sError: " + sError);
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                        sRespuesta.TipoError = "ERROR AL GUARDAR DOCUMENTO FIRMADO";
                    }
                }
                else
                {
                    log.Info("ERROR FIRMA digital DPF JSON: " + sUrlApiFirmaQr + " Data " + JsonConvert.SerializeObject(requestUploadSignDocument));
                    log.Info("ERROR FIRMA digital DPF: " + sPVError);
                    sRespuesta.TipoError = "ERROR : FIRMA DPF APP";
                    sRespuesta.DescripcionError = "ERROR : FIRMA DPF APP";
                    sRespuesta.CodigoError = "2";
                }
            }
            catch (Exception ex)
            {
                log.Info("ERROR FIRMA digital DPF SMART Exception: " + ex.Message);
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Error al firmar documento plazo fijo. " + ex.Message;
                sRespuesta.TipoError = mensajeErrorFirma;
            }
        }

        public void ImprimirDocumentoV2(string sCodigoPlazo, out string sNombreDocumento, out string sRuta, out clsRespuestasJSON sRespuesta)
        {
            sNombreDocumento = "";
            sRuta = "";
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
            clsDPFSmart smart;

            string sError;

            DataSet ds = null;

            if (sCodigoPlazo.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Para imprimir el certificado tiene que guardar la información...";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                return;
            }

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = smart.CargarCertificado("1", sCodigoPlazo, out sError);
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
                string fic = r.pathTemp + @"DPF_" + sCodigoPlazo + ".pdf";
                sNombreDocumento = "DPF_" + sCodigoPlazo + ".pdf";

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

                try
                {

                    PdfContentByte cb = writer.DirectContent;

                    Font letravalorPat = FontFactory.GetFont("Calibri Light", 7, Font.BOLD);
                    Font letraDet = FontFactory.GetFont("Calibri Light", 10, Font.BOLD);
                    Font letraDetFec = FontFactory.GetFont("Calibri Light", 8, Font.BOLD);
                    Font letraDetTasa = FontFactory.GetFont("Calibri Light", 6);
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

                    //---
                    //N° de DPF Smrt
                    ColumnText colndpf = new ColumnText(cb);
                    colndpf.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 760,
                        Width = 400,
                        Height = 20
                    });
                    colndpf.AddText(new Phrase("N°. " + Convert.ToDecimal(ds.Tables[0].Rows[0]["NUMERO_CERTIFICADO"].ToString()).ToString().PadLeft(7, '0'), letraDetBlanc));
                    colndpf.Go();
                    //---
                    // A favor de
                    Phrase ph1 = new Phrase(CultureInfo.InvariantCulture.TextInfo.ToTitleCase(ds.Tables[0].Rows[0]["NOMBRES"].ToString().ToLower()), letNombres);
                    Paragraph pp1 = new Paragraph(ph1);
                    ColumnText col1 = new ColumnText(cb);
                    var bounds = new BoundsColumnText
                    {
                        PosX = 100,
                        PosY = 675,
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
                        PosX = 270,
                        PosY = 610,
                        Width = 400,
                        Height = 20
                    });
                    col2.AddText(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["CAPITAL"].ToString()).ToString("#####0.00"), letraDetFec));
                    col2.Go();


                    // Fecha Deposito
                    ColumnText col3 = new ColumnText(cb);
                    col3.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 586,
                        Width = 420,
                        Height = 20
                    });
                    col3.AddText(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString()).ToString("dd") + " de " +
                                                             Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString()).ToString("MMMM") + " de " +
                                                             Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString()).ToString("yyyy"), letraDetFec));
                    col3.Go();


                    //---
                    //Tasa % Anual:
                    ColumnText col4 = new ColumnText(cb);
                    col4.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 565,
                        Width = 400,
                        Height = 20
                    });
                    col4.AddText(new Phrase(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString(), letraDetFec));
                    col4.Go();


                    //---
                    //Plazo en Días
                    ColumnText col5 = new ColumnText(cb);
                    col5.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 542,
                        Width = 400,
                        Height = 20
                    });
                    col5.AddText(new Phrase(ds.Tables[0].Rows[0]["DIASPLAZO"].ToString() + " días", letraDetFec));
                    col5.Go();

                    //---
                    //Fecha de Vencimiento
                    ColumnText col6 = new ColumnText(cb);
                    col6.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 518,
                        Width = 420,
                        Height = 20
                    });
                    col6.AddText(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString()).ToString("dd") + " de " +
                                            Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString()).ToString("MMMM") + " de " +
                                            Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString()).ToString("yyyy"), letraDetFec));
                    col6.Go();

                    //---
                    //Interés a Recibir
                    ColumnText col7 = new ColumnText(cb);
                    col7.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 495,
                        Width = 400,
                        Height = 20
                    });
                    col7.AddText(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["INTERES"].ToString()).ToString("#####0.00"), letraDetFec));
                    col7.Go();

                    //---
                    // Calcular total a recibir TOTAL - VALOR_CAPITALIZA
                    Decimal totalRecibir = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL"].ToString());

                    //Total a Recibir
                    ColumnText col8 = new ColumnText(cb);
                    col8.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 270,
                        PosY = 471,
                        Width = 400,
                        Height = 20
                    });
                    //col8.AddText(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL"].ToString()).ToString("#####0.00"), letraDetFec));
                    col8.AddText(new Phrase(totalRecibir.ToString("#####0.00"), letraDetFec));
                    col8.Go();

                    //Porcentaje a Capitalizacion   
                    ColumnText col9 = new ColumnText(cb);
                    col9.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 128,
                        PosY = 295,
                        Width = 400,
                        Height = 20
                    });
                    //col9.AddText(new Phrase((Convert.ToDecimal(ds.Tables[0].Rows[0]["TASA_CAPITALIZA"].ToString())/100).ToString("#####0.00%"), letraDetTasa));
                    //col9.Go();

                    //---
                    //Valor de capitalizacion
                    ColumnText col23 = new ColumnText(cb);
                    col23.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 537,
                        PosY = 295,
                        Width = 620,
                        Height = 20
                    });
                    //col23.AddText(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR_CAPITALIZA"].ToString()).ToString("$#####0.00"), letraDetTasa));
                    //col23.Go();

                    //-----CONTENIDO---
                    Font letraContenido = FontFactory.GetFont("Calibri Light", 9, Font.NORMAL);

                    //-----CONTENIDO FINAL---
                    Font letraContFinal = FontFactory.GetFont("Calibri Light", 6, Font.NORMAL);
                    Font letraContFinalConte = FontFactory.GetFont("Calibri Light", 6, Font.BOLD);


                    //-----CONTENIDO FINAL 2-- -
                    ColumnText col10 = new ColumnText(cb);
                    col10.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 93,
                        PosY = 195,
                        Width = 400,
                        Height = 20
                    });
                    col10.AddText(new Phrase("Cuenca, " + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString()).ToString("dd") + " de " +
                                            Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString()).ToString("MMMM") + " de " +
                                            Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CAPTACION"].ToString()).ToString("yyyy"), letraDetFec));
                    col10.Go();


                    //-----FIRMA-- -
                    /*Font letraFirma = FontFactory.GetFont("Calibri Light", 10, Font.BOLD);
                    ColumnText col11 = new ColumnText(cb);
                    col11.SetSimpleColumnExt(new BoundsColumnText
                    {
                        PosX = 67,
                        PosY = 86,
                        Width = 400,
                        Height = 20
                    });
                    col11.AddText(new Phrase("C.I " + ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString(), letraDetFec));
                    col11.Go();*/


                    WriteWaterMarkV2(Doc, r.pathTemp + @"\Images\FormatoDPF.png");

                    Doc.Close();
                    sRuta = fic;
                }
                catch (Exception ex)
                {
                    Doc.Close();
                    throw ex;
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
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de Imprimir el comprobante." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
                sRespuesta.TipoError = "ERROR DE SERVIDOR";
                return;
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

    }

    public class BoundsColumnText
    {
        public float PosX { get; set; }
        public float PosY { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
    }

    public static class ColumnTextExtensions
    {
        public static void SetSimpleColumnExt(this ColumnText col, BoundsColumnText bounds)
        {
            col.SetSimpleColumn(bounds.PosX, bounds.PosY, bounds.Width, bounds.Height);
        }
    }

}
