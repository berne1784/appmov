using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Globalization;

namespace CapaDeDatosExtremeMediator
{
    public class clsConsultaDBem: clsConectar
    {
        CultureInfo culture;
        public clsConsultaDBem(string sUser, string sPass, string sHost)
           : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }
        /**
         * Obtiene datos de comisicion
         */
        public DataSet Cuentas(string pn_codigo_ip, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CUENTAS", cn);
            
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_canal", OracleDbType.Decimal)).Value = "5";

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = pn_codigo_ip;

            myCMD.Parameters.Add("C_DATOS_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        
        /**
       * obtiene los datos para contabiliadad
       */
        public DataSet ContabiliadAPP(string pn_codigo_ip, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CONTA_APP", cn);
            
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = pn_codigo_ip;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        /**
     * obtiene los datos para contabiliadad
     */
        public DataSet ContabiliadIncentivos(string pn_codigo_ip, string pn_configuracion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_INCENTIVOS", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = pn_codigo_ip;
            myCMD.Parameters.Add(new OracleParameter("pn_codConfigura", OracleDbType.Decimal)).Value = pn_configuracion;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet Secuencia(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_SECUENCIA", cn);
        
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_entidad", OracleDbType.NVarchar2)).Value = sEntidad;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet InfoEntidad(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_ENTIDADES_ID", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.NVarchar2)).Value = sEntidad;

            myCMD.Parameters.Add("C_DATOS_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet getSecuencialTransaRecaudacion(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_SEQ_PAGO_TRANSA_RECAUDACION", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet getNumeroComprobanteEM(string entidad, string codConfiguracion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_NUMCOMPROBANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_entidad", OracleDbType.Decimal)).Value = entidad;
            myCMD.Parameters.Add(new OracleParameter("pn_codConfigura", OracleDbType.Decimal)).Value = codConfiguracion;
            myCMD.Parameters.Add("C_NUM_COMPRO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ProductosEntidad(string sCodigoEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTA_PRODUCTOS_ENTIDAD", cn);
            
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.Decimal)).Value = sCodigoEntidad;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ListarFavoritos(string codigoSocio, string codigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_CONSULTA_FAVORITOS_PAGOS", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = codigoProducto;

            myCMD.Parameters.Add("C_FAVORITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean MantinimientoFavoritos(string codigoFavSocio, string codigoSocio, string codigoProducto, string numSecuencia, string descripcion, string opcion, out string sPVError, out string sError)
        {
            cn.Open();

            OracleTransaction myTrans;

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_MANT_FAVORITOS_PAGOS", cn);

            myCMD.Transaction = myTrans;
            
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_FAV_SOCIO", OracleDbType.Decimal)).Value = codigoFavSocio;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2)).Value = codigoProducto;
            
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_REFERENCIA", OracleDbType.NVarchar2)).Value = numSecuencia;
            
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = descripcion;
            
            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2)).Value = opcion;
            
            OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet tramaCisnergia(string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CISNERGIA_OFICINA_CAJA_EXTERNA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet obtenerFecha(string codigo, string fechaReal, out string sfechaSistema, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_CAMBIO_FECHA_PAGO_CONTABLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.NVarchar2, 10)).Value = codigo;
            myCMD.Parameters.Add(new OracleParameter("pn_fecha", OracleDbType.NVarchar2, 10)).Value = fechaReal;

            OracleParameter sFechaSistema = myCMD.Parameters.Add("pv_fechaSistema", OracleDbType.NVarchar2, 200);
            sFechaSistema.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sfechaSistema = sFechaSistema.Value.ToString().ToUpper().Equals("NULL") ? "" : sFechaSistema.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        public DataSet MantinimientoAuditoriaPuntos(string servcio, string plataforma, string maquina, string codsocio, string numcuenta, string codprod, string secpago, string referencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_INCENTIVOS.P_GUARDA_AUDITORIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_SERVICIO", OracleDbType.NVarchar2)).Value = servcio;

            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = plataforma;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2)).Value = maquina;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codsocio;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numcuenta;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = codprod;

            myCMD.Parameters.Add(new OracleParameter("PV_SECUENCIA_PAGO", OracleDbType.NVarchar2)).Value = secpago;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_REFERENCIA", OracleDbType.NVarchar2)).Value = referencia;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet MantinimientoAuditoriaPuntosError(string error, string identificacion, string plataforma, string maquina, string codsocio, string numcuenta, string secpago, string referencia, out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_INCENTIVOS.P_GUARDA_AUDITORIA_ERROR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_SECUENCIA_PAGO", OracleDbType.NVarchar2)).Value = secpago;

            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION_ERROR", OracleDbType.NVarchar2)).Value = error;

            myCMD.Parameters.Add(new OracleParameter("PV_IDENTIDAD", OracleDbType.NVarchar2)).Value = identificacion;

            myCMD.Parameters.Add(new OracleParameter("PV_DISPOSITIVO", OracleDbType.NVarchar2)).Value = maquina;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codsocio;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numcuenta;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_REFERENCIA", OracleDbType.NVarchar2)).Value = referencia;

            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "X";

            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = plataforma;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet MantinimientoAuditoriaTranviaError(string error, string identificacion, string plataforma, string maquina, string codsocio, string numcuenta, string secpago, string referencia, out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_TRANVIA.P_GUARDA_AUDITORIA_ERROR", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_SECUENCIA_PAGO", OracleDbType.NVarchar2)).Value = secpago;

            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION_ERROR", OracleDbType.NVarchar2)).Value = error;

