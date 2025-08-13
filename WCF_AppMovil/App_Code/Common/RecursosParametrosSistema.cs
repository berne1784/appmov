using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosCommons;
using CapaModelo;
using CapaSeguridadesAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosParametrosSistema
/// </summary>
public class RecursosParametrosSistema : RecursosBaseService
{

    public RecursosParametrosSistema() : base() { }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsRespuestasJSON<ParametroSistema> getParametroSistemaWS(string idParametroSistema, string codigoCanal, string codigoProducto)
    {
        ParametroSistema respPS = null;
        clsRespuestasJSON<ParametroSistema> respuesta = new clsRespuestasJSON<ParametroSistema>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaParemetroSistema(idParametroSistema, "1", codigoCanal, codigoProducto, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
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

                        respuesta.sRespuesta.CodigoError = "0";
                        respuesta.sRespuesta.TipoError = "OK";
                        respuesta.sPayload = respPS;
                    }
                    else
                    {
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "NO DATA : PARAMETRO_SISTEMA";
                        //respuesta.sRespuesta.DescripcionError = "No se encontro parametro del sistema para el PRODUCTO: " + codigoProducto + " - ID PARAMETRO: " + idParametroSistema;
                        respuesta.sRespuesta.DescripcionError = "No se encontro parametro del sistema. ID_PARAMETRO: <br> " + idParametroSistema + " <br> PRODUCTO: " + codigoProducto;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL: RECURSOS PARAMETRIZACIÓN SISTEMA",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "sError : Ha ocurrido un problema al obtener la parametrización del sistema";
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL: RECURSOS PARAMETRIZACIÓN SISTEMA",
                    Mensaje = "ERROR BD: AL OBTENER EL PARAMETRO DEL SISTEMA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.DescripcionError = "sPVError : Ha ocurrido un problema al obtener la parametrización del sistema.";
                respuesta.sRespuesta.TipoError = "ERROR BD CONSULTA";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un problema al obtener la parametrización del sistema";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "RECURSOS PARAMETRIZACIÓN SISTEMA"
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR";
            respuesta.sRespuesta.DescripcionError = sMensajeError;

            return respuesta;
        }
    }

    public DatosPersonalizacion getPerzonalizacionSocio(string codigoSocio, string codigoEmpresa, string codigoCanal)
    {
        DatosPersonalizacion respPS = new DatosPersonalizacion();
        Byte[] bytes1;
        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaPersonalizacionSocio(codigoSocio, codigoEmpresa, codigoCanal, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        log.Info("Se obtiene informacion personalizada del socio");
                        respPS.nombrefavorito = ds.Tables[0].Rows[0]["NOMBRE_FAVORITO"].ToString();
                        respPS.estado = ds.Tables[0].Rows[0]["ESTADO"].ToString();
                        respPS.descripcion = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                        respPS.foto = ds.Tables[0].Rows[0]["FOTO_SOCIO"].ToString();
                    }
                    else
                    {
                        log.Info("No obtiene informacion personalizada del socio");
                        respPS.foto = "";
                        respPS.nombrefavorito = "";
                        respPS.estado = "";
                        respPS.descripcion = "";
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL: RECURSOS PERSONALIZACION SOCIO",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respPS.foto = "";
                    respPS.nombrefavorito = "";
                    respPS.estado = "";
                    respPS.descripcion = "";
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL: PERSONALIZACION SOCIO",
                    Mensaje = "ERROR BD: AL OBTENER EL DATOS DEL SISTEMA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respPS.foto = "";
                respPS.nombrefavorito = "";
                respPS.estado = "";
                respPS.descripcion = "";
            }

            return respPS;
            
        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un problema al obtener la parametrización del sistema";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "RECURSOS PERSONALIZACION APP"
            });

            respPS.foto = "";
            respPS.nombrefavorito = "";
            respPS.estado = "";
            respPS.descripcion = "";

            return respPS;
        }
    }

    public ParametroSistema getParametroSistema(string idParametroSistema, string codigoCanal, string codigoProducto)
    {
        ParametroSistema respPS = null;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaParemetroSistema(idParametroSistema, "1", codigoCanal, codigoProducto, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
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

                        return respPS;
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL: RECURSOS PARAMETRIZACIÓN SISTEMA",
                            Mensaje = "NO DATA : PARAMETRO_SISTEMA",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = "No se encontro parametro del sistema. ID_PARAMETRO: <br> " + idParametroSistema + " <br> PRODUCTO: " + codigoProducto
                        });
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL: RECURSOS PARAMETRIZACIÓN SISTEMA",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL: RECURSOS PARAMETRIZACIÓN SISTEMA",
                    Mensaje = "ERROR BD: AL OBTENER EL PARAMETRO DEL SISTEMA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
            }

            return null;
        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un problema al obtener la parametrización del sistema";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "RECURSOS PARAMETRIZACIÓN SISTEMA"
            });

            return null;
        }
    }

}