using CapaDatos;
using CapaDeDatosBilleteraExterna.Models;
using CapaModelo;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosBilleteraExterna
{
    public class clsProcedimientosBilleteraExterna : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsProcedimientosBilleteraExterna(string sUser, string sPass, string sHost) : base(sUser, sPass, sHost)
        {
        }

        public Boolean GuardaDataGeneraCodigoQr(DataTransaccionGeneraQr dataQr, out string sError)
        {
            Boolean insert;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_INSERT_GENERATION_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_institucion", OracleDbType.Decimal, dataQr.codigoInstitucion, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_sucursal", OracleDbType.NVarchar2, dataQr.codigoSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":monto", OracleDbType.Decimal, dataQr.monto, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.NVarchar2, dataQr.codigoTransaccion, ParameterDirection.Input);
                myCMD.Parameters.Add(":terminal", OracleDbType.NVarchar2, dataQr.terminal, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion_socio", OracleDbType.NVarchar2, dataQr.identificacionSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion_cajera", OracleDbType.NVarchar2, dataQr.identificacionCajera, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombre_cajera", OracleDbType.NVarchar2, dataQr.nombreCajera, ParameterDirection.Input);
                myCMD.Parameters.Add(":ciudad", OracleDbType.NVarchar2, dataQr.ciudad, ParameterDirection.Input);
                myCMD.Parameters.Add(":direccion_sucursal", OracleDbType.NVarchar2, dataQr.direccionSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombre_sucursal", OracleDbType.NVarchar2, dataQr.nombreSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":estado", OracleDbType.NVarchar2, dataQr.estado, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_sucursal_entidad", OracleDbType.NVarchar2, dataQr.sucursalEntidadExterna, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert && sError.Length != 0)
                {
                    sError = "coopcrea.capta_billelect_externa: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                myTrans.Commit();
                cn.Close();
                return insert;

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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean GuardaDataPaymentCodigoQr(DataTransaccionGeneraQr dataQr, out string sError)
        {
            Boolean insert;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                //--Caduco el registro de la transaccion PENDIENTE
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_UPDATE_TRANSACTION_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.Decimal, dataQr.codigoTransaccion, ParameterDirection.Input);
                myCMD.Parameters.Add(":estado", OracleDbType.NVarchar2, "PENDIENTE", ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert && sError.Length != 0)
                {
                    sError = "UPDATE coopcrea.capta_billelect_externa: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                //--Inserta el nuevo registro con estado PAGADO
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_INSERT_PAYMENT_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_institucion", OracleDbType.Decimal, dataQr.codigoInstitucion, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_sucursal", OracleDbType.NVarchar2, dataQr.codigoSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":monto", OracleDbType.Decimal, dataQr.monto, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.NVarchar2, dataQr.codigoTransaccion, ParameterDirection.Input);
                myCMD.Parameters.Add(":terminal", OracleDbType.NVarchar2, dataQr.terminal, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion_socio", OracleDbType.NVarchar2, dataQr.identificacionSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion_cajera", OracleDbType.NVarchar2, dataQr.identificacionCajera, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombre_cajera", OracleDbType.NVarchar2, dataQr.nombreCajera, ParameterDirection.Input);
                myCMD.Parameters.Add(":ciudad", OracleDbType.NVarchar2, dataQr.ciudad, ParameterDirection.Input);
                myCMD.Parameters.Add(":direccion_sucursal", OracleDbType.NVarchar2, dataQr.direccionSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombre_sucursal", OracleDbType.NVarchar2, dataQr.nombreSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":estado", OracleDbType.NVarchar2, dataQr.estado, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_movimiento", OracleDbType.NVarchar2, dataQr.codigoMovimiento, ParameterDirection.Input);
                myCMD.Parameters.Add(":uuid_transaccion", OracleDbType.NVarchar2, dataQr.uuid, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_sucursal_entidad", OracleDbType.NVarchar2, dataQr.sucursalEntidadExterna, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert && sError.Length != 0)
                {
                    sError = "INSERT coopcrea.capta_billelect_externa: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                myTrans.Commit();
                cn.Close();
                return insert;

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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public DataSet GetDataValidatePaymentQr(string codigoTransaccion, out string sError)
        {
            DataSet socios = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_VALIDATE_PAYMENT_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.NVarchar2, codigoTransaccion, ParameterDirection.Input);

                socios = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (socios.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros para el código de transacción " + codigoTransaccion;
                    }
                }

                return socios;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return socios;
            }
        }

        public DataSet GetDataPaymentQr(string uuid, out string sError)
        {
            DataSet socios = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_INFO_PAYMENT_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":uuid_transaccion", OracleDbType.NVarchar2, uuid, ParameterDirection.Input);

                socios = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (socios.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros para el identificador de pago: " + uuid;
                    }
                }

                return socios;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return socios;
            }
        }

        public Boolean GetDataValidateReversePaymentQr(string uuid, out string sError)
        {
            Boolean existReverse = false;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_VALIDATE_REVERSE_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":uuid_transaccion", OracleDbType.NVarchar2, uuid, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        existReverse = true;
                    }
                }

                return existReverse;
            }
            catch (Exception ex)
            {
                existReverse = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return existReverse;
            }
        }

        public DataSet GetDataTransactionQr(string codigoMovimiento, out string sError)
        {
            DataSet socios = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_INFO_TRANSACTION,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_transfer", OracleDbType.NVarchar2, codigoMovimiento, ParameterDirection.Input);

                socios = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (socios.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros para el comprobante de pago: " + codigoMovimiento;
                    }
                }

                return socios;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return socios;
            }
        }

        public DataSet GetIdsTransactionQr(string ctaOrigen, string ctaDestino, out string sError)
        {
            DataSet socios = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_IDS_TRANSACTION,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":cuenta_origen", OracleDbType.NVarchar2, ctaOrigen, ParameterDirection.Input);
                myCMD.Parameters.Add(":cuenta_destino", OracleDbType.NVarchar2, ctaDestino, ParameterDirection.Input);

                socios = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (socios.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros de la transacción, Cedulas";
                    }
                }

                return socios;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return socios;
            }
        }

        public Boolean GuardarReversosTN(string sTipoTransaccion, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente,
                               string sCodigoSucursalTRX, string sCodigoAgenciaTRX, string sNombreMaquina, string sCodigoUsuarioTRX,

                               //---DATOS TRANSFERENCIA
                               string sCodigoProductoOrigen, string sCodigoTransaccionOrigen, string sCodigoConceptoOrigen, string sNumeroCuentaOrigen,
                               string sCodigoProductoDestino, string sCodigoTransaccionDestino, string sCodigoConceptoDestino, string sNumeroCuentaDestino,
                               string sIdentificacionOrigen, string sIdentificacionDestino, string sNumeroComprobanteTranfer, string sValorTransfer,

                               //--DATOS REVERSO
                               List<DataMovementTransactionQr> movimientos, DataTransaccionGeneraQr dataReversoQr,
                               string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sObservacionesRev,
                               out string sPVError, out string sError, out string sOutNUmeroTRXDES)
        {
            Boolean r = false;
            Decimal sDecimal;

            string sDevFechaTN = "";
            string sDevConcepTN = "";
            string sDevNumeTransaccionTN = "";
            string sOutNumeroTRXORI = "";
            sOutNUmeroTRXDES = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            //return true;//Pruebas
            try
            {
                if (sTipoTransaccion == "T")
                {
                    //************REVERSO TRANSFERENCIAS******
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_REV_TRANS_INTERNAS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_Origen", OracleDbType.Decimal)).Value = sCodigoProductoOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion_Origen", OracleDbType.Decimal)).Value = sCodigoTransaccionOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_Origen", OracleDbType.Decimal)).Value = sCodigoConceptoOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta_Origen", OracleDbType.Decimal)).Value = sNumeroCuentaOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_Dest", OracleDbType.Decimal)).Value = sCodigoProductoDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion_Dest", OracleDbType.Decimal)).Value = sCodigoTransaccionDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_Dest", OracleDbType.Decimal)).Value = sCodigoConceptoDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta_Dest", OracleDbType.Decimal)).Value = sNumeroCuentaDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion_Origen", OracleDbType.NVarchar2, 200)).Value = sIdentificacionOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion_dest", OracleDbType.NVarchar2, 200)).Value = sIdentificacionDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2, 1000)).Value = sNumeroComprobanteTranfer;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transferido", OracleDbType.Decimal)).Value = sValorTransfer;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservacionesRev;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioTRX;

                    OracleParameter paramterNumeroTRXORI = myCMD.Parameters.Add("Pn_NumeroTrx_Origen", OracleDbType.Decimal);
                    paramterNumeroTRXORI.Direction = ParameterDirection.Output;

                    OracleParameter paramterNumeroTRXDES = myCMD.Parameters.Add("Pn_NumeroTrx_Destino", OracleDbType.Decimal);
                    paramterNumeroTRXDES.Direction = ParameterDirection.Output;

                    OracleParameter paramterErrorTRXTRANS = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorTRXTRANS.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sOutNumeroTRXORI = paramterNumeroTRXORI.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroTRXORI.Value.ToString();
                    sOutNUmeroTRXDES = paramterNumeroTRXDES.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroTRXDES.Value.ToString();
                    sPVError = paramterErrorTRXTRANS.Value.ToString().ToUpper().Equals("NULL") ? "" : "PK_TRANSACCIONES.P_GUARDA_REV_TRANS_INTERNAS=>" + paramterErrorTRXTRANS.Value.ToString();
                    if (!r || sError.Length != 0 || sPVError.Length != 0)
                    {
                        r = false;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sDevNumeTransaccionTN = sOutNumeroTRXORI;
                }

                //************GUARDAR DATOS TRANSACCIONES REVERSO******
                if (movimientos.Count == 0)
                {
                    sError = "No se encontro información de los movimientos. Origen y Destino";
                    r = false;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    for (int i = 0; i < movimientos.Count; i++)
                    {
                        log.Info("PROCESA REVERSO TRANSACCION BILLELECT EXTERNA...: |ORIGEN_DESTINO: " + movimientos[i].tipo + "|CODIGO_MOVIMIENTO" + movimientos[i].codigoMovimiento + "|CEDULA: " + movimientos[i].cedula + "\n");
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_TRANSA_REVERSOS_BILLELECT";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = movimientos[i].codigoMovimiento;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_rev", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_rev_des", OracleDbType.Decimal)).Value = sOutNUmeroTRXDES.Length == 0 ? "0" : sOutNUmeroTRXDES;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                        myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = "REVERSO PAGO BILLETERA, " + movimientos[i].tipo;

                        OracleParameter paramterErrorTransa = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramterErrorTransa.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorTransa.Value.ToString().ToUpper().Equals("NULL") ? "" : "PK_TRANSACCIONES.P_GUARDA_TRANSA_REVERSOS_BILLELECT=> " + paramterErrorTransa.Value.ToString();
                        if (!r || sError.Length != 0 || sPVError.Length != 0)
                        {
                            r = false;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                //---Caduca el registro en estado PAGADO
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_UPDATE_TRANSACTION_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.Decimal, dataReversoQr.codigoTransaccion, ParameterDirection.Input);
                myCMD.Parameters.Add(":estado", OracleDbType.NVarchar2, "PAGADO", ParameterDirection.Input);

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!r && sError.Length != 0)
                {
                    r = false;
                    sError = "UPDATE coopcrea.capta_billelect_externa: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //---Registra el reverso de la Transacción CORAL
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_INSERT_REVERSE_PAYMENT_QR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_institucion", OracleDbType.Decimal, dataReversoQr.codigoInstitucion, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_sucursal", OracleDbType.NVarchar2, dataReversoQr.codigoSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":monto", OracleDbType.Decimal, dataReversoQr.monto, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.NVarchar2, dataReversoQr.codigoTransaccion, ParameterDirection.Input);
                myCMD.Parameters.Add(":terminal", OracleDbType.NVarchar2, dataReversoQr.terminal, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion_socio", OracleDbType.NVarchar2, dataReversoQr.identificacionSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion_cajera", OracleDbType.NVarchar2, dataReversoQr.identificacionCajera, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombre_cajera", OracleDbType.NVarchar2, dataReversoQr.nombreCajera, ParameterDirection.Input);
                myCMD.Parameters.Add(":ciudad", OracleDbType.NVarchar2, dataReversoQr.ciudad, ParameterDirection.Input);
                myCMD.Parameters.Add(":direccion_sucursal", OracleDbType.NVarchar2, dataReversoQr.direccionSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombre_sucursal", OracleDbType.NVarchar2, dataReversoQr.nombreSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":estado", OracleDbType.NVarchar2, dataReversoQr.estado, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_movimiento", OracleDbType.NVarchar2, sOutNUmeroTRXDES.Length == 0 ? "0" : sOutNUmeroTRXDES, ParameterDirection.Input); //Codigo Movimiento Reverso, Cuenta Comercio
                myCMD.Parameters.Add(":codigo_reverso", OracleDbType.NVarchar2, dataReversoQr.codigoReverso, ParameterDirection.Input);
                myCMD.Parameters.Add(":uuid_transaccion", OracleDbType.NVarchar2, dataReversoQr.uuid, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_factura", OracleDbType.NVarchar2, dataReversoQr.numeroFactura, ParameterDirection.Input);
                myCMD.Parameters.Add(":observacion_reverso", OracleDbType.NVarchar2, dataReversoQr.observacionReverso, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_sucursal_entidad", OracleDbType.NVarchar2, dataReversoQr.sucursalEntidadExterna, ParameterDirection.Input);

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!r && sError.Length != 0)
                {
                    r = false;
                    sError = "INSERT coopcrea.capta_billelect_externa: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public Boolean ExisteSucursal(string codigoInstitucion, string codigoSucursal, out string sError)
        {
            Boolean exist = false;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_VERIFICA_SUCURSAL,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_sucursal", OracleDbType.NVarchar2, codigoSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_institucion", OracleDbType.NVarchar2, codigoInstitucion, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        exist = true;
                    }
                }

                return exist;
            }
            catch (Exception ex)
            {
                exist = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return exist;
            }
        }

        public Boolean ExisteCodigoTransaccionQr(string codigoTransaccion, out string sError)
        {
            Boolean exist = false;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQuerysBillElectExterna.SQL_VALIDATE_QR_TRANSACTION,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_transaccion", OracleDbType.NVarchar2, codigoTransaccion, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        exist = true;
                    }
                }

                return exist;
            }
            catch (Exception ex)
            {
                exist = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return exist;
            }
        }
    }
}
