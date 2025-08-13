using CapaDatos;
using System.Data;
using System.Globalization;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;

namespace CapaDeDatosBilletera
{
    public class clsBilleteraMovil: clsConectar
    {
        CultureInfo culture;
        public clsBilleteraMovil(string sUser, string sPass, string sHost)
           : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }
        public List<MovimientosBilleteraMovil> getMovimientosBilletera(string codigoEmpresa, string codigoMoneda, string tipoCliente, string codigoProducto, string numeroCuenta, string fechaInicio, string fechaFin, out string sPVError, out string sError)
        {
            List<MovimientosBilleteraMovil> movimientos = new List<MovimientosBilleteraMovil>();
            
            sError = string.Empty;
            sPVError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_MOVIMIENTOS_BILLETERA", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2, 10)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.NVarchar2, 10)).Value = codigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_tipo_Cli", OracleDbType.NVarchar2, 10)).Value = tipoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.NVarchar2, 10)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.NVarchar2, 10)).Value = numeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicio).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFin).ToString("dd/MM/yyyy")));

                myCMD.Parameters.Add("C_Momvimientos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError1.Direction = ParameterDirection.Output;

                DataSet ds= DevolverDataSet(myCMD, out sError);

                sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

                if (string.IsNullOrEmpty(sError))
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        movimientos.Add(new MovimientosBilleteraMovil
                        {
                            FechaTransa = row["FECHA_TRANSA"].ToString(),
                            CodigoTransaccion = row["CODIGO_TRANSACCION"].ToString(),
                            Transaccion = row["TRANSACCION"].ToString(),
                            CodigoConcepto = row["CODIGO_CONCEPTO"].ToString(),
                            Concepto = row["CONCEPTO"].ToString(),
                            Abreviado = row["ABREVIADO"].ToString(),
                            EfectivoIngreso = row["EFECTIVO_INGRESO"].ToString(),
                            ChequeIngreso = row["CHEQUE_INGRESO"].ToString(),
                            EfectivoEgreso = row["EFECTIVO_EGRESO"].ToString(),
                            ChequeEgreso = row["CHEQUE_EGRESO"].ToString(),
                            Total = row["TOTAL"].ToString(),
                            Saldo = row["SALDO"].ToString(),
                            Observaciones = row["OBSERVACIONES"].ToString(),
                            FechaSistema = row["FECHA_SISTEMA"].ToString(),
                            Usuario = row["USUARIO"].ToString(),
                            Terminal = row["TERMINAL"].ToString(),
                            NumMovimiento = row["NUM_MOVIMIENTO"].ToString(),
                            Comprobante = row["COMPROBANTE"].ToString(),
                            AgenciaElabTransa = row["AGENCIA_ELAB_TRANSA"].ToString(),
                            Deposito = row["DEPOSITO"].ToString(),
                            Retiro = row["RETIRO"].ToString()
                        });
                    }
                }

                return movimientos;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return movimientos;
            }

           
        }

        public DataSet CargarComercios(string sCodigoInstitucion, out string sPVError, out string sError)
        {

            if (sCodigoInstitucion.Equals("0"))
            {
                OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_COMERCIOS", cn);
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("C_COMERCIOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
                parameter2.Direction = ParameterDirection.Output;
                DataSet ds = DevolverDataSet(myCMD, out sError);
                sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
                return ds;
            }
            else
            {
                OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_COMERCIOS_UNICO", cn);
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoInstitucion;
                myCMD.Parameters.Add(new OracleParameter("C_COMERCIOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
                parameter2.Direction = ParameterDirection.Output;
                DataSet ds = DevolverDataSet(myCMD, out sError);
                sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
                return ds;
            }
        }

        public DataSet PBuscaInst_CE(string sTipoFiltro, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_INS_BILLETERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_filtro", OracleDbType.NVarchar2, 200)).Value = sTipoFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("C_CURSOR", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            return ds;
        }

        public DataSet PBuscaInst_CE_SUC(string sCodigoInstitucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_SUC_BILLETERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_inst", OracleDbType.NVarchar2, 200)).Value = sCodigoInstitucion;
            OracleParameter parameter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("C_CURSOR", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            return ds;
        }

        public Boolean GuardarInsBilletera(string sSolicitud, string sCodigoUsuario, string sCodigoInstINT, string sNombreInstitucion, string sClaveInstitucion,
                                           string sEstado, string sFechaVigenciaIni, string sFechaVigenciaFin, string sResponsableIns,
                                           string sCedulaRucIns, string sObservaciones, string sCuenNumeroCuenta, string sCodigoProducto,
                                           string sCodigoSocio, string sEstablecimiento,
                                           string sDireccionInst, string sCorreoInst,
                                           string sTelfInstitucion, string sIdCategoria,
                                           string sBeneficiosInst, string sIdProvincia, string sIdCiudad,
                                           string sLinkUrl, string sRedes, string sTipoSuc, string sTipoCanal,
                                           out string sCodigoInsOUT, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoInsINT = myCMD.Parameters.Add("pn_codigo_institucion", OracleDbType.Decimal);
            paramterCodigoInsINT.Direction = ParameterDirection.InputOutput;
            paramterCodigoInsINT.Value = new OracleDecimal(Decimal.TryParse(sCodigoInstINT, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add(new OracleParameter("pv_nombre_institucion", OracleDbType.NVarchar2, 200)).Value = sNombreInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_clave_institucion", OracleDbType.NVarchar2, 200)).Value = sClaveInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigincia_incial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenciaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pb_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenciaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_resonsable_insituticion", OracleDbType.NVarchar2, 500)).Value = sResponsableIns;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_ruc_responsable", OracleDbType.NVarchar2, 500)).Value = sCedulaRucIns;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_nombre_establecimiento", OracleDbType.NVarchar2, 100)).Value = sEstablecimiento;

            myCMD.Parameters.Add(new OracleParameter("pv_direccion_inst", OracleDbType.NVarchar2, 500)).Value = sDireccionInst;
            myCMD.Parameters.Add(new OracleParameter("pv_correo_inst", OracleDbType.NVarchar2, 100)).Value = sCorreoInst;
            myCMD.Parameters.Add(new OracleParameter("pv_telf_inst", OracleDbType.NVarchar2, 100)).Value = sTelfInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_id_categoria", OracleDbType.NVarchar2, 100)).Value = sIdCategoria;
            myCMD.Parameters.Add(new OracleParameter("pv_beneficios_inst", OracleDbType.NVarchar2, 100)).Value = sBeneficiosInst;
            myCMD.Parameters.Add(new OracleParameter("pv_id_provincia", OracleDbType.NVarchar2, 100)).Value = sIdProvincia;
            myCMD.Parameters.Add(new OracleParameter("pv_id_ciudad", OracleDbType.NVarchar2, 100)).Value = sIdCiudad;
            myCMD.Parameters.Add(new OracleParameter("pv_link_url", OracleDbType.NVarchar2, 100)).Value = sLinkUrl;
            myCMD.Parameters.Add(new OracleParameter("pv_redes", OracleDbType.NVarchar2, 100)).Value = sRedes;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_sucursal", OracleDbType.NVarchar2, 100)).Value = sTipoSuc;
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob, ParameterDirection.Input)).Value = null;

            myCMD.Parameters.Add(new OracleParameter("pv_actividad", OracleDbType.NVarchar2, 500)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("pv_desc_actividad", OracleDbType.NVarchar2, 500)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("pv_latitud", OracleDbType.NVarchar2, 500)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("pv_longitud", OracleDbType.NVarchar2, 500)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_canal", OracleDbType.NVarchar2, 500)).Value = sTipoCanal;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoInsOUT = paramterCodigoInsINT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoInsINT.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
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

        public DataSet ObtenerComerciosAfiliados(out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_COMERCIOS_AFILIADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            return ds;
        }

        public bool RegistroSolicitudAfiliacionComercio(string codigoSocio, string store, string nameAffiliated, string cellPhone, string city, string address, out string sError)
        {

            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_REGISTRO_SOLICITUD_AFILIACION_COMERCIO", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_COMERCIO", OracleDbType.NVarchar2)).Value = store;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_SOLICITANTE", OracleDbType.NVarchar2)).Value = nameAffiliated;
            myCMD.Parameters.Add(new OracleParameter("PV_CELULAR_SOLICITANTE", OracleDbType.NVarchar2)).Value = cellPhone;
            myCMD.Parameters.Add(new OracleParameter("PV_CIUDAD_SOLICITANTE", OracleDbType.NVarchar2)).Value = city;
            myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_COMERCIO", OracleDbType.NVarchar2)).Value = address;


            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


            if (r && sError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;

        }

        public DataSet GetBeneficios(string codigoEntidad, string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_OBTENER_BENEFICIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = codigoEntidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            return ds;
        }

    }

}
