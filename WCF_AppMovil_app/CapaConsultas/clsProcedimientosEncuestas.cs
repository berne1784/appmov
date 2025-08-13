using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;

namespace CapaConsultas
{
    public class clsProcedimientosEncuestas : clsConectar
    {
        public clsProcedimientosEncuestas(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }
        
        public bool GrabarEncuesta(string accion, int codigoSocio, int numeroCredito,
            int codigoParamEncuesta, int codigoUsuario, int codigoEmpresa,
            int codigoSucursal, int codigoAgencia, string codigoTerminal, string observaciones, DataTable dtDetalleEncuesta,
            out string sPVError, out string sError)
        {
            bool r = false;
            int OUTNumeroEncuesta, INNumeroEncuesta = 0;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_GRABA_ENCUESTA", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.Varchar2)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.Varchar2)).Value = "S";            

            OracleParameter paramNumEncuesta = myCMD.Parameters.Add("pn_numero_encuesta", OracleDbType.Decimal);
            paramNumEncuesta.Direction = ParameterDirection.InputOutput;
            paramNumEncuesta.Value = INNumeroEncuesta;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_param_encuesta", OracleDbType.Decimal)).Value = codigoParamEncuesta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_pregunta", OracleDbType.Decimal)).Value = 0;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_elemento", OracleDbType.Decimal)).Value = 0;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = codigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_INFORMAC_ADIC", OracleDbType.NVarchar2)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = "C"; // Encuesta Cerrada

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            OUTNumeroEncuesta = int.Parse(paramNumEncuesta.Value.ToString());
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPVError.Length == 0)
            {
                INNumeroEncuesta = OUTNumeroEncuesta;
                for(int i=0; i < dtDetalleEncuesta.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_ENCUESTAS.P_GRABA_ENCUESTA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.Varchar2)).Value = accion;
                    myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.Varchar2)).Value = "N";

                    paramNumEncuesta = myCMD.Parameters.Add("pn_numero_encuesta", OracleDbType.Decimal);
                    paramNumEncuesta.Direction = ParameterDirection.InputOutput;
                    paramNumEncuesta.Value = INNumeroEncuesta;

                    myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_param_encuesta", OracleDbType.Decimal)).Value = codigoParamEncuesta;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_pregunta", OracleDbType.Decimal)).Value = int.Parse(dtDetalleEncuesta.Rows[i]["CODIGO_PREGUNTA"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_elemento", OracleDbType.Decimal)).Value = int.Parse(dtDetalleEncuesta.Rows[i]["CODIGO_ELEMENTO"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = codigoTerminal;
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("PV_INFORMAC_ADIC", OracleDbType.NVarchar2)).Value = dtDetalleEncuesta.Rows[i]["INFO_ADICIONAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = "N"; // Normal

                    parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                    parameter1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    
                    sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

                    if (!r || sPVError.Length > 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;                                      
        }

        public string VerificarEstadoEncuesta(int codigoSocio, int codigoEncuesta, string plataforma, out string sPVError, out string sError)
        {
            string estadoCalificado = "";
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_VERIFICAR_ESTADO_ENCUESTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ENCUESTA", OracleDbType.Decimal)).Value = codigoEncuesta;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 3)).Value = plataforma != null ? plataforma.ToUpper() : "";

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ESTADO_CALIFICADO", OracleDbType.NVarchar2, 1);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            estadoCalificado = paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return estadoCalificado;
        }
    }
}
