using CapaDatos;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;

namespace CapaConsultas
{
    public class clsProcedimientosPremios : clsConectar
    {
        public clsProcedimientosPremios(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet ListaPremios(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_incentivos.p_lst_obsequios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo", OracleDbType.Decimal)).Value = 1;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = 2;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;            

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ObtenerCondicionesPremios(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_incentivos.P_IMAGEN_CONDICIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ListaPuntaje(string sCodSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_incentivos.p_datos_socio", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ListaPremiosEquivalencia(string sValorEquiv, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_incentivos.P_LST_OBSEQ_EQUIVALENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_VALOR_EQUIVALENCIA", OracleDbType.Decimal)).Value = sValorEquiv;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ListarMotivosQuejas(string sPlataformaMotivo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_TIPO_MOTIVO_QUEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_plataforma_motivo", OracleDbType.NVarchar2)).Value = sPlataformaMotivo;
            myCMD.Parameters.Add("C_MOTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public bool GuardarQueja(string sCodigoSocio, string sCodigoMotivo, string sObservaciones, string sPlataformaMotivo, string sPlataforma,
                                 string sIdDispositivoTerminal, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sPersonalAtiende, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GUARDAR_BUZON_QUEJAS", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_motivo", OracleDbType.Decimal)).Value = sCodigoMotivo;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma_motivo", OracleDbType.NVarchar2)).Value = sPlataformaMotivo;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pv_id_dispositivo_terminal", OracleDbType.NVarchar2)).Value = sIdDispositivoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_personal_atiende", OracleDbType.NVarchar2)).Value = sPersonalAtiende;            

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if(r && sPVError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public Boolean GrabarTransaccionesPremios(string sAccion, string sCodSocio, string sCodIncentivo, string sNumComprobante, string sFechaTransa,
                                           string sIngresoEgreso, string sTotTransa, string sObservaciones, string sCodEmpresa, string sCodSucursal,
                                           string sCodUsuario, string sCodMaquina, string sSaldoTransa, string sUsuarioElimina, string sFechaElimina,
                                           string sMoviEstado, string sCodMoviento, string sCodObsequio, out string sCodMoviSalida, out string Mensaje, out string sPvError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_MANT_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INCEN", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodIncentivo, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_COMPRO", OracleDbType.NVarchar2, 200)).Value = sNumComprobante;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_TRANSA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaTransa).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_INGRESO_EGRESO", OracleDbType.NVarchar2, 200)).Value = sIngresoEgreso;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TRANSACCION", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotTransa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_OBERVACIONES", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.NVarchar2, 2000)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodMaquina;
            myCMD.Parameters.Add(new OracleParameter("PN_SALDO_TRANSA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSaldoTransa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_ELIMINA", OracleDbType.Decimal)).Value = sUsuarioElimina;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ELIMINA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaElimina).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_MOVI_ESTADO", OracleDbType.NVarchar2, 200)).Value = sMoviEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = sCodObsequio;

            OracleParameter paramter01 = myCMD.Parameters.Add("PN_CODIGO_MOVI", OracleDbType.Decimal);
            paramter01.Direction = ParameterDirection.InputOutput;
            paramter01.Value = sCodMoviento;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodMoviSalida = paramter01.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter01.Value.ToString();
            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        public Boolean GrabarTransaccionesPremios2(string sAccion, string sCodSocio, string sCodIncentivo, string sNumComprobante, string sFechaTransa,
                                          string sIngresoEgreso, string sTotTransa, string sObservaciones, string sCodEmpresa, string sCodSucursal,
                                          string sCodUsuario, string sCodMaquina, string sCantidad, string sDescripcion, string sSaldoTransa, string sUsuarioElimina, string sFechaElimina,
                                          string sMoviEstado, string sCodMoviento, string sCodObsequio, out string sCodMoviSalida, out string Mensaje, out string sPvError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_MANT_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCantidad, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;          
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INCEN", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodIncentivo, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_COMPRO", OracleDbType.NVarchar2, 200)).Value = sNumComprobante;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_TRANSA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaTransa).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_INGRESO_EGRESO", OracleDbType.NVarchar2, 200)).Value = sIngresoEgreso;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TRANSACCION", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotTransa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_OBERVACIONES", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodMaquina;
            myCMD.Parameters.Add(new OracleParameter("PN_SALDO_TRANSA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSaldoTransa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_ELIMINA", OracleDbType.Decimal)).Value = sUsuarioElimina;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ELIMINA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaElimina).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_MOVI_ESTADO", OracleDbType.NVarchar2, 200)).Value = sMoviEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = sCodObsequio;

            OracleParameter paramter01 = myCMD.Parameters.Add("PN_CODIGO_MOVI", OracleDbType.Decimal);
            paramter01.Direction = ParameterDirection.InputOutput;
            paramter01.Value = sCodMoviento;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodMoviSalida = paramter01.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter01.Value.ToString();
            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {                
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }

        public bool GrabarAudiIncentivos(string referencia, string productoSmart, decimal codigoSocio, string prodCodigo, string dispositivo, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_AUDI_INCENTIVO_SMART", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_REFERENCIA", OracleDbType.NVarchar2, 50)).Value = referencia.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("PV_PROD_SMART", OracleDbType.NVarchar2, 50)).Value = productoSmart.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_PROD_CODIGO", OracleDbType.NVarchar2, 50)).Value = prodCodigo.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("PV_DISPOSITIVO", OracleDbType.NVarchar2, 100)).Value = dispositivo;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();                                
            }
            else
            {
                myTrans1.Commit();
            }

            cn.Close();
            return r;
        }

        public bool ValidarCanjePremio(long codigoSocio, int codigoObsequio, decimal totalTransaccion, int cantidad, out string mensajeError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_VALIDAR_CANJE_PREMIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = codigoObsequio;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TRANSACCION", OracleDbType.Decimal)).Value = totalTransaccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = cantidad;            

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 500);
            paramter2.Direction = ParameterDirection.Output;

            GrabarActualizarEliminarTransaccion(myCMD, out sError);

            mensajeError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if(string.IsNullOrEmpty(sError) && string.IsNullOrEmpty(mensajeError))
            {
                myTrans1.Commit();
                cn.Close();
                return true;
            }


            myTrans1.Rollback();
            cn.Close();
            return false;
        }
    }
}
