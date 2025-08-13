using CapaControladores;
using CapaDatos;
using CapaModelo;
using CapaSeguridades;
using CapaSeguridadesAPI;
using CapaWebService;
using Newtonsoft.Json;
using System;
using System.Data;

public class RefreshTokenService : IRefreshTokenService
{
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

    public clsRespuestasJSON<RefreshTokenResp> ObtenerNuevoJWT(string token)
    {
        clsRespuestasJSON<RefreshTokenResp> respuesta = new clsRespuestasJSON<RefreshTokenResp>
        {
            sPayload = new RefreshTokenResp { Token = "", RefreshToken = "" },
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            }
        };

        // No fuincinaron las cookies en la app
        /*var cookies = HttpContext.Current.Request.Cookies;
        HttpCookie refreshTokenCookie = null;
        for(int i=0; i<cookies.Count; i++)
        {
            if(cookies[i].Name == Cookies.RefreshTokenCookieName)
            {
                refreshTokenCookie = cookies[i];
                break;
            }
        }

        if(refreshTokenCookie == null)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Sesión caducada. Por favor iniciar sesión nuevamente.";
            return respuesta;
        }

        var refreshToken = refreshTokenCookie.Value;*/

        if (string.IsNullOrEmpty(token))
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Sesión caducada. Por favor iniciar sesión nuevamente.";
            return respuesta;
        }

        var recursosJWT = new RecursosJWT();
        try
        {
            var sesion = recursosJWT.ObtenerDatosJWT(token);

            string jwt = recursosJWT.GenerarJWTToken(sesion);

            string newRefreshToken = recursosJWT.GenerarRefreshToken(sesion.CodigoSocio);

            /*HttpContext.Current.Response.Cookies.Remove(Cookies.RefreshTokenCookieName);
            var cookie = Cookies.GetRefreshTokenCookie(newRefreshToken);            
            HttpContext.Current.Response.Cookies.Add(cookie);*/

            respuesta.sPayload = new RefreshTokenResp
            {
                Token = jwt,
                RefreshToken = newRefreshToken
            };
            return respuesta;
        }
        catch
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Sesión caducada. Por favor iniciar sesión nuevamente.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<RefreshTokenResp> SolicitudGenerarJWTToken(string stringSesion)
    {
        clsRespuestasJSON<RefreshTokenResp> respuesta = new clsRespuestasJSON<RefreshTokenResp>
        {
            sPayload = new RefreshTokenResp { Token = "", RefreshToken = "" },
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            }
        };


        var recursosJWT = new RecursosJWT();
        Sesion sesion = JsonConvert.DeserializeObject<Sesion>(stringSesion);

        try
        {
            Conexion();
            Usuario user = new Usuario();
            user.CodigoSocio = sesion.CodigoSocio;
            user.SCedulaUsuario = sesion.UserID;

            GeneradorToken _genToken = new GeneradorToken(user, datosConexionBD);

            String sError = _genToken.EnviarToken("NO");

            if (sError == "OK")
                return respuesta;
            else
            {
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.DescripcionError = "Excepcion al enviar token: " + sError;
                return respuesta;
            }

        }
        catch (Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = "Excepcion al enviar token" + ex;
            return respuesta;
        }

    }
    public clsRespuestasJSON<RefreshTokenResp> GenerarJWTToken(string stringSesion, string codigo, string stringDevice)
    {
        clsRespuestasJSON<RefreshTokenResp> respuesta = new clsRespuestasJSON<RefreshTokenResp>
        {
            sPayload = new RefreshTokenResp { Token = "", RefreshToken = "" },
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            }
        };

        var recursosJWT = new RecursosJWT();
        Sesion sesion = JsonConvert.DeserializeObject<Sesion>(stringSesion);

        string mensajeError = "";

        try
        {
            String sError, valida_acceso;
            Conexion();
            clsAutenticacion _autenticacion = new clsAutenticacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            _autenticacion.ValidarTokenV2(codigo, sesion.UserID, "LOGIN", stringDevice, out valida_acceso, out sError);

            if (sError.Length == 0)
            {
                if (valida_acceso.Length > 0)
                {
                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                    respuesta.sRespuesta.DescripcionError = valida_acceso;

                    return respuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar Token. [" + codigo + "]";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = stringDevice,
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar Token. [" + codigo + "]";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = stringDevice,
                Plataforma = "APP",
                Ex = e
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
        try
        {
            string jwt = recursosJWT.GenerarJWTToken(sesion);

            string newRefreshToken = recursosJWT.GenerarRefreshToken(sesion.CodigoSocio);

            //HttpContext.Current.Response.Cookies.Remove(Cookies.RefreshTokenCookieName);
            //var cookie = Cookies.GetRefreshTokenCookie(newRefreshToken);            
            //HttpContext.Current.Response.Cookies.Add(cookie);

            respuesta.sPayload = new RefreshTokenResp
            {
                Token = jwt,
                RefreshToken = newRefreshToken
            };
            return respuesta;
        }
        catch
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Sesión caducada. Por favor iniciar sesión nuevamente.";
            return respuesta;
        }
    }
}
