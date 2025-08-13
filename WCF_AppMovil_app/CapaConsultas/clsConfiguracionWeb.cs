
using System.Data;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;

namespace CapaConsultas
{
    public class clsConfiguracionWeb : clsConectar
    {
        public clsConfiguracionWeb(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet ConfiguracionWeb(string sCodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONFIGURACION_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo", OracleDbType.Decimal)).Value = sCodigo;

            myCMD.Parameters.Add("C_CONFIGURACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public string ObtenerUrlVideoTutorial(int codigoVideoTutorial, string tipoPlataforma, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_OBTIENE_VIDEOTUTORIAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_videotutorial", OracleDbType.Decimal)).Value = codigoVideoTutorial;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_plataforma", OracleDbType.NVarchar2)).Value = tipoPlataforma;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_url", OracleDbType.NVarchar2, 1000);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            string url = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return url;
        }
    }
}
