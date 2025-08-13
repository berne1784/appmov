using CapaDatos;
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

namespace CapaDeDatosCommons
{
    public class clsProcedimientosCommons : clsConectar
    {
        CultureInfo culture;
        public clsProcedimientosCommons(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        public DataSet ConsultaParemetroSistema(string idPametro, string codigoEmpresa, string codigoCanal, string codigoProducto, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_CONSULTA_PARAMETRO_SISTEMA_POR_CANAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.NVarchar2, 50)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_PARAMETRO_SISTEMA", OracleDbType.NVarchar2, 50)).Value = idPametro;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CANAL", OracleDbType.NVarchar2, 50)).Value = codigoCanal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.NVarchar2, 50)).Value = codigoProducto;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--Si el modo debito es 1: Pago mínimo, 2: Pago total
        public DataSet ConsultaModoDebitoTC(string codigoSocio, string codigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_OBTENER_TIPO_PAGOTC_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal, 50)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal, 50)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ***Historico Tipo Pago TC
        public Boolean ActualizarTipoPagoTC(string codigoSocio, string codigoTipoPago, out string sPVError, out string sError)
        {
            Boolean r = false;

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
                myCMD.CommandText = "PK_SERVICIOS_WEB2.P_ACTUALIZAR_TIPO_PAGOTC_SOCIO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.NVarchar2, 10)).Value = codigoTipoPago;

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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        // ***ACTUALIZA TIPO DE PAGO TC - 1: Pago mínimo, 2: Pago total
        public Boolean MantHistoricoTipoPagoTC(string codigoSocio, string codigoTipoPago, string dispositivo, int codigoCanal, int modificaTipoPago, out string sPVError, out string sError)
        {
            Boolean r = false;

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
                myCMD.CommandText = "PK_SERVICIOS_WEB2.P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Int64)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.NVarchar2, 5)).Value = codigoTipoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 1000)).Value = dispositivo;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Int16)).Value = codigoCanal;
                myCMD.Parameters.Add(new OracleParameter("pn_modifica_tipo_pago", OracleDbType.Int16)).Value = modificaTipoPago;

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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //--Si el modo debito es 1: Pago mínimo, 2: Pago total
        public DataSet ConsultaInformacionSocioContrato(string identificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_INFORMACION_CONTRTO_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA", OracleDbType.NVarchar2, 100)).Value = identificacion;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        /**
         * Metodo para parametrizar nuevos cupos dentro de los canales electronicos
         * @return boolean
         **/
        public Boolean ActualizarCupos(int codigoSocio, int intValue, int extValue, int numeroCuenta, out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_REGISTRO_CUPOS_CANALES_ELECTRONICOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CUPO_INTERNAS", OracleDbType.Decimal)).Value = intValue;
            myCMD.Parameters.Add(new OracleParameter("PN_CUPO_EXTERNAS", OracleDbType.Decimal)).Value = extValue;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numeroCuenta;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (sPVError.Length == 0)
            {
                cn.Close();
                return true;
            }

            return false;
        }

        /**
         * Metodo para crear nuevos cupos dentro de los canales electronicos
         * @return boolean
         **/
        public Boolean CrearCupos(string codigoSocio, int codigoServicio, string numeroCuenta, int cupoMaximo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_CREAR_CUPO_CANALES_ELECTRONICOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SERVICIO", OracleDbType.Decimal)).Value = codigoServicio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CUPO_MAXIMO", OracleDbType.Decimal)).Value = cupoMaximo;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (sPVError.Length == 0)
            {
                cn.Close();
                return true;
            }

            return false;
        }

        /**
         * Metodo para registrar las configuracionesde montos
         * @return boolean
         **/
        public Boolean RegistrarConfiguracionCupos(int codigoSocio, int idcanal, string informacionDisp, string modeloDis,
            string ip, string uuid, int montoInt, int montoExt, int numeroCuenta, string sistemaOperativo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_REGISTRO_CONFIGURACION_CUPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_CANAL", OracleDbType.NVarchar2)).Value = idcanal;
            myCMD.Parameters.Add(new OracleParameter("PV_INFORMACION_DISPOSITIVO", OracleDbType.NVarchar2)).Value = informacionDisp;
            myCMD.Parameters.Add(new OracleParameter("SISTEMA_OPERATIVO", OracleDbType.NVarchar2)).Value = sistemaOperativo;
            myCMD.Parameters.Add(new OracleParameter("PV_MODELO_DISPOSITIVO", OracleDbType.NVarchar2)).Value = modeloDis;
            myCMD.Parameters.Add(new OracleParameter("PV_IP_DISPOSITIVO", OracleDbType.NVarchar2)).Value = ip;
            myCMD.Parameters.Add(new OracleParameter("PV_UUID_DISPOSITIVO", OracleDbType.NVarchar2)).Value = uuid;
            myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TRANSFERENCIA_INTERNA", OracleDbType.Decimal)).Value = montoInt;
            myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TRANSFERENCIA_EXTERNA", OracleDbType.Decimal)).Value = montoExt;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numeroCuenta;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (sPVError.Length == 0)
            {
                cn.Close();
                return true;
            }

            return false;
        }

        // Proceso para guardar 
        public bool GuardarCreditoSamrtFlujoSocio(string codigoSocio, string codigoEmpresa, string numeroCredito, string pasoCredito,
                string condicionCredito, string subCondicionCredito, string referenciaCredito, string respuestaCondicion, string errorCondicion, string canal,
                out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_GUARDAR_CRED_SMART_AUDITORIA_FLUJO_SOCIO", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CREDITO", OracleDbType.NVarchar2)).Value = numeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_PASO_CREDITO", OracleDbType.NVarchar2)).Value = pasoCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_CONDICION_CREDITO", OracleDbType.NVarchar2)).Value = condicionCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_SUBCONDICION_CREDITO", OracleDbType.NVarchar2)).Value = subCondicionCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_REFERENCIA_CREDITO", OracleDbType.NVarchar2)).Value = referenciaCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_RESPUESTA_CONDICION", OracleDbType.NVarchar2)).Value = respuestaCondicion;
            myCMD.Parameters.Add(new OracleParameter("PV_ERROR_CONDICION", OracleDbType.NVarchar2)).Value = errorCondicion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CANAL", OracleDbType.NVarchar2)).Value = canal;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet ConsultaDatosCreditosPreAprobado(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_DATOS_CREDITOS_PREAPROBADO_MASIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // Proceso para guardar 
        public bool GuardarCreditoSamrtMasivoFlujoSocio(string codigoSocio, string cedulaSocio, string codigoAgencia, string nombreAgencia,
                string nombreSocio, string certificadosAportacion, string informacionSocio, string consultaEquifax, string scoreEquifaxTics, string segmentacionEquifaxTics, string informacionContacto,
                string trabajoActual, string analisisModeloSocio, string datosProductoSocio, string montoMinimo, string montoMaximo, string plazoMeseMaximo,
                string tasaInteres, string capacidadPago, string capacidadEndeudamiento, string esAprobado, string mensajeAnalisis, string veredictoCredito,
                string cumpleRequisitos, string mensajeCumple, string dataVeredicto, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDA_ANALISIS_MASIVO_CREDITO_SMART", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_SOCIO", OracleDbType.NVarchar2)).Value = cedulaSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = "1";
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_AGENCIA", OracleDbType.NVarchar2)).Value = nombreAgencia;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_SOCIO", OracleDbType.NVarchar2)).Value = nombreSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CERTIFICADOS_APORTACION", OracleDbType.NVarchar2)).Value = certificadosAportacion;
            myCMD.Parameters.Add(new OracleParameter("PV_INFORMACION_SOCIO", OracleDbType.NVarchar2)).Value = informacionSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CONSULTA_EQUIFAX", OracleDbType.NVarchar2)).Value = consultaEquifax;
            myCMD.Parameters.Add(new OracleParameter("PV_SCORE_EQUIFAX_TICS", OracleDbType.NVarchar2)).Value = scoreEquifaxTics;
            myCMD.Parameters.Add(new OracleParameter("PV_SEGENTACION_EQUIFAX_TICS", OracleDbType.NVarchar2)).Value = segmentacionEquifaxTics;
            myCMD.Parameters.Add(new OracleParameter("PV_INFORMACION_CONTACTO", OracleDbType.NVarchar2)).Value = informacionContacto;
            myCMD.Parameters.Add(new OracleParameter("PV_TRABAJO_ACTUAL", OracleDbType.NVarchar2)).Value = trabajoActual;
            myCMD.Parameters.Add(new OracleParameter("PV_ANALISIS_MODELO_SOCIO", OracleDbType.NVarchar2)).Value = analisisModeloSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_DATOS_PRODUCTO_SOCIO", OracleDbType.NVarchar2)).Value = datosProductoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_MONTO_MINIMO", OracleDbType.NVarchar2)).Value = montoMinimo;
            myCMD.Parameters.Add(new OracleParameter("PV_MONTO_MAXIMO", OracleDbType.NVarchar2)).Value = montoMaximo;
            myCMD.Parameters.Add(new OracleParameter("PV_PLAZO_MESES_MAXIMO", OracleDbType.NVarchar2)).Value = plazoMeseMaximo;
            myCMD.Parameters.Add(new OracleParameter("PV_TASA_INTERES", OracleDbType.NVarchar2)).Value = tasaInteres;
            myCMD.Parameters.Add(new OracleParameter("PV_CAPACIDAD_PAGO", OracleDbType.NVarchar2)).Value = capacidadPago;
            myCMD.Parameters.Add(new OracleParameter("PV_CAPACIDAD_ENDEUDAMIENTO", OracleDbType.NVarchar2)).Value = capacidadEndeudamiento;
            myCMD.Parameters.Add(new OracleParameter("PV_ES_APROBADO", OracleDbType.NVarchar2)).Value = esAprobado;
            myCMD.Parameters.Add(new OracleParameter("PV_MENSAJE_ANALISIS", OracleDbType.NVarchar2)).Value = mensajeAnalisis;
            myCMD.Parameters.Add(new OracleParameter("PV_VEREDICTO_CREDITO", OracleDbType.NVarchar2)).Value = veredictoCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_CUMPLE_REQUISITOS", OracleDbType.NVarchar2)).Value = cumpleRequisitos;
            myCMD.Parameters.Add(new OracleParameter("PV_MENSAJE_NOCUMPLE", OracleDbType.NVarchar2)).Value = mensajeCumple;
            myCMD.Parameters.Add(new OracleParameter("PV_DATA_VEREDICTOS", OracleDbType.NVarchar2)).Value = dataVeredicto;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        //--Login de Usuario de Aplicacion para consumir ENDPOINTS del BACK APP
        public DataSet LoginUsuarioAplicacion(string sUsuario, string sRol, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREA_SERVICIOS.P_OBTENER_USUARIO_APLICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_USUARIO", OracleDbType.NVarchar2, 50)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_ROL", OracleDbType.NVarchar2, 50)).Value = sRol;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet FormasPago(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTAFORMASPAGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS_FORMA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--Ejecuta SQL
        public DataSet ObtenerDocumentosBase64(string sql, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select * from cred_documento_credito_linea where num_credito IN (
                                    '194580',
                                    '194583',
                                    '194585',
                                    '194586',
                                    '194587',
                                    '194588',
                                    '194589',
                                    '194590',
                                    '194591',
                                    '194593',
                                    '194594',
                                    '194595',
                                    '194596',
                                    '194598',
                                    '194599',
                                    '194600',
                                    '194603',
                                    '194604',
                                    '194605',
                                    '194606',
                                    '194607',
                                    '194608',
                                    '194609',
                                    '194610',
                                    '194611',
                                    '194612',
                                    '194614',
                                    '194616',
                                    '194617',
                                    '194618',
                                    '194619',
                                    '194620',
                                    '194623',
                                    '194625',
                                    '194626',
                                    '194627',
                                    '194628',
                                    '194629',
                                    '194630',
                                    '194632',
                                    '194634',
                                    '194635',
                                    '194636',
                                    '194637',
                                    '194638',
                                    '194640',
                                    '194641',
                                    '194642',
                                    '194643',
                                    '194644',
                                    '194645',
                                    '194646',
                                    '194647',
                                    '194648',
                                    '194649',
                                    '194650',
                                    '194651',
                                    '194652',
                                    '194654',
                                    '194662',
                                    '194665',
                                    '194670',
                                    '194673',
                                    '194675',
                                    '194676',
                                    '194677',
                                    '194679',
                                    '194681',
                                    '194684',
                                    '194686',
                                    '194687',
                                    '194689',
                                    '194697',
                                    '194699',
                                    '194700',
                                    '194701',
                                    '194702',
                                    '194704')
                                    AND COD_DOCUMENTO IN ('1','3') order by num_credito";

            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        //07/12/2017
        //******Documentologia/Documentacion.aspx
        public Boolean GuardarDocumentos(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                         string sCodigoSocio, string sNumeroOperacion, byte[] sImagenDocumento, string sCodigoEmpresa,
                                         string sCodigoUsuario, string sNombreArchivo, string sAccion, string sFechaVigenia,
                                         string sObservaciones, string sCodigoAdicional, string sNumeroImagenIput, out string sNumeroImagenOut,
                                         out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_GRABAR_DOCUMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion", OracleDbType.Decimal)).Value = sNumeroOperacion;//**mismo codigo del socio cuando es desde Información de Socio, cuando es desde Crédito tiene que ir el número de crédito. 
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob, ParameterDirection.Input)).Value = sImagenDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_archivo", OracleDbType.NVarchar2, 500)).Value = sNombreArchivo;//***GRABAR ELIMINAR
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;//***GRABAR ELIMINAR

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenia).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_adicional", OracleDbType.NVarchar2, 20)).Value = sCodigoAdicional;

            OracleParameter paramterNumeroIMG = myCMD.Parameters.Add("pn_numero_imagen", OracleDbType.Decimal, 200);
            paramterNumeroIMG.Direction = ParameterDirection.InputOutput;
            paramterNumeroIMG.Value = new OracleDecimal(Decimal.TryParse(sNumeroImagenIput, out sDecimal) ? sDecimal : -1);

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sNumeroImagenOut = paramterNumeroIMG.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroIMG.Value.ToString();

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

        public DataSet DatosMasivoCreditoSmart(string fecha, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.p_datos_masivo", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2, 100)).Value = fecha;

            myCMD.Parameters.Add("c_datos_masivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet EjecutarSql(string sSql, OracleParameter[] parameters, out string sError)
        {
            using (OracleCommand myCMD = new OracleCommand(sSql, cn))
            {
                myCMD.CommandType = CommandType.Text;
                myCMD.BindByName = true;

                // Añadir parámetros de forma segura
                if (parameters != null)
                {
                    myCMD.Parameters.AddRange(parameters);
                }

                // Ejecutar el comando y devolver el DataSet
                return DevolverDatasetFunciones(myCMD, out sError);
            }
        }

        public DataSet GetCredencialesProducto(int ambiente, int producto, out string sError)
        {
            DataSet credenciales = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT * FROM coopcrea.productos_credenciales WHERE id_producto = :producto AND ambiente = :ambiente",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":PRODUCTO", OracleDbType.Decimal, producto, ParameterDirection.Input);
                myCMD.Parameters.Add(":AMBIENTE", OracleDbType.Decimal, ambiente, ParameterDirection.Input);

                credenciales = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (credenciales.Tables[0].Rows.Count == 0)
                    {
                        sError = $"No se encontrarón credenciales para el producto {producto}. Revisar la parametrización de credenciales.";
                    }
                }

                return credenciales;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return credenciales;
            }
        }
    }
}




