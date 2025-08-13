using CapaDatos;
using CapaConsultas;
using CapaModelo;
using System;
using System.Data;
using System.Web.Script.Serialization;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "EncuestasService" en el código, en svc y en el archivo de configuración a la vez.
public class EncuestasService : IEncuestasService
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

    private RecursosJWT recursosJWT;
    public EncuestasService()
    {
        recursosJWT = new RecursosJWT();
    }
    public clsRespuestasJSON GrabarEncuesta(string encuestaRequest)
    {
        string codigoSocio = "0";
        var respuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "", DescripcionError = "" };
        string mensajeError;

        try
        {
            codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

            string sError = "", sPVError = "";
            var serializer = new JavaScriptSerializer();
            var encuesta = serializer.Deserialize<EncuestaJSON>(encuestaRequest);

            DataTable dt = new DataTable();
            dt.Columns.Add("CODIGO_PREGUNTA");
            dt.Columns.Add("CODIGO_ELEMENTO");
            dt.Columns.Add("INFO_ADICIONAL");

            DataRow row;
            foreach (var c in encuesta.Cuestionario)
            {
                row = dt.NewRow();
                row["CODIGO_PREGUNTA"] = c.CodigoPregunta;
                row["CODIGO_ELEMENTO"] = c.CodigoElemento;
                row["INFO_ADICIONAL"] = c.InfoAdicional;
                dt.Rows.Add(row);
            }

            Conexion();
            var procEncuestas = new clsProcedimientosEncuestas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarEncuesta = procEncuestas.GrabarEncuesta("GRABAR", int.Parse(codigoSocio), 0,
            encuesta.CodigoParamEncuesta, 3, 1,
            1, 1, encuesta.CodigoTerminal, encuesta.Observaciones, dt,
            out sPVError, out sError);

            if (grabarEncuesta)
            {
                if (sPVError.Length == 0)
                {
                    respuesta.CodigoError = "0";
                    respuesta.DescripcionError = "CREA AGRADECE POR SU RESPUESTA";
                    respuesta.TipoError = "Sin errores";
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al grabar la encuesta.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.CodigoError = "2";
                    respuesta.DescripcionError = sPVError;
                    respuesta.TipoError = "ERROR DE BASE DE DATOS";
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al grabar la encuesta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = mensajeError;
                respuesta.TipoError = "ERROR DE BASE DE DATOS";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al grabar la encuesta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.DescripcionError = mensajeError;
            respuesta.TipoError = "ERROR WEB SERVICE";

            return respuesta;
        }
    }
    public clsRespuestasJSON VerificarEstadoEncuesta(string codigoEncuesta, string plataforma)
    {
        string codigoSocio = "0";

        var respuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "", DescripcionError = "" };
        string mensajeError;

        try
        {
            codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

            string sError = "", sPVError = "";

            Conexion();
            var procEncuestas = new clsProcedimientosEncuestas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string estadoEncuesta = procEncuestas.VerificarEstadoEncuesta(int.Parse(codigoSocio), int.Parse(codigoEncuesta), plataforma, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    respuesta.CodigoError = "0";
                    respuesta.DescripcionError = estadoEncuesta;
                    respuesta.TipoError = "Sin errores";
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al verificar estado de encuesta.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.CodigoError = "2";
                    respuesta.DescripcionError = sPVError;
                    respuesta.TipoError = "ERROR DE BASE DE DATOS";
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al verificar estado de encuesta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = mensajeError;
                respuesta.TipoError = "ERROR DE BASE DE DATOS";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al verificar estado de encuesta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.DescripcionError = mensajeError;
            respuesta.TipoError = "ERROR WEB SERVICE";

            return respuesta;
        }
    }
}
