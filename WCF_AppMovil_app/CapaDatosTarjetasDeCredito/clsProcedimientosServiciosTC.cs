using CapaDatos;
using CapaDatosTarjetasDeCredito.Modelos;
using log4net;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito
{
    public class clsProcedimientosServiciosTC : clsConectar
    {
        /**
         * @Author: Adrian Carchipulla
         * Clase que contiene la llamada a los Procedimientos para los servicios de la TC
         */
        CultureInfo culture;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsProcedimientosServiciosTC(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        // ***REGISTRA AVANCE TC
        public Boolean RegistrarAvance(string sAccion, string numIdTarjeta, string valorAvance, string sNumeroAutorizacion, string codigoEmpresa, string codigoSucursal,
                                      string codigoAgencia, string codigoUsuario, string sNombreMaquina, string sEstado, string sObservacionesModifica, string sNumAutoModifica,
                                      string sFormaPago, string plazo, int canal, clsInfoAvancesTC infoAvance, string tasaNominal,

                                      //--DATOS WEB SERVICES
                                      string sUrl, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento,
                                      string sDatos, out clsRespRegistroAvanceTC respAvance, out string sMensajeErrorWebServices,
                                      out string idAvanceCoop, out string sPVError, out string sError, string codigoSocio, out int realizaReverso)
        {
            string sRespuestas, sMensajeError, sEtiqueta;

            Boolean r = false;
            log.Info($"[sAccion] PROCESO REALIZAR AVANCE: {sAccion} \n");
            sPVError = "";
            sError = "";
            idAvanceCoop = "";
            realizaReverso = 0;
            respAvance = new clsRespRegistroAvanceTC();

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sMensajeErrorWebServices = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_TRANSA_AVANCES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = numIdTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = valorAvance;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumeroAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 5)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_modifica", OracleDbType.NVarchar2, 1000)).Value = sObservacionesModifica;
                myCMD.Parameters.Add(new OracleParameter("pv_num_auto_modifica", OracleDbType.NVarchar2)).Value = sNumAutoModifica;

                myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2)).Value = sFormaPago;
                myCMD.Parameters.Add(new OracleParameter("pn_plazo", OracleDbType.Decimal)).Value = plazo;


                OracleParameter paramterID = myCMD.Parameters.Add("pn_id", OracleDbType.Decimal);
                paramterID.Direction = ParameterDirection.Output;


                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_tasa_nominal", OracleDbType.Decimal)).Value = tasaNominal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = canal;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                idAvanceCoop = paramterID.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterID.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //--Tabla de amortizacion
                int aux = 1;
                if (infoAvance != null && infoAvance.tabla.Count > 0)
                {
                    for (int i = 0; i < infoAvance.tabla.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GUARDA_TC_TAB_AMORTIZA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = idAvanceCoop;
                        myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numIdTarjeta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_cuota", OracleDbType.Decimal)).Value = infoAvance.tabla[i].nro;// ds.Tables[0].Rows[i]["NUM_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_cuota", OracleDbType.Decimal)).Value = infoAvance.tabla[i].valorCuota;  //ds.Tables[0].Rows[i]["VALOR_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_interes", OracleDbType.Decimal)).Value = infoAvance.tabla[i].interes; //ds.Tables[0].Rows[i]["INTERES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = infoAvance.tabla[i].capital; //ds.Tables[0].Rows[i]["CAPITAL"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = infoAvance.tabla[i].saldo; //ds.Tables[0].Rows[i]["SALDO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                        myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = "AT";
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = infoAvance.total;
                        myCMD.Parameters.Add(new OracleParameter("pn_total_interes", OracleDbType.Decimal)).Value = infoAvance.totalInteres;
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_solca", OracleDbType.Decimal)).Value = infoAvance.valorSolca;
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(infoAvance.tabla[i].fpago).ToString("dd/MM/yyyy")));


                        OracleParameter paramterErrorTab = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorTab.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorTab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTab.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                //Se elimina tabla amortizacion por REVERSO. Tambien registra auditoria en coopcrea.tc_tabla_amortizacion_auditoria
                if (sEstado.Equals("R"))
                {
                    log.Info($"PROCEDE ELIMINAR TABLA DE AMORTIZACION POR REVERSO. NRO AUTORIZACION: {sNumeroAutorizacion} ID_TARJETA: {numIdTarjeta} \n");
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumeroAutorizacion;
                    myCMD.Parameters.Add(new OracleParameter("pv_id_tarjeta", OracleDbType.NVarchar2)).Value = numIdTarjeta;
                    myCMD.Parameters.Add(new OracleParameter("pv_motivo_reverso", OracleDbType.NVarchar2)).Value = sObservacionesModifica;
                    myCMD.Parameters.Add(new OracleParameter("pn_canal", OracleDbType.Decimal)).Value = canal;

                    OracleParameter paramterErrorTab = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterErrorTab.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorTab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTab.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        r = false;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                log.Info(clsConsumeWSCaptec.LogRequest(codigoSocio, sSoapAccion, sTipoElemento, sDatos, ""));

                //Solo para pruebar y provocar un reverso
                sRespuestas = ""; sMensajeError = ""; sEtiqueta = "";

                //if (sSoapAccion.Equals("GeneraAutorizacion") || sSoapAccion.Equals("ReversaAutorizacion"))
                //{
                //---LLAMADA AL WEB SERVICES DE AVANCES
                (new clsWSCaptec())._ConsumirWebServices(sUrl, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatos, out sRespuestas, out sMensajeError, out sEtiqueta);
                //}

                //if (sSoapAccion.Equals("RegistraAvance"))
                //{
                //    sRespuestas = @"<?xml version=""1.0"" encoding=""ISO-8859-1""?><SOAP-ENV:Envelope SOAP-ENV:encodingStyle=""http://schemas.xmlsoap.org/soap/encoding/"" xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:SOAP-ENC=""http://schemas.xmlsoap.org/soap/encoding/""><SOAP-ENV:Body><ReversaAutorizacionResponse><return xsi:type=""xsd:string"">AUTORIZACION||NO REVERSADA</return></ReversaAutorizacionResponse></SOAP-ENV:Body></SOAP-ENV:Envelope>";

                //}

                log.Info(clsConsumeWSCaptec.LogResponse(codigoSocio, sSoapAccion, sTipoElemento, sRespuestas, sMensajeError));
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuestas.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (sAccion == "GRABAR")
                        {
                            if (words[2] == "AUTORIZADO")
                            {
                                respAvance.mensaje = words[2];
                                respAvance.nroAutorizacion = words[3];

                                myTrans.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = sRespuestas;
                                myTrans.Rollback();
                                cn.Close();
                                return false;
                            }
                        }

                        if (sAccion == "REGISTRAR")
                        {
                            if (words[2] == "PROCESADA")
                            {

                                respAvance.mensaje = words[0];
                                respAvance.nroAutorizacion = words[1];
                                respAvance.estado = words[2];

                                myTrans.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                realizaReverso = 1;
                                sMensajeErrorWebServices = "WS_CAPTEC: " + sRespuestas;
                                //sMensajeErrorWebServices = "WS_CAPTEC: " + "NO PROCESADA"; //Para pruebas, generar reverso
                                myTrans.Rollback();
                                cn.Close();
                                return false;
                            }
                        }

                        if (sAccion == "REVERSO")
                        {
                            if (words[2] == "REVERSADA")
                            {
                                respAvance.nroAutorizacion = words[1];
                                myTrans.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = sRespuestas;
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        r = false;
                        return r;
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuestas;
                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError + " -- " + sAccion;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ***ACTUALIZA AVANCE - FLUJO AVANCES TC
        public Boolean ActualizarAvances(string sAccion, string sID, string sNumeroAutorizacion, string sNumAutoAnula, out string sPVError, out string sError)
        {
            Boolean r = false;
            log.Info($"ACTUALIZA AVANCE, ACCION: {sAccion}. ID_SEQ_AVANCE_COOP: {sID} \n");
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_ACTUALIZA_AVANCES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumeroAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_num_auto_modifica", OracleDbType.NVarchar2)).Value = sNumAutoAnula;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError + " -- " + sAccion;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        // ***REGISTRA DIFERIDOS TC
        public Boolean GuardaDiferidos(string numeroTarjeta, string valorMinimo, string valorTotal, string valorDiferido,
                                  string formaPago, string plazo, string codigoEmpresa, string codigoSucursal, string codigoAgencia,
                                  string codigoUsuario, string codigoMaquina, int canal, clsInfoAvancesTC tablaAmortizacion,

                                  //--DATOS WEB SERVICES
                                  string sURL, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento, string sDatosPago,
                                  out string sMensajeErrorWebServices, out string sMensajeWS, out string sOUTSecuenciaDiferido,
                                  out string sPVError, out string sError, string codigoSocio)
        {
            string sRespuestas, sMensajeError, sEtiqueta;
            sMensajeErrorWebServices = "";
            sOUTSecuenciaDiferido = "";
            sMensajeWS = "";

            Boolean r = false;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensajeErrorWebServices = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_TRANSA_DIFERIDOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_minimo", OracleDbType.Decimal)).Value = valorMinimo;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = valorTotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_diferido", OracleDbType.Decimal)).Value = valorDiferido;
                myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2)).Value = formaPago;
                myCMD.Parameters.Add(new OracleParameter("pn_plazo", OracleDbType.Decimal)).Value = plazo;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = codigoMaquina;

                OracleParameter paramterID = myCMD.Parameters.Add("pn_secuencia_diferido", OracleDbType.Decimal);
                paramterID.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_tasa_nominal", OracleDbType.Decimal)).Value = tablaAmortizacion.tasaNominal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = canal;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOUTSecuenciaDiferido = paramterID.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterID.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                //--Tabla de amortizacion
                int aux = 1;
                if (tablaAmortizacion != null && tablaAmortizacion.tabla.Count > 0)
                {
                    for (int i = 0; i < tablaAmortizacion.tabla.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GUARDA_TC_TAB_AMORTIZA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sOUTSecuenciaDiferido;
                        myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_cuota", OracleDbType.Decimal)).Value = tablaAmortizacion.tabla[i].nro;// ds.Tables[0].Rows[i]["NUM_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_cuota", OracleDbType.Decimal)).Value = tablaAmortizacion.tabla[i].valorCuota;  //ds.Tables[0].Rows[i]["VALOR_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_interes", OracleDbType.Decimal)).Value = tablaAmortizacion.tabla[i].interes; //ds.Tables[0].Rows[i]["INTERES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = tablaAmortizacion.tabla[i].capital; //ds.Tables[0].Rows[i]["CAPITAL"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = tablaAmortizacion.tabla[i].saldo; //ds.Tables[0].Rows[i]["SALDO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = codigoMaquina;
                        myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = "DI";
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = tablaAmortizacion.total;
                        myCMD.Parameters.Add(new OracleParameter("pn_total_interes", OracleDbType.Decimal)).Value = tablaAmortizacion.totalInteres;
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_solca", OracleDbType.Decimal)).Value = tablaAmortizacion.valorSolca;
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(tablaAmortizacion.tabla[i].fpago).ToString("dd/MM/yyyy")));


                        OracleParameter paramterErrorTab = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorTab.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorTab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTab.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                //---LLAMADA AL WEB SERVICES
                log.Info(clsConsumeWSCaptec.LogRequest(codigoSocio, sSoapAccion, sTipoElemento, sDatosPago, ""));
                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatosPago, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    log.Info(clsConsumeWSCaptec.LogResponse(codigoSocio, sSoapAccion, sTipoElemento, sRespuestas, sMensajeError));
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    if (sRespuestas == "TRANSACCION EXITOSA")
                    {
                        myTrans1.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        sMensajeWS = sRespuestas;
                        sError = "ERROR AL PROCESAR DIFERIDO EN CAPTEC: " + sRespuestas + "||TRAMA ENVIADA: " + sDatosPago; //En caso de error al consumir WS Captect
                        myTrans1.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans1.Rollback();
                    cn.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //--PARA GUADAR EL PAGO Y REALIZAR EL PAGO EN CAPTEC
        public Boolean GuardarPagosTarjeta(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sIdTarjeta, string numTarCredEnmascarada,
                                           string sValorPago, string sNombreMaquina, int canal, string motivoPago, string sCodigoSocio,

                                   //--DATOS WEB SERVICES
                                   string sURL, string sUsuario, string sContraseña, string sDatosPago, out string sMensaje, out string sMensajeErrorWebServices,
                                   out string sOUTRespuestaPago, out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            sPVError = "";
            sError = "";
            sMensajeErrorWebServices = "";
            sMensaje = "";
            sOUTRespuestaPago = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_PAGOS_TARCRED";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sIdTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorPagoTar", OracleDbType.Decimal)).Value = sValorPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = canal;
                myCMD.Parameters.Add(new OracleParameter("pv_motivo_pago", OracleDbType.NVarchar2)).Value = motivoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_num_tarjeta_enmascarada", OracleDbType.NVarchar2)).Value = numTarCredEnmascarada;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                log.Info(clsConsumeWSCaptec.LogRequest(sCodigoSocio, "RegistraPago", "pago", sDatosPago, ""));
                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, "RegistraPago", "pago", sDatosPago, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    log.Info(clsConsumeWSCaptec.LogResponse(sCodigoSocio, "RegistraPago", "pago", sRespuesta, sMensajeError));
                    sOUTRespuestaPago = sRespuesta;
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (words[3] == "CORRECTO")
                        {
                            sMensaje = sRespuesta;
                            myTrans.Commit();
                            cn.Close();
                            return r;
                        }
                        else
                        {
                            sMensajeErrorWebServices = sRespuesta;
                            //log.Info("|SOCIO: " + sCodigoSocio + " |ERROR: WS PAGO CAPTEC |DESCRIPCION: " + sMensajeErrorWebServices + "\n\n");
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuesta;
                        //log.Info("|SOCIO: " + sCodigoSocio + " |ERROR: CONSUMIR WS PAGO CAPTEC |DESCRIPCION: " + sMensajeErrorWebServices + "\n\n");
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sMensajeError;
                    log.Info("|SOCIO: " + sCodigoSocio + " |ERROR: CONSUMIR WS PAGO CAPTEC |DESCRIPCION: " + sMensajeErrorWebServices + "\n\n");
                    myTrans.Rollback();
                    cn.Close();
                    return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--SE OBTIENES LOS DATOS DE LA TC PARA VALIDAR LA FECHA DE EXPIRACION
        public DataSet ConsultaFechaExpiracionTC(string codigoSocio, string codigoEmpresa, string idTarjeta, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTIENE_FEXPIRACION_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_TARJETA", OracleDbType.NVarchar2, 500)).Value = idTarjeta;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ***OBTIENE LA TABLA DE SERVICIOS DIFERENCIADO PARA TC
        public string ObtenerTablaServiciosDiferenciadosTC(int codigo, out string sPVError, out string sError)
        {
            string contrato = string.Empty;

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_HTML", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DOC", OracleDbType.Decimal)).Value = codigo;

            myCMD.Parameters.Add("C_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0 && dt.Tables[0].Rows.Count > 0)
            {
                contrato = dt.Tables[0].Rows[0]["contrato"].ToString();
            }

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
            return contrato;
        }

        // ***OBTIENE EL LISTADO DE PAISES
        public DataSet ObtenerListadoPaises(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_PAISES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        // ***OBTIENE LOS MOVIMIENTOS DE TC POR UN RANGO DE FECHAS
        public DataSet ObtenerMovimientosTC(string finicio, string ffinal, string codigoSocio, out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_MOVIMIENTOS_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet ObtieneCicloFacturacion(string anio, string mes, out string sError)
        {
            DataSet ds = null;
            sError = "";
            var query = @"SELECT * FROM coopcrea.tc_ciclo_facturacion WHERE tcic_aniocierre = :anio AND tcic_mescierre = :mes";
            try
            {
                OracleCommand cmd = new OracleCommand()
                {
                    Connection = cn,
                    CommandText = query,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                cmd.Parameters.Add(":anio", OracleDbType.NVarchar2, anio, ParameterDirection.Input);
                cmd.Parameters.Add(":mes", OracleDbType.NVarchar2, mes, ParameterDirection.Input);
                ds = DevolverDataSet(cmd, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros del ciclo de facturación";
                    }
                }

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        //--Para obtener los datos del Avance
        public DataSet ObtenerDatosReversoAvance(string numeroAutorizacion, string idTarjeta, out string sError)
        {
            DataSet ds = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        *
                                    FROM
                                        coopcrea.tc_transa_avances
                                    WHERE
                                            numero_autorizacion = :numero_autorizacion
                                        AND id_numero_tarjeta = :id_tarjeta
                                        AND estado = 'P' ",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_autorizacion", OracleDbType.NVarchar2, numeroAutorizacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":id_tarjeta", OracleDbType.NVarchar2, idTarjeta, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);
                return ds;
            }
            catch (Exception ex)
            {
                sError = "EXCEPCION: " + ex.ToString();
                return ds;
            }
        }

        //--Para validar si el avance ya fue reversado
        public bool ValidarReversoAvance(string numeroAutorizacion, string idTarjeta, out string sError)
        {
            bool existReverso = false;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        *
                                    FROM
                                        coopcrea.tc_transa_avances
                                    WHERE
                                            numero_autorizacion = :numero_autorizacion
                                        AND id_numero_tarjeta = :id_tarjeta
                                        AND estado = 'R' ",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_autorizacion", OracleDbType.NVarchar2, numeroAutorizacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":id_tarjeta", OracleDbType.NVarchar2, idTarjeta, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        existReverso = true;
                    }
                }

                return existReverso;
            }
            catch (Exception ex)
            {
                existReverso = false;
                sError = "EXCEPCION: " + ex.ToString();
                return existReverso;
            }
        }

        //--Para obtener listado de la parametrización de plazos por rango de montos
        public DataSet ObtenerPlazosPorMonto(out string sError)
        {
            DataSet ds = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"select * from coopcrea.tc_plazo_monto_diferido where estado = 1 order by id_monto_plazo ",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No existe parametrización de plazos por monto.";
                    }
                }

            }
            catch (Exception ex)
            {
                sError = "EXCEPCION: " + ex.ToString();
            }

            return ds;
        }
    }
}
