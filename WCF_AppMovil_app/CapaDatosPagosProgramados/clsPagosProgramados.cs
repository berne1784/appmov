using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosPagosProgramados 
{
    public class clsPagosProgramados : clsConectar
    {
        CultureInfo culture;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public clsPagosProgramados(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        public DataSet ObtenerListadoCategoriasPagoServicios(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.P_CONSULTA_CATEGORIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Se obtiene el listado de los Servicios Pagos por Categoria y Tipo Pago (Extreme, Facilito u Otros)
        public DataSet ObtenerListadoServiciosPagos(string grupo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.P_CONSULTA_SERVICIOS_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_GRUPO", OracleDbType.NVarchar2)).Value = grupo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public DataSet ObtenerCodigosMediator(string codigoEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTAS_CODIGOS_MEDIATOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.Decimal)).Value = codigoEntidad;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }


        public Boolean generarContratoProgramado(string codigoSocio, string formaPago, string cuentaTarjetaDebito, string categoriaId, string servicioId, string empresaId, string referenciaServicio,
                                                string descripcionServicio, DateTime finicio, DateTime ffinal, int contratoIndefinido, string estado, string emailNotificador, string tipoReferencia, 
                                                string cuentaTarjeta, string nombreDeudor, string idDeudor, string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo,
                                                string sLatitud, string sLongitud, string ipDispositivo, string estadoPP, string observaciones, out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.P_GRABAR_CONTRATO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2)).Value = formaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_cuenta_tarjeta_debito", OracleDbType.NVarchar2)).Value = cuentaTarjetaDebito;
            myCMD.Parameters.Add(new OracleParameter("pn_categoria", OracleDbType.Decimal)).Value = categoriaId;
            myCMD.Parameters.Add(new OracleParameter("pn_servicio", OracleDbType.Decimal)).Value = servicioId;
            myCMD.Parameters.Add(new OracleParameter("pn_empresa", OracleDbType.Decimal)).Value = empresaId;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia_pago", OracleDbType.NVarchar2)).Value = referenciaServicio;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2)).Value = descripcionServicio;
            myCMD.Parameters.Add(new OracleParameter("pd_finicio", OracleDbType.Date)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("pd_ffinal", OracleDbType.Date)).Value = ffinal;
            myCMD.Parameters.Add(new OracleParameter("pn_contrato_indefinido", OracleDbType.Decimal)).Value = contratoIndefinido;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pv_email_notificador", OracleDbType.NVarchar2)).Value = emailNotificador;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_referencia", OracleDbType.NVarchar2)).Value = tipoReferencia;
            myCMD.Parameters.Add(new OracleParameter("pn_id_canal", OracleDbType.Decimal)).Value = 5;
            myCMD.Parameters.Add(new OracleParameter("pn_cuenta_tarjeta", OracleDbType.Varchar2)).Value = cuentaTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_servicio", OracleDbType.Varchar2)).Value = nombreDeudor;
            myCMD.Parameters.Add(new OracleParameter("pv_id_servicio", OracleDbType.Varchar2)).Value = idDeudor;
            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_SOCIO", OracleDbType.Varchar2)).Value = cedulaSocioEnc;
            myCMD.Parameters.Add(new OracleParameter("PV_UUID_DISPOSITIVO", OracleDbType.NVarchar2)).Value = uuidDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA_DISPOSITIVO", OracleDbType.NVarchar2)).Value = plataformaDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_LATITUD", OracleDbType.NVarchar2)).Value = sLatitud;
            myCMD.Parameters.Add(new OracleParameter("PV_LONGITUD", OracleDbType.NVarchar2)).Value = sLongitud;
            myCMD.Parameters.Add(new OracleParameter("PV_IP_DISPOSITIVO", OracleDbType.NVarchar2)).Value = ipDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADOPP", OracleDbType.NVarchar2)).Value = estadoPP;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONTRATO", OracleDbType.Decimal)).Value = 20;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = observaciones;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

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


        public void referenciaExistente(string codigo, string codCategoria, string codServicio, string CodEmpresa, out string sExisteReferencia, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.P_EXISTE_CONTRATO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 50)).Value = codigo;
            myCMD.Parameters.Add(new OracleParameter("pv_codCategoria", OracleDbType.NVarchar2, 50)).Value = codCategoria;
            myCMD.Parameters.Add(new OracleParameter("pv_codServicio", OracleDbType.NVarchar2, 50)).Value = codServicio;
            myCMD.Parameters.Add(new OracleParameter("pv_codEmpresa", OracleDbType.NVarchar2, 50)).Value = CodEmpresa;

            OracleParameter SExistePago = myCMD.Parameters.Add("pv_existe", OracleDbType.NVarchar2, 200);
            SExistePago.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sExisteReferencia = SExistePago.Value.ToString().ToUpper().Equals("NULL") ? "" : SExistePago.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
        }

        public DataSet ObtenerListadoContratos(string codigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.p_listar_convenios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigoSocio", OracleDbType.NVarchar2, 50)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public void actualizarEstadoContrato(string codigoContrato, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.P_CANCELA_CONTRATO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_contrato", OracleDbType.NVarchar2, 50)).Value = codigoContrato;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

        }

        public DataSet listarHistorialPagos(string codigoSocio, string empresa, string categoria, string servicio, string finicio, string ffinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.P_HISTORIAL_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigoSocio", OracleDbType.NVarchar2, 50)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_empresa", OracleDbType.NVarchar2, 50)).Value = empresa;
            myCMD.Parameters.Add(new OracleParameter("pv_categoria", OracleDbType.NVarchar2, 50)).Value = categoria;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 50)).Value = servicio;
            myCMD.Parameters.Add(new OracleParameter("pv_finicio", OracleDbType.NVarchar2, 50)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("pv_ffinal", OracleDbType.NVarchar2, 50)).Value = ffinal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public DataSet ObteneInfoContratos(string codigoContrato, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.p_info_contrato", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_contrato", OracleDbType.NVarchar2, 50)).Value = codigoContrato;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public string GenerarContratoPP(string categoria, string servicio, string referencia, string cuentaTarjeta, string idFormaPago,
                                        string fechaFin, long codigoSocio, long canal, out string sPVError, out string sError)
        {
            
            string contrato = string.Empty;            

            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO.p_contrato_pp", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_categoria", OracleDbType.NVarchar2)).Value = categoria;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2)).Value = servicio;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = referencia;
            myCMD.Parameters.Add(new OracleParameter("pv_cuentaTarjeta", OracleDbType.NVarchar2)).Value = cuentaTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pv_id_forma_pago", OracleDbType.NVarchar2)).Value = idFormaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_fin", OracleDbType.NVarchar2)).Value = fechaFin;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_canal", OracleDbType.Decimal)).Value = canal;

            myCMD.Parameters.Add("C_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && dt.Tables[0].Rows.Count > 0)                
            {
                contrato = dt.Tables[0].Rows[0]["contrato"].ToString();
            }
            return contrato;                   
        }
    }
}
