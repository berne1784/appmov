using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using System.Data;
using CapaDatos;
using System.Globalization;
using Oracle.ManagedDataAccess.Client;

namespace CapaDeDatosExtremeMediator
{
    public class clsPagoDirectoDB: clsConectar
    {
        CultureInfo culture;
        public clsPagoDirectoDB(string sUser, string sPass, string sHost)
           : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        /*
            * Valida que el numero de cuenta de la IFI permita realizar pago directo
        */
        public DataSet InstitucionPagoDirecto(string codigo, out string sError, out string sexiste, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_PAGODIRECTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.NVarchar2, 10)).Value = codigo;

            OracleParameter sExisteinstitucion = myCMD.Parameters.Add("PV_PAGODIRECTO", OracleDbType.NVarchar2, 200);
            sExisteinstitucion.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sexiste = sExisteinstitucion.Value.ToString().ToUpper().Equals("NULL") ? "" : sExisteinstitucion.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }
        /*
         * Get secuencial 
         */
        public DataSet getSecuencialPagoDirecto(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_SEQ_PAGODIRECTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        /*
         * Datos de entidad
         */


        public DataSet DatosEntidad(string codigoIP, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_COMISION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_canal", OracleDbType.Decimal)).Value = 4;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.NVarchar2, 10)).Value = codigoIP;

            myCMD.Parameters.Add("C_DATOS_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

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
        /*
         Tipo de Institucion para Pago Directo
         */
        public DataSet TipoInstitucion(string codigo, out string sError, out string stipoInstitucion, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_TIPOCUENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.NVarchar2, 10)).Value = codigo;

            OracleParameter sTipoInstitucion = myCMD.Parameters.Add("PV_TIPOINSTITUCION", OracleDbType.NVarchar2, 200);
            sTipoInstitucion.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            stipoInstitucion = sTipoInstitucion.Value.ToString().ToUpper().Equals("NULL") ? "" : sTipoInstitucion.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }
        /*Indica tipo de cuenta para Paga Directo*/
        public DataSet TipoInstitucionDes(string codigo, out string sError, out string stipoInstitucionDes, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_TIPOCUENTADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.NVarchar2, 10)).Value = codigo;

            OracleParameter sTipoInstitucion = myCMD.Parameters.Add("PV_TIPOINSTITUCION", OracleDbType.NVarchar2, 200);
            sTipoInstitucion.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            stipoInstitucionDes = sTipoInstitucion.Value.ToString().ToUpper().Equals("NULL") ? "" : sTipoInstitucion.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }


        /*
         Error de Ban RED
         */
        public DataSet erroresBanRed(string codigo, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_TIPOERRORWEBAPP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.NVarchar2, 10)).Value = codigo;
            myCMD.Parameters.Add("C_ERRORES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        // Asignacion de puntos

        public DataSet MantinimientoAuditoriaPuntosTransfe(string servcio, string plataforma, string maquina, string codsocio, string numcuenta, string codprod, string codmovimineto, string referencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_INCENTIVOS.P_GUARDA_AUDITORIA_TRANSFERENCIA", cn);
            
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_SERVICIO", OracleDbType.NVarchar2)).Value = servcio;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2)).Value = maquina;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codsocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = numcuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = codprod;
            myCMD.Parameters.Add(new OracleParameter("PV_SECUENCIA_PAGO", OracleDbType.NVarchar2)).Value = codmovimineto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_REFERENCIA ", OracleDbType.NVarchar2)).Value = referencia;
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public void getTipoTarjeta(string codigo, out string institucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_TIPOTARJETA", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = codigo;

            OracleParameter tipoinstitucion = myCMD.Parameters.Add("PV_TIPOINSTITUCION", OracleDbType.NVarchar2, 200);

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            tipoinstitucion.Direction = ParameterDirection.Output;

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            institucion = tipoinstitucion.Value.ToString().ToUpper().Equals("NULL") ? "" : tipoinstitucion.Value.ToString();

        }

        public void validaMontoTransOrd(string sCodigoSocio, string sNumCta, string dValTrx, out string sError, out string CodeError, out string MsgError)
        {
            CodeError = ""; MsgError = "";
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_CUPO_PD_ORD_2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Int16, 5)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_cuenta", OracleDbType.Decimal)).Value = sNumCta;
            myCMD.Parameters.Add(new OracleParameter("pn_moneda", OracleDbType.Int16, 5)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_transf", OracleDbType.Decimal, 100000)).Value = dValTrx;

            OracleParameter paramterMsgError = myCMD.Parameters.Add("Pv_MensajeError", OracleDbType.NVarchar2, 5000);
            paramterMsgError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0)
            {
                MsgError = paramterMsgError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMsgError.Value.ToString();
            }

        }

        public DataSet BusquedaProductoBilleteraElectroncia(string scodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_OBTIENE_SERVICIOS_PAGO_AGIL_APPWEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = scodigo;
            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

    }
}
