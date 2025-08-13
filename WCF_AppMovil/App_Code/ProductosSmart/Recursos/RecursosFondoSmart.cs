using CapaDatos;
using CapaDatosDocumentos;
using CapaDeDatosExtremeMediator.Modelos;
using CapaModelo;
using CapaProductosSmart;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosFondoSmart
/// </summary>
public static class RecursosFondoSmart
{
    const string FORMA_OPCION_LOG = "FONDO_SMART_WEB";
    static readonly CultureInfo culture = new CultureInfo("es-MX");
    //***************************Conexion************************************    
    static string[] datosConexionBD = new string[3];
    
    public static void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public static clsSmartJSON<ConfiguracionFondoSmart> ObtenerConfiguracion(int codigoSocio, int cuentaSocio, int plazoMeses, decimal monto)
    {
        string sPVError, sError;
        var respuesta = new clsSmartJSON<ConfiguracionFondoSmart>() { sPayload = new ConfiguracionFondoSmart { }, 
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            }
        };

        try
        {
            Conexion();
            var procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procFondSmart.ParametrosFondoSmart(plazoMeses.ToString(), monto.ToString(), out sPVError, out sError);
            if(sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows[0]["codigo_producto"].ToString().Length != 0 && ds.Tables[0].Rows[0]["tasa_interes"].ToString().Length != 0)
                    {

                        Conexion();
                        procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        var dsContrato = procFondSmart.ObtenerTerminosCondiciones(codigoSocio, cuentaSocio, plazoMeses, ds.Tables[0].Rows[0]["tasa_interes"].ToString(), out sPVError, out sError);
                        if(sError.Length == 0)
                        {
                            if(sPVError.Length == 0)
                            {
                                if(dsContrato.Tables[0].Rows.Count > 0)
                                {
                                    respuesta.sPayload.CodigoProducto = int.Parse(ds.Tables[0].Rows[0]["codigo_producto"].ToString());
                                    respuesta.sPayload.TasaInteres = decimal.Parse(ds.Tables[0].Rows[0]["tasa_interes"].ToString());
                                    respuesta.sPayload.FechaVencimiento = DateTime.Now.AddMonths(plazoMeses).ToString("dd/MM/yyyy");
                                    respuesta.sPayload.ContratoFondoSmart = dsContrato.Tables[0].Rows[0]["contrato"].ToString();

                                    return respuesta;
                                }
                                else
                                {
                                    respuesta.sRespuesta = LogError.LogMessage(new ErrorParams {
                                        CodigoSocio = codigoSocio.ToString(),
                                        IdDispositivo = "web-app",
                                        Plataforma = "web-app",
                                        Error = "No existen los terminos y condiciones para este producto.",
                                        Mensaje = "No existen los terminos y condiciones para este producto.",
                                        Forma = FORMA_OPCION_LOG
                                    });
                                    return respuesta;
                                }
                            }
                            else
                            {
                                respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio.ToString(),
                                    IdDispositivo = "web-app",
                                    Plataforma = "web-app",
                                    Error = sPVError,
                                    Mensaje = "[sPVError] Ha ocurrido un error al obtener los terminos y condiciones del producto.",
                                    Forma = FORMA_OPCION_LOG
                                });
                                return respuesta;
                            }
                        }
                        else
                        {
                            respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                            {
                                CodigoSocio = codigoSocio.ToString(),
                                IdDispositivo = "web-app",
                                Plataforma = "web-app",
                                Error = sError,
                                Mensaje = "[sError] Ha ocurrido un error al obtener los terminos y condiciones del producto.",
                                Forma = FORMA_OPCION_LOG
                            });
                            return respuesta;
                        }                        

                    }
                    else
                    {
                        respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            IdDispositivo = "web-app",
                            Plataforma = "web-app",
                            Error = "No existe la configuracion de FondoSmart",
                            Mensaje = "No existe la configuracion de FondoSmart.",
                            Forma = FORMA_OPCION_LOG
                        });
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al tratar de obtener la configuracion FondoSmart.",
                        Forma = FORMA_OPCION_LOG
                    });
                    return respuesta;
                }
            }
            else
            {
                respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al tratar de obtener la configuracion FondoSmart.",
                    Forma = FORMA_OPCION_LOG
                });
                return respuesta;
            }
        }
        catch(Exception ex)
        {
            respuesta.sRespuesta = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "[ERROR: Configuracion Fondo Smart] Ha ocurrido un error al procesar solicitud.",
                Forma = FORMA_OPCION_LOG
            });
            return respuesta;
        }
    }

    public static clsSmartJSON<string> GenerarFondoSmart(int codigoEmpresa, int codigoSucursal, int codigoAgencia, int codigoUsuario,
        long codigoSocio, int codigoProducto, long numeroCuentaAhorros, int plazoMeses, decimal monto, decimal tasaInteres, string fechaVencimiento,
        string host, string plataforma, string observaciones, int numFondoSmart)
    {
        string sPVError, sError, outCodigoFondoSmart;
        var respuesta = new clsSmartJSON<string>()
        {
            sPayload = null,
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "FondoSmart realizado exitosamente.",
                TipoError = ""
            }
        };
        codigoUsuario = 3;

        try
        {
            Conexion();
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = host,
                Plataforma = plataforma,
                Mensaje = fechaVencimiento+'-'+ DateTime.Now.ToString("dd/MM/yyyy"),
                Forma = FORMA_OPCION_LOG
            });

            var procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool generadoTemp = procFondSmart.GuardarFondoSmartTemp(codigoEmpresa.ToString(), codigoSucursal.ToString(), codigoAgencia.ToString(), codigoUsuario.ToString(),
                "1", "1", "1", codigoSocio.ToString(), codigoProducto.ToString(),
                numeroCuentaAhorros.ToString(), plazoMeses.ToString(), monto.ToString(), tasaInteres.ToString(),
                DateTime.Now.ToString("dd/MM/yyyy"), fechaVencimiento, host, plataforma, observaciones,
                numFondoSmart.ToString(), out outCodigoFondoSmart, out sPVError, out sError);

            if(generadoTemp)
            {
                if(sPVError.Length == 0)
                {
                    var respuestaError = new clsRespuestasJSON();
                    string documentoFirmado = "";
                    var docs = new clsDocumentosFondoSmart();
                    docs.GenerarDocumentoQr(codigoSocio.ToString(), outCodigoFondoSmart, host, out documentoFirmado, out respuestaError);
                    
                    respuesta.sRespuesta = respuestaError;
                    if (respuesta.sRespuesta.CodigoError != "0")
                    {
                        respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            IdDispositivo = host,
                            Plataforma = plataforma,
                            Error = respuesta.sRespuesta.DescripcionError,
                            Mensaje = "[Error Fondo Smart] Ha ocurrido un error al generar el documento",
                            Forma = FORMA_OPCION_LOG
                        });
                        return respuesta;
                    }

                    string codigoFondoSmartTemp = outCodigoFondoSmart;
                    Conexion();
                    procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    bool generado = procFondSmart.GuardarFondoSmart(codigoEmpresa.ToString(), codigoSucursal.ToString(), codigoAgencia.ToString(), codigoUsuario.ToString(),
                        "1", "1", "1", codigoSocio.ToString(), codigoProducto.ToString(),
                        numeroCuentaAhorros.ToString(), plazoMeses.ToString(), monto.ToString(), tasaInteres.ToString(),
                        DateTime.Now.ToString("dd/MM/yyyy", culture), fechaVencimiento, host, plataforma, observaciones,
                        codigoFondoSmartTemp, out outCodigoFondoSmart, out sPVError, out sError);

                    if(sError.Length == 0)
                    {
                        if(sPVError.Length == 0)
                        {
                            respuesta.sPayload = documentoFirmado + "||" + outCodigoFondoSmart;
                            respuesta.sRespuesta.CodigoError = "0";
                            respuesta.sRespuesta.DescripcionError = "FondoSmart realizado exitosamente.";                            
                            return respuesta;
                        }
                        else
                        {
                            respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                            {
                                CodigoSocio = codigoSocio.ToString(),
                                IdDispositivo = host,
                                Plataforma = plataforma,
                                Error = sPVError,
                                Mensaje = "[sPVError] Ha ocurrido un error al generar fondo smart",
                                Forma = FORMA_OPCION_LOG
                            });
                            return respuesta;
                        }
                    }
                    else
                    {
                        respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            IdDispositivo = host,
                            Plataforma = plataforma,
                            Error = sError,
                            Mensaje = "[sError] Ha ocurrido un error al generar fondo smart",
                            Forma = FORMA_OPCION_LOG
                        });
                        
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = host,
                        Plataforma = plataforma,
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al generar fondo smart",
                        Forma = FORMA_OPCION_LOG
                    });                    
                    return respuesta;
                }
            }
            else
            {

                
                respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    IdDispositivo = host,
                    Plataforma = plataforma,
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al generar fondo smart",
                    Forma = FORMA_OPCION_LOG
                });
                return respuesta;
            }
        }
        catch(Exception ex)
        {

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = host,
                Plataforma = plataforma,
                Mensaje = ex.ToString(),
                Forma = FORMA_OPCION_LOG
            });
            respuesta.sRespuesta = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = host,
                Plataforma = plataforma,
                Ex = ex,
                Mensaje = "[ERROR: Generar Fondo Smart] Ha ocurrido un error al procesar solicitud.",
                Forma = FORMA_OPCION_LOG
            });
            return respuesta;
        }
    }

    public static clsSmartJSON<DatoFondoSmart> ObtenerDatosFondoSmart(string codigoSocio, string cuentaFondoSmart)
    {
        string sPVError, sError;
        var respuesta = new clsSmartJSON<DatoFondoSmart>()
        {
            sPayload = new DatoFondoSmart { },
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            }
        };

        try
        {
            Conexion();
            var procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procFondSmart.DatosFondoSmart(codigoSocio, cuentaFondoSmart, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DatoFondoSmart dfs = new DatoFondoSmart();
                        dfs.NumeroCuenta = decimal.Parse(ds.Tables[0].Rows[0]["cuen_numero_cuenta_fs"].ToString());
                        dfs.Plazo = ds.Tables[0].Rows[0]["plazo_meses"].ToString();
                        dfs.TasaInteres = decimal.Parse(ds.Tables[0].Rows[0]["tasa_interes"].ToString());
                        dfs.FechaVencimiento = ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString().Split(' ')[0];
                        dfs.Meses = ds.Tables[0].Rows[0]["meses"].ToString();
                        respuesta.sPayload = dfs;
                        return respuesta;
                    }
                    else
                    {
                        respuesta.sRespuesta = LogError.LogMessage(new ErrorParams{
                            CodigoSocio = codigoSocio.ToString(),
                            IdDispositivo = "web-app",
                            Plataforma = "web-app",
                            Error = "No existen datos del fondo smart.",
                            Mensaje = "No existen datos del fondo smart.",
                            Forma = FORMA_OPCION_LOG
                         });
                        
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "No existe datos del FondoSmart.",
                        Forma = FORMA_OPCION_LOG
                    });
                    return respuesta;
                    
                }
            } 
            else
            {
                respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al tratar de obtener datos del FondoSmart.",
                    Forma = FORMA_OPCION_LOG
                });
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            respuesta.sRespuesta = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "[ERROR: Datos Fondo Smart] Ha ocurrido un error al procesar solicitud.",
                Forma = FORMA_OPCION_LOG
            });
            return respuesta;
        }
    }
}