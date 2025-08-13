using CapaConsultas;
using CapaDatos;
using CapaDatosDocumentos;
using CapaDeDatosCredito;
using CapaModelo;
using CapaProductosSmart;
using CapaProductosSmart.Modelos;
using CapaSeguridades;
using CapaSeguridadesAPI;
using CapaTransferencias;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net.Mime;
using System.Text;
using System.Web;

/// <summary>
/// Descripción breve de RecursosSmart
/// </summary>
public class RecursosSmart
{
    private Sesion _session;
    //***************************Conexion************************************    
    string[] datosConexionBD = new string[3];
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public RecursosSmart()
    {
        _session = GetSession();
    }


    private Sesion GetSession()
    {
        var recursosJWT = new RecursosJWT();
        return recursosJWT.ObtenerDatosJWT();
    }

    public clsRespuestasJSON RealizarOrdenRetiro(string sNumCuenta, string sCodSocio, string sCodProd,
                                           string sCodActFinan, string sCodTransa, string sCodConcepto, string sTotalTransa,
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, string sLugarTransa)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, sNumAutoriza, mensajeError;

        //Desencriptar variables        
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);

        try
        {
            if (sLugarTransa != "VENTANILLA" && sLugarTransa != "ATM")
            {
                mensajeError = "Estimado socio, no se pudo obtener el lugar de la transaccion. Por favor intente nuevamente.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = mensajeError
                });

                sRespuesta.CodigoError = "2";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }

            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.GrabarOrdenRetiro(sLugarTransa, out sNumAutoriza, numCuenta, sCodSocio, sCodProd,
                                            sCodActFinan, "2", "10", sTotalTransa,
                                            sMoviObservacion, sNomBenefi, sCedulaBenefi, sEstado,
                                            sDispositivo, sLatitud, sLongitud, sPlataforma.ToUpper(), sIdDispositivo, sCelular, sEmail,
                                            out sPVError, out sError);

            if (sError.Trim().Length == 0 && r)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = sNumAutoriza;

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al realizar orden de retiro V2.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al realizar orden de retiro V2.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar orden de retiro V2.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    public clsRespuestasJSON RealizarOrdenRetiroV3(string sNumCuenta, string sCodSocio, string sCodProd,
                                           string sCodActFinan, string sTotalTransa,
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, string sLugarTransa)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, sNumAutoriza, mensajeError;

        //Desencriptar variables        
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);

        try
        {
            if (sLugarTransa != "VENTANILLA" && sLugarTransa != "ATM")
            {
                mensajeError = "Estimado socio, no se pudo obtener el lugar de la transaccion. Por favor intente nuevamente.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = mensajeError
                });

                sRespuesta.CodigoError = "2";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }

            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.GrabarOrdenRetiro(sLugarTransa, out sNumAutoriza, numCuenta, sCodSocio, sCodProd,
                                            sCodActFinan, "2", "10", sTotalTransa,
                                            sMoviObservacion, sNomBenefi, sCedulaBenefi, sEstado,
                                            sDispositivo, sLatitud, sLongitud, sPlataforma.ToUpper(), sIdDispositivo, sCelular, sEmail,
                                            out sPVError, out sError);

            if (sError.Trim().Length == 0 && r)
            {
                if (sPVError.Trim().Length == 0)
                {
                    string mensajeVentanilla = "Estimado socio, el número de autorización generado debe ser entregado al cajero de la cooperativa para ejecutar su transacción.";
                    string tiempoVentanilla = "El tiempo máximo de validez del número de autorización es de 1 día, considere por favor los horarios de atención en nuestras oficinas.";

                    string mensajeATM = "Estimado socio, el número de autorización generado debe ser ingresado en un cajero automático de la cooperativa para ejecutar su transacción.";
                    string tiempoATM = "El tiempo máximo de validez del número de autorización es de 1 día.";

                    string mensajeComprob = "";
                    string mensajeTiempo = "";
                    if (sLugarTransa == "VENTANILLA")
                    {
                        mensajeComprob = mensajeVentanilla;
                        mensajeTiempo = tiempoVentanilla;
                    }

                    if (sLugarTransa == "ATM")
                    {
                        mensajeComprob = mensajeATM;
                        mensajeTiempo = tiempoATM;
                    }

                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = sNumAutoriza + "|||" + mensajeComprob + "|||" + mensajeTiempo;

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al realizar orden de retiro V3.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al realizar orden de retiro V3.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar orden de retiro V3.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    public clsRespuestasJSON ValidarCupoATMRetiroSmart(string sCodigoSocio, string sValorRetiro)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError, mensajeError, codSocio;
        codSocio = clsEncriptacion.DecryptStringAES(sCodigoSocio);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.ValidarCupoATM(codSocio, sValorRetiro, out sError);

            if (sError.Length == 0)
            {
                string codigoProceso = ds.Tables[0].Rows[0]["CodigoProceso"].ToString();
                string mensaje = ds.Tables[0].Rows[0]["Mensaje"].ToString();

                sRespuesta.CodigoError = codigoProceso == "00" ? "0" : codigoProceso;
                sRespuesta.DescripcionError = mensaje;
                sRespuesta.TipoError = "";
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar cupo SPI.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            }

            return sRespuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar cupo SPI.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = mensajeError;
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            return sRespuesta;
        }
    }

    public clsSmartJSON<List<AyudasSmart>> InfoAyudasSmart()
    {
        clsSmartJSON<List<AyudasSmart>> resp = new clsSmartJSON<List<AyudasSmart>>();
        clsRespuestasJSON errores = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string mensajeError;

        try
        {
            string sError = "";
            Conexion();
            var proc = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.CargarDatosSql("select * from conf_ayudas_smart_app order by codigo_ayuda", out sError);

            if (sError.Length == 0)
            {
                var ayudas = new List<AyudasSmart>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    ayudas.Add(new AyudasSmart
                    {
                        id = ds.Tables[0].Rows[i]["codigo_ayuda"].ToString(),
                        descripcion = ds.Tables[0].Rows[i]["mensaje"].ToString()
                    });
                }
                resp.sPayload = ayudas;
                return resp;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al cargar ayudas smart.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errores.CodigoError = "1";
                errores.DescripcionError = mensajeError;
                errores.TipoError = "ERROR AL CARGAR AYUDAS SMART";
                resp.sRespuesta = errores;
                return resp;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al cargar ayudas smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            errores.CodigoError = "1";
            errores.DescripcionError = mensajeError;
            errores.TipoError = "ERROR AL CARGAR AYUDAS SMART";
            resp.sRespuesta = errores;
            return resp;
        }

    }

    public clsSmartJSON<ConfiguracionDPF> ConfiguracionDPFSmart(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        clsSmartJSON<ConfiguracionDPF> sConfig = new clsSmartJSON<ConfiguracionDPF>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, sPVError;

        try
        {
            Conexion();
            clsDPFSmart consultas = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consultas.Configuracion(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows[0]["CAPITAL_MINIMO"].ToString().Length == 0 ||
                        ds.Tables[0].Rows[0]["CAPITAL_MAXIMO"].ToString().Length == 0 ||
                        ds.Tables[0].Rows[0]["PLAZO_MINIMO"].ToString().Length == 0 ||
                        ds.Tables[0].Rows[0]["PLAZO_MAXIMO"].ToString().Length == 0 ||
                        ds.Tables[0].Rows[0]["FRECUENCIA_PAGO"].ToString().Length == 0 ||
                        ds.Tables[0].Rows[0]["ACTIVIDAD_FINANCIERA"].ToString().Length == 0 ||
                        ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString().Length == 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = "No se ha cargado la configuración del producto";
                        sRespuesta.TipoError = "ERROR BASE DE INFORMACION";

                        sConfig.sRespuesta = sRespuesta;

                        return sConfig;
                    }

                    ConfiguracionDPF payload = new ConfiguracionDPF()
                    {
                        capital_minimo = ds.Tables[0].Rows[0]["CAPITAL_MINIMO"].ToString(),
                        capital_maximo = ds.Tables[0].Rows[0]["CAPITAL_MAXIMO"].ToString(),
                        plazo_minimo = ds.Tables[0].Rows[0]["PLAZO_MINIMO"].ToString(),
                        plazo_maximo = ds.Tables[0].Rows[0]["PLAZO_MAXIMO"].ToString(),
                        frecuencia_pago = ds.Tables[0].Rows[0]["FRECUENCIA_PAGO"].ToString(),
                        actividad_financiera = ds.Tables[0].Rows[0]["ACTIVIDAD_FINANCIERA"].ToString(),
                        codigo_producto = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString(),
                        codigo_usuario = ds.Tables[0].Rows[0]["CODIGO_USUARIO"].ToString()
                    };

                    sConfig.sPayload = payload;
                    sConfig.sRespuesta = sRespuesta;
                    return sConfig;
                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sPVError: CARGAR CONFIGURACION DPF SMART",
                    sPVError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar configuracion DPF SMART.";
                    sRespuesta.TipoError = "ERROR BASE DE INFORMACION";

                    sConfig.sRespuesta = sRespuesta;

                    return sConfig;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR CONFIGURACION DPF SMART",
                    sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar configuracion DPF SMART.";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";

                sConfig.sRespuesta = sRespuesta;

                return sConfig;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR CONFIGURACION DPF SMART",
                    sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar configuracion DPF SMART.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sConfig.sRespuesta = sRespuesta;

            return sConfig;
        }
    }

    public clsSmartJSON<List<FrecuenciaPagoDPF>> CargarFrecuenciaPagoDPF(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        clsSmartJSON<List<FrecuenciaPagoDPF>> sFrecuencia = new clsSmartJSON<List<FrecuenciaPagoDPF>>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        List<FrecuenciaPagoDPF> frecuencias = new List<FrecuenciaPagoDPF>();

        string sError;

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.CargarActividadProductoEmpresa("1", "1", out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[1].Rows.Count != 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        frecuencias.Add(new FrecuenciaPagoDPF()
                        {
                            codigo = ds.Tables[1].Rows[i]["codigo"].ToString(),
                            descripcion = ds.Tables[1].Rows[i]["descripcion"].ToString()
                        });
                    }

                    sFrecuencia.sPayload = frecuencias;
                    sFrecuencia.sRespuesta = sRespuesta;
                    return sFrecuencia;
                }
                else
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "No se encuentra configurado la frecuencia de pago...";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";

                    sFrecuencia.sRespuesta = sRespuesta;

                    return sFrecuencia;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR FRECUENCIA PAGO DPF SMART",
                    sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar la frecuencia de pago.";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";

                sFrecuencia.sRespuesta = sRespuesta;

                return sFrecuencia;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR FRECUENCIA PAGO DPF SMART",
                    sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar la frecuencia de pago.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sFrecuencia.sRespuesta = sRespuesta;

            return sFrecuencia;
        }
    }

    public clsSmartJSON<List<PorcentajeImpRetencionDPF>> CargarPorcentajeImpRetDPF(string sCodigoSocio, string sDispositivo, string sPlataforma)
    {
        clsSmartJSON<List<PorcentajeImpRetencionDPF>> sPorcentaje = new clsSmartJSON<List<PorcentajeImpRetencionDPF>>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        List<PorcentajeImpRetencionDPF> porcentajes = new List<PorcentajeImpRetencionDPF>();
        string sError = "";

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.PorcentajeImpRenta(out sError);

            if (sError.Length == 0)
            {

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    porcentajes.Add(new PorcentajeImpRetencionDPF()
                    {
                        descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                        porcentaje = ds.Tables[0].Rows[i]["PORCENTAJE"].ToString()
                    });
                }

                sPorcentaje.sRespuesta = sRespuesta;
                sPorcentaje.sPayload = porcentajes;
                return sPorcentaje;
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR PORCENTAJE IMPUESTO RENDIMIENTO DPF SMART",
                    sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar la informacion.";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";

                sPorcentaje.sRespuesta = sRespuesta;

                return sPorcentaje;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR PORCENTAJE IMPUESTO RENDIMIENTO DPF SMART",
                    sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al recuperar la informacion.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sPorcentaje.sRespuesta = sRespuesta;

            return sPorcentaje;
        }
    }

    public clsSmartJSON<DatosSociosDPF> CargarDatosSociosDPF(string sCodigoSocio, string sDispositivo, string sPlataforma)
    {
        // sCodigoSocio desencriptado;
        string sNombre, sId, OutEsFinanciera, sOUTTipoPoliza, sOUTUsuariosAsesor;

        clsSmartJSON<DatosSociosDPF> sDatos = new clsSmartJSON<DatosSociosDPF>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };

        string sError, sPVError;

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.Cargar_Cuenta_Socio_Certificados("1", "1", sCodigoSocio, "3", out sNombre, out sId, out OutEsFinanciera,
                out sOUTTipoPoliza, out sOUTUsuariosAsesor, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    string sPorcentajeSeleccionado = "";
                    string sTipoPersona = ds.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();

                    if (sTipoPersona.Trim().Equals("2"))
                    {
                        if (OutEsFinanciera == "S")
                        {
                            sPorcentajeSeleccionado = "1";
                        }
                        else
                        {
                            sPorcentajeSeleccionado = "2";
                        }
                    }
                    else
                    {
                        sPorcentajeSeleccionado = "2";
                    }

                    sDatos.sPayload = new DatosSociosDPF()
                    {
                        usuarios_asesor = sOUTUsuariosAsesor,
                        tipo_persona = sTipoPersona,
                        es_financiera = OutEsFinanciera,
                        porcentaje_seleccionado = sPorcentajeSeleccionado
                    };

                    sDatos.sRespuesta = sRespuesta;
                    return sDatos;

                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sPVError: CARGAR DATOS SOCIO DPF SMART",
                    sPVError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "Ha ocurrido un problema al recuperar la informacion.";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";

                    sDatos.sRespuesta = sRespuesta;
                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR DATOS SOCIO DPF SMART",
                    sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un problema al recuperar la informacion.";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR DATOS SOCIO DPF SMART",
                    sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un problema al recuperar la informacion.";
            sRespuesta.TipoError = "Ha ocurrido un problema al recuperar la informacion.";

            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<List<ParentescoDPF>> CargarParentescos(string sCodigoSocio, string sDispositivo, string sPlataforma)
    {
        clsSmartJSON<List<ParentescoDPF>> sDatos = new clsSmartJSON<List<ParentescoDPF>>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        List<ParentescoDPF> parentescos = new List<ParentescoDPF>();
        string sError = "";

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.CargarDatosP_PARENTESCO(out sError);

            if (sError.Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    parentescos.Add(new ParentescoDPF()
                    {
                        codigo_parentesco = ds.Tables[0].Rows[i]["codigo_parentesco"].ToString(),
                        descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString()
                    });
                }

                sDatos.sPayload = parentescos;
                sDatos.sRespuesta = sRespuesta;
                return sDatos;
            }
            else
            {

                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR PARENTESCOS DPF SMART",
                sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un problema al recuperar la informacion.";
                sRespuesta.TipoError = "ERROR DE BASES DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR PARENTESCOS DPF SMART",
                    sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un problema al recuperar la informacion.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<CertificadoParametrosDPF> CargarCertificadoDPF(string numeroCuenta, string cproductoCO, string actividad, string codigoProducto, string codigoUsuario,
        string capital, string plazoDias, string codigoFrecuenciaPago, string codigoProcentaje, string codigoSocio, string sPlataforma, string sDispositivo)
    {
        clsSmartJSON<CertificadoParametrosDPF> sDatos = new clsSmartJSON<CertificadoParametrosDPF>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, mensaje = "";
        System.Collections.ArrayList arr = new System.Collections.ArrayList();
        if (numeroCuenta != null)
        {
            this.ValidarEdadPlazoSocio(numeroCuenta, cproductoCO, plazoDias, codigoSocio, sDispositivo, sPlataforma, out mensaje);
        }

        if (mensaje.Length != 0)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "Validacion EDAD";
            sRespuesta.DescripcionError = mensaje;
            sDatos.sRespuesta = sRespuesta;
            return sDatos;
        }

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.CargarP_Certificados_Parametros("1", actividad, "1", codigoProducto, "1", codigoUsuario,
                capital, plazoDias, codigoFrecuenciaPago, codigoProcentaje, codigoSocio, out arr, out sError);

            if (sError.Length == 0)
            {
                string fechaVence = arr[7].ToString().Substring(3, 2) + "/" + arr[7].ToString().Substring(0, 2) + "/" + arr[7].ToString().Substring(6, 4);

                #region//--Se valida el dia de vencimiento. Tiene que ser mayor al 20 de cada mes. REQ #4257
                string[] arrFechaVencimiento = fechaVence.Split('/');

                int diaVencimiento = int.Parse(arrFechaVencimiento[0]);
                //if (diaVencimiento == 21 || diaVencimiento == 22 || diaVencimiento == 23 || diaVencimiento == 24 || diaVencimiento == 25 ||
                //    diaVencimiento == 26 || diaVencimiento == 27 || diaVencimiento == 28 || diaVencimiento == 29 || diaVencimiento == 30 ||
                //    diaVencimiento == 31)
                //{
                if (diaVencimiento > 20 && diaVencimiento <= 31)
                {
                    string msgError = String.Format("Estimado socio no puede realizar DPF con fecha de vencimiento: {0}. Por favor incremente o disminuya los días plazo.", fechaVence);

                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = msgError;
                    sRespuesta.TipoError = "VALIDACION FVENCIMIENTO";

                    sDatos.sRespuesta = sRespuesta;

                    return sDatos;
                }
                #endregion

                sDatos.sPayload = new CertificadoParametrosDPF()
                {
                    retencion = arr[1].ToString(),
                    tasa_interes = arr[2].ToString(),
                    total_interes = arr[3].ToString(),
                    total_interes_mensual = arr[4].ToString(),
                    total_ret_imp_pago_int = arr[5].ToString(),
                    total = arr[6].ToString(),
                    fecha_vencimiento = fechaVence,
                    dia = arr[8].ToString(),
                    fecha_captacion = System.DateTime.Now.ToString()
                };

                sDatos.sRespuesta = sRespuesta;
                return sDatos;
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(codigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR CERTIFICADO DPF SMART",
                    sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un problema al generar la informacion.";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(codigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR CERTIFICADO DPF SMART",
                    sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un problema al generar la informacion.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<string> GenerarDPFSmart(string sSucursal, string sCodigoActFinan, string sCodigoProductoDPF,
        string sCodigoSocio, string sCuentaOrigen, string sCodigoUsuario, decimal sCapital, int sDiasPlazo, decimal sTasaInteres,
        string sTieneRet, string sFrecuenciaPago, string sCodigoReferencia, string sCodigoPorcentaje, string sNombreBenefi,
        string sCedulaBenefi, string sParentescoBenefi, string sCodParentescoBenefi, string sTipoBeneficiario, string sPlataforma,
        string sDispositivo, string sCodigoProducto, string sOficialAsesor)
    {
        clsSmartJSON<string> sDatos = new clsSmartJSON<string>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, sPVError, sDevCodigoPlazo, sDebNumCert;

        string oficialAsesor = "";

        if (sOficialAsesor != null) oficialAsesor = sOficialAsesor;

        string paramsEnviados = "sSucursal: " + sSucursal + " ";
        paramsEnviados += "sCodigoActFinan: " + sCodigoActFinan + " ";
        paramsEnviados += "sCodigoProductoDPF: " + sCodigoProductoDPF + " ";
        paramsEnviados += "sCuentaOrigen: " + sCuentaOrigen + " ";
        paramsEnviados += "sCodigoUsuario: " + sCodigoUsuario + " ";
        paramsEnviados += "sCapital: " + sCapital + " ";
        paramsEnviados += "sDiasPlazo: " + sDiasPlazo + " ";
        paramsEnviados += "sTasaInteres: " + sTasaInteres + " ";
        paramsEnviados += "sFrecuenciaPago: " + sFrecuenciaPago + " ";
        paramsEnviados += "sCodigoReferencia: " + sCodigoReferencia + " ";
        paramsEnviados += "sCodigoPorcentaje: " + sCodigoPorcentaje + " ";
        paramsEnviados += "sNombreBenefi: " + sNombreBenefi + " ";
        paramsEnviados += "sCedulaBenefi: " + sCedulaBenefi + " ";
        paramsEnviados += "sParentescoBenefi: " + sParentescoBenefi + " ";
        paramsEnviados += "sCodParentescoBenefi: " + sCodParentescoBenefi + " ";
        paramsEnviados += "sTipoBeneficiario: " + sTipoBeneficiario + " ";
        paramsEnviados += "sCodigoProducto: " + sCodigoProducto + " ";
        paramsEnviados += "sOficialAsesor: " + oficialAsesor + " ";

        try
        {
            #region DATABLE
            DataTable dtBene = null;
            if (sTipoBeneficiario == "1")
            {
                dtBene = new DataTable("Beneficiarios");

                dtBene.Columns.Add("nombres");
                dtBene.Columns.Add("cedula");
                dtBene.Columns.Add("parentesco");
                dtBene.Columns.Add("cod_parentesco");

                DataRow dw = dtBene.NewRow();

                dw["nombres"] = sNombreBenefi;
                dw["cedula"] = sCedulaBenefi;
                dw["parentesco"] = sParentescoBenefi;
                dw["cod_parentesco"] = sCodParentescoBenefi;

                dtBene.Rows.Add(dw);
            }
            #endregion

            bool presentarError = false;

            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarDpfTemp = smart.GrabarCertLargoPlazoTemporal("1", sSucursal, "1", "1", sCodigoActFinan, sCodigoProductoDPF,
            "1", sCodigoSocio, sCuentaOrigen, sCodigoUsuario, sCapital, sDiasPlazo, sTasaInteres, sTasaInteres, sTieneRet, "N",
            sFrecuenciaPago, "APP", sCodigoReferencia, sCodigoPorcentaje, "1", "0", dtBene, "", "", sTipoBeneficiario, "DPF_SMART", sPlataforma,
            sDispositivo, sCodigoProducto, out sDevCodigoPlazo, out sDebNumCert, out sPVError, out sError, out presentarError);

            if (grabarDpfTemp && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    string sDocumentoFirmado = "";
                    clsDocumentosDPFSmart docs = new clsDocumentosDPFSmart();
                    docs.GenerarDocumentoQr(sCodigoSocio, sDevCodigoPlazo, sDispositivo, out sDocumentoFirmado, out sRespuesta);

                    if (sRespuesta.CodigoError != "0")
                    {
                        Conexion();
                        smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        smart.GuardarMensajesErrorDPF(sDevCodigoPlazo, sRespuesta.DescripcionError, sRespuesta.TipoError, out sPVError, out sError);

                        sRespuesta.DescripcionError = "Ha ocurrido un error al momento de generar el DPF. Por favor intentelo mas tarde...";
                        sDatos.sRespuesta = sRespuesta;
                        return sDatos;
                    }

                    Conexion();
                    smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    bool grabarDpf = smart.GrabarCertificadoLargoPlazo("1", sSucursal, "1", "1", sCodigoActFinan, sCodigoProductoDPF, "1", sCodigoSocio,
                        sCodigoProducto, sCuentaOrigen, sCodigoUsuario, sCapital, sDiasPlazo, sTasaInteres, sTasaInteres, sTieneRet, "N", sFrecuenciaPago,
                        "APP", sCodigoReferencia, sCodigoPorcentaje, "0", "", "1", "0", dtBene, null, sDevCodigoPlazo, sDebNumCert, sTipoBeneficiario, out sPVError, out sError);

                    if (sError.Length == 0)
                    {
                        if (sPVError.Length == 0)
                        {

                            //-----------------------------------------------

                            DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodigoSocio, "3", out sPVError, out sError);
                            if (sError.Length == 0)
                            {
                                if (sPVError.Length != 0)
                                {
                                    sPVError = sPVError.Replace("\"", "-");
                                    sPVError = sPVError.Replace("/", "-");
                                    sPVError = sPVError.Replace("\n", "-");

                                    sRespuesta.CodigoError = "2";
                                    sRespuesta.DescripcionError = sPVError;
                                    sRespuesta.TipoError = "MENSAJE BD : OBTENER LOS DATOS PARA MAIL";
                                }
                            }
                            else
                            {
                                sError = sError.Replace("\"", "-");
                                sError = sError.Replace("/", "-");
                                sError = sError.Replace("\n", "-");

                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = sCodigoSocio,
                                    Forma = "DPF SMART",
                                    Mensaje = sPVError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });
                            }

                            string sEmail;
                            try
                            {
                                sEmail = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["email"].ToString());
                            }
                            catch (Exception ex)
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = sCodigoSocio,
                                    Forma = "DPF SMART",
                                    Mensaje = sPVError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });
                            }

                            string sAsunto, sEmailCorreo, sCuerpo;
                            // Proceso de envio de correo EMAIL
                            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                            clsFondoSmart smart2 = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            DataSet dsDatosEmail = smart2.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=20", out sError);
                            if (sError.Length == 0)
                            {
                                if (dsDatosEmail.Tables[0].Rows.Count == 0)
                                {
                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = sCodigoSocio,
                                        Forma = "DPF SMART",
                                        Mensaje = sPVError,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = sPVError
                                    });
                                }
                            }
                            else
                            {

                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = sCodigoSocio,
                                    Forma = "DPF SMART",
                                    Mensaje = sPVError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });
                            }

                            sAsunto = "Contrato DPF Smart";

                            sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("encabezado", dsDatosEmail.Tables[0].Rows[0]["imagen_encabezado_empresa"].ToString());
                            sCuerpo = sCuerpo.Replace("pagina_web", dsDatosEmail.Tables[0].Rows[0]["pagina_web"].ToString());
                            sCuerpo = sCuerpo.Replace("email_contactenos", dsDatosEmail.Tables[0].Rows[0]["email_contactenos"].ToString());
                            sCuerpo = sCuerpo.Replace("pv_titulo", "Contrato DPF Smart");
                            sEmailCorreo = ds.Tables[0].Rows[0]["EMAIL"].ToString();

                            var notificacionApp = new NotificacionEmailContrato();
                            // Correo para socio y productosmart@crea.fin.ec
                            notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "dpfsmart@crea.fin.ec,dpfsmart_backup@crea.fin.ec," + sEmailCorreo,
                                                       dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                                       dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Contrato DPF Smart",
                                                       sCuerpo, sDocumentoFirmado, out sPVError, @"DPF_" + sDevCodigoPlazo + ".pdf");


                            // Auditoria de envio de correo
                            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                            var ahorroSmart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            ahorroSmart.GrabarAuditoriaEnvioCorreo(sEmailCorreo, sAsunto, "Generación Contrato DPF Smart", sCuerpo, "20", out sPVError, out sError);


                            //***** Registro de ofcial ******
                            if (oficialAsesor != "") this.registroOficialAsesor(oficialAsesor, "DPF_SMART", sDevCodigoPlazo, sCapital, "", sPlataforma, sCodigoSocio, "1", sDiasPlazo, sTasaInteres, sCuentaOrigen);

                            sDatos.sPayload = sDocumentoFirmado;
                            sRespuesta.DescripcionError = "El certificado se genero exitosamente con el número: " + sDevCodigoPlazo;
                            sDatos.sRespuesta = sRespuesta;
                            return sDatos;
                        }
                        else
                        {
                            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sPVError: GENERAR DPF SMART",
                            paramsEnviados + " " + sPVError, sDispositivo, sPlataforma);

                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al generar el DPF. Por favor intentelo mas tarde.";
                            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                            sDatos.sRespuesta = sRespuesta;

                            return sDatos;
                        }
                    }
                    else
                    {
                        AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: GENERAR DPF SMART",
                            paramsEnviados + " " + sError, sDispositivo, sPlataforma);

                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al generar el DPF. Por favor intentelo mas tarde.";
                        sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                        sDatos.sRespuesta = sRespuesta;

                        return sDatos;
                    }
                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sPVError: GENERAR DPF SMART",
                    paramsEnviados + " " + sPVError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = presentarError ? sPVError
                        : "Ha ocurrido un inconveniente al generar el DPF. Por favor intentelo mas tarde.";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";

                    sDatos.sRespuesta = sRespuesta;

                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: GENERAR DPF SMART",
                    paramsEnviados + " " + sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al generar el DPF. Por favor intentelo mas tarde.";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: GENERAR DPF SMART",
                    paramsEnviados + " " + sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al generar el DPF. Por favor intentelo mas tarde.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<List<DatosDocumentosDPF>> DatosDocumentosFirmadosDPF(string sCodigoSocio, string sFechaIncial, string sFechaFinal, string sEstado, string sDispositivo,
        string sPlataforma)
    {
        clsSmartJSON<List<DatosDocumentosDPF>> sDatos = new clsSmartJSON<List<DatosDocumentosDPF>>();
        List<DatosDocumentosDPF> sDatosDocumentosFirmados = new List<DatosDocumentosDPF>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, sPVError;

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.DocumentosSociosFirmaDigitalDPF(sCodigoSocio, sFechaIncial, sFechaFinal, sEstado, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        sDatosDocumentosFirmados.Add(new DatosDocumentosDPF()
                        {
                            codigo_plazo = ds.Tables[0].Rows[i]["CODIGO_PLAZO"].ToString(),
                            capital = ds.Tables[0].Rows[i]["CAPITAL"].ToString(),
                            tasa_interes = ds.Tables[0].Rows[i]["TASA_INTERES"].ToString(),
                            dias_plazo = ds.Tables[0].Rows[i]["DIASPLAZO"].ToString(),
                            interes = ds.Tables[0].Rows[i]["INTERES"].ToString(),
                            total = ds.Tables[0].Rows[i]["TOTAL"].ToString(),
                            fecha_captacion = ds.Tables[0].Rows[i]["FECHA_CAPTACION"].ToString(),
                            fecha_vencimiento = ds.Tables[0].Rows[i]["FECHA_VENCIMIENTO"].ToString(),
                            retencion_imp_renta = ds.Tables[0].Rows[i]["RETENCION_IMP_RENTA"].ToString(),
                            forma_pago_interes = ds.Tables[0].Rows[i]["FORMA_PAGO_INTERES"].ToString()
                        });
                    }

                    sDatos.sPayload = sDatosDocumentosFirmados;
                    sDatos.sRespuesta = sRespuesta;

                    return sDatos;
                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "sPVError: CARGAR DATOS DOCUMENTOS DPF",
                    sPVError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al obtener los documentos DPF.";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                    sDatos.sRespuesta = sRespuesta;

                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "sError: CARGAR DATOS DOCUMENTOS DPF",
                sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al obtener los documentos DPF.";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "Excepcion: CARGAR DATOS DOCUMENTOS DPF",
                sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al obtener los documentos DPF.";
            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<List<RequisitosDPF>> CargarRequisitosDPF(string sCodigoSocio, string sDispositivo, string sPlataforma)
    {
        clsSmartJSON<List<RequisitosDPF>> sDatos = new clsSmartJSON<List<RequisitosDPF>>();
        List<RequisitosDPF> sPayload = new List<RequisitosDPF>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, sPVError;

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.CargarRequisitosDPF(sCodigoSocio, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        sPayload.Add(new RequisitosDPF()
                        {
                            codigo = ds.Tables[0].Rows[i]["CODIGO_REQUISITO"].ToString(),
                            descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            cumple = ds.Tables[0].Rows[i]["CUMPLE"].ToString(),
                            mensaje = ds.Tables[0].Rows[i]["MENSAJE"].ToString(),
                            mostrar_pantalla = ds.Tables[0].Rows[i]["MOSTRAR_PANTALLA"].ToString()
                        });
                    }

                    sDatos.sPayload = sPayload;
                    sDatos.sRespuesta = sRespuesta;
                    return sDatos;
                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sPVError: CARGAR REQUISITOS DPF",
                    sPVError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "Ha ocurrido un error al obtener requisitos DPF.";
                    sDatos.sRespuesta = sRespuesta;

                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: CARGAR REQUISITOS DPF",
                sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un error al obtener requisitos DPF.";
                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: CARGAR REQUISITOS DPF",
                sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un error al obtener requisitos DPF.";
            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<string> ObtenerDocumentoFirmadoDPF(string sCodigoSocio, string sNumeroDpf, string sCodigoDocumento, string sDispositivo, string sPlataforma)
    {
        clsSmartJSON<string> sDatos = new clsSmartJSON<string>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, sPVError;

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.CargarDocumentoDPF(sNumeroDpf, sCodigoDocumento, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        clsDocumentosDPFSmart doc = new clsDocumentosDPFSmart();
                        sDatos.sPayload = ds.Tables[0].Rows[0]["documento"].ToString();
                        sDatos.sRespuesta = sRespuesta;
                        return sDatos;
                    }
                    else
                    {
                        AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "sPVError: OBTENER DOCUMENTOS DPF",
                        sError, sDispositivo, sPlataforma);

                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = "No se ha podido obtener el documento.";

                        sDatos.sRespuesta = sRespuesta;
                        return sDatos;
                    }

                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "sPVError: OBTENER DOCUMENTOS DPF",
                    sError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los documentos DPF.";

                    sDatos.sRespuesta = sRespuesta;
                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "sError: OBTENER DOCUMENTOS DPF",
                sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los documentos DPF.";

                sDatos.sRespuesta = sRespuesta;
                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "Excepcion: OBTENER DOCUMENTOS DPF",
                sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los documentos DPF.";
            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsSmartJSON<string> ObtenerContratoAhorroSmart(string sCodigoSocio, string sCapital, string sNumeroCuenta, string sPlazoDias, string sDispositivo, string sPlataforma)
    {
        clsSmartJSON<string> sDatos = new clsSmartJSON<string>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string sError, sPVError;

        try
        {
            decimal capital = Convert.ToDecimal(sCapital.Replace(".", ","));
            string capitalLetras = Utilities.ConvertNumbersToLetters(capital);

            Conexion();
            clsAhorroSmart smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.GenerarContratoAhorroSmart(sCodigoSocio, sNumeroCuenta, sCapital, capitalLetras, sPlazoDias, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        sDatos.sPayload = ds.Tables[0].Rows[0]["contrato"].ToString();
                    }

                    sDatos.sRespuesta = sRespuesta;
                    return sDatos;
                }
                else
                {
                    AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "sPVError: OBTENER CONTRATO AHORRO SMART",
                    sPVError, sDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "Ha ocurrido un error al generar el contrato de AHORRO SMART.";
                    sDatos.sRespuesta = sRespuesta;
                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "sError: OBTENER CONTRATO AHORRO SMART",
                sError, sDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un error al generar el contrato de AHORRO SMART.";
                sDatos.sRespuesta = sRespuesta;
                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "Excepcion: OBTENER CONTRATO AHORRO SMART",
                sError, sDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un error al generar el contrato de AHORRO SMART.";
            sDatos.sRespuesta = sRespuesta;
            return sDatos;
        }
    }

    public clsRespuestasJSON<string> ObtenerVideoTutorial(int codigoVideoTutorial, string tipoPlataforma)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        string sPVError, sError;

        try
        {
            Conexion();
            clsConfiguracionWeb config = new clsConfiguracionWeb(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string url = config.ObtenerUrlVideoTutorial(codigoVideoTutorial, tipoPlataforma, out sPVError, out sError);

            if (sError.Length != 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sPayload = url;
            return respuesta;

        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception: Ha ocurrido un error al momento de obtener video tutorial.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = tipoPlataforma,
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CONTRATO AHORRO PROGRAMADO SMART"
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    private void ValidarEdadPlazoSocio(string numerCuenta, string codigoProducto, string diasPlazo, string sCodigoSocio, string sDispositivo, string sPlataforma, out string mensaje)
    {
        mensaje = "";
        System.Collections.ArrayList arr = new System.Collections.ArrayList();
        string sError, sPVError, dias, edad;

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = smart.ValidarEdadPlazoSocio(numerCuenta, codigoProducto, diasPlazo, out dias, out edad, out sPVError, out sError);

            if (sError.Length == 0)
            {

                if (edad == "OK")
                {
                    mensaje = "";
                    return;
                }

                if (edad == "NO")
                {
                    if (int.Parse(dias) > 31)
                    {
                        mensaje = sPVError;
                        return;
                    }
                    else
                    {
                        mensaje = "No dispone el plazo mínimo para crear un DPF.";
                        return;
                    }

                }
            }
            else
            {
                mensaje = "Ocurrio un error intente nuevamente.";
                AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "sError:  validacion edad plazo DPF",
                sError, sDispositivo, sPlataforma);
                return;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(sCodigoSocio, AuditoriaErrores.FormasSMART.CONSULTA_DOCS, "Excepcion: validacion edad plazo DPF",
                sError, sDispositivo, sPlataforma);
            mensaje = "Ocurrio un error intente nuevamente.";
        }
    }

    public clsSmartJSON<List<OficialesSmart>> ListarOficialesDPF()
    {
        clsSmartJSON<List<OficialesSmart>> respt = new clsSmartJSON<List<OficialesSmart>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<OficialesSmart> listaOficiales = null;
        string sPVError, sError = "";
        try
        {
            Conexion();
            clsDPFSmart dpf = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = dpf.ListaOficialesInversiones(out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        listaOficiales = new List<OficialesSmart>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            OficialesSmart oficial = new OficialesSmart();
                            oficial.CodigoUsuario = ds.Tables[0].Rows[i]["CODIGO_USUARIO"].ToString();
                            oficial.Apellidos = ds.Tables[0].Rows[i]["USU_APELLIDOS"].ToString();
                            oficial.Nombres = ds.Tables[0].Rows[i]["USU_NOMBRES"].ToString();
                            oficial.Cargo = ds.Tables[0].Rows[i]["USU_CARGO"].ToString();
                            oficial.Sucursal = ds.Tables[0].Rows[i]["CODIGO_SUCURSAL"].ToString();
                            oficial.Email = ds.Tables[0].Rows[i]["EMAIL"].ToString();
                            oficial.UserAD = ds.Tables[0].Rows[i]["USER_DIRECTORIO_ACTIVO"].ToString();
                            listaOficiales.Add(oficial);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = listaOficiales;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron oficiales para DPF";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: LISTA DE OFICIALES DE INVERSIONES",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los oficiales DPF";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR CONSULTA: LISTA DE OFICIALES DE INVERSIONES",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Error al consultar los oficiales DPF";
                respt.sRespuesta.TipoError = "ERROR CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO OFICIALES INVERSIONES",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO OFICIALES INVERSIONES",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de oficiales DPF";
            respt.sRespuesta.TipoError = "EXCEPTION :  CONSULTAR LISTADO OFICIALES INVERSIONES";
            return respt;
        }
    }

    public clsRespuestasJSON<ConsultaSocioDPF> ValidarSocioDPF(string codigoIdSocio)
    {
        clsRespuestasJSON<ConsultaSocioDPF> respuesta = new clsRespuestasJSON<ConsultaSocioDPF>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        string sPVError, sError, mensajeError;

        ConsultaSocioDPF consulta;

        //Proceso de validacion
        try
        {
            Conexion();

            clsDPFSmart dpf = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = dpf.CargarCuentaSocioCertificados(1, 1, int.Parse(_session.CodigoSocio), codigoIdSocio, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    consulta = new ConsultaSocioDPF();

                    respuesta.sRespuesta.CodigoError = "0";
                    respuesta.sRespuesta.TipoError = "SIN ERRORES";
                    respuesta.sRespuesta.DescripcionError = "";

                    consulta.cuentas = new List<CuentasSocioDPF>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        consulta.cuentas.Add(new CuentasSocioDPF()
                        {
                            CodigoProducto = int.Parse(ds.Tables[0].Rows[i]["codigo_producto"].ToString()),
                            CuentaNumero = int.Parse(ds.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString()),
                            CuentaNombre = ds.Tables[0].Rows[i]["cuen_nombre"].ToString(),
                            NombreProducto = ds.Tables[0].Rows[i]["NOMBRE_PRODUCTO"].ToString(),
                        });
                    }
                    consulta.socio = new SocioDPF();

                    consulta.socio.CodigoSocio = int.Parse(ds.Tables[1].Rows[0]["codigo_socio"].ToString());
                    consulta.socio.Nombres = ds.Tables[1].Rows[0]["Nombres"].ToString();
                    consulta.socio.ID = ds.Tables[1].Rows[0]["mcli_numero_id"].ToString();
                    consulta.socio.Email = ds.Tables[1].Rows[0]["email"].ToString();
                    consulta.socio.EsFinanciera = ds.Tables[1].Rows[0]["es_financiera"].ToString();
                    consulta.socio.UsuarioAsesor = int.Parse(ds.Tables[1].Rows[0]["usuario_asesor"].ToString());

                    respuesta.sPayload = consulta;
                    return respuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al validar socio de destino dpf.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar socio de destino dpf.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.DescripcionError = mensajeError;
                respuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                return respuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar socio de destino dpf.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<List<OficialesSmart>> ListarOficialesCredito()
    {
        clsRespuestasJSON<List<OficialesSmart>> respt = new clsRespuestasJSON<List<OficialesSmart>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<OficialesSmart> listaOficiales = null;
        string sPVError, sError = "";
        try
        {
            Conexion();
            clsCreditoSmart cred = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = cred.ListaOficialesCreditos(out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        listaOficiales = new List<OficialesSmart>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            OficialesSmart oficial = new OficialesSmart();
                            oficial.CodigoUsuario = ds.Tables[0].Rows[i]["CODIGO_USUARIO"].ToString();
                            oficial.Apellidos = ds.Tables[0].Rows[i]["USU_APELLIDOS"].ToString();
                            oficial.Nombres = ds.Tables[0].Rows[i]["USU_NOMBRES"].ToString();
                            oficial.Cargo = ds.Tables[0].Rows[i]["USU_CARGO"].ToString();
                            oficial.Sucursal = ds.Tables[0].Rows[i]["CODIGO_SUCURSAL"].ToString();
                            oficial.Email = ds.Tables[0].Rows[i]["EMAIL"].ToString();
                            oficial.UserAD = ds.Tables[0].Rows[i]["USER_DIRECTORIO_ACTIVO"].ToString();
                            listaOficiales.Add(oficial);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = listaOficiales;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron oficiales para Credito Smart";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: LISTA DE OFICIALES DE CREDITO SMART",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los oficiales CREDITO SMART";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR CONSULTA: LISTA DE OFICIALES DE CREDITO SMART",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Error al consultar los oficiales CREDITO SMART";
                respt.sRespuesta.TipoError = "ERROR CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO OFICIALES CREDITO SMART",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO OFICIALES CREDITO SMART",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de oficiales CREDITO SMART";
            respt.sRespuesta.TipoError = "EXCEPTION :  CONSULTAR LISTADO OFICIALES CREDITO SMART";
            return respt;
        }
    }

    public clsRespuestasJSON<List<OficialesSmart>> ListarOficialesTarjetaCredito()
    {
        clsRespuestasJSON<List<OficialesSmart>> respt = new clsRespuestasJSON<List<OficialesSmart>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<OficialesSmart> listaOficiales = null;
        string sPVError, sError = "";
        try
        {
            Conexion();
            clsCreditoSmart cred = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = cred.ListaOficialesCreditosTC(out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        listaOficiales = new List<OficialesSmart>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            OficialesSmart oficial = new OficialesSmart();
                            oficial.CodigoUsuario = ds.Tables[0].Rows[i]["CODIGO_USUARIO"].ToString();
                            oficial.Apellidos = ds.Tables[0].Rows[i]["USU_APELLIDOS"].ToString();
                            oficial.Nombres = ds.Tables[0].Rows[i]["USU_NOMBRES"].ToString();
                            oficial.Cargo = ds.Tables[0].Rows[i]["USU_CARGO"].ToString();
                            oficial.Sucursal = ds.Tables[0].Rows[i]["CODIGO_SUCURSAL"].ToString();
                            oficial.Email = ds.Tables[0].Rows[i]["EMAIL"].ToString();
                            oficial.UserAD = ds.Tables[0].Rows[i]["USER_DIRECTORIO_ACTIVO"].ToString();
                            listaOficiales.Add(oficial);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = listaOficiales;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron oficiales para Credito Smart";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: LISTA DE OFICIALES DE CREDITO SMART",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los oficiales CREDITO SMART";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR CONSULTA: LISTA DE OFICIALES DE CREDITO SMART",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Error al consultar los oficiales CREDITO SMART";
                respt.sRespuesta.TipoError = "ERROR CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO OFICIALES CREDITO SMART",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO OFICIALES CREDITO SMART",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de oficiales CREDITO SMART";
            respt.sRespuesta.TipoError = "EXCEPTION :  CONSULTAR LISTADO OFICIALES CREDITO SMART";
            return respt;
        }
    }

    public clsSmartJSON<bool> GuardaSolicitudCesionDPF(decimal codigoDPF, string tipoComprador, decimal codigoSocioCesionario, string nombres, string numeroIdentifiacion, decimal numeroCuenta, string sPlataforma, string sIdDispositivo)
    {
        clsSmartJSON<bool> sDatos = new clsSmartJSON<bool>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };

        string sError, sPVError;
        string paramsEnviados = "codigoDPF: " + codigoDPF + " ";
        paramsEnviados += "tipoComprador: " + tipoComprador + " ";
        paramsEnviados += "codigoSocioCesionario: " + codigoSocioCesionario + " ";
        paramsEnviados += "nombres: " + nombres + " ";
        paramsEnviados += "numeroIdentifiacion: " + numeroIdentifiacion + " ";
        paramsEnviados += "numeroCuenta: " + numeroCuenta + " ";
        paramsEnviados += "sPlataforma: " + sPlataforma + " ";
        paramsEnviados += "sIdDispositivo: " + sIdDispositivo + " ";

        try
        {
            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            bool grabarDpfTemp = smart.GrabarSolicitudCesionDPF(1, _session.CodigoSucursal, 1, codigoDPF, tipoComprador, codigoSocioCesionario, nombres, numeroIdentifiacion, numeroCuenta, int.Parse(_session.CodigoSocio), ".", ".",
            sPlataforma, sIdDispositivo, out sPVError, out sError);

            if (grabarDpfTemp && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sDatos.sRespuesta = sRespuesta;
                    sDatos.sPayload = true;
                    return sDatos;
                }
                else
                {
                    bool presentarError = sPVError.Contains("ORA-") == false;
                    AuditoriaErrores.GrabarMensajeErrorDPF(_session.CodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sPVError: GENERAR SOLICITUD CESION DPF SMART",
                    paramsEnviados + " " + sPVError, sIdDispositivo, sPlataforma);

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = presentarError ? sPVError
                        : "Ha ocurrido un inconveniente al generar solicitud cesion del DPF. Por favor intentelo mas tarde.";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";

                    sDatos.sRespuesta = sRespuesta;

                    return sDatos;
                }
            }
            else
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(_session.CodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "sError: GENERAR SOLICITUD CESION DPF SMART",
                    paramsEnviados + " " + sError, sIdDispositivo, sPlataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al generar solicitud cesion del DPF. Por favor intentelo mas tarde.";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(_session.CodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: GENERAR SOLICITUD CESION DPF SMART",
                    paramsEnviados + " " + sError, sIdDispositivo, sPlataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al generar solicitud cesion el DPF. Por favor intentelo mas tarde.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    public clsRespuestasJSON<List<SolicitudCesionDPF>> ObtieneSolicitudesCesionDPF(string estado)
    {
        clsRespuestasJSON<List<SolicitudCesionDPF>> respuesta = new clsRespuestasJSON<List<SolicitudCesionDPF>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        string sPVError, sError, mensajeError;

        List<SolicitudCesionDPF> consulta;

        //Proceso de validacion
        try
        {
            Conexion();

            clsDPFSmart dpf = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = dpf.ObtieneSolicitudesCesionDPF(1, int.Parse(_session.CodigoSocio), estado, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    respuesta.sRespuesta.CodigoError = "0";
                    respuesta.sRespuesta.TipoError = "SIN ERRORES";
                    respuesta.sRespuesta.DescripcionError = "";

                    consulta = new List<SolicitudCesionDPF>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        consulta.Add(new SolicitudCesionDPF()
                        {
                            CodigoSolicitud = int.Parse(ds.Tables[0].Rows[i]["codigo_solicitud_cesion"].ToString()),
                            CesanteNombre = ds.Tables[0].Rows[i]["cesante_nombre"].ToString(),
                            CesanteID = ds.Tables[0].Rows[i]["cesante_id"].ToString(),
                            CesionarioNombre = ds.Tables[0].Rows[i]["cesionario_nombre"].ToString(),
                            CesionarioID = ds.Tables[0].Rows[i]["cesionario_id"].ToString(),
                            Total = float.Parse(ds.Tables[0].Rows[i]["total"].ToString()),
                            Fecha = ds.Tables[0].Rows[i]["fechaventa"].ToString().Split(' ')[0],
                            CodigoDPF = int.Parse(ds.Tables[0].Rows[i]["codigo_plazo"].ToString()),
                            NumeroCuentaCesionario = int.Parse(ds.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString()),
                        });
                    }

                    respuesta.sPayload = consulta;
                    return respuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener solicitudes de cesion dpf.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener solicitudes de cesion dpf.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.DescripcionError = mensajeError;
                respuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                return respuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener solicitudes de cesion dpf.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }


    public void registroOficialAsesor(string codigoOficial, string descripcionProducto, string codigoProducto, decimal valor,
                                        string observaciones, string terminal, string codigoSocio, string codigoEmpresa,
                                        decimal plazo, decimal tasaInteres, string cuentaOrigen)
    {
        try
        {
            // el proceso va aqui 
            string sPVError, sError = "";
            Conexion();
            clsDPFSmart dpf = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean ds = dpf.GuardarOficialDPFSmart(codigoOficial, descripcionProducto, codigoProducto, valor, observaciones,
                                                    terminal, codigoSocio, codigoEmpresa, plazo, tasaInteres, cuentaOrigen,
                                                    out sPVError, out sError);

            if (!ds)
            {
                if (sPVError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "EXCEPTION : REGISTRO OFICIAL ASESOR",
                        Mensaje = "ERROR GUARDAR: AL VINCULAR USUARIO" + codigoOficial + "CON " + descripcionProducto + " PROD " + codigoProducto,
                        IdDispositivo = terminal,
                        Plataforma = "APP",
                        Error = sPVError
                    });
                }
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "EXCEPTION : REGISTRO OFICIAL ASESOR",
                        Mensaje = "ERROR GUARDAR: AL VINCULAR USUARIO" + codigoOficial + "CON " + descripcionProducto + " PROD " + codigoProducto,
                        IdDispositivo = terminal,
                        Plataforma = "APP",
                        Error = sError
                    });
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : REGISTRO OFICIAL ASESOR",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE GUARDAR OFICIAL" + codigoOficial,
                IdDispositivo = terminal,
                Plataforma = "APP",
                Ex = ex
            });
        }
    }

    public clsSmartJSON<bool> AutorizaSolicitudCesionDPF(decimal codigoSolicitudDPF, string plataforma, string idDispositivo)
    {
        clsSmartJSON<bool> sDatos = new clsSmartJSON<bool>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };

        string sError, sPVError;
        string paramsEnviados = "codigoDPF: " + codigoSolicitudDPF + " ";
        paramsEnviados += "sPlataforma: " + plataforma + " ";
        paramsEnviados += "sIdDispositivo: " + idDispositivo + " ";

        try
        {
            Conexion();
            clsDocumentosCesionDpf smart = new clsDocumentosCesionDpf(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            string mensajeUsuario = string.Empty;
            bool grabarDpf = smart.AutorizaCesionDPF(codigoSolicitudDPF, decimal.Parse(_session.CodigoSocio), plataforma, idDispositivo, out sPVError, out mensajeUsuario, out sError);

            if (!string.IsNullOrWhiteSpace(sError))
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(_session.CodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, mensajeUsuario,
                    paramsEnviados + " " + sError, idDispositivo, plataforma);

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = mensajeUsuario;
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                AuditoriaErrores.GrabarMensajeErrorDPF(_session.CodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, mensajeUsuario,
                paramsEnviados + " " + sPVError, idDispositivo, plataforma);

                sRespuesta.CodigoError = "2";
                sRespuesta.DescripcionError = mensajeUsuario;
                sRespuesta.TipoError = "ERROR DE INFORMACION";

                sDatos.sRespuesta = sRespuesta;

                return sDatos;
            }

            sDatos.sRespuesta = sRespuesta;
            sDatos.sPayload = true;
            return sDatos;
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

            sError = "Archivo: " + fileName + " Metodo: " + nombreMetodo + " Linea: " + linea + " Mensaje: " + ex.Message;

            AuditoriaErrores.GrabarMensajeErrorDPF(_session.CodigoSocio, AuditoriaErrores.FormasSMART.NUEVO_DPF, "Excepcion: AUTORIZAR SOLICITUD CESION DPF SMART",
                    paramsEnviados + " " + sError, idDispositivo, plataforma);

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "Ha ocurrido un inconveniente al autorizar solicitud cesion el DPF. Por favor intentelo mas tarde.";
            sRespuesta.TipoError = "ERROR WEB SERVICE";

            sDatos.sRespuesta = sRespuesta;

            return sDatos;
        }
    }

    internal bool BlockUser(string codigoEmpresa, string codigoSocio, string estado, string codigoUsuario, string observaciones)
    {
        try
        {
            string sPVError, sError;
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.BlockUser(codigoEmpresa, codigoSocio, estado, codigoUsuario, observaciones, out sPVError, out sError);
            if (!r)
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = "ERROR AL DESACTIVAR USUARIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return false;
        }
        return true;
    }
}