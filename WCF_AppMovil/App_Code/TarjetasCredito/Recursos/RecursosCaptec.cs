using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosCaptec
/// </summary>
public class RecursosCaptec : RecursosBaseService
{

    string sEtiqueta, sCodeError;
    const string codEmpresa = "1";
    const string codCanal = "1"; //Para consultar Parametros del Sistema
    const string codProducto = "101";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public RecursosCaptec() : base() { }

    public clsTarjetaActivaAvanceDiferido ConsultaTarjetasActivasServiceAvances(string sURL, string sUsuario, string sPassword, string cedula, string codigoSocio)
    {
        string Respuestas = "";
        string sEtiqueta;
        try
        {
            int iposY = 0;
            int iposX = 0;

            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(sURL + "servicio_avance_tarjeta.php?wsdl", sUsuario, sPassword, "ConsultaTarjetasActivas", "tarjeta", cedula,
                                            out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                if (words.Length > 1)
                {
                    return new clsTarjetaActivaAvanceDiferido
                    {
                        idTarjeta = words[0],
                        numTarjetaEnmascarada = words[1],
                        estado = words[2],
                        mensajeWS = "."
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS CAPTEC - WS_CAPTEC : ESTADO TC",
                        Mensaje = "NO SE OBTUVIERON RESULTADOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });
                    return new clsTarjetaActivaAvanceDiferido
                    {
                        mensajeWS = words[0],
                    };
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS CAPTEC - WS_CAPTEC : ESTADO TC",
                    Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR ESTADO DE LA TARJETA DE CRÉDITO |--RESP.JSON : " + Respuestas + "--|",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION RECURSOS CAPTEC - WS_CAPTEC : ESTADO TC",
                Mensaje = "ERROR AL CONSULTAR EL ESTADO DE LA TC |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public clsTarjetasActivasPagos ConsultaTarjetaActivaServicePagos(string sURL, string sUsuario, string sPassword, string cedula, string codigoSocio)
    {
        string Respuestas = "";
        string sEtiqueta;
        try
        {
            int iposY = 0;
            int iposX = 0;

            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(sURL + "servicio_pago_tarjeta.php?wsdl", sUsuario, sPassword, "ConsultaTarjetas", "tarjeta", cedula,
                                            out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);


                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length > 1)
                {
                    string[] wordsChars = words[0].Split(sChars);

                    clsTarjetasActivasPagos tarjeta = new clsTarjetasActivasPagos();

                    tarjeta.idTarjeta = wordsChars[0];
                    tarjeta.numTarjetaEnmascarada = wordsChars[1];
                    tarjeta.estadoCta = wordsChars[2];
                    tarjeta.estadoPlastico = wordsChars[3];
                    tarjeta.mensajeWS = "";
                    tarjeta.tipoTarjeta = "MASTERCARD STANDAR";
                    return tarjeta;

                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC - WS_CAPTEC : ESTADO TC",
                        Mensaje = "NO SE OBTUVIERON RESULTADOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });
                    return new clsTarjetasActivasPagos
                    {
                        mensajeWS = words[0],
                    };
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC - WS_CAPTEC : ESTADO TC",
                    Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR ESTADO DE LA TARJETA DE CRÉDITO |--RESP.JSON : " + Respuestas + "--|",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION RECURSOS TC - WS_CAPTEC : ESTADO TC",
                Mensaje = "ERROR AL CONSULTAR EL ESTADO DE LA TC |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public List<clsTarjetasActivasPagos> ConsultaTarjetasActivasServicePagos(string cedula, string codigoSocio)
    {
        string Respuestas = "";
        string sEtiqueta;

        var credenciales = this.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_CAPTEC : CONSULTA TARJETAS SOCIO",
                Mensaje = "No se pudieron obtener las credenciales de CAPTEC.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "CREDENCIALES CAPTEC"
            });
            return null;
        }

        List<clsTarjetasActivasPagos> tarjetas = new List<clsTarjetasActivasPagos>();
        try
        {
            int iposY = 0;
            int iposX = 0;

            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_pago_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaTarjetas", "datos", cedula,
                                            out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);


                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length > 1)
                {
                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        clsTarjetasActivasPagos tarjeta = new clsTarjetasActivasPagos();

                        tarjeta.idTarjeta = wordsChars[0];
                        tarjeta.numTarjetaEnmascarada = wordsChars[1];
                        tarjeta.estadoCta = wordsChars[2];
                        tarjeta.estadoPlastico = wordsChars[3];
                        tarjeta.mensajeWS = "";
                        tarjeta.tipoTarjeta = "MASTERCARD STANDAR";
                        tarjetas.Add(tarjeta);
                    }
                    return tarjetas;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC - WS_CAPTEC : CONSULTA ESTADO TARJETAS SOCIO",
                        Mensaje = "NO SE OBTUVIERON RESULTADOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC - WS_CAPTEC : CONSULTA ESTADO TARJETAS SOCIO",
                    Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR ESTADO DE LA TARJETA DE CRÉDITO |--RESP.JSON : " + Respuestas + "--|",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION RECURSOS TC - WS_CAPTEC : CONSULTA ESTADO TARJETAS SOCIO",
                Mensaje = "ERROR AL CONSULTAR EL ESTADO DE LA TC |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public CredencialesCaptec ObtenerCredencialesCaptec(string codigo = "1")
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.CargarCredencialesCaptec(codigo, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    return new CredencialesCaptec
                    {
                        URL = ds.Tables[0].Rows[0]["URL"].ToString(),
                        Usuario = ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                        Clave = ds.Tables[0].Rows[0]["CONTRASENA"].ToString()
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL : RECURSOS CAPTEC",
                        Mensaje = "NO SE PUDO OBTENER LAS CREDENCIALES DE CAPTEC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "NO SE PUDO OBTENER LAS CREDENCIALES DE CAPTEC"
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL : RECURSOS CAPTEC",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL : RECURSOS CAPTEC",
                Mensaje = "Excepcion: Obtener credenciales CAPTEC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;

        }
    }
}