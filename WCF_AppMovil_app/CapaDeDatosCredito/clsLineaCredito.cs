using CapaDatos;
using CapaDeDatosCredito.Modelos;
using log4net;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace CapaDeDatosCredito
{
    public class clsLineaCredito : clsConectar
    {
        CultureInfo ecCulture = new CultureInfo("es-EC");
        public clsLineaCredito(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarInfoSocio(string sCodSocio, string sCodEmp, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_INFORMACION_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("C_INF_PERSONAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INF_CONTACTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INF_TRABAJO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarCantonParroquia(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_LUGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2)).Value = sFiltro;

            myCMD.Parameters.Add("C_LUGARES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean ActualizarDatosSocio(string sCodEmp,
                                            string sCodSocio,
                                            string sTelefono,
                                            string sCelular,
                                            string sEmail,
                                            string sCodDireccion,
                                            string sSector,
                                            string sCallePrinc,
                                            string sNumCasa,
                                            string sCalleSec,
                                            string sReferencia,
                                            string sNumRegDir,
                                            string sRazonSocial,
                                            string sDirTrab,
                                            string sTlfTrab,
                                            string sObservacionTrab,
                                            string sNumRegTrab,
                                            out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ACTUALIZA_INFORMACION_SOCIO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumTelf_conv", OracleDbType.NVarchar2)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumTelf_cel", OracleDbType.NVarchar2)).Value = sCelular;
            myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_direccion", OracleDbType.NVarchar2)).Value = sCodDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Sector", OracleDbType.NVarchar2)).Value = sSector;
            myCMD.Parameters.Add(new OracleParameter("Pv_calleprincipal", OracleDbType.NVarchar2)).Value = sCallePrinc;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumCasa", OracleDbType.NVarchar2)).Value = sNumCasa;
            myCMD.Parameters.Add(new OracleParameter("Pv_callesecundaria", OracleDbType.NVarchar2)).Value = sCalleSec;
            myCMD.Parameters.Add(new OracleParameter("Pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_registro_dir", OracleDbType.Decimal)).Value = sNumRegDir;
            myCMD.Parameters.Add(new OracleParameter("Pv_RazonSocial", OracleDbType.NVarchar2)).Value = sRazonSocial;
            myCMD.Parameters.Add(new OracleParameter("Pv_direccionTrab", OracleDbType.NVarchar2)).Value = sDirTrab;
            myCMD.Parameters.Add(new OracleParameter("Pv_telfTrabajo", OracleDbType.NVarchar2)).Value = sTlfTrab;
            myCMD.Parameters.Add(new OracleParameter("Pv_ObservacionTrab", OracleDbType.NVarchar2)).Value = sObservacionTrab;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_registro_Trab", OracleDbType.Decimal)).Value = sNumRegTrab;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;

        }

        public DataSet CargarTipoCredito(string sCodEmp, string sCodigoDestinoEconomico, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_PRODUCTOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoDestEcon", OracleDbType.Decimal)).Value = sCodigoDestinoEconomico;

            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDestinoEconomico(string sCodGrupo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DESTINO_ECONOMICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoGrupo", OracleDbType.Decimal)).Value = sCodGrupo;

            myCMD.Parameters.Add("C_DESTINO_ECONOMICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosTipoCredito(string sCodEmp, string sCodProd, string sCodUser, string sTipoCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DATOS_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodUser;
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = sTipoCredito;
            
            myCMD.Parameters.Add("C_DATOS_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_APROBACION_REQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarPolizasCredLinea(string sCodEmp, string sPlazo, string sCodUser, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CERTDEP_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodUser;
            myCMD.Parameters.Add(new OracleParameter("Pn_PlazoCred", OracleDbType.Decimal)).Value = sPlazo;

            myCMD.Parameters.Add("C_TIENE_POLIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarTablaAmortizacion(string sCodEmp, string sCodSocio, string sCodProd, string sMonto, string sPlazoNumCuotas,
                                                string sTipoAmortiza, string sCodigoPlazo, out string sPVerror, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GENERA_TABAMORTIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoProducto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_montoSolicitado", OracleDbType.Decimal)).Value = sMonto;
            myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortiza;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoPlazo", OracleDbType.Decimal)).Value = sCodigoPlazo;


            myCMD.Parameters.Add("C_IMPCRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVerror = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            return ds;
        }

        public DataSet CargarTablaAmortizacionV2(string sCodSocio, string sCodProd, string sMonto, string sPlazoNumCuotas,
                                                string sTipoAmortiza, string tipoGarantia, string referenciaGarantia, string codigoProductoGarantia, string fechaPrimerPago, out string sPVerror, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_GENERA_TABAMORTIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoProducto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_montoSolicitado", OracleDbType.Decimal)).Value = sMonto;
            myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortiza;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_garantia", OracleDbType.NVarchar2, 5)).Value = string.IsNullOrWhiteSpace(tipoGarantia) ? null : tipoGarantia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_prod_garantia", OracleDbType.Decimal)).Value = codigoProductoGarantia;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_ref_garantia", OracleDbType.Decimal)).Value = referenciaGarantia;

            myCMD.Parameters.Add("C_IMPCRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_PRIM_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(fechaPrimerPago, ecCulture));

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVerror = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            return ds;
        }

        public Boolean GrabarCalificacionCredNegado(string sCodEmp,
                                            string sCodSocio,
                                            string sNomSocio,
                                            string sCodProd,
                                            string sTlf,
                                            string sCelular,
                                            string sEmail,
                                            string sMotivoNoCumple,
                                            out string sPVerror,
                                            out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CALIFICACION_CREDITO_NEGADO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_NombresSocio", OracleDbType.NVarchar2)).Value = sNomSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2)).Value = sTlf;
            myCMD.Parameters.Add(new OracleParameter("Pv_Celular", OracleDbType.NVarchar2)).Value = sCelular;
            myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_NoCumple", OracleDbType.NVarchar2)).Value = sMotivoNoCumple;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVerror = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (!r || sError.Trim().Length != 0 || sPVerror.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;

        }


        public Boolean GrabarHistoDatosSocio(string sCodEmp,
                                            string sTlf,
                                            string sCelular,
                                            string sEmail,
                                            string sCantonParroquia,
                                            string sSector,
                                            string sCallePrinc,
                                            string sNumCasa,
                                            string sCalleSec,
                                            string sReferencia,
                                            string sRazonSocial,
                                            string sDireccion,
                                            string sTrabTlf,
                                            string sTrabObservacion,
                                            string sCodSocio,
                                            out string sPVerror,
                                            out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_HISTORIAL_DATOSGEN_SOCIO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_telefono", OracleDbType.NVarchar2)).Value = sTlf;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_celular", OracleDbType.NVarchar2)).Value = sCelular;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_email", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_canton_parroquia", OracleDbType.NVarchar2)).Value = sCantonParroquia;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_sector", OracleDbType.NVarchar2)).Value = sSector;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_calleprincipal", OracleDbType.NVarchar2)).Value = sCallePrinc;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_numero_casa", OracleDbType.NVarchar2)).Value = sNumCasa;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_callesecundaria", OracleDbType.NVarchar2)).Value = sCalleSec;
            myCMD.Parameters.Add(new OracleParameter("Pv_soc_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_trab_razon_social", OracleDbType.NVarchar2)).Value = sRazonSocial;
            myCMD.Parameters.Add(new OracleParameter("Pv_trab_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_trab_telefono", OracleDbType.NVarchar2)).Value = sTrabTlf;
            myCMD.Parameters.Add(new OracleParameter("Pv_trab_observacion", OracleDbType.NVarchar2)).Value = sTrabObservacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSocio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVerror = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (!r || sError.Trim().Length != 0 || sPVerror.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;

        }

        public Boolean GenerarCredLinea2(string sCodEmp,
                                       string sCodSocio,
                                       string sCodProd,
                                       string sCodDestino,
                                       string sDescDestino,
                                       string sMontoSolicitado,
                                       string sPlazoNumCuotas,
                                       string sTipoAmortizacion,
                                       string sObsDesEcon,
                                       string sNumeroCreditoNovado1,
                                       string sNumeroCreditoNovado2,
                                       string sNumCred,
                                       string sDispositivo,
                                       string sPlataforma,
                                       string sCodigoPlazo,
                                       string fechaPrimerPago,
                                       string cuentaDesembolso,
                                       out string sPVError,
                                       out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GENERA_CREDITO_WEB_LINEA", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta", OracleDbType.NVarchar2)).Value = cuentaDesembolso;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_DestinoEcon", OracleDbType.Decimal)).Value = sCodDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_Desc_DestinoEcon", OracleDbType.NVarchar2)).Value = sDescDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
            myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortizacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_ObsDestEcon", OracleDbType.NVarchar2)).Value = sObsDesEcon;

            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = sNumeroCreditoNovado1;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = sNumeroCreditoNovado2;

            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_DISPOSITIVO", OracleDbType.NVarchar2, 1000)).Value = sDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;

            /*
             * Pn_codigoPlazo 0 si es sin garantia de poliza
             * Si es con garantia de poliza debe ir el codigo de plazo de la poliza
             */
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoPlazo", OracleDbType.Decimal)).Value = sCodigoPlazo;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_PRIM_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(fechaPrimerPago, ecCulture));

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

        public Boolean GenerarCredLineaTemp2(string sCodigoEmpresa, string sCodigoProducto, string sCodigoSocio, string sMontoSolicitado,
                                        string sPlazoCuotas, string sObservacionesDestEconomico, string sTipoAmortizacion, out string sNumeroCredito,
                                        string sDispositivo, string sPlataforma, string codigoPlazo, string fechaPrimerPago,string cuentaDesembolso, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDA_CRED_LINEA_TEMP", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta", OracleDbType.NVarchar2, 100)).Value = cuentaDesembolso;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
            myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pv_ObsDestEcon", OracleDbType.NVarchar2, 1000)).Value = sObservacionesDestEconomico;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortizacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoPlazo", OracleDbType.Decimal)).Value = codigoPlazo;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroCredito", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("PV_ID_DISPOSITIVO", OracleDbType.NVarchar2, 1000)).Value = sDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_PRIM_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(fechaPrimerPago, ecCulture));

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroCredito = Convert.ToString(paramter2.Value);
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

        public Boolean GuardarMensajesErrorCredLinea(string sNumeroCredito, string sMensajeError, string sDescripcionError, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GUARDA_AUDI_LINEA_CRED", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_error", OracleDbType.NVarchar2, 4000)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_error", OracleDbType.NVarchar2, 4000)).Value = sDescripcionError;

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

        public DataSet CargarNumeroLetra(string numero, out string numletra, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("NUMERO_LETRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("numero", OracleDbType.Decimal)).Value = numero;

            OracleParameter paramter1 = myCMD.Parameters.Add("letra", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            numletra = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet DatosSocioImpPag(string sCodigoSocio, string sNumeroCredito, string sCodigoEmpresa,
                                        out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_DATOS_PERS_NATURAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_BSOLINGRE_NATURAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet DatosImpresionPagare(string sNumeroCredito, string sCodigoSocios, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_DATOS_CREDITO_IMP_PAG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocios;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos_credito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet DatosGarantesImpPag(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_DATOS_GARANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_SOCIOS_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet ValidaConsultaEquifax(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VALIDA_CONSULTA_EQUIFAX", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_VALIDA_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        public Boolean GuardaDatosEquifax(string sResultadoEvaluacion, string sSegmentacioncliente, string sScoredeudor, string sRiesgoacumulado,
                                          string sScoresobreendeudamiento, string sTipoconsulta, string sScoreconyugue, string sIngresovalidado,
                                          string sNivelingresos, string sMontoaprobado, string sPlazo, string sCuotamensual, string sCapacidadpago,
                                          string sTipomodelo, string sTipoclientetitular, string sTipoclienteconyuge, string sCodigoUsuario,
                                          string sFechaConsulta, string sCodigoSocio,
                                          out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABA_EQUIFAX_CONSULTA", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_resultadoevaluacion", OracleDbType.NVarchar2, 200)).Value = sResultadoEvaluacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_segmentacioncliente", OracleDbType.NVarchar2, 200)).Value = sSegmentacioncliente;
            myCMD.Parameters.Add(new OracleParameter("Pv_scoredeudor", OracleDbType.NVarchar2)).Value = sScoredeudor;
            myCMD.Parameters.Add(new OracleParameter("Pn_riesgoacumulado", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sRiesgoacumulado, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_scoresobreendeudamiento", OracleDbType.NVarchar2)).Value = sScoresobreendeudamiento;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoconsulta", OracleDbType.NVarchar2, 200)).Value = sTipoconsulta;
            myCMD.Parameters.Add(new OracleParameter("Pv_scoreconyugue", OracleDbType.NVarchar2)).Value = sScoreconyugue;
            myCMD.Parameters.Add(new OracleParameter("Pv_ingresovalidado", OracleDbType.NVarchar2)).Value = sIngresovalidado;
            myCMD.Parameters.Add(new OracleParameter("Pv_nivelingresos", OracleDbType.NVarchar2)).Value = sNivelingresos;
            myCMD.Parameters.Add(new OracleParameter("Pn_montoaprobado", OracleDbType.Decimal)).Value = sMontoaprobado;
            myCMD.Parameters.Add(new OracleParameter("Pn_plazo", OracleDbType.Decimal)).Value = sPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuotamensual", OracleDbType.Decimal)).Value = sCuotamensual;
            myCMD.Parameters.Add(new OracleParameter("Pn_capacidadpago", OracleDbType.Decimal)).Value = sCapacidadpago;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipomodelo", OracleDbType.NVarchar2)).Value = sTipomodelo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoclientetitular", OracleDbType.NVarchar2)).Value = sTipoclientetitular;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipoclienteconyuge", OracleDbType.NVarchar2)).Value = sTipoclienteconyuge;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_consulta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConsulta).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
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
            return r;
        }

        public DataSet ConsultaEquifax(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_EQUIFAX", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public bool GrabarDocumentosFirmadosCredLinea(string sNumCred, string sPagare, string sSoliCred, string sTablaAmort,
            out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABAR_DOC_CRED_LINEA", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CRED", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_DOC", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("PV_DOC", OracleDbType.NVarchar2, 5000)).Value = sPagare;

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

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SERVICIOS_WEB.P_GRABAR_DOC_CRED_LINEA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CRED", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_DOC", OracleDbType.Decimal)).Value = 2;
            myCMD.Parameters.Add(new OracleParameter("PV_DOC", OracleDbType.NVarchar2, 5000)).Value = sSoliCred;

            paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SERVICIOS_WEB.P_GRABAR_DOC_CRED_LINEA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CRED", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_DOC", OracleDbType.Decimal)).Value = 3;
            myCMD.Parameters.Add(new OracleParameter("PV_DOC", OracleDbType.NVarchar2, 5000)).Value = sTablaAmort;

            paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;
        }

        public Boolean AnularCreditoLinea(string sNumCred,
                                            string sValor,
                                            string sMaquina,
                                            string sCodUsuario,
                                            out string sPVError,
                                            out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_credito.P_ANULA_CREDITO", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PN_NRO_CREDITO", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_FLAT", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("PV_MAQUINA", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;

        }

        public DataSet ConsultaNovacion(string sCodSocio,
                                        out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_LISTAR_CREDITOS_NOVAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("C_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet ListarCreditos(string sCodigoEmpresa, string sCodSocio, string sFecIni, string sFecFin, string sTipoConsulta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_CRED_APP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_FecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoConsulta", OracleDbType.NVarchar2, 1)).Value = sTipoConsulta;

            myCMD.Parameters.Add("C_CREDITOSAPP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);            
        }

        public DataSet ObtenerDocumentoCreditoLinea(string sNumCred, string sTipoDoc, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_DOC_CRED_LINEA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoDocumento", OracleDbType.Decimal)).Value = sTipoDoc;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ValidarGarantiaSobrePoliza(string sCodEmpresa, string sCodSocio, string sMonto, string sNumPoliza, string sPlazo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VALIDA_GARANTIA_POLIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoPlazo", OracleDbType.Decimal)).Value = sNumPoliza;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo", OracleDbType.Decimal)).Value = sPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_MontoCred", OracleDbType.Decimal)).Value = sMonto;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            return ds;
        }

        public bool GuardarEquifax(string sCodigoEmpresa,
                                            string sCodigoSocio,
                                            string sMontoCredito,
                                            string sPlazo,
                                            string sScoreDeudor, 
                                            string plataforma,
                                            string resultadoConsulta,
                                            out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_servicios_web.P_GUARDA_EQUIFAX_LINCRE", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_MontoCredito", OracleDbType.Decimal)).Value = sMontoCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo", OracleDbType.Decimal)).Value = sPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_ScoreDeudor", OracleDbType.Decimal)).Value = sScoreDeudor;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2, 10)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_resultado", OracleDbType.Clob)).Value = resultadoConsulta;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;

        }

        public DataSet ConsultarEquifaxTablas(string sCodEmpresa, string sCodSocio, decimal monto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_CONSULTA_EQUIFAX_LINCRE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = monto;

            myCMD.Parameters.Add("C_DATOS_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        public int ExisteResumenSocio(string sCodigoSocio,
                                            out string sError)
        {
            
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_CONSULTA_RESUMEN_SOCIO", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_DATOS_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;


            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (sError.Trim().Length != 0)
            {
                cn.Close();
                return 0;
            }
            else
            {
                
                if (ds.Tables.Count == 1)
                {
                    if(ds.Tables[0].Rows.Count==1)
                    {

                        int cant = int.Parse(ds.Tables[0].Rows[0]["CANT"].ToString());
                        cn.Close();
                        return cant;
                    }
                    else
                    {
                        return 0;
                    }
                }
                return 0;
            }
        }

        public List<CredTipoGarantia> ObtenerTiposGarantia(long codigoSocio, out string sPVError, out string sError)
        {
            List<CredTipoGarantia> tiposGarantias = new List<CredTipoGarantia>();
            sPVError = string.Empty;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("pk_credito_smart.p_tipo_garantias_cred", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

                myCMD.Parameters.Add("C_TIPO_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if(ds.Tables.Count == 1)
                {
                    foreach(DataRow row in ds.Tables[0].Rows)
                    {
                        tiposGarantias.Add(new CredTipoGarantia
                        {
                            TigaCodigo = row["TIGA_CODIGO"].ToString(),
                            Descripcion = row["DESCRIPCION"].ToString(),
                            CodigoProducto = int.Parse(row["CODIGO_PRODUCTO"].ToString()),
                            Descripcion2 = row["DESCRIPCION2"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
            }

            return tiposGarantias;
        }

        public List<CredTipoGarantia> ObtenerTiposGarantiasSocio(long codigoSocio, string tipoCredito, decimal sNumeroCredNovado1, decimal sNumeroCredNovado2, out string sPVError, out string sError)
        {
            List<CredTipoGarantia> tiposGarantias = new List<CredTipoGarantia>();
            sPVError = string.Empty;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("pk_credito_smart.p_tipo_garantias_cred_socio", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = sNumeroCredNovado1;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = sNumeroCredNovado2;



                myCMD.Parameters.Add("C_TIPO_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (ds.Tables.Count == 1)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        tiposGarantias.Add(new CredTipoGarantia
                        {
                            TigaCodigo = row["TIGA_CODIGO"].ToString(),
                            Descripcion = row["DESCRIPCION"].ToString(),
                            CodigoProducto = int.Parse(row["CODIGO_PRODUCTO"].ToString()),
                            Descripcion2 = row["DESCRIPCION2"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
            }

            return tiposGarantias;
        }

        public List<CredGarantia> ObtenerGarantiasDisponibles(long codigoSocio, long codigoProducto, out string sPVError, out string sError)
        {
            List<CredGarantia> garantias = new List<CredGarantia>();
            sPVError = string.Empty;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("pk_credito_smart.p_garantias_creditosmart", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;

                myCMD.Parameters.Add("C_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (ds.Tables.Count == 1)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        garantias.Add(new CredGarantia
                        {
                            TigaCodigo = row["TIGA_CODIGO"].ToString(),
                            CodigoProducto = string.IsNullOrEmpty(row["CODIGO_PRODUCTO"].ToString()) ? 0 : int.Parse(row["CODIGO_PRODUCTO"].ToString()),
                            Referencia = string.IsNullOrEmpty(row["REFERENCIA"].ToString()) ? 0 : long.Parse(row["REFERENCIA"].ToString()),
                            Valor = string.IsNullOrEmpty(row["VALOR"].ToString()) ? 0 : decimal.Parse(row["VALOR"].ToString()),
                            MontoMaxCred = string.IsNullOrEmpty(row["MONTO_MAX_CRED"].ToString()) ? 0 : decimal.Parse(row["MONTO_MAX_CRED"].ToString()),
                            FecVen = string.IsNullOrEmpty(row["fecven"].ToString()) ? "" : Convert.ToDateTime(row["fecven"].ToString()).ToString("dd/MM/yyyy")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
            }

            return garantias;
        }

        public List<CredGarantia> ObtenerGarantiasDisponiblesTipo(long codigoSocio, long codigoProducto, long tipoCredito, out string sPVError, out string sError)
        {
            List<CredGarantia> garantias = new List<CredGarantia>();
            sPVError = string.Empty;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("pk_credito_smart.p_garantias_creditosmart_tipo", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;


                myCMD.Parameters.Add("C_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (ds.Tables.Count == 1)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        garantias.Add(new CredGarantia
                        {
                            TigaCodigo = row["TIGA_CODIGO"].ToString(),
                            CodigoProducto = string.IsNullOrEmpty(row["CODIGO_PRODUCTO"].ToString()) ? 0 : int.Parse(row["CODIGO_PRODUCTO"].ToString()),
                            Referencia = string.IsNullOrEmpty(row["REFERENCIA"].ToString()) ? 0 : long.Parse(row["REFERENCIA"].ToString()),
                            Valor = string.IsNullOrEmpty(row["VALOR"].ToString()) ? 0 : decimal.Parse(row["VALOR"].ToString()),
                            MontoMaxCred = string.IsNullOrEmpty(row["MONTO_MAX_CRED"].ToString()) ? 0 : decimal.Parse(row["MONTO_MAX_CRED"].ToString()),
                            FecVen = string.IsNullOrEmpty(row["fecven"].ToString()) ? "" : Convert.ToDateTime(row["fecven"].ToString()).ToString("dd/MM/yyyy")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
            }

            return garantias;
        }

        public bool CumpleCondicionCertificadosAport(long codigoSocio, out string sPVError, out string sPVMensaje, out string sError)
        {
            bool cumpleCondicion = false;
            sPVError = string.Empty;
            sPVMensaje = string.Empty;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("pk_credito_smart.P_VALIDA_CERT_APORTA", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterMens = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMens.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVMensaje = paramterMens.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMens.Value.ToString();
                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                cumpleCondicion = string.IsNullOrWhiteSpace(sPVMensaje) && string.IsNullOrWhiteSpace(sPVError);
            }
            catch(Exception ex)
            {
                sError = ex.ToString();
                cumpleCondicion = false;
            }

            return cumpleCondicion;
        }


        public bool GenerarCreditoSmart(string sCodSocio,
                                       string sCodProd,
                                       string sCodDestino,
                                       string sDescDestino,
                                       string sMontoSolicitado,
                                       string sPlazoNumCuotas,
                                       string sTipoAmortizacion,
                                       string sObsDesEcon,
                                       string sNumeroCreditoNovado1,
                                       string sNumeroCreditoNovado2,
                                       string sNumCred,
                                       string sDispositivo,
                                       string sPlataforma,
                                       string tipoGarantia,
                                       string codProdGarantia,
                                       string refGarantia,
                                       string fechaPrimerPago,
                                       string cuentaDesembolso,
                                       out string sMensajeError,
                                       out string sPVError,                                       
                                       out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            try
            {
                
                OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_GENERA_CREDITO_WEB_LINEA", cn);

                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta", OracleDbType.NVarchar2)).Value = cuentaDesembolso;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodProd;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cod_DestinoEcon", OracleDbType.NVarchar2)).Value = sCodDestino;
                myCMD.Parameters.Add(new OracleParameter("Pv_Desc_DestinoEcon", OracleDbType.NVarchar2)).Value = sDescDestino;
                myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
                myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoNumCuotas;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortizacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_ObsDestEcon", OracleDbType.NVarchar2)).Value = sObsDesEcon;

                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = sNumeroCreditoNovado1;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = sNumeroCreditoNovado2;

                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumCred;
                myCMD.Parameters.Add(new OracleParameter("PV_ID_DISPOSITIVO", OracleDbType.NVarchar2, 1000)).Value = sDispositivo;
                myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;

                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_garantia", OracleDbType.NVarchar2, 5)).Value = tipoGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_prod_garantia", OracleDbType.Decimal)).Value = codProdGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_num_ref_garantia", OracleDbType.Decimal)).Value = refGarantia;


                OracleParameter paramterMens = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 2000);
                paramterMens.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
                paramter.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_PRIM_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(fechaPrimerPago, ecCulture));

                bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sMensajeError = Convert.ToString(paramterMens.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMens.Value);
                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (!r || !string.IsNullOrWhiteSpace(sError) || !string.IsNullOrWhiteSpace(sPVError))
                {

                    log.Error(sMensajeError + sPVError + "# " + sNumCred.ToString());
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                

                myTrans.Commit();
                cn.Close();
                log.Error("Credito generado correctamente: #" + sNumCred.ToString());
                return true;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                sMensajeError = ex.Message;
                sPVError = ex.HResult.ToString();
                myTrans.Rollback();
                cn.Close();

                log.Error("Generacion de Credito error: " + sMensajeError);

                return false;
            }

        }

        public bool GenerarCreditoSmartTemp(string sCodigoProducto, string sCodigoSocio, string sMontoSolicitado,
                                        string sPlazoCuotas, string sObservacionesDestEconomico, string sTipoAmortizacion, out string sNumeroCredito,
                                        string sDispositivo, string sPlataforma, string tipoGarantia, string codProdGarantia, string refGarantia, 
                                        string fechaPrimerPago, string cuentaDesembolso, string sNumeroCredNovado1, string sNumeroCredNovado2,
                                        out string sMensajeError, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            try
            {

                OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_GUARDA_CRED_LINEA_TEMP", cn);

                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta", OracleDbType.NVarchar2, 100)).Value = cuentaDesembolso;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
                myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoCuotas;
                myCMD.Parameters.Add(new OracleParameter("Pv_ObsDestEcon", OracleDbType.NVarchar2, 1000)).Value = sObservacionesDestEconomico;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortizacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_garantia", OracleDbType.NVarchar2, 5)).Value = tipoGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_prod_garantia", OracleDbType.Decimal)).Value = codProdGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_num_ref_garantia", OracleDbType.Decimal)).Value = refGarantia;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroCredito", OracleDbType.Decimal);
                paramter2.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("PV_ID_DISPOSITIVO", OracleDbType.NVarchar2, 1000)).Value = sDispositivo;
                myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;

                OracleParameter paramterMens = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 2000);
                paramterMens.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_PRIM_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(fechaPrimerPago, ecCulture));

                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = string.IsNullOrWhiteSpace(sNumeroCredNovado1) ? "0" : sNumeroCredNovado1;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = string.IsNullOrWhiteSpace(sNumeroCredNovado2) ? "0" : sNumeroCredNovado2;

                bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sNumeroCredito = Convert.ToString(paramter2.Value);
                sMensajeError = Convert.ToString(paramterMens.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMens.Value);
                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || !string.IsNullOrWhiteSpace(sError) || !string.IsNullOrWhiteSpace(sPV_Error))
                {
                    log.Error("Error al generar el crédito: " + sMensajeError + sPV_Error + "# " + sNumeroCredito.ToString());
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                myTrans.Commit();
                cn.Close();
                log.Error("Credito temporal generado correctamente: #" + sNumeroCredito.ToString());
                return true;
            }
            catch (Exception ex)
            {

                sError = ex.ToString();
                sMensajeError = ex.Message;
                sPV_Error = ex.HResult.ToString();
                myTrans.Rollback();
                cn.Close();
                log.Error("Generacion de Credito error: " + sMensajeError);
                sNumeroCredito = "0";
                return false;
            }
        }

        public bool GenerarNewCreditoSmartTemp(string sCodigoProducto, string sCodigoSocio, string sMontoSolicitado,
                                        string sPlazoCuotas, string sObservacionesDestEconomico, string sTipoAmortizacion, out string sNumeroCredito,
                                        string sDispositivo, string sPlataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
                                        string fechaPrimerPago, string cuentaDesembolso, string sNumeroCredNovado1, string sNumeroCredNovado2,
                                        out string sMensajeError, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            try
            {

                OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_GUARDA_CRED_LINEA_TEMP", cn);

                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta", OracleDbType.NVarchar2, 100)).Value = cuentaDesembolso;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
                myCMD.Parameters.Add(new OracleParameter("Pn_PlazoNumCuotas", OracleDbType.Decimal)).Value = sPlazoCuotas;
                myCMD.Parameters.Add(new OracleParameter("Pv_ObsDestEcon", OracleDbType.NVarchar2, 1000)).Value = sObservacionesDestEconomico;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipoAmortizacion", OracleDbType.NVarchar2)).Value = sTipoAmortizacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_garantia", OracleDbType.NVarchar2, 5)).Value = tipoGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_prod_garantia", OracleDbType.Decimal)).Value = codProdGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_num_ref_garantia", OracleDbType.Decimal)).Value = refGarantia;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroCredito", OracleDbType.Decimal);
                paramter2.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("PV_ID_DISPOSITIVO", OracleDbType.NVarchar2, 1000)).Value = sDispositivo;
                myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;

                OracleParameter paramterMens = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 2000);
                paramterMens.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_PRIM_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(fechaPrimerPago, ecCulture));

                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = string.IsNullOrWhiteSpace(sNumeroCredNovado1) ? "0" : sNumeroCredNovado1;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = string.IsNullOrWhiteSpace(sNumeroCredNovado2) ? "0" : sNumeroCredNovado2;

                bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sNumeroCredito = Convert.ToString(paramter2.Value);
                sMensajeError = Convert.ToString(paramterMens.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMens.Value);
                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || !string.IsNullOrWhiteSpace(sError) || !string.IsNullOrWhiteSpace(sPV_Error))
                {
                    log.Error("Error en la generación de Credito: " + sPV_Error + " - | Socio: " + sCodigoSocio + " | # " + sNumeroCredito.ToString());
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                myTrans.Commit();
                cn.Close();
                log.Error("Credito temporal generado correctamente: #" + sNumeroCredito.ToString());
                return true;
            }
            catch (Exception ex)
            {

                sError = ex.ToString();
                sMensajeError = ex.Message;
                sPV_Error = ex.HResult.ToString();
                myTrans.Rollback();
                cn.Close();
                log.Error("Generacion de Credito error: " + sMensajeError);
                sNumeroCredito = "0";
                return false;
            }
        }

        public bool CambiarEstadosCreditos(decimal sNumeroCredito,
                                        string sUsuario,
                                        string sEstado,
                                        decimal sCodigoEmpresa,
                                        decimal sCodigoAgencia,
                                        decimal sCodigoSucursal,
                                        string sNombreMaquina,
                                        string sObservaciones,
                                        out string sMensajeError, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            bool r = false;

            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            try
            {

                OracleCommand myCMD = new OracleCommand("P_CAMBIA_ESTADO_CRED", cn);

                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.NVarchar2, 100)).Value = sUsuario;
                myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_NUEVO", OracleDbType.NVarchar2)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    sMensajeError = "Cambio de Estado de Credito realizado correctamente: #" + sNumeroCredito.ToString();
                    log.Error(sMensajeError);
                    return r;
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    sMensajeError = "Cambio de Estado de Credito realizado correctamente: #" + sNumeroCredito.ToString();
                    log.Error(sMensajeError);
                    return r;
                }

            }
            catch (Exception ex)
            {

                sError = ex.ToString();
                sMensajeError = ex.Message;
                sPV_Error = ex.HResult.ToString();
                myTrans.Rollback();
                cn.Close();
                log.Error("Error al cambiar estado de Credito error: " + sMensajeError);
                return false;
            }
        }

        public string ObtenerNombresSocio(string codigoSocio, out string sError)
        {
            string nombresSocio = string.Empty;
            sError = string.Empty;

            try
            {
                //string sql = "SELECT case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres else mcli_razon_social end as nombres from socios WHERE codigo_socio=:CODIGO_SOCIO";
                string sql = "SELECT vs.nombres_socio as nombres from v_datos_socios vs WHERE codigo_socio=:CODIGO_SOCIO";
                OracleCommand myCMD = new OracleCommand(sql, cn);
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add(new OracleParameter("CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if(string.IsNullOrWhiteSpace(sError))
                {
                    nombresSocio = ds.Tables[0].Rows[0]["nombres"].ToString();
                }
            }
            catch(Exception ex)
            {
                sError = ex.ToString();
            }

            return nombresSocio;
        }
    }
}
