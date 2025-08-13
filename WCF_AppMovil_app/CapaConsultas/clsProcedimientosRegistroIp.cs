using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace CapaConsultas
{
    public class clsProcedimientosRegistroIp : clsConectar
    {
        public clsProcedimientosRegistroIp(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet ObtenerContratoSalidaPais(string codigoSocio, string direccionIp, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONTRATO_SALIDA_PAIS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_IP", OracleDbType.NVarchar2, 20)).Value = direccionIp;            

            myCMD.Parameters.Add("c_contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
        public string VerificarUltPaisRegistrado(string codigoSocio, int codigoEmpresa, out string sPVError, out string sError)
        {
            string pais = "";
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VERI_ULT_PAIS_REGISTRADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ULT_PAIS", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            pais = paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return pais;
        }

        public bool RegistrarIp(string codigoSocio, int codigoEmpresa, string direccionIp, string pais,
            out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_REGISTRAR_IP", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_IP", OracleDbType.Varchar2, 20)).Value = direccionIp;
            myCMD.Parameters.Add(new OracleParameter("PV_PAIS", OracleDbType.Varchar2, 100)).Value = pais;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPVError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }
    }
}
