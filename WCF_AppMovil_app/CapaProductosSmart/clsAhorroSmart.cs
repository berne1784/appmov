using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaProductosSmart
{
    public class clsAhorroSmart : clsConectar
    {
        public clsAhorroSmart(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet GenerarContratoAhorroSmart(string sCodigoSocio, string sNumeroCuenta, string sValorCapital,
            string sCapitalLetras, string sPlazoDias, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONTRATO_AHORROSMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_CAPITAL", OracleDbType.Decimal)).Value = sValorCapital;
            myCMD.Parameters.Add(new OracleParameter("PV_CAPITAL_LETRAS", OracleDbType.Varchar2, 100)).Value = sCapitalLetras;
            myCMD.Parameters.Add(new OracleParameter("PN_PLAZO_DIAS", OracleDbType.Decimal)).Value = sPlazoDias;

            myCMD.Parameters.Add("C_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
            return dt;
        }

        public bool GrabarAuditoriaEnvioCorreo(string sEmailDestino, string sAsunto, string sTitulo, string sCuerpo, string sCodigoAppWeb, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_MOVIL.P_GUARDA_AUDITORIA_EMAIL", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_mail_destino", OracleDbType.Varchar2, 200)).Value = sEmailDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_asunto", OracleDbType.NVarchar2, 500)).Value = sAsunto;
            myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2, 300)).Value = sTitulo;
            myCMD.Parameters.Add(new OracleParameter("pv_cuerpo", OracleDbType.NVarchar2, 2500)).Value = sCuerpo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_app_web", OracleDbType.Decimal)).Value = sCodigoAppWeb;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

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
    }
}
