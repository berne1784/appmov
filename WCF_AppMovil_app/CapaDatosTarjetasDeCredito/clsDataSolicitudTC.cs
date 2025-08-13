using CapaCorreos;
using CapaDatos;
using CapaDatosTarjetasDeCredito.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CapaDatosTarjetasDeCredito
{
    public class clsDataSolicitudTC
    {
        string[] datosConexionBD = new string[3];
        string sPVError, sError;
        const string codUsuario = "3";
        const string codEmpresa = "1";

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public void Conexion()
        {
            /*
             * datosConexionBD[0] --> sUsuario
             * datosConexionBD[1] --> sContrasena
             * datosConexionBD[2] --> sServer
             */
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
        }
        public clsDataSolicitudTC()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public void getNombresPlastico(string sCodigoSocio, string sCodEmpresa, out string sMensajeError, out string sEtiqueta, out List<NombrePlastico> favoritos)
        {
            string sPVError, sError;
            favoritos = null;
            sMensajeError = "";
            sEtiqueta = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaNombresPlastico(sCodigoSocio, sCodEmpresa, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<NombrePlastico> nombreplastico1 = new List<NombrePlastico>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["NOMBREPLASTICO"].ToString().Length <= 20)
                            {
                                NombrePlastico faux = new NombrePlastico();
                                faux.id = ds.Tables[0].Rows[i]["ID"].ToString();
                                faux.nombre = ds.Tables[0].Rows[i]["NOMBREPLASTICO"].ToString();
                                nombreplastico1.Add(faux);
                            }
                        }
                        favoritos = nombreplastico1;
                    }
                    else
                    {
                        sEtiqueta = "NO DATA : NOMBRES_PLASTICO";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : NOMBRES_PLASTICO";
                    sMensajeError = "Error al ejecutar PK_SERVICIOS_WEB_TC.P_NOMBREPLASTICO_TC";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : NOMBRES_PLASTICO";
                sMensajeError = "Ha ocurrido un error al momento de obtener el listado de NOMBRES_PLASTICO. ";

                log.Error(sEtiqueta + " ==> " + ex.Message);
            }
        }

        public DireccionSocio getDireccionSocio(string codigoSocio, string tipoDireccion, out string sMensajeError, out string sEtiqueta)
        {
            string sPVError, sError;
            sMensajeError = "";
            sEtiqueta = "";
            DireccionSocio direccionSocio = null;
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaDireccionSocio(codigoSocio, "1", tipoDireccion, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        direccionSocio = new DireccionSocio();
                        direccionSocio.sCodigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                        direccionSocio.sCodigoEmpresa = ds.Tables[0].Rows[0]["CODIGO_EMPRESA"].ToString();
                        if (tipoDireccion == "01")
                            direccionSocio.sCodigosDireccion = ds.Tables[0].Rows[0]["MCLI_LUGAR_DIR"].ToString();
                        else
                            direccionSocio.sCodigosDireccion = "";
                        direccionSocio.sCallePrincipal = ds.Tables[0].Rows[0]["CALLE_PRINCIPAL"].ToString();
                        direccionSocio.sNumeracion = ds.Tables[0].Rows[0]["NUMERACION"].ToString();
                        direccionSocio.sCalleSecundaria = ds.Tables[0].Rows[0]["CALLE_SECUNDARIA"].ToString();
                        direccionSocio.sReferencia = ds.Tables[0].Rows[0]["REFERENCIA"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "NO DATA : DIRECCIONES_SOCIOS";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DIRECCIONES_SOCIOS";
                    sMensajeError = "Error al obtener los datos de la dirección del Socio";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
                return direccionSocio;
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

                sEtiqueta = "Exception : DIRECCIONES_SOCIOS";
                sMensajeError = "Ha ocurrido un error al momento de obtener la dirección del Socio.";

                log.Error(sEtiqueta + "\n" +
                          "Mensaje de Error: " + ex.Message + "\n" +
                          "Número Línea: " + linea + "\n" +
                          "Nombre del Archivo: " + fileName);
                return null;
            }
        }

        public void getCredencialesEquifax(out string sUsuario, out string sPassword, out string sMensajeError, out string sEtiqueta)
        {
            sUsuario = "";
            sPassword = "";
            sMensajeError = "";
            sEtiqueta = "";

            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).DatosUsuarioContrasenaEquifax("2", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sUsuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                        sPassword = ds.Tables[0].Rows[0]["CLAVE"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe las credenciales para realizar la consulta. Informar a sistemas.";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : CREDENCIALES EQUIFAX";
                    sMensajeError = sError;
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();

                sEtiqueta = "Exception : CREDENCIALES EQUIFAX";
                sMensajeError = "Exception :  CREDENCIALES EQUIFAX. Ha ocurrido un error al momento de obtener las credenciales.";

                log.Error(sEtiqueta + "\n" +
                  "Mensaje de Error: " + ex.Message + "\n" +
                  "Número Línea: " + linea + "\n" +
                  "Nombre del Archivo: " + fileName);
            }
        }

        public ParametroSistema getParametroSistema(string idParametroSistema, string codigoCanal, string codigoProducto, out string sMensajeError, out string sEtiqueta, out string sCodeError)
        {
            ParametroSistema respPS = null;
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).ConsultaParemetrizacionTC(idParametroSistema, "1", codigoCanal, codigoProducto, out sPVError, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        respPS = new ParametroSistema();
                        respPS.sCodigoParametroSistema = ds.Tables[0].Rows[0]["CODIGO_PARAMETRIZACION_SISTEMA"].ToString();
                        respPS.sIdParametroSistema = ds.Tables[0].Rows[0]["ID_PARAMETRO_SISTEMA"].ToString();
                        respPS.sTipo = ds.Tables[0].Rows[0]["TIPO"].ToString();
                        respPS.sValorTexto = ds.Tables[0].Rows[0]["VTEXTO"].ToString().Equals("") ? "" : ds.Tables[0].Rows[0]["VTEXTO"].ToString();
                        respPS.sValorNumero = ds.Tables[0].Rows[0]["VNUMERO"].ToString().Equals("") ? "" : ds.Tables[0].Rows[0]["VNUMERO"].ToString();
                        respPS.sValorFecha = ds.Tables[0].Rows[0]["VFECHA"].ToString().Equals("") ? "" : Convert.ToDateTime(ds.Tables[0].Rows[0]["VFECHA"].ToString()).ToString("dd/MM/yyyy");
                        respPS.sDescripcion = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                        respPS.sCodigoCanal = ds.Tables[0].Rows[0]["CODIGO_CANAL"].ToString();
                        respPS.sCodigoPoducto = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : PARAMETRO_SISTEMA";
                        sMensajeError = "No se encontro parametro del sistema para el PRODUCTO: " + codigoProducto + " - ID PARAMETRO: " + idParametroSistema;
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR DE BASE DE DATOS: PARAMETRO_SISTEMA";
                    sMensajeError = "sError : Ha ocurrido un problema al obtener la parametrización del sistema.";
                    log.Info(sEtiqueta + " : " + sError);
                }
                return respPS;
            }
            catch (Exception ex)
            {
                sCodeError = "3";
                sEtiqueta = "ERROR DE WEB SERVICE";
                sMensajeError = "Exception : Ha ocurrido un problema al obtener la parametrización del sistema.";
                log.Info(sEtiqueta + " : " + sMensajeError + "\n" + ex);

                return null;
            }
        }

        public DatosSocio getDatosSocioCrearClientePrincipal(string codigoSocio, out string sMensajeError, out string sEtiqueta, out string sCodeError)
        {
            DatosSocio datosSocio = null;
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaDatosocioTC(codigoSocio, "1", out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        datosSocio = new DatosSocio();
                        datosSocio.sTipoIdentificacion = ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
                        datosSocio.sCedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        datosSocio.sApellidoPaterno = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString();
                        datosSocio.sApellidoMaterno = ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString();
                        datosSocio.sPrimerNombre = ds.Tables[0].Rows[0]["NOMBRE1"].ToString();
                        datosSocio.sSegundoNombre = ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                        datosSocio.sFechaNacimiento = Convert.ToDateTime(ds.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("yyyy-MM-dd");
                        datosSocio.sEmail = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                        datosSocio.sEstadoCivil = ds.Tables[0].Rows[0]["ESTADO_CIVIL"].ToString();
                        datosSocio.sCodigoProfesion = ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                        datosSocio.sSexo = ds.Tables[0].Rows[0]["MCLI_SEXO"].ToString();
                        datosSocio.sToTalIngresos = ds.Tables[0].Rows[0]["TOTAL_INGRESOS"].ToString();
                        datosSocio.sCodigosDireccion = ds.Tables[0].Rows[0]["MCLI_LUGAR_DIR"].ToString();
                        datosSocio.sCodPais = ds.Tables[0].Rows[0]["CODPAIS"].ToString();
                        datosSocio.sNombrePais = ds.Tables[0].Rows[0]["PAIS"].ToString();
                        datosSocio.sCodCiudad = ds.Tables[0].Rows[0]["CODCIUDAD"].ToString();
                        datosSocio.sNombreCiudad = ds.Tables[0].Rows[0]["CIUDAD"].ToString();
                        datosSocio.sCodProvincia = ds.Tables[0].Rows[0]["CODPROVINCIA"].ToString();
                        datosSocio.sNombreProvincia = ds.Tables[0].Rows[0]["PROVINCIA"].ToString();
                        datosSocio.sCodParroquia = ds.Tables[0].Rows[0]["CODPARROQUIA"].ToString();
                        datosSocio.sNombreParroquia = ds.Tables[0].Rows[0]["PARROQUIA"].ToString();
                        datosSocio.sCodDireccion1 = "01"; //***CODIGO DOMICILIO CAPTEC
                        datosSocio.sDireccion1 = ds.Tables[0].Rows[0]["DIRECCION_DOMICILIO"].ToString(); //***DIRECCION DOMICILIO
                        datosSocio.sCodTelefono1 = "08"; //***CODIGO CELULAR CAPTEC
                        datosSocio.sTelefono1 = ds.Tables[0].Rows[0]["CELULAR"].ToString(); //***NUMERO CELULAR
                        datosSocio.sCodDireccion2 = "02"; //***CODIGO TRABAJO OFICINA CAPTEC
                        datosSocio.sDireccion2 = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["DIRECCION_TRABAJO"].ToString()) ? "ND" : ds.Tables[0].Rows[0]["DIRECCION_TRABAJO"].ToString(); //***DIRECCION TRABAJO
                        datosSocio.sCodTelefono2 = "01"; //***CODIGO TELEFONO DOMICILIO CAPTEC
                        datosSocio.sTelefono2 = ds.Tables[0].Rows[0]["TELEFONO"].ToString(); //***NUMERO DE TELEFONO
                        datosSocio.sCodCiudaCaptec = ds.Tables[0].Rows[0]["CODIGO_CIUDAD_CAPTEC"].ToString(); //***CODIGO CIUDAD CAPTEC
                        datosSocio.sCodActividadEcoCaptec = ds.Tables[0].Rows[0]["CODIGO_ACT_ECO_CAPTEC"].ToString(); //***CODIGO ACTIVIDAD ECONOMICA CAPTEC
                        datosSocio.sCodNacionalidadCaptec = ds.Tables[0].Rows[0]["CODIGO_NACIONALIDAD_CAPTEC"].ToString(); //***CODIGO NACIONALIDAD CAPTEC
                        datosSocio.sCallePrincipal = ds.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString();
                        datosSocio.sCalleSecundaria = ds.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString();
                        datosSocio.sNumeroCasa = ds.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString();
                        datosSocio.sSector = ds.Tables[0].Rows[0]["MCLI_SECTOR"].ToString();
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : DATOS SOCIO PARA CREAR TC";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR BASE DATOS : DATOS SOCIO PARA CREAR TC";
                    sMensajeError = "Error al obtener los datos de la dirección del Socio";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
                return datosSocio;
            }
            catch (Exception ex)
            {
                sCodeError = "3";
                sEtiqueta = "EXCEPTION: DATOS SOCIO PARA CREAR TC";
                sMensajeError = "Exception : Ha ocurrido un problema al obtener los Datos del Socio.";
                log.Info(sEtiqueta + " : " + sMensajeError + "\n" + ex);

                return null;
            }
        }

        public List<CuentasSocios> getCuentasSocio(string codigoSocio, out string sMensajeError, out string sEtiqueta, out string sCodeError)
        {
            List<CuentasSocios> cuentasSocio = null;
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CuentasSocios(codigoSocio, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        cuentasSocio = new List<CuentasSocios>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            CuentasSocios ctaaux = new CuentasSocios();
                            ctaaux.sNumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                            ctaaux.sNombreCuenta = ds.Tables[0].Rows[i]["CUEN_NOMBRE"].ToString();
                            ctaaux.sNombreBeneficiario = ds.Tables[0].Rows[i]["CUEN_NOMBRE_BENE"].ToString();
                            ctaaux.saldo = Convert.ToDouble(ds.Tables[0].Rows[i]["SALDO"].ToString());
                            cuentasSocio.Add(ctaaux);
                        }
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : CUENTAS_SOCIOS";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR BASE DATOS : CUENTAS_SOCIOS";
                    sMensajeError = "Error al obtener las cuentas del Socio";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
                return cuentasSocio;
            }
            catch (Exception ex)
            {
                sCodeError = "3";
                sEtiqueta = "EXCEPTION: CUENTAS_SOCIOS";
                sMensajeError = "Exception : Ha ocurrido un problema al obtener las cuentas del Socio.";
                log.Error(sEtiqueta + " : " + sMensajeError + "\n" + ex);

                return null;
            }
        }

        public void SaveLugarEntregaTC(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoLugar, string sCallePrincipal, string sNumeroCasa,
                                       string sCalleSecundaria, string sReferencia, string sCodigoLugarEntrega, string numeroSolicitud,
                                       out string sMensajeError, out string sEtiqueta, out string SCodeError)
        {
            string sPVError, sError;

            sEtiqueta = "";
            sMensajeError = "";
            SCodeError = "";

            try
            {
                Conexion();
                if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardaLugarEntregaTC(sCodigoEmpresa, sCodigoUsuario, sCodigoLugar, sCallePrincipal, sNumeroCasa,
                                                                                                         sCalleSecundaria, sReferencia, sCodigoLugarEntrega, numeroSolicitud, out sPVError, out sError)))
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : GUARDAR LUGAR ENTREGA TC";
                        sMensajeError = sPVError;
                        SCodeError = "1";
                    }
                }
                else
                {
                    SCodeError = "2";
                    sEtiqueta = "ERROR : GUARDAR LUGAR ENTREGA TC";
                    sMensajeError = sError;
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();

                SCodeError = "3";
                sEtiqueta = "EXCEPTION : GUARDAR LUGAR ENTREGA TC";
                sMensajeError = "Ha ocurrido un error al momento de procesar la información.";

                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        #region GUARDAR TRAMAS CAPTEC
        public void GuardarTramasEntrada(string sIdentificaccion, string sMetodoCadena, string sCadena, string nombreDispositivo, out string sMensajeError, out string sEtiqueta)
        {
            string sPVError, sError;

            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                Conexion();
                if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardaTramaEntrada(codEmpresa, codUsuario, nombreDispositivo, sIdentificaccion, sMetodoCadena, sCadena, out sPVError, out sError)))
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : GUARDAR TRAMAS ENTRADA";
                        sMensajeError = sPVError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMAS ENTRADA";
                    sMensajeError = sError;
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

                sEtiqueta = "GIARDAR TRAMAS ENTRADA";
                sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            }
        }

        public void GuardarTramasSalida(string sIdentificaccion, string sMetodoCadena, string sCadena, string sMensajeErrorTrama, string sNombreMaquina, out string sMensajeError, out string sEtiqueta)
        {
            string sPVError, sError;

            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                Conexion();
                if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardaTramaSalida(codEmpresa, codUsuario, sNombreMaquina, sIdentificaccion, sMetodoCadena,
                                                                                                         sCadena, sMensajeErrorTrama, out sPVError, out sError)))
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : GUARDAR TRAMAS SALIDA";
                        sMensajeError = sPVError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMAS SALIDA";
                    sMensajeError = sError;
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

                sEtiqueta = "GIARDAR TRAMAS SALIDA";
                sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            }
        }
        #endregion

        public void UpdateCodigoCliente(int codigoCliente, string sCodigoEmpresa, string sCodigoUsuario, string sCedula,
                                        out string sMensajeError, out string sEtiqueta, out string SCodeError)
        {
            string sPVError, sError;

            sEtiqueta = "";
            sMensajeError = "";
            SCodeError = "";

            try
            {
                Conexion();
                if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ActualizarCodigoCliente(codigoCliente, sCodigoEmpresa, sCodigoUsuario, sCedula, out sPVError, out sError)))
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : ACTUALIZAR CODIGO CLIENTE";
                        sMensajeError = sPVError;
                        SCodeError = "1";
                    }
                }
                else
                {
                    SCodeError = "2";
                    sEtiqueta = "ERROR : ACTUALIZAR CODIGO CLIENTE";
                    sMensajeError = sError;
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

                SCodeError = "3";
                sEtiqueta = "EXCEPTION : ACTUALIZAR CODIGO CLIENTE";
                sMensajeError = "Ha ocurrido un error al momento de procesar la información.";

                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        public void getCodigoClienteCaptec(string codigoSocio, string codigoEmpresa, string sCedula, out string codigoCliente, out string sMensajeError, out string sEtiqueta, out string sCodeError)
        {
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            codigoCliente = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaCodigoClienteCaptec(codigoSocio, codigoEmpresa, sCedula, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["CODIGO_CLIENTE_CAPTEC"].ToString() == "0")
                        {
                            sCodeError = "1";
                            sEtiqueta = "NO DATA : CODIGO CLIENTE";
                            sMensajeError = "El código del cliente tiene que ser diferente de 0";
                        }
                        else
                        {
                            codigoCliente = ds.Tables[0].Rows[0]["CODIGO_CLIENTE_CAPTEC"].ToString();
                        }
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : CODIGO CLIENTE CAPTEC";
                        sMensajeError = "No se encontró el código del Cliente";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR BASE DATOS : CODIGO CLIENTE CAPTEC";
                    sMensajeError = "Error al obtener Codigo Cliente";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();

                sCodeError = "3";
                sEtiqueta = "EXCEPTION: CODIGO CLIENTE CAPTEC";
                sMensajeError = "Exception : Ha ocurrido un problema al obtener el Codigo del Cliente.";
                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        public void getListadoAgencias(string sCodEmpresa, out string sMensajeError, out string sEtiqueta, out string sCodeError, out List<Agencias> ListAgencias)
        {
            string sPVError, sError;
            ListAgencias = null;
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaAgengencias(sCodEmpresa, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<Agencias> agencias1 = new List<Agencias>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Agencias ag = new Agencias();
                            ag.id = ds.Tables[0].Rows[i]["ID"].ToString();
                            ag.nombre = ds.Tables[0].Rows[i]["NAME"].ToString();
                            ag.direccion = ds.Tables[0].Rows[i]["DIR"].ToString();
                            ag.telefono = ds.Tables[0].Rows[i]["TELEFONO"].ToString();
                            ag.ciudad = ds.Tables[0].Rows[i]["CIU"].ToString();
                            ag.zona = ds.Tables[0].Rows[i]["ZONA"].ToString();
                            ag.latitud = ds.Tables[0].Rows[i]["LATITUD"].ToString();
                            ag.longitud = ds.Tables[0].Rows[i]["LONGITUD"].ToString();
                            agencias1.Add(ag);
                        }
                        ListAgencias = agencias1;
                        sCodeError = "0";
                        ;
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : AGENCIAS";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR : AGENCIAS";
                    sMensajeError = "Error al ejecutar PK_SERVICIOS_WEB_TC.P_OBTENER_AGENCIAS";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sCodeError = "3";
                sEtiqueta = "Exception : OBTENER AGENCIAS";
                sMensajeError = "Ha ocurrido un error al momento de obtener el listado de Agencias.";
                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        public void getListadoAgenciasCiudad(string sCodEmpresa, string sCodigoCiudad, string sCodigoProvincia, out string sMensajeError, out string sEtiqueta, out string sCodeError, out List<Agencias> ListAgencias)
        {
            string sPVError, sError;
            ListAgencias = null;
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaAgengenciasCiudad(sCodEmpresa, sCodigoCiudad, sCodigoProvincia, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<Agencias> agencias1 = new List<Agencias>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Agencias ag = new Agencias();
                            ag.id = ds.Tables[0].Rows[i]["ID"].ToString();
                            ag.nombre = ds.Tables[0].Rows[i]["NAME"].ToString();
                            ag.direccion = ds.Tables[0].Rows[i]["DIR"].ToString();
                            ag.telefono = ds.Tables[0].Rows[i]["TELEFONO"].ToString();
                            ag.ciudad = ds.Tables[0].Rows[i]["CIU"].ToString();
                            ag.zona = ds.Tables[0].Rows[i]["ZONA"].ToString();
                            ag.latitud = ds.Tables[0].Rows[i]["LATITUD"].ToString();
                            ag.longitud = ds.Tables[0].Rows[i]["LONGITUD"].ToString();
                            agencias1.Add(ag);
                        }
                        ListAgencias = agencias1;
                        sCodeError = "0";
                        ;
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : AGENCIAS";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR : AGENCIAS";
                    sMensajeError = "Error al ejecutar PK_SERVICIOS_WEB_TC.P_OBTENER_AGENCIAS_CIUDAD";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sCodeError = "3";
                sEtiqueta = "Exception : OBTENER AGENCIAS";
                sMensajeError = "Ha ocurrido un error al momento de obtener el listado de Agencias.";
                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        public void getListadoCiudades(string sCodEmpresa, out string sMensajeError, out string sEtiqueta, out string sCodeError, out List<Ciudades> ListCiudades)
        {
            string sPVError, sError;
            ListCiudades = null;
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaCiudadesAgencias(out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<Ciudades> ciudades1 = new List<Ciudades>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Ciudades ci = new Ciudades();
                            ci.codigo = ds.Tables[0].Rows[i]["CODIGO"].ToString();
                            ci.codigo_provincia = ds.Tables[0].Rows[i]["CODIGO_PROVINCIA"].ToString();
                            ci.ciudad = ds.Tables[0].Rows[i]["CIUDAD"].ToString();
                            ciudades1.Add(ci);
                        }
                        ListCiudades = ciudades1;
                        sCodeError = "0";
                        ;
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : CIUDADES";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR : CIUDADES";
                    sMensajeError = "Error al ejecutar CONSULTAS DE CIUDADES";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sCodeError = "3";
                sEtiqueta = "Exception : OBTENER CIUDADES";
                sMensajeError = "Ha ocurrido un error al momento de obtener el listado de Ciudades.";
                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        public void getNombreCanal(string codigoCanal, out string nombreCanal, out string sMensajeError, out string sEtiqueta, out string sCodeError)
        {
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            nombreCanal = "";
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaNombreCanal(codigoCanal, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        sCodeError = "0";
                        sEtiqueta = "";
                        sMensajeError = "";
                        nombreCanal = ds.Tables[0].Rows[0]["DESCRIPCION_CANAL"].ToString();
                    }
                    else
                    {
                        sCodeError = "1";
                        sEtiqueta = "NO DATA : NOMBRE_CANAL";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR BASE DATOS : NOMBRE_CANAL";
                    sMensajeError = "Error al obtener Codigo Cliente";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sCodeError = "3";
                sEtiqueta = "EXCEPTION: NOMBRE_CANAL";
                sMensajeError = "Exception : Ha ocurrido un problema al obtener el Nombre del canal.";
                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        public void ConsultaInfoBase(string sCodigoSocio, string sCedulaConsulta, out DataSet dsDatos, out string sMensajeError, out string sEtiqueta)
        {
            string sPVError, sError;
            log.Info("CONSULTA INFO_EQUIFAX_360 - BASE_DE_DATOS => |CODIGO_SOCIO: " + sCodigoSocio + " |CEDULA: " + sCedulaConsulta + "\n");
            sEtiqueta = "";
            sMensajeError = "";
            dsDatos = null;

            try
            {
                Conexion();
                dsDatos = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).DatosConsultaEquifax(sCodigoSocio, sCedulaConsulta, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : DATOS EQUIFAX BASE";
                        sMensajeError = sPVError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS EQUIFAX BASE";
                    sMensajeError = sError;
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sEtiqueta = "Exception :  DATOS EQUIFAX BASE";
                sMensajeError = "Ha ocurrido un error al momento de consultar la información...";
                log.Error(sEtiqueta + " : \n |ERROR:" + ex + "\n" + " |Número Línea: " + linea);
            }
        }

        #region notificiones EMAIL - SMS - MARI
        public void sendMailSMSSolicitud(string email, string nombreSocio, string dispositivo, string CellPhone, string codigoSocio, string canal)
        {
            string nombreCanal = "";
            this.getNombreCanal(canal, out nombreCanal, out string sMenjaError, out string sEtiqueta, out string sCodeError);
            if (sMenjaError.Length != 0 && sEtiqueta.Length != 0)
            {
                log.Info("Error al obtener el nombre del canal" + sMenjaError);
            }

            string tipoDispositivo = "";
            if (canal == "1")
                tipoDispositivo = "el movil";
            else
                tipoDispositivo = "la maquina";

            string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");
            var subject = "SOLICITUD TARJETA DE CRÉDITO";
            var title = "TARJETAS DE CR&Eacute;DITO CREA";
            var body = //"<center>Estimado(a) socio(a): <span><b><big>" + nombreSocio + "</big></b></span></center>" +
                       //"<br>" +
                       "<p align = \"justify\" >COOPERATIVA CREA le informa que se ha registrado una <b>SOLICITUD DE TARJETA DE CR&Eacute;DITO CREA MASTERCARD</b> desde " + tipoDispositivo + "<b> " + dispositivo + "</b> con fecha <b>" + fechahora + "</b>. </p>" +
                       "<br>" +
                       "<p align = \"justify\">Un ejecutivo se pondr&aacute; en contacto con Ud. en las pr&oacute;ximas <b>48 horas.</b></p>" +
                       "<br>" +
                       "<p align = \"justify\">Si Ud. no realizo la <b>Solicitud de Tarjeta de Cr&eacute;dito</b> comuniquese inmediatamente a nuestro Contact Center: <b>07 5005500</b></p>";

            var textmessage = "CREA informa que el " + fechahora + " desde " + tipoDispositivo + " " + dispositivo + ", registra una SOLICITUD DE TARJETA DE CREDITO, si no realizo comuniquese al 07 5005500.";
            Correos.sendEmailBackgroundTC(email, subject, title, body, codigoSocio, CellPhone, textmessage, nombreSocio, false);
        }


        // ***Para enviar notificaciones por MARI
        public void sendNotificationMari(string canal, string template, string codigoSocio, string origen,
                                    List<VariablesWhatsAppMari> variables,
                                    out string sEtiqueta, out string sMensajeError)
        {
            sEtiqueta = ""; sMensajeError = "";

            clsRespNotificacionMari notificacion = new clsRespNotificacionMari();
            DatosNotificacionJSON sParametrosJSON = new DatosNotificacionJSON();

            string sURL, sTipoError, sCodigoError, sDescripcionError, sJsonRespuesta;

            //Parametros para consultar Parametro Sistema
            sParametrosJSON.canal = canal;
            sParametrosJSON.origen = origen;
            sParametrosJSON.template = template;
            sParametrosJSON.tipoBusqueda = "CODIGO_SOCIO";
            sParametrosJSON.filtro = codigoSocio;
            sParametrosJSON.celular = "";
            sParametrosJSON.listVariables = variables;

            var sJsonParametros = new JavaScriptSerializer().Serialize(sParametrosJSON);
            (new clsWSServiciosEnLinea()).sURL(out sURL);
            (new clsWSServiciosEnLinea()).ConsultaMetodoPost(sURL + "notificaciones/sendMessageWhatsappMari", sJsonParametros, out sJsonRespuesta, out sTipoError, out sCodigoError, out sDescripcionError);

            if (sCodigoError == "200")
            {
                var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsRespNotificacionMari>(sJsonRespuesta);
                sEtiqueta = sTipoError;
                sMensajeError = sDescripcionError;
            }
            else
            {
                sEtiqueta = sTipoError;
                sMensajeError = sDescripcionError;
            }
        }
        #endregion

        public clsDatosSocioEquifax getDatosSocioEquifax(string cedula, out string sMensajeError, out string sEtiqueta, out string sCodeError)
        {
            sMensajeError = "";
            sEtiqueta = "";
            sCodeError = "";
            clsDatosSocioEquifax datosSocio = null;
            try
            {
                Conexion();
                DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaDatosSocioEquifax(cedula, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        datosSocio = new clsDatosSocioEquifax();
                        sCodeError = "0";
                        sEtiqueta = "";
                        sMensajeError = "";
                        datosSocio.idConsulta = ds.Tables[0].Rows[0]["ID_CODIGO_CONSULTA"].ToString();
                        datosSocio.numeroIdConsultada = ds.Tables[0].Rows[0]["NUMERO_ID_CONSULTADA"].ToString();
                        datosSocio.tipoIdentificacion = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                        datosSocio.esSocio = ds.Tables[0].Rows[0]["ES_SOCIO"].ToString();
                        datosSocio.fechaConsulta = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy");
                        datosSocio.codigoCanal = ds.Tables[0].Rows[0]["CODIGO_CANAL"].ToString();
                        datosSocio.canal = ds.Tables[0].Rows[0]["CANAL"].ToString();
                        datosSocio.resultadoEvaluacion = int.Parse(ds.Tables[0].Rows[0]["RESULTADOEVALUACION"].ToString());
                        datosSocio.modelo = ds.Tables[0].Rows[0]["MODELO"].ToString();
                        datosSocio.segmentacion = ds.Tables[0].Rows[0]["SEGMENTACION"].ToString();
                        datosSocio.tipoProducto = ds.Tables[0].Rows[0]["TIPODEPRODUCTO"].ToString();
                        datosSocio.capacidadPago = ds.Tables[0].Rows[0]["CAPACIDADDEPAGO"].ToString();
                        datosSocio.cupoAprobado = ds.Tables[0].Rows[0]["CUPOAPROBADO"].ToString();
                    }
                    else
                    {
                        sCodeError = "EMPTY";
                        sEtiqueta = "NO DATA : DATOS_SOCIO_EQUIFAX";
                        sMensajeError = "No se encontraron resultados";
                    }
                }
                else
                {
                    sCodeError = "2";
                    sEtiqueta = "ERROR BASE DATOS : DATOS_SOCIO_EQUIFAX";
                    sMensajeError = "Error al obtener Datos del Socio";
                    log.Error(sEtiqueta + " ==> " + sError);
                }
                return datosSocio;
            }
            catch (Exception ex)
            {
                sCodeError = "3";
                sEtiqueta = "EXCEPTION: DATOS_SOCIO_EQUIFAX";
                sMensajeError = "Exception : Ha ocurrido un problema al obtener los Datos del Socio.";
                log.Info(sEtiqueta + " : " + sMensajeError + "\n" + ex);
                return null;
            }
        }

        public string getTipoCanal(string codCanal)
        {
            string tipoCanal;
            if (codCanal == "1")
                tipoCanal = "CREA movil";
            else
                tipoCanal = "CREA virtual";

            return tipoCanal;
        }
    }
}
