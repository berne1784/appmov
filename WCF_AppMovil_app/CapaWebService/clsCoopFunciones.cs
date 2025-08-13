using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using CapaDatos;
using System.Data;
using CapaWebService.Modelos;
using System.Configuration;
using System.Globalization;
using CapaCorreos;

namespace CapaWebService
{
    //*****Autor: Walter Acevedo

    public class clsCoopFunciones : clsConectar
    {
        public clsCoopFunciones(string sUser, string sPass, string sHost)
                   : base(sUser, sPass, sHost)
        { }

        //26/08/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean GrabarTransaccionOT(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal, string sCodigoAgencia,
                                           string sCodigoOTTransacciones, string sCodigoConcepto, string sCuentaBancos, string sNumeroComprobante,
                                           string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                           string sCodigoSucursalDestino, DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque,
                                           string sNumCuentaCheque, string sC, out string sDevFecha, out string sDevNumeTransaccion, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransacciones;//34
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;//00
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;//N
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;//COD TRAN EMPRESA ELECTRICA
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;//NUMCONTRATO NOM PERSONA
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursalDestino;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);//GRABAR EN CHEQUES
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sDevFecha = Convert.ToString(paramter0.Value);
            sDevNumeTransaccion = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (sC == "1")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES_OT";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodBanco;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = sCodEfectiviza;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCuentaCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    //sPVError = Convert.ToString(paramter2.Value);
                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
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


