using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using CapaConsultas.Modelos;

namespace CapaConsultas
{
    public class clsConsultas : clsConectar
    {
        public clsConsultas(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //10/11/2018
        //********************DIRECCIONES SUCURSALES
        public DataSet DireccionesSucursales(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_SUCURSALES_DIRECCION2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;                        

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet SucursalesCanje(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_SUCURSALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //10/11/2018
        //********************DIRECCIONES ATMS
        public DataSet DireccionesATMS(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DIRECCION_ATMS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //14/10/2022
        //********************DIRECCIONES ATMS por zonas
        public DataSet DireccionesATMSZonas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DIRECCION_ATMS_ZONAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //20/06/2016
        //******************UsuarioEstadoEconomico'
        public DataSet devuelveEstadoEconomicoSocio(string sCodEmp, string sCodSocio, out string sCodSucPer, out string sNomSucPer,
                                                    out string sCodAgenPer, out string sNomAgenPer, out string sNumID, out string sCambioSucursal,
                                                    out string sMensajeCambio, out string sNombreSocio, out string sMensajeria, out string sError)
        {//estadoEconomico.aspx
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ESTADO_ECONOMICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("PN_COD_SUC_PERTENECE", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_NOM_SUC_PERTENECE", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("PN_COD_AGE_PERTENECE", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            
            OracleParameter paramter4 = myCMD.Parameters.Add("PV_NOM_AGE_PERTENECE", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;

            OracleParameter paramter5 = myCMD.Parameters.Add("PV_NUMERO_ID", OracleDbType.NVarchar2, 200);
            paramter5.Direction = ParameterDirection.Output;

            OracleParameter paramter6 = myCMD.Parameters.Add("pv_cambia_sucursal", OracleDbType.NVarchar2, 200);
            paramter6.Direction = ParameterDirection.Output;

            OracleParameter paramter7 = myCMD.Parameters.Add("pv_mensaje_cambio_suc", OracleDbType.NVarchar2, 200);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter9 = myCMD.Parameters.Add("pv_nombre_socio", OracleDbType.NVarchar2, 200);
            paramter9.Direction = ParameterDirection.Output;

            // ==S ok   si N muestra mensaje
            myCMD.Parameters.Add("c_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_creditos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_inversiones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_AHORRO_MOVIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_garantias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_tarjetascredito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter8 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter8.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodSucPer = Convert.ToString(paramter1.Value);
            sNomSucPer = Convert.ToString(paramter2.Value);
            sCodAgenPer = Convert.ToString(paramter3.Value);
            sNomAgenPer = Convert.ToString(paramter4.Value);
            sNumID = Convert.ToString(paramter5.Value);
            sCambioSucursal = Convert.ToString(paramter6.Value);
            sMensajeCambio = Convert.ToString(paramter7.Value);
            sNombreSocio = Convert.ToString(paramter9.Value);

            sMensajeria = paramter8.Value.ToString();

            return dt;

        }

        //20/06/2016
        //******************UsuarioEstadoCuentaDatosCabecera
        public DataSet DatCabSocioEstadoCuenta(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                                         string sNumCuenta, string sCodUsuario, string sCodNomMaquina, out string sMensajeria, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_Datos_Cabecera", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_tipo_Cli", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 200)).Value = sCodNomMaquina;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("cuentasSocios_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensajeria = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //27/07/2018
        //******************UsuarioEstadoCuentaMovimientos
        public DataSet CargarDatosMovimientosSocios(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                            string sNumCuenta, string sFechaInicio, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_Movimientos_Cuenta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_tipo_Cli", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("C_Saldos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Momvimientos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //10/11/2018
        //******************************Grafico saldos cuentas
        public DataSet CargarSaldosCuentasGrafico(string sCodSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_SALDOS_CUENTAS_GRAFICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return ds;
        }


        //20/06/2016
        //******************UsuarioPagosCreditos
        public DataSet devuelveCreditos(string sCodEmp, string sCodMoneda, string sCodSocio, string sMCancelados, out string sMensajeria, out string sPv_Error, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_vercreditos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("lv_muestra_cancelados", OracleDbType.NVarchar2, 200)).Value = sMCancelados;

            myCMD.Parameters.Add("c_creditos_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sMensajeria = paramter1.Value.ToString();
            //sPv_Error = paramter2.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        //20/06/2016
        //******************UsuarioPagosCreditos
        public DataSet CargaP_CUENTAS_COBRAR(string sCodigoEmpresa, string sCodigoSocio, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_CUENTAS_COBRAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2, 20)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.NVarchar2, 20)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_CUENTAS_COB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPv_Error = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();

            return dt;
        }

        //31/07/2018
        //******************UsuarioPagosCreditos
        public DataSet devuelvePagosCuotasCreditos(string sCodEmp, string sCodMoneda, string sCodSocio, string sNumCred, 
                                                   out string pCuotaPend, out string pCuotaPendTotal, out string pFecCuotaPend, 
                                                   out string pCapitalPendiente, out string pTotalPendiente,
                                                   out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CUOTAS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_COdigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCred;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Cuota_Pendiente", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Cuotas_Total_Pendientes", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Fecha_Cuota_Pendiente", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Capital_Pendiente", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_total_pendiente", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUOTAS_TABLA_ORIGINAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTAS_TABLA_VARIABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTAS_PAGADAS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL_CUOTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            pCuotaPend = Convert.ToString(paramter1.Value);
            pCuotaPendTotal = Convert.ToString(paramter2.Value);
            pFecCuotaPend = Convert.ToString(paramter3.Value);
            pCapitalPendiente = Convert.ToString(paramter4.Value);
            pTotalPendiente = Convert.ToString(paramter5.Value);

            return ds;
        }


        //21/06/2016
        //******************UsuarioPagosCreditos
        public DataSet devuelvePagosCuotasDetalles(string sCodEmp, string sNumCred, string sNumPag, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_cuotas_pagadas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("pn_pago_numero", OracleDbType.Decimal)).Value = sNumPag;

            myCMD.Parameters.Add("c_cuotas_pagadas_detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //13/09/2018
        //***************************Datos Socios
        public DataSet verInformacionSocio(string sCodSocio, out string sPVerror, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("C_CONSULTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVerror = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            return ds;
        }

        //11/11/2018
        public DataSet obtenerUltimoAccesoPin(string sUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_OBTIENE_ULT_ACCESO_PIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;            

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            return ds;
        }

        //14/12/2018
        public DataSet ObtenerCreditosParaAutorizar(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_CRED_PARA_AUTORIZAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_CREDITOS_AUTORIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;        

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            return ds;
        }

        public DataSet obtenerContacto(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONTACTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONTACTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet obtenerFavoritos(string sCodSocio, string sCodProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_FAVORITOS_PAGOS_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2)).Value = sCodProducto;

            myCMD.Parameters.Add("C_FAVORITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet obtenerParametrosAhorroMovil(string sCodigoProducto, string sMonto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_MOVIL.P_CONSULTA_PARAMETROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = sMonto;
            myCMD.Parameters.Add("c_parametros_movil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            return ds;
        }

        public void ValidarSucursal(string sCodigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.p_valida_sucursal", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return;
        }

        public void ValidarProducto(string sCodigoProducto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VALIDA_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return;
        }

        public int ObtenerTiempoSeguridad(string sOpcion, out string sError)
        {
            // Opcion: TOKEN, CREDITO
            int minutos = 0;
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_TIEMPO_SEGURIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_tiempo_min", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            minutos = Convert.ToInt16(paramter1.Value.ToString());

            return minutos;
        }

        // Movimientos ahorro smart
        public DataSet EstadoCuentaAhorroSmart(string sCodEmpresa, string sCodSocio, string sFechaIni, string sFechaFin, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA_MNF.P_MOVIMIENTOS_CUENTA_MNF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_Saldos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Momvimientos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DetallePuntuacion(string codigosocio, string fecha, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_incentivos.p_detalle_puntos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigosocio;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fecha).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;            

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        /*
         * Procedimiento para mostrar detalle de egreso de puntos
         */
        public DataSet DetallePuntosEgreso(string codigosocio, string codigomovimiento, string fecha, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_DETALLE_PUNTOS_EGRESO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigosocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = codigomovimiento;
            

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        /*
         * Procedimiento para actualizar foto APP
         */
        public DataSet CheckPhotoUpdate(string sCodSocio, out bool sActualiza, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONS_FOTO_PERSONALIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramterActualiza = myCMD.Parameters.Add("Pv_actualiza", OracleDbType.NVarchar2, 1);
            paramterActualiza.Direction = ParameterDirection.Output;            

            myCMD.Parameters.Add("C_DATOS_FOTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 1000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sActualiza = paramterActualiza.Value.ToString().ToUpper().Equals("S");
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        /**
         * Obtiene los creditos vigentes no aplazados
         */
        public DataSet ListarCreditosVigentesNoAplazados(string sCodigoEmpresa, string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_LST_CRED_NO_APLAZADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 1000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public List<Sucursal> ObtenerSucursales(bool agregarAdminGen = false)
        {
            string sql = "";

            if(agregarAdminGen)
                sql = "select codigo_sucursal, descripcion from sifv_sucursales where codigo_empresa = 1";
            else
                sql = "select codigo_sucursal, descripcion from sifv_sucursales where codigo_sucursal <> 0 and codigo_empresa = 1";

            string sError;
            DataSet ds = CargarDatosSql(sql, out sError);
            if (sError.Length != 0)
                throw new Exception(sError);

            if (ds.Tables[0].Rows.Count == 0)
                throw new Exception("No se han podido recuperar las sucursales.");

            var sucursales = new List<Sucursal>();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                sucursales.Add(new Sucursal
                {
                    Codigo = int.Parse(ds.Tables[0].Rows[i]["codigo_sucursal"].ToString()),
                    Descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString()
                });
            }

            return sucursales;
        }
    }    
}
