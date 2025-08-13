using CapaConsultas;
using CapaConsultas.Modelos;
using CapaModelo;
using CapaWebServicesREGCIVIL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Configuration;

/// <summary>
/// Summary description for RecursosComunesSmart
/// </summary>
public class RecursosComunesSmart : RecursosBaseService
{
    public RecursosComunesSmart() : base() { }

    public clsRespuestasJSON<MensajesMETA> MostrarMensajeSemillas(string referencia, string productoSmart,  decimal codigoSocio, string dispositivo)
    {
        string sPVError = "";
        clsRespuestasJSON<MensajesMETA> respuesta = new clsRespuestasJSON<MensajesMETA>() {
            sRespuesta = new clsRespuestasJSON { CodigoError = "0" },
            sPayload = new MensajesMETA
            {
                Mensaje = "Gracias por utilizar CREA Móvil, se ha hecho acreedor a un paquete de semillas. Puede retirar su premio en la agencia o ventanilla más cercana.",
                MostrarMensaje = WebConfigurationManager.AppSettings["habilitarMensajeSemillas"] == "S",
                MetaData = "https://crea.fin.ec/canales-atencion/#!/agencias",
                MetaName = "Ver Agencias"
            }
        };

        if (!respuesta.sPayload.MostrarMensaje)
            return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;

            DataSet dsConsulta = (new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                .CargarDatosSql(@"select count(*) consultas from acreedores_premios_smart
                                  where codigo_socio = " + codigoSocio +
                                @"and prod_codigo = 'POP008'
                                  and fecha_sistema >= sysdate - 30", out sError);

            int consultas = int.Parse(dsConsulta.Tables[0].Rows[0]["consultas"].ToString());
            if(consultas > 0)
            {
                respuesta.sPayload.MostrarMensaje = false;
                respuesta.sPayload.Mensaje = null;
                return respuesta;
            }


            bool grabarConsultaEquifax = (new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                    .GrabarAudiIncentivos(referencia, productoSmart, codigoSocio, "POP008", dispositivo, out sPVError,  out sError);

            if(!grabarConsultaEquifax)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sPayload = null;

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "WS_GENERAL",
                    Mensaje = "Error: Mensaje Semillas",
                    IdDispositivo = dispositivo,
                    Plataforma = "APP",
                    Error = sError
                });

                return respuesta;
            }

            if(!string.IsNullOrEmpty(sPVError))
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sPayload = null;

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "WS_GENERAL",
                    Mensaje = "Error: Mensaje Semillas",
                    IdDispositivo = dispositivo,
                    Plataforma = "APP",
                    Error = sPVError
                });

                return respuesta;
            }
        }
        catch(Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sPayload = null;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Mensaje Semillas",
                IdDispositivo = dispositivo,
                Plataforma = "APP",
                Ex = ex
            });
            
        }

        return respuesta;
    }

    public clsRespuestasJSON<DatosRegCivilJson> ObtenerDatosRegCivil(string cedula)
    {
        string sExiste, sMensaje, sPVError, sError, mensajeError;
        clsRespuestasJSON<DatosRegCivilJson> respuesta = new clsRespuestasJSON<DatosRegCivilJson>()
        {
            sRespuesta = new clsRespuestasJSON { CodigoError = "0" },
            sPayload = new DatosRegCivilJson
            {
                Nombres = "",
                Apellidos = "",
                Celular = "",
                Email = "",
            }
        };

        try
        {
            var datosConexionBD = DatosConexionBD;
            DataSet dsConsulta = (new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).ConsultaDatos(cedula, out sExiste, out sMensaje, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    if (sExiste == "S")
                    {
                        clsRegistroCivilProcedimientos RegCivil1 = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet ds = RegCivil1.CargarDatosRegistroCivil(cedula, out sPVError, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                respuesta.sPayload.Nombres = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                respuesta.sPayload.Apellidos = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                                respuesta.sPayload.Celular = ds.Tables[0].Rows[0]["numero_celular"].ToString().Equals("") ? ds.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString() : ds.Tables[0].Rows[0]["numero_celular"].ToString();
                                respuesta.sPayload.Email = ds.Tables[0].Rows[0]["correo_electronico"].ToString().Equals("") ? ds.Tables[0].Rows[0]["EMAIL_SOCIO"].ToString() : ds.Tables[0].Rows[0]["correo_electronico"].ToString();

                                return respuesta;
                            }
                            else
                            {
                                mensajeError = "sPVError : Ha ocurrido un problema al validar cedula.";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_GENERAL",
                                    Mensaje = mensajeError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });

                                respuesta.sRespuesta.CodigoError = "2";
                                respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                respuesta.sRespuesta.DescripcionError = sPVError;

                                return respuesta;
                            }
                        }
                        else
                        {
                            mensajeError = "sError : Ha ocurrido un problema al validar cedula.";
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
                            respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                            respuesta.sRespuesta.DescripcionError = sPVError;

                            return respuesta;
                        }
                    }
                    else
                    {

                        string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                               sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                               sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

                        byte[] sFirma, sFotografia;

                        clsRegistroCivilProcedimientos RegCivil2 = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet ds = RegCivil2.DatosAccesoWebservices(out sPVError, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();
                                ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                            ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), cedula,

                                                                            out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                            out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                            out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                            out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                            out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                            out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                                if (sErrorCapa.Length == 0)
                                {
                                    if (sCodigoError == "000")
                                    {
                                        if ((new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).GuardarDatosRegistroCivil("3", "1",
                                                                                                          cedula, "", sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                          sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                          sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                          out sPVError, out sError))
                                        {
                                            if (sPVError.Length == 0)
                                            {                                                
                                                DataSet ds1 = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarDatosRegistroCivil(cedula, out sPVError, out sError);
                                                if (sError.Length == 0)
                                                {
                                                    if (sPVError.Length == 0)
                                                    {
                                                        respuesta.sPayload.Nombres = ds1.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds1.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                                        respuesta.sPayload.Apellidos = ds1.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds1.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                                                        respuesta.sPayload.Celular = ds1.Tables[0].Rows[0]["numero_celular"].ToString().Equals("") ? ds1.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString() : ds1.Tables[0].Rows[0]["numero_celular"].ToString();
                                                        respuesta.sPayload.Email = ds1.Tables[0].Rows[0]["correo_electronico"].ToString().Equals("") ? ds1.Tables[0].Rows[0]["EMAIL_SOCIO"].ToString() : ds1.Tables[0].Rows[0]["correo_electronico"].ToString();
                                                        
                                                        return respuesta;
                                                    }
                                                    else
                                                    {
                                                        mensajeError = "sPVError : Ha ocurrido un problema al validar cedula.";
                                                        LogError.LogFile(new ErrorParams
                                                        {
                                                            CodigoSocio = "0",
                                                            Forma = "WS_GENERAL",
                                                            Mensaje = mensajeError,
                                                            IdDispositivo = "APP",
                                                            Plataforma = "APP",
                                                            Error = sPVError
                                                        });

                                                        respuesta.sRespuesta.CodigoError = "2";
                                                        respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                                        respuesta.sRespuesta.DescripcionError = sPVError;

                                                        return respuesta;
                                                    }
                                                }
                                                else
                                                {
                                                    mensajeError = "sError : Ha ocurrido un problema al validar cedula.";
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
                                                    respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                                    respuesta.sRespuesta.DescripcionError = sPVError;

                                                    return respuesta;
                                                }
                                            }
                                            else
                                            {
                                                mensajeError = "sPVError : Ha ocurrido un problema al validar cedula.";
                                                LogError.LogFile(new ErrorParams
                                                {
                                                    CodigoSocio = "0",
                                                    Forma = "WS_GENERAL",
                                                    Mensaje = mensajeError,
                                                    IdDispositivo = "APP",
                                                    Plataforma = "APP",
                                                    Error = sPVError
                                                });

                                                respuesta.sRespuesta.CodigoError = "2";
                                                respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                                respuesta.sRespuesta.DescripcionError = sPVError;

                                                return respuesta;
                                            }
                                        }
                                        else
                                        {
                                            mensajeError = "sError : Ha ocurrido un problema al validar cedula.";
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
                                            respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                            respuesta.sRespuesta.DescripcionError = sPVError;

                                            return respuesta;
                                        }

                                    }
                                    else
                                    {
                                        respuesta.sRespuesta.CodigoError = "2";
                                        respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                        respuesta.sRespuesta.DescripcionError = sPVError;

                                        return respuesta;
                                    }
                                }
                                else
                                {

                                    respuesta.sRespuesta.CodigoError = "2";
                                    respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                    respuesta.sRespuesta.DescripcionError = sErrorCapa;

                                    return respuesta;
                                }
                            }
                            else
                            {
                                mensajeError = "sPVError : Ha ocurrido un problema al validar cedula.";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_GENERAL",
                                    Mensaje = mensajeError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });

                                respuesta.sRespuesta.CodigoError = "2";
                                respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                respuesta.sRespuesta.DescripcionError = sPVError;

                                return respuesta;
                            }
                        }
                        else
                        {
                            mensajeError = "sError : Ha ocurrido un problema al validar cedula.";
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
                            respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                            respuesta.sRespuesta.DescripcionError = sPVError;

                            return respuesta;
                        }
                    }
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al validar cedula.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar cedula.";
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
                respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                respuesta.sRespuesta.DescripcionError = sPVError;

                return respuesta;
            }
        }
        catch(Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sPayload = null;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: DATOS REG CIVIL",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
        }

        return respuesta;
    }

}