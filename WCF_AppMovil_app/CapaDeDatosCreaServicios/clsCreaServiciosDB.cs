using System;
using System.Data;
using System.Globalization;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;

namespace CapaDeDatosCreaServicios
{
    public class clsCreaServiciosDB : clsConectar
    {



        CultureInfo culture;
        public clsCreaServiciosDB(string sUser, string sPass, string sHost)
           : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }


        public DataSet devuelveEstadoEconomicoSocio(string sCodEmp, string sCodSocio, out string sCodSucPer, out string sNomSucPer,
                                                   out string sCodAgenPer, out string sNomAgenPer, out string sNumID, out string sCambioSucursal,
                                                   out string sMensajeCambio, out string sNombreSocio, out string sMensajeria, out string sError)
        {//estadoEconomico.aspx
            OracleCommand myCMD = new OracleCommand("PK_CREA_SERVICIOS.P_ESTADO_ECONOMICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("PN_COD_SUC_PERTENECE", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_NOM_SUC_PERTENECE", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("PN_COD_AGE_PERTENECE", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("PV_NOM_AGE_PERTENECE", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;

            OracleParameter paramter5 = myCMD.Parameters.Add("PV_NUMERO_ID", OracleDbType.NVarchar2, 200);
            paramter5.Direction = ParameterDirection.Output;

            OracleParameter paramter6 = myCMD.Parameters.Add("PV_CAMBIA_SUCURSAL", OracleDbType.NVarchar2, 200);
            paramter6.Direction = ParameterDirection.Output;

            OracleParameter paramter7 = myCMD.Parameters.Add("PV_MENSAJE_CAMBIO_SUC", OracleDbType.NVarchar2, 200);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter9 = myCMD.Parameters.Add("PV_NOMBRE_SOCIO", OracleDbType.NVarchar2, 200);
            paramter9.Direction = ParameterDirection.Output;

            // ==S ok   si N muestra mensaje
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INVERSIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_AHORRO_MOVIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TARJETASCREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter8 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter8.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodSucPer = Convert.ToString(paramter1.Value);
            sNomSucPer = Convert.ToString(paramter2.Value);
            sCodAgenPer = Convert.ToString(paramter3.Value);
            sNomAgenPer = Convert.ToString(paramter4.Value);
            sNumID = Convert.ToString(paramter5.Value);
            sCambioSucursal = Convert.ToString(paramter6.Value);
            sMensajeCambio = Convert.ToString(paramter7.Value);
            sNombreSocio = Convert.ToString(paramter9.Value);

            sMensajeria = paramter8.Value.ToString();

            return dt;

        }

        /*
         * RETIROS DE DINERO
        */
        public DataSet CargarCuentasRetiro(string sCodSocio, string sTipo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREA_SERVICIOS.P_CUENTAS_TRANSA_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Datos_Prod_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

    }
}
