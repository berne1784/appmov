using CapaConsultas;
using CapaDeDatosCommons;
using CapaSeguridades;
using System;
using System.Data;

/// <summary>
/// Summary description for RecursosSocios
/// </summary>
public class RecursosSocios : RecursosBaseService
{
    public RecursosSocios()
        : base()
    { }

    public Socio ObtenerDatosSocio(string codigoSocio)
    {
        string sError;
        string mensajeError;

        try
        {
            string sql = @"
                SELECT vs.codigo_socio,
                       vs.codigo_sucursal, 
                       vs.codigo_agencia,
                       vs.codigo_empresa,
                       case when vs.codigo_identificacion = 'C' then 'CED'
                            when vs.codigo_identificacion = 'R' then 'RUC'
                            when vs.codigo_identificacion = 'P' then 'PAS' else '-1' end tipo_identificacion, 
                       vs.mcli_numero_id,
                       vs.apellidos,
                       vs.nombres,
                       vs.email,
                       vs.numero_celular_socio as celular,
                       vs.mcli_telef_dir as telefono,
                       vs.codigo_lugar_dir as MCLI_LUGAR_DIR,
                       vs.mcli_calle_prin|| ' ' ||vs.mcli_calle_secu|| ' ' || vs.mcli_numerocasa as direccion
                from v_datos_socios vs
                where vs.codigo_socio = " + codigoSocio;

            var datosConexionBD = DatosConexionBD;
            var proc = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.CargarDatosSql(sql, out sError);
            if (sError.Length != 0)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al momento de obtener la informacion del socio.",
                    Forma = "LISTA DATOS SOCIO"
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }
            if (ds.Tables[0].Rows.Count <= 0)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[No Data] Ha ocurrido un error al momento de obtener la informacion del socio.",
                    Forma = "LISTA DATOS SOCIO"
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }

            var socio = new Socio
            {
                Nombres = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["nombres"].ToString()) ? "" : ds.Tables[0].Rows[0]["nombres"].ToString(),
                Apellidos = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["apellidos"].ToString()) ? "" : ds.Tables[0].Rows[0]["apellidos"].ToString(),
                CodigoSucursal = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["codigo_sucursal"].ToString()) ? -1 : int.Parse(ds.Tables[0].Rows[0]["codigo_sucursal"].ToString()),
                CodigoAgencia = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["codigo_agencia"].ToString()) ? -1 : int.Parse(ds.Tables[0].Rows[0]["codigo_agencia"].ToString()),
                CodigoEmpresa = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["codigo_empresa"].ToString()) ? -1 : int.Parse(ds.Tables[0].Rows[0]["codigo_empresa"].ToString()),
                Id = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString()) ? "" : ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(),
                TipoId = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["tipo_identificacion"].ToString()) ? "" : ds.Tables[0].Rows[0]["tipo_identificacion"].ToString(),
                CodigoSocio = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["codigo_socio"].ToString()) ? "" : ds.Tables[0].Rows[0]["codigo_socio"].ToString(),
                Celular = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["celular"].ToString()) ? "" : ds.Tables[0].Rows[0]["celular"].ToString(),
                Telefono = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["telefono"].ToString()) ? "" : ds.Tables[0].Rows[0]["telefono"].ToString(),
                Email = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["email"].ToString()) ? "" : ds.Tables[0].Rows[0]["email"].ToString(),
                Direccion = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["direccion"].ToString()) ? "" : ds.Tables[0].Rows[0]["direccion"].ToString()
            };

            return socio;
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
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al momento de obtener la informacion del socio.",
                Forma = "LISTA DATOS SOCIO"
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }

    public bool ValidarCuentaSocio(string numeroCuenta, string codigoProducto, string codigoSocio, out string mensajeError)
    {
        string sError, smensajeError, smensajeErrorMed, sErrorMed = string.Empty;
        mensajeError = string.Empty;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var validacion = new clsValidacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool valido = validacion.VerificarCtaSocio(numeroCuenta, codigoProducto, codigoSocio, out smensajeError, out sError);

            if (!valido)
            {
                // valida cueta menor de edad para transaccionar
                var validacion1 = new clsValidacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                bool validomed = validacion1.VerificarCtaMed(numeroCuenta, codigoProducto, codigoSocio, out smensajeErrorMed, out sErrorMed);

                if (validomed)
                {
                    return true;
                }
                else
                {
                    if (!string.IsNullOrEmpty(smensajeError))
                    {
                        mensajeError = smensajeError;
                        return false;
                    }

                    if (!string.IsNullOrEmpty(smensajeErrorMed))
                    {
                        mensajeError = smensajeErrorMed;
                        return false;
                    }

                    if (!string.IsNullOrEmpty(sError))
                    {
                        mensajeError = "[sError] No se pudo validar la cuenta del socio.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            IdDispositivo = "web-app",
                            Plataforma = "web-app",
                            Error = sError,
                            Params = "Cta: " + numeroCuenta + " codProd: " + codigoProducto,
                            Mensaje = mensajeError,
                            Forma = "VALIDA CTA SOCIO"
                        });
                        return false;
                    }

                    if (!string.IsNullOrEmpty(sErrorMed))
                    {
                        mensajeError = "[sError] No se pudo validar la cuenta del socio.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            IdDispositivo = "web-app",
                            Plataforma = "web-app",
                            Error = sErrorMed,
                            Params = "Cta: " + numeroCuenta + " codProd: " + codigoProducto,
                            Mensaje = mensajeError,
                            Forma = "VALIDA CTA SOCIO"
                        });
                        return false;
                    }
                }
            }
            return true;

        }
        catch (Exception ex)
        {
            mensajeError = "[Exception] No se pudo validar la cuenta del socio";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Params = "Cta: " + numeroCuenta + " codProd: " + codigoProducto,
                Mensaje = mensajeError,
                Forma = "VALIDA CTA SOCIO"
            });
            return false;
        }
    }

    public Socio ObtenerDatosSocioContratoAPPWeb(string identificacion)
    {
        string sError;
        string mensajeError;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaInformacionSocioContrato(identificacion, out sMensajeError, out sError);

            if (sError.Length != 0)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = identificacion,
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al momento de obtener la informacion del socio para el contrato en la WEB y APP.",
                    Forma = "LISTA DATOS SOCIO"
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
                return null;
            }
            if (ds.Tables[0].Rows.Count <= 0)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = identificacion,
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[No Data] Ha ocurrido un error al momento de obtener la informacion del socio en el contrato la WEB y APP.",
                    Forma = "LISTA DATOS SOCIO"
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
                return null;
            }

            var socio = new Socio
            {
                Nombres = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString(),
                Apellidos = ds.Tables[0].Rows[0]["APELLIDOS"].ToString(),
                CodigoSucursal = 0,
                CodigoAgencia = 0,
                CodigoEmpresa = 0,
                Id = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(),
                TipoId = "",
                CodigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(),
                Celular = ds.Tables[0].Rows[0]["NUMERO"].ToString(),
                Telefono = "",
                Email = ds.Tables[0].Rows[0]["EMAIL"].ToString(),
                Direccion = "",
            };

            return socio;
        }
        catch (Exception ex)
        {

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = identificacion,
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al momento de obtener la informacion del socio para el contrato APP y WEB.",
                Forma = "LISTA DATOS SOCIO"
            }).DescripcionError;

            if (ex is FriendlyException)
            {
                //   throw;
                return null;
            }
            throw new FriendlyException(mensajeError);
            return null;
        }
    }
}