            myCMD.Parameters.Add(new OracleParameter("PV_IDENTIDAD", OracleDbType.NVarchar2)).Value = identificacion;

            myCMD.Parameters.Add(new OracleParameter("PV_DISPOSITIVO", OracleDbType.NVarchar2)).Value = maquina;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codsocio;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numcuenta;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_REFERENCIA", OracleDbType.NVarchar2)).Value = referencia;

            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "X";

            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = plataforma;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet agregarpagoTranvia(string tarifas,string numeroTicket, string total, string estado, string dataTranvia, 
            string fechaRegistro, string fechaInicio, string fechaFin, string tramaQr, string mensaje, string codigoSocio, string numeroTransaccion, string Id_transaccion_Municipio, string Id_transaccion_ifi,string Id_transaccion_municipio_ticket, out string sPVError, out string sError, out string id)
        {

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_GUARDA_BOLETO_TRANVIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("CODIGO_TRANVIA_MUNICIPIO", OracleDbType.NVarchar2)).Value = Id_transaccion_Municipio;
            myCMD.Parameters.Add(new OracleParameter("CODIGO_TRANVIA_IFI", OracleDbType.NVarchar2)).Value = Id_transaccion_ifi;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_TICKET", OracleDbType.Decimal)).Value = numeroTicket;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = total;
            myCMD.Parameters.Add(new OracleParameter("PB_ESTADO", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("PV_DATA", OracleDbType.NVarchar2)).Value = dataTranvia;
            myCMD.Parameters.Add(new OracleParameter("TRAMA_TICKETS", OracleDbType.NVarchar2)).Value = tarifas;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_HORA_REGISTRO", OracleDbType.NVarchar2)).Value = fechaRegistro;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_HORA_INICIO_VIGENCIA", OracleDbType.NVarchar2)).Value = fechaInicio;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_HORA_FIN_VIGENCIA", OracleDbType.NVarchar2)).Value = fechaFin;
            myCMD.Parameters.Add(new OracleParameter("PV_TRAMA_QR", OracleDbType.NVarchar2)).Value = tramaQr;
            myCMD.Parameters.Add(new OracleParameter("PV_MENSAJE", OracleDbType.NVarchar2)).Value = mensaje;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_TRANSCACCION", OracleDbType.Decimal)).Value = numeroTransaccion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_TRANVIA_MUNICIPIO_TICKET", OracleDbType.Decimal)).Value = numeroTransaccion;
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            OracleParameter paramterId = myCMD.Parameters.Add("PN_ID", OracleDbType.Decimal);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            id = paramterId.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterId.Value.ToString();

            return dt;
        }

        public DataSet ConsultaTranssaccionesTRanvia(string codSocio, string flag, out string sPVError, out string sError)
        {
            sPVError = "";

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_LISTAR_TRANVIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_FLAG", OracleDbType.Decimal)).Value = flag;           
            myCMD.Parameters.Add(new OracleParameter("Respuesta_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet AuditoriaPagosExtreme(string tipo_servicio, string codigo_servicio, string error_log,string procedimiento,string trama, string codigo_movimiento, out string sError, out string sPVError)
        {

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_TRANVIA_PAGOS_ERROR_LOGS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TRAMA", OracleDbType.Decimal)).Value = codigo_movimiento;
            myCMD.Parameters.Add(new OracleParameter("PV_TRAMA", OracleDbType.NVarchar2)).Value = trama;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_SERVICIO", OracleDbType.NVarchar2)).Value = tipo_servicio;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SERVICIO", OracleDbType.NVarchar2)).Value = codigo_servicio;
            myCMD.Parameters.Add(new OracleParameter("PV_ERROR_LOG", OracleDbType.NVarchar2)).Value = error_log;
            myCMD.Parameters.Add(new OracleParameter("PV_PROCEDIMIENTO", OracleDbType.NVarchar2)).Value = procedimiento;
            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet agregarpagoTranviaDetalle(string id_tarifa, string valor_unitario, string valor_total, string cantidad, string descripcion,string id_compra, out string sError, out string sPVError)
        {

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_GUARDA_DET_BOLETO_TRANVIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_ID_TARIFA", OracleDbType.Decimal)).Value = id_tarifa;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_UNITARIO", OracleDbType.Decimal)).Value = valor_unitario;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TOTAL", OracleDbType.Decimal)).Value = valor_total;
            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = cantidad;
            myCMD.Parameters.Add(new OracleParameter("PN_DESCRIPCION", OracleDbType.NVarchar2)).Value = descripcion;
            myCMD.Parameters.Add(new OracleParameter("PN_ID_COMPRA_BOLETOS", OracleDbType.Decimal)).Value = id_compra;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet deudaSocio(string codSocio, out string sPVError, out string sError)
        {
            sPVError = "";

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.DEUDAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codSocio;
            myCMD.Parameters.Add(new OracleParameter("Respuesta_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }


        public DataSet updateSocioDeuda(string numCredito,string parametro,  out string sPVError, out string sError)
        {
            sPVError = "";

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.UPCREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = numCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_FLAG", OracleDbType.Decimal)).Value = parametro;
            myCMD.Parameters.Add(new OracleParameter("Respuesta_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet diasmaximocompaBoletosPromo(string codigo_socio, out string boletos, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_TOTAL_BOLETOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = codigo_socio;
            OracleParameter paramterDias = myCMD.Parameters.Add("Pn_NumeroBoletos", OracleDbType.Decimal);
            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;
            paramterDias.Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            boletos = paramterDias.Value.ToString().ToUpper().Equals("NULL") ? "0" : paramterDias.Value.ToString();
            return ds;
        }      


    }
}
