using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaSeguridades
{
    public class clsRefreshToken : clsConectar
    {
        public clsRefreshToken(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet ObtenerDatosJWT(string refreshToken, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REFRESH_TOKEN_APP.P_VALIDAR_REFRESH_TOKEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_REFRESH_TOKEN", OracleDbType.Varchar2, 2000)).Value = refreshToken;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR_USUARIO", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return dt;
        }

        public bool GuardarRefreshToken(decimal codigoSocio, string refreshToken, DateTime fechaCreaUTF, DateTime fechaExpiraUTF,
            out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_REFRESH_TOKEN_APP.P_GRABAR_REFRESH_TOKEN", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_REFRESH_TOKEN", OracleDbType.Varchar2, 2000)).Value = refreshToken;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_HORA_CREA", OracleDbType.Date)).Value = fechaCreaUTF;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_HORA_EXPIRA", OracleDbType.Date)).Value = fechaExpiraUTF;

            OracleParameter parameter3 = myCMD.Parameters.Add("PV_ERROR_USUARIO", OracleDbType.NVarchar2, 2000);
            parameter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter3.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter3.Value.ToString();

            if (!r || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }            

            myTrans.Commit();
            cn.Close();
            return r;
        }
    }
}
