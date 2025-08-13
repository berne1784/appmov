using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
using CapaModelo;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using static System.Collections.Specialized.BitVector32;
using System.Data.SqlClient;


namespace CapaTransferencias
{
    public class clsTransferencias : clsConectar
    {
        public clsTransferencias(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //18/07/2016
        /***************TransferenciasInternas.aspx*/
        public DataSet CargarNumCuenta(string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_PRODUCTOS_ORIGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("sCedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("Datos_Prod_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //18/07/2016
        /***************TransferenciasInternas.aspx*/
        public DataSet CargarCuentaDestino(string sNumCuenta, string sCodProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_SOCIO_DESTINO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("sNumCuenta", OracleDbType.NVarchar2, 200)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("sCodProd", OracleDbType.Decimal)).Value = sCodProducto;

            myCMD.Parameters.Add(new OracleParameter("Datos_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //06/08/2018
        //************************Tranferencias Internas
        public DataSet ListarCuentasDestino(string sCodEmpresa, string sCodSocio, string sCodigoProducto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONS_CUENTAS_TRANSF_INT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;            

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;


            // Se agrega este parametro para poder sacar cuentas de destino con otros productos
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodigoProducto;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return ds;
        }


        //14/03/2016
        /*************Transacciones/TransferenciasInternas.aspx********/
        public Boolean GuardarTransInternas(string sCodProductoOri, string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                            string ValTrans,

                                            string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                            string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                            string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                            string sErrorDescripcion, string sCliIdentificacionOrigen, string sCliIdentificacionDestino,
                                            string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                            string sCliCodigoCore, string sInOut, string sTipoTransferencia,
                                            out string sPvError, out string sNumTran, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_GRABA_TRANSFER_CUEN", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProductoOri;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_ORI", OracleDbType.Decimal)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO_D", OracleDbType.Decimal)).Value = sCodProDes;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_D", OracleDbType.Decimal)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TRANSF", OracleDbType.Decimal)).Value = ValTrans;            

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("NUMERO_TRANSACCION", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            sNumTran = parameter2.Value.ToString();

            if (!r || sPvError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentaorigen", OracleDbType.NVarchar2, 100)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentadestino", OracleDbType.NVarchar2, 100)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranplataforma", OracleDbType.NVarchar2, 200)).Value = sTranPlataforma;
            //myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTranFecha).ToString("dd/MM/yyyy hh:mm:ss")));
            DateTime fecha = DateTime.Now;
            myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(fecha);

            myCMD.Parameters.Add(new OracleParameter("Pv_trandispositivo", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranreferencia", OracleDbType.NVarchar2, 200)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranobservaciones", OracleDbType.NVarchar2, 200)).Value = sTranObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_transubtipo", OracleDbType.NVarchar2, 200)).Value = sTranSubtipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_serid", OracleDbType.NVarchar2, 200)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_sernombre", OracleDbType.NVarchar2, 100)).Value = sSerNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_tranvalor", OracleDbType.Decimal)).Value = ValTrans;
            myCMD.Parameters.Add(new OracleParameter("Pv_estadotransaccion", OracleDbType.NVarchar2, 100)).Value = sEstadoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_trannumeromovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranmensaje", OracleDbType.NVarchar2, 200)).Value = sTranMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_errorcodigo", OracleDbType.Decimal)).Value = sErrorCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errortipo", OracleDbType.NVarchar2, 200)).Value = sErrorTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errordescripcion", OracleDbType.NVarchar2, 200)).Value = sErrorDescripcion;

            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionOrigen", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliNombreCompletoDestino", OracleDbType.NVarchar2, 200)).Value = sCliNombresCompletoDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoInsFinanciera", OracleDbType.NVarchar2, 200)).Value = sCodigoIndFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoTipoCuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliCodigoCore", OracleDbType.NVarchar2, 200)).Value = sCliCodigoCore;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoMovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_In_Out", OracleDbType.NVarchar2, 200)).Value = sInOut;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Transf", OracleDbType.NVarchar2, 200)).Value = sTipoTransferencia;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;           
        }

        /**
         * Registro en BD de todos los pagos que se hacen a comercios
         */
        public Boolean RegistroPagosComercios(string sNumTran, string sNumCuentaOri,string sCodNumCuenDes,  string ValTrans, 
                                              string sTranPlataforma,string sTranDispositivo, string sSerNombre, 
                                              string sCliIdentificacionOrigen, string sCliIdentificacionDestino,
                                              string sCliNombresCompletoDestino, string strCodigoQr,
                                              out string sPvError, out string sError)
        {

            Boolean r = false;
            cn.Open();
            var codigoQrArray = strCodigoQr.Split('.');

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_REGISTRO_PAGO_COMERCIO", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = codigoQrArray[0];
            myCMD.Parameters.Add(new OracleParameter("PN_CBS_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = codigoQrArray[1];
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA_DESTINO", OracleDbType.Decimal)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA_ORIGEN", OracleDbType.Decimal)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("PV_IDENTIFICACION_SOCIO_DEBITO", OracleDbType.NVarchar2)).Value = sCliIdentificacionOrigen;
            myCMD.Parameters.Add(new OracleParameter("PV_IDENTIFICACION_SOCIO_CREDITO", OracleDbType.NVarchar2)).Value = sCliIdentificacionDestino;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CAJA", OracleDbType.NVarchar2)).Value = codigoQrArray.Length > 2 ? codigoQrArray[2] : "0";
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_PAGADO", OracleDbType.Decimal)).Value = ValTrans;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES_SOCIO_CREDITO", OracleDbType.NVarchar2)).Value = sCliNombresCompletoDestino;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_SOCIO_DEBITO", OracleDbType.NVarchar2)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA_PAGO", OracleDbType.NVarchar2)).Value = sTranPlataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_INFORMACION_DISPOSITIVO", OracleDbType.NVarchar2)).Value = sTranDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = sSerNombre;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;



            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (!r || sPvError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            // Registros para cashback




            return r;
        }

        /**
         * Registro en BD de todos los pagos que se hacen a comercios
         */
        public Boolean RegistroPagosComerciosPremios(string codigoSocio, string codigoMovimiento, string sNumCuentaOri, string ValTrans,
                                                     string strCodigoQr, string estado, out string sPvError, out string sError)
        {

            Boolean r = false;
            cn.Open();
            var codigoQrArray = strCodigoQr.Split('.');

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_REGISTRO_PAGO_COMERCIO_PROMO", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = codigoQrArray[0];
            myCMD.Parameters.Add(new OracleParameter("PN_CBS_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = codigoQrArray[1];
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = codigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA_ORIGEN", OracleDbType.Decimal)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_PAGADO", OracleDbType.Decimal)).Value = ValTrans;
            myCMD.Parameters.Add(new OracleParameter("PN_ESTADO", OracleDbType.Varchar2)).Value = estado;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;


            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (!r || sPvError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            return r;
        }


        /**
         * Obtener cuantas transacciones se tiene por abreviado y codigo de socio
         */
        public DataSet ConsultaTransacciones(string codigoSocio, out string sPV_Error, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_OBTENER_NUMERO_TRANSACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_ABREVIADO", OracleDbType.Varchar2)).Value = "N/D PBILL";
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            return dt;
        }


        //25/01/202
        /*************Transacciones/TransferenciasInternasBilletera.aspx********/
        public Boolean GuardarTransInternasBilletera(string stipoPago,string sCodProductoOri, string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                            string ValTrans,

                                            string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                            string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                            string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                            string sErrorDescripcion, string sCliIdentificacionOrigen, string sCliIdentificacionDestino,
                                            string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                            string sCliCodigoCore, string sInOut, string sTipoTransferencia,
                                            out string sPvError, out string sNumTran, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PAGO_AGIL.P_GRABA_TRANSFER_CUEN", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_COMERCIO", OracleDbType.Decimal)).Value = stipoPago;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProductoOri;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_ORI", OracleDbType.Decimal)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO_D", OracleDbType.Decimal)).Value = sCodProDes;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_D", OracleDbType.Decimal)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TRANSF", OracleDbType.Decimal)).Value = ValTrans;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("NUMERO_TRANSACCION", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            sNumTran = parameter2.Value.ToString();

            if (!r || sPvError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PAGO_AGIL.P_TRAMAS_TRANSFERENCIAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentaorigen", OracleDbType.NVarchar2, 100)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentadestino", OracleDbType.NVarchar2, 100)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranplataforma", OracleDbType.NVarchar2, 200)).Value = sTranPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTranFecha).ToString("dd/MM/yyyy hh:mm:ss")));
            myCMD.Parameters.Add(new OracleParameter("Pv_trandispositivo", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranreferencia", OracleDbType.NVarchar2, 200)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranobservaciones", OracleDbType.NVarchar2, 200)).Value = sTranObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_transubtipo", OracleDbType.NVarchar2, 200)).Value = sTranSubtipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_serid", OracleDbType.NVarchar2, 200)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_sernombre", OracleDbType.NVarchar2, 100)).Value = sSerNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_tranvalor", OracleDbType.Decimal)).Value = ValTrans;
            myCMD.Parameters.Add(new OracleParameter("Pv_estadotransaccion", OracleDbType.NVarchar2, 100)).Value = sEstadoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_trannumeromovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranmensaje", OracleDbType.NVarchar2, 200)).Value = sTranMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_errorcodigo", OracleDbType.Decimal)).Value = sErrorCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errortipo", OracleDbType.NVarchar2, 200)).Value = sErrorTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errordescripcion", OracleDbType.NVarchar2, 200)).Value = sErrorDescripcion;

            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionOrigen", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliNombreCompletoDestino", OracleDbType.NVarchar2, 200)).Value = sCliNombresCompletoDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoInsFinanciera", OracleDbType.NVarchar2, 200)).Value = sCodigoIndFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoTipoCuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliCodigoCore", OracleDbType.NVarchar2, 200)).Value = sCliCodigoCore;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoMovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_In_Out", OracleDbType.NVarchar2, 200)).Value = sInOut;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Transf", OracleDbType.NVarchar2, 200)).Value = sTipoTransferencia;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //10/07/2016
        /***************TransfereniasSPI.aspx*/
        public DataSet CargarTipInsFinan(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_TIPOS_INSTITUCIONES_FIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("C_TIPINSTFINAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            return dt;
        }

        //18/07/2016
        /****************TransferenciasSPI.aspx*/
        public DataSet CargarInstituciones(string sCodInsFinan, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSTITUCIONES_FINANCIERAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoInstFinan", OracleDbType.Decimal)).Value = sCodInsFinan;

            myCMD.Parameters.Add(new OracleParameter("C_INSTFINAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            return dt;

        }

        
        /// <summary>
        /// Metodo para enviar el listado de las instituciones financieras
        /// </summary>
        /// <param name="sError"></param>
        /// <param name="sPvError"></param>
        /// <returns></returns>
        public DataSet ListarInstitucionesFin(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_LIST_INST_FIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("C_INSTFINAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            return dt;

        }

        //18/07/2016
        /****************Transacciones/TransferenciasSPI.aspx*/
        public DataSet CargarTipCuenta(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_TIPOS_CUENTAS_FINANCIERAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("C_TIPOSCUENTASFINAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;            

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            return dt;
        }


        //14/03/2016
        /******************PARA VALIDAR LA CEDULA/RUC*********/
        public Boolean ValidaRUC_ID(string sNumID, out string sPVError, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_VALIDA_IDENTIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        // 23/12/2022
        /***** Integrar validacion de tipo de identificacion para pago diecto *****/

        public DataSet Valida_TIPO_ID(string sNumID, out string tipo, out string sPVError, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_TIPO_IDENTIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_tipo", OracleDbType.NVarchar2, 100);
            paramter0.Direction = ParameterDirection.Output;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            tipo = Convert.ToString(paramter0.Value);

            return dt;
        }

        //14/07/2016
        /************TransferenciasSPI.aspx*******/
        public DataSet Movimientos(string sCuenta, string sCodProducto, string sCodActiFinan, string sCodTransa, string sCodConcepto, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MOVIMIENTOS_CONSEP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActiFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSACCION", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();            

            return dt;
        }

        //14/07/2016
        /************Transacciones/TransferenciasSPI.aspx*******/
        public DataSet ValidaCupoSPI(string sCodSocio, string sCodProducto, string sCuenta, string sMoneda, string sValEfec, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_VALIDA_CUPO_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TRANSF", OracleDbType.Decimal)).Value = sValEfec;

            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //18/07/2016
        /************TransferenciasSPI.aspx*******/
        public Boolean GuardarSPI(string sCodEmpresa, string sCodActiFinan, string sTipCli, string sCodProducto, string sMoneda, string sCodConcepto,
                                  string sCuenta, string sCedula, string sCodTransa, string sNumCmpte, string sValEfec, string sValCheque, string sObser,
                                  string sCodSucursal, string sCodAgencia, string sMaquina, string sCodUsuario, out string sNumTran, out string sPvError,
                                  string sTransFecha, string sTransCuenta, string sTransDuenio, string sTransBanco, string sTransTipCuenta,
                                  string sTranSucursal, string sTranAgencia, out string sFechaVal, string sCedDestino, string sOriOrdenPago,
                                  string sConcepOrdenPago, string sTipInsFinan,

                                  string sCuenNumeroCuentaOrigen, string sCuenNumeroCuentaDestino, string sTranPlataforma,
                                  string sTranFecha, string sTranDispositivo, string sTranReferencia,
                                  string sTranSubtipo, string sSerId, string sSerNombre, string sEstadoTransaccion,
                                  string sTranMensaje, string sErrorCodigo, string sErrorTipo, string sErrorDescripcion,
                                  string sCliCodigoCore, string sInOut, string sTipoTransferencia, out string sError)
        {
            Boolean r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_GENERA_MOVIMIENTOS.P_TRANSACCIONTRANSF", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_ActividadFinanciera", OracleDbType.Decimal)).Value = sCodActiFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoCliente", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Moneda", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoConcepto", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta", OracleDbType.NVarchar2, 200)).Value = sCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTrx", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumeroCmpte", OracleDbType.NVarchar2, 200)).Value = "P-" + sNumCmpte;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValEfec;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = sValCheque;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = "Web-" + sObser;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoAgencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            //
            OracleParameter parameter3 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            parameter3.Direction = ParameterDirection.Output;

            OracleParameter parameter4 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            parameter4.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pd_transfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTransFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_transcuenta", OracleDbType.NVarchar2, 200)).Value = sTransCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_transduenio", OracleDbType.NVarchar2, 200)).Value = sTransDuenio;
            myCMD.Parameters.Add(new OracleParameter("Pn_transbanco", OracleDbType.Decimal)).Value = sTransBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_transtipcue", OracleDbType.NVarchar2, 200)).Value = sTransTipCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_transSucursal", OracleDbType.Decimal)).Value = sTranSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_transAgencia", OracleDbType.Decimal)).Value = sTranAgencia;

            OracleParameter parameter5 = myCMD.Parameters.Add("pd_fechavalor", OracleDbType.Date);
            parameter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pv_ceduladestino", OracleDbType.NVarchar2, 200)).Value = sCedDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_OrigenOrdenPago", OracleDbType.NVarchar2, 200)).Value = sOriOrdenPago;
            myCMD.Parameters.Add(new OracleParameter("pv_ConceptoOrdenPago", OracleDbType.NVarchar2, 200)).Value = sConcepOrdenPago;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_IntFinan", OracleDbType.NVarchar2, 200)).Value = sTipInsFinan;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumTran = parameter3.Value.ToString();
            sPvError = parameter4.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter4.Value.ToString();
            sFechaVal = parameter5.Value.ToString();

            if (!r || sPvError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            /*
             * Comentar y agregar en efectivizacion de transferencia
             */
            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentaorigen", OracleDbType.NVarchar2, 100)).Value = sCuenNumeroCuentaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentadestino", OracleDbType.NVarchar2, 100)).Value = sCuenNumeroCuentaDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranplataforma", OracleDbType.NVarchar2, 200)).Value = sTranPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTranFecha).ToString("dd/MM/yyyy hh:mm:ss")));
            myCMD.Parameters.Add(new OracleParameter("Pv_trandispositivo", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranreferencia", OracleDbType.NVarchar2, 200)).Value = sTranReferencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranobservaciones", OracleDbType.NVarchar2, 200)).Value = sObser;
            myCMD.Parameters.Add(new OracleParameter("Pv_transubtipo", OracleDbType.NVarchar2, 200)).Value = sTranSubtipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_serid", OracleDbType.NVarchar2, 200)).Value = sSerId;
            myCMD.Parameters.Add(new OracleParameter("Pv_sernombre", OracleDbType.NVarchar2, 100)).Value = sSerNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_tranvalor", OracleDbType.Decimal)).Value = sValEfec;
            myCMD.Parameters.Add(new OracleParameter("Pv_estadotransaccion", OracleDbType.NVarchar2, 100)).Value = sEstadoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_trannumeromovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranmensaje", OracleDbType.NVarchar2, 200)).Value = sTranMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_errorcodigo", OracleDbType.Decimal)).Value = sErrorCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errortipo", OracleDbType.NVarchar2, 200)).Value = sErrorTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errordescripcion", OracleDbType.NVarchar2, 200)).Value = sErrorDescripcion;

            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionOrigen", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = sCedDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliNombreCompletoDestino", OracleDbType.NVarchar2, 200)).Value = sTransDuenio;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoInsFinanciera", OracleDbType.NVarchar2, 200)).Value = sTipInsFinan;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoTipoCuenta", OracleDbType.NVarchar2, 200)).Value = sTransTipCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliCodigoCore", OracleDbType.NVarchar2, 200)).Value = sCliCodigoCore;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoMovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_In_Out", OracleDbType.NVarchar2, 200)).Value = sInOut;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Transf", OracleDbType.NVarchar2, 200)).Value = sTipoTransferencia;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPvError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**20/04/2018
        /*************Service.cs/Trans_Int_Guardar_Transferencia********/
        public Boolean GuardarMensajesTransferencias(string sCuenNumeroCuentaOrigen, string sCuenNumeroCuentaDestino, string sTranPlataforma,
                                                     string sTranFecha, string sTranDispositivo, string sTranReferencia, string sTranObservaciones,
                                                     string sTranSubtipo, string sSerId, string sSerNombre, string sTranValor, string sEstadoTransaccion,
                                                     string sTranNumeroMovimiento, string sTranMensaje, string sErrorCodigo, string sErrorTipo, string sErrorDescripcion,
                                                     string sCodigoMovimiento, string sInOut, out string sError)
        {
            Boolean r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentaorigen", OracleDbType.NVarchar2, 100)).Value = sCuenNumeroCuentaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentadestino", OracleDbType.NVarchar2, 100)).Value = sCuenNumeroCuentaDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranplataforma", OracleDbType.NVarchar2, 200)).Value = sTranPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTranFecha).ToString("dd/MM/yyyy hh:mm:ss")));
            myCMD.Parameters.Add(new OracleParameter("Pv_trandispositivo", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranreferencia", OracleDbType.NVarchar2, 200)).Value = sTranReferencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranobservaciones", OracleDbType.NVarchar2, 200)).Value = sTranObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_transubtipo", OracleDbType.NVarchar2, 200)).Value = sTranSubtipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_serid", OracleDbType.NVarchar2, 200)).Value = sSerId;
            myCMD.Parameters.Add(new OracleParameter("Pv_sernombre", OracleDbType.NVarchar2, 100)).Value = sSerNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_tranvalor", OracleDbType.Decimal)).Value = sTranValor;
            myCMD.Parameters.Add(new OracleParameter("Pv_estadotransaccion", OracleDbType.NVarchar2, 100)).Value = sEstadoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_trannumeromovimiento", OracleDbType.Decimal)).Value = sTranNumeroMovimiento;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranmensaje", OracleDbType.NVarchar2, 200)).Value = sTranMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_errorcodigo", OracleDbType.Decimal)).Value = sErrorCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errortipo", OracleDbType.NVarchar2, 200)).Value = sErrorTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errordescripcion", OracleDbType.NVarchar2, 200)).Value = sErrorDescripcion;

            /*
             * myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionOrigen", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionOrigen;
             * myCMD.parameters.Add(new OracleParameter("Pv_cliIdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionDestino;
             * myCMD.Parameters.Add(new OracleParameter("Pv_cliNombreCompletoDestino", OracleDbType.NVarchar2, 200)).Value = sCliNombresCompletoDestino;
             * myCMD.parameters.Add(new OracleParameter("Pv_codigoInsFinanciera", OracleDbType.NVarchar2, 200)).Value = sCodigoIndFinanciera;
             * myCMD.Parameters.Add(new OracleParameter("Pv_codigoTipoCuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoTipoCuenta;
             * myCMD.Parameters.Add(new OracleParameter("Pv_cliCodigoCore", OracleDbType.NVarchar2, 200)).Value = sCliCodigoCore;
             */

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoMovimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("Pv_In_Out", OracleDbType.NVarchar2, 200)).Value = sInOut;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Length != 0)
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

        //15/03/2022
        /***********************************VALIDAR CUENTA DESTINO TRANSFERENCIAS INTERNAS V2*/
        public DataSet ValidaCtaDestTIV2(string sNumCuenta, string sCodProd, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_VALIDA_CUENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //20/06/2022
        /***********************************VALIDAR CUENTA DESTINO TRANSFERENCIAS INTERNAS V2*/
        public DataSet ValidaCtaDestTIV3(string sNumCuenta, string sCodProd, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_VALIDA_CUENTA2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Varchar2)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //08/09/2018
        /***********************************VALIDAR CUENTA DESTINO TRANSFERENCIAS INTERNAS*/
        public DataSet ValidaCtaDestTI(string sNumCuenta, string sCodProd, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VALIDA_CUENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;
                        
            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //08/08/2018
        /***********************************GRABAR CUENTA DESTINO TRANSFERENCIAS INTERNAS*/
        public Boolean grabarCtaDestinoTI(string sOpcion, string sCodSocio, string sCodProducto, string sCodMoneda, string sAliasCuenta, 
                                          string sNumCuenta, string sEmail, out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABA_CUENTA_DEST_TI", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PV_ALIAS_CUENTA", OracleDbType.NVarchar2, 200)).Value = sAliasCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("PV_E_MAIL", OracleDbType.NVarchar2, 200)).Value = sEmail;            

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;                       

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Length != 0)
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

        //31/08/2018
        /*********************************************LISTA CUENTAS DESTINO SPI*/
        public DataSet ListarCtasDestinoSPI(string sCodEmpresa, string sCodSocio, string sTipo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONS_CUENTAS_TRANSF_EXT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = sTipo;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //31/08/2018
        /*********************************************LISTA DATOS DE LAS CUENTAS DESTINO SPI*/
        public DataSet ListarDatosCtasDestinoSPI(string sCodSocio, string sIDCuenta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONS_DATOS_CUEN_TRANSF_EXT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
          
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_ID", OracleDbType.Decimal)).Value = sIDCuenta;            

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        //31/08/2018
        /*********************************************GRABA CUENTAS DESTINO SPI*/
        public bool GrabarCtasDestinoSPI(string sOpcion, string sCodSocio, string sTipo, string sAliasCuentaDest, string sTipoInstExt, string sNomInstExt, 
                                         string sNomBeneficiario, string sTipoIdBenefi, string sIdBenefi, string sTipoCtaBenefi,
                                         string sNumCuentaBenefi, string sEmail, string sNumCuentaFin, string sNumId, string sTelefono,
                                         out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABA_CUENTA_DEST_TR_EXT", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO_ORIGEN", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("PV_ALIAS_CUENTA_DESTINO", OracleDbType.NVarchar2)).Value = sAliasCuentaDest;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_INSTFINAN_DESTINO", OracleDbType.NVarchar2)).Value = sTipoInstExt;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_INSTFINAN_DESTINO", OracleDbType.NVarchar2)).Value = sNomInstExt;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_BENEF_DESTINO", OracleDbType.NVarchar2)).Value = sNomBeneficiario;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPOID_BENEF_DESTINO", OracleDbType.NVarchar2)).Value = sTipoIdBenefi;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMEROID_BENEF_DESTINO", OracleDbType.NVarchar2)).Value = sIdBenefi;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPOCTA_BENEF_DESTINO", OracleDbType.NVarchar2)).Value = sTipoCtaBenefi;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMEROCTA_BENEF_DESTINO", OracleDbType.NVarchar2)).Value = sNumCuentaBenefi;
            myCMD.Parameters.Add(new OracleParameter("PV_E_MAIL", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_cuenta_finan", OracleDbType.NVarchar2)).Value = sNumCuentaFin;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_id", OracleDbType.Decimal)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("Pv_telefono_destino", OracleDbType.NVarchar2)).Value = sTelefono;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

        //18/09/2018
        /*
         * RETIROS DE DINERO
        */
        public DataSet CargarNumCuentaRetiro(string sCodSocio, string sTipo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CUENTAS_TRANSA_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;            
            myCMD.Parameters.Add(new OracleParameter("Datos_Prod_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        //07/02/2022
        /*
         * RETIROS DE DINERO
        */
        public DataSet CargarNumCuentaRetiroV2(string sCodSocio, string sTipo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_CUENTAS_TRANSA_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Datos_Prod_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public bool GrabarOrdenRetiro(string sLugarTransaccion, out string sNumAutorizacion, string sNumCuenta, string sCodSocio, string sCodProd,
                                           string sCodActFinan, string sCodTransa, string sCodConcepto, string sTotalTransa, 
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ORDENA_TRANSAC_WEB", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSACCION", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TRANSA", OracleDbType.Decimal)).Value = sTotalTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_MOVI_OBSERVAC", OracleDbType.NVarchar2)).Value = sMoviObservacion;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_BENEFICIARIO", OracleDbType.NVarchar2)).Value = sNomBenefi;
            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_BENEFICIARIO", OracleDbType.NVarchar2)).Value = sCedulaBenefi;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PV_DISPOSITIVO", OracleDbType.NVarchar2)).Value = sDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_LATITUD", OracleDbType.NVarchar2)).Value = sLatitud;
            myCMD.Parameters.Add(new OracleParameter("PV_LONGITUD", OracleDbType.NVarchar2)).Value = sLongitud;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_DISPOSITIVO", OracleDbType.NVarchar2)).Value = sIdDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BLOQUEO", OracleDbType.Decimal)).Value = 12;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_celular", OracleDbType.NVarchar2)).Value = sCelular;
            myCMD.Parameters.Add(new OracleParameter("Pv_correo_electronico", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_Lugar_Transaccion", OracleDbType.NVarchar2)).Value = sLugarTransaccion;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_numero_autorizacion", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumAutorizacion = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

        public DataSet ListarTransaccionesAuto(string sCodSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_LISTA_TRANSA_AUTORIZADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            
            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet ListarDetalleTransasAuto(string sCodSocio, string sCedulaBenefi, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DETALLE_TRANSA_AUTORIZADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula_Beneficiario", OracleDbType.NVarchar2)).Value = sCedulaBenefi;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet ListarTransPersonasEfect(string sCodSocio, string sFecIni, string sFecFin, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_LISTA_TRANSA_EFECTIVIZADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecFin).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet ListarTransEfect(string sCodSocio, string sFecIni, string sFecFin, string sCedulaBenefi, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DETALLE_TRANSA_EFECTIVIZADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula_Beneficiario", OracleDbType.NVarchar2)).Value = sCedulaBenefi;

            myCMD.Parameters.Add(new OracleParameter("C_CONSULTAS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;


            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public bool EliminarTransaccionAuto(string sNumAuto, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ELIMINA_TRANSA_AUTORIZADA", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumAuto;

            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            
            if(sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        /*
         *FIN RETIROS DE DINERO
        */

        /**
         * Autorizacion Creditos
         */
        public bool AutorizarRetiroCredito(string sCodUsuario, string sCodSocio, string sNumCredito, string sValorAutoriza, 
                                           string sPlataforma, string sCodigoMaquina, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_AUTORIZAR_RETIRO_CRED", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_AUTORIZA", OracleDbType.Decimal)).Value = sValorAutoriza;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2)).Value = sCodigoMaquina;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool AutorizarCambioTasa(string sCodUsuario, string sCodSocio, string sNumCred, string sPlataforma, string sCodMaquina, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_AUTORIZA_CAMBIO_TASA", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2)).Value = sCodMaquina;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = 1;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
            else {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            
        }

        public bool mantenimientoFavoritos(string sCodSocio, string sCodProd, string sNumRef, string sDescripcion, string sOpcion, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_MANT_FAVORITOS_PAGOS_V2", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_REFERENCIA", OracleDbType.NVarchar2)).Value = sNumRef;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 1)).Value = sOpcion;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        


        /**
         * Ahorro movil
         */
        public bool GrabarContratoAhorroMovil(string sCodEmpresa, //1
                                              string sCodSucursal,
                                              string sCodMoneda,
                                              string sCodActFinanciera, //3
                                              string sCodTipoCli, //1
                                              string sCodSocio,
                                              string sCodProducto,
                                              string sCuenNumCuenta,
                                              string sCapital,
                                              string sDiasPlazo,
                                              string sTasaInteres, //0
                                              string sTieneRetencion, //N
                                              string sHost,
                                              string sPlataforma,
                                              string sPorcentajeImpRenta, //0
                                              string sObservaciones,
                                              string sFechaVencimiento,
                                              out string sCodAhorroMovil,// in out 0
                                              out string sPVError,
                                              out string sError)
        {
            bool r = false;
            sCodAhorroMovil = "";
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_ahorro_movil.P_GRABAR_CONTRATO", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_deb", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sCuenNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = 3;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = sCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2)).Value = sTieneRetencion;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vencimiento", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pv_Plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = 3; // 3 = Ahorro movil
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Codigo_ahorro_movil", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = 0;

            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodAhorroMovil = paramter1.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool PrecancelarContratoAhorroMovil(string sCodAhorroMovil, string sPlataforma, string sTerminal, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_ahorro_movil.P_PRECANCELA_AHORRO_MOVIL", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AHORRO_MOVIL", OracleDbType.Decimal)).Value = sCodAhorroMovil;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2)).Value = sTerminal;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool EnviarSolicitudAplazamientoCuota(string sCodigoEmpresa, string sNumeroCredito, string sNumeroCuota, string sCodigoSocio,
                string sMora, string sMotivo, string sComentarios, out string sPVMensaje, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_servicios_web.P_SOLICITUD_APLAZAMIENTO_CRED", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUOTAS", OracleDbType.Decimal)).Value = sNumeroCuota;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_MORA", OracleDbType.NVarchar2)).Value = sMora;
            myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO", OracleDbType.NVarchar2)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("PV_COMENTARIOS", OracleDbType.NVarchar2)).Value = sComentarios;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            OracleParameter parameter3 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 200);
            parameter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            sPVMensaje = parameter3.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter3.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet ValidarCupoATM(string sCodigoSocio, string sValorRetiro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EXTREME_ALL_SOFTWARE.P_VALIDA_CUPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Ln_ValorRetiro", OracleDbType.Decimal)).Value = sValorRetiro;

            myCMD.Parameters.Add(new OracleParameter("C_DatosGen", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        //Transferencias Masivas
        public Boolean GuardarTransInternasMasiva(string numTransaccion, BenficiarioTransferenciaInt[] beneficiarios,
                                            string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                            string sTranSubtipo, string sSerId, string sSerNombre,
                                            string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                            string sErrorDescripcion, string sCliIdentificacionOrigen,
                                            string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                            string sCliCodigoCore, string sInOut, string sTipoTransferencia,
                                            string sidDispositivo, string sEmpresa, string sCodLista,
                                            out string sPvError, out string[] NumTranArray, out string sError)
        {
            Boolean r = false;

            sPvError = "Error en loop for";
            string sNumTran = "N/A";
            sError = "Error en loop for";

            NumTranArray = new string[beneficiarios.Length];

            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD;

            decimal total = 0;

            for (int i = 0; i < beneficiarios.Length; i++)
            {
                myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_GRABA_TRANSFER_CUEN", cn);
                myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_GRABA_TRANSFER_CUEN_GEN", cn);
                myCMD.Transaction = myTrans;

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = beneficiarios[i].sCodProductoOri;
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_ORI", OracleDbType.Decimal)).Value = beneficiarios[i].sNumCuentaOri;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO_D", OracleDbType.Decimal)).Value = beneficiarios[i].sCodProDes;
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_D", OracleDbType.Decimal)).Value = beneficiarios[i].sCodNumCuenDes;
                myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TRANSF", OracleDbType.Decimal)).Value = beneficiarios[i].sValTrans;

                total += decimal.Parse(beneficiarios[i].sValTrans);

                OracleParameter parameter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                parameter1.Direction = ParameterDirection.Output;

                OracleParameter parameter2 = myCMD.Parameters.Add("NUMERO_TRANSACCION", OracleDbType.NVarchar2, 200);
                parameter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
                sNumTran = parameter2.Value.ToString();
                NumTranArray[i] = sNumTran;

                if (!r || sPvError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentaorigen", OracleDbType.NVarchar2, 100)).Value = beneficiarios[i].sNumCuentaOri;
                myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentadestino", OracleDbType.NVarchar2, 100)).Value = beneficiarios[i].sCodNumCuenDes;
                myCMD.Parameters.Add(new OracleParameter("Pv_tranplataforma", OracleDbType.NVarchar2, 200)).Value = sTranPlataforma;
                try
                {
                    myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTranFecha).ToString("dd/MM/yyyy hh:mm:ss")));
                }
                catch (Exception ex)
                {
                    try
                    {

                        myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sTranFecha));
                    }
                    catch (Exception ex2)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                myCMD.Parameters.Add(new OracleParameter("Pv_trandispositivo", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
                myCMD.Parameters.Add(new OracleParameter("Pv_tranreferencia", OracleDbType.NVarchar2, 200)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("Pv_tranobservaciones", OracleDbType.NVarchar2, 200)).Value = beneficiarios[i].sTranObservaciones;
                myCMD.Parameters.Add(new OracleParameter("Pv_transubtipo", OracleDbType.NVarchar2, 200)).Value = sTranSubtipo;
                myCMD.Parameters.Add(new OracleParameter("Pv_serid", OracleDbType.NVarchar2, 200)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("Pv_sernombre", OracleDbType.NVarchar2, 100)).Value = sSerNombre;
                myCMD.Parameters.Add(new OracleParameter("Pn_tranvalor", OracleDbType.Decimal)).Value = beneficiarios[i].sValTrans;
                myCMD.Parameters.Add(new OracleParameter("Pv_estadotransaccion", OracleDbType.NVarchar2, 100)).Value = sEstadoTransaccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_trannumeromovimiento", OracleDbType.Decimal)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("Pv_tranmensaje", OracleDbType.NVarchar2, 200)).Value = sTranMensaje;
                myCMD.Parameters.Add(new OracleParameter("Pn_errorcodigo", OracleDbType.Decimal)).Value = sErrorCodigo;
                myCMD.Parameters.Add(new OracleParameter("Pv_errortipo", OracleDbType.NVarchar2, 200)).Value = sErrorTipo;
                myCMD.Parameters.Add(new OracleParameter("Pv_errordescripcion", OracleDbType.NVarchar2, 200)).Value = sErrorDescripcion;

                myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionOrigen", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionOrigen;
                myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = beneficiarios[i].sCliIdentificacionDestino;
                myCMD.Parameters.Add(new OracleParameter("Pv_cliNombreCompletoDestino", OracleDbType.NVarchar2, 200)).Value = beneficiarios[i].sCliNombresCompletoDestino;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigoInsFinanciera", OracleDbType.NVarchar2, 200)).Value = sCodigoIndFinanciera;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigoTipoCuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoTipoCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_cliCodigoCore", OracleDbType.NVarchar2, 200)).Value = sCliCodigoCore;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigoMovimiento", OracleDbType.Decimal)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("Pv_In_Out", OracleDbType.NVarchar2, 200)).Value = sInOut;
                myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Transf", OracleDbType.NVarchar2, 200)).Value = sTipoTransferencia;

                OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                parameterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //Registra la transaccion masiva
                myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GUARDA_TRANSACCIONES_MASIVOS", cn);
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_secuencia", OracleDbType.Decimal)).Value = sCodLista;//codigo de la lista del socio
                myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2)).Value = sidDispositivo;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento", OracleDbType.Decimal)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = beneficiarios[i].sCodProductoOri;
                myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = beneficiarios[i].sNumCuentaOri;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoReporte", OracleDbType.Decimal)).Value = numTransaccion;
                OracleParameter parameter102 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                parameter102.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = parameter102.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter102.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //Acredita puntos al socio ROLES_PAGO
                myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA", cn);
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PV_SERVICIO", OracleDbType.NVarchar2)).Value = "ROLES_PAGO";
                myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = "APP";
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2)).Value = sidDispositivo;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = beneficiarios[i].sCodNumCuenDes;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = beneficiarios[i].sCodProDes;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_REFERENCIA", OracleDbType.Decimal)).Value = numTransaccion;

                OracleParameter parameter103 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                parameter103.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = parameter103.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter103.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

            }

            myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_MENSAJE_TRANSF_NOMINA_APP", cn);
            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Transf", OracleDbType.Decimal)).Value = numTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_TotalTransf", OracleDbType.Decimal)).Value = total;

            OracleParameter parameter5 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            parameter5.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


            myTrans.Commit();
            cn.Close();
            return r;
        }

        public bool MantenimientoListaFavoritoMasivaCabecera(string sCodEmpresa, string sCodListaIn, out string sCodListaOut, string sCodSocio, string sNombreLista, string sListaDefecto, string sAccion, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GUARDA_CABECERA_FAVORITOS_MASIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_codigo_secuencia", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = sCodListaIn;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_nombre_lista", OracleDbType.NVarchar2)).Value = sNombreLista;
            myCMD.Parameters.Add(new OracleParameter("Pv_lista_por_defecto", OracleDbType.NVarchar2)).Value = sListaDefecto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodListaOut = paramter1.Value.ToString();

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public bool MantenimientoListaFavoritoMasivaDetalle(string sCodEmpresa, string sCodLista, string sCodProducto, string sCodMoneda, string sNumeroCuenta, string sHabilitado, string sValor, string sAccion, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GUARDA_DETALLE_FAVORITOS_MASIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_secuencia", OracleDbType.Decimal)).Value = sCodLista;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Habilitado", OracleDbType.NVarchar2)).Value = sHabilitado;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet ConsultaFavoritosCabeceraMasiva(string sCodigoEmpresa, string sCodigoSocio, out string sPVError, out string sError)
        {
            sPVError = "";

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_FAVORITOS_MASIVO_CAB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add(new OracleParameter("C_CabFavoritos", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet ConsultaFavoritosDetalleMasiva(string sCodigoEmpresa, string sCodigoCabecera, string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_FAVORITOS_MASIVO_DET", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_secuencia", OracleDbType.Decimal)).Value = sCodigoCabecera;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add(new OracleParameter("C_DetFavoritos", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        //29/05/2023
        /***********************************    ENVIO DE MENSAJES A CAJAS DE DESTINO CODIGO QR      *************/
        public DataSet EnvioNotificacionCajarQr(string sCodigoQr, string sNumTransaccion, string identificadorDestino, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_ENVIO_CORREO_SMS_CAJA_QR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;



            myCMD.Parameters.Add(new OracleParameter("pv_codigo_qr", OracleDbType.NVarchar2)).Value = sCodigoQr;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_transaccion", OracleDbType.Decimal)).Value = sNumTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_identificacion_destino", OracleDbType.Decimal)).Value = identificadorDestino;



            myCMD.Parameters.Add(new OracleParameter("C_DATOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;



            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;



            DataSet dt = DevolverDataSet(myCMD, out sError);



            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();



            return dt;
        }


        public bool AcreditacionBilletera(string sCodigoEmpresa,
                                       string sCodigoTipoCliente, string sCodigoSucursal, string sCodigoAgencia, string sCodigoProducto,
                                       string sCodigoTransaccion, string sCodigoConcepto, string sNumeroCuenta,
                                       string sIdentificacion, string sNumeroComprobante, string sValorEfectivo, string sObservaciones,
                                       string sMaquina, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                       out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,
                                       out string sPVError, out string sError)
        {
            bool r = false;
            decimal sDecimal;
            string sCuentaContable = ""; sDevFecha = ""; sDevConcep = ""; sDevNumeTransaccion = ""; sPVError = "";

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

                //Realiza la transacción 

                myCMD.CommandText = "COOPCREA.PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValorEfectivo;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = 3;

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
                    myTrans.Commit();
                    cn.Close();
                    return r;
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
                    r = false;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                myTrans.Rollback();
                cn.Close();
                sError = "" + ex.Message + " Linea: ";
                return r;
            }
        }

        public bool BlockUser(string codigoEmpresa, string codigoSocio, string estado, string codigoUsuario, string observaciones, out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ACTIVA_DESACTIVA_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Lv_estado", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;

            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0 && r)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }
    }


}
