using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;
using System.Globalization;
using System.Configuration;
using CapaCorreos;
using System.Web.Script.Serialization;

namespace CapaDeDatosFacilito 
{
    public class clsProcedimientosFACILITO : clsConectar
    {
        CultureInfo culture;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public clsProcedimientosFACILITO(string sUser, string sPass, string sHost)
                   : base(sUser, sPass, sHost)
        { }

        //*******FACILITO/FACILITO.aspx
        //*****06/07/2018--
        public DataSet DatosEmpresa(string sTipoPlataforma, string sCodigoSucursal, string sAmbiente, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_EMPRESA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_plataforma", OracleDbType.NVarchar2, 100)).Value = sTipoPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_ambiente", OracleDbType.Decimal)).Value = sAmbiente;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaProductos(string sServicio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PRODUCTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 100)).Value = sServicio;

            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaProductosV3(string sServicio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PRODUCTOS_V3", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 100)).Value = sServicio;

            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaProductosV2(string sServicio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PRODUCTOS_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 100)).Value = sServicio;

            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet Secuencia(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_SECUECIA_FACILITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_secuencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosProductos(string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 100)).Value = sCodigoProducto;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosProductosV2(string sIdProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_PRODUCTO_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2, 100)).Value = sIdProducto;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaTipoProductos(string sCodigoParametro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_TIPO_PROD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_parametro", OracleDbType.NVarchar2, 20)).Value = sCodigoParametro;

            myCMD.Parameters.Add("c_tipo_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //---06/09/2018
        //----Facilito/FACILITO.aspx
        public Boolean GrabarTramaConsulta(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                           string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccion, string sDatoFactura,
                                           string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                           decimal sImpuestos, byte sIndicadorReverso, short sMoneda, string sNombres, string sNumeroContrato,
                                           string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                           string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                           decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                           string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                           string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                           out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                           out string sDireccion, out string sFechaCompensacion,
                                           out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                           out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                           out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                           out string sPVError, out string sError)
        {
            string sExceptionWS = "";
            sPVError = "";
            sError = "";

            // Aqui se cambia para produccion o pruebas
            (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                      sCodigoTerminal, int.Parse(sCodigoTransaccion), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                      sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReverso, sMoneda, sNombres,
                                                      sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                      sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                      sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, 0,

                                                      out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                      out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                      out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                      out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                      out sXmlReplyPagos, out sExceptionWS);

            string sOutIDTramas = "";

            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_FACILITO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
            myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
            myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
            myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
            myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReverso;
            myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
            myCMD.Parameters.Add(new OracleParameter("pv_producto", OracleDbType.NVarchar2)).Value = sProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2)).Value = sCedularuc;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_ret", OracleDbType.NVarchar2)).Value = sCodigoAutorizacionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado", OracleDbType.NVarchar2)).Value = sCodigoResultado;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_pago", OracleDbType.NVarchar2)).Value = sCodPago;
            myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion", OracleDbType.NVarchar2)).Value = sFechaCompensacion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_ret", OracleDbType.NVarchar2)).Value = sFechaTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch", OracleDbType.NVarchar2)).Value = sFechoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_ret", OracleDbType.NVarchar2)).Value = sHoraTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres_ret", OracleDbType.NVarchar2)).Value = sNombresRet;
            myCMD.Parameters.Add(new OracleParameter("pv_producto_ret", OracleDbType.NVarchar2)).Value = sProductoRet;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_ret", OracleDbType.NVarchar2)).Value = sSecuenciaAdquirenteRet;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_ret", OracleDbType.NVarchar2)).Value = SecuenciaSwitchRet;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_type_trn", OracleDbType.NVarchar2)).Value = sTypeTrn;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_ret", OracleDbType.Decimal)).Value = sValorTotalRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_add_ret", OracleDbType.Clob)).Value = sXmlAddRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_data_ret", OracleDbType.Clob)).Value = sXmlDataRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_fact", OracleDbType.Clob)).Value = sXmlFact;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta", OracleDbType.Clob)).Value = sXmlReplyConsulta;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos", OracleDbType.Clob)).Value = sXmlReplyPagos;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = "0";

            OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
            paramterIdTramas.Direction = ParameterDirection.InputOutput;
            paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
                    {
                        sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;

                    }
                }
                else
                {
                    sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //---06/09/2018
        //----Facilito/FACILITO.asp
        public Boolean GrabarTramaPago(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                        string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                        string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                        decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                        string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                        string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                        decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                        string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                        string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                        //*****Datos Auditoria****
                                        string sServicio, string sPlataforma, string sCodigoMaquina, Decimal sCodigoSocio,

                                        //*****Datos Transacciones
                                        string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante, decimal sValorEfectivo,
                                        string sValorCheque, string sObservaciones, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                        string sValorTransaCodDesglose, DataTable dtDinero, DataTable dtSeries,

                                        out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,
                                        //**************************

                                        out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                        out string sDireccion, out string sFechaCompensacion,
                                        out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                        out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                        out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                        out string sOutIDTramas, out string sMensajeErrorWS, out string sPVError, out string sError)
        {
            string sExceptionWS = ""; string sCuentaContable = "";            
            sOutIDTramas = "";
            sMensajeErrorWS = "";
            sPVError = "";
            sError = "";
            sDevFecha = "";
            sDevConcep = "";
            sDevNumeTransaccion = "";

            sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
            sDireccion = ""; sFechaCompensacion = "";
            sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = ""; sMensaje = ""; sNombresRet = "";
            sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = ""; sTerminal = ""; sTypeTrn = "";
            sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = ""; sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

            if(sCedulaPersonaRealizaTransa == null || sCedulaPersonaRealizaTransa.Length == 0)
            {
                sCedulaPersonaRealizaTransa = "0000000000000";
            }


            Boolean r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValorEfectivo;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);

            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);

            paramter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = paramter0.Value.ToString();

            sDevConcep = Convert.ToString(paramter1.Value);

            sDevNumeTransaccion = Convert.ToString(paramter2.Value);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_SERVICIO", OracleDbType.NVarchar2)).Value = sServicio;//--nombre de los servicios
                myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = sPlataforma;
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_REFERENCIA", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;//---se guarda la SECUENCIA_ADQUIERENTE

                OracleParameter paramterAudi = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterAudi.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramterAudi.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterAudi.Value);

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //--GUARDAMOS LA TRAMA DE SALIDA
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_PAGO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
                myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
                myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccionPago;
                myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
                myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
                myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReversoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombresPago;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
                myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2)).Value = sProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
                myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);

                OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
                paramterIdTramas.Direction = ParameterDirection.InputOutput;
                paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                // Aqui se cambia para produccion o pruebas
                /* DESCOMENTAR PARA AMBIENTE PRODUCCION */
                (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                      sCodigoTerminal, int.Parse(sCodigoTransaccionPago), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                      sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReversoPago, sMoneda, sNombres,
                                                      sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                      sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                      sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                      out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                      out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                      out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                      out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                      out sXmlReplyPagos, out sExceptionWS);
                /* DESCOMENTAR PARA AMBIENTE PRODUCCION */


                /* AMBIENTE DE DESARROLLO, COMENTAR PARA PRODUCCION */
                //sCedularuc = "";
                //sCodigoAutorizacionRet = "0000000060091411";
                //sCodigoResultado = "000";
                //sCodPago = "53661011";
                //sComision = 0m;
                //sDireccion = "";
                //sFechaCompensacion = "20181113";
                //sFechaTransaccionRet = "20181113";
                //sFechoraSwitch = "";
                //sHoraTransaccionRet = "032503";
                //sMensaje = "TRANSACCION OK";
                //sNombresRet = "";
                //sProductoRet = "0010781005";
                //sSecuenciaAdquirenteRet = "191";
                //SecuenciaSwitchRet = "237342";
                //sTerminal = "2553255302000001";
                //sTypeTrn = "010005";
                //sValorTotalRet = 0m;
                //sXmlAddRet = "<XML_ADD><RUBRO><LINEA_1>R</LINEA_1><LINEA_2>BANCO DEL PACIFICO S.A.</LINEA_2><LINEA_3>R.U.C. NO. 0990005737001</LINEA_3><LINEA_4>OFICINA MATRIZ</LINEA_4><LINEA_5>DIRECCION: P. ICAZA #200 Y PICHINCHA</LINEA_5><LINEA_6>COD. ACTIVA : REC-3870-0A01-522605</LINEA_6><LINEA_7>IDENTIFICADOR DEUDA:    A0117492</LINEA_7><LINEA_8>CODIGO INSTALACION:     A0117492</LINEA_8><LINEA_9>ESTE  COMPROBANTE NO ES VALIDO PARA EFECTOS TRIBUTARIOS. EL USUARIO DISPONE QUE ETAPA EP  MANTENGA EN CUSTODIA SU COMPROBANTE DE VENTA HASTA QUE SEA RETIRADO EN CUALQUIER VENTANILLA DE LA EMPRESA(CLAUSULA 5TA) DE ACUERDO A RESOLUCION NO. NAC-DGERCG12-00105 DEL SRI PUBLICADA EN REGISTRO OFICIAL NO. 666, LAS INSTITUCIONES FINANCIERAS TIENEN LA  OBLIGATORIEDAD DE EMITIR LOS COMPROBANTES DE VENTAS, RETENCION Y DOCUMENTOS COMPLEMENTARIOS UNICAMENTE  A TRAVES DE  MENSAJE DE DATOS Y FIRMADOS ELECTRONICAMENTE. EL BANCO PONE A SU DISPOSICION LA OPCION DE CONSULTA DOCUMENTOS TRIBUTARIOS EN: WWW.BANCODELPACIFICO.COM INGRESE SU IDENTIFICACION, EL NUMERO DEL DOCUMENTO TRANSACCIONAL, SELECCIONE EL TIPO DE  DOCUMENTO  TRIBUTARIO QUE SE DESEA IMPRIMIR Y RESPALDAR. IDENTIFICACION:9999999999999 TIP</LINEA_9></RUBRO></XML_ADD>";
                //sXmlDataRet = "";
                //sXmlFact = "";
                //sXmlReplyConsulta = "";
                //sXmlReplyPagos = "";
                //sExceptionWS = "";
                /* AMBIENTE DE DESARROLLO, COMENAR PARA PRODUCCION */
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        myTrans.Commit();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWS = sExceptionWS;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                /*myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_FACILITO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
                myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
                myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccionPago;
                myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
                myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
                myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReversoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombresPago;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
                myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2)).Value = sProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
                myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2)).Value = sCedularuc;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_ret", OracleDbType.NVarchar2)).Value = sCodigoAutorizacionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado", OracleDbType.NVarchar2)).Value = sCodigoResultado;
                myCMD.Parameters.Add(new OracleParameter("pv_cod_pago", OracleDbType.NVarchar2)).Value = sCodPago;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion", OracleDbType.NVarchar2)).Value = sFechaCompensacion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_ret", OracleDbType.NVarchar2)).Value = sFechaTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch", OracleDbType.NVarchar2)).Value = sFechoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_ret", OracleDbType.NVarchar2)).Value = sHoraTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = sMensaje;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres_ret", OracleDbType.NVarchar2)).Value = sNombresRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_ret", OracleDbType.NVarchar2)).Value = sProductoRet;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_ret", OracleDbType.NVarchar2)).Value = sSecuenciaAdquirenteRet;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_ret", OracleDbType.NVarchar2)).Value = SecuenciaSwitchRet;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_type_trn", OracleDbType.NVarchar2)).Value = sTypeTrn;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total_ret", OracleDbType.Decimal)).Value = sValorTotalRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_add_ret", OracleDbType.Clob)).Value = sXmlAddRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_data_ret", OracleDbType.Clob)).Value = sXmlDataRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_fact", OracleDbType.Clob)).Value = sXmlFact;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta", OracleDbType.Clob)).Value = sXmlReplyConsulta;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos", OracleDbType.Clob)).Value = sXmlReplyPagos;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);

                OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
                paramterIdTramas.Direction = ParameterDirection.InputOutput;
                paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
                {
                    myTrans.Commit();
                    cn.Close();

                    cn.Open();
                    OracleTransaction myTrans1;
                    OracleCommand myCMD1 = new OracleCommand();
                    myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                    myCMD1.Transaction = myTrans1;
                    myCMD1.Connection = cn;
                    myCMD1.CommandText = "PK_FACILITO.P_ACTUALIZAR_PROCESO_TRAMA";
                    myCMD1.CommandType = CommandType.StoredProcedure;
                    myCMD1.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                    myCMD1.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD1.Parameters.Add(new OracleParameter("pn_id_tramas", OracleDbType.Decimal)).Value = sOutIDTramas;

                    OracleParameter paramterError = myCMD1.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD1, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        myTrans1.Commit();
                        cn.Close();
                    }

                    return r;                    
                }
                else
                {
                    // Aqui se cambia para produccion o pruebas
                    (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                          sCodigoTerminal, int.Parse(sCodigoTransaccionRev), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                          System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), sImpuestos, sIndicadorReversoRev, sMoneda, sNombres,
                                                          sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                          sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                          sValorPagado, sValorSubtotal, sValorTotal, "R", sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                          out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                          out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                          out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                          out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                          out sXmlReplyPagos, out sExceptionWS);
                    if (sExceptionWS.Length == 0)
                    {
                        if (sCodigoResultado != "000")
                        {
                            sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;
                        }
                    }
                    else
                    {
                        sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
                    }

                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }*/
            }
            else
            {
                if (sError.Length != 0)
                {
                    sError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sError;
                }
                if (sPVError.Length != 0)
                {
                    sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sPVError;
                }
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }


        public bool GrabarTramaSalida(string sCodigoSocio, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, string sAbaAdquiriente,
                                    string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccion, string sDatoFactura,
                                    string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                    string sImpuestos, string sIndicadorReverso, string sMoneda, string sNombres, string sNumeroContrato,
                                    string sNumeroFactura, string sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                    string sSbdsUsuario, string sSecuenciaAdquirente, string sSecuenciaSwitch, string sSeguridad, string sServicioBancario,
                                    string sValorPagado, string sValorSubtotal, string sValorTotal, string sTipoTrama, string sEntradaSalida,
                                    string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                    out string sPVError, out string sError)
        {
            bool r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_FACILITO.P_GUARDA_TRAMAS_AUDI_S";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_trace_sw_s", OracleDbType.NVarchar2, 5000)).Value = sTraceSw;
            myCMD.Parameters.Add(new OracleParameter("pv_token_data_s", OracleDbType.NVarchar2, 5000)).Value = sTokenData;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_add_s", OracleDbType.NVarchar2, 5000)).Value = sXMLAdd;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_data_s", OracleDbType.NVarchar2, 5000)).Value = sXMLData;
            myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente_s", OracleDbType.NVarchar2, 5000)).Value = sAbaAdquiriente;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigoAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_s", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_dato_factura_s", OracleDbType.NVarchar2, 5000)).Value = sDatoFactura;
            myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi_s", OracleDbType.NVarchar2, 5000)).Value = sDatosTransaccionOrigi;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch_s", OracleDbType.NVarchar2, 5000)).Value = sFechaHoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sFechaTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sHoraTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pn_impuestos_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sImpuestos, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso_s", OracleDbType.NVarchar2, 5000)).Value = sIndicadorReverso;
            myCMD.Parameters.Add(new OracleParameter("pv_moneda_s", OracleDbType.NVarchar2, 5000)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres_s", OracleDbType.NVarchar2, 5000)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato_s", OracleDbType.NVarchar2, 5000)).Value = sNumeroContrato;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura_s", OracleDbType.NVarchar2, 5000)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pn_operador_s", OracleDbType.NVarchar2, 5000)).Value = sOperador;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_s", OracleDbType.NVarchar2, 5000)).Value = sProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia_s", OracleDbType.NVarchar2, 5000)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_password_s", OracleDbType.NVarchar2, 5000)).Value = sSbdPassword;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario_s", OracleDbType.NVarchar2, 5000)).Value = sSbdsUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sSecuenciaAdquirente, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_switch_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sSecuenciaSwitch, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_seguridad_s", OracleDbType.NVarchar2, 5000)).Value = sSeguridad;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario_s", OracleDbType.NVarchar2, 5000)).Value = sServicioBancario;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorPagado, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorSubtotal, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorTotal, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 5000)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntradaSalida;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;


            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);

            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool GrabarTramaSalidaV2(string sCodigoSocio, string idProducto, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, string sAbaAdquiriente,
                                    string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccion, string sDatoFactura,
                                    string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                    string sImpuestos, string sIndicadorReverso, string sMoneda, string sNombres, string sNumeroContrato,
                                    string sNumeroFactura, string sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                    string sSbdsUsuario, string sSecuenciaAdquirente, string sSecuenciaSwitch, string sSeguridad, string sServicioBancario,
                                    string sValorPagado, string sValorSubtotal, string sValorTotal, string sTipoTrama, string sEntradaSalida,
                                    string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                    out string sPVError, out string sError)
        {
            bool r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_FACILITO.P_GUARDA_TRAMAS_AUDI_S_V2";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_trace_sw_s", OracleDbType.NVarchar2, 5000)).Value = sTraceSw;
            myCMD.Parameters.Add(new OracleParameter("pv_token_data_s", OracleDbType.NVarchar2, 5000)).Value = sTokenData;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_add_s", OracleDbType.NVarchar2, 5000)).Value = sXMLAdd;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_data_s", OracleDbType.NVarchar2, 5000)).Value = sXMLData;
            myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente_s", OracleDbType.NVarchar2, 5000)).Value = sAbaAdquiriente;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigoAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_s", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_dato_factura_s", OracleDbType.NVarchar2, 5000)).Value = sDatoFactura;
            myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi_s", OracleDbType.NVarchar2, 5000)).Value = sDatosTransaccionOrigi;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch_s", OracleDbType.NVarchar2, 5000)).Value = sFechaHoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sFechaTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sHoraTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pn_impuestos_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sImpuestos, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso_s", OracleDbType.NVarchar2, 5000)).Value = sIndicadorReverso;
            myCMD.Parameters.Add(new OracleParameter("pv_moneda_s", OracleDbType.NVarchar2, 5000)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres_s", OracleDbType.NVarchar2, 5000)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato_s", OracleDbType.NVarchar2, 5000)).Value = sNumeroContrato;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura_s", OracleDbType.NVarchar2, 5000)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pn_operador_s", OracleDbType.NVarchar2, 5000)).Value = sOperador;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_s", OracleDbType.NVarchar2, 5000)).Value = sProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia_s", OracleDbType.NVarchar2, 5000)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_password_s", OracleDbType.NVarchar2, 5000)).Value = sSbdPassword;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario_s", OracleDbType.NVarchar2, 5000)).Value = sSbdsUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sSecuenciaAdquirente, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_switch_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sSecuenciaSwitch, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_seguridad_s", OracleDbType.NVarchar2, 5000)).Value = sSeguridad;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario_s", OracleDbType.NVarchar2, 5000)).Value = sServicioBancario;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorPagado, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorSubtotal, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_s", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorTotal, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 5000)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntradaSalida;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = idProducto;


            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);

            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool GuardaTramaEntrada(string sCodigoSocio, string sEntradaSalida, string sCedularuc, string sCodigoAutorizacionRet, string sCodigoResultado, string sCodPago,
                                        string sComision, string sDireccion, string sFechaCompensacion, string sFechaTransaccionRet,
                                        string sFechoraSwitch, string sHoraTransaccionRet, string sMensaje, string sNombresRet, string sProductoRet,
                                        string sSecuenciaAdquirenteRet, string SecuenciaSwitchRet, string sTerminal, string sTypeTrn, string sValorTotalRet,
                                        string sXmlAddRet, string sXmlDataRet, string sXmlFact, string sXmlReplyConsulta, string sXmlReplyPagos,
                                        string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                        string sCodigoAgencia, string sTerminalCoop, string sIDTramas, string sTipoTrama, string sServicioBancario,
                                        
                                       // string sEmail, string nombre, string cedula, string telefono, string nombreProducto, string valorPagado, string ValorTotal, string fecha, string numeroComprobante, string referencia,


                                        out string sPVError, out string sError)
        {
            bool r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_FACILITO.P_GUARDA_TRAMAS_AUDI_E";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntradaSalida;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc_e", OracleDbType.NVarchar2, 5000)).Value = sCedularuc;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_e", OracleDbType.NVarchar2, 5000)).Value = sCodigoAutorizacionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado_e", OracleDbType.NVarchar2, 5000)).Value = sCodigoResultado;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_pago_e", OracleDbType.NVarchar2, 5000)).Value = sCodPago;
            myCMD.Parameters.Add(new OracleParameter("pn_comision_e", OracleDbType.Decimal)).Value = Decimal.TryParse(sComision, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion_e", OracleDbType.NVarchar2, 5000)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion_e", OracleDbType.NVarchar2, 5000)).Value = sFechaCompensacion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sFechaTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch_e", OracleDbType.NVarchar2, 5000)).Value = sFechoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sHoraTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_e", OracleDbType.NVarchar2, 5000)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_e", OracleDbType.NVarchar2, 5000)).Value = sNombresRet;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_e", OracleDbType.NVarchar2, 5000)).Value = sProductoRet;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_e", OracleDbType.Decimal)).Value = Decimal.TryParse(sSecuenciaAdquirenteRet, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_e", OracleDbType.NVarchar2, 5000)).Value = SecuenciaSwitchRet;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_e", OracleDbType.NVarchar2, 5000)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_type_trn_e", OracleDbType.NVarchar2, 5000)).Value = sTypeTrn;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_e", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorTotalRet, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_add_e", OracleDbType.Clob)).Value = sXmlAddRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_data_e", OracleDbType.Clob)).Value = sXmlDataRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_fact_e", OracleDbType.Clob)).Value = sXmlFact;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta_e", OracleDbType.Clob)).Value = sXmlReplyConsulta;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos_e", OracleDbType.Clob)).Value = sXmlReplyPagos;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add(new OracleParameter("pn_id_tramas", OracleDbType.Decimal)).Value = sIDTramas;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;

            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);

            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
                cn.Close();

                //if (sTipoTrama.Equals("P"))
                //{
                //    try
                //    {
                //        Decimal comision = (Decimal.Parse(ValorTotal) - Decimal.Parse(valorPagado)) / 100;
                //        String comisionFinal = comision.ToString("0.00").ToString(new CultureInfo("es-MX"));
                //        String comisionRemplace = comisionFinal.Replace(',', '.');                      



                //        var RUC = ConfigurationManager.AppSettings["RUCEMPRESA"];
                //        var bodysms = $"Cooperativa CREA informa que se ha registrado un pago de servicio Facilito por el valor de: {ValorTotal} gracias por usar CREAmovil";
                //        var body =  "<center><b><big>COOPERATIVA DE AHORRO Y CR&#201;DITO CREA Ldta.</big></b></center>" +
                //                     "<br>" +
                //                    "<center><b>RUC:" + RUC + " </b></center>" +
                //                    "<center><b>COMPROBANTE DE RECAUDACI&#211;N DE: " + nombreProducto + "</b></center>" +
                //                    "<center><b>COMPROBANTE NRO: " + SecuenciaSwitchRet + "</b></center>" +
                //                    "<br>" +
                //                    "<b><br>REFERENCIA: </b>" + referencia +
                //                    "<b><br>NOMBRE: </b>" + nombre +
                //                    "<b><br>C&#201;DULA: </b>" + cedula +
                //                    "<br>" +
                //                    "<b><br>VALOR RECAUDADO: </b>" + valorPagado +
                //                    "<b><br>COMISI&#211;N: </b>" + comisionRemplace +
                //                    "<b><br>TOTAL: </b>" + ValorTotal +
                //                    "<br>" +
                //                    "<b><br>FECHA HORA: </b>" + fecha;
                        
                //        sendMail(sEmail.Trim(),body,sCodigoSocio.ToString(),telefono,bodysms, nombre, nombreProducto);
                //        log.Info("SUCCESS: Envio de mail correctamente al : " + sEmail + " y sms al: "+ telefono +"con el cuerpo: " +body);
                //        log.Info("||nombreProducto||" + nombreProducto + "||numeroComprobante||" + numeroComprobante + "||referencia||" + referencia + "||nombre||" + nombre + "||cedula||" + cedula
                //            + "||valorTotal||" + ValorTotal+ "||SecuenciaSwitchRet||"+ SecuenciaSwitchRet);
                //    }
                //    catch (Exception e) {
                //        log.Info("ERROR: En el envio de mail/sms: " + e.Message);
                //        log.Info("ERROR: En el envio de mail/sms: " + e.StackTrace);
                //    }
                //}
                return r;
            }
            myTrans.Rollback();

            cn.Close();
            return r;
        }

        public bool GuardaTramaEntradaV2(string sCodigoSocio, string idProducto, string sEntradaSalida, string sCedularuc, string sCodigoAutorizacionRet, string sCodigoResultado, string sCodPago,
                                        string sComision, string sDireccion, string sFechaCompensacion, string sFechaTransaccionRet,
                                        string sFechoraSwitch, string sHoraTransaccionRet, string sMensaje, string sNombresRet, string sProductoRet,
                                        string sSecuenciaAdquirenteRet, string SecuenciaSwitchRet, string sTerminal, string sTypeTrn, string sValorTotalRet,
                                        string sXmlAddRet, string sXmlDataRet, string sXmlFact, string sXmlReplyConsulta, string sXmlReplyPagos,
                                        string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                        string sCodigoAgencia, string sTerminalCoop, string sIDTramas, string sTipoTrama, string sServicioBancario,

                                        // string sEmail, string nombre, string cedula, string telefono, string nombreProducto, string valorPagado, string ValorTotal, string fecha, string numeroComprobante, string referencia,


                                        out string sPVError, out string sError)
        {
            bool r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_FACILITO.P_GUARDA_TRAMAS_AUDI_E_V2";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntradaSalida;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc_e", OracleDbType.NVarchar2, 5000)).Value = sCedularuc;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_e", OracleDbType.NVarchar2, 5000)).Value = sCodigoAutorizacionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado_e", OracleDbType.NVarchar2, 5000)).Value = sCodigoResultado;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_pago_e", OracleDbType.NVarchar2, 5000)).Value = sCodPago;
            myCMD.Parameters.Add(new OracleParameter("pn_comision_e", OracleDbType.Decimal)).Value = Decimal.TryParse(sComision, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion_e", OracleDbType.NVarchar2, 5000)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion_e", OracleDbType.NVarchar2, 5000)).Value = sFechaCompensacion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sFechaTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch_e", OracleDbType.NVarchar2, 5000)).Value = sFechoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sHoraTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_e", OracleDbType.NVarchar2, 5000)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_e", OracleDbType.NVarchar2, 5000)).Value = sNombresRet;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_e", OracleDbType.NVarchar2, 5000)).Value = sProductoRet;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_e", OracleDbType.Decimal)).Value = Decimal.TryParse(sSecuenciaAdquirenteRet, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_e", OracleDbType.NVarchar2, 5000)).Value = SecuenciaSwitchRet;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_e", OracleDbType.NVarchar2, 5000)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_type_trn_e", OracleDbType.NVarchar2, 5000)).Value = sTypeTrn;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_e", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorTotalRet, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_add_e", OracleDbType.Clob)).Value = sXmlAddRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_data_e", OracleDbType.Clob)).Value = sXmlDataRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_fact_e", OracleDbType.Clob)).Value = sXmlFact;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta_e", OracleDbType.Clob)).Value = sXmlReplyConsulta;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos_e", OracleDbType.Clob)).Value = sXmlReplyPagos;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add(new OracleParameter("pn_id_tramas", OracleDbType.Decimal)).Value = sIDTramas;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = idProducto;

            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);

            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
                cn.Close();

                //if (sTipoTrama.Equals("P"))
                //{
                //    try
                //    {
                //        Decimal comision = (Decimal.Parse(ValorTotal) - Decimal.Parse(valorPagado)) / 100;
                //        String comisionFinal = comision.ToString("0.00").ToString(new CultureInfo("es-MX"));
                //        String comisionRemplace = comisionFinal.Replace(',', '.');                      



                //        var RUC = ConfigurationManager.AppSettings["RUCEMPRESA"];
                //        var bodysms = $"Cooperativa CREA informa que se ha registrado un pago de servicio Facilito por el valor de: {ValorTotal} gracias por usar CREAmovil";
                //        var body =  "<center><b><big>COOPERATIVA DE AHORRO Y CR&#201;DITO CREA Ldta.</big></b></center>" +
                //                     "<br>" +
                //                    "<center><b>RUC:" + RUC + " </b></center>" +
                //                    "<center><b>COMPROBANTE DE RECAUDACI&#211;N DE: " + nombreProducto + "</b></center>" +
                //                    "<center><b>COMPROBANTE NRO: " + SecuenciaSwitchRet + "</b></center>" +
                //                    "<br>" +
                //                    "<b><br>REFERENCIA: </b>" + referencia +
                //                    "<b><br>NOMBRE: </b>" + nombre +
                //                    "<b><br>C&#201;DULA: </b>" + cedula +
                //                    "<br>" +
                //                    "<b><br>VALOR RECAUDADO: </b>" + valorPagado +
                //                    "<b><br>COMISI&#211;N: </b>" + comisionRemplace +
                //                    "<b><br>TOTAL: </b>" + ValorTotal +
                //                    "<br>" +
                //                    "<b><br>FECHA HORA: </b>" + fecha;

                //        sendMail(sEmail.Trim(),body,sCodigoSocio.ToString(),telefono,bodysms, nombre, nombreProducto);
                //        log.Info("SUCCESS: Envio de mail correctamente al : " + sEmail + " y sms al: "+ telefono +"con el cuerpo: " +body);
                //        log.Info("||nombreProducto||" + nombreProducto + "||numeroComprobante||" + numeroComprobante + "||referencia||" + referencia + "||nombre||" + nombre + "||cedula||" + cedula
                //            + "||valorTotal||" + ValorTotal+ "||SecuenciaSwitchRet||"+ SecuenciaSwitchRet);
                //    }
                //    catch (Exception e) {
                //        log.Info("ERROR: En el envio de mail/sms: " + e.Message);
                //        log.Info("ERROR: En el envio de mail/sms: " + e.StackTrace);
                //    }
                //}
                return r;
            }
            myTrans.Rollback();

            cn.Close();
            return r;
        }

        public void sendMail(string email, string body, string codigoSocio, string cellphone, string textmessage, string nombre, string Producto)
        {
            var subject = ConfigurationManager.AppSettings["emailFacilitoSubject"];
            var title = ConfigurationManager.AppSettings["emailEmovTitle"];
            Correos.sendEmailBackgroundServicios(
                email,
                String.IsNullOrEmpty(subject) ? "Pago de Servicio: " + Producto : subject,
                String.IsNullOrEmpty(title) ? "Comprobante de Recaudaci&oacute;n." : title,
                body,
                codigoSocio,
                cellphone,
                textmessage,
                nombre);
        }

        public DataSet ListaPagos(string sTipoBusqueda, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                  string sCodigoAgencia, string sCodigoServicio, string sCodigoProducto,
                                  string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PAGOS_SERV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_servicio", OracleDbType.NVarchar2, 200)).Value = sCodigoServicio;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaValRecargas(string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_VAL_RECARGA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;

            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaValRecargasV2(string sIdProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_VALOR_RECARGAS_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2, 200)).Value = sIdProducto;

            myCMD.Parameters.Add("c_val_recargas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***03/10/2018
        //***FACILITO/FACILITO.aspx
        public DataSet DatosImpresionComprobante(string sCodigoEmpresa, string sCodigoAdquirente, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_adquirente", OracleDbType.Decimal)).Value = sCodigoAdquirente;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos_empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosMail(string sCodigoAdquiriente, string sCodigoEmpresa, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_ENVIO_CORREO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_adquirente", OracleDbType.NVarchar2, 100)).Value = sCodigoAdquiriente;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.NVarchar2, 100)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("pv_correo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosSocioMail(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_MAIL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigoSocio", OracleDbType.NVarchar2, 100)).Value = sCodigoSocio;

            myCMD.Parameters.Add("pv_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean ActualizarFavorito(string sCodSocio, string sCodProd, string sNumRef, string sDescripcion, string sNumRefN, string sDescripcionN, out string sError, out string sPVError)
        {

            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_MANT_FAVORITOS_PAGOS", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal, 100)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_PRODUCTO", OracleDbType.NVarchar2, 100)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_REFERENCIA", OracleDbType.NVarchar2, 100)).Value = sNumRef;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 100)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_REFERENCIA_N", OracleDbType.NVarchar2, 100)).Value = sNumRefN;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION_N", OracleDbType.NVarchar2, 100)).Value = sDescripcionN;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);

            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

        }

    }
}
