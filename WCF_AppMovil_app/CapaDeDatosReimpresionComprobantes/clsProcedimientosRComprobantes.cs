using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosReimpresionComprobantes
{
    public class clsProcedimientosRComprobantes : clsConectar
    {
        /**
         * @Author: Adrian Carchipulla
         * Clase que contiene la llamada a los Procedimientos para el proceso de REIMPRESION DE COMPROBANTES
         */
        CultureInfo culture;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public clsProcedimientosRComprobantes(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        public DataSet ObtenerListadoTipoComprobantes(string nivel, int codigoTipoComprobante, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_TIPO_COMPROBANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BUSQUEDA", OracleDbType.NVarchar2)).Value = nivel;
            myCMD.Parameters.Add(new OracleParameter("PN_FILTRO", OracleDbType.Decimal)).Value = codigoTipoComprobante;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public DataSet ObtenerListadoCategoriasPagoServicios(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_CATEGORIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Se obtiene el listado de los Servicios Pagos por Categoria y Tipo Pago (Extreme, Facilito u Otros)
        public DataSet ObtenerListadoServiciosPagos(string grupo, string tipoPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_SERVICIOS_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_GRUPO", OracleDbType.NVarchar2)).Value = grupo;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PAGO", OracleDbType.NVarchar2)).Value = tipoPago;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Se obtiene el listado de los Pagos del Socio por un rago de Fechas y Entidad
        public DataSet ObtenerListadoPagosSocio(long entidad, long codigoSocio, int codigoEmpresa, string finicio, string ffinal, string filtroServicio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_PAGOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_ENTIDAD", OracleDbType.Decimal)).Value = entidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO_SERVICIO", OracleDbType.NVarchar2)).Value = filtroServicio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Se obtiene el listado de los Pagos del Socio en Facilito por un rago de Fechas y Entidad
        public DataSet ObtenerListadoPagosSocioFacilito(string idProducto, long codigoSocio, int codigoEmpresa, string finicio, string ffinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_PAGOS_FACILITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ID_PRODUCTO", OracleDbType.NVarchar2)).Value = idProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }


        //---Se obtiene el listado de Transferencias por Socio
        public DataSet ObtenerListadoTransferenciasSocio(long codigoSocio, string finicio, string ffinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_TRANSFERENCIAS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Se obtiene el listado de Pagos Municipio Cuenca por Socio
        public DataSet ObtenerListadoMCuencaEmovSocio(long codigoSocio, int codigoEmpresa, string finicio, string ffinal, long entidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_PAGOS_MCUENCA_EMOV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;
            myCMD.Parameters.Add(new OracleParameter("PN_ENTIDAD", OracleDbType.Decimal)).Value = entidad;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Se obtiene el listado de los Pagos del Socio en Facilito por un rago de Fechas y Entidad
        public DataSet ObtenerListadoPagosCentroSur(long codigoSocio, int codigoEmpresa, string finicio, string ffinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_PAGOS_CENTRO_SUR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public DataSet ObtenerListadoPagosAguaBanios(long codigoSocio, int codigoEmpresa, string finicio, string ffinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMPRESION_COMPROBANTES.P_CONSULTA_PAGOS_AGUA_BANIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_FINICIO", OracleDbType.NVarchar2)).Value = finicio;
            myCMD.Parameters.Add(new OracleParameter("PV_FFINAL", OracleDbType.NVarchar2)).Value = ffinal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //--Obtiene el número de autorización para Municipio Cuenca
        public string ObtenerNroAutorizacionMCuenca(string sIdentificacion, string sCodigoMovimiento)
        {
            string autorizacion = null;
            string sError;

            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select autorizacion
                                from coopcrea.mcue_transa_recaudacion
                                where id_contribuyente = :CEDULA
                                and codigo_movimiento = :COD_MOVIMIENTO
                                and codigo_empresa = 1";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("CEDULA", sIdentificacion);
            myCMD.Parameters.Add("COD_MOVIMIENTO", sCodigoMovimiento);

            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                    autorizacion = ds.Tables[0].Rows[0]["AUTORIZACION"].ToString();
            }

            return autorizacion;
        }

        /*******************************************************************
        *          Consultas Reimprimir Comprobantes INICIO WEB
        *******************************************************************/
        //***OBTIENE INFORMACION PARA GENERAR COMPROBANTE SPI
        public DataSet DatosImprimeSPI(string sTipo, string sCodigoMovimiento, string codigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGINA_WEB.P_DATOS_IMPRIME_SPI_2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        public DataSet DatosImprimePD(string sTipo, string sCodigoMovimiento, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_DATOS_IMPRIME_PD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //Obtiene datos de Transacciones Internas
        public DataSet DatosIpresionComprobantesTrxInt(string sCodigoSocio, string sNumeroTransferencia, string sCodigoEmpresa, string sCodigoProducto,
                                                 out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGINA_WEB.P_DATOS_IMP_COMPROB_TRAN_INT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_transfer", OracleDbType.Decimal)).Value = sNumeroTransferencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //Obtiene las transacciones por un rango de Fechas y Codigo de Socio
        public DataSet ObtenerTransaccionesSocio(string sCodigoSocio, string sFechaInicio, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                    tr.clicodigocore AS codigo_socio,
                                    tr.tranfecha,
                                    tr.codigo_movimiento,
                                    tr.fecha_sistema,
                                    tr.tipo_transferencia,
                                    tr.tranvalor,
                                    tr.cliidentificacionorigen AS cedula_ruc
                                FROM
                                    capta_tramas_transfer_in_out tr
                                WHERE
                                        tr.clicodigocore = :CODIGO_SOCIO
                                    AND trunc(tr.tranfecha) BETWEEN TO_DATE(:FECHA_INICIO, 'dd/MM/yyyy') AND TO_DATE(:FECHA_FINAL, 'dd/MM/yyyy')";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);
            myCMD.Parameters.Add("FECHA_INICIO", sFechaInicio);
            myCMD.Parameters.Add("FECHA_FINAL", sFechaFinal);

            return DevolverDataSet(myCMD, out sError);
        }

        //--Obtiene los servicios de EMOV
        public string ObtenerServiciosPagadosEMOV(string sCodigoMovimiento)
        {
            string servicios = null;
            string sError;

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = @"SELECT
                                        cab.*,
                                        cab.secuencia_consulta || cab.rubro clave
                                    FROM
                                        emov_consulta_sdtcabserv cab
                                    WHERE
                                        cab.codigo IN (
                                            SELECT
                                                codigo
                                            FROM
                                                emov_transa_detalle
                                            WHERE
                                                secuencia_pago = (
                                                    SELECT
                                                        secuencia_pago
                                                    FROM
                                                        emov_transa_recaudacion cab
                                                    WHERE
                                                        codigo_movimiento = :codigo_movimiento
                                                )
                                        )";

                myCMD.CommandType = CommandType.Text;
                myCMD.BindByName = true;

                myCMD.Parameters.Add(":codigo_movimiento", sCodigoMovimiento);

                DataSet ds = DevolverDataSet(myCMD, out sError);
                string serviciosAux = "";
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            serviciosAux += ds.Tables[0].Rows[i]["DESCRIP"].ToString() + ", ";
                        }
                    }

                    if (!String.IsNullOrEmpty(serviciosAux))
                    {
                        servicios = serviciosAux.Substring(0, serviciosAux.Length - 2);
                    }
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

                log.Error("Exception CAPA : " + ex.Message + " linea: " + linea + "\n");
                servicios = null;
            }


            return servicios;
        }
    }
}
