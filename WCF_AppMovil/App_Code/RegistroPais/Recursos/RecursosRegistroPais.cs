using CapaDatos;
using CapaConsultas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de RecursosRegistroIp
/// </summary>
public static class RecursosRegistroPais
{
    const string FORMA_OPCION_LOG = "REGISTRO_IP_SALIDA_PAIS";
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

    public static string VerificarUltPaisRegistrado(string codigoSocio, int codigoEmpresa)
    {
        string sPVError, sError, pais;
        string mensajeError = "";

        try
        {
            Conexion();
            var proc = new clsProcedimientosRegistroIp(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            pais = proc.VerificarUltPaisRegistrado(codigoSocio, codigoEmpresa, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    return pais;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        IdDispositivo = "App",
                        Plataforma = "App",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al obtener ultimo pais registrado.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "App",
                    Plataforma = "App",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al obtener ultimo pais registrado.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }
        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "App",
                Plataforma = "App",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al obtener ultimo pais registrado.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static string ObtenerContratoSalidaPais(string codigoSocio, string direccionIp)
    {
        string sPVError, sError, contrato;
        string mensajeError = "";

        try
        {
            Conexion();
            var proc = new clsProcedimientosRegistroIp(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.ObtenerContratoSalidaPais(codigoSocio, direccionIp, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    contrato = ds.Tables[0].Rows[0]["contrato"].ToString();
                    return contrato;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        IdDispositivo = "App",
                        Plataforma = "App",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al obtener el contrato de salida de pais.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "App",
                    Plataforma = "App",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al obtener el contrato de salida de pais.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }
        }
        catch(Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "App",
                Plataforma = "App",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al obtener el contrato de salida de pais.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }

    public static void RegistrarIp(string codigoSocio, int codigoEmpresa, string direccionIp, string pais)
    {
        string sPVError, sError;
        string mensajeError = "";
        bool grabar = false;

        try
        {
            Conexion();
            var proc = new clsProcedimientosRegistroIp(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            grabar = proc.RegistrarIp(codigoSocio, codigoEmpresa, direccionIp, pais, out sPVError, out sError);

            if (grabar)
            {
                if (sPVError.Length != 0)
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        IdDispositivo = "App",
                        Plataforma = "App",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al registrar la salida de pais.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "App",
                    Plataforma = "App",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al registrar la salida de pais.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }
        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "App",
                Plataforma = "App",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al registrar la salida de pais.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
}