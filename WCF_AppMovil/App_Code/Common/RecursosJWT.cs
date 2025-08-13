using CapaSeguridades;
using CapaSeguridadesAPI;
using System;
using System.Data;
using System.ServiceModel.Web;
using System.Web.Configuration;

/// <summary>
/// Summary description for RecursosRefreshToken
/// </summary>
public class RecursosJWT : RecursosBaseService
{
    private JWTHelper _jwtHelper;
    public RecursosJWT()
    {
        _jwtHelper = new JWTHelper();
    }
    public string GenerarRefreshToken(string codigoSocio)
    {

        var refreshToken = new RefreshToken
        {
            CodigoSocio = codigoSocio,
            FechaCreacion = DateTime.UtcNow,
            FechaExpiracion = DateTime.UtcNow.AddMinutes(int.Parse(WebConfigurationManager.AppSettings["JWT:RefreshExpirationTime"]))
        };

        string token = _jwtHelper.GenerarRefresh(refreshToken);

        try
        {
            string sError = "", sPVError = "";
            var datosConexionBD = DatosConexionBD;
            clsRefreshToken clsRef = new clsRefreshToken(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool guardarToken = clsRef.GuardarRefreshToken(Convert.ToDecimal(codigoSocio), token, refreshToken.FechaCreacion, refreshToken.FechaExpiracion, out sPVError, out sError);

            if (guardarToken)
            {
                if (string.IsNullOrEmpty(sPVError))
                {
                    return token;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "[sPVError] GENERAR REFRESH TOKEN",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "[sError] GENERAR REFRESH TOKEN",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "[Exception] GENERAR REFRESH TOKEN",
                Mensaje = sMensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = ex + ""
            });
            throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
        }
    }

    public Sesion ObtenerDatosJWT(string refreshToken)
    {
        try
        {
            string sError = "", sPVError = "";
            var datosConexionBD = DatosConexionBD;
            clsRefreshToken clsRef = new clsRefreshToken(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsRef.ObtenerDatosJWT(refreshToken, out sPVError, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                if (string.IsNullOrEmpty(sPVError))
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        var sesion = new Sesion
                        {
                            CodigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(),
                            Id = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(),
                            UserID = ds.Tables[0].Rows[0]["USUARIO_WEB"].ToString(),
                            CodigoSucursal = int.Parse(ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString())
                        };

                        return sesion;
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "[NODATA] REFRESH TOKEN INVALIDO",
                            Mensaje = sMensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });
                        throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "[sPVError] REFRESH TOKEN INVALIDO",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "[sError] REFRESH TOKEN INVALIDO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "[Exception] REFRESH TOKEN INVALIDO",
                Mensaje = sMensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = ex + ""
            });
            throw new FriendlyException("La sesión ha caducado, por favor iniciar sesión nuevamente");
        }
    }

    public Sesion ObtenerDatosJWT()
    {
        Sesion sesion = null;

        var authHeader = WebOperationContext.Current.IncomingRequest.Headers["Authorization"];
        if (!string.IsNullOrEmpty(authHeader))
        {
            string token = authHeader.Replace("Bearer ", "");
            sesion = _jwtHelper.ObtenerSesion(token);
        }

        return sesion;
    }

    public string GenerarJWTToken(Sesion datos)
    {
        var token = _jwtHelper.GenerarJWT(datos);
        return token;
    }
}