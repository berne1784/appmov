using System;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using CapaDatos;
using System.Diagnostics;
using System.IO;
using System.Data.SqlClient;

namespace CapaWebServicesEQUIFAX
{
    public class clsProcedimientosEquifax : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsProcedimientosEquifax(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //***20/08/2018
        //****Credito/SolicitudCredito.aspx
        public DataSet DatosUsuarioContrasenaEquifax(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_DATOS_EQUIFAX_COOP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //***20/08/2018
        //****Credito/SolicitudCredito.aspx
        public Boolean GuardarDatosCaliEquifax(string sNumeroCredito, string sCaliRiegoTitular, string sCaliRiegoConyuge,
                                               string sCompromisoCentRiesgo, string sCaliRiesgoGarante, string sCaliRiesgoGaraCony,
                                               string sCompromisoCentRiesgoGara, string sCodigoUsuario, string sCodigoEmpresa,
                                               string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                               out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_titular", OracleDbType.Decimal)).Value = sCaliRiegoTitular;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_titular", OracleDbType.Decimal)).Value = sCaliRiegoConyuge;
            myCMD.Parameters.Add(new OracleParameter("pn_comp_central_titular", OracleDbType.Decimal)).Value = sCompromisoCentRiesgo;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_gara", OracleDbType.Decimal)).Value = sCaliRiesgoGarante;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_gara", OracleDbType.Decimal)).Value = sCaliRiesgoGaraCony;
            myCMD.Parameters.Add(new OracleParameter("pn_comp_central_garante", OracleDbType.Decimal)).Value = sCompromisoCentRiesgoGara;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }

        }


        //***23/08/2018
        //****Credito/SolicitudCredito.aspx
        public DataSet EquifaxTipoCredito(string sCodigoProducto, string sCodigoGrupo, string sCodigoSocio, string sNumeroCredito,
                                          out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_EQUIFAX_DATOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_DATOS_TIP_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_GARANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public bool GuardarTablasEquifax(string sCodigoEmpresa,
                                            string sCodigoSocio,
                                            string sMontoCredito,
                                            string sPlazo,
                                            string sScoreDeudor,
                                            string plataforma,
                                            string resultadoConsulta,
                                            out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_servicios_web.P_GUARDA_EQUIFAX_LINCRE", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_MontoCredito", OracleDbType.Decimal)).Value = sMontoCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo", OracleDbType.Decimal)).Value = sPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_ScoreDeudor", OracleDbType.Decimal)).Value = sScoreDeudor;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2, 10)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_resultado", OracleDbType.Clob)).Value = resultadoConsulta;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;

        }

        // ***** Para guardar la informacion consultada a Equifax
        public Boolean GuardarConsultaEquifaxCredito(string sIdConsulta, string xmlRequest, string xmlResult, string sMensajeErrorEqui,
                                                     string sTipoDocumentoTitular, string sCodigoUsuario,
                                                     DataSet ds, int codigoCanal, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPVError = "";
            sError = "";
            string cedula = ds.Tables["IdentificacionConsultada"].Rows[0]["NumeroDocumentoDobleInfo"].ToString().Trim();
            //try
            //{
            try
            {
                //Graba tabla cab_consultas
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_CONSULTA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                myCMD.Parameters.Add("p_xmlRequest", OracleDbType.Clob).Value = xmlRequest;
                myCMD.Parameters.Add("p_xmlResult", OracleDbType.Clob).Value = xmlResult;
                myCMD.Parameters.Add("p_mensajeError", OracleDbType.Varchar2).Value = sMensajeErrorEqui;
                myCMD.Parameters.Add("p_NumeroIdentificacion", OracleDbType.Varchar2).Value = cedula;
                myCMD.Parameters.Add("p_codigoUsuario", OracleDbType.Decimal).Value = sCodigoUsuario;
                myCMD.Parameters.Add("p_codigoCanal", OracleDbType.Int32).Value = codigoCanal;

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                sPVError = sPVError + sError;

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    log.Info("1. Tabla Consulta Cabecera: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                    return r;
                }
                else
                {
                    log.Info("1. Tabla Consulta Cabecera: " + sIdConsulta + " Grabada correctamente" + "\n\n");
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla Consulta Cabecera " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");
            }

            try
            {
                if (ds.Tables.Contains("IdentificacionConsultada"))
                {
                    if (ds.Tables["IdentificacionConsultada"].Rows.Count > 0)
                    {

                        if (!ds.Tables["IdentificacionConsultada"].Columns.Contains("Mensaje") || (ds.Tables["IdentificacionConsultada"].Columns.Contains("Mensaje") && ds.Tables["IdentificacionConsultada"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {


                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_IDENTIFICACION_CONSULTADA";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                            myCMD.Parameters.Add("p_NombreSujeto", OracleDbType.Varchar2).Value = ds.Tables["IdentificacionConsultada"].Rows[0]["NombreSujeto"].ToString().Trim();
                            myCMD.Parameters.Add("p_TipoDocumentoDobleInfo", OracleDbType.Varchar2).Value = ds.Tables["IdentificacionConsultada"].Rows[0]["TipoDocumentoDobleInfo"].ToString().Trim();
                            myCMD.Parameters.Add("p_NumeroDocumentoDobleInfo", OracleDbType.Varchar2).Value = ds.Tables["IdentificacionConsultada"].Rows[0]["NumeroDocumentoDobleInfo"].ToString().Trim();


                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                            sPVError = sPVError + sError;

                            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                log.Info("2. Tabla Informacion consultada: " + sIdConsulta + " Error: " + sPVError + "\n\n");
                                return r;
                            }
                            else
                            {
                                log.Info("2. Tabla Informacion consultada: " + sIdConsulta + " Grabada correctamente" + "\n\n");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla 2. IdentificacionConsultada " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");
            }

            try
            {
                if (ds.Tables.Contains("ResultadoSegmentacionCREA"))
                {
                    if (ds.Tables["ResultadoSegmentacionCREA"].Rows.Count > 0)
                    {

                        if (!ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("Mensaje") || (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("Mensaje") && ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            //Graba la Segmentacion CREA
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_SEGMENTACION_CREA";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                            myCMD.Parameters.Add("p_ResultadoEvaluacion", OracleDbType.Decimal).Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ResultadoEvaluacion"].ToString());
                            myCMD.Parameters.Add("p_SegmentacionCliente", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["SegmentacionCliente"].ToString().Trim();
                            OracleParameter inScore = myCMD.Parameters.Add("p_ScoreDeudor", OracleDbType.Decimal);
                            inScore.Direction = ParameterDirection.Input;
                            inScore.Value = null;
                            if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("ScoreDeudor"))
                            {
                                if (ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString().Trim() != "SIN SCORE")
                                    inScore.Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString().Trim());
                            }

                            if (ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["RiesgoAcumulado"].ToString().Trim() != "")
                            {
                                myCMD.Parameters.Add("p_RiesgoAcumulado", OracleDbType.Decimal).Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["RiesgoAcumulado"].ToString().Trim());
                            }
                            else
                            {
                                myCMD.Parameters.Add("p_RiesgoAcumulado", OracleDbType.Decimal).Value = null;
                            }
                            
                            OracleParameter inScoreSobreDeuda = myCMD.Parameters.Add("p_ScoreSobreendeudamiento", OracleDbType.Decimal);
                            inScoreSobreDeuda.Direction = ParameterDirection.Input;
                            inScoreSobreDeuda.Value = null;
                            if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("ScoreSobreendeudamiento"))
                            {
                                if (ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreSobreendeudamiento"].ToString().Trim() != "NA" && ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreSobreendeudamiento"].ToString().Trim() != "SIN SCORE")
                                    inScoreSobreDeuda.Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreSobreendeudamiento"].ToString().Trim());
                            }
                            myCMD.Parameters.Add("p_TipoConsulta", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["TipoConsulta"].ToString().Trim();
                            OracleParameter inScoreConyugue = myCMD.Parameters.Add("p_ScoreConyugue", OracleDbType.Decimal);
                            inScoreConyugue.Direction = ParameterDirection.Input;
                            inScoreConyugue.Value = null;
                            if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("ScoreConyugue"))
                            {
                                int intScore = 0;
                                inScoreConyugue.Value = null;
                                bool result = int.TryParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreConyugue"].ToString().Trim(), out intScore);
                                if (result) inScoreConyugue.Value = intScore;
                            }
                            myCMD.Parameters.Add("p_IngresoValidado", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["IngresoValidado"].ToString().Trim();
                            myCMD.Parameters.Add("p_NivelIngresos", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["NivelIngresos"].ToString().Trim();
                            myCMD.Parameters.Add("p_MontoAprobado", OracleDbType.Decimal).Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["MontoAprobado"].ToString());
                            myCMD.Parameters.Add("p_Plazo", OracleDbType.Int16).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["Plazo"];
                            if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("TasaInteres"))
                            {
                                myCMD.Parameters.Add("p_TasaInteres", OracleDbType.Decimal).Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["TasaInteres"].ToString());
                            }
                            else
                            {
                                myCMD.Parameters.Add("p_TasaInteres", OracleDbType.Varchar2).Value = null;
                            }
                            myCMD.Parameters.Add("p_CuotaMensual", OracleDbType.Decimal).Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["CuotaMensual"].ToString());
                            myCMD.Parameters.Add("p_CapacidadPago", OracleDbType.Decimal).Value = MyParse(ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["CapacidadPago"].ToString());
                            myCMD.Parameters.Add("p_TipoModelo", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["TipoModelo"].ToString().Trim();
                            myCMD.Parameters.Add("p_TipoClienteTitular", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["TipoClienteTitular"].ToString().Trim();
                            myCMD.Parameters.Add("p_TipoClienteConyuge", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["TipoClienteConyuge"].ToString().Trim();
                            if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("Garantia"))
                            {
                                myCMD.Parameters.Add("p_Garantia", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["Garantia"].ToString().Trim();
                            }
                            else
                            {
                                myCMD.Parameters.Add("p_Garantia", OracleDbType.Varchar2).Value = null;
                            }
                            myCMD.Parameters.Add("p_IngresaApp", OracleDbType.Varchar2).Value = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["IngresaApp"].ToString().Trim();

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                            sPVError = sPVError + sError;

                            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                log.Info("3. Tabla Resultado Segmentacion CREA: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                return r;
                            }
                            else
                            {
                                log.Info("3. Tabla Resultado Segmentacion CREA: " + sIdConsulta + " Grabada correctamente" + "\n\n");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla 3. ResultadoSegmentacionCREA " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");
            }
           
            try
            {
                if (ds.Tables.Contains("Valor deuda total en los 4 segmentos"))
                {
                    if (ds.Tables["Valor deuda total en los 4 segmentos"].Rows.Count > 0)
                    {

                        if (!ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("Mensaje") || (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("Mensaje") && ds.Tables["Valor deuda total en los 4 segmentos"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            //Graba Deuda Total 4 Segmentos
                            int deuda4SegmentosSaved = 0;

                            for (int i = 0; i <= ds.Tables["Valor deuda total en los 4 segmentos"].Rows.Count - 1; i++)
                            {
                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS";
                                myCMD.CommandType = CommandType.StoredProcedure;

                                myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("Titulo"))
                                {
                                    myCMD.Parameters.Add("p_Titulo", OracleDbType.Varchar2).Value = ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["Titulo"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Titulo", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("TituloWSInv"))
                                {
                                    myCMD.Parameters.Add("p_TituloWSInv", OracleDbType.Varchar2).Value = ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["TituloWSInv"];
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_TituloWSInv", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("PorVencer"))
                                {
                                    myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = MyParse(ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["PorVencer"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("NoDevengaInt"))
                                {
                                    myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = MyParse(ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["NoDevengaInt"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("Vencido"))
                                {
                                    myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["Vencido"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("Total"))
                                {
                                    myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = MyParse(ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["Total"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("DemandaJudicial"))
                                {
                                    myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = MyParse(ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["DemandaJudicial"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Valor deuda total en los 4 segmentos"].Columns.Contains("CarteraCastigada"))
                                {
                                    myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = MyParse(ds.Tables["Valor deuda total en los 4 segmentos"].Rows[i]["CarteraCastigada"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = null;
                                }

                                OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                paramter3.Direction = ParameterDirection.Output;

                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                                sPVError = sPVError + sError;

                                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                                {
                                    myTrans.Rollback();
                                    cn.Close();
                                    log.Info("9. No se grabo Tabla Deuda Total 4 Segmentos: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                    return r;
                                }
                                else
                                {
                                    deuda4SegmentosSaved++;
                                }
                            }

                            if (deuda4SegmentosSaved == ds.Tables["Valor deuda total en los 4 segmentos"].Rows.Count)
                            {
                                log.Info("9. Resultado Deuda Total 4 Segmentos: " + sIdConsulta + " - Grabada correctamente" + "\n\n");
                            }
                            else if (deuda4SegmentosSaved == 0)
                            {
                                log.Info("9. No se grabo Tabla Deuda Total 4 Segmentos: " + sIdConsulta + " - " + "\n\n");
                            }
                            else if (deuda4SegmentosSaved < ds.Tables["Valor deuda total en los 4 segmentos"].Rows.Count)
                            {
                                log.Info("9. No se grabo Tabla Deuda Total 4 Segmentos: " + sIdConsulta + " - Grabada parcialmente " + "\n\n");
                            }
                        }
                    }
                    else //Si no llega filas, significa que no tiene deudas (0)
                    {

                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                        myCMD.Parameters.Add("p_Titulo", OracleDbType.Varchar2).Value = null;
                        myCMD.Parameters.Add("p_TituloWSInv", OracleDbType.Varchar2).Value = null;
                        myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = 0;
                        myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = 0;
                        myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = 0;
                        myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = 0;
                        myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = 0;
                        myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = 0;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                        sPVError = sPVError + sError;

                        if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            log.Info("9. No se grabo Tabla Deuda Total 4 Segmentos: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                            return r;
                        }

                    }
                }
                else //Si no llega la tabla, significa que no tiene deudas (0)
                {

                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                    myCMD.Parameters.Add("p_Titulo", OracleDbType.Varchar2).Value = null;
                    myCMD.Parameters.Add("p_TituloWSInv", OracleDbType.Varchar2).Value = null;
                    myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = 0;
                    myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = 0;
                    myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = 0;
                    myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = 0;
                    myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = 0;
                    myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = 0;

                    OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                    sPVError = sPVError + sError;

                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        log.Info("9. No se grabo Tabla Deuda Total 4 Segmentos: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                        return r;
                    }

                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla 9. Valor deuda total en los 4 segmentos " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");
            }

            try
            {
                if (ds.Tables.Contains("Cuota estimada Mensual"))
                {
                    if (ds.Tables["Cuota estimada Mensual"].Rows.Count > 0)
                    {
                        if (!ds.Tables["Cuota estimada Mensual"].Columns.Contains("Mensaje") || (ds.Tables["Cuota estimada Mensual"].Columns.Contains("Mensaje") && ds.Tables["Cuota estimada Mensual"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            //Graba Cuota Estimada Mensual
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                            myCMD.Parameters.Add("p_Pago", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["Pago"].ToString());
                            myCMD.Parameters.Add("p_NumeroCreditosComercial", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["NumeroCreditosComercial"].ToString());
                            myCMD.Parameters.Add("p_TotalVencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["TotalVencido"].ToString());
                            myCMD.Parameters.Add("p_TotalDemanda", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["TotalDemanda"].ToString());
                            myCMD.Parameters.Add("p_TotalCartera", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["TotalCartera"].ToString());
                            if (ds.Tables["Cuota estimada Mensual"].Columns.Contains("Total"))
                            {
                                myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["Total"].ToString());
                            }
                            else
                            {
                                myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = 0;
                            }
                            if (ds.Tables["Cuota estimada Mensual"].Columns.Contains("DemandaJudicial"))
                            {
                                myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = MyParse(ds.Tables["Cuota estimada Mensual"].Rows[0]["DemandaJudicial"].ToString());
                            }
                            else
                            {
                                myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = 0;
                            }
                            myCMD.Parameters.Add("p_NumeroCreditosIece", OracleDbType.Int16).Value = Int16.Parse(ds.Tables["Cuota estimada Mensual"].Rows[0]["NumeroCreditosIece"].ToString());

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                            sPVError = sPVError + sError;

                            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                log.Info("10. Resultado Valor Cuota Estimada Mensual: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                return r;

                            }
                            else
                            {
                                log.Info("10. Resultado Valor Cuota Estimada Mensual: " + sIdConsulta + " - Grabada correctamente" + "\n\n");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla 10. Cuota estimada Mensual " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");
            }

            try
            {
                if (ds.Tables.Contains("Indicador De Perfil Crediticio"))
                {
                    if (ds.Tables["Indicador De Perfil Crediticio"].Rows.Count > 0)
                    {

                        if (!ds.Tables["Indicador De Perfil Crediticio"].Columns.Contains("Mensaje") || (ds.Tables["Indicador De Perfil Crediticio"].Columns.Contains("Mensaje") && ds.Tables["Indicador De Perfil Crediticio"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            //Graba Indicador Perfil Crediticio
                            int perfilCrediticioSaved = 0;

                            for (int i = 0; i <= ds.Tables["Indicador De Perfil Crediticio"].Rows.Count - 1; i++)
                            {

                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandText = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO";
                                myCMD.CommandType = CommandType.StoredProcedure;

                                myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                                myCMD.Parameters.Add("p_Indicador", OracleDbType.Varchar2).Value = ds.Tables["Indicador De Perfil Crediticio"].Rows[i]["Indicador"].ToString().Trim();
                                myCMD.Parameters.Add("p_Valor", OracleDbType.Decimal).Value = MyParse(ds.Tables["Indicador De Perfil Crediticio"].Rows[i]["Valor"].ToString().Trim().Replace("%",""));

                                OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                paramter3.Direction = ParameterDirection.Output;

                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                                sPVError = sPVError + sError;

                                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                                {
                                    myTrans.Rollback();
                                    cn.Close();
                                    log.Info("11. No se grabo Tabla Indicador Perfil Crediticio: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                    return r;

                                }
                                else
                                {
                                    perfilCrediticioSaved++;
                                }
                            }

                            if (perfilCrediticioSaved == ds.Tables["Indicador De Perfil Crediticio"].Rows.Count)
                            {
                                log.Info("11. Resultado Indicador Perfil Crediticio: " + sIdConsulta + " - Grabada correctamente" + "\n\n");
                            }
                            else if (perfilCrediticioSaved == 0)
                            {
                                log.Info("11. No se grabo Tabla Indicador Perfil Crediticio: " + sIdConsulta + " - " + "\n\n");
                            }
                            else if (perfilCrediticioSaved < ds.Tables["Indicador De Perfil Crediticio"].Rows.Count)
                            {
                                log.Info("11. No se grabo Tabla Indicador Perfil Crediticio: " + sIdConsulta + " - Grabada parcialmente " + "\n\n");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla 11. Indicador De Perfil Crediticio " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");
            }

            #region Informacion actual SICOM
            try
            {

                if (ds.Tables.Contains("Informacion actual SICOM"))
                {
                    if (ds.Tables["Informacion actual SICOM"].Rows.Count > 0)
                    {

                        if (!ds.Tables["Informacion actual SICOM"].Columns.Contains("Mensaje") || (ds.Tables["Informacion actual SICOM"].Columns.Contains("Mensaje") && ds.Tables["Informacion actual SICOM"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {



                            //Graba Informacion Actual SICOM
                            string SqlQuery = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SICOM";

                            int infActualSICOMSaved = 0;

                            for (int i = 0; i <= ds.Tables["Informacion actual SICOM"].Rows.Count - 1; i++)
                            {



                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandType = CommandType.StoredProcedure;
                                myCMD.CommandText = SqlQuery;

                                myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("Institucion"))
                                {
                                    myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SICOM"].Rows[i]["Institucion"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("FechaCorte"))
                                {
                                    if (ds.Tables["Informacion actual SICOM"].Rows[i]["FechaCorte"].ToString().Trim() != "")
                                    {
                                        myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SICOM"].Rows[i]["FechaCorte"].ToString().Trim().Substring(0, 10);
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = null;
                                    }
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("TipoDeudor"))
                                {
                                    myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SICOM"].Rows[i]["TipoDeudor"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("TipoDeudor"))
                                {
                                    myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["Total"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("PorVencer"))
                                {
                                    myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["PorVencer"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("NoDevengaInt"))
                                {
                                    myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["NoDevengaInt"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("Vencido"))
                                {
                                    myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["Vencido"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("DemandaJudicial"))
                                {
                                    myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["DemandaJudicial"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("CarteraCastigada"))
                                {
                                    myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["CarteraCastigada"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = null;
                                }


                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("DiasVencido"))
                                {

                                    if (ds.Tables["Informacion actual SICOM"].Rows[i]["DiasVencido"].ToString().Trim() != "")
                                    {
                                        myCMD.Parameters.Add("p_DiasVencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["DiasVencido"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_DiasVencido", OracleDbType.Decimal).Value = null;
                                    }
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_DiasVencido", OracleDbType.Decimal).Value = null;
                                }


                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("CodigoInstitucionInv"))
                                {

                                    decimal numericValue;
                                    bool isNumber = decimal.TryParse(ds.Tables["Informacion actual SICOM"].Rows[i]["CodigoInstitucionInv"].ToString(), out numericValue);
                                    if (isNumber)
                                    {
                                        numericValue = MyParse(ds.Tables["Informacion actual SICOM"].Rows[i]["CodigoInstitucionInv"].ToString());
                                    }
                                    myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = numericValue;
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = null;
                                }


                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("CodTipoDeudorInv"))
                                {
                                    myCMD.Parameters.Add("p_CodTipoDeudorInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SICOM"].Rows[i]["CodTipoDeudorInv"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_CodTipoDeudorInv", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("NumeroDocumentoInv"))
                                {
                                    myCMD.Parameters.Add("p_NumeroDocumentoInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SICOM"].Rows[i]["NumeroDocumentoInv"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NumeroDocumentoInv", OracleDbType.Varchar2).Value = null;
                                }

                                if (ds.Tables["Informacion actual SICOM"].Columns.Contains("NombreSujetoInv"))
                                {
                                    myCMD.Parameters.Add("p_NombreSujetoInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SICOM"].Rows[i]["NombreSujetoInv"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NombreSujetoInv", OracleDbType.Varchar2).Value = null;
                                }

                                OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                paramter3.Direction = ParameterDirection.Output;


                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                                sPVError = sPVError + sError;

                                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                                {
                                    log.Info("19. No se grabo Tabla Informacion actual SICOM: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                }
                                else
                                {
                                    infActualSICOMSaved++;
                                }

                            }

                            if (infActualSICOMSaved == ds.Tables["Informacion actual SICOM"].Rows.Count)
                            {
                                log.Error("19. Resultado Informacion Actual Sicom: " + sIdConsulta.ToString() + " - Grabada correctamente");
                            }
                            else if (infActualSICOMSaved == 0)
                            {
                                log.Error("No se grabo Tabla EQUI_CRED_INFORMACION_ACTUAL_SICOM");
                            }
                            else if (infActualSICOMSaved < ds.Tables["Informacion actual SICOM"].Rows.Count)
                            {
                                log.Error("Se grabo Tabla EQUI_CRED_INFORMACION_ACTUAL_SICOM parcialmente");
                            }

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                log.Error("No se ha guardado toda la información de la consulta: " + sIdConsulta + " - Resultado Informacion Actual Sicom");
            }

            #endregion Informacion actual SICOM

            #region Informacion actual SEPS-MIES
            try
            {

                if (ds.Tables.Contains("Informacion actual SEPS-MIES"))
                {
                    if (ds.Tables["Informacion actual SEPS-MIES"].Rows.Count > 0)
                    {

                        if (!ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("Mensaje") || (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("Mensaje") && ds.Tables["Informacion actual SEPS-MIES"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            

                                //Graba Informacion Actual SEPS-MIES
                                string SqlQuery = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES";

                                int infActualSEPS_MIESSaved = 0;

                                for (int i = 0; i <= ds.Tables["Informacion actual SEPS-MIES"].Rows.Count - 1; i++)
                                {



                                    myCMD = new OracleCommand();
                                    myCMD.Transaction = myTrans;
                                    myCMD.Connection = cn;
                                    myCMD.CommandType = CommandType.StoredProcedure;
                                    myCMD.CommandText = SqlQuery;

                                    myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("FechaCorte"))
                                    {
                                        if (ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["FechaCorte"].ToString().Trim() != "")
                                        {
                                            myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["FechaCorte"].ToString().Trim().Substring(0, 10);
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = null;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("Institucion"))
                                    {
                                        myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["Institucion"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("TipoDeudor"))
                                    {
                                        myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["TipoDeudor"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("CodTipoCreditoInv"))
                                    {
                                        myCMD.Parameters.Add("p_CodTipoCreditoInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["CodTipoCreditoInv"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodTipoCreditoInv", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("TipoCredito"))
                                    {
                                        myCMD.Parameters.Add("p_TipoCredito", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["TipoCredito"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_TipoCredito", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("Calificacion"))
                                    {
                                        myCMD.Parameters.Add("p_Calificacion", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["Calificacion"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_Calificacion", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("PorVencer"))
                                    {
                                        myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["PorVencer"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_PorVencer", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("NoDevengaInt"))
                                    {
                                        myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["NoDevengaInt"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("Vencido"))
                                    {
                                        myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["Vencido"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_Vencido", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("DemandaJudicial"))
                                    {
                                        myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["DemandaJudicial"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("CarteraCastigada"))
                                    {
                                        myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["CarteraCastigada"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("Total"))
                                    {
                                        myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["Total"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_Total", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("DiasVencido"))
                                    {

                                        if (ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["DiasVencido"].ToString().Trim() != "")
                                        {
                                            myCMD.Parameters.Add("p_DiasVencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["DiasVencido"].ToString());
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_DiasVencido", OracleDbType.Decimal).Value = null;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_DiasVencido", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("MayorPlazoVencidoInv"))
                                    {
                                        myCMD.Parameters.Add("p_MayorPlazoVencidoInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["MayorPlazoVencidoInv"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_MayorPlazoVencidoInv", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("SaldoTotalInv"))
                                    {
                                        if (ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["SaldoTotalInv"].ToString().Trim() != "")
                                        {
                                            myCMD.Parameters.Add("p_SaldoTotalInv", OracleDbType.Decimal).Value = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["SaldoTotalInv"].ToString());
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_SaldoTotalInv", OracleDbType.Decimal).Value = null;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_SaldoTotalInv", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("CodTipoDeudorInv"))
                                    {
                                        myCMD.Parameters.Add("p_CodTipoDeudorInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["CodTipoDeudorInv"];
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodTipoDeudorInv", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("NumeroDocumentoInv"))
                                    {
                                        myCMD.Parameters.Add("p_NumeroDocumentoInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["NumeroDocumentoInv"];
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_NumeroDocumentoInv", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("NombreSujetoInv"))
                                    {
                                        myCMD.Parameters.Add("p_NombreSujetoInv", OracleDbType.Varchar2).Value = ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["NombreSujetoInv"];
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_NombreSujetoInv", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["Informacion actual SEPS-MIES"].Columns.Contains("CodigoInstitucionInv"))
                                    {
                                        decimal numericValue;
                                        bool isNumber = decimal.TryParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["CodigoInstitucionInv"].ToString(), out numericValue);
                                        if (isNumber)
                                        {
                                            numericValue = MyParse(ds.Tables["Informacion actual SEPS-MIES"].Rows[i]["CodigoInstitucionInv"].ToString());
                                        }
                                        myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = numericValue;
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = null;
                                    }

                                    OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                    paramter3.Direction = ParameterDirection.Output;

                                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                                    sPVError = sPVError + sError;

                                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                                    {
                                        log.Info("20. No se grabo Tabla Informacion actual SEPS-MIES: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                    }
                                    else
                                    {
                                        infActualSEPS_MIESSaved++;
                                    }

                                }
                            
                                if (infActualSEPS_MIESSaved == ds.Tables["Informacion actual SEPS-MIES"].Rows.Count)
                                {
                                    log.Error("20. Resultado Informacion Actual SEPS-MIES: " + sIdConsulta + " - Grabada correctamente");
                                }
                                else if (infActualSEPS_MIESSaved == 0)
                                {
                                    log.Error("No se grabo Tabla EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES");
                                }
                                else if (infActualSEPS_MIESSaved < ds.Tables["Informacion actual SEPS-MIES"].Rows.Count)
                                {
                                    log.Error("Se grabo Tabla EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES parcialmente");
                                }
                            }
                        }
                    }
                

            }
            catch (Exception ex)
            {
                log.Error("No se ha guardado toda la información de la consulta: " + sIdConsulta + " - Informacion actual SEPS-MIES");
            }

            #endregion Informacion actual SEPS-MIES


            #region WSO Deuda reportada por SBS
            try
            {

                if (ds.Tables.Contains("WSO Deuda reportada por SBS"))
                {
                    if (ds.Tables["WSO Deuda reportada por SBS"].Rows.Count > 0)
                    {
                        if (!ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("Mensaje") || (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("Mensaje") && ds.Tables["WSO Deuda reportada por SBS"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            

                                //Graba WSO Deuda reportada por SBS
                                string SqlQuery = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS";

                                int wsoDeudaSBSSaved = 0;

                                for (int i = 0; i <= ds.Tables["WSO Deuda reportada por SBS"].Rows.Count - 1; i++)
                                {

                                    myCMD = new OracleCommand();
                                    myCMD.Transaction = myTrans;
                                    myCMD.Connection = cn;
                                    myCMD.CommandType = CommandType.StoredProcedure;
                                    myCMD.CommandText = SqlQuery;

                                    myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("FechaCorte"))
                                    {

                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["FechaCorte"].ToString().Trim() != "")
                                        {
                                            myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["FechaCorte"].ToString().Trim().Substring(0, 10);
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = null;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_FechaCorte", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CodigoInstitucionInv"))
                                    { //CodigoInstitucionInv
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][1].ToString() != "") //CodigoInstitucionInv
                                        {

                                            decimal numericValue;
                                            bool isNumber = decimal.TryParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CodigoInstitucionInv"].ToString(), out numericValue);
                                            if (isNumber)
                                            {
                                                numericValue = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CodigoInstitucionInv"].ToString());
                                            }
                                            myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = numericValue;

                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = 0;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodigoInstitucionInv", OracleDbType.Decimal).Value = 0;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("Institucion"))
                                    { //Institucion
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][2].ToString() != "") //Institucion
                                        {
                                            myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["Institucion"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = "";
                                        }
                                    }
                                    else
                                    {
                                        //En caso de que venga solo el campo titulo
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("Titulo"))
                                        { //Titulo
                                            myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["Titulo"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = "";
                                        }
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CodigoTipoDeudorInv"))
                                    {//CodigoTipoDeudorInv
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][3].ToString() != "") //CodigoTipoDeudorInv
                                        {
                                            myCMD.Parameters.Add("p_CodigoTipoDeudorInv", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CodigoTipoDeudorInv"];
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_CodigoTipoDeudorInv", OracleDbType.Varchar2).Value = "";
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodigoTipoDeudorInv", OracleDbType.Varchar2).Value = "";
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("TipoDeudor"))
                                    { //TipoDeudor
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][4].ToString() != "") //TipoDeudor
                                        {
                                            myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["TipoDeudor"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = "";
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = "";
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CodigoTipoCreditoInv"))
                                    { //CodigoTipoCreditoInv
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][5].ToString() != "") //CodigoTipoCreditoInv
                                        {
                                            myCMD.Parameters.Add("p_CodigoTipoCreditoInv", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CodigoTipoCreditoInv"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_CodigoTipoCreditoInv", OracleDbType.Varchar2).Value = "";
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodigoTipoCreditoInv", OracleDbType.Varchar2).Value = "";
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("TipoCredito"))
                                    { //TipoCredito
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][6].ToString() != "") //TipoCredito
                                        {
                                            myCMD.Parameters.Add("p_TipoCredito", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["TipoCredito"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_TipoCredito", OracleDbType.Varchar2).Value = "";
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_TipoCredito", OracleDbType.Varchar2).Value = "";
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CodigoCausalVinculacionInv"))
                                    {
                                        myCMD.Parameters.Add("p_CodigoCausalVinculacionInv", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CodigoCausalVinculacionInv"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CodigoCausalVinculacionInv", OracleDbType.Varchar2).Value = "";
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CausalVinculacion"))
                                    {
                                        myCMD.Parameters.Add("p_CausalVinculacion", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CausalVinculacion"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CausalVinculacion", OracleDbType.Varchar2).Value = "";
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("Calificacion"))
                                    {
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][9].ToString() != "")
                                        { //Calificacion
                                            myCMD.Parameters.Add("p_Calificacion", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["Calificacion"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_Calificacion", OracleDbType.Varchar2).Value = null;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_Calificacion", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CalificacionHomologada"))
                                    {
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Rows[i][10].ToString() != "")
                                        { //CalificacionHomologada
                                            myCMD.Parameters.Add("p_CalificacionHomologada", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CalificacionHomologada"].ToString().Trim();
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_CalificacionHomologada", OracleDbType.Varchar2).Value = null;
                                        }
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CalificacionHomologada", OracleDbType.Varchar2).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("TotalVencer"))
                                    {
                                        myCMD.Parameters.Add("p_TotalVencer", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["TotalVencer"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_TotalVencer", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("NoDevengaInt"))
                                    {
                                        myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["NoDevengaInt"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_NoDevengaInt", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("TotalVencido"))
                                    {
                                        myCMD.Parameters.Add("p_TotalVencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["TotalVencido"].ToString());
                                    }
                                    else
                                    {
                                        //En caso que venga Total
                                        if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("Total"))
                                        {
                                            myCMD.Parameters.Add("p_TotalVencido", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["Total"].ToString());
                                        }
                                        else
                                        {
                                            myCMD.Parameters.Add("p_TotalVencido", OracleDbType.Decimal).Value = null;
                                        }
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("DemandaJudicial"))
                                    {
                                        myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["DemandaJudicial"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_DemandaJudicial", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("CarteraCastigada"))
                                    {
                                        myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["CarteraCastigada"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_CarteraCastigada", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("SaldoDeuda"))
                                    {
                                        myCMD.Parameters.Add("p_SaldoDeuda", OracleDbType.Decimal).Value = MyParse(ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["SaldoDeuda"].ToString());
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_SaldoDeuda", OracleDbType.Decimal).Value = null;
                                    }

                                    if (ds.Tables["WSO Deuda reportada por SBS"].Columns.Contains("AcuerdoConcordato"))
                                    {
                                        myCMD.Parameters.Add("p_AcuerdoConcordato", OracleDbType.Varchar2).Value = ds.Tables["WSO Deuda reportada por SBS"].Rows[i]["AcuerdoConcordato"].ToString().Trim();
                                    }
                                    else
                                    {
                                        myCMD.Parameters.Add("p_AcuerdoConcordato", OracleDbType.Decimal).Value = null;
                                    }

                                    OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                    paramter3.Direction = ParameterDirection.Output;

                                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                                    sPVError = sPVError + sError;

                                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                                    {
                                        log.Info("21. No se grabo Tabla WSO Deuda reportada por SBS: " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                    }
                                    else
                                    {
                                    wsoDeudaSBSSaved++;
                                    }


                                }
                                
                                if (wsoDeudaSBSSaved == ds.Tables["WSO Deuda reportada por SBS"].Rows.Count)
                                {
                                    log.Error("21. Resultado WSO Deuda reportada por SBS: " + sIdConsulta.ToString() + " - Grabada correctamente");
                                }
                                else if (wsoDeudaSBSSaved == 0)
                                {
                                    log.Error("No se grabo Tabla EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS");
                                }
                                else if (wsoDeudaSBSSaved < ds.Tables["WSO Deuda reportada por SBS"].Rows.Count)
                                {
                                    log.Error("Se grabo Tabla EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS parcialmente");
                                   
                                }
                            }
                        }
                    }
                

            }
            catch (Exception ex)
            {
                log.Error("No se ha guardado toda la información de la consulta: " + sIdConsulta.ToString() + " - Resultado WSO Deuda reportada por SBS");
            }

            #endregion WSO Deuda reportada por SBS

            #region WSONumeroTarjetasVigentes
            try
            {
                if (ds.Tables.Contains("WSONumeroTarjetasVigentes"))
                {
                    if (ds.Tables["WSONumeroTarjetasVigentes"].Rows.Count > 0)
                    {

                        if (!ds.Tables["WSONumeroTarjetasVigentes"].Columns.Contains("Mensaje") || (ds.Tables["WSONumeroTarjetasVigentes"].Columns.Contains("Mensaje") && ds.Tables["WSONumeroTarjetasVigentes"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {

                            //Graba Numero de Tarjetas
                            string SqlQuery = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_WSONUMEROTARJETASVIGENTES";

                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = SqlQuery;
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;
                            myCMD.Parameters.Add("p_NumeroTarjetas", OracleDbType.Decimal).Value = ds.Tables["WSONumeroTarjetasVigentes"].Rows[0]["NumeroTarjetas"];

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                            sPVError = sPVError + sError;

                            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                log.Info("28. No se grabo Tabla Numero de Tarjetas : " + sIdConsulta + " - Error: " + sPVError + "\n\n");
                                return r;

                            }
                            else
                            {
                                log.Info("28. Resultado Numero de Tarjetas : " + sIdConsulta + " - Grabada correctamente" + "\n\n");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception: Error al guardar Tabla 28. WSONumeroTarjetasVigentes " + ex + " ID_CONSULTA: " + sIdConsulta + "\n\n");

            }

            #endregion WSONumeroTarjetasVigentes

            #region Recursivo Garantias personales codeudores operaciones vigentes
            try
            {

                if (ds.Tables.Contains("Recursivo Garantias personales codeudores operaciones vigentes"))
                {
                    if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count > 0)
                    {
                        if (!ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("Mensaje") || (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("Mensaje") && ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[0]["Mensaje"].ToString().ToUpper() != "NO TIENE DATOS PARA ESTE SEGMENTO"))
                        {


                            //Graba Garantias Personales Codeudores Operaciones Vigentes
                            string SqlQuery = "COOPCREA.PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES";

                            int garantiasCodeuoresVigenteSaved = 0;

                            for (int i = 0; i <= ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count - 1; i++)
                            {

                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandType = CommandType.StoredProcedure;
                                myCMD.CommandText = SqlQuery;

                                myCMD.Parameters.Add("p_idConsulta", OracleDbType.Int64).Value = sIdConsulta;

                                myCMD.Parameters.Add("p_TipoDeudor", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["TipoDeudor"].ToString().Trim();
                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_NombreTitular"))
                                {
                                    myCMD.Parameters.Add("p_NombreTitular", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NombreTitular"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NombreTitular", OracleDbType.Varchar2).Value = "";
                                }
                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_IdentificacionTitular"))
                                {
                                    myCMD.Parameters.Add("p_IdentificacionTitular", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["IdentificacionTitular"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_IdentificacionTitular", OracleDbType.Varchar2).Value = "";
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_NumeroOperacion"))
                                {
                                    myCMD.Parameters.Add("p_NumeroOperacion", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NumeroOperacion"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NumeroOperacion", OracleDbType.Varchar2).Value = "";
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_Institucion"))
                                {
                                    myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["Institucion"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_Institucion", OracleDbType.Varchar2).Value = "";
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_DeudaTotal"))
                                {
                                    myCMD.Parameters.Add("p_DeudaTotal", OracleDbType.Decimal).Value = MyParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["DeudaTotal"].ToString());
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_DeudaTotal", OracleDbType.Decimal).Value = 0;
                                }

                                decimal numericValue;
                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_CodigoInstitucionParam"))
                                {
                                    bool isNumber = decimal.TryParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["p_CodigoInstitucionParam"].ToString(), out numericValue);
                                    if (isNumber)
                                    {
                                        numericValue = MyParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["p_CodigoInstitucionParam"].ToString());
                                    }
                                    myCMD.Parameters.Add("p_CodigoInstitucionParam", OracleDbType.Decimal).Value = numericValue;
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_CodigoInstitucionParam", OracleDbType.Decimal).Value = 0;
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_OperacionParam"))
                                {
                                    myCMD.Parameters.Add("p_OperacionParam", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["OperacionParam"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_OperacionParam", OracleDbType.Varchar2).Value = "";
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_OperacionParam"))
                                {
                                    myCMD.Parameters.Add("p_TipoDocumentoTitularParam", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["TipoDocumentoTitularParam"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_TipoDocumentoTitularParam", OracleDbType.Varchar2).Value = "";
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_NumeroDocumentoTitularParam"))
                                {
                                    myCMD.Parameters.Add("p_NumeroDocumentoTitularParam", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NumeroDocumentoTitularParam"].ToString().Trim();
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_NumeroDocumentoTitularParam", OracleDbType.Varchar2).Value = "";
                                }

                                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.Contains("p_FechaCorteParam"))
                                {
                                    myCMD.Parameters.Add("p_FechaCorteParam", OracleDbType.Varchar2).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["FechaCorteParam"].ToString().Trim().Substring(0, 10);
                                }
                                else
                                {
                                    myCMD.Parameters.Add("p_FechaCorteParam", OracleDbType.Varchar2).Value = "";
                                }

                                OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                paramter3.Direction = ParameterDirection.Output;

                                sPVError = "";
                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                                sPVError = sPVError + sError;

                                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                                {
                                    log.Error("Error Grabar Garantias personales Coodeudores operaciones vigentes: " + sIdConsulta.ToString() + " - " + sPVError);
                                }
                                else
                                {
                                    garantiasCodeuoresVigenteSaved++;
                                }

                            }
                            if (garantiasCodeuoresVigenteSaved == ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count)
                            {
                                log.Error("22. Resultado Garantias personales Coodeudores operaciones vigentes : " + sIdConsulta.ToString() + " - Grabada correctamente");
                            }
                            else if (garantiasCodeuoresVigenteSaved == 0)
                            {
                                log.Error("No se grabo Tabla EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES");
                            }
                            else if (garantiasCodeuoresVigenteSaved < ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count)
                            {
                                log.Error("Se grabo Tabla EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES parcialmente");
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                log.Error("No se ha guardado toda la información de la consulta: " + sIdConsulta.ToString() + " - Resultado Garantias personales Coodeudores operaciones vigentes");
            }

            #endregion Recursivo Garantias personales codeudores operaciones vigentes


            try
            {
                    //Graba Resumen Cliente
                    string SqlQuery = "COOPCREA.PK_EQUIFAX_CREDITO.P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO";

                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = SqlQuery;
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add("p_idConsulta", OracleDbType.Long).Value = long.Parse(sIdConsulta);
                        
                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                        sPVError = sPVError + sError;

                        if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                        {
                            log.Error("Error no se pudo guardar Tabla Resumen Cliente - ID_CONSULTA: " + sIdConsulta + "\n\n");
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

            }
            catch (Exception ex1) { 
                    log.Error("Exception: Error al guardar Tabla Resumen Cliente " + ex1 + " ID_CONSULTA: " + sIdConsulta + "\n\n");
                    return r;
            }

            myTrans.Commit();
            cn.Close();

            return r;
           
        }

        //***06/12/2022
        public DataSet getScoreEquifaxNew(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_CONSULTA_EQUIFAX_SCORE_NEW", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        public Boolean ProcesarResumenSocioEquifax(string sIdConsulta, out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try   
            {
                OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO", cn);

                myCMD.Transaction = myTrans1;
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("p_idConsulta", OracleDbType.Decimal, 200)).Value = sIdConsulta;
                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans1.Commit();
                    cn.Close();
                    return r;
                }
            }
            catch {
                sError = "Error al ejecutar proceso P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO";
                myTrans1.Rollback();
                cn.Close();
                return false;
            }
        }

        public decimal MyParse(string value)
        {
            if (Convert.ToDecimal("3.3") == ((decimal)3.3))
            {
                return Convert.ToDecimal(value.Replace(",", "."));
            }
            else
            {
                return Convert.ToDecimal(value.Replace(".", ","));
            }

        }

    }


}