        //26/08/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet CargarDatosCuentasBancos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CUENTAS_BANCOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_CUENTAS_BANCOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //26/08/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet CargarDatosEfectivo(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DESGLOSE_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("c_desglose_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //30/08/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean EliminarTransaccion(string sCodTransaOT, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_BORRAR_OTRA_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_cod_OT_Transa", OracleDbType.NVarchar2, 200)).Value = sCodTransaOT;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //27/10/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet CargarDatosIP(string sCodigoEmpresa, string sCodIP, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ip", OracleDbType.Decimal)).Value = sCodIP;
            myCMD.Parameters.Add("C_IP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //27/10/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean GrabarTransaccionTN(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                         string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                         string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                         string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                         DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque, string sNumCuentaCheque,
                                         string sC, out string sDevNumeTransaccion, out string sPVError, out string sDevFecha, out string sDevConcep, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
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
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sDevFecha = Convert.ToString(paramter0.Value);
            sDevConcep = Convert.ToString(paramter1.Value);
            sDevNumeTransaccion = Convert.ToString(paramter2.Value);
            //sPVError = Convert.ToString(paramter3.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (sC == "1")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodBanco;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = sCodEfectiviza;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCuentaCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    //sPVError = Convert.ToString(paramter2.Value);
                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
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

        //27/10/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean GrabarTransaIP(string sTipoId, string sAccion, string sCodCli, string sCodContrato, string sCodIP, string sValor, string sValorComision,
                                      string sValPorComi, string sCodUsuario, string sCodSucursal, string sCodAgencia, string sCodEmpresa, string sTipoProceso,
                                      string sFormaPago, string sCodMovi, string sCodTransaIP, string sObservaciones, string sEstado, string sNumCheque,
                                      string sCodBanco, string sDesBanco, string sNumCuentaBanco, string sCodPais, string sCuentaIP, string sCodConcepIngre,
                                      string sRefNumRecua, string sRefTxtRecua, string sValorIP, string sCodMoviElimina, string sCodGrupID, string sItemText,
                                      string sCuentaActiva, string sNumMedidor, string sDirServicio, string sDirDistCanton, string sValConsumoKWH, string sLecturaActual,
                                      string sCliHorario, string sMesesPendientes, string sMonEnergia, string sMonSubsidios, string sMonComercia, string sMonAlumbrado,
                                      string sTotSerElecAlumPub, string sTotValPendientes, string sMonBomberos, string sMonBasura, string sTotTerceros, string sTotElec, string sTotPagar,
                                      string sMonCoccElec, string sMonCalenAgua, string sMonTarifaElec, string sMonTarifaDig, string sCedulaSocio, string sTelefonoSocio,
                                      string sNomBeneficiario, string sEmailBene, string sCodSocio, string sSocio, string sCodTransaOTComi, out string sPVError, out string sError)
        {
            sPVError = ""; sError = "";
            bool r = false;
            decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1 = null;

            try
            {

                myTrans1 = cn.BeginTransaction(IsolationLevel.ReadCommitted);
                OracleCommand myCMD = new OracleCommand("PK_SRP.P_TRANSACCIONES_RECAU_PUB", cn);

                myCMD.Transaction = myTrans1;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_cliente", OracleDbType.NVarchar2, 200)).Value = sCodCli;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_contrato", OracleDbType.NVarchar2, 200)).Value = sCodContrato;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIP;
                myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValor, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_comisio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorComision, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_porce_valor", OracleDbType.NVarchar2, 200)).Value = sValPorComi;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_proceso", OracleDbType.NVarchar2, 200)).Value = sTipoProceso;
                myCMD.Parameters.Add(new OracleParameter("Pv_forma_pago", OracleDbType.NVarchar2, 200)).Value = sFormaPago;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodMovi, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_transa_ip", OracleDbType.NVarchar2, 200)).Value = sCodTransaIP;
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Banco", OracleDbType.NVarchar2, 200)).Value = sCodBanco;
                myCMD.Parameters.Add(new OracleParameter("Pv_Descrip_Banco", OracleDbType.NVarchar2, 200)).Value = sDesBanco;
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Cuenta_Banco", OracleDbType.NVarchar2, 200)).Value = sNumCuentaBanco;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Pais", OracleDbType.NVarchar2, 200)).Value = sCodPais;

                myCMD.Parameters.Add(new OracleParameter("Pn_cuenta_ip", OracleDbType.Decimal)).Value = sCuentaIP;
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_concep_ingre", OracleDbType.Decimal)).Value = sCodConcepIngre;
                myCMD.Parameters.Add(new OracleParameter("Pv_ref_num_recau", OracleDbType.NVarchar2, 200)).Value = sRefNumRecua;
                myCMD.Parameters.Add(new OracleParameter("Pv_ref_texto_recau", OracleDbType.NVarchar2, 200)).Value = sRefTxtRecua;
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_recau_ip", OracleDbType.Decimal)).Value = sValorIP;
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_movi_elimina", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodMoviElimina, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_Grup_ID", OracleDbType.NVarchar2, 200)).Value = sCodGrupID;
                myCMD.Parameters.Add(new OracleParameter("Pv_Item_Text", OracleDbType.NVarchar2, 200)).Value = sItemText;

                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_activa", OracleDbType.NVarchar2, 200)).Value = sCuentaActiva;
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_MEDIDOR", OracleDbType.NVarchar2, 200)).Value = sNumMedidor;
                myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_SERVICIO", OracleDbType.NVarchar2, 200)).Value = sDirServicio;
                myCMD.Parameters.Add(new OracleParameter("PV_DIR_DIST_CANTON", OracleDbType.NVarchar2, 200)).Value = sDirDistCanton;
                myCMD.Parameters.Add(new OracleParameter("PN_VAL_CONSUMO_KWH", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValConsumoKWH, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_LECTURA_ACTUAL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLecturaActual, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_CLIENTE_HORARIO", OracleDbType.NVarchar2, 200)).Value = sCliHorario;
                myCMD.Parameters.Add(new OracleParameter("PN_MESES_PENDIENTES", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMesesPendientes, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_ENERGIA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonEnergia, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_SUBSIDIOS", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonSubsidios, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_COMERCIALIZACION", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonComercia, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_ALUMBRADO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonAlumbrado, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_TOT_SER_ELEC_ALUM_PUB", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotSerElecAlumPub, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_PENDIENTES", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotValPendientes, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_BOMBEROS", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonBomberos, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_BASURA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonBasura, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TERCEROS", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotTerceros, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_ELECTRICIDAD", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotElec, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_PAGAR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotPagar, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_COCC_ELEC", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonCoccElec, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_CALEN_AGUA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonCalenAgua, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TARIFA_ELEC", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonTarifaElec, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TARIFA_DIG", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMonTarifaDig, out sDecimal) ? sDecimal : 0);

                myCMD.Parameters.Add(new OracleParameter("PV_ID_BENE", OracleDbType.NVarchar2, 200)).Value = sCedulaSocio;
                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_BENE", OracleDbType.NVarchar2, 200)).Value = sTelefonoSocio;
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_BENE", OracleDbType.NVarchar2, 200)).Value = sNomBeneficiario;
                myCMD.Parameters.Add(new OracleParameter("PV_E_MAIL_BENE", OracleDbType.NVarchar2, 200)).Value = sEmailBene;
                myCMD.Parameters.Add(new OracleParameter("PN_COD_SOCIO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodSocio, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_SOCIO", OracleDbType.NVarchar2, 200)).Value = sSocio;

                myCMD.Parameters.Add(new OracleParameter("PN_COD_TRANSA_OT_COMI", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodTransaOTComi, out sDecimal) ? sDecimal : 0);

                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_IDENTIFICACION", OracleDbType.NVarchar2, 5)).Value = sTipoId;


                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
                }
                return r;

            }
            catch (Exception ex)
            {
                if (myTrans1 != null)
                {
                    myTrans1.Rollback();
                    cn.Close();
                }
                throw ex;
            }
        }

        //28/10/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ListaTransaRecuaPub(string sCodUsuario, string sCodEmpresa, string sCodSucursal, string sCodAgencia,
                                           out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_LIST_TRANSA_RECAU_PUB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //31/10/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ListaDesgloseEfec_TN(string sCodMovimiento, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_LIST_DESGLOSE_EFEC_TN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVI", OracleDbType.Decimal)).Value = sCodMovimiento;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //31/10/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet BusquedaTransa(string sCodUsuario, string sCodigoEmpresa, string sFechaIni, string sFechaFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_BUSCA_TRANSA_RECAU_PUB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy"))); ;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //01/11/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet DatosIP(string sCodigoIP, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_DATOS_IP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IP", OracleDbType.Decimal)).Value = sCodigoIP;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //05/12/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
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

        //05/12/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet BuscaBeneficiario(string sIdentificacion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_DATOS_SOCIO_EM_ELEC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_IDENTIFICACION", OracleDbType.NVarchar2, 200)).Value = sIdentificacion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //05/12/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet BuscaDatosTransa(string sCodmovi, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_BUSCA_DATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVI", OracleDbType.Decimal)).Value = sCodmovi;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //

        //28/01/2017
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean GeneraTransacciones(string sCodEmpresa, string sCodSucursal, string sValTransa,
                                           string sHost, string sCodUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_GENERA_TRANSA_EERCS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transaccion", OracleDbType.Decimal)).Value = sValTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_codigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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


        //28/01/2017
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean GeneraCierreCaja(string sCodUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_CIERRE_CAJA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_codigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //28/01/2017
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean AnulaCierreCaja(string sFecha, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_ANULA_CIERRE_CAJA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_codigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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


        public Boolean GuardarRecaudacion(string sTipoId, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                        string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                        Decimal sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                        DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque, string sNumCuentaCheque,
                                        string sC, out string sDevNumeTransaccion,

                                        //********PARAMETROS PARA EL INGRESO DE LA COMISION******************
                                        string sCodigoProductoComision, string sCodigoTransaccionComision, string sCodigoConceptoComision,
                                        string sObservacionesComision,
                                        out string sDevFechaComi, out string sDevConcepComi, out string sDevNumeTransaccionComi,
                                        //******************************************************************************************


                                        //*******************PARAMETROS PARA EL INGRESO DEL SRP**************************************
                                        string sAccionSRP, string sCodCliSRP, string sCodContratoSRP, string sCodIPSRP, Decimal sValorSRP, Decimal sValorComisionSRP,
                                        string sValPorComiSRP, string sTipoProcesoSRP, string sFormaPagoSRP, string sCodTransaIPSRP,
                                        string sObservacionesSRP, string sEstadoSRP, string sNumChequeSRP, string sCodBancoSRP, string sDesBancoSRP, string sNumCuentaBancoSRP,
                                        string sCodPaisSRP, string sCuentaIPSRP, string sCodConcepIngreSRP, string sRefNumRecuaSRP, string sRefTxtRecuaSRP,
                                        Decimal sValorIPSRP, string sCodMoviEliminaSRP, string sCodGrupIDSRP, string sItemTextSRP, string sCuentaActivaSRP, string sNumMedidorSRP, string sDirServicioSRP,
                                        string sDirDistCantonSRP, Decimal sValConsumoKWHSRP, Decimal sLecturaActualSRP, string sCliHorarioSRP, Decimal sMesesPendientesSRP, Decimal sMonEnergiaSRP,
                                        Decimal sMonSubsidiosSRP, Decimal sMonComerciaSRP, Decimal sMonAlumbradoSRP, Decimal sTotSerElecAlumPubSRP, Decimal sTotValPendientesSRP,
                                        Decimal sMonBomberosSRP, Decimal sMonBasuraSRP, Decimal sTotTercerosSRP, Decimal sTotElecSRP, Decimal sTotPagarSRP, Decimal sMonCoccElecSRP,
                                        Decimal sMonCalenAguaSRP, Decimal sMonTarifaElecSRP, Decimal sMonTarifaDigSRP, string sCedulaSocioSRP, string sTelefonoSocioSRP, string sNomBeneficiarioSRP,
                                        string sEmailBeneSRP, string sCodSocioSRP, string sSocioSRP,
                                        //******************************************************************************************


                                        //**********************PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA***************************
                                        string sUserEMELEC, string sPasswordEMELEC, string sIdenEMELEC, DateTime dFechaActualEMELEC, string sCodCajaEMELEC,
                                        string sCodEmpresaEMELEC, string GrupoIdenEMELEC, string TransaIdenEMELEC, decimal sMontoPEMELEC,
                                        string MonedaEMELEC, string ItemTextEMELEC, string sNumContratoEMELEC, int sTimeOut,
                                        out string Tipo, out string Ident, out string NumeroEMELEC, out string MensajeErroEMELEC, out string Logo_no,
                                        out string Log_msg_no, out string Message_v1, out string Message_v2, out string Message_v3, out string Message_v4,
                                        out string Parametro, out string sROW, out string Field, out string Sistema, out string sExceptionWS,
                                         //******************************************************************************************

                                         //***************PARAMETROS PARA EL INGRESO  DE PAGO EN CHEQUE DE LA EMPRESA ELECTRICA*********************
                                         string sIdChequeEMELEC, string sNomBancoEMELEC, string sIdBancoEMELEC, string sCodigoPaisEMELEC,
                                        //************************************************************************************************

                                        //**************PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION***********************************
                                        string sCodTransaOTElimina,
                                        //*************************************************************************************************

                                        //***************************PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                        DataTable dtSeries, string sValorTransaCodDesglose, string sNombrePersonaRealizaTransa, string sCedulaPersonaRealizaTransa,

                                        //***************************PARAMETROS PARA LA N/C EN LA EMPRESA ELECTRICA****************************
                                        string sCodigoProdNCEmpresaElec, string sCodigoTransaNCEmpresaElec, string sCodigoConceptoNCEmpresaElec, string sNumeroCuentaEmpresaElec,
                                        string sIdentificacionEmpresaElec, string sObservacionesNCEmpresaElec,
                                        out string sDevFechaEE, out string sDevConcepEE, out string sDevNumeTransaccionEE,


                                        //***************PARAMETROS AUDITORIA********************
                                        string sServicio, string sPlataforma, Decimal sCodigoSocio, Decimal sCuentaOrigen, Decimal sProductoOrigen,

                                        //*****************PARMETROS PARA ENVIO MAIL/SMS*************************

                                        string email, string nombre, string cedula, string celular, Decimal subtotal,

                                        out string sPVError, out string sDevFecha, out string sDevConcep, out string sError)
        {
            clsEmpresaElectrica Datos = new clsEmpresaElectrica();

            Boolean r = false;
            Decimal sDecimal;

            string sCuentaContable = "";

            Tipo = ""; Ident = ""; NumeroEMELEC = ""; MensajeErroEMELEC = ""; Logo_no = "";
            Log_msg_no = ""; Message_v1 = ""; Message_v2 = ""; Message_v3 = ""; Message_v4 = ""; sExceptionWS = "";
            Parametro = ""; sROW = ""; Field = ""; Sistema = "";

            sDevFechaEE = ""; sDevConcepEE = ""; sDevNumeTransaccionEE = "";

            sDevFechaComi = ""; sDevConcepComi = ""; sDevNumeTransaccionComi = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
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
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValorEfectivo;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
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
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            if (sError.Length != 0)
                            {
                                sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO <br>" + sError;
                            }
                            if (sPVError.Length != 0)
                            {
                                sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO <br>" + sPVError;
                            }
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (sC == "1")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodBanco;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = sCodEfectiviza;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCuentaCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    //sPVError = Convert.ToString(paramter2.Value);
                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (dtSeries != null)
                {
                    for (int i = 0; i < dtSeries.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILLETES";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }


                //*****************************************************************************
                //***************GUARDAR LA COMISION*******************

                if (sEstadoSRP == "N")
                {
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
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValorComisionSRP;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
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


                    //****************SE REALIZA LA NOTA DE CREDITO EN LA EMPRESA ELECTRICA******************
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
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdNCEmpresaElec;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaNCEmpresaElec;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoNCEmpresaElec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuentaEmpresaElec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacionEmpresaElec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValorEfectivo;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservacionesNCEmpresaElec;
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

                    sDevFechaEE = paramterFechaEE.Value.ToString();

                    sDevConcepEE = Convert.ToString(paramterConcepEE.Value);

                    sDevNumeTransaccionEE = Convert.ToString(paramterNumoerTrxEE.Value);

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

                }
                else
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "P_BORRAR_OTRA_TRANSA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_cod_OT_Transa", OracleDbType.NVarchar2, 200)).Value = sCodTransaOTElimina;

                    OracleParameter paramter2EliminaComi = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter2EliminaComi.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2EliminaComi.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2EliminaComi.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //**************************FIN INGRESO TRANSACCIONES OT*****************************
                //***************************************************************************************

                //*************************************************************************************
                //*************************INGRESO EN LAS TABLAS CAPTA SRP****************************

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SRP.P_TRANSACCIONES_RECAU_PUB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccionSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_cliente", OracleDbType.NVarchar2, 200)).Value = sCodCliSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_contrato", OracleDbType.NVarchar2, 200)).Value = sCodContratoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIPSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = sValorSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_comisio", OracleDbType.Decimal)).Value = sValorComisionSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_porce_valor", OracleDbType.NVarchar2, 200)).Value = sValPorComiSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_proceso", OracleDbType.NVarchar2, 200)).Value = sTipoProcesoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_forma_pago", OracleDbType.NVarchar2, 200)).Value = sFormaPagoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_transa_ip", OracleDbType.NVarchar2, 200)).Value = sCodTransaIPSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacionesSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstadoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumChequeSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Banco", OracleDbType.NVarchar2, 200)).Value = sCodBancoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Descrip_Banco", OracleDbType.NVarchar2, 200)).Value = sDesBancoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Cuenta_Banco", OracleDbType.NVarchar2, 200)).Value = sNumCuentaBancoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Pais", OracleDbType.NVarchar2, 200)).Value = sCodPaisSRP;

                myCMD.Parameters.Add(new OracleParameter("Pn_cuenta_ip", OracleDbType.Decimal)).Value = sCuentaIPSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_concep_ingre", OracleDbType.Decimal)).Value = sCodConcepIngreSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_ref_num_recau", OracleDbType.NVarchar2, 200)).Value = sRefNumRecuaSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_ref_texto_recau", OracleDbType.NVarchar2, 200)).Value = sRefTxtRecuaSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_recau_ip", OracleDbType.Decimal)).Value = sValorIPSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_movi_elimina", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodMoviEliminaSRP, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_Grup_ID", OracleDbType.NVarchar2, 200)).Value = sCodGrupIDSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_Item_Text", OracleDbType.NVarchar2, 200)).Value = sItemTextSRP;

                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_activa", OracleDbType.NVarchar2, 200)).Value = sCuentaActivaSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_MEDIDOR", OracleDbType.NVarchar2, 200)).Value = sNumMedidorSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_SERVICIO", OracleDbType.NVarchar2, 200)).Value = sDirServicioSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_DIR_DIST_CANTON", OracleDbType.NVarchar2, 200)).Value = sDirDistCantonSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_VAL_CONSUMO_KWH", OracleDbType.Decimal)).Value = sValConsumoKWHSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_LECTURA_ACTUAL", OracleDbType.Decimal)).Value = sLecturaActualSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_CLIENTE_HORARIO", OracleDbType.NVarchar2, 200)).Value = sCliHorarioSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MESES_PENDIENTES", OracleDbType.Decimal)).Value = sMesesPendientesSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_ENERGIA", OracleDbType.Decimal)).Value = sMonEnergiaSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_SUBSIDIOS", OracleDbType.Decimal)).Value = sMonSubsidiosSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_COMERCIALIZACION", OracleDbType.Decimal)).Value = sMonComerciaSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_ALUMBRADO", OracleDbType.Decimal)).Value = sMonAlumbradoSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_TOT_SER_ELEC_ALUM_PUB", OracleDbType.Decimal)).Value = sTotSerElecAlumPubSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_PENDIENTES", OracleDbType.Decimal)).Value = sTotValPendientesSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_BOMBEROS", OracleDbType.Decimal)).Value = sMonBomberosSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_BASURA", OracleDbType.Decimal)).Value = sMonBasuraSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TERCEROS", OracleDbType.Decimal)).Value = sTotTercerosSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_ELECTRICIDAD", OracleDbType.Decimal)).Value = sTotElecSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_PAGAR", OracleDbType.Decimal)).Value = sTotPagarSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_COCC_ELEC", OracleDbType.Decimal)).Value = sMonCoccElecSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_CALEN_AGUA", OracleDbType.Decimal)).Value = sMonCalenAguaSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TARIFA_ELEC", OracleDbType.Decimal)).Value = sMonTarifaElecSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TARIFA_DIG", OracleDbType.Decimal)).Value = sMonTarifaDigSRP;

                myCMD.Parameters.Add(new OracleParameter("PV_ID_BENE", OracleDbType.NVarchar2, 200)).Value = sCedulaSocioSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_BENE", OracleDbType.NVarchar2, 200)).Value = sTelefonoSocioSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_BENE", OracleDbType.NVarchar2, 200)).Value = sNomBeneficiarioSRP;
                myCMD.Parameters.Add(new OracleParameter("PV_E_MAIL_BENE", OracleDbType.NVarchar2, 200)).Value = sEmailBeneSRP;
                myCMD.Parameters.Add(new OracleParameter("PN_COD_SOCIO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodSocioSRP, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_SOCIO", OracleDbType.NVarchar2, 200)).Value = sSocioSRP;

                myCMD.Parameters.Add(new OracleParameter("PN_COD_TRANSA_OT_COMI", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccionComi, out sDecimal) ? sDecimal : 0);

                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_IDENTIFICACION", OracleDbType.NVarchar2, 5)).Value = sTipoId;

                OracleParameter paramter2SRP = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter2SRP.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2SRP.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2SRP.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    if (sError.Length != 0)
                    {
                        sError = "ERROR : PK_SRP.P_TRANSACCIONES_RECAU_PUB <br>" + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "MENSAJE BD : PK_SRP.P_TRANSACCIONES_RECAU_PUB <br>" + sPVError;
                    }

                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //**************************FIN INGRESO TABLAS SRP*****************************
                //***************************************************************************************

                //****************DATOS AUDITORIA******************
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SRP.P_GUARDA_AUDI_MOVI_SRP";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sCodTransaIPSRP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_nd_serv", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_nd_comi", OracleDbType.Decimal)).Value = sDevNumeTransaccionComi;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimi_nc_emp_elec", OracleDbType.Decimal)).Value = sDevNumeTransaccionEE;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;

                myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 200)).Value = sServicio;
                myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 200)).Value = sPlataforma;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_cuenta_origen", OracleDbType.Decimal)).Value = sCuentaOrigen;
                myCMD.Parameters.Add(new OracleParameter("pn_producto_origen", OracleDbType.Decimal)).Value = sProductoOrigen;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                OracleParameter paramterErroAuditoria = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterErroAuditoria.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErroAuditoria.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroAuditoria.Value.ToString();
                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //****************************************************************************************
                //****************************INGRESO EN LA EMPRESA ELECTRICA*******************************

                //Tipo = "SERVICIOS";
                //*********PAGO EN EFECTIVO********
                Datos.PagoEfectivo(sUserEMELEC, sPasswordEMELEC, sIdenEMELEC, dFechaActualEMELEC, sCodCajaEMELEC, sCodEmpresaEMELEC, GrupoIdenEMELEC, TransaIdenEMELEC, sMontoPEMELEC,// Convert.ToDecimal(lblMonTotPartAbiertas.Text)
                                           MonedaEMELEC, dFechaActualEMELEC, ItemTextEMELEC, sNumContratoEMELEC,sTimeOut, out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no, out Log_msg_no,
                                           out Message_v1, out Message_v2, out Message_v3, out Message_v4, out Parametro, out sROW, out Field, out Sistema, out sExceptionWS);
                if (sExceptionWS.Length == 0)
                {
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                    if (Tipo != "S")
                    {
                        MensajeErroEMELEC = "MENSAJE : EMPRESA ELECTRICA PAGO EN EFECTIVO <br>" + MensajeErroEMELEC;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        Tipo = "SUCCESS";
                        //******************
                        myTrans.Commit();
                        cn.Close();

                        try
                        {
                            // Decimal totalPagado1 = sTotPagarSRP/ 100;
                            string totalPagado2 = sTotPagarSRP.ToString("0.00").ToString(new CultureInfo("es-MX"));
                            string totalPagado = totalPagado2.Replace(',', '.');

                            string comision = sValorComisionSRP.ToString().Replace(',', '.');

                            string subtotalFinal1 = subtotal.ToString("0.00").ToString(new CultureInfo("es-MX"));
                            string subtotalFinal = subtotalFinal1.ToString().Replace(',', '.');

                            string fechahora = DateTime.Now.ToString("dd'/'MM'/'yyyy HH:mm:ss");


                            var RUC = ConfigurationManager.AppSettings["RUCEMPRESA"];
                            var bodysms = $"Cooperativa CREA informa que se ha registrado un pago de CENTROSUR por el valor de: {totalPagado} gracias por usar CREAmovil";
                            var body = "<center><b><big>COOPERATIVA DE AHORRO Y CR&#201;DITO CREA Ldta.</big></b></center>" +
                                         "<br>" +
                                        "<center><b>RUC:" + RUC + " </b></center>" +
                                        "<center><b>COMPROBANTE DE RECAUDACI&#211;N DE: CENTROSUR </b></center>" +
                                        "<center><b>COMPROBANTE NRO: " + sCodTransaIPSRP + "</b></center>" +
                                        "<br>" +
                                        "<b><br>COD. CLIENTE: </b>" + sCodCliSRP +
                                        "<b><br>COD. CONTRATO: </b>" + sCodContratoSRP +
                                        "<b><br>PROPIETARIO: </b>" + sRefTxtRecuaSRP +
                                        "<b><br>NOMBRE CLIENTE: </b>" + nombre +
                                        "<b><br>C&#201;DULA: </b>" + cedula +
                                        "<br>" +
                                        "<b><br>VALOR RECAUDADO: </b>" + subtotalFinal +
                                        "<b><br>COMISI&#211;N: </b>" + comision +
                                        "<b><br>TOTAL: </b>" + totalPagado +
                                        "<br>" +
                                        "<b><br>FECHA HORA: </b>" + fechahora;

                            sendMail(email.Trim(), body, sCodigoSocio.ToString(), celular, bodysms, nombre);

                        }
                        catch (Exception) { }



                        return r;
                    }
                }
                else
                {
                    MensajeErroEMELEC = "MENSAJE : EMPRESA ELECTRICA PAGO EN EFECTIVO <br>" + sExceptionWS;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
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

        public void sendMail(string email, string body, string codigoSocio, string cellphone, string textmessage, string nombre)
        {
            var subject = ConfigurationManager.AppSettings["emailFacilitoSubject"];
            var title = ConfigurationManager.AppSettings["emailEmovTitle"];
            Correos.sendEmailBackgroundServicios(
                email,
                String.IsNullOrEmpty(subject) ? "Pago de Servicio: CENTROSUR" : subject,
                String.IsNullOrEmpty(title) ? "Comprobante de Recaudaci&oacute;n." : title,
                body,
                codigoSocio,
                cellphone,
                textmessage,
                nombre);
        }

        public bool EnviarComprobante(string sCodTransaIPSRP, string sCodigoSocio, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_COMPROB_EMP_ELECTRICA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sCodTransaIPSRP.Trim();
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterErrorCorreo = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorCorreo.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterErrorCorreo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCorreo.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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


        public bool GrabarAuditoriaCentroSur(AudiCentroSur audiCentroSur, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_GUARDA_TRAMAS_AUDI", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = audiCentroSur.CodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 1)).Value = audiCentroSur.Plataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = audiCentroSur.CodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = audiCentroSur.CodigoMovimientoOT;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_nc", OracleDbType.Decimal)).Value = audiCentroSur.CodigoMovimientoNC;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 50)).Value = audiCentroSur.CodigoTransaccionIP;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_contrato", OracleDbType.NVarchar2, 30)).Value = audiCentroSur.CodigoContrato;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = audiCentroSur.Valor;
            myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = audiCentroSur.Comision;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 2)).Value = audiCentroSur.TipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 100)).Value = audiCentroSur.Tipo;
            myCMD.Parameters.Add(new OracleParameter("pv_ident", OracleDbType.NVarchar2, 100)).Value = audiCentroSur.Ident;
            myCMD.Parameters.Add(new OracleParameter("pv_numero", OracleDbType.NVarchar2, 100)).Value = audiCentroSur.Numero;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.Mensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_logo_no", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.LogoNo;
            myCMD.Parameters.Add(new OracleParameter("pv_log_msg_no", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.LogoMsgNo;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v1", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.MessageV1;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v2", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.MessageV2;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v3", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.MessageV3;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v4", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.MessageV4;
            myCMD.Parameters.Add(new OracleParameter("pv_parametro", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.Parametro;
            myCMD.Parameters.Add(new OracleParameter("pv_s_row", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.sRow;
            myCMD.Parameters.Add(new OracleParameter("pv_field", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.Field;
            myCMD.Parameters.Add(new OracleParameter("pv_sistema", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.Sistema;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = audiCentroSur.CodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = audiCentroSur.CodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = audiCentroSur.CodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = audiCentroSur.CodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = audiCentroSur.NombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_error", OracleDbType.NVarchar2, 100)).Value = audiCentroSur.TipoError;
            myCMD.Parameters.Add(new OracleParameter("pc_error", OracleDbType.Clob)).Value = audiCentroSur.Error;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //****13/07/2016
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet DatosIVA(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_DATOS_IVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //10/12/2018
        //*************Service.aspx
        public DataSet DatosTransaccionesAPP(string sCodigoEmpresa, string sCodigoIP, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_DATOS_TRANSA_APP", cn);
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

        //12/12/2018
        //*************Service.aspx
        public DataSet ConsultaCierre(string sFechaCierre, out string sCierre, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_CONSULTA_CIERRE_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCierre).ToString("dd/MM/yyyy")));

            OracleParameter paramterCierre = myCMD.Parameters.Add("pv_cierre", OracleDbType.NVarchar2, 200);
            paramterCierre.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCierre = paramterCierre.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCierre.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
