using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Data;
using System.Globalization;



namespace CapaProductosSmart

{

    public class clsFondoSmart : clsConectar

    {
        public clsFondoSmart(string sUser, string sPass, string sHost)
           : base(sUser, sPass, sHost)
        { }

        public DataSet ParametrosFondoSmart(string sPlazosMeses, string sMonto, out string sPVError, out string sError)
        {
            var monto = sMonto.Replace(",", ".");
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_CONSULTA_PARAMETROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo_Meses", OracleDbType.Decimal)).Value = sPlazosMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_Monto", OracleDbType.Decimal)).Value = monto;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 5000);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public Boolean GuardarFondoSmart(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sCodigoMoneda,
                                          string sCodigoActividadFinanciera, string sCodigoTipoCli, string sCodigoSocio, string sCodigoProducto, string sNumeroCuentaAV,
                                          string sPlazoMeses, string sMonto, string sTasaInteres, string sFechaCaptacion, string sFechaVencimiento,
                                          string sHost, string sPlataforma, string sObservaciones, string sCodigoFondoSmart,
                                          out string sOUTCodigoFondoSmart, out string sPVError, out string sError)

        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;

            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            Boolean r = true;
            sError = "";

            var monto = sMonto.Replace(",", ".");

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FONDO_SMART.P_GRABA_CONTRATO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_CuentaAV", OracleDbType.Decimal)).Value = sNumeroCuentaAV;
            myCMD.Parameters.Add(new OracleParameter("Pn_plazo_Meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_monto", OracleDbType.Decimal)).Value = monto; // cambio aqi
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            DateTime fechaCaptacion = DateTime.ParseExact(sFechaCaptacion, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime fechaVencimiento = DateTime.ParseExact(sFechaVencimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_captacion", OracleDbType.Date)).Value = new OracleDate(fechaCaptacion);
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(fechaVencimiento);
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2)).Value = sHost;

            myCMD.Parameters.Add(new OracleParameter("Pv_Plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_Codigo_Secuencia", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = sCodigoFondoSmart.Length == 0 ? "-1" : sCodigoFondoSmart;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            sOUTCodigoFondoSmart = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        public Boolean GuardarFondoSmartTemp(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sCodigoMoneda,
                                          string sCodigoActividadFinanciera, string sCodigoTipoCli, string sCodigoSocio, string sCodigoProducto, string sNumeroCuentaAV,
                                          string sPlazoMeses, string sMonto, string sTasaInteres, string sFechaCaptacion, string sFechaVencimiento,
                                          string sHost, string sPlataforma, string sObservaciones, string sCodigoFondoSmart,
                                          out string sOUTCodigoFondoSmart, out string sPVError, out string sError)

        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;

            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            Boolean r = true;
            sError = "";

            var monto = sMonto.Replace(",", ".");

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FONDO_SMART.P_GRABA_CONTRATO_TEMP";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_CuentaAV", OracleDbType.Decimal)).Value = sNumeroCuentaAV;
            myCMD.Parameters.Add(new OracleParameter("Pn_plazo_Meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_monto", OracleDbType.Decimal)).Value = monto; //monto
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            DateTime fechaCaptacion = DateTime.ParseExact(sFechaCaptacion, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime fechaVencimiento = DateTime.ParseExact(sFechaVencimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_captacion", OracleDbType.Date)).Value = new OracleDate(fechaCaptacion);
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(fechaVencimiento);
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2)).Value = sHost;

            myCMD.Parameters.Add(new OracleParameter("Pv_Plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_Codigo_Secuencia", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = sCodigoFondoSmart.Length == 0 ? "-1" : sCodigoFondoSmart;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            sOUTCodigoFondoSmart = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        public DataSet CuentasSocio(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosImpresion(string sCodigoEmpresa, string sCodigoSecuencia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_DATOS_CONTRATO_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Secuencia", OracleDbType.Decimal)).Value = sCodigoSecuencia;

            myCMD.Parameters.Add("C_DATOS_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaContratos(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_LISTA_CONTRATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaContratosPrecancela(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_LISTA_CONTRATOS_PRECANCELA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean GuardarPrecancelacion(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoSecuencia,
                                             string sMotivoPrecancela, string sObservaciones, string sHost, out string sPVError, out string sError)
        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FONDO_SMART.P_GRABA_PRECANCELACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Secuencia", OracleDbType.Decimal)).Value = sCodigoSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_Precancela", OracleDbType.NVarchar2, 1000)).Value = sMotivoPrecancela;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        public bool GrabarDocumentosFirmadosFondoSmart(string sNumeroFondoSmart, string sDocumento, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_GRABAR_DOC_FONDO_SMART", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_num_fondo_smart", OracleDbType.Decimal)).Value = sNumeroFondoSmart;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_documento", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("pv_documento", OracleDbType.Clob)).Value = sDocumento;

            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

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

        public Boolean GuardarMensajesErrorFondoSmart(string sNumeroDPF, string sMensajeError, string sDescripcionError, out string sPV_Error, out string sError)

        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_GUARDA_AUDI_DPF", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_dpf", OracleDbType.Decimal)).Value = sNumeroDPF;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_error", OracleDbType.NVarchar2, 4000)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_error", OracleDbType.NVarchar2, 1000)).Value = sDescripcionError;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);

            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();

                return r;
            }

            myTrans.Commit();
            cn.Close();

            return r;
        }

        public DataSet ObtenerTerminosCondiciones(int codigoSocio, int cuentaSocio, int plazoMeses, string tasaInteres, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_TERMINOS_CONDICIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_cuenta_socio", OracleDbType.Decimal)).Value = cuentaSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_plazo_meses", OracleDbType.Decimal)).Value = plazoMeses;
            myCMD.Parameters.Add(new OracleParameter("pv_tasa_interes", OracleDbType.NVarchar2)).Value = tasaInteres;

            myCMD.Parameters.Add("c_contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public bool GuardarErrorFondoSmart(string sCodigoSocio, string sForma, string sDescripcionError, string sMensajeError, string sDispositivo,
                                       string sPlataforma, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_GRABAR_MESAJES_ERROR", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_forma", OracleDbType.NVarchar2, 200)).Value = sForma;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_error", OracleDbType.NVarchar2, 200)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_error", OracleDbType.Clob)).Value = sDescripcionError;
            myCMD.Parameters.Add(new OracleParameter("pv_dispositivo", OracleDbType.NVarchar2, 200)).Value = sDispositivo;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 200)).Value = sPlataforma;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet DatosFondoSmart(string codigoSocio, string numeroCuentaFS, out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_DATOS_FONDO_SMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuenta", OracleDbType.Decimal)).Value = numeroCuentaFS;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);

            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


    }


}

