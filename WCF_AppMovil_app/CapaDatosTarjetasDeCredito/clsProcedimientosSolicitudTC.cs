using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using CapaDatosTarjetasDeCredito.Modelos;
using log4net;
using CapaModelo;
using CapaDeDatosCommons;
using System.Data.SqlClient;

namespace CapaDatosTarjetasDeCredito
{
    public class clsProcedimientosSolicitudTC : clsConectar
    {
        /**
         * @Author: Adrian Carchipulla
         * Clase que contiene la llamada a los Procedimientos para el proceso de TARJETAS DE CREDITO
         */
        CultureInfo culture;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsProcedimientosSolicitudTC(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        public DataSet ConsultaParemetrizacionTC(string idPametro, string codigoEmpresa, string codigoCanal, string codigoProducto, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_CONSULTA_PARAMETRO_SISTEMA_POR_CANAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.NVarchar2, 50)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_PARAMETRO_SISTEMA", OracleDbType.NVarchar2, 50)).Value = idPametro;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CANAL", OracleDbType.NVarchar2, 50)).Value = codigoCanal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.NVarchar2, 50)).Value = codigoProducto;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet DatosUsuarioContrasenaEquifax(string sCodigoClave, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_DATOS_EQUIFAX_COOP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_clave", OracleDbType.Decimal)).Value = sCodigoClave;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosSocio(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_360.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        public DataSet DatosConsultaEquifax(string sCodigoSocio, string sCedulaConsulta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_360.P_DATOS_SOCIO_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_consulta", OracleDbType.NVarchar2)).Value = sCedulaConsulta;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_SEG_S", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_SEG_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALI_DET_TARJ_S", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALI_DET_TARJ_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_POLI_S", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_POLI_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        // ****CAPTEC
        public DataSet CargarCredencialesCaptec(string sCodigo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_OBTENER_CREDENCIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = sCodigo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****SE OBTIENE LOS DATOS DEL SOCIO PARA CREAR EL CLIENTE EN CAPTEC
        public DataSet ConsultaDatosocioTC(string sCodSocio, string sCodEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****CONSULTA LAS COMBINACIONES DE LOS NOMBRES DEL SOCIO PARA EL NOMBRE DEL PLASTICO DE LA TC
        public DataSet ConsultaNombresPlastico(string sCodSocio, string sCodEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_NOMBREPLASTICO_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****CONSULTA LA DIRECCION DEL SOCIO SEGUN EL TIPO (DOMICILIO o TRABAJO)
        public DataSet ConsultaDireccionSocio(string sCodSocio, string sCodEmpresa, string sTipoDireccion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_DIRECCIONES_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DIRECCION", OracleDbType.NVarchar2)).Value = sTipoDireccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****OBTIENE LAS CUENTAS VISTA DEL SOCIO
        public DataSet CuentasSocios(string sCodigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        // ****GRABA LA SOLICITUD: TC_SOLICITUD
        public Boolean GuardarSolicitud(bool crearDatosCaptec, string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sTipoIdentificacion,
                                string sNumeroIdentificacion, string sPrimerNombre, string sSegundoNombre, string sPrimerApellido, string sSegundoApellido,
                                string sCodigoGenero, string sFechaNacimiento, string sCodigoEstadoCivil, string sCodigoNacionalidad, string sCodigoActividadEconomica,
                                string sCodigoTablaIngresa, string sCodigoOficina, string sCodigoCiudad, string sCodigoEntregaTarjeta, string sCodigoEntregaEstado,
                                string sCodigoDireccion1, string sDireccion1, string sCodigoTelefono1, string sNumeroTelefono1, string sCodigoDireccion2, string sDireccion2,
                                string sCodigoTelefono2, string sNumeroTelefono2, string sEmail, string sTotalIngresos, string sNumeroCuenta, string sMetodoCadena,
                                string sCadena, string sNombreMaquina,

                                //--DATOS WEB SERVICES
                                string sUrl, string sUsuario, string sContraseña, string sDatos, out string sCodigoCliente, out string sMensajeErrorWebServices,
                                out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sCodigoCliente = "";
            sMensajeErrorWebServices = "";

            try
            {
                // ***GUARDA LA SOLICITUD
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_SOLICITUD";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_primer_nombre", OracleDbType.NVarchar2)).Value = sPrimerNombre;
                myCMD.Parameters.Add(new OracleParameter("Pv_segundo_nombre", OracleDbType.NVarchar2)).Value = sSegundoNombre;
                myCMD.Parameters.Add(new OracleParameter("Pv_primer_apellido", OracleDbType.NVarchar2)).Value = sPrimerApellido;
                myCMD.Parameters.Add(new OracleParameter("Pv_segundo_apellido", OracleDbType.NVarchar2)).Value = sSegundoApellido;
                myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_GENERO", OracleDbType.NVarchar2)).Value = sCodigoGenero;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_nacimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaNacimiento).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_estado_civil", OracleDbType.NVarchar2)).Value = sCodigoEstadoCivil;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_nacionalidad", OracleDbType.NVarchar2)).Value = sCodigoNacionalidad;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_actividad_economica", OracleDbType.NVarchar2)).Value = sCodigoActividadEconomica;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_tabla_ingreso", OracleDbType.NVarchar2)).Value = sCodigoTablaIngresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = sCodigoOficina;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_ciudad", OracleDbType.NVarchar2, 200)).Value = sCodigoCiudad;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_tarjeta", OracleDbType.NVarchar2, 200)).Value = sCodigoEntregaTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_estado_cuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoEntregaEstado;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_1", OracleDbType.NVarchar2, 200)).Value = sCodigoDireccion1;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion_1", OracleDbType.NVarchar2, 200)).Value = sDireccion1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_1", OracleDbType.NVarchar2, 200)).Value = sCodigoTelefono1;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_1", OracleDbType.NVarchar2, 200)).Value = sNumeroTelefono1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_2", OracleDbType.NVarchar2, 200)).Value = sCodigoDireccion2;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion_2", OracleDbType.NVarchar2, 200)).Value = sDireccion2;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_2", OracleDbType.NVarchar2, 200)).Value = sCodigoTelefono2;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_2", OracleDbType.NVarchar2, 200)).Value = sNumeroTelefono2;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = sEmail;
                myCMD.Parameters.Add(new OracleParameter("Pn_total_ingresos", OracleDbType.Decimal)).Value = sTotalIngresos;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //--CONSUMO WEB SERVICES - CREAR CLIENTE PRINCIPAL
                if (crearDatosCaptec)
                {
                    (new clsWSCaptec())._ConsumirWebServices(sUrl, sUsuario, sContraseña, "CreaClientePrincipal", "datos", sDatos, out sRespuesta, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        int iposY = 0;
                        int iposX = 0;

                        iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                        iposY = sRespuesta.IndexOf("</return>");

                        sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                        char[] delimiterChars = { '|' };
                        string[] words = sRespuesta.Split(delimiterChars);

                        if (words.Length != 1)
                        {
                            if (words[1] == "CLIENTE REGISTRADO")
                            {
                                sCodigoCliente = words[0];
                                myTrans.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = words[0];
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                        else
                        {
                            sMensajeErrorWebServices = sRespuesta;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sMensajeError;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //---RECUPERA INFORMACION DEL SOCIO (ESTADO FINANCIERO)
        public DataSet datosSocioSolicitud(string codigoEmpresa, string codigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_SOCIO_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_I", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_E", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_A", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_P", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_ENTREGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--Se genera la solicitud con estado: P = PENDIENTE para continuar con el flujo en VIMACOOP
        public Boolean GuardarSolicitudFlujoVimaCoop(string codigoEmpresa, string numeroSolicitud, string codigoSocio, string fechaSolicitud, string codigoUsuEjecutivo, string cuenNumeroCuenta,
                                        string tipoCobro, string cupoSolicitud, string bin, string tipoPago, string nombrePlastico, string lugarDireccion, string direccion,
                                        string tieneGarante, string estadoTC, string observaciones, string codigoSucursal, string codigoAgencia, string email, string vinculado,
                                        string codigoTerminal, string codigoUsuario, string montoEndeudamiento, string cuotaPagar, string observacionesAclaratoria,
                                        DataSet dsInfoFinanSocio, string codigoCanal, CalificacionEquifax calificacionEquifax, string tipoSolicitud, List<Comentarios5C> list5C,
                                        DatosSocio datosSocio, string estadoSolicitudRevision, int solicitudConExcepcion,

                                        //--Parametros para guardar el lugar de entrega
                                        string sCodigoLugar, string sCallePrincipal, string sNumeroCasa, string sCalleSecundaria, string sReferencia, string sCodigoLugarEntrega,
                                        // datos para seguro de desgravamen
                                        string ipOrigen, string imei, string sistemaoperativo,

                                        out string outNumeroSolicitud, out string sPVError, out string sError)
        {

            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            outNumeroSolicitud = "";
            Decimal sDecimal = 0;

            try
            {
                #region Aplica para Estado P=Pendiente y R=Revision
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_SOLICITUD_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

                OracleParameter paramterNumSoli = myCMD.Parameters.Add("Pn_numero_solicitud", OracleDbType.NVarchar2, 200);
                paramterNumSoli.Direction = ParameterDirection.InputOutput;
                paramterNumSoli.Value = numeroSolicitud;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_solicitud", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaSolicitud).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_ejecutivo", OracleDbType.Decimal)).Value = codigoUsuEjecutivo;
                myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_cobro", OracleDbType.NVarchar2)).Value = tipoCobro;
                myCMD.Parameters.Add(new OracleParameter("Pn_cupo_solicitado", OracleDbType.Decimal)).Value = cupoSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_bin", OracleDbType.Decimal)).Value = bin;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_pago", OracleDbType.NVarchar2)).Value = tipoPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_plastico", OracleDbType.NVarchar2)).Value = nombrePlastico;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_direccion", OracleDbType.NVarchar2)).Value = lugarDireccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion", OracleDbType.NVarchar2)).Value = direccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_garante", OracleDbType.NVarchar2)).Value = tieneGarante;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_tc", OracleDbType.NVarchar2)).Value = estadoTC;
                myCMD.Parameters.Add(new OracleParameter("Pv_obs", OracleDbType.NVarchar2, 500)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2)).Value = email;
                myCMD.Parameters.Add(new OracleParameter("Pv_vinculado", OracleDbType.NVarchar2)).Value = vinculado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_terminal", OracleDbType.NVarchar2)).Value = codigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_solicitud", OracleDbType.NVarchar2)).Value = tipoSolicitud;
                //myCMD.Parameters.Add(new OracleParameter("pn_tiene_excepcion", OracleDbType.NVarchar2)).Value = solicitudConExcepcion;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                outNumeroSolicitud = paramterNumSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumSoli.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_SOLICITUD_TC: " + sError + "\n\n");
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //---Guarda la califacion Equifax
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_GRABA_CALIFICACION_EQUIFAX";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pv_resultado_evaluacion", OracleDbType.NVarchar2)).Value = calificacionEquifax.resultadoEvaluacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_modelo", OracleDbType.NVarchar2)).Value = calificacionEquifax.modelo;
                myCMD.Parameters.Add(new OracleParameter("Pv_segmentacion", OracleDbType.NVarchar2)).Value = calificacionEquifax.segmentacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_ingresos", OracleDbType.NVarchar2)).Value = calificacionEquifax.ingresos;
                myCMD.Parameters.Add(new OracleParameter("Pv_resta_gasto_financiero", OracleDbType.NVarchar2)).Value = calificacionEquifax.restaGastoFinanciero;
                myCMD.Parameters.Add(new OracleParameter("Pv_capacidad_pago", OracleDbType.NVarchar2)).Value = calificacionEquifax.capacidadPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_modelo_tarjeta", OracleDbType.NVarchar2)).Value = calificacionEquifax.modeloTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pv_cupo_sugerido", OracleDbType.NVarchar2)).Value = calificacionEquifax.cupoSugerido;
                myCMD.Parameters.Add(new OracleParameter("Pn_score_deudor", OracleDbType.Decimal)).Value = calificacionEquifax.scoreDeudor;

                OracleParameter paramterErrorCali = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterErrorCali.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorCali.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCali.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    log.Error("SOCIO: " + codigoSocio + " |ERROR: INSERT TC_CALIFICACION_EQUIFAX: " + sError + "\n\n");
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //--Guarda informacion Financiera Socio
                for (int i = 0; i < dsInfoFinanSocio.Tables["infofinancieraTC"].Rows.Count - 1; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;

                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INF_FINANCIERA_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Monto_Endeudamiento", OracleDbType.Decimal)).Value = montoEndeudamiento;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuota_Paga", OracleDbType.Decimal)).Value = cuotaPagar;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodActNegocio", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pv_CodActNegocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tamano_Negocio", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pv_Tamano_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Negocio", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Codigo_Tipo_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Ingresos_Ventas_Contado", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Ingresos_Ventas_Contado"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Recuperacion_Ctas_Cobrar", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Recuperacion_Ctas_Cobrar"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Compras_Costos_ventas", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Compras_Costos_ventas"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Mano_Obra_directa", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Mano_Obra_directa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Gastos_Empresa", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Gastos_Empresa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Deuda_Financiera_Negocio", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pn_Deuda_Financiera_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Nivel", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["infofinancieraTC"].Rows[i]["Pv_Tipo_Nivel"].ToString();

                    OracleParameter paramterErrorInfFinan = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorInfFinan.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterErrorInfFinan.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorInfFinan.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_INFO_FINANCIERA: " + sError + "\n\n");
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dsInfoFinanSocio.Tables["ingresosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INGRESOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["ingresosTC"].Rows[i]["Pv_Cue_Codigo"].ToString().Replace(",", ".");
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dsInfoFinanSocio.Tables["ingresosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dsInfoFinanSocio.Tables["ingresosTC"].Rows[i]["Pn_Valor"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = dsInfoFinanSocio.Tables["ingresosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_INGRESOS_EGRESOS: " + sError + "\n\n");
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dsInfoFinanSocio.Tables["egresosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_EGRESOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.Decimal)).Value = dsInfoFinanSocio.Tables["egresosTC"].Rows[i]["Pv_Cue_Codigo"].ToString().Replace(",", ".");
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dsInfoFinanSocio.Tables["egresosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dsInfoFinanSocio.Tables["egresosTC"].Rows[i]["Pn_Valor"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = dsInfoFinanSocio.Tables["egresosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_INGRESOS_EGRESOS: " + sError + "\n\n");
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dsInfoFinanSocio.Tables["activosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_ACTIVOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["activosTC"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["activosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dsInfoFinanSocio.Tables["activosTC"].Rows[i]["Pn_Valor"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = dsInfoFinanSocio.Tables["activosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_ACTIVOS_PASIVOS: " + sError + "\n\n");
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dsInfoFinanSocio.Tables["pasivosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_PASIVOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["pasivosTC"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2)).Value = dsInfoFinanSocio.Tables["pasivosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dsInfoFinanSocio.Tables["pasivosTC"].Rows[i]["Pn_Valor"].ToString(), out sDecimal) ? sDecimal : 0); ;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = dsInfoFinanSocio.Tables["pasivosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_ACTIVOS_PASIVOS: " + sError + "\n\n");
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //---Guardo el lugar de entrega de la Tarjeta
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_GUARDAR_LUGARENTREGATC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_lugar", OracleDbType.NVarchar2)).Value = sCodigoLugar;
                myCMD.Parameters.Add(new OracleParameter("pv_calle_prin", OracleDbType.NVarchar2)).Value = sCallePrincipal.ToUpper();
                myCMD.Parameters.Add(new OracleParameter("pv_numero_casa", OracleDbType.NVarchar2)).Value = sNumeroCasa.ToUpper();
                myCMD.Parameters.Add(new OracleParameter("pv_calle_sec", OracleDbType.NVarchar2)).Value = sCalleSecundaria.ToUpper();
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia.ToUpper();
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_lugar_direccion", OracleDbType.NVarchar2)).Value = sCodigoLugarEntrega;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;

                OracleParameter paramterError4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError4.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_DIRECCIONES_ENTREGA_TAR: " + sError + "\n\n");
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //-- Guardar seguro de desgravamen
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_GuardarSeguroDegravamen_INS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;
                myCMD.Parameters.Add(new OracleParameter("pv_ip_registro", OracleDbType.NVarchar2)).Value = ipOrigen;
                myCMD.Parameters.Add(new OracleParameter("pv_imei", OracleDbType.NVarchar2)).Value = imei;
                myCMD.Parameters.Add(new OracleParameter("pv_sistema_op", OracleDbType.NVarchar2)).Value = sistemaoperativo;
                myCMD.Parameters.Add(new OracleParameter("pv_dispositivo", OracleDbType.NVarchar2)).Value = codigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;

                OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.Varchar2, 200);
                parameter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    log.Error("SOCIO: " + codigoSocio + " |ERROR INSERT TC_SEGURO_DESGRAVAMEN: " + sError + "\n\n");
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                #endregion

                #region Estado R=Revision cuando el Modelo de TC devuelve respuesta ok. Aqui tambien se guarda la informacion de la Solicitud (COOPCREA.TC_SOLICITUD) para crear el cliente en CAPTEC, esto cuando se Aprueba la TC
                if (estadoSolicitudRevision == "R")
                {
                    //--Guarda la información de las 5C, solo aplica para el proceso Manual
                    for (int i = 0; i < list5C.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INFTEC_5C";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                        myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_5C", OracleDbType.NVarchar2)).Value = list5C[i].codigo;
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = list5C[i].observacion;

                        OracleParameter paramterErrorInfoTec = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorInfoTec.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorInfoTec.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorInfoTec.Value.ToString();
                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    // ***Actualiza la SOLICITUD de P=Pendiente a R=Revision
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_GRABA_ACTA_TECNICA_SOL_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("pv_obs_general", OracleDbType.NVarchar2, 500)).Value = "MODELO TC, SE CONSIDERA VIABLE UNA TARJETA DE $" + cupoSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pn_cupo_aprobado", OracleDbType.Decimal)).Value = cupoSolicitud;

                    OracleParameter paramterError1 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 5000);
                    paramterError1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    // ***GUARDA LA INFOMACION DE LA SOLICITUD. ESTO ES NECESARIO PARA CREAR EL CLIENTE EN CAPTEC.
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_SOLICITUD";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = "GRABAR";
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = datosSocio.sTipoIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2)).Value = datosSocio.sCedula;
                    myCMD.Parameters.Add(new OracleParameter("Pv_primer_nombre", OracleDbType.NVarchar2)).Value = datosSocio.sPrimerNombre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segundo_nombre", OracleDbType.NVarchar2)).Value = datosSocio.sSegundoNombre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_primer_apellido", OracleDbType.NVarchar2)).Value = datosSocio.sApellidoPaterno;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segundo_apellido", OracleDbType.NVarchar2)).Value = datosSocio.sApellidoMaterno;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_GENERO", OracleDbType.NVarchar2)).Value = datosSocio.sSexo;
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_nacimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(datosSocio.sFechaNacimiento).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_estado_civil", OracleDbType.NVarchar2)).Value = datosSocio.sEstadoCivil;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_nacionalidad", OracleDbType.NVarchar2)).Value = datosSocio.sCodNacionalidadCaptec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_actividad_economica", OracleDbType.NVarchar2)).Value = datosSocio.sCodActividadEcoCaptec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_tabla_ingreso", OracleDbType.NVarchar2)).Value = datosSocio.sTipoIngreso;
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_ciudad", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodCiudaCaptec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_tarjeta", OracleDbType.NVarchar2, 200)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_estado_cuenta", OracleDbType.NVarchar2, 200)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodDireccion1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sDireccion1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodTelefono1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sTelefono1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodDireccion2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sDireccion2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodTelefono2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sTelefono2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = datosSocio.sEmail;
                    myCMD.Parameters.Add(new OracleParameter("Pn_total_ingresos", OracleDbType.Decimal)).Value = datosSocio.totalIngresos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;

                    OracleParameter paramterError2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterError2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError2.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                #endregion

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--Actualiza la Solicitud a Revision (Cuando el Modelo TC devuelve OK)
        public Boolean ActualizaSolicitudRevision(string codigoEmpresa, string numeroSolicitud, string codigoSocio, string cuenNumeroCuenta, string cupoSolicitud,
                                string estadoTC, string observaciones, string codigoSucursal, string codigoUsuario, List<Comentarios5C> list5C, DatosSocio datosSocio,
                                out string sPVError, out string sError)
        {

            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            Decimal sDecimal = 0;

            try
            {

                #region Estado R=Revision cuando el Modelo de TC devuelve respuesta ok. Aqui tambien se guarda la informacion de la Solicitud (COOPCREA.TC_SOLICITUD) para crear el cliente en CAPTEC, esto cuando se Aprueba la TC
                if (estadoTC == "R")
                {
                    for (int i = 0; i < list5C.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INFTEC_5C";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                        myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_5C", OracleDbType.NVarchar2)).Value = list5C[i].codigo;
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = list5C[i].observacion;

                        OracleParameter paramterErrorInfoTec = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorInfoTec.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorInfoTec.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorInfoTec.Value.ToString();
                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    // ***Actualiza la SOLICITUD de P=Pendiente a R=Revision
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_GRABA_ACTA_TECNICA_SOL_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("pv_obs_general", OracleDbType.NVarchar2, 500)).Value = observaciones;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pn_cupo_aprobado", OracleDbType.Decimal)).Value = cupoSolicitud;

                    OracleParameter paramterError1 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 5000);
                    paramterError1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    // ***GUARDA LA SOLICITUD
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_SOLICITUD";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = "GRABAR";
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = datosSocio.sTipoIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2)).Value = datosSocio.sCedula;
                    myCMD.Parameters.Add(new OracleParameter("Pv_primer_nombre", OracleDbType.NVarchar2)).Value = datosSocio.sPrimerNombre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segundo_nombre", OracleDbType.NVarchar2)).Value = datosSocio.sSegundoNombre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_primer_apellido", OracleDbType.NVarchar2)).Value = datosSocio.sApellidoPaterno;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segundo_apellido", OracleDbType.NVarchar2)).Value = datosSocio.sApellidoMaterno;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_GENERO", OracleDbType.NVarchar2)).Value = datosSocio.sSexo;
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_nacimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(datosSocio.sFechaNacimiento).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_estado_civil", OracleDbType.NVarchar2)).Value = datosSocio.sEstadoCivil;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_nacionalidad", OracleDbType.NVarchar2)).Value = datosSocio.sCodNacionalidadCaptec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_actividad_economica", OracleDbType.NVarchar2)).Value = datosSocio.sCodActividadEcoCaptec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_tabla_ingreso", OracleDbType.NVarchar2)).Value = datosSocio.sTipoIngreso;
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_ciudad", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodCiudaCaptec;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_tarjeta", OracleDbType.NVarchar2, 200)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_estado_cuenta", OracleDbType.NVarchar2, 200)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodDireccion1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sDireccion1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodTelefono1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_1", OracleDbType.NVarchar2, 200)).Value = datosSocio.sTelefono1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodDireccion2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sDireccion2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sCodTelefono2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_2", OracleDbType.NVarchar2, 200)).Value = datosSocio.sTelefono2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = datosSocio.sEmail;
                    myCMD.Parameters.Add(new OracleParameter("Pn_total_ingresos", OracleDbType.Decimal)).Value = datosSocio.totalIngresos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;

                    OracleParameter paramterError2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterError2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError2.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                #endregion

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ****GUARDA TRAMA DE ENTRADA
        public Boolean GuardaTramaEntrada(string sCodigoEmpresa, string sCodigoUsuario, string sNombreMaquina, string sIndentificacion, string sMetodoCadena, string sCadena,
                                          out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_TRAMAS_CAPTEC_ENTRADA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_Metodo_Cadena", OracleDbType.NVarchar2)).Value = sMetodoCadena;
                myCMD.Parameters.Add(new OracleParameter("Pv_cadena", OracleDbType.NVarchar2)).Value = sCadena;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ****GUARDA TRAMA DE SALIDA
        public Boolean GuardaTramaSalida(string sCodigoEmpresa, string sCodigoUsuario, string sNombreMaquina, string sIndentificacion, string sMetodoCadena, string sCadena,
                                         string sMensajeError, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_TRAMAS_CAPTEC_SALIDA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_Metodo_Cadena", OracleDbType.NVarchar2)).Value = sMetodoCadena;
                myCMD.Parameters.Add(new OracleParameter("Pv_cadena", OracleDbType.NVarchar2)).Value = sCadena;
                myCMD.Parameters.Add(new OracleParameter("Pv_MensajeError", OracleDbType.NVarchar2)).Value = sMensajeError;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ***PROCEDIMIENTO PARA CREAR LA TARJETA DE CRÉDITO
        public Boolean CrearTarjeta(string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoSocio, string sCodigoCliente,
                            string sCodigoOficina, string sCodigoVendedor, string sNombrePlastico, string sBin, string sCodigoAfinidad, string sCupo,
                            string sCodigoModoDebito, string sInNumeroTarjeta, string sNumeroCuenta, string sNombreMaquina, string sFormaPago,

                            //--DATOS WEB SERVICES
                            string sUrl, string sUsuario, string sContraseña, string sDatos, out string sNumeroTarjeta, out string sMensaje, out string sMensajeErrorWebServices,
                            out string sSecuenciaCoop, out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";
            sSecuenciaCoop = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensaje = "";
            sMensajeErrorWebServices = "";
            sNumeroTarjeta = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GENERA_PLASTICO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cliente", OracleDbType.Decimal)).Value = sCodigoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = sCodigoOficina;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_vendedor", OracleDbType.NVarchar2)).Value = sCodigoVendedor;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_plastico", OracleDbType.NVarchar2)).Value = sNombrePlastico;
                myCMD.Parameters.Add(new OracleParameter("Pn_bin", OracleDbType.Decimal)).Value = sBin;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_afinidad", OracleDbType.NVarchar2)).Value = sCodigoAfinidad;
                myCMD.Parameters.Add(new OracleParameter("Pn_cupo", OracleDbType.Decimal)).Value = sCupo;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_modo_debito", OracleDbType.NVarchar2)).Value = sCodigoModoDebito;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sInNumeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterSec = myCMD.Parameters.Add("Pn_Sec_creacion_TarjCoop", OracleDbType.Decimal);
                paramterSec.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pv_FormaPago", OracleDbType.NVarchar2)).Value = sFormaPago;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sSecuenciaCoop = paramterSec.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterSec.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //--CONSUMO WEB SERVICES
                (new clsWSCaptec())._ConsumirWebServices(sUrl, sUsuario, sContraseña, "GeneraTarjetaPrincipal", "datos", sDatos, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { ' ' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    if (words[0] == "GENERACION")
                    {
                        sNumeroTarjeta = words[5];
                        sMensaje = sRespuesta;

                        myTrans.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuesta;
                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        // ***SE ACTUALIZAR EL ID_NUMERO_TARJETA - LUEGO DE CONSUMIR EL WS CREAR TARJETA PRINCIPAL
        public Boolean ActualizaTarjeta(string sCodigoEmpresa, string sSecCreacionTarjetaCoop, string sNumeroTarjeta, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_ACTUALIZA_NUMTARJETA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Sec_creacion_TarjCoop", OracleDbType.Decimal)).Value = sSecCreacionTarjetaCoop;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ****GUARDA LUGAR DE ENTREGA TC
        public Boolean GuardaLugarEntregaTC(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoLugar, string sCallePrincipal, string sNumeroCasa,
                                            string sCalleSecundaria, string sReferencia, string sCodigoLugarEntrega, string numeroSolicitud, out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_GUARDAR_LUGARENTREGATC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_lugar", OracleDbType.NVarchar2)).Value = sCodigoLugar;
                myCMD.Parameters.Add(new OracleParameter("pv_calle_prin", OracleDbType.NVarchar2)).Value = sCallePrincipal;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_casa", OracleDbType.NVarchar2)).Value = sNumeroCasa;
                myCMD.Parameters.Add(new OracleParameter("pv_calle_sec", OracleDbType.NVarchar2)).Value = sCalleSecundaria;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_lugar_direccion", OracleDbType.NVarchar2)).Value = sCodigoLugarEntrega;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ****ACTUALIZA CODIGO_CLIENTE EN: TC_SOLICITUD
        public Boolean ActualizarCodigoCliente(int codigoCliente, string sCodigoEmpresa, string sCodigoUsuario, string sCedula, out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB_TC.P_UPDATE_CODIGO_CLIENTE_CAPTEC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_cliente", OracleDbType.Decimal)).Value = codigoCliente;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2)).Value = sCedula;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        // ****CONSULTA EL CODIGO DEL CLIENTE, EN CASO DE ERROR AL GENERAR EL NOMBRE DEL PLASTICO
        public DataSet ConsultaCodigoClienteCaptec(string sCodSocio, string sCodEmpresa, string sCedula, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_CODIGO_CLIENTE_CAPTEC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA", OracleDbType.NVarchar2)).Value = sCedula;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****CONSULTA LAS AGENCIAS
        public DataSet ConsultaAgengencias(string sCodEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_AGENCIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ConsultaAgengenciasCiudad(string sCodEmpresa, string sCodigoCiudad, string sCodigoProvincia, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_AGENCIAS_CIUDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CIUDAD", OracleDbType.Decimal)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PROVINCIA", OracleDbType.Decimal)).Value = sCodigoProvincia;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ConsultaCiudadesAgencias(out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            //myCMD.CommandText = @"select tc.id_codigo_consulta, tc.codigo_socio, tc.numero_id_consultada
            //                   from coopcrea.eq360_tramas_consultas tc
            //                    where id_codigo_consulta not in  (select id_codigo_consulta from coopcrea.eq360_det_deu_act_rep_infocom where numero_id_consultada = tc.numero_id_consultada)
            //                    and tc.estado = 1
            //                    order by id_codigo_consulta";

            myCMD.CommandText = @"SELECT c.codigo_ciudad   codigo, CODIGO_PROVINCIA, descripcion ciudad FROM coopcrea.sifv_ciudades c WHERE
                                  c.codigo_pais = 1 AND c.codigo_ciudad IN ( SELECT codigo_ciudad FROM coopcrea.sifv_sucursales
                                  WHERE codigo_pais = c.codigo_pais AND codigo_provincia = c.codigo_provincia AND 
                                  codigo_ciudad = c.codigo_ciudad ) ORDER BY c.descripcion";

            myCMD.CommandType = CommandType.Text;

            //myCMD.Parameters.Add("CEDULA", sCedula);
            //myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);

            return DevolverDataSet(myCMD, out sError);
        }

        // ****OBTIENE NOMBRE DEL CANAL
        public DataSet ConsultaNombreCanal(string codigoCanal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_OBTENER_NOMBRE_CANAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CANAL", OracleDbType.Decimal)).Value = codigoCanal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****OBTIENE DATOS DE LA TC ACTIVA
        public DataSet ConsultaDatosTCActiva(string codigoEmpresa, string idTarjeta, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_DATOS_TARJETA_ACTIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_ID_NUMERO_TARJETA", OracleDbType.NVarchar2)).Value = idTarjeta;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****OBTIENE DATOS DEL SOCIO CONSULTADO A EQUIFAX
        public DataSet ConsultaDatosSocioEquifax(string cedula, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_VALIDA_CONSULTA_EQUIFAX", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA", OracleDbType.NVarchar2)).Value = cedula;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ***OBTIENE CONTRATO DE TC
        public string GenerarContratoTC(string codigoLugar, string tipoDireccion, long codigoSocio, out string sPVError, out string sError)
        {
            string contrato = string.Empty;

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_CONTRATO_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_LUGAR", OracleDbType.NVarchar2)).Value = codigoLugar;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DIRECCION", OracleDbType.NVarchar2)).Value = tipoDireccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0 && dt.Tables[0].Rows.Count > 0)
            {
                contrato = dt.Tables[0].Rows[0]["contrato"].ToString();
            }

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
            return contrato;
        }

        // ***RECUPERA INFORMACION DEL SOCIO
        public DataSet ConsultaInformacionSocio(string sCodigoSocio, string sCodigoEmpresa, out string sMensajeria, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_RECUPERA_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_BUSCA_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CERT_VOTACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_VINCULADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CELULAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CARGAS_FAM", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_PRIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_SECU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RED_RELACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_BANCARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_PERSONALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_COMERCIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DAT_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIR_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOCIOS_VINCULA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOC_BENEFICIARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RELACION_EXT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sMensajeria = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        // ***SE OBTIENE INFORMACION FINANCIERA DEL SOCIO
        public DataSet ConsultaInfoFinancieraSocio(string sCodigoEmpresa, string sCodSocio, out string sTotActivos, out string sTotPasivos,
                               out string sTotPatriminio, out string sTotIngreso, out string sTotEgresos, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_INFORMACION_FINAN_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_activos", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_pasivos", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_patrimonio", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_ingresos", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_egresos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOCIOS_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_PASIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFO_FINAN_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter6 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter6.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sError = paramter6.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter6.Value.ToString();

            sTotActivos = Convert.ToString(paramter1.Value);
            sTotPasivos = Convert.ToString(paramter2.Value);
            sTotPatriminio = Convert.ToString(paramter3.Value);
            sTotIngreso = Convert.ToString(paramter4.Value);
            sTotEgresos = Convert.ToString(paramter5.Value);
            return dt;
        }

        // ****OBTIENE DATOS DE LA SOLICITUD
        public DataSet ConsultaDatosSolicitudTC(string codigoSocio, string codigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_DATOS_SOLICITUD_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****CONSULTA LOS REQUISITOS QUE EL SOCIO DEBE CUMPLIR PARA SOLICITAR UNA TARJETA DE CRÉDITO
        // ****AGREGADO: 03/08/2022
        public DataSet ConsultaValidacionesPresolicitudTC(string sCodSocio, string sCodEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_REQUISITOS_SOLICITUD_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        // ****CONSULTA SI EL SOCIO TIENE UNA SOLICITUD TC
        // ****AGREGADO: 18/08/2022
        public DataSet ValidaSolicitudSocio(string sCodSocio, string sCodEmpresa, out int flag, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_VALIDA_SOLICITUD_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramterError = myCMD.Parameters.Add("PN_TIENE_SOLICITUD", OracleDbType.Decimal);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            flag = int.Parse(paramterError.Value.ToString()) == 0 ? 0 : int.Parse(paramterError.Value.ToString());

            return dt;
        }

        //--Consulta datos SOLICITUD NEGADA
        public DataSet DatosSolicitudNegada(string sCodigoSocio, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_DATOS_SOLICITUD_NEGADA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        // ***** Para guardar la informacion consultada a Equifax
        public Boolean GuardarTramasConsultaEquifax360(string sIdCodigoConsulta, string sNumeroIDConsultada, string sTipoIDConsultada, string sEsSocio, string sCodigoSocio,
                                                 string sCodigoEmpresa, int sCodigoAgencia, int sCodigoSucursal, string sCodigoUsuario, string sNombreMaquina,
                                                 int codigoCanal, string xmlrequest, string xmlresponse, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";

            try
            {
                //Graba tranas de consulta EQUIFAX 360
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_TRAMAS_CONSULTAS_EQ360";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIDConsultada;
                myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;
                myCMD.Parameters.Add(new OracleParameter("pv_xmlrequest", OracleDbType.Clob)).Value = xmlrequest;
                myCMD.Parameters.Add(new OracleParameter("pv_xmlresponse", OracleDbType.Clob)).Value = xmlresponse;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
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
                r = false;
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

        //Obtiene la trama consultada para guardar en las tablas de EQUIFAX 360
        public DataSet ObtenerTramaEq360Socio(string sCodigoSocio, string sCedula, out string sError, string estado = "0")
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select *
                                from coopcrea.eq360_tramas_consultas
                                where numero_id_consultada = :CEDULA
                                and codigo_socio = :CODIGO_SOCIO
                                and estado = :ESTADO";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("CEDULA", sCedula);
            myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);
            myCMD.Parameters.Add("ESTADO", estado);

            return DevolverDataSet(myCMD, out sError);
        }

        //Verifica si el socio tiene una consulta a EQUIFAX
        public DataSet VerificaTramaEq360Socio(string sCodigoSocio, string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select count(*) as existe 
                                from eq360_tramas_consultas 
                                where numero_id_consultada=:CEDULA 
                                and codigo_socio=:CODIGO_SOCIO";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("CEDULA", sCedula);
            myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);

            return DevolverDataSet(myCMD, out sError);
        }

        //---Reprocesa Procedure(s) Especifico(s) para almacenar una o varias tablas. Las trama se extrae de (coopcrea.eq360_tramas_consultas)
        public Boolean GuardarReprocesaTramaEq360(string sIdCodigoConsulta, string sNumeroIDConsultada, DataSet ds, out string sPVError, out string sError)
        {
            int aux = 1;


            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            Decimal sDecimal = 0;

            try
            {

                //--Agregado el 28/03/2023
                if (ds.Tables["DetalleDeudaActualReportadaSICOM360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DET_DEUDA_ACT_REP_SICOM360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Institución"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_de_corte", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["fecha de corte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_riesgo", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["tipo riesgo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_credito", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["tipo crédito"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo_monto_original", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["cupo / monto original"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_apertura", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["fecha de apertura"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_vencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["fecha de vencimiento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_calif_propia", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["calif. propia"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["total vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["ndi"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["total vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_dem_jud", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["dem. jud."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cart_cast", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["cart. cast"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo_deuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["saldo deuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuota_mensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["cuota mensual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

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
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception Guardar Tabla(s): " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //Extrae información para reprocesar Tramas de Equifax 360
        public DataSet DataReprocesaTramaEq360Socio(out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select tc.id_codigo_consulta, tc.codigo_socio, tc.numero_id_consultada
                                from coopcrea.eq360_tramas_consultas tc
                                where id_codigo_consulta not in  (select id_codigo_consulta from coopcrea.eq360_det_deu_act_rep_infocom where numero_id_consultada = tc.numero_id_consultada)
                                and tc.estado = 1
                                order by id_codigo_consulta";

            myCMD.CommandType = CommandType.Text;

            //myCMD.Parameters.Add("CEDULA", sCedula);
            //myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);

            return DevolverDataSet(myCMD, out sError);
        }

        //----Contabiliza las tramas guardadas en el Reproceso
        public int CountReprocesaTramaEq360Socio()
        {
            int cont = 0;
            string sError = "";
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select distinct(count(numero_id_consultada)) procesadas from coopcrea.eq360_det_deu_act_rep_infocom";

            myCMD.CommandType = CommandType.Text;
            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0)
                cont = int.Parse(ds.Tables[0].Rows[0]["PROCESADAS"].ToString());

            return cont;
        }

        //Verifica si ya tiene un registro en: COOPCREA.TC_TARJETAS_ACTIVAS
        public Boolean VerificaTCSocios(string codigoSocio, string codigoEmpresa, out string sMensajeInfo, out string sEtiqueta, out string sErrorLog)
        {
            DataSet ds;
            Boolean tieneTarjeta;
            sErrorLog = "";

            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                        *
                                    FROM
                                        coopcrea.tc_tarjetas_activas
                                    WHERE
                                            codigo_socio = :CODIGO_SOCIO
                                        AND codigo_empresa = :CODIGO_EMPRESA
                                        AND secuencia_tarjeta_coop = (
                                            SELECT
                                                MAX(secuencia_tarjeta_coop)
                                            FROM
                                                coopcrea.tc_tarjetas_activas
                                            WHERE
                                                codigo_socio = to_number(TRIM(:CODIGO_SOCIO))
                                        )
                                        AND estado_tarjeta NOT IN ( 1, 2, 3 )--Se omite(CANCELADA POR CLIENTE, CANCELADA POR EMISOR, CLIENTE NO DESEA LA TARJETA)";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("CODIGO_SOCIO", codigoSocio);
            myCMD.Parameters.Add("CODIGO_EMPRESA", codigoEmpresa);

            ds = DevolverDataSet(myCMD, out string sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    sEtiqueta = "DATA: TC_ACTIVA_SOCIOS";
                    sMensajeInfo = "OK";
                    tieneTarjeta = true;
                }
                else
                {
                    sEtiqueta = "NO DATA : TC_ACTIVA_SOCIOS";
                    sMensajeInfo = "EMPTY";
                    tieneTarjeta = false;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TC_ACTIVA_SOCIOS";
                sMensajeInfo = "Error al obtener los datos de la TC Activa";
                sErrorLog = sError;
                tieneTarjeta = false;
            }

            return tieneTarjeta;
        }

        public List<RequisitosModeloTC> ObtenerRequisitosModeloTC(int codigoProducto, int codigoEmpresa, int paso, out clsRespuestasJSON respJSON, out string errorLog)
        {
            List<RequisitosModeloTC> requisitos = null;
            errorLog = "";
            respJSON = new clsRespuestasJSON();

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_REQUISITOS_MODELO_TC;

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("FHASTA", FechaHasta.fhasta);
                myCMD.Parameters.Add("CODIGO_PRODUCTO", codigoProducto);
                myCMD.Parameters.Add("CODIGO_EMPRESA", codigoEmpresa);
                myCMD.Parameters.Add("PASO", paso);

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        requisitos = new List<RequisitosModeloTC>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            RequisitosModeloTC req = new RequisitosModeloTC();

                            req.orden = int.Parse(ds.Tables[0].Rows[i]["ORDEN"].ToString());
                            req.codigo = int.Parse(ds.Tables[0].Rows[i]["CODIGO_REQUISITO"].ToString());
                            req.nombre = ds.Tables[0].Rows[i]["NOMBRE_REQUISITO"].ToString();

                            requisitos.Add(req);
                        }

                        respJSON.CodigoError = "0";
                        respJSON.TipoError = "OK";
                        respJSON.DescripcionError = "";
                    }
                    else
                    {
                        respJSON.CodigoError = "1";
                        respJSON.TipoError = "EMPTY";
                        respJSON.DescripcionError = "No se encontraron requisitos para el producto";
                        errorLog = "EMPTY DATA";
                    }
                }
                else
                {
                    respJSON.CodigoError = "2";
                    respJSON.TipoError = "ERROR";
                    respJSON.DescripcionError = "sError: Ha ocurrido un error al obtener los requisitos";
                    errorLog = sError;
                }

                return requisitos;
            }
            catch (Exception ex)
            {
                respJSON.CodigoError = "3";
                respJSON.TipoError = "EXCEPTION";
                respJSON.DescripcionError = "Exception: Ha ocurrido un error al obtener los requisitos";
                errorLog = ex.ToString();

                return requisitos;
            }
        }

        public DataSet ObtenerCondicionesRequisitoModeloTC(int codigoRequisito, int codigoProducto, out string sError)
        {
            DataSet ds = null;
            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_CONDICIONES_REQUISITOS;

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CODIGO_REQUISITO", codigoRequisito);
                myCMD.Parameters.Add("FHASTA", FechaHasta.fhasta);
                myCMD.Parameters.Add("CODIGO_PRODUCTO", codigoProducto);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        public InfoSocioModeloTC ObtenerDatosSocioModeloTC(int codigoEmpresa, string codigoSocio, out clsRespuestasJSON respJSON, out string sErrorLog)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            InfoSocioModeloTC infoSocio = null;
            string sPVError;
            respJSON = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "Todo es correcto", TipoError = "OK" };
            sErrorLog = "";

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_DATOS_SOCIOS_MODELO_TC", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;

                myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                myCMD.Parameters.Add("C_SOCIO_VINCULADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                myCMD.Parameters.Add("C_SOCIO_SENTENCIADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    DatosSocioModeloTC socio = new DatosSocioModeloTC();
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        socio.anios = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["ANIOS"].ToString()) ? 0 : int.Parse(ds.Tables[0].Rows[0]["ANIOS"].ToString());
                        socio.mes = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["MESES"].ToString()) ? 0 : int.Parse(ds.Tables[0].Rows[0]["MESES"].ToString());
                        socio.dias = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["DIAS"].ToString()) ? 0 : int.Parse(ds.Tables[0].Rows[0]["DIAS"].ToString());
                        socio.codigoPais = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["COD_PAIS_NAC"].ToString()) ? 0 : int.Parse(ds.Tables[0].Rows[0]["COD_PAIS_NAC"].ToString());
                        socio.nombrePais = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["NOM_PAIS_NAC"].ToString()) ? "ND" : ds.Tables[0].Rows[0]["NOM_PAIS_NAC"].ToString();
                        socio.cedula = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["CEDULA"].ToString()) ? "ND" : ds.Tables[0].Rows[0]["CEDULA"].ToString();
                        socio.tipoIdentificacion = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString()) ? "" : ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                        socio.esEmpleadoCrea = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["ES_EMPLEADO_CREA"].ToString()) ? "ND" : ds.Tables[0].Rows[0]["ES_EMPLEADO_CREA"].ToString();
                        socio.esGarante = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["ES_GARANTE"].ToString()) ? "ND" : ds.Tables[0].Rows[0]["ES_GARANTE"].ToString();
                        socio.tipoPersona = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["TIPO_PERSONA"].ToString()) ? "ND" : ds.Tables[0].Rows[0]["TIPO_PERSONA"].ToString();
                        socio.flujoCaja = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["FLUJO_CAJA"].ToString()) ? 0 : decimal.TryParse(ds.Tables[0].Rows[0]["FLUJO_CAJA"].ToString(), out decimal outDecimal) ? outDecimal : 0;
                        socio.patrimonio = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["PATRIMONIO"].ToString()) ? 0 : decimal.TryParse(ds.Tables[0].Rows[0]["PATRIMONIO"].ToString(), out outDecimal) ? outDecimal : 0;
                        socio.saldoCtaCertificados = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["SALDO_CTA_CERTIFICADO"].ToString()) ? 0 : decimal.TryParse(ds.Tables[0].Rows[0]["SALDO_CTA_CERTIFICADO"].ToString(), out outDecimal) ? outDecimal : 0;
                        socio.scoreEquifax = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["SCORE_EQUIFAX"].ToString()) ? 0 : int.TryParse(ds.Tables[0].Rows[0]["SCORE_EQUIFAX"].ToString(), out int outInt) ? outInt : 0;
                    }

                    SocioVinculadoModeloTC vinculado = new SocioVinculadoModeloTC();
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        vinculado.vinculado = ds.Tables[1].Rows[0]["VINCULADO"].ToString();
                        vinculado.conyugueVinculado = ds.Tables[1].Rows[0]["CONYUGUE_VINCULADO"].ToString();
                        vinculado.errorVinculado = ds.Tables[1].Rows[0]["ERROR_VINCULADO"].ToString();
                    }

                    SocioSentenciadoModeloTC sentenciado = new SocioSentenciadoModeloTC();
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        sentenciado.sentenciado = ds.Tables[2].Rows[0]["SOCIO_SENTENCIADO"].ToString();
                        sentenciado.errorSentenciado = ds.Tables[2].Rows[0]["ERROR_SENTENCIADO"].ToString();
                    }

                    infoSocio = new InfoSocioModeloTC()
                    {
                        datosGenerales = socio,
                        socioVinculado = vinculado,
                        socioSentenciado = sentenciado
                    };
                }
                else
                {
                    if (sPVError.Length > 0)
                    {
                        respJSON.CodigoError = "2";
                        respJSON.DescripcionError = "sPVError, Modelo: Ha ocurrido un error al obtener los datos del Socio";
                        sErrorLog = sPVError;
                    }

                    if (sError.Length > 0)
                    {
                        respJSON.CodigoError = "2";
                        respJSON.DescripcionError = "sError, Modelo: Ha ocurrido un error al obtener los datos del Socio";
                        sErrorLog = sError;
                    }
                }

                return infoSocio;
            }
            catch (Exception ex)
            {
                log.Error("|SOCIO: " + codigoSocio + " |DESCRIPCION: Error al consultar los datos del socio para el analisis del Modelo de TC" + " |ERROR: " + ex.ToString() + "\n\n");
                respJSON.CodigoError = "3";
                respJSON.DescripcionError = "Exception Modelo: Ha ocurrido un error al obtener los datos del Socio";
                sErrorLog = ex.ToString();
                return infoSocio;
            }
        }

        #region Consultas Equifax 360
        public DataSet ObtenerScoreSocio(string sCodigoSocio, string sCedula, out string sError)
        {
            DataSet ds = null;
            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_SCORE;

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);
                myCMD.Parameters.Add("CEDULA", sCedula);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        public DataSet VerificaCarteraCastigada(string sCodigoSocio, string sCedula, out string sError)
        {
            DataSet ds = null;
            try
            {
                OracleCommand myCMD = new OracleCommand()
                {
                    Connection = cn,
                    CommandText = QUERYS.SQL_CARTERA_CASTIGADA_EQ360,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                //myCMD.Parameters.Add("CODIGO_SOCIO", OracleDbType.Decimal, sCodigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, sCedula, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }
        #endregion

        public string VerificaPolizasDispSocio(long codigoSocio, out string sErrorLog)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            string tienePoliza = "";
            sErrorLog = "";
            string sPVError;
            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VERIFICA_POLIZAS_DISP_SOCIO", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterDispPoliza = myCMD.Parameters.Add("pv_dispone_polizas", OracleDbType.NVarchar2, 5000);
                paramterDispPoliza.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sError.Length == 0 && sPVError.Length == 0)
                {
                    tienePoliza = paramterDispPoliza.Value.ToString();
                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());

                }
                else
                {
                    if (sPVError.Length > 0)
                        sErrorLog = sPVError;

                    if (sError.Length > 0)
                        sErrorLog = sError;
                }

                return tienePoliza;
            }
            catch (Exception ex)
            {
                sErrorLog = ex.ToString();
                return tienePoliza;
            }
        }

        public FondosCesantia VerificaFondosCesantia(long codigoSocio, int codigoProducto)
        {
            FondosCesantia fondosCesantia = new FondosCesantia();
            string sPVError;
            decimal decimalOut = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VALIDA_PROD_CAPTA", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;

                OracleParameter paramterTieneCesantia = myCMD.Parameters.Add("pv_tiene_producto", OracleDbType.NVarchar2, 5000);
                paramterTieneCesantia.Direction = ParameterDirection.Output;

                OracleParameter paramterSaldo = myCMD.Parameters.Add("pn_saldocuenta", OracleDbType.Decimal);
                paramterSaldo.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    fondosCesantia.tieneCesantia = paramterTieneCesantia.Value.ToString();
                    fondosCesantia.saldo = Decimal.TryParse(paramterSaldo.Value.ToString().Replace(".", ","), out decimalOut) ? decimalOut : 0;
                    fondosCesantia.errorCesantia = "";
                }
                else
                {
                    fondosCesantia.errorCesantia = sPVError;
                }

                return fondosCesantia;
            }
            catch (Exception ex)
            {
                fondosCesantia.errorCesantia = ex.ToString();
                return fondosCesantia;
            }
        }

        public GarantiasSocio VerificaMoraCreditos(long codigoSocio, int codigoEmpresa)
        {
            GarantiasSocio garantiasVencidas = new GarantiasSocio();

            try
            {
                OracleCommand myCMD = new OracleCommand("COOPCREA.P_MENSAJES_SOCIOS_CREDITOS", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);
                //log.Info("MENSAJE GARANTIAS VENCIDAS...:" + paramter.Value.ToString());
                if (sError.Length == 0)
                {
                    garantiasVencidas.garantiasVencidas = paramter.Value.ToString();
                    garantiasVencidas.errorGarantias = "";
                }
                else
                {
                    garantiasVencidas.errorGarantias = sError;
                }

                return garantiasVencidas;
            }
            catch (Exception ex)
            {
                garantiasVencidas.errorGarantias = ex.ToString();
                return garantiasVencidas;
            }
        }

        //---Verifica los creditos del Socio (Tradicional y Smart)
        public clsModeloTC<CreditosVigentesSocio> VerificaCreditosSocio(long codigoSocio, int codigoEmpresa)
        {
            clsModeloTC<CreditosVigentesSocio> respuesta = new clsModeloTC<CreditosVigentesSocio> { error = "", entity = null };
            string sPVError;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VALIDA_CREDITO_TRADICIONAL_SMART", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterSaldo = myCMD.Parameters.Add("c_datos_creditos", OracleDbType.RefCursor);
                paramterSaldo.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        CreditosVigentesSocio credVigentes = new CreditosVigentesSocio();
                        credVigentes.tieneCreditoTradicional = ds.Tables[0].Rows[0]["TIENE_CRED_TRAD"].ToString();
                        credVigentes.tieneCreditoSmart = ds.Tables[0].Rows[0]["TIENE_CRED_SMART"].ToString();
                        credVigentes.cantCreditosTradicional = int.Parse(ds.Tables[0].Rows[0]["CANT_CREDITOS_TRAD"].ToString());
                        credVigentes.cuotasPagadasCredTradicional = int.Parse(ds.Tables[0].Rows[0]["CUOTAS_PAG_TRAD"].ToString());
                        credVigentes.numCuotasCredTradicional = int.Parse(ds.Tables[0].Rows[0]["NUM_CUOTAS_TRAD"].ToString());
                        credVigentes.cantCreditosSmart = int.Parse(ds.Tables[0].Rows[0]["CANT_CREDITOS_SMART"].ToString());
                        credVigentes.cuotasPagadasCredSmart = int.Parse(ds.Tables[0].Rows[0]["CUOTAS_PAG_SMART"].ToString());
                        credVigentes.numCuotasCredSmart = int.Parse(ds.Tables[0].Rows[0]["NUM_CUOTAS_SMART"].ToString());
                        respuesta.entity = credVigentes;
                    }
                    else
                    {
                        respuesta.error = "No se encontraron resultados";
                    }
                }
                else if (sError.Length > 0)
                {
                    respuesta.error = sError;
                }
                else if (sPVError.Length > 0)
                {
                    respuesta.error = sPVError;
                }

                return respuesta;
            }
            catch (Exception ex)
            {
                respuesta.error = ex.ToString();
                return respuesta;
            }
        }

        public long VerificaSocidadConyugal(long codigoSocio, out string sError)
        {
            long codigoSocioConyugue = 0;
            string sPVError;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VERIFICA_SOCIEDAD_CONYUGAL", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterCodSocioConyugue = myCMD.Parameters.Add("pn_codigo_socio_conyugue", OracleDbType.Decimal);
                paramterCodSocioConyugue.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError2);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError2.Length == 0)
                {
                    codigoSocioConyugue = long.Parse(paramterCodSocioConyugue.Value.ToString());
                }
                else if (sPVError.Length != 0)
                {
                    sError = sPVError;
                }
                else if (sError2.Length != 0)
                {
                    sError = sError2;
                }
                return codigoSocioConyugue;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return codigoSocioConyugue;
            }
        }

        public clsModeloTC<HistorialCrediticioSocio> VerificaMoraCreditoSmart(int codigoEmpresa, long codigoSocio, out DataSet dsCredSmart)
        {
            clsModeloTC<HistorialCrediticioSocio> respuesta = new clsModeloTC<HistorialCrediticioSocio> { error = "", entity = null };
            string sPVError;
            dsCredSmart = new DataSet();

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VERIFICA_MORA_CREDITOS_SMART", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterHistorial = myCMD.Parameters.Add("pv_historial", OracleDbType.NVarchar2, 20);
                paramterHistorial.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add("c_creditos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    dsCredSmart = ds;
                    HistorialCrediticioSocio historico = new HistorialCrediticioSocio
                    {
                        diasMora = 0,
                        diasMoraPromedio = 0,
                        historial = paramterHistorial.Value.ToString()
                    };

                    respuesta.entity = historico;
                }
                else if (sError.Length > 0)
                {
                    respuesta.error = "sError-Credito Smart: " + sError;
                }
                else if (sPVError.Length > 0)
                {
                    respuesta.error = "sPVError-Credito Smart: " + sPVError;
                }
                return respuesta;
            }
            catch (Exception ex)
            {
                respuesta.error = ex.ToString();
                return respuesta;
            }
        }

        public clsModeloTC<HistorialCrediticioSocio> VerificaMoraCreditoTradicional(int codigoEmpresa, long codigoSocio, out DataSet dsCreditos)
        {
            clsModeloTC<HistorialCrediticioSocio> respuesta = new clsModeloTC<HistorialCrediticioSocio> { error = "", entity = null };
            string sPVError;
            dsCreditos = new DataSet();
            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VERIFICA_MORA_CREDITOS", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterHistorial = myCMD.Parameters.Add("pv_historial", OracleDbType.NVarchar2, 20);
                paramterHistorial.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add("c_creditos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    dsCreditos = ds;
                    HistorialCrediticioSocio historico = new HistorialCrediticioSocio
                    {
                        diasMora = 0,
                        diasMoraPromedio = 0,
                        historial = paramterHistorial.Value.ToString()
                    };

                    respuesta.entity = historico;
                }
                else if (sError.Length > 0)
                {
                    respuesta.error = "sError-Credito Tradicional: " + sError;
                }
                else if (sPVError.Length > 0)
                {
                    respuesta.error = "sPVError-Credito Tradicional: " + sPVError;
                }
                return respuesta;
            }
            catch (Exception ex)
            {
                respuesta.error = ex.ToString();
                return respuesta;
            }
        }

        public clsModeloTC<HistorialCrediticioSocio> VerificaMoraTarjetasCredito(int codigoEmpresa, long codigoSocio)
        {
            clsModeloTC<HistorialCrediticioSocio> respuesta = new clsModeloTC<HistorialCrediticioSocio> { error = "", entity = null };
            string sPVError;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VERIFICA_MORA_TARJETAS", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = codigoSocio;

                OracleParameter paramterDiasMora = myCMD.Parameters.Add("pn_dias_mora", OracleDbType.Decimal);
                paramterDiasMora.Direction = ParameterDirection.Output;

                OracleParameter paramterDiasMoraPromedio = myCMD.Parameters.Add("pn_dias_mora_promedio", OracleDbType.Decimal);
                paramterDiasMoraPromedio.Direction = ParameterDirection.Output;

                OracleParameter paramterHistorial = myCMD.Parameters.Add("pv_historial", OracleDbType.NVarchar2, 20);
                paramterHistorial.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    HistorialCrediticioSocio historico = new HistorialCrediticioSocio
                    {
                        diasMora = int.Parse(paramterDiasMora.Value.ToString()),
                        diasMoraPromedio = int.Parse(paramterDiasMoraPromedio.Value.ToString()),
                        historial = paramterHistorial.Value.ToString()
                    };

                    respuesta.entity = historico;
                }
                else if (sError.Length > 0)
                {
                    respuesta.error = "sError-TC: " + sError;
                }
                else if (sPVError.Length > 0)
                {
                    respuesta.error = "sPVError-TC: " + sPVError;
                }
                return respuesta;
            }
            catch (Exception ex)
            {
                respuesta.error = ex.ToString();
                return respuesta;
            }
        }

        // ****GUARDA LA AUDITORIA DE LA REGLA DE NEGOCIO
        public Boolean GuardarAuditoriaReglasModelo(long codigoSocio, int codigoEmpresa, int codigoProducto, List<CumpleRequisitoPoliticaSolicitudTC> requisitos, int canal, long idConsulta, string cedula, bool CumpleRequisitoPolitica, string modulo, int codigoSucursalUsuario, out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            int cumpleRequisitosPoliticas = 0;
            int cont;
            try
            {
                if (!CumpleRequisitoPolitica)
                    cumpleRequisitosPoliticas = 0;
                else
                    cumpleRequisitosPoliticas = 1;
                cont = 1;
                //return true;///Pruebas
                for (int i = 0; i < requisitos.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_REGLAS_MODELO_CREA.P_GUARDAR_AUDITORIA_REGLAS_MODELO";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_requisito", OracleDbType.Decimal)).Value = requisitos[i].Codigo;
                    myCMD.Parameters.Add(new OracleParameter("pv_parametros", OracleDbType.NVarchar2)).Value = requisitos[i].parametrosValidaRegla;
                    myCMD.Parameters.Add(new OracleParameter("pv_descripcion_regla", OracleDbType.NVarchar2)).Value = requisitos[i].Descripcion;
                    myCMD.Parameters.Add(new OracleParameter("pv_cumple_regla", OracleDbType.NVarchar2)).Value = requisitos[i].Cumple == true ? "S" : "N";
                    myCMD.Parameters.Add(new OracleParameter("pv_respuesta_regla", OracleDbType.Clob)).Value = requisitos[i].Mensaje;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.NVarchar2)).Value = canal;

                    OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    myCMD.Parameters.Add(new OracleParameter("pn_id_consulta", OracleDbType.Decimal)).Value = idConsulta;
                    myCMD.Parameters.Add(new OracleParameter("pv_identificacion_socio", OracleDbType.NVarchar2)).Value = cedula;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_referencia", OracleDbType.NVarchar2)).Value = "";
                    myCMD.Parameters.Add(new OracleParameter("pn_cumple_requisitos", OracleDbType.Decimal)).Value = cumpleRequisitosPoliticas;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_usuario", OracleDbType.Decimal)).Value = codigoSucursalUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = modulo;
                    myCMD.Parameters.Add(new OracleParameter("pn_contador", OracleDbType.Decimal)).Value = cont;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        r = false;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    cont++;
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--Se obtiene los datos de Equifax 360
        public DataSet InfoEquifax360ModeloTC(string cedula, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_MODELOTC_EQUIFAX360;
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CEDULA", cedula);

                ds = DevolverDataSet(myCMD, out sError);
                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        //--Se obtiene los datos de Equifax 360
        public DataSet InfoRiesgosModeloTC(string cedula, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_MODELOTC_RIESGOS;
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CEDULA", cedula);

                ds = DevolverDataSet(myCMD, out sError);
                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        //--Se obtiene los datos del Socio
        public DataSet InfoSocioModeloTC(string cedula, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_MODELOTC_SOCIOS;
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CEDULA", cedula);

                ds = DevolverDataSet(myCMD, out sError);
                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        // ****GUARDA RESPUESTA DEL MODELO
        public Boolean SaveResponseModelTC(long codigoSocio, long idConsulta, string codigoEquifax, decimal cupoAsignado, int score,
                                           long codigoUsuario, int veredicto, int canal, int rating_code, string terminal,
                                           out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_REGLAS_MODELO_CREA.P_GUARDAR_RESPUESTA_MODELO_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_solicitud", OracleDbType.Decimal)).Value = idConsulta;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_equifax", OracleDbType.Decimal)).Value = codigoEquifax;
                myCMD.Parameters.Add(new OracleParameter("pn_cupo_asignado", OracleDbType.Decimal)).Value = cupoAsignado;
                myCMD.Parameters.Add(new OracleParameter("pn_score", OracleDbType.Decimal)).Value = score;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_veredicto", OracleDbType.Decimal)).Value = veredicto;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = canal;
                myCMD.Parameters.Add(new OracleParameter("pn_rating_code", OracleDbType.Decimal)).Value = rating_code;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = terminal;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    r = false;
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
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public DataSet ObtieneDatosProductoModelo(int codigoProducto, out string sError)
        {
            DataSet ds = null;
            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_PRODUCTO_MODELO;

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CODIGO_PRODUCTO", codigoProducto);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        public clsModeloTC<CupoSociedadConyugal> ValidaCupoTCSociedadConyugal(int codigoEmpresa, long codigoSocio)
        {
            clsModeloTC<CupoSociedadConyugal> respuesta = new clsModeloTC<CupoSociedadConyugal> { error = "", entity = null };
            string sPVError;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_OBTIENE_CUPO_TC_CONYUGE", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

                OracleParameter paramterCupo = myCMD.Parameters.Add("pn_cupo", OracleDbType.Decimal);
                paramterCupo.Direction = ParameterDirection.Output;

                OracleParameter paramterTieneTarjeta = myCMD.Parameters.Add("pv_tiene_tarjeta", OracleDbType.NVarchar2, 10);
                paramterTieneTarjeta.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    CupoSociedadConyugal cupo = new CupoSociedadConyugal
                    {
                        cupo = Decimal.TryParse(paramterCupo.Value.ToString(), out decimal outDecimal) ? outDecimal : 0,
                        tieneTarjeta = paramterTieneTarjeta.Value.ToString(),
                    };

                    respuesta.entity = cupo;
                }
                else if (sError.Length > 0)
                {
                    respuesta.error = "sError-TC: " + sError;
                }
                else if (sPVError.Length > 0)
                {
                    respuesta.error = "sPVError-TC: " + sPVError;
                }
                return respuesta;
            }
            catch (Exception ex)
            {
                respuesta.error = ex.ToString();
                return respuesta;
            }
        }

        // ****GUARDA TRAMAS DE ENTRADA Y SALIDA DEL MODELO
        public Boolean SaveTramasInOutModelTC(long codigoSocio, List<TramasModeloTC> tramas, long codigoUsuario, int canal, long idConsulta, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";

            try
            {
                for (int i = 0; i < tramas.Count; i++)
                {
                    myCMD = new OracleCommand
                    {
                        Connection = cn,
                        CommandText = @"INSERT INTO coopcrea.tc_tramas_in_out_modelo ( id_trama, codigo_socio, id_consulta, modulo, trama_request, trama_response, fecha_sistema, codigo_usuario, codigo_canal ) VALUES ( ( SELECT nvl(MAX(id_trama), 0) + 1 FROM coopcrea.tc_tramas_in_out_modelo ), :codigo_socio, :id_consulta, :modulo, :trama_request, :trama_response, sysdate, :codigo_usuario, :codigo_canal )",
                        CommandType = CommandType.Text,
                        BindByName = true
                    };

                    myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                    myCMD.Parameters.Add(":id_consulta", OracleDbType.Decimal, idConsulta, ParameterDirection.Input);
                    myCMD.Parameters.Add(":modulo", OracleDbType.NVarchar2, tramas[i].Modulo, ParameterDirection.Input);
                    myCMD.Parameters.Add(":trama_request", OracleDbType.Clob, tramas[i].Request, ParameterDirection.Input);
                    myCMD.Parameters.Add(":trama_response", OracleDbType.Clob, tramas[i].Response, ParameterDirection.Input);
                    myCMD.Parameters.Add(":codigo_usuario", OracleDbType.Decimal, codigoUsuario, ParameterDirection.Input);
                    myCMD.Parameters.Add(":codigo_canal", OracleDbType.Decimal, canal, ParameterDirection.Input);

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!r || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public int ObtieneDiasMora(string numCredito, int cuota)
        {
            int diasMora = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_DIAS_MORA_CREDITOS;

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("NUMERO_CREDITO", numCredito);
                myCMD.Parameters.Add("CUOTA", cuota);

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        diasMora = int.Parse(ds.Tables[0].Rows[0]["DIAS_MORA"].ToString());
                    }
                }
                else
                {
                    diasMora = -1;
                    log.Error("DESC: sError: Validar dias mora del crédito " + numCredito + "|ERROR: " + sError + "\n");
                }

                return diasMora;
            }
            catch (Exception ex)
            {
                diasMora = -1;
                log.Error("DESC: Exception: Validar dias mora del crédito " + numCredito + "|ERROR: " + ex.ToString() + "\n");
                return diasMora;
            }
        }

        // ****VERIFICA LOS DIAS MORA EN LAS CUOTAS PAGADAS DE UN CREDITO
        public int VerificaDiasMoraXCredito(string credito, int cuotas, int condicion, string tipoSocio, long codigoSocio, out int diasMora, out int diasMoraPromedio, out int cuota)
        {
            int resultado = 0;

            string sError = "";
            string sPVError = "";
            diasMora = 0;
            diasMoraPromedio = 0;
            cuota = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VERIFICA_DIAS_MORA_CREDITO", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = credito;
                myCMD.Parameters.Add(new OracleParameter("pn_cuotas_credito", OracleDbType.Decimal)).Value = cuotas;
                myCMD.Parameters.Add(new OracleParameter("pn_dias_mora", OracleDbType.Decimal)).Value = condicion;

                OracleParameter paramDiasMora = myCMD.Parameters.Add("pn_total_dias_mora", OracleDbType.Decimal);
                paramDiasMora.Direction = ParameterDirection.Output;

                OracleParameter paramDiasMoraProm = myCMD.Parameters.Add("pn_total_dias_promedio", OracleDbType.Decimal);
                paramDiasMoraProm.Direction = ParameterDirection.Output;

                OracleParameter paramCuota = myCMD.Parameters.Add("pn_numero_cuota", OracleDbType.Decimal);
                paramCuota.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
                //log.Info("CREDITO...:" + credito + " DIAS_MORA_PROMEDIO...:" + paramDiasMoraProm.Value.ToString());
                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    Double MoraPromedio = Double.TryParse(paramDiasMoraProm.Value.ToString().Replace(".", ","), out Double sDecimalOut) ? sDecimalOut : 0;
                    //log.Info("CREDITO...:" + credito + " DIAS_MORA_PROMEDIO AUX...:" + MoraPromedio);

                    resultado = 0;
                    diasMora = int.TryParse(paramDiasMora.Value.ToString(), out int outInt) ? outInt : 0;
                    cuota = int.TryParse(paramCuota.Value.ToString(), out outInt) ? outInt : 0;
                    diasMoraPromedio = int.Parse(MoraPromedio.ToString("0"));
                    //log.Info("|CODIGO_SOCIO...:" + codigoSocio + " |TIPO_ANALISIS...:" + tipoSocio + " |CREDITO...:" + credito + " |DIAS_MORA...:" + diasMora + " |DIAS_MORA_PROMEDIO...:" + diasMoraPromedio + " |CUOTA_CON_MORA...:" + cuota + " |TOTAL_CUOTAS...:" + cuotas + "\n");
                }
                else
                {
                    if (sPVError.Length != 0)
                    {
                        resultado = -1;
                        log.Error("DESC: sPVError: Validar dias mora del crédito " + credito + " |ERROR: " + sPVError + "\n");
                    }

                    else if (sError.Length != 0)
                    {
                        resultado = -1;
                        log.Error("DESC: sError: Validar dias mora del crédito " + credito + " |ERROR: " + sError + "\n");
                    }
                }
                return resultado;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                log.Error("DESC: Exception: Validar dias mora del crédito " + credito + " |ERROR: " + sError + "\n");

                resultado = -1;
                return resultado;
            }
        }

        public Boolean ActualizaCupoSolicitud(string solicitud, string codigoSocio, decimal cupo, out string sError)
        {
            Boolean success;
            sError = "";
            var query = "update coopcrea.TC_SOLICITUD_TC SET CUPO_SOLICITADO = :CUPO WHERE NUMERO_SOLICITUD = :NUMERO_SOLICITUD AND CODIGO_SOCIO = :CODIGO_SOCIO AND ESTADO_CRED = 'P'";
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.Add("CUPO", cupo);
                cmd.Parameters.Add("NUMERO_SOLICITUD", solicitud);
                cmd.Parameters.Add("CODIGO_SOCIO", codigoSocio);
                success = GrabarActualizarEliminar(cmd, out sError);
                return success;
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
                success = false;
                return success;
            }
        }

        public int VerificaConsultaModelo(int codigoEmpresa, long codigoSocio)
        {
            int consultas = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = QUERYS.SQL_VERIFICA_CONSULTAS_MODELO;

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CODIGO_SOCIO", codigoSocio);
                //myCMD.Parameters.Add("CODIGO_EMPRESA", codigoEmpresa);

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        consultas = int.Parse(ds.Tables[0].Rows[0]["CONSULTAS"].ToString());
                    }
                }
                else
                {
                    consultas = -1;
                    log.Error("|CODIGO_SOCIO: " + codigoSocio + " |DESC: sError, Validar consulta al API Modelo. |ERROR: " + sError + "\n");
                }

                return consultas;
            }
            catch (Exception ex)
            {
                consultas = -1;
                log.Error("|CODIGO_SOCIO: " + codigoSocio + " |DESC: Exception, Validar consulta al API Modelo. |ERROR: " + ex.ToString() + "\n");
                return consultas;
            }
        }

        public int VerificaTarjetasUsadas(string cedula)
        {
            int tarjetas = 0;

            try
            {
                //OracleCommand myCMD = new OracleCommand();
                //myCMD.Connection = cn;
                //myCMD.CommandText = QUERYS.SQL_TOTAL_TARJETAS_USADAS;

                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = QUERYS.SQL_MODELOTC_MONTO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);

                DataSet info = DevolverDataSet(myCMD, out string sError);

                if (sError.Length == 0)
                {
                    if (info.Tables[0].Rows.Count > 0)
                    {
                        tarjetas = int.Parse(info.Tables[0].Rows[0]["TC_ACTIVAS"].ToString());
                    }
                }
                else
                {
                    tarjetas = -1;
                    log.Error("DESC: sError: Verifica las tarjetas de crédito usadas del socio. |ERROR: " + sError + "\n");
                }

                return tarjetas;
            }
            catch (Exception ex)
            {
                tarjetas = -1;
                log.Error("DESC: Exception: Verifica las tarjetas de crédito usadas del socio. |ERROR: " + ex.ToString() + "\n");
                return tarjetas;
            }
        }

        public Boolean ActualizaResultadoModelo(int veredicto, long codigoSocio, string cedula, out string sError)
        {
            Boolean success;
            sError = "";
            var query = QUERYS.SQL_UPDATE_RESULTADO_MODELO_TC;
            try
            {
                OracleCommand cmd = new OracleCommand()
                {
                    Connection = cn,
                    CommandText = query,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                cmd.Parameters.Add(":VEREDICTO", OracleDbType.Decimal, veredicto, ParameterDirection.Input);
                cmd.Parameters.Add(":CODIGO_SOCIO", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                cmd.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);
                success = GrabarActualizarEliminar(cmd, out sError);
                return success;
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
                success = false;
                return success;
            }
        }

        //--Se obtiene las credenciales de MODELO TC. Score y Montos
        public DataSet CredencialesModeloTC(int ambiente, out string sError)
        {
            DataSet credenciales = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT * FROM coopcrea.productos_credenciales WHERE descripcion = 'SCORE' AND id_producto = 4 AND ambiente = :ambiente UNION SELECT * FROM coopcrea.productos_credenciales WHERE descripcion = 'MONTO' AND id_producto = 4 AND ambiente = :ambiente",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":AMBIENTE", OracleDbType.Decimal, ambiente, ParameterDirection.Input);

                credenciales = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (credenciales.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontrarón las credenciales para Modelo de TC, Score y Monto.";
                    }
                }

                return credenciales;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return credenciales;
            }
        }

        //--Se obtiene información de tarjetas de crédito del Socio
        public DataSet InfoTarjetasSocio(string cedula, out string sError)
        {
            DataSet info = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = QUERYS.SQL_MODELOTC_MONTO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);

                info = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (info.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontro información de las tarjetas del Socio.";
                    }
                }

                return info;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return info;
            }
        }

        public DataSet ObtenerCapacidadPagoSocio(long codigoSocio, int codigoEmpresa, string cedula, out string sError)
        {
            DataSet ds = null;
            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = QUERYS.SQL_CALCULO_RCI_SOCIO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);
                myCMD.Parameters.Add(":CODIGO_EMPRESA", OracleDbType.Decimal, codigoEmpresa, ParameterDirection.Input);
                myCMD.Parameters.Add(":CODIGO_SOCIO", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        public string VerificaListasControl(long codigoSocio, string cedula, out string sError)
        {
            string mensaje = null;

            try
            {
                //OracleCommand myCMD = new OracleCommand("COOPCREA.P_VER_LISTAS_CONTROL", cn);
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VER_LISTAS_CONTROL", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("PV_CEDULA", OracleDbType.NVarchar2)).Value = cedula;
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = null;
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDOS", OracleDbType.NVarchar2)).Value = null;
                myCMD.Parameters.Add(new OracleParameter("PV_MODULO", OracleDbType.NVarchar2)).Value = "CANALES";

                OracleParameter paramter = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                string codigoError = String.IsNullOrEmpty(paramter1.Value.ToString()) || Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (sError.Length == 0)
                {
                    if (codigoError.Length == 0)
                    {
                        string lvMensaje = String.IsNullOrEmpty(paramter.Value.ToString()) || Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
                        mensaje = lvMensaje;
                    }
                    else
                    {
                        sError = "PV_ERROR: " + codigoError;
                    }
                }

                return mensaje;
            }
            catch (Exception ex)
            {
                sError = "|EXCEPCION: " + ex.ToString();
                return mensaje;
            }
        }

        #region Procedimientos Temporales
        public DataSet ObtieneListadoSociosTestModelo(string tipoTest, out string sError)
        {
            DataSet ds = null;
            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = @"select s.codigo_socio, stm.mcli_numero_id cedula
                                    from coopcrea.tc_socios_test_modelo s
                                    left outer join coopcrea.socios stm on
                                    stm.codigo_socio = s.codigo_socio
                                    and stm.codigo_empresa = 1
                                    where s.estado = 'A'
                                    and s.tipo_test = :TIPO_TEST";

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("TIPO_TEST", tipoTest);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return ds;
            }
        }

        public Boolean VerificaDataEq360Socio(string cedula)
        {
            Boolean exist = false;

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = @"SELECT
                                        sc.s410_score score
                                    FROM
                                             datacred.datamodel_cab_consulta cab
                                        INNER JOIN datacred.datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta
                                        INNER JOIN datacred.datamodel_trama_xml_score_v4_v10 sc ON sc.s410_id_tramaxml = det.txml_id_tramaxml
                                                                                                   AND sc.s410_numero_identificacion = cab.ccon_numero_identificacion
                                    WHERE
                                            cab.ccon_codigo_equifax = (
                                                SELECT
                                                    MAX(ccon_codigo_equifax)
                                                FROM
                                                    datacred.datamodel_cab_consulta
                                                WHERE
                                                        ccon_numero_identificacion = cab.ccon_numero_identificacion
                                                    AND ccon_codigosocio = cab.ccon_codigosocio
                                            )
                                        AND cab.ccon_numero_identificacion = :cedula
                                        AND det.txml_metodo = 'ObtenerReporte360'";

                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CEDULA", cedula);

                DataSet ds = DevolverDataSet(myCMD, out string sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (int.Parse(ds.Tables[0].Rows[0]["EXISTE"].ToString()) > 0)
                        {
                            exist = true;
                        }
                    }
                }

                return exist;
            }
            catch (Exception ex)
            {
                exist = false;
                log.Info("VERIFICA DATA EQ360. SOCIO : " + cedula.ToString() + " |ERROR: " + ex.ToString() + "\n\n");
                return exist;
            }
        }

        public DataSet ObtieneResultadoModelo(out string sError)
        {
            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = @"SELECT * FROM coopcrea.tc_resultado_modelo";

                myCMD.CommandType = CommandType.Text;

                return DevolverDataSet(myCMD, out sError);
            }
            catch (Exception ex)
            {
                sError = "Exception: Error al consultar el resultado del Modelo para el proceso Masivo";
                log.Info("DESCRIPCION: OBTIENE RESULTADO DEL MODELO - PROCESO MASIVO. |ERROR: " + ex.ToString() + "\n\n");
                return null;
            }
        }
        #endregion

        #region Seguro de desgravamen
        public DataSet ConsultaSeguroPendinte(string codigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_ConsultaSeguroPendiente_SEL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("c_contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public bool ActulizaSeguroDesgravamen(string codigoSocio, string codigoCanal, string ipOrigen, string imei, string sistemaop, string dispositivo, string observaciones, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_ActualizaSeguroDesgravamen_UPD", cn);
            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;
            myCMD.Parameters.Add(new OracleParameter("pv_ip_registro", OracleDbType.NVarchar2)).Value = ipOrigen;
            myCMD.Parameters.Add(new OracleParameter("pv_imei", OracleDbType.NVarchar2)).Value = imei;
            myCMD.Parameters.Add(new OracleParameter("pv_sistema_op", OracleDbType.NVarchar2)).Value = sistemaop;
            myCMD.Parameters.Add(new OracleParameter("pv_dispositivo", OracleDbType.NVarchar2)).Value = dispositivo;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.Varchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet ConsultaSeguroDesgravamen(string codigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB_TC.P_ConsultaContratoSeguroDesgravamen_SEL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("c_contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        #endregion

        #region//--Id unico para identificar consulta al modelo, validaciones de Requisitos y Politicas
        public bool InsertIdConsultaModelo(out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand myCMD = new OracleCommand()
                {
                    Connection = cn,
                    Transaction = myTrans,
                    CommandType = CommandType.Text,
                    CommandText = @"INSERT INTO coopcrea.tc_consulta_modelo_id ( id_consulta ) VALUES ( ( SELECT nvl(MAX(id_consulta), 0) + 1 id FROM coopcrea.tc_consulta_modelo_id ) )"
                };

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

            catch (Exception ex)
            {
                r = false;
                sError = "EXCEPTION: " + ex.ToString();

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public long GetIdConsultaModelo(out string sError)
        {
            long id = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = @"SELECT MAX(id_consulta) id FROM coopcrea.tc_consulta_modelo_id";
                myCMD.CommandType = CommandType.Text;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        id = long.Parse(ds.Tables[0].Rows[0]["ID"].ToString());
                    }
                }

                return id;
            }
            catch (Exception ex)
            {
                id = 0;
                sError = "EXCEPCION: " + ex.ToString();
                return id;
            }
        }

        public long ObtenerIdConsulta(out string sError)
        {
            long idConsulta = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_GENERAR_ID_CONSULTA", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                OracleParameter paramter = myCMD.Parameters.Add("PN_ID_CONSULTA", OracleDbType.Decimal);
                paramter.Direction = ParameterDirection.Output;

                OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                string codigoError = String.IsNullOrEmpty(paramter1.Value.ToString()) || Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (sError.Length == 0)
                {
                    if (codigoError.Length == 0)
                    {
                        if (String.IsNullOrEmpty(paramter.Value.ToString()) || Convert.ToString(paramter.Value).ToUpper().Equals("NULL"))
                        {
                            idConsulta = 0;
                            sError = "Ha ocurrido un error al obtener ID_CONSULTA.";
                        }
                        else
                        {
                            idConsulta = long.Parse(paramter.Value.ToString());
                        }
                    }
                    else
                    {
                        sError = "PV_ERROR: " + codigoError;
                    }
                }

                return idConsulta;
            }
            catch (Exception ex)
            {
                sError = "|EXCEPCION: " + ex.ToString();
                return idConsulta;
            }
        }
        #endregion

        public bool InsertSocioNoCumpleRequisitos(long idConsulta, long codigoSocio, string observacion, int codigoCanal, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand myCMD = new OracleCommand()
                {
                    Connection = cn,
                    Transaction = myTrans,
                    CommandType = CommandType.Text,
                    CommandText = @"INSERT INTO coopcrea.tc_nocumple_requisitos ( id_consulta, codigo_socio, codigo_empresa, observacion, codigo_canal ) VALUES ( :id_consulta, :codigo_socio, :codigo_empresa, :observacion, :codigo_canal )",
                    BindByName = true
                };

                myCMD.Parameters.Add(":id_consulta", OracleDbType.Decimal, idConsulta, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_empresa", OracleDbType.Decimal, 1, ParameterDirection.Input);
                myCMD.Parameters.Add(":observacion", OracleDbType.NVarchar2, observacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_canal", OracleDbType.Decimal, codigoCanal, ParameterDirection.Input);

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (r && sError.Length == 0)
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }

                r = false;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            catch (Exception ex)
            {
                r = false;
                sError = "EXCEPTION: " + ex.ToString();

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public bool InsertSolicitudModelo(int codigoSucursalUsuario, long codigoSocio, int codigoCanal, out string sError)
        {
            bool r = false;
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand myCMD = new OracleCommand()
                {
                    Connection = cn,
                    Transaction = myTrans,
                    CommandType = CommandType.Text,
                    CommandText = QUERYS.SQL_INSERT_SOLICITUD_MODELO,
                    BindByName = true
                };

                myCMD.Parameters.Add(":pn_codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_codigo_empresa", OracleDbType.Decimal, 1, ParameterDirection.Input);
                myCMD.Parameters.Add(":pv_estado", OracleDbType.NVarchar2, "NM", ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_codigo_canal", OracleDbType.Decimal, codigoCanal, ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_codigo_sucursal", OracleDbType.Decimal, codigoSucursalUsuario, ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_estado_solicitud", OracleDbType.NVarchar2, "X", ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_tipo_solicitud", OracleDbType.NVarchar2, "M", ParameterDirection.Input);

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (r && sError.Length == 0)
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }

                r = false;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            catch (Exception ex)
            {
                r = false;
                sError = "EXCEPTION INSERT TC_SOLICITUD_MODELO: " + ex.ToString();

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public long VerificaRequisitosNoCumpleSocio(long codigoSocio, out string sError)
        {
            long existe = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"select count(*) existe from coopcrea.tc_nocumple_requisitos where codigo_socio = :codigo_socio",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        existe = long.Parse(ds.Tables[0].Rows[0]["EXISTE"].ToString());
                    }
                }

                return existe;
            }
            catch (Exception ex)
            {
                existe = 0;
                sError = "EXCEPCION: " + ex.ToString();
                return existe;
            }
        }

        //--Esto se ejecuta en el veredicto de Politicas. Sive para APP y CREA VIRTUAL
        public long SocioNoCumpleRequisitos(long codigoSocio, long idConsulta, out string sError)
        {
            long existe = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"select count(*) no_cumple_requisitos 
                                    from coopcrea.analisis_auditoria_reglas_modelo aud
                                    where aud.codigo_socio = :codigo_socio 
                                    and aud.codigo_requisito in (select codigo_requisito from coopcrea.analisis_reglas_requisitos_productos where codigo_requisito = aud.codigo_requisito and codigo_producto = aud.codigo_producto and paso = 1 and codigo_socio = aud.codigo_socio)
                                    and aud.codigo_producto = 105
                                    and aud.cumple_regla = 'N'
                                    and aud.id_consulta = :id_consulta",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":id_consulta", OracleDbType.Decimal, idConsulta, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        existe = long.Parse(ds.Tables[0].Rows[0]["NO_CUMPLE_REQUISITOS"].ToString());
                    }
                }

                return existe;
            }
            catch (Exception ex)
            {
                existe = 0;
                sError = "EXCEPCION: " + ex.ToString();
                return existe;
            }
        }

        //--Para validar si ya tiene Digitalizado el Documento Solicitud TC
        public int VerificaDocSoliDigitalizado(string numeroSolicitud, out string sError)
        {
            int existe = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        count(*) existe
                                    FROM
                                        imagenes.docu_imagenes
                                    WHERE
                                            codigo_opcion = 'TAR_SOLI_TARJETA'
                                        AND codigo_subopcion = 'DOC_TAR_SOLI_TARJETA'
                                        AND codigo_grupo = 35
                                        AND codigo_documento = 174
                                        AND numero_operacion = :numero_solicitud",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_solicitud", OracleDbType.Decimal, numeroSolicitud, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        existe = int.Parse(ds.Tables[0].Rows[0]["EXISTE"].ToString());
                    }
                }

                return existe;
            }
            catch (Exception ex)
            {
                existe = 0;
                sError = "EXCEPCION: " + ex.ToString();
                return existe;
            }
        }

        public decimal ObtieneRciModeloTC(long codigoSocio, string cedula, out string sError)
        {
            decimal rci = 0;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.P_VALIDA_CAPACIDAD_PAGO_TC", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("PV_CEDULA", OracleDbType.NVarchar2)).Value = cedula;

                OracleParameter paramter = myCMD.Parameters.Add("PN_RCI", OracleDbType.Decimal);
                paramter.Direction = ParameterDirection.Output;

                OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                string codigoError = String.IsNullOrEmpty(paramter1.Value.ToString()) || Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (sError.Length == 0)
                {
                    if (codigoError.Length == 0)
                    {
                        if (String.IsNullOrEmpty(paramter.Value.ToString()) || Convert.ToString(paramter.Value).ToUpper().Equals("NULL"))
                        {
                            rci = -1;
                        }
                        else
                        {
                            rci = Decimal.TryParse(paramter.Value.ToString().Replace(".", ","), out Decimal sDecimalOut) ? sDecimalOut : 0;
                        }
                    }
                    else if (codigoError.Equals("ERROR_DIVISION"))
                    {
                        sError = codigoError;
                        rci = Decimal.TryParse(paramter.Value.ToString().Replace(".", ","), out Decimal sDecimalOut) ? sDecimalOut : 0;
                    }
                    else
                    {
                        sError = "PV_ERROR: " + codigoError;
                    }
                }

                return rci;
            }
            catch (Exception ex)
            {
                rci = -1;
                sError = "|EXCEPCION: " + ex.ToString();
                return rci;
            }
        }
    }
}
