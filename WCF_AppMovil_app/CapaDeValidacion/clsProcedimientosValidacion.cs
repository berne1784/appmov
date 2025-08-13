using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using System.Data;
using CapaRepositoryDB;
using Oracle.ManagedDataAccess.Client;

namespace CapaDeValidacion
{
    public class clsProcedimientosValidacion : NewConnect
    {
        public clsProcedimientosValidacion(objGeneral obj)
            : base(obj)
        { }

        public Boolean ValidaRUC_ID(string sNumID, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_VALIDA_IDENTIFICACION_SIS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        //16/06/2020
        //************************Transacciones/OrdenGenerarOrden.aspx
        public Boolean GuardarEmail(string sMailDestino, string sAsunto, string sTitulo, string sCuerpo, string sCodigoAppWeb, 
                                    out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_MOVIL.P_GUARDA_AUDITORIA_EMAIL", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_mail_destino", OracleDbType.NVarchar2)).Value = sMailDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_asunto", OracleDbType.NVarchar2)).Value = sAsunto;
            myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = sTitulo;
            myCMD.Parameters.Add(new OracleParameter("pv_cuerpo", OracleDbType.NVarchar2, 5000)).Value = sCuerpo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_app_web", OracleDbType.Decimal)).Value = sCodigoAppWeb;

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            if (!r || sError.Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }
    }
}
