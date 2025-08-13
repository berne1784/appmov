using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections;
using System.Data;

namespace CapaProductosSmart
{
    public class clsDPFSmart : clsConectar
    {

        public clsDPFSmart(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //--27/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet Configuracion(out string sPVerror, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_CONFIGURACION_DPF_SMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_configuracion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVerror = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            return ds;
        }

        //--27/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet CargarActividadProductoEmpresa(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand comd = new OracleCommand("PK_PLAZO_FIJO_SMART.P_ACTIVIDAD_PRODUCTO", cn);
            comd.CommandType = CommandType.StoredProcedure;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.NVarchar2)).Value = sCodigoMoneda;
            comd.Parameters.Add("C_ACTIVIDAD_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comd.Parameters.Add("C_PERIODICIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comd, out sError);
        }

        //--27/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet CargarP_Certificados_Parametros(string sCodigoMoneda, string sCodigoActFina, string sCodigoEmpresa, string sCodigoProdCert,
                                                       string sCodigoTipoCli, string sCodigoUsuario, string dCapital, string dDiasPlazo, string sTipoFormaPago,
                                                       string sPorcentajeImpRenta, string sCodigoSocio, out ArrayList Arr, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_CARGA_PARAMETROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Permiso_Cambia_Int", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Pd_fecha_Vencimiento", OracleDbType.Date);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter8 = myCMD.Parameters.Add("pv_dia_vencimiento", OracleDbType.NVarchar2, 200);
            paramter8.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter0.Value));
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            Arr.Add(Convert.ToString(paramter4.Value));
            Arr.Add(Convert.ToString(paramter5.Value));
            Arr.Add(Convert.ToString(paramter6.Value));
            Arr.Add(Convert.ToString(paramter7.Value));
            Arr.Add(Convert.ToString(paramter8.Value));

            return dt;

        }

        //--27/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet PorcentajeImpRenta(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_PORCENTAJE_IMP_RENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_PORCENTAJE_IMP_RENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        //--28/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet Cargar_Cuenta_Socio_Certificados(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSocio, string sCodigoUsuario,
                                                        out string sNombre, out string sId, out string OutEsFinanciera, out string OutTipoPoliza,
                                                        out string OutUsuarioAsesor, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_NombresSocio", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Identificacion", OracleDbType.NVarchar2, 100);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramterEsFinanciera = myCMD.Parameters.Add("pv_es_financiera", OracleDbType.NVarchar2, 100);
            paramterEsFinanciera.Direction = ParameterDirection.Output;

            OracleParameter paramterTipoPoliza = myCMD.Parameters.Add("pn_tipo_poliza", OracleDbType.NVarchar2, 100);
            paramterTipoPoliza.Direction = ParameterDirection.Output;

            OracleParameter paramterUsuarioAsesor = myCMD.Parameters.Add("pn_usuario_asesor", OracleDbType.NVarchar2, 100);
            paramterUsuarioAsesor.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sNombre = Convert.ToString(paramter1.Value);
            sId = Convert.ToString(paramter2.Value);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            OutEsFinanciera = paramterEsFinanciera.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterEsFinanciera.Value.ToString();
            OutTipoPoliza = paramterTipoPoliza.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTipoPoliza.Value.ToString();
            OutUsuarioAsesor = paramterUsuarioAsesor.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterUsuarioAsesor.Value.ToString();

            return dt;
        }

        //--28/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet ListaAsesoresPoliza(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_LISTA_ASESORES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_ASESORES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--27/04/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet CargarDatosP_PARENTESCO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_PARENTESCO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_PARENTESCO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        //--01/05/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public bool GrabarCertLargoPlazoTemporal(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                                    string sCodigoActFinan, string sCodigoProductoCert, string sCodigoTipoCliente, string sCodigoSocio,
                                                    string sNumCuenta, string sCodigoUsuario, decimal sCapital, int sDiasPlazo, decimal sTazaInt,
                                                    decimal sTasaInteresParametro, string sTieneRet, string sRenovacion, string sFormaPago, string sHost,
                                                    string sUsuario_asesor, string sPorcentajeImpRenta, string sTipoPoliza, string sPolizaRenovada, DataTable dtBen,
                                                    string sCodigoPlazoInput, string sNumeroCertificadoInput, string stipoBeneficiario,

                                                    string sServicio, string sPlataforma, string sCodigoMaquina, string sCodigoProductoDeb,

                                                    out string sDevCodigoPlazo, out string sDevNumCert, out string sPVError, out string sError, out bool presentarError)
        {

            presentarError = false;

            decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PLAZO_FIJO_SMART.P_GRABAR_DPF_TEMP";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProductoCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = sCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTazaInt;
            myCMD.Parameters.Add(new OracleParameter("Pn_tasa_int_parametro", OracleDbType.Decimal)).Value = sTasaInteresParametro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100)).Value = sTieneRet;
            myCMD.Parameters.Add(new OracleParameter("Pv_renovacion", OracleDbType.NVarchar2, 100)).Value = sRenovacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 100)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_asesor", OracleDbType.Decimal)).Value = sUsuario_asesor;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_beneficiario", OracleDbType.Decimal)).Value = stipoBeneficiario;

            myCMD.Parameters.Add(new OracleParameter("Pn_tipo_poliza", OracleDbType.Decimal)).Value = sTipoPoliza;
            myCMD.Parameters.Add(new OracleParameter("pn_poliza_renovada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPolizaRenovada, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Codigo_Plazo", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = new OracleDecimal(Decimal.TryParse(sCodigoPlazoInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_numero_certificado", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.InputOutput;
            paramter2.Value = new OracleDecimal(Decimal.TryParse(sNumeroCertificadoInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevCodigoPlazo = Convert.ToString(paramter1.Value);
            sDevNumCert = Convert.ToString(paramter2.Value);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtBen != null)
                    for (int i = 0; i < dtBen.Rows.Count; i++)
                    {
                        if (dtBen.Rows[i]["nombres"].ToString().Trim().Length == 0 && dtBen.Rows[i]["cedula"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["parentesco"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["cod_parentesco"].ToString().Trim().Length == 0)
                        { }
                        else
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_PLAZO_FIJO_SMART.P_GRABA_BENEFICIARIOS";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["nombres"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["cedula"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Parentesco", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["parentesco"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Parentesco", OracleDbType.Decimal)).Value = dtBen.Rows[i]["cod_parentesco"].ToString();

                            OracleParameter paramterError1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramterError1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();

                                return r;
                            }
                        }
                    }

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
                // Control para mostrar mensaje al socio cuando se quiere duplicar el dpf
                presentarError = sPVError.Trim().Length > 3 && sPVError.Substring(0, 3) == "990";
            }
            cn.Close();
            return r;
        }

        //--01/05/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public Boolean GrabarCertificadoLargoPlazo(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                                    string sCodigoActFinan, string sCodigoProductoCert, string sCodigoTipoCliente, string sCodigoSocio,
                                                    string sCodigoProducto, string sNumCuenta, string sCodigoUsuario, decimal sCapital, int sDiasPlazo,
                                                    decimal sTazaInt, decimal sTasaInteresParametro, string sTieneRet, string sRenovacion, string sFormaPago,
                                                    string sHost, string sUsuario_asesor, string sPorcentajeImpRenta, string sCodigoException,
                                                    string sObservacionesException, string sTipoPoliza, string sPolizaRenovada, DataTable dtBen, DataTable dtPolizas,
                                                    string sCodigoPlazoInput, string sNumeroCertificadoInput, string stipoBeneficiario, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PLAZO_FIJO_SMART.P_GRABAR_DPF_SMART";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProductoCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = sCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTazaInt;
            myCMD.Parameters.Add(new OracleParameter("Pn_tasa_int_parametro", OracleDbType.Decimal)).Value = sTasaInteresParametro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100)).Value = sTieneRet;
            myCMD.Parameters.Add(new OracleParameter("Pv_renovacion", OracleDbType.NVarchar2, 100)).Value = sRenovacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 100)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_asesor", OracleDbType.Decimal)).Value = sUsuario_asesor;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_beneficiario", OracleDbType.Decimal)).Value = stipoBeneficiario;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_excepcion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoException, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones_excepcion", OracleDbType.NVarchar2)).Value = sObservacionesException;

            myCMD.Parameters.Add(new OracleParameter("Pn_tipo_poliza", OracleDbType.Decimal)).Value = sTipoPoliza;
            myCMD.Parameters.Add(new OracleParameter("pn_poliza_renovada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPolizaRenovada, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazoInput;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_certificado", OracleDbType.Decimal)).Value = sNumeroCertificadoInput;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtBen != null)
                    for (int i = 0; i < dtBen.Rows.Count; i++)
                    {
                        if (dtBen.Rows[i]["nombres"].ToString().Trim().Length == 0 && dtBen.Rows[i]["cedula"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["parentesco"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["cod_parentesco"].ToString().Trim().Length == 0)
                        { }
                        else
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_PLAZO_FIJO_SMART.P_GRABA_BENEFICIARIOS";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazoInput;
                            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["nombres"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["cedula"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Parentesco", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["parentesco"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Parentesco", OracleDbType.Decimal)).Value = dtBen.Rows[i]["cod_parentesco"].ToString();

                            OracleParameter paramterError1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramterError1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }


                if (dtPolizas != null)
                {
                    for (int i = 0; i < dtPolizas.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_PLAZO_FIJO_SMART.P_GRABA_POLIZAS_RENOVA";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sCodigoPlazoInput;
                        myCMD.Parameters.Add(new OracleParameter("PN_POLIZA_RENOVADA", OracleDbType.Decimal)).Value = dtPolizas.Rows[i]["PN_POLIZA_RENOVADA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_CAPITAL_POLIZA_RENOVA", OracleDbType.Decimal)).Value = dtPolizas.Rows[i]["PN_CAPITAL_POLIZA_RENOVA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_TIPO_RENOVACION", OracleDbType.Decimal)).Value = sTipoPoliza;

                        OracleParameter paramterError2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramterError2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_PLAZO_FIJO_SMART.P_TABLA_PAGOS_INTERES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazoInput;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        //--04/05/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet CargarCertificado(string sCodigoEmpresa, string sCodigoPlazo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_BUSCA_CERTIFICADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add("C_BUSCA_CERTIFICADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_BENEFICIARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //--07/05/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        /// <summary>
        /// Guarda los documentos firmados, codigoDocumento=1 -> Documento Generacion dpf, codigoDocumento=2 -> Documento dpf cesionado
        /// </summary>
        /// <param name="sNumeroDPF"></param>
        /// <param name="sDocumento"></param>
        /// <param name="codigoDocumento"></param>
        /// <param name="sPVError"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public bool GrabarDocumentosFirmadosDPF(string sNumeroDPF, string sDocumento, int codigoDocumento, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            bool r = this.GrabarDocumentosFirmadosDPF(myTrans, cn, sNumeroDPF, sDocumento, codigoDocumento, out sPVError, out sError);
            if(string.IsNullOrWhiteSpace(sPVError) && string.IsNullOrWhiteSpace(sError))
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            return r;
        }

        public bool GrabarDocumentosFirmadosDPF(OracleTransaction myTrans, OracleConnection cn, string sNumeroDPF, string sDocumento, int codigoDocumento, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_GRABAR_DOC_DPF_SMART", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_num_dpf", OracleDbType.Decimal)).Value = sNumeroDPF;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_documento", OracleDbType.Decimal)).Value = codigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_documento", OracleDbType.Clob)).Value = sDocumento;

            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            return r;
        }

        //--07/05/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public Boolean GuardarMensajesErrorDPF(string sNumeroDPF, string sMensajeError, string sDescripcionError, out string sPV_Error, out string sError)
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

        //--07/05/2020
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet DatosSociosFirmaDigitalDPF(string sCodigoSocio, string sCodigoProducto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_DATOS_SOCIOS_FIRMA_DIGITAL", cn);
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

        //--07/05/2020
        //--DPF_SMART/DPFSMARTDocumentos.aspx
        public DataSet DocumentosSociosFirmaDigitalDPF(string sCodigoSocio, string sFechaIncial, string sFechaFinal, string sEstado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_CONSULTA_DOCUMENTO_DPF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet CargarRequisitosDPF(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_REQUISITOS_DPF_SMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("c_requisitos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public bool GrabarMensajesErrorDPF(string sCodigoSocio, string sForma, string sDescripcionError, string sMensajeError, string sDispositivo,
            string sPlataforma, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_GRABAR_MESAJES_ERROR_DPF", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_forma", OracleDbType.NVarchar2, 100)).Value = sForma;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_error", OracleDbType.NVarchar2, 200)).Value = sDescripcionError;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_error", OracleDbType.Clob)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pv_dispositivo", OracleDbType.NVarchar2, 100)).Value = sDispositivo;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 100)).Value = sPlataforma;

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

        public DataSet CargarDocumentoDPF(string sNumeroDocumento, string sCodigoDocumento, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_DOCUMENTOS_DPF_SMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_num_dpf", OracleDbType.Decimal)).Value = sNumeroDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet ValidarEdadPlazoSocio(string sNumeroCuenta, string codigoProducto, string dDiasPlazo, out string dias, out string cumpledad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_VERIFICA_EDAD_PLAZO_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_dias", OracleDbType.NVarchar2, 100);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_cumple_edad", OracleDbType.Varchar2, 100);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            dias = Convert.ToString(paramter0.Value);
            cumpledad = Convert.ToString(paramter1.Value);

            return dt;
        }

        public DataSet ListaOficialesInversiones(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_LISTA_OFICIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_OFICIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }
        public DataSet CargarCuentaSocioCertificados(int sCodigoEmpresa, int sCodigoMoneda, int sCodigoUsuario,
                                                string scodigoOrIDSocio,
                                                out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_CUENTAS_ID_CODIGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoOrIDSocio", OracleDbType.NVarchar2, 20)).Value = scodigoOrIDSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFO_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public bool GrabarSolicitudCesionDPF(int codigoEmpresa, int codigoSucursal, int codigoAgencia, decimal codigoDPF, string tipoComprador, decimal codigoSocioCesionario, string nombres, string id, decimal numeroCuenta, int codigoUsuarioCesante, string direccion, string telefono,
            string sPlataforma, string sIdDispositivo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_SOLICITUD_CESION_CERTIFICADO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = codigoDPF;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoComprador", OracleDbType.NVarchar2, 100)).Value = tipoComprador;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = codigoSocioCesionario;
            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 100)).Value = nombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 100)).Value = id;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = numeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = codigoUsuarioCesante;
            myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2, 100)).Value = direccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2, 100)).Value = telefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2, 100)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2, 100)).Value = string.IsNullOrWhiteSpace(sIdDispositivo) ? "" : sIdDispositivo.Length > 50 ? sIdDispositivo.Substring(0, 50) : sIdDispositivo;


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

        public DataSet ObtieneSolicitudesCesionDPF(int codigoEmpresa, int codigoSocio, string estado,
                                                out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_SOLICITUDES_CESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 20)).Value = estado;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOLICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public bool GuardarOficialDPFSmart(string codigoUsuario, string descripcionProducto, string codigoProducto, decimal valor, string observaciones, string terminal,
            string codigoSocio, string codigoEmpresa, decimal plazo, decimal tasaInteres, string cuentaOrigen, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDA_ASESOR_SMART", cn);

            string codigoCanal = terminal == "WEB" ? "3" : "1";

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_PRODUCTO_COLOCADO", OracleDbType.NVarchar2)).Value = descripcionProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_PRODUCTO_CODIGO", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_PRODUCTO_VALOR", OracleDbType.Decimal)).Value = valor;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2)).Value = terminal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CANAL", OracleDbType.Decimal)).Value = codigoCanal;
            myCMD.Parameters.Add(new OracleParameter("PN_PLAZO", OracleDbType.Decimal)).Value = plazo;
            myCMD.Parameters.Add(new OracleParameter("PN_TAZA_INTERES", OracleDbType.Decimal)).Value = tasaInteres;
            myCMD.Parameters.Add(new OracleParameter("PN_CUENTA_VINCULADA", OracleDbType.Decimal)).Value = cuentaOrigen;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
            if (sPV_Error.Length != 0)
            {
                r = false;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool AutorizaCesionDPF(decimal codigoSolicitudDPF, decimal codigoSocio, string plataforma, string idDispositivo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_AUTORIZA_CESION_CERTIFICADO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Solicitud", OracleDbType.Decimal)).Value = codigoSolicitudDPF;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2, 100)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2, 100)).Value = idDispositivo;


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

        public DataSet ObtieneCesionDPFImpresion(int codigoEmpresa, string codigoPlazo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_CESION_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = codigoPlazo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOLICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet obtenerNumeroDocumento(string codigoSolicitud, out string sError)
        {
            try
            {
                string sql = "select c.codigo_plazo, c.numero_certificado ";
                sql += "from CAPTA_DEPCERT_SOLICITUD_CESION csc ";
                sql += "inner join CAPTA_CERTIFICADOS_DEPOSITO c ";
                sql += "on c.codigo_plazo=csc.codigo_plazo ";
                sql += "where codigo_solicitud_cesion=:codigoSolicitudCesionDPF";

                OracleCommand myCMD = new OracleCommand(sql, cn);
                myCMD.CommandType = CommandType.Text;
                myCMD.Parameters.Add("codigoSolicitudCesionDPF", codigoSolicitud);
                DataSet ds = DevolverDataSet(myCMD, out sError);
                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return null;
            }

        }

        //--24/02/2023
        //--DPF_SMART/CertificadoPlazoFijoSMART.aspx
        public DataSet CargarCertificadoCesion(string sCodigoEmpresa, string sCodigoPlazo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PLAZO_FIJO_SMART.P_BUSCA_CERTIFICADO_CESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add("C_BUSCA_CERTIFICADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_BENEFICIARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

    }

}
