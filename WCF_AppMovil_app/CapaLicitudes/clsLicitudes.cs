using CapaDatos;
using CapaFirmaElectronica;
using iTextSharp.text;
using iTextSharp.text.pdf;
using log4net;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.IO;
using System.Web.Script.Serialization;

namespace CapaLicitudes
{
    public class clsLicitudes : clsConectar
    {
        ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsLicitudes(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public void VerificarLicitudesPendientes(string codigoSocio, out int numeroLicitudes, out bool forzar, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_VERIFICA_LICITUDES_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_NumeroLicitudes", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Forzar", OracleDbType.NVarchar2, 1);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 1000);
            paramter2.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            if (string.IsNullOrWhiteSpace(sError))
            {
                sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                numeroLicitudes = int.Parse(paramter3.Value.ToString().ToUpper().Equals("NULL") ? "0" : paramter3.Value.ToString());
                forzar = (paramter0.Value.ToString().ToUpper().Equals("NULL") ? "1" : paramter0.Value.ToString()) == "1";
            }
            else
            {
                sPVError = "";
                numeroLicitudes = 0;
                forzar = false;
            }
        }

        public void GuardaRechazoLicitud(string codigoSocio, string dispositivo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_GRABA_RECHAZO_LICITUDES_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_esRechazo", OracleDbType.NVarchar2, 2)).Value = "1";
            myCMD.Parameters.Add(new OracleParameter("pv_Dispositivo", OracleDbType.NVarchar2, 100)).Value = dispositivo;


            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 1000);
            paramter2.Direction = ParameterDirection.Output;

            GrabarActualizarEliminar(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
        }

        public DataSet ListarLicitudesPendientes(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_OBTIENE_LICITUDES_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ListarOrigenFondos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_CONSULTA_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDO", OracleDbType.Decimal)).Value = 2;

            myCMD.Parameters.Add("C_FONDOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListarDestinoFondos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_CONSULTA_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = 1;

            myCMD.Parameters.Add("C_FONDOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public string GrabarDatosLicitud(GuardarDatosLicitudRequest request, string codigoSucursal, string direccionbase, string sUrl,
            out string sMensajeError, out string sError)
        {
            string sDocumentoFirmado = "";
            sMensajeError = "";
            sError = "";
            bool r = false;



            try
            {
                cn.Open();
                OracleTransaction myTrans;
                OracleCommand myCMD = new OracleCommand();
                myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMIN_LICITUD.P_GRABA_LICITUD_APP_WEB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA", OracleDbType.Decimal)).Value = request.secuenciLicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SOCIO", OracleDbType.Decimal)).Value = request.codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_ORIGEN_FONDOS", OracleDbType.NVarchar2, 100)).Value = request.origenFondos;
                myCMD.Parameters.Add(new OracleParameter("Pv_UTLIZACION_FONDOS", OracleDbType.NVarchar2, 100)).Value = request.utilizacionFondos;
                myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDOS_DESTINO", OracleDbType.Decimal)).Value = request.codigoFondosDestino;
                myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDS_PROVE", OracleDbType.Decimal)).Value = request.codigoFondosProve;
                myCMD.Parameters.Add(new OracleParameter("Pv_ORIGEN_FONDOS_OTROS", OracleDbType.NVarchar2, 100)).Value = request.origenFondosOtro;
                myCMD.Parameters.Add(new OracleParameter("Pv_UTLIZACION_FONDOS_OTROS", OracleDbType.NVarchar2, 100)).Value = request.ultizacionFondosOtros;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = 1;

                OracleParameter paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramter3.Direction = ParameterDirection.Output;


                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                string sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                if (!r || !string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
                {
                    sMensajeError = sPVError;
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMIN_LICITUD.P_GRABA_LICITUD_ORIGEN";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA", OracleDbType.Decimal)).Value = request.secuenciLicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = -1;
                myCMD.Parameters.Add(new OracleParameter("Pv_VVplaca", OracleDbType.NVarchar2, 100)).Value = request.placa;
                myCMD.Parameters.Add(new OracleParameter("Pv_VVmarca", OracleDbType.NVarchar2, 100)).Value = request.marca;
                myCMD.Parameters.Add(new OracleParameter("Pv_VVmodelo", OracleDbType.NVarchar2, 100)).Value = request.modelo;
                myCMD.Parameters.Add(new OracleParameter("Pv_VVanio", OracleDbType.NVarchar2, 100)).Value = request.anio;
                myCMD.Parameters.Add(new OracleParameter("Pv_VItipo", OracleDbType.NVarchar2, 100)).Value = request.tipo;
                myCMD.Parameters.Add(new OracleParameter("Pv_VIdireccion", OracleDbType.NVarchar2, 100)).Value = request.direcccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_VIduenio", OracleDbType.NVarchar2, 100)).Value = request.duenio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Gremesadora", OracleDbType.NVarchar2, 100)).Value = request.remesadora;
                myCMD.Parameters.Add(new OracleParameter("Pv_Gpais_proc", OracleDbType.NVarchar2, 100)).Value = request.pais;
                myCMD.Parameters.Add(new OracleParameter("Pv_Gnombre_remi", OracleDbType.NVarchar2, 100)).Value = request.nombreRemi;
                myCMD.Parameters.Add(new OracleParameter("Pv_Llugar_trabajo", OracleDbType.NVarchar2, 100)).Value = request.lugarTrabajo;
                myCMD.Parameters.Add(new OracleParameter("Pv_Ltiempo_aho", OracleDbType.NVarchar2, 100)).Value = request.tiempoAho;
                myCMD.Parameters.Add(new OracleParameter("Pv_Lubicacion_aho", OracleDbType.NVarchar2, 100)).Value = request.ubicacionAho;
                myCMD.Parameters.Add(new OracleParameter("Pv_Hantecesor", OracleDbType.NVarchar2, 100)).Value = request.antecesor;
                myCMD.Parameters.Add(new OracleParameter("Pv_Potorgante", OracleDbType.NVarchar2, 100)).Value = request.otogante;
                myCMD.Parameters.Add(new OracleParameter("Pv_Ddeudor", OracleDbType.NVarchar2, 100)).Value = request.deudor;
                myCMD.Parameters.Add(new OracleParameter("Pv_COMPRADOR", OracleDbType.NVarchar2, 100)).Value = request.comprador;
                myCMD.Parameters.Add(new OracleParameter("Pv_PARENTESCO", OracleDbType.NVarchar2, 100)).Value = request.parentesco;

                // origen fondos otros
                myCMD.Parameters.Add(new OracleParameter("Pv_MOTIVO", OracleDbType.NVarchar2, 500)).Value = string.IsNullOrWhiteSpace(request.origenFondosOtro) ? request.motivo : request.origenFondosOtro;

                paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramter3.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                if (!r || !string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
                {
                    sMensajeError = sPVError;
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                var base64pdf = ImprimirLicitud(myTrans, request, codigoSucursal, direccionbase, out sError);

                if (base64pdf.Length == 0 || sError.Length > 0)
                {
                    sMensajeError = sError;
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                //firmar
                var datosFirma = clsUtilitariosFirma.ObtenerDatosFirma(request.codigoSocio.ToString(), "5", out sPVError, out sError);
                if (!string.IsNullOrEmpty(sPVError) || !string.IsNullOrEmpty(sError))
                {
                    sMensajeError = sPVError;
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                byte[] pdfBytes = Convert.FromBase64String(base64pdf);
                int pagina = ObtenerNumeroPaginas(pdfBytes);

                /*PosicionFirma posicionesFirma = new PosicionFirma
                {
                    Posx = "60",
                    Posy = "40",
                    NumPag = pagina.ToString(),
                    PosxEmp = "400",
                    PosyEmp = "40",
                    NumPagEmp = pagina.ToString(),
                    NomEtiqueta = "",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };*/

                sDocumentoFirmado = FirmarDocumentoQr(datosFirma, "LF_" + request.secuenciLicitud + ".pdf", base64pdf, sUrl, request.secuenciLicitud.ToString(), request.codigoSocio.ToString(), out sPVError, out sError);


                if (!string.IsNullOrWhiteSpace(sError))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }
                if (!string.IsNullOrWhiteSpace(sPVError))
                {
                    sMensajeError = sPVError;
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                GrabarDocumentoLicitud(myTrans, request.codigoSocio.ToString(), request.secuenciLicitud.ToString(), Convert.FromBase64String(sDocumentoFirmado), out sPVError, out sError);
                if (!string.IsNullOrWhiteSpace(sError))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }
                if (!string.IsNullOrWhiteSpace(sPVError))
                {
                    sMensajeError = sPVError;
                    myTrans.Rollback();
                    cn.Close();
                    return "";
                }

                myTrans.Commit();

                cn.Close();
                return sDocumentoFirmado;
            }
            catch (Exception ex)
            {
                sError = "Exception guardar documento LICITUDES: " + ex;
                cn.Close();
                return sDocumentoFirmado;
            }
        }

        private string ImprimirLicitud(OracleTransaction myTrans, GuardarDatosLicitudRequest licitud, string codigoSucursal, string directoriobase, out string error)
        {
            error = "";
            string sError = "";
            try
            {
                string sEfectivo = "", sCheque = "";

                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Juancar Barrera");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                Doc.SetMargins(15.0f, 15.0f, 10.0f, 30);
                //Doc.SetMargins(25,30,05,30);

                var memoryStream = new MemoryStream();
                PdfWriter writer = PdfWriter.GetInstance(Doc, memoryStream);
                try
                {
                    Doc.Open();
                    BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
                    //        Font times = new Font(bfTimes, 12, iTextSharp.text.Font.ITALIC, Color.RED);
                    //       Font times2 = new Font(bfTimes, 12, iTextSharp.text.Font.NORMAL, Color.BLACK);

                    OracleCommand myCMD = new OracleCommand("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + codigoSucursal, cn);
                    myCMD.Transaction = myTrans;
                    myCMD.CommandType = CommandType.Text;
                    DataSet d1 = ObtenerDataSet(myCMD, out sError);
                    string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

                    /////////////////////////// LICITUD COOPCREA  ///////////////////////////////

                    //---Valida tipo de persona
                    myCMD = new OracleCommand("select * from v_datos_socios where codigo_socio = " + licitud.codigoSocio, cn);
                    myCMD.Transaction = myTrans;
                    myCMD.CommandType = CommandType.Text;
                    DataSet dsTipoPersona = ObtenerDataSet(myCMD, out sError);
                    if (sError.Length != 0)
                    {
                        error = "ERROR TIPO PERSONA: " + sError;
                        return "";
                    }

                    /*string sProfesion = "Profesión", sDescripcionProfesion = "";

                if (dsTipoPersona.Tables[0].Rows[0]["sing_tipopersona"].ToString().Trim() == "1")
                    sDescripcionProfesion = ddlProfesionSocio2.SelectedItem.ToString();
                else
                    sProfesion = "";
                    //----
                */
                    myCMD = new OracleCommand("PK_TRANSACCIONES.P_DATOS_LICITUD_FONDOS", cn);
                    myCMD.Transaction = myTrans;
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = licitud.secuenciLicitud;

                    myCMD.Parameters.Add("C_LICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    DataSet dt = ObtenerDataSet(myCMD, out sError);

                    string representanteLegal = dt.Tables[0].Rows[0]["APODERADO_NOMBRE"].ToString();
                    string apoIdentificacion = dt.Tables[0].Rows[0]["APODERADO_IDENTIFICACION"].ToString();
                    string apoTipoId = "";

                    switch (dt.Tables[0].Rows[0]["APODERADO_TIPO_IDENTIFICACION"].ToString())
                    {
                        case "C":
                            apoTipoId = "CÉDULA";
                            break;
                        case "R":
                            apoTipoId = "RUC";
                            break;
                        case "P":
                            apoTipoId = "PASAPORTE";
                            break;
                        case "F":
                            apoTipoId = "REFUGIADO";
                            break;
                        case "N":
                            apoTipoId = "NÚMERO IDENTIFICACIÓN FISCAL";
                            break;
                    }

                    myCMD = new OracleCommand("select descripcion from VIMACOOP.sifv_actividades_economicas where trim(codigo) = :codigoSubActi and rownum=1", cn);
                    myCMD.Transaction = myTrans;
                    myCMD.CommandType = CommandType.Text;
                    myCMD.Parameters.Add(new OracleParameter("codigoSubActi", OracleDbType.NVarchar2, 30)).Value = dt.Tables[0].Rows[0]["CODIGO_OCUPACION_PRINCIPAL"].ToString();

                    string actividadEconomica = "";

                    DataSet dataSetActividadEconomica = ObtenerDataSet(myCMD, out sError);
                    if (string.IsNullOrWhiteSpace(sError) && dataSetActividadEconomica.Tables[0].Rows.Count > 0)
                    {
                        actividadEconomica = dataSetActividadEconomica.Tables[0].Rows[0]["descripcion"].ToString();
                    }

                    iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                    Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 18, Font.BOLDITALIC, BaseColor.BLUE);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLDITALIC, BaseColor.BLUE);
                    Font letragrande = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD, BaseColor.BLACK);
                    Font letramediana = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

                    Font letraEtiquetas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLUE);
                    Font letraTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font letraSubtitulos = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL, BaseColor.WHITE);
                    Font letraEtiTransa = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLUE);
                    Font letraEtiTransa1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font letraEtiTranDet = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLUE);

                    /*if (chkCheque.Checked == true)
                        sCheque = "X";
                    else
                        sCheque = "";

                    if (chkEfectivo.Checked == true)
                        sEfectivo = "X";
                    else
                        sEfectivo = "";
                    */
                    try
                    {
                        PdfPTable tcab = new PdfPTable(2);
                        tcab.WidthPercentage = 100;
                        tcab.TotalWidth = page.Width - 90;
                        tcab.HorizontalAlignment = 0;
                        float[] widthsCab = new float[] { .2f, .2f };
                        tcab.SetWidths(widthsCab);

                        PdfPTable tTit1 = new PdfPTable(1);
                        tTit1.WidthPercentage = 100;
                        tTit1.TotalWidth = page.Width - 90;
                        tTit1.HorizontalAlignment = 0;
                        float[] widthsTit1 = new float[] { .3f, };
                        tTit1.SetWidths(widthsTit1);

                        PdfPCell celdT1 = new PdfPCell(new Phrase("FORMULARIO", LetTitulo));
                        celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdT1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tTit1.AddCell(celdT1);

                        PdfPCell celdT2 = new PdfPCell(new Phrase("DE DECLARACIÓN DE LICITUD DE FONDOS POR TRANSACCIONES IGUALES O MAYORES A $ 5.000 USD", letravalor));
                        celdT2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdT2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tTit1.AddCell(celdT2);

                        PdfPCell celda1 = new PdfPCell((tTit1));
                        celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celda1.Rowspan = 2;
                        tcab.AddCell(celda1);

                        //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET_RES\financiero\imagenes\CreaLogo.png");
                        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(directoriobase + @"\imagenes\CreaLogo.png");
                        imagen.BorderWidth = 0;
                        imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                        float percentage = 0.0f;
                        percentage = 100 / imagen.Width;
                        imagen.ScalePercent(percentage * 100);
                        imagen.ScaleAbsolute(120, 30);

                        PdfPCell celdaImg = new PdfPCell((imagen));
                        celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;

                        tcab.AddCell(celdaImg);

                        PdfPCell celdaSecuencia = new PdfPCell(new Phrase("Nro. Licitud: " + licitud.secuenciLicitud, letraEtiquetas));
                        celdaSecuencia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdaSecuencia.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        celdaSecuencia.Padding = 2f;

                        tcab.AddCell(celdaSecuencia);

                        Doc.Add(tcab);
                    }
                    catch (Exception ex)
                    {
                        error = "Exception : TITULOS <br>" + ex;
                        return "";
                    }

                    //Chunk Espacio1 = new Chunk("\n");
                    //Paragraph pEspacio1 = new Paragraph();
                    //pEspacio1.Alignment = Element.ALIGN_CENTER;
                    //pEspacio1.Add(Espacio1);
                    //Doc.Add(pEspacio1);

                    try
                    {
                        PdfPTable tcabFecVal = new PdfPTable(4);
                        tcabFecVal.WidthPercentage = 100;
                        tcabFecVal.TotalWidth = page.Width - 90;
                        tcabFecVal.HorizontalAlignment = 0;
                        float[] widthsCabFecVal = new float[] { .1f, .2f, .1f, .1f };
                        tcabFecVal.SetWidths(widthsCabFecVal);

                        PdfPCell celdFV1a = new PdfPCell(new Phrase("Agencia Apertura  : ", letraEtiquetas));
                        celdFV1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1a);

                        PdfPCell celdFV1b = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["desc_sucursal_socio"].ToString().ToUpper(), letraTexto));
                        celdFV1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1b.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1b);

                        PdfPCell celdFV1c = new PdfPCell(new Phrase("Fecha transacción:  ", letraEtiquetas));
                        celdFV1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1c.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1c);

                        PdfPCell celdFV1d = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[0]["MOVI_FECHA_SISTEMA"].ToString()).ToString("dd/MM/yyyy hh:mm:ss"), letraTexto));
                        celdFV1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1d.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1d);

                        PdfPCell celdFV1e = new PdfPCell(new Phrase("Agencia transacción  : ", letraEtiquetas));
                        celdFV1e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1e.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1e);

                        PdfPCell celdFV1f = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["desc_sucursal_rea"].ToString().ToUpper(), letraTexto));
                        celdFV1f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1f.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1f);

                        PdfPCell celdFV1g = new PdfPCell(new Phrase("Fecha impresión:  ", letraEtiquetas));//
                        celdFV1g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1g.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1g);

                        PdfPCell celdFV1h = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[0]["MOVI_FECHA_IMPRESION"].ToString()).ToString("dd/MM/yyyy hh:mm:ss"), letraTexto));//
                        celdFV1h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdFV1h.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabFecVal.AddCell(celdFV1h);

                        //PdfPCell celdFV3 = new PdfPCell(new Phrase("Valor total de la transacción:", letraEtiquetas));
                        //celdFV3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdFV3.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tcabFecVal.AddCell(celdFV3);

                        //PdfPCell celdFV4 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Rows[0]["monto"].ToString()).ToString("###,###.00") + "\n\n", letragrande));
                        //celdFV4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdFV4.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tcabFecVal.AddCell(celdFV4);

                        Doc.Add(tcabFecVal);
                    }
                    catch (Exception ex)
                    {
                        error = "Exception : DETALLE (FECHA Y VALOR TOTAL TRANSACCIÓN) <br>" + ex;
                        return "";
                    }


                    //Chunk Espacio2 = new Chunk("\n");
                    //Paragraph pEspacio2 = new Paragraph();
                    //pEspacio2.Alignment = Element.ALIGN_CENTER;
                    //pEspacio2.Add(Espacio2);
                    //Doc.Add(pEspacio2);

                    //**********************************************************************************
                    //****************************INICIO DATOS DE TITULAR*******************************
                    try
                    {
                        PdfPTable tDatTit = new PdfPTable(6);
                        tDatTit.WidthPercentage = 100;
                        tDatTit.HorizontalAlignment = 0;
                        float[] widthsDatTit = new float[] { .04f, .05f, .03f, .04f, .03f, .02f };
                        tDatTit.SetWidths(widthsDatTit);

                        //*************************SUBTITULO*****************************
                        PdfPCell celdDatTit1 = new PdfPCell(new Phrase("1. Identificación del titular/Beneficiario de la Transacción", letraSubtitulos));
                        celdDatTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        celdDatTit1.Colspan = 6;
                        celdDatTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit1);
                        //*************************FIN SUBTITULO*****************************


                        PdfPCell celdDatTit2 = new PdfPCell(new Phrase("Nombres/ Razón Social:", letraEtiquetas));
                        celdDatTit2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit2);

                        PdfPCell celdDatTit3 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["nombre"].ToString(), letraTexto));
                        celdDatTit3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit3.Colspan = 5;
                        celdDatTit3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit3);

                        PdfPCell celdDatTit6 = new PdfPCell(new Phrase("Tipo ID :", letraEtiquetas));
                        celdDatTit6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit6.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit6);

                        ///// TIPO DE IDENTIFICACION /////
                        string sTipoIdentificacion = "";
                        if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().ToUpper().Equals("C"))
                        {
                            sTipoIdentificacion = "CÉDULA";
                        }
                        if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().Equals("P"))
                        {
                            sTipoIdentificacion = "PASAPORTE";
                        }
                        if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().Equals("R"))
                        {
                            sTipoIdentificacion = "RUC";
                        }
                        if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().Equals("F"))
                        {
                            sTipoIdentificacion = "REFUGIADO";
                        }

                        PdfPCell celdDatTit7 = new PdfPCell(new Phrase(sTipoIdentificacion, letraTexto));
                        celdDatTit7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit7.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdDatTit7.Colspan = 2;
                        tDatTit.AddCell(celdDatTit7);

                        PdfPCell celdDatTit4 = new PdfPCell(new Phrase("Nro. Identificación", letraEtiquetas));
                        celdDatTit4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit4.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit4);

                        PdfPCell celdDatTit5 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["cedula"].ToString(), letraTexto));
                        celdDatTit5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit5.Colspan = 2;
                        celdDatTit5.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit5);

                        if (representanteLegal.Length > 3)
                        {
                            PdfPCell celdDatTit2A = new PdfPCell(new Phrase("Nombre Representante Legal/Apoderado:", letraEtiquetas));
                            celdDatTit2A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTit2A.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDatTit.AddCell(celdDatTit2A);

                            PdfPCell celdDatTit3A = new PdfPCell(new Phrase(representanteLegal, letraTexto));
                            celdDatTit3A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTit3A.Colspan = 5;
                            celdDatTit3A.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDatTit.AddCell(celdDatTit3A);

                            PdfPCell celdDatTit6A = new PdfPCell(new Phrase("Tipo ID :", letraEtiquetas));
                            celdDatTit6A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTit6A.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDatTit.AddCell(celdDatTit6A);

                            PdfPCell celdDatTit7A = new PdfPCell(new Phrase(apoTipoId, letraTexto));
                            celdDatTit7A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTit7A.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDatTit7A.Colspan = 2;
                            tDatTit.AddCell(celdDatTit7A);

                            PdfPCell celdDatTit4A = new PdfPCell(new Phrase("Nro. Identificación", letraEtiquetas));
                            celdDatTit4A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTit4A.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDatTit.AddCell(celdDatTit4A);

                            PdfPCell celdDatTit5A = new PdfPCell(new Phrase(apoIdentificacion, letraTexto));
                            celdDatTit5A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTit5A.Colspan = 2;
                            celdDatTit5A.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDatTit.AddCell(celdDatTit5A);
                        }

                        //****************************************************************

                        //PdfPCell celdDatTit6 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                        //celdDatTit6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit6.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit6);

                        //PdfPCell celdDatTit7 = new PdfPCell(new Phrase(txtDireccion.Text, letraTexto));
                        //celdDatTit7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit7.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdDatTit7.Colspan = 1;
                        //tDatTit.AddCell(celdDatTit7);

                        //PdfPCell celdDatTit8 = new PdfPCell(new Phrase("Ciudad:", letraEtiquetas));
                        //celdDatTit8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit8.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit8);

                        //PdfPCell celdDatTit9 = new PdfPCell(new Phrase(txtCiudad.Text, letraTexto));
                        //celdDatTit9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit9.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit9);

                        //PdfPCell celdDatTit10 = new PdfPCell(new Phrase("Teléfonos:", letraEtiquetas));
                        //celdDatTit10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit10.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit10);

                        //PdfPCell celdDatTit11 = new PdfPCell(new Phrase(txtTelefono.Text, letraTexto));
                        //celdDatTit11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit11.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit11);

                        //****************************************************************

                        PdfPCell celdDatTit12 = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                        celdDatTit12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit12.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit12);

                        PdfPCell celdDatTit13 = new PdfPCell(new Phrase(actividadEconomica, letraTexto));
                        celdDatTit13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTit13.Colspan = 5;
                        celdDatTit13.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTit.AddCell(celdDatTit13);

                        //PdfPCell celdDatTit14 = new PdfPCell(new Phrase(sProfesion, letraEtiquetas));
                        //celdDatTit14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit14.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit14);

                        //PdfPCell celdDatTit15 = new PdfPCell(new Phrase(sDescripcionProfesion, letraTexto));
                        //celdDatTit15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit15.Colspan = 2;
                        //celdDatTit15.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit15);

                        //**************************************************

                        //PdfPCell celdDatTit16 = new PdfPCell(new Phrase("Nombre de la Empresa o Lugar de Trabajo:", letraEtiquetas));
                        //celdDatTit16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit16.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit16);

                        //PdfPCell celdDatTit17 = new PdfPCell(new Phrase(txtLugTrabajo.Text, letraTexto));
                        //celdDatTit17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit17.Colspan = 2;
                        //celdDatTit17.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit17);

                        //PdfPCell celdDatTit18 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                        //celdDatTit18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit18.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit18);

                        //PdfPCell celdDatTit19 = new PdfPCell(new Phrase(txtDireccTrabajo.Text, letraTexto));
                        //celdDatTit19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdDatTit19.Colspan = 2;
                        //celdDatTit19.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTit.AddCell(celdDatTit19);

                        //******************************************************

                        Doc.Add(tDatTit);
                    }
                    catch (Exception ex)
                    {
                        error = "Exception : DATOS DEL TITULAR <br>" + ex;
                        return "";
                    }

                    //****************************FIN DATOS DE TITULAR*******************************
                    //**********************************************************************************

                    Chunk Espacio3 = new Chunk("\n");
                    Paragraph pEspacio3 = new Paragraph();
                    pEspacio3.Alignment = Element.ALIGN_CENTER;
                    pEspacio3.Add(Espacio3);
                    Doc.Add(pEspacio3);

                    //*************************************************************************************
                    //****************************DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN***********
                    try
                    {
                        PdfPTable tDatPerReaTransa = new PdfPTable(6);
                        tDatPerReaTransa.WidthPercentage = 100;
                        tDatPerReaTransa.HorizontalAlignment = 0;
                        float[] widthsPerReaTransa = new float[] { .04f, .05f, .03f, .04f, .03f, .02f };
                        tDatPerReaTransa.SetWidths(widthsPerReaTransa);

                        //*************************SUBTITULO*****************************
                        PdfPCell celdPerReTransa = new PdfPCell(new Phrase("2. Identidad de la persona que realiza la Transacción", letraSubtitulos));
                        celdPerReTransa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        celdPerReTransa.Colspan = 6;
                        celdPerReTransa.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatPerReaTransa.AddCell(celdPerReTransa);
                        //*************************FIN SUBTITULO*****************************


                        //**********************************************************************
                        PdfPCell celdPerReTransa1 = new PdfPCell(new Phrase("Nombre:", letraEtiquetas));
                        celdPerReTransa1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatPerReaTransa.AddCell(celdPerReTransa1);

                        PdfPCell celdPerReTransa2 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["nombre_realtransac"].ToString(), letraTexto));
                        celdPerReTransa2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa2.Colspan = 5;
                        celdPerReTransa2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatPerReaTransa.AddCell(celdPerReTransa2);

                        PdfPCell celdPerReTransa5 = new PdfPCell(new Phrase("Tipo ID :", letraEtiquetas));
                        celdPerReTransa5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatPerReaTransa.AddCell(celdPerReTransa5);

                        string sTipoIdentificacion_realiza = "";
                        if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("C"))
                        {
                            sTipoIdentificacion_realiza = "CÉDULA";
                        }
                        if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("P"))
                        {
                            sTipoIdentificacion_realiza = "PASAPORTE";
                        }
                        if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("R"))
                        {
                            sTipoIdentificacion_realiza = "RUC";
                        }
                        if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("F"))
                        {
                            sTipoIdentificacion_realiza = "REFUGIADO";
                        }

                        PdfPCell celdPerReTransa6 = new PdfPCell(new Phrase(sTipoIdentificacion_realiza, letraTexto));
                        celdPerReTransa6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa6.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdPerReTransa6.Colspan = 2;
                        tDatPerReaTransa.AddCell(celdPerReTransa6);

                        PdfPCell celdPerReTransa3 = new PdfPCell(new Phrase("Nro. Identificación", letraEtiquetas));
                        celdPerReTransa3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatPerReaTransa.AddCell(celdPerReTransa3);

                        PdfPCell celdPerReTransa4 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["ci_ruc_realtransac"].ToString(), letraTexto));
                        celdPerReTransa4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdPerReTransa4.Colspan = 2;
                        celdPerReTransa4.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatPerReaTransa.AddCell(celdPerReTransa4);

                        //**********************************************************

                        //PdfPCell celdPerReTransa5 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                        //celdPerReTransa5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa5);

                        //PdfPCell celdPerReTransa6 = new PdfPCell(new Phrase(txtDirecReaTrans.Text, letraTexto));
                        //celdPerReTransa6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa6.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa6);

                        //PdfPCell celdPerReTransa7 = new PdfPCell(new Phrase("Ciudad:", letraEtiquetas));
                        //celdPerReTransa7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa7.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa7);

                        //PdfPCell celdPerReTransa8 = new PdfPCell(new Phrase(txtCiudadReaTrans.Text, letraTexto));
                        //celdPerReTransa8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa8.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa8);

                        //PdfPCell celdPerReTransa9 = new PdfPCell(new Phrase("Teléfonos:", letraEtiquetas));
                        //celdPerReTransa9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa9.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa9);

                        //PdfPCell celdPerReTransa10 = new PdfPCell(new Phrase(txtTelfReaTrans.Text, letraTexto));
                        //celdPerReTransa10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa10.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa10);

                        //****************************************************************

                        //PdfPCell celdPerReTransa11 = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                        //celdPerReTransa11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa11.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa11);

                        //PdfPCell celdPerReTransa12 = new PdfPCell(new Phrase(txtDescSectorReaTrans.Text, letraTexto));
                        //celdPerReTransa12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa12.Colspan = 2;
                        //celdPerReTransa12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa12);

                        //PdfPCell celdPerReTransa13 = new PdfPCell(new Phrase("Profesión", letraEtiquetas));
                        //celdPerReTransa13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa13);

                        //PdfPCell celdPerReTransa14 = new PdfPCell(new Phrase(ddlProfesionSocio3.SelectedItem.ToString(), letraTexto));
                        //celdPerReTransa14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa14.Colspan = 2;
                        //celdPerReTransa14.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa14);

                        //**************************************************

                        //PdfPCell celdPerReTransa15 = new PdfPCell(new Phrase("Nombre de la Empresa o Lugar de Trabajo:", letraEtiquetas));
                        //celdPerReTransa15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa15.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa15);

                        //PdfPCell celdPerReTransa16 = new PdfPCell(new Phrase(txtNombEmpReaTransa.Text, letraTexto));
                        //celdPerReTransa16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa16.Colspan = 2;
                        //celdPerReTransa16.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa16);

                        //PdfPCell celdPerReTransa17 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                        //celdPerReTransa17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa17.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa17);

                        //PdfPCell celdPerReTransa18 = new PdfPCell(new Phrase(txtDirecTrabReaTrans.Text, letraTexto));
                        //celdPerReTransa18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdPerReTransa18.Colspan = 2;
                        //celdPerReTransa18.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatPerReaTransa.AddCell(celdPerReTransa18);

                        //******************************************************

                        Doc.Add(tDatPerReaTransa);
                    }
                    catch (Exception ex)
                    {
                        error = "Exception : DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN <br>" + ex;
                        return "";
                    }

                    //****************************FIN DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN***********
                    //*************************************************************************************

                    Chunk Espacio4 = new Chunk("\n");
                    Paragraph pEspacio4 = new Paragraph();
                    pEspacio4.Alignment = Element.ALIGN_CENTER;
                    pEspacio4.Add(Espacio4);
                    Doc.Add(pEspacio4);

                    //*************************************************************************************
                    //****************************INICIO IDENTIFICACION DE LA TRANSACCION***********
                    try
                    {

                        /* if (lblCodTransa.Text == "T")
                         {
                             lblDesTransa.Text = "TRANSFERENCIA";
                         }
                         else
                         {
                             lblDesTransa.Text = " ";
                         }
                        */
                        PdfPTable tDatTransa = new PdfPTable(4);
                        tDatTransa.WidthPercentage = 100;
                        tDatTransa.HorizontalAlignment = 0;
                        float[] widthsDatTransa = new float[] { .1f, .06f, .06f, .1f, };
                        tDatTransa.SetWidths(widthsDatTransa);

                        //*******************TABLA INTERNA*********************
                        //PdfPTable tDatTransaInt = new PdfPTable(4);
                        //tDatTransaInt.WidthPercentage = 100;
                        //tDatTransaInt.HorizontalAlignment = 0;
                        //float[] widthsDatTransaInt = new float[] { .03f, .03f, .04f, .05f, };
                        //tDatTransaInt.SetWidths(widthsDatTransaInt);
                        //**********************************************************

                        //*************************SUBTITULO*****************************
                        PdfPCell celdDatTransa = new PdfPCell(new Phrase("3. Identificación de la Transacción", letraSubtitulos));
                        celdDatTransa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        celdDatTransa.Colspan = 4;
                        celdDatTransa.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa);
                        //*************************FIN SUBTITULO*****************************

                        //***********************************************************************

                        PdfPCell celdDatTransa1 = new PdfPCell(new Phrase("Descripción de la transacción ", letraEtiquetas));
                        celdDatTransa1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa1);

                        PdfPCell celdDatTransa2 = new PdfPCell(new Phrase("Monto de la transacción", letraEtiTransa));
                        celdDatTransa2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa2.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa2);

                        PdfPCell celdDatTransa3 = new PdfPCell(new Phrase("Monto Acum. Licitud", letraEtiTransa));
                        celdDatTransa3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa3.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa3);

                        PdfPCell celdDatTransa4 = new PdfPCell(new Phrase("Nro. cuenta/ transacción", letraEtiTransa));
                        celdDatTransa4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa4.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa4);

                        //***********************************************************************

                        //********************INICIO DATOS DE LA TABLA INTERNA DE TRANSACCION******************
                        //******TITULO***
                        //PdfPCell celdDatTransaInt1 = new PdfPCell(new Phrase("Tipo de Transacción", letraEtiTransa));
                        //celdDatTransaInt1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt1.Colspan = 4;
                        //celdDatTransaInt1.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt1);
                        ////******FIN TITULO***

                        ////****SUBTITULOS***
                        //PdfPCell celdDatTransaInt2 = new PdfPCell(new Phrase("Depósito", letraEtiTransa));
                        //celdDatTransaInt2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt2.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt2);

                        //PdfPCell celdDatTransaInt3 = new PdfPCell(new Phrase(" " + lblConcepto.Text, letraEtiTransa1));
                        //celdDatTransaInt3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt3.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt3);

                        //PdfPCell celdDatTransaInt4 = new PdfPCell(new Phrase("Plazo Fijo", letraEtiTransa));
                        //celdDatTransaInt4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt4.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt4);

                        //PdfPCell celdDatTransaInt5 = new PdfPCell(new Phrase("Transferencia", letraEtiTransa));
                        //celdDatTransaInt5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt5.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt5);
                        //****FIN SUBTITULOS***

                        //******INCIO INFORMACION***
                        //PdfPCell celdDatTransaInt6 = new PdfPCell(new Phrase("Efectivo:", letraEtiTranDet));
                        //celdDatTransaInt6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt6.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt6);

                        //PdfPCell celdDatTransaInt7 = new PdfPCell(new Phrase(sEfectivo, letraEtiTransa1));
                        //celdDatTransaInt7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt7.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt7);

                        //PdfPCell celdDatTransaInt8 = new PdfPCell(new Phrase("", letraEtiTransa));
                        //celdDatTransaInt8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt8.Rowspan = 2;
                        //celdDatTransaInt8.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt8);

                        //PdfPCell celdDatTransaInt9 = new PdfPCell(new Phrase("\n" + lblDesTransa.Text, letraTexto));
                        //celdDatTransaInt9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt9.Rowspan = 2;
                        //celdDatTransaInt9.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt9);

                        ////**************************************
                        //PdfPCell celdDatTransaInt10 = new PdfPCell(new Phrase("Cheque:", letraEtiTranDet));
                        //celdDatTransaInt10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt10.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt10);

                        //PdfPCell celdDatTransaInt11 = new PdfPCell(new Phrase(sCheque, letraEtiTransa1));
                        //celdDatTransaInt11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt11.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt11);

                        //PdfPCell celdDatTransaInt12 = new PdfPCell(new Phrase("", letraEtiTransa));
                        //celdDatTransaInt12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt12.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt12);

                        //PdfPCell celdDatTransaInt13 = new PdfPCell(new Phrase("", letraEtiTransa));
                        //celdDatTransaInt13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransaInt13.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatTransaInt.AddCell(celdDatTransaInt13);
                        ////******FIN INFORMACION***

                        ////********************FIN INICIO DATOS DE LA TABLA INTERNA DE TRANSACCION******************


                        ////*******CELDA EN LA QUE SE INGRESA LA TABLA INTERNA*******
                        //PdfPCell celdDatTransa5 = new PdfPCell((tDatTransaInt));
                        //celdDatTransa5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        //celdDatTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatTransa.AddCell(celdDatTransa5);
                        //******************************************



                        PdfPCell celdDatTransa5 = new PdfPCell(new Phrase(" \n" + dt.Tables[0].Rows[0]["descripcion_Transaccion"].ToString(), letramediana));
                        celdDatTransa5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdDatTransa5.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa5);

                        PdfPCell celdDatTransa7 = new PdfPCell(new Phrase(" \n" + Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_transaccion"].ToString()).ToString("###,###.00"), letragrande));
                        celdDatTransa7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdDatTransa7.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa7);

                        PdfPCell celdDatTransa6 = new PdfPCell(new Phrase(" \n" + Convert.ToDecimal(dt.Tables[0].Rows[0]["monto"].ToString()).ToString("###,###.00"), letragrande));
                        celdDatTransa6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdDatTransa6.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa6);

                        PdfPCell celdDatTransa8 = new PdfPCell(new Phrase(" \n" + dt.Tables[0].Rows[0]["numero_Transaccion"].ToString(), letramediana));
                        celdDatTransa8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdDatTransa8.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatTransa.AddCell(celdDatTransa8);

                        //****************************************************************

                        PdfPCell celdDatTransa9 = new PdfPCell(new Phrase("\n" + "Los fondos de la presente transacción provienen de: ", letraEtiquetas));
                        celdDatTransa9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa9.UseVariableBorders = true;
                        celdDatTransa9.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                        celdDatTransa9.Colspan = 2;
                        celdDatTransa9.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa9);

                        string sOrigenfondos = "";
                        //if (ddlOrigenFondos.SelectedValue == "21")
                        //{
                        //    sOrigenfondos = "Otros." + txtOrigenOtros.Text;
                        //}
                        //else
                        //{
                        //    sOrigenfondos = ddlOrigenFondos.SelectedItem.ToString();
                        //}



                        PdfPCell celdDatTransa10 = new PdfPCell(new Phrase("\n" + "     " + licitud.origenFondos, letraTexto));
                        celdDatTransa10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa10.UseVariableBorders = true;
                        celdDatTransa10.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                        celdDatTransa10.Colspan = 2;
                        celdDatTransa10.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa10);

                        PdfPTable tDetOrigen = new PdfPTable(4);
                        tDetOrigen.WidthPercentage = 100;
                        tDetOrigen.HorizontalAlignment = 0;
                        float[] widthsDetOrigen = new float[] { .05f, .1f, .05f, .1f };
                        tDetOrigen.SetWidths(widthsDetOrigen);


                        if (licitud.codigoFondosProve == 22) //Venta de vehiculos
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Placa: ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.placa, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("Marca: ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.marca, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet4);



                            PdfPCell celdDet5 = new PdfPCell(new Phrase("Modelo: ", letraTexto));
                            celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet5);

                            PdfPCell celdDet6 = new PdfPCell(new Phrase(licitud.modelo, letraTexto));
                            celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet6);

                            PdfPCell celdDet7 = new PdfPCell(new Phrase("Año: ", letraTexto));
                            celdDet7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet7.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet7);

                            PdfPCell celdDet8 = new PdfPCell(new Phrase(licitud.anio, letraTexto));
                            celdDet8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet8.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet8);


                            PdfPCell celdDet9 = new PdfPCell(new Phrase("Comprador: ", letraTexto));
                            celdDet9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet9.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet9);

                            PdfPCell celdDet10 = new PdfPCell(new Phrase(licitud.comprador, letraTexto));
                            celdDet10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet10.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet10.Colspan = 3;
                            tDetOrigen.AddCell(celdDet10);
                        }

                        if (licitud.codigoFondosProve == 23) //Venta de Inmuebles
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Tpo: ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.tipo, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("Direcciòn: ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.direcccion, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet4);



                            PdfPCell celdDet5 = new PdfPCell(new Phrase("Dueño: ", letraTexto));
                            celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet5);

                            PdfPCell celdDet6 = new PdfPCell(new Phrase(licitud.duenio, letraTexto));
                            celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet6);

                            PdfPCell celdDet7 = new PdfPCell(new Phrase("Comprador: ", letraTexto));
                            celdDet7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet7.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet7);

                            PdfPCell celdDet8 = new PdfPCell(new Phrase(licitud.comprador, letraTexto));
                            celdDet8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet8.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet8);

                        }

                        if (licitud.codigoFondosProve == 24) //GIRO REMESA
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Remesadora : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.remesadora, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("País de procedencia : ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.pais, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet4);



                            PdfPCell celdDet5 = new PdfPCell(new Phrase("Nombre del remitente : ", letraEtiquetas));
                            celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet5);

                            PdfPCell celdDet6 = new PdfPCell(new Phrase(licitud.nombreRemi, letraEtiquetas));
                            celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet6);

                            PdfPCell celdDet7 = new PdfPCell(new Phrase("Parentesco/ relación : ", letraEtiquetas));
                            celdDet7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet7.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet7);

                            PdfPCell celdDet8 = new PdfPCell(new Phrase(licitud.parentesco, letraEtiquetas));
                            celdDet8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet8.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet8);



                            PdfPCell celdDet9 = new PdfPCell(new Phrase("Motivo : ", letraEtiquetas));
                            celdDet9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet9.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet9);

                            PdfPCell celdDet10 = new PdfPCell(new Phrase(licitud.motivo, letraEtiquetas));
                            celdDet10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet10.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet10.Colspan = 3;
                            tDetOrigen.AddCell(celdDet10);

                        }

                        if (licitud.codigoFondosProve == 25) //LIQUIDACION, JUBILACION, AHORROS DEL TRABAJO

                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Lugar de trabajo : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.lugarTrabajo, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("Tiempo de ahorro : ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.tiempoAho + "" + licitud.tiempoAho, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet4);


                            PdfPCell celdDet5 = new PdfPCell(new Phrase("Dónde tenía los ahorros : ", letraTexto));
                            celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet5);

                            PdfPCell celdDet6 = new PdfPCell(new Phrase(licitud.ubicacionAho, letraTexto));
                            celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet6.Colspan = 3;
                            tDetOrigen.AddCell(celdDet6);

                        }

                        if (licitud.codigoFondosProve == 26) //HERENCIA

                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del antecesor  : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.antecesor, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("Parentesco/relación : ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.parentesco, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet4);

                        }

                        if (licitud.codigoFondosProve == 27) //PREMIOS, DONACIONES 
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del otorgante : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.otogante, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet2.Colspan = 3;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("Motivo : ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.motivo, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet4.Colspan = 3;
                            tDetOrigen.AddCell(celdDet4);

                        }

                        if (licitud.codigoFondosProve == 28) //DEUDAS 
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del deudor : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.deudor, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet2);

                            PdfPCell celdDet3 = new PdfPCell(new Phrase("Parentesco/relación : ", letraTexto));
                            celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet3);

                            PdfPCell celdDet4 = new PdfPCell(new Phrase(licitud.parentesco, letraTexto));
                            celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet4);

                            PdfPCell celdDet5 = new PdfPCell(new Phrase("Motivo: ", letraTexto));
                            celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet5);

                            PdfPCell celdDet6 = new PdfPCell(new Phrase(licitud.motivo, letraTexto));
                            celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet6.Colspan = 4;
                            tDetOrigen.AddCell(celdDet6);

                        }

                        if (licitud.codigoFondosProve == 29) //OTROS 
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Especificar a detalle : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.origenFondosOtro, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet2.Colspan = 3;
                            tDetOrigen.AddCell(celdDet2);

                        }

                        if (licitud.codigoFondosProve == 30) //CREDITO
                        {
                            PdfPCell celdDet1 = new PdfPCell(new Phrase("Especificar a detalle : ", letraTexto));
                            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetOrigen.AddCell(celdDet1);

                            PdfPCell celdDet2 = new PdfPCell(new Phrase(licitud.origenFondosOtro, letraTexto));
                            celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdDet2.Colspan = 3;
                            tDetOrigen.AddCell(celdDet2);
                        }


                        PdfPCell celdDatTransa12 = new PdfPCell(tDetOrigen);
                        celdDatTransa12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa12.Colspan = 4;
                        celdDatTransa12.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa12);

                        //****************************************

                        PdfPCell celdDatTransa13 = new PdfPCell(new Phrase("\n" + "Los fondos de la presente seran utilizados en: ", letraEtiquetas));
                        celdDatTransa13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa13.Colspan = 2;
                        celdDatTransa13.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa13);

                        //observacion del tipo de destino de fondos
                        PdfPCell celdDatTransa14 = new PdfPCell(new Phrase("\n" + " " + licitud.utilizacionFondos, letraTexto));
                        celdDatTransa14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDatTransa14.Colspan = 2;
                        celdDatTransa14.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatTransa.AddCell(celdDatTransa14);

                        if (licitud.codigoFondosDestino == 18 || licitud.codigoFondosDestino == 17) //otros o creditos
                        {
                            PdfPCell celdDatTransa15 = new PdfPCell(new Phrase("Observaciones : " + " " + licitud.ultizacionFondosOtros, letraTexto));
                            celdDatTransa15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdDatTransa15.Colspan = 4;
                            celdDatTransa15.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDatTransa.AddCell(celdDatTransa15);
                        }

                        Doc.Add(tDatTransa);
                    }
                    catch (Exception ex)
                    {
                        error = "Exception : IDENTIFICACION DE LA TRANSACCIÓN <br>" + ex;
                        return "";
                    }
                    //****************************FIN IDENTIFICACION DE LA TRANSACCION***********
                    //*************************************************************************************

                    Chunk Espacio5 = new Chunk("\n");
                    Paragraph pEspacio5 = new Paragraph();
                    pEspacio5.Alignment = Element.ALIGN_CENTER;
                    pEspacio5.Add(Espacio5);
                    Doc.Add(pEspacio5);

                    //*************************************************************************************
                    //*****************************INICIO DE DECLARACION DE FONDOS*************************
                    try
                    {
                        Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                        Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                        PdfPTable tDatDecFondos = new PdfPTable(1);
                        tDatDecFondos.WidthPercentage = 100;
                        tDatDecFondos.HorizontalAlignment = 0;
                        float[] widthsDatDecFondos = new float[] { .1f };
                        tDatDecFondos.SetWidths(widthsDatDecFondos);

                        //*************************SUBTITULO*****************************
                        PdfPCell celdDecFondos = new PdfPCell(new Phrase("4. Declaración de fondos:", letraSubtitulos));
                        celdDecFondos.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDecFondos.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        celdDecFondos.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatDecFondos.AddCell(celdDecFondos);
                        //*************************FIN SUBTITULO*****************************

                        PdfPCell celdDecFondos1 = new PdfPCell(new Phrase("RECEPCIÓN DE FONDOS", letraDeclaFondos));
                        celdDecFondos1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDecFondos1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatDecFondos.AddCell(celdDecFondos1);

                        PdfPCell celdDecFondos2 = new PdfPCell(new Phrase("Declaro que los fondos entregados a la Cooperativa de Ahorro y Credito CREA.Ltda, no provienen de ninguna actividad ilícita, " +
                                                                          " ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la ley de Sustancias Estupefacientes Psicotropicas o " +
                                                                          "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Ativos y del Financiamiento de delitos. Igualmente que los " +
                                                                          "recursos que poseeo provienen de actividades que no se encuentran dentro de las contempladas por la Ley como ilícitas, por lo que eximo a la " +
                                                                          "Cooperativa de Ahorro y Credito CREA.Ltda., de toda responsabilidad, inclusive respecto a terceros, si esta información fuese falsa o erronea.", letraDecFonTexto));
                        celdDecFondos2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDecFondos2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatDecFondos.AddCell(celdDecFondos2);

                        PdfPCell celdDecFondos3 = new PdfPCell(new Phrase("DESTINO DE FONDOS", letraDeclaFondos));
                        celdDecFondos3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDecFondos3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDatDecFondos.AddCell(celdDecFondos3);

                        PdfPCell celdDecFondos4 = new PdfPCell(new Phrase("Declaro que los fondos recibidos de la Cooperativa de Ahorro y Crédito CREA.Ltda. no seran destinados a ninguna actividad ilícita, " +
                                                                          "ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la Ley de Sustancias estupefacientes Psicotropicas o " +
                                                                          "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Activos y del Financiamiento de delitos.", letraDecFonTexto));
                        celdDecFondos4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdDecFondos4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatDecFondos.AddCell(celdDecFondos4);

                        Doc.Add(tDatDecFondos);
                    }
                    catch (Exception ex)
                    {
                        error = "Exception : DECLARACIÓN DE FONDOS <br>" + ex;
                        return "";
                    }

                    //*****************************FIN DE DECLARACION DE FONDOS*************************
                    //*************************************************************************************

                    Chunk Espacio6 = new Chunk("\n");
                    Paragraph pEspacio6 = new Paragraph();
                    pEspacio6.Alignment = Element.ALIGN_CENTER;
                    pEspacio6.Add(Espacio5);
                    Doc.Add(pEspacio5);

                    //******************************************************************************************
                    //*********************INICIO AUTORIZACIÓN*******************************************
                    try
                    {
                        Font letraAutoriza = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                        Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                        Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                        PdfPTable tDatAutoriza2 = new PdfPTable(3);
                        tDatAutoriza2.WidthPercentage = 100;
                        tDatAutoriza2.HorizontalAlignment = 0;
                        float[] widthsAutoriza2 = new float[] { .04f, .04f, .04f };
                        tDatAutoriza2.SetWidths(widthsAutoriza2);


                        PdfPTable tDatAutoriza1 = new PdfPTable(2);
                        tDatAutoriza1.WidthPercentage = 100;
                        tDatAutoriza1.HorizontalAlignment = 0;
                        float[] widthstDatAutoriza1 = new float[] { .04f, .04f };
                        tDatAutoriza1.SetWidths(widthstDatAutoriza1);



                        //*************************SUBTITULO*****************************
                        PdfPCell celdAutoiza = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                        celdAutoiza.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdAutoiza.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        celdAutoiza.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdAutoiza.Colspan = 2;
                        tDatAutoriza1.AddCell(celdAutoiza);


                        PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("Conocedor(a) de las disposiciones de la ley para prevenir el Lavado de Activos, autorizo expresamente a la Cooperativa de Ahorro y Crédito CREA Ltda., " +
                                          "a realizar los análisis y verificaciones que considere necesarios; así como a las autoridades competentes en caso de llegar a determinar la existencia de operaciones " +
                                          "y/o transacciones inusuales e injustificadas.\n\n\n", letraDeclaFondos));
                        celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdAutoiza1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        celdAutoiza1.Colspan = 2;
                        tDatAutoriza1.AddCell(celdAutoiza1);

                        /*PdfPCell celdAutoiza2 = new PdfPCell(new Phrase("___________________________________\n"
                            + "Firma de la persona que realiza la transacción\n"
                            + dt.Tables[0].Rows[0]["nombre_realtransac"].ToString(), letraDeclaFondos));
                        celdAutoiza2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdAutoiza2.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatAutoriza1.AddCell(celdAutoiza2);

                        PdfPCell celdAutoiza3 = new PdfPCell(new Phrase("___________________________________\n"
                        + "Funcionario de la Cooperativa Crea\n"
                        + dt.Tables[0].Rows[0]["nombre_user_imprime"].ToString(), letraDeclaFondos));
                        celdAutoiza3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdAutoiza3.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatAutoriza1.AddCell(celdAutoiza3);*/




                        //PdfPCell celControlInt = new PdfPCell(new Phrase("6. Control Interno ", letraSubtitulos));
                        //celControlInt.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celControlInt.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        //celControlInt.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celControlInt.Colspan = 3;
                        //tDatAutoriza2.AddCell(celControlInt);

                        //PdfPCell celdAutoiza4 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                        //+ "Firma del funcionario que verifica la información", letraDeclaFondos));
                        //celdAutoiza4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdAutoiza4.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatAutoriza2.AddCell(celdAutoiza4);

                        //PdfPCell celdAutoiza5 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                        //+ "Firma Jefe de Agencia y/o Supervisor de Ventanillas", letraDeclaFondos));
                        //celdAutoiza5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdAutoiza5.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatAutoriza2.AddCell(celdAutoiza5);

                        //PdfPCell celdAutoiza6 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                        //+ "Firma del oficial de cumplimiento", letraDeclaFondos));
                        //celdAutoiza6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdAutoiza6.HorizontalAlignment = Element.ALIGN_CENTER;
                        //tDatAutoriza2.AddCell(celdAutoiza6);


                        Doc.Add(tDatAutoriza1);
                        Doc.Add(tDatAutoriza2);

                        //*************************FIN SUBTITULO*****************************

                        //PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                        //celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celdAutoiza1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        //celdAutoiza1.HorizontalAlignment = Element.ALIGN_LEFT;
                        //tDatAutoriza.AddCell(celdAutoiza1);

                    }
                    catch (Exception ex)
                    {
                        error = "Exception : AUTORIZACIÓN <br>" + ex;
                        return "";
                    }

                }
                catch (Exception ex)
                {
                    error = "Exception : AUTORIZACIÓN <br>" + ex;
                    return "";
                }
                finally
                {
                    Doc.Close();
                }
                var inputAsString = Convert.ToBase64String(memoryStream.ToArray());
                return inputAsString;
            }
            catch (Exception ex)
            {
                error = "Exception : LICITUD DE FONDOS <br>" + ex;
            }
            return "";
        }

        private string FirmarDocumento(DatosSocioFirmaDigital datosFirmaSocio, PosicionFirma posicionesFirma, string nombreDocumento, string base64Archivo, out string sPVError, out string sError)
        {
            sError = sPVError = string.Empty;
            string documentoFirmado = "";
            try
            {
                var payloadFirma = new PayloadFirmaDoc
                {
                    Cedula = datosFirmaSocio.NumeroCedula,
                    Nombre = datosFirmaSocio.Nombre,
                    Ap1 = datosFirmaSocio.Apellido1,
                    Ap2 = datosFirmaSocio.Apellido2,
                    Direccion = datosFirmaSocio.Direccion,
                    Telefono = datosFirmaSocio.Telefono,
                    Provincia = datosFirmaSocio.Provincia,
                    Ciudad = datosFirmaSocio.Ciudad,
                    Pais = datosFirmaSocio.Pais,
                    Email = datosFirmaSocio.Email,
                    Nom = nombreDocumento,
                    Usuario = datosFirmaSocio.Usuario,
                    Password = datosFirmaSocio.Password,
                    ComprobanteBase64 = base64Archivo,
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = datosFirmaSocio.CorreoFirma,
                    EmailEmpresaCopia = datosFirmaSocio.CopiaCorreoFirma,
                    IdFirmanteEmpresa = datosFirmaSocio.IdFirmante,
                    EnvioMail = "0",
                    Identificador = datosFirmaSocio.Identificador,
                    Firmante = "",
                    Posiciones = posicionesFirma
                };

                clsCertificadoElectronico.subirDocumentoConPosicionFirmas(datosFirmaSocio.Url, payloadFirma, out documentoFirmado, out sPVError);
                if (sPVError.Length != 0)
                {
                    return "";
                }
                if (!clsUtilitariosFirma.IsDocSigned(datosFirmaSocio.Url, documentoFirmado, out sPVError))
                {
                    return "";
                }

                var entity = clsUtilitariosFirma.ObtenerResultadoServicio(documentoFirmado);
                documentoFirmado = entity.resp;

                return documentoFirmado;
            }
            catch (Exception ex)
            {
                sError = "Error al firmar documento licitud: " + ex;
                return "";
            }
        }

        public string FirmarDocumentoQr(DatosSocioFirmaDigital datosFirmaSocio, string nombreDocumento, string base64Archivo, string sUrl, string secuenciLicitud, string codigoSocio, out string sPVError, out string sError)
        {
            string sDocumentoFirmado = "";
            //ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar la licitud. 
                                               Por favor comunicarse a cualquier oficina de la institución.";

            try
            {
                sPVError = "";
                sError = "";
                var requestUploadSignDocument = new RequestSignDocumentQr();
                string jsonRequest = "";
                sError = "";

                try
                {
                    requestUploadSignDocument = new RequestSignDocumentQr()
                    {
                        nombre_documento = nombreDocumento,
                        id_documento = "2",
                        identificacion = datosFirmaSocio.NumeroCedula,
                        usuario = "Cr3A",
                        nombre_dispositivo = "app",
                        ip_dispositivo = "10.10.198.112",
                        validez_documento = "10.10.198.112",
                        documento_base64 = base64Archivo,
                        descripcion_documento = "LICITUD DE FONDOS GENERADA",
                        codigoSecuenciaLicitud = secuenciLicitud,
                        codigoSocio = codigoSocio

                    };

                    jsonRequest = new JavaScriptSerializer().Serialize(requestUploadSignDocument);
                }
                catch (Exception e)
                {
                    //log.Error(String.Format("Exception: Error al generar Request Firmar Documento Fondo Smart con QR. |Error: {0}. |Socio: {1} \n", e.Message, sCodigoSocio));
                    sError = @"Ha ocurrido un error al generar licitud de fondos";
                    sPVError = "ERROR GENERAR REQUEST FIRMA QR";
                    return sDocumentoFirmado;
                }

                //log.Info($"SOCIO: {sCodigoSocio}. |DESC: Se construye JSON para petición al microservicio. |JSON_REQUEST: {jsonRequest} \n");

                clsCertificadoElectronico.uploadAndSignDocumentQr(sUrl, jsonRequest, out string sJsonResponse, out sPVError);

                log.Info($"RESP MICRO_QR: {sJsonResponse} \n");
                if (sPVError.Length == 0)
                {

                    if (String.IsNullOrEmpty(sJsonResponse))
                    {
                        sError = "No existe respuesta del servicio de firma por Código QR.";
                        sPVError = "ERROR AL FIRMAR DOCUMENTO";
                        return sDocumentoFirmado;
                    }

                    //log.Info($"SOCIO: {sCodigoSocio}. |DESC: JSON respuesta firma código QR. |JSON_RESPONSE: {sJsonResponse}\n");
                    mensajeErrorFirma = sJsonResponse.ToString();
                    var entity = new JavaScriptSerializer().Deserialize<ResponseSignDocumentQr>(sJsonResponse);

                    sDocumentoFirmado = entity.data.documento_base64;

                    //***Se verifica que el documento fue firmado con Código QR

                    if (!ClsUtilitariosFirmaQr.IsDocSignedQr(sUrl, entity, secuenciLicitud, "LICITUDFONDOS", out string errorFirma))
                    {
                        sError = errorFirma;
                        sPVError = "ERROR AL FIRMAR DOCUMENTO";
                        return sDocumentoFirmado;
                        /*log.Error("Documento Fondo Smart, verifica firma " + entity.data.documento_base64 + " # " + sCodigoSocio + "\n");
                        log.Error("Error Firma FondoSmart despues de subir Url=" + sUrl + "# " + sCodigoSocio + "\n");
                        return;*/

                    }

                }
                else
                {
                    sPVError = "ERROR : AL FIRMAR DOCUMENTO EN WEB SERVICE" + sUrl;
                    return sDocumentoFirmado;
                    /*sRespuesta.CodigoError = "2";
                    log.Error("Documento Fondo Smart " + sDocumentoSinFirma + " # " + sCodigoSocio);
                    log.Error("Error Firma FondoSmart al subir doc con Url=" + sUrl + " # " + sCodigoSocio);*/

                }
                return sDocumentoFirmado;
            }
            catch (Exception ex)
            {
                sPVError = "Error al generar licitud de fondos. ";
                sError = ex.Message;
                return sDocumentoFirmado;
                //log.Error("Error firma FondoSmart: " + mensajeErrorFirma + "# " + sCodigoSocio);

            }
        }

        private DataSet ObtenerDataSet(OracleCommand cmd, out string sError)
        {
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            DataSet ds = null;

            try
            {
                ds = new DataSet();
                da.Fill(ds);
                sError = "";
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
            }
            finally
            {
                da.Dispose();
            }

            return ds;
        }

        private void GrabarDocumentoLicitud(OracleTransaction myTrans, string codigoSocio, string secuenciaLicitud, byte[] documentoLicitud, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "imagenes.PK_DOCUMENTACION.P_GRABAR_DOCUMENTOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 50)).Value = "C10_F_LICITUD_GENERAR";
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion", OracleDbType.NVarchar2, 50)).Value = "LICITUD_FONDOS_GENERAR";
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = 38;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = 195;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion", OracleDbType.Decimal)).Value = secuenciaLicitud;
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob)).Value = documentoLicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = 3;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_archivo", OracleDbType.NVarchar2, 100)).Value = "Licitud_App_" + secuenciaLicitud + ".pdf";
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 50)).Value = "GRABAR";
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia", OracleDbType.Date)).Value = DateTime.Now.AddDays(9999);
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 50)).Value = "LICITUD FIRMADA DIGITALMENTE";
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_adicional", OracleDbType.NVarchar2, 50)).Value = "0";

            OracleParameter paramNumeroImagen = myCMD.Parameters.Add("pn_numero_imagen", OracleDbType.Decimal);
            paramNumeroImagen.Direction = ParameterDirection.InputOutput;
            paramNumeroImagen.Value = -1;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
        }

        public int ObtenerNumeroPaginas(byte[] pdfBytes)
        {
            int numPaginas = 0;
            using (MemoryStream ms = new MemoryStream(pdfBytes))
            {
                using (PdfReader reader = new PdfReader(ms))
                {
                    numPaginas = reader.NumberOfPages;
                }
            }
            return numPaginas;
        }

    }
}
