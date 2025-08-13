using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace CapaFirmaElectronica
{
    public class clsProcsFirmaDigital : clsConectar
    {
        public clsProcsFirmaDigital(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }
        public DataSet DatosSociosFirmaDigital(string sCodigoSocio, string sCodigoProducto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DATOS_SOCIOS_FIRMA_DIGITAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }
    }
}
