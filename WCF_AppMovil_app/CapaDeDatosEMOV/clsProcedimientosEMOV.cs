using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using CapaCorreos;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;

namespace CapaDeDatosEMOV
{
    public class clsProcedimientosEMOV : clsConectar
    {
        CultureInfo culture;
        public clsProcedimientosEMOV(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        public DataSet CargarCredenciales(string sCodigoIP, string sAmbiente, string sPlataforma, string sCodigoSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_OBTENER_CREDENCIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
            myCMD.Parameters.Add(new OracleParameter("pn_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_MENSAJES_ERROR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet CargarTipoBusqueda(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_TIPO_BUSQUEDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet SecuenciaConsulta(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_SEQ_INFO_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //10/11/2020
        //******EMOV/EMOV_Recaudacion.aspx
        public bool GuardarConsultaRecaudacion(string sSecuencialConsulta, string sCodigoUsuario,
                                                  DataTable dt, DataTable dtCab, DataTable dtDet, out string sPVError, out string sError)
        {
            int aux = 1;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            bool r = true;
            sError = "";
            sPVError = "";

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_SDTDATOS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_nombre1", OracleDbType.NVarchar2)).Value = dt.Rows[i]["nombre1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre2", OracleDbType.NVarchar2)).Value = dt.Rows[i]["nombre2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dt.Rows[i]["total"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                    myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    aux++;
                }

                if (dtCab != null)
                {
                    aux = 1;

                    for (int i = 0; i < dtCab.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_SDTCABSERV";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.NVarchar2, 100)).Value = dtCab.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2, 100)).Value = dtCab.Rows[i]["rubro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_descrip", OracleDbType.NVarchar2, 100)).Value = dtCab.Rows[i]["desccrip"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dtCab.Rows[i]["total"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }


                if (dtDet != null)
                {
                    aux = 1;
                    for (int i = 0; i < dtDet.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_SDTDETSERV";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["rubro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_descrip", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["descrip"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["fecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dtDet.Rows[i]["valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_iva", OracleDbType.Decimal)).Value = dtDet.Rows[i]["iva"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dtDet.Rows[i]["total"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_refere", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["refere"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_item", OracleDbType.Decimal)).Value = dtDet.Rows[i]["item"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_otros", OracleDbType.Decimal)).Value = dtDet.Rows[i]["otros"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_placa", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["placa"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //**10/11/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public DataSet DatosIVA(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DATOS_IVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**20/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet SecuenciaPago(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_SEQ_PAGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***23/11/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public bool GuardarRecaudacion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                decimal sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,

                                //********PARAMETROS PARA EL INGRESO DE LA COMISION******************
                                string sCodigoProductoComision, string sCodigoTransaccionComision, string sCodigoConceptoComision,
                                string sObservacionesComision, string sValorComision,
                                out string sDevFechaComi, out string sDevConcepComi, out string sDevNumeTransaccionComi,
                                //******************************************************************************************

                                //********PARAMETROS PARA LA NOTA DE CREDITO SERVICIO*********************
                                string sCodigoProdNCSERV, string sCodigoTransaNCSERV, string sCodigoConceptoNCSERV, string sNumeroCuentaSERV, string sIdentificacionSERV,
                                string sObservacionesNCSERV, out string sDevFechaSERV, out string sDevConcepSERV, out string sDevNumeTransaccionSERV,

                                //--AQUI
                                //**********************PARAMETROS DATOS TRANSA EMOV*********************
                                string sAccion, string sSecuenciaPago, string sReferencia, string sTipoIdentificacion, string sIndentificacion, string sEsSocio,
                                string sCodigoSocio, string sNombres, string sApellidos, string sTelefono, string sCelular, string sEmail, string sDireccion,
                                string sTotalRubros, string sComision, string sTotalPagar, string sPlataforma, string sSecuenciaConsulta, string aObservacionesAnula,
                                string sCodigoIP,

                                //*********PARAMETROS DETALLE******
                                DataTable dsRubros,

                                //********PARAMETROS WEB SERVICES*****
                                string sUrl, string sParametrosJSON, out string sCodigoError, out string sMensajeError,

                                out string sPVError, out string sError,
                                RequestPagoEmovEmail objRequestPagar)
        {
            bool r = false;
            decimal sDecimal;

            string sCuentaContable = "";

            sDevFechaComi = ""; sDevConcepComi = ""; sDevNumeTransaccionComi = "";
            sDevFechaSERV = ""; sDevConcepSERV = ""; sDevNumeTransaccionSERV = "";
            sDevFecha = ""; sDevConcep = ""; sDevNumeTransaccion = "";

            sCodigoError = ""; sMensajeError = "";
            sPVError = ""; sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;

                myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";//----DEBITO SERVICIO
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Convert.ToDecimal(sValorEfectivo, culture);
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

                OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
                paramter0.Direction = ParameterDirection.Output;

                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);

                paramter1.Direction = ParameterDirection.Output;
                OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);

                paramter2.Direction = ParameterDirection.Output;
                OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);

                paramter3.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sDevFecha = paramter0.Value.ToString();

                sDevConcep = Convert.ToString(paramter1.Value);

                sDevNumeTransaccion = Convert.ToString(paramter2.Value);

                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                if (r && sPVError.Trim().Length == 0)
                {
                    //*****************************************************************************
                    //***************GUARDAR LA COMISION N/D DE LA COMISION
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoComision;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionComision;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoComision;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Convert.ToDecimal(sValorComision.Replace(".", "").Replace(",", "."), culture);
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = 0;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservacionesComision;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

                    OracleParameter paramterComiFecha = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
                    paramterComiFecha.Direction = ParameterDirection.Output;

                    OracleParameter paramterConcepComi = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
                    paramterConcepComi.Direction = ParameterDirection.Output;

                    OracleParameter paramterNumoerTrxComi = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
                    paramterNumoerTrxComi.Direction = ParameterDirection.Output;

                    OracleParameter paramterErroComi = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErroComi.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevFechaComi = paramterComiFecha.Value.ToString();

                    sDevConcepComi = Convert.ToString(paramterConcepComi.Value);

                    sDevNumeTransaccionComi = Convert.ToString(paramterNumoerTrxComi.Value);

                    sPVError = paramterErroComi.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroComi.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                    {
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }


                    //****************SE REALIZA LA NOTA DE CREDITO EN LA EMOV******************
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdNCSERV;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaNCSERV;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoNCSERV;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuentaSERV;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacionSERV;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Convert.ToDecimal(sValorEfectivo, culture);
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = 0;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservacionesNCSERV;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

                    OracleParameter paramterFechaEE = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
                    paramterFechaEE.Direction = ParameterDirection.Output;

                    OracleParameter paramterConcepEE = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
                    paramterConcepEE.Direction = ParameterDirection.Output;

                    OracleParameter paramterNumoerTrxEE = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
                    paramterNumoerTrxEE.Direction = ParameterDirection.Output;

                    OracleParameter paramterErroEE = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErroEE.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevFechaSERV = paramterFechaEE.Value.ToString();

                    sDevConcepSERV = Convert.ToString(paramterConcepEE.Value);

                    sDevNumeTransaccionSERV = Convert.ToString(paramterNumoerTrxEE.Value);

                    sPVError = paramterErroEE.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroEE.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                    {
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }


                    //**************************FIN INGRESO TRANSACCIONES OT*****************************
                    //***************************************************************************************

                    //************GUARDAR DATOS TRANSACCIONES******
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_TRANSA_RECAUDACION";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
                    myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                    myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                    myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombres;
                    myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.NVarchar2)).Value = sApellidos;
                    myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2)).Value = sTelefono;
                    myCMD.Parameters.Add(new OracleParameter("pv_celular", OracleDbType.NVarchar2)).Value = sCelular;
                    myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2)).Value = sEmail;
                    myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = decimal.TryParse(sTotalRubros, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = decimal.TryParse(sComision, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_pagar", OracleDbType.Decimal)).Value = decimal.TryParse(sTotalPagar, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = Convert.ToDecimal(sDevNumeTransaccionComi.Trim().Length == 0 ? "0" : sDevNumeTransaccionComi, culture);
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;
                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones_anula", OracleDbType.NVarchar2, 500)).Value = aObservacionesAnula;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_nc", OracleDbType.Decimal)).Value = sDevNumeTransaccionSERV;

                    OracleParameter paramterErrorTransa = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorTransa.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorTransa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTransa.Value.ToString();
                    if (!r || sError.Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                    //************FIN GUARDAR DATOS TRANSACCIONES******

                    //****GUARDAR RUBROS***
                    if (dsRubros != null)
                    {
                        int aux = 1;
                        for (int i = 0; i < dsRubros.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_TRANSA_DETALLE";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
                            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_codigo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_rubro"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                            myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = Convert.ToDecimal(sComision.Replace(".", "").Replace(",", "."), culture);
                            myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = Convert.ToDecimal(dsRubros.Rows[i]["pn_total_rubros"].ToString().Replace(".", "").Replace(",", "."), culture);
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_rubro", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_descripcion_rubro"].ToString();

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter2.Direction = ParameterDirection.Output;

                            myCMD.Parameters.Add(new OracleParameter("pv_placa", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_placa"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dsRubros.Rows[i]["pn_valor"].ToString().Replace(".", "").Replace(",", "."), culture);
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_cantidad"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = Convert.ToDecimal(dsRubros.Rows[i]["pn_total"].ToString().Replace(".", "").Replace(",", "."), culture);

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }

                            aux++;
                        }
                    }
                    //****FIN GUARDAR RUBROS

                    //--AQUI
                    //*****CONSUMO DEL WEB SERVICES DEL MUNICIPIO
                    (new clsWSEMOV()).WSPago(sUrl, sParametrosJSON, out sCodigoError, out sMensajeError);
                    if (sMensajeError.Length == 0)
                    {
                        if (sCodigoError == "E000")
                        {
                            myTrans.Commit();
                            cn.Close();

                            // Envio de correo, ya no se hace desde la base
                            try
                            {
                                NumberFormatInfo setPrecision = new NumberFormatInfo();
                                setPrecision.NumberDecimalDigits = 2;
                                var comision = Convert.ToDecimal(sValorComision.Replace(".", "").Replace(",", "."), culture).ToString("N", setPrecision);
                                objRequestPagar.comision = comision;
                                objRequestPagar.secuenciaPago = sSecuenciaPago;
                                sendMail(sEmail.Trim(), objRequestPagar);
                            }
                            catch (Exception) { }

                            return r;
                        }
                        else
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                    //*****
                }
                else
                {
                    if (sError.Length != 0)
                    {
                        sError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sPVError;
                    }
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch(Exception ex)
            {
                myTrans.Rollback();
                cn.Close();
                throw ex;
            }
        }

         private void sendMail(string email, RequestPagoEmovEmail objRequestPagar)
        {
            var subject = ConfigurationManager.AppSettings["emailEmovSubject"];
            var title = ConfigurationManager.AppSettings["emailEmovTitle"];
            Correos.sendEmailBackground(
                email,
                String.IsNullOrEmpty(subject) ? "Pago de Servicio: EMOV" : subject,
                String.IsNullOrEmpty(title) ? "Comprobante de Recaudaci&oacute;n." : title,
                new JavaScriptSerializer().Serialize(objRequestPagar));
        }

        //***08/12/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public bool GuardarTramasPagos(int codigoSocio, string plataforma, string sSecuenciaConsulta, string sSecuenciaPago,string sJson, string sCodigoEmpresa, string sCodigoSucursal,
                                          string sCodigoAgencia,string sCodigoUsuario,string sNombreMaquina,string sTipoTrama,string sCodigo, 
                                          string sMensaje,string sDescripcionError, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_GRABAR_AUDI_TRAMAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
            myCMD.Parameters.Add(new OracleParameter("pc_json", OracleDbType.Clob)).Value = sJson;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2,20)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo", OracleDbType.NVarchar2, 20)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2, 1000)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 3000)).Value = sDescripcionError;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 10)).Value = plataforma.ToUpper().Substring(0,1);
            
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        public DataSet DatosSocio(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet DatosTransaccionesAPP(string sCodigoEmpresa, string sCodigoIP, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DATOS_TRANSA_APP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IP", OracleDbType.Decimal)).Value = sCodigoIP;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ListaRubrosManuales(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_LISTA_RUBROS_MANUALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
