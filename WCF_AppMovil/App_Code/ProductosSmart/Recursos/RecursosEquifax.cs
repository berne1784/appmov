using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using CapaDeDatosCredito;
using CapaProductosSmart;
using CapaProductosSmart.Modelos;
using CapaWebServicesEQUIFAX;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Descripción breve de RecursosEquifax
/// </summary>
public class RecursosEquifax : RecursosBaseService
{
    public RecursosEquifax() : base() { }


    /// <summary>
    /// Obtiene las credenciales para consultar  web service equifax
    /// </summary>
    /// <returns>Objeto con usuario y clave</returns>
    public CredencialesEquifax ObtenerCredenciales()
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            DataSet ds = (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosUsuarioContrasenaEquifax(out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    return new CredencialesEquifax
                    {
                        Usuario = ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                        Clave = ds.Tables[0].Rows[0]["CLAVE"].ToString()
                    };
                }

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "EQUIFAX: Usuario y clave vacios.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = "EQUIFAX: Usuario y clave vacios."
                });
                return null;
            }

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = sError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            return null;
        }
        catch(Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Obtener credenciales equifax",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }


    /// <summary>
    /// Retorna el score almacenado en la BD si es que existe.
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <returns>-1: Error, 0: NO score registrado, Score</returns>
    public int ObtenerScoreDeudorTablas(long codigoSocio, decimal monto, out string sSegmentacion)
    {
        int error = -1, noScore = 0;
        sSegmentacion = "";

        try
        {
            var datosConexionBD = DatosConexionBD;
            DataSet ds1 = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                            .ConsultarEquifaxTablas("1", codigoSocio.ToString(), monto, out sError);

            if(sError.Length == 0)
            {
                if(ds1.Tables[0].Rows.Count > 0)
                {
                    try
                    {
                        var score = int.Parse(ds1.Tables[0].Rows[0]["SCORE_DEUDOR"].ToString());
                        sSegmentacion = ds1.Tables[0].Rows[0]["RESULTADO"].ToString();
                        if (sSegmentacion.Contains("OK"))
                        {
                            if (sSegmentacion.Length>3)
                                sSegmentacion = sSegmentacion.Substring(3, sSegmentacion.Length - 3);
                        }
                        return score;
                    }
                    catch(Exception ex)
                    {
                        LogError.LogFile(new ExceptionParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "WS_GENERAL",
                            Mensaje = "Excepcion: Conversion Score Deudor Tablas a LONG",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Ex = ex
                        });

                        return error;
                    }
                }

                // Si no hay datos manda 0
                return noScore;
            }

            // Si hay error retorno -1
            return error;
        }
        catch(Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Obtener Score Deudor Tablas",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return error;
        }
    }


    public int ExisteResumenCliente(long codigoSocio)
    {
        int error = 0; 
        int noExiste = 0;
        try
        {
            var datosConexionBD = DatosConexionBD;
            int existe = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                            .ExisteResumenSocio(codigoSocio.ToString(), out sError);

            if (sError.Length == 0)
            {
                // Si no hay datos manda 0
                return existe;
            }

            // Si hay error retorno -1
            return noExiste;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Obtener Score Deudor Tablas",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return error;
        }
    }

    /// <summary>
    /// Obtiene los datos necesarios para consumir servicio de equifax. Ej: datos del socio, garante, conyuge, etc.
    /// </summary>
    /// <param name="codigoProducto">Ej: 61 que es Credito Smart</param>
    /// <param name="codigoGrupo">Se debe enviar el codigo de grupo 2 que es al que pertenece el Credito Smart</param>
    /// <param name="codigoSocio"></param>
    /// <returns>Datos socio, Datos Garante, Datos Tipo Credito</returns>
    public DatosCreditoEquifax ObtenerDatosCreditoEquifax(int codigoProducto, int codigoGrupo, long codigoSocio)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            DataSet dsDatos = (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).EquifaxTipoCredito(codigoProducto.ToString(), codigoGrupo.ToString(), codigoSocio.ToString(), "0", out sError);
            if(sError.Length == 0)
            {
                if(dsDatos.Tables[0].Rows.Count != 0)
                {
                    var datosCreditoEquifax = new DatosCreditoEquifax
                    {
                        DatosTipoCred = new DatosTipoCreditoEquifax { },
                        DatosSocio = new DatosSocioEquifax { },
                        DatosGarante = new DatosGaranteEquifax { }
                    };

                    datosCreditoEquifax.DatosTipoCred.CodigoEquifax = dsDatos.Tables[0].Rows[0]["CODIGO_EQUIFAX"].ToString();

                    if(dsDatos.Tables[1].Rows.Count != 0)
                    {
                        datosCreditoEquifax.DatosSocio.ScoreCompara = int.Parse(dsDatos.Tables[1].Rows[0]["SCORE_COMPARA"].ToString());
                        datosCreditoEquifax.DatosSocio.MensajeScoreCompara = dsDatos.Tables[1].Rows[0]["MENSAJE_SCORE_COMPARA"].ToString();
                        datosCreditoEquifax.DatosSocio.CodigoEstadoCivil = dsDatos.Tables[1].Rows[0]["sing_estado_civil"].ToString();
                        datosCreditoEquifax.DatosSocio.CedulaConyuge = datosCreditoEquifax.DatosSocio.CodigoEstadoCivil == "1" || datosCreditoEquifax.DatosSocio.CodigoEstadoCivil == "5"
                            ? dsDatos.Tables[1].Rows[0]["SING_CEDULA_CONYUGE"].ToString() : "";
                        datosCreditoEquifax.DatosSocio.TipoDocumentoIdConyuge = datosCreditoEquifax.DatosSocio.CodigoEstadoCivil == "1" || datosCreditoEquifax.DatosSocio.CodigoEstadoCivil == "5"
                            ? "C" : "";

                        var tipoResidenciaSocio = dsDatos.Tables[1].Rows[0]["sing_tipo_resid"].ToString();
                        if(tipoResidenciaSocio.Length > 0)
                        {
                            if(tipoResidenciaSocio == "S")
                                datosCreditoEquifax.DatosSocio.TipoResidencia = "P";
                            else if(tipoResidenciaSocio == "P")
                                datosCreditoEquifax.DatosSocio.TipoResidencia = "H";
                            else
                                datosCreditoEquifax.DatosSocio.TipoResidencia = tipoResidenciaSocio;
                        }       
                        else
                        {
                            datosCreditoEquifax.DatosSocio.TipoResidencia = "P";
                        }

                        if(dsDatos.Tables[2].Rows.Count != 0)
                        {
                            datosCreditoEquifax.DatosGarante.CedulaGarante = dsDatos.Tables[2].Rows[0]["NUMERO_ID"].ToString();
                            var estadoCivil = dsDatos.Tables[2].Rows[0]["estado_civil_garante"].ToString();

                            datosCreditoEquifax.DatosGarante.CedulaConyuge = estadoCivil == "1" || estadoCivil == "5"
                                ? dsDatos.Tables[2].Rows[0]["CEDULA_CONY_GARANTE"].ToString() : "";

                            datosCreditoEquifax.DatosGarante.TipoDocumentoIdConyuge = estadoCivil == "1" || estadoCivil == "5"
                                ? "C" : "";

                            var tipoResidenciaGarante = dsDatos.Tables[1].Rows[0]["codigo_residencia"].ToString();
                            if (tipoResidenciaGarante.Length > 0)
                            {
                                if (tipoResidenciaGarante == "S")
                                    datosCreditoEquifax.DatosGarante.TipoResidencia = "P";
                                else if (tipoResidenciaGarante == "P")
                                    datosCreditoEquifax.DatosGarante.TipoResidencia = "H";
                                else
                                    datosCreditoEquifax.DatosGarante.TipoResidencia = tipoResidenciaGarante;
                            }
                            else
                            {
                                datosCreditoEquifax.DatosGarante.TipoResidencia = "P";
                            }                            

                        }
                        else
                        {
                            datosCreditoEquifax.DatosGarante.CedulaGarante = "";
                            datosCreditoEquifax.DatosGarante.CedulaConyuge = "";
                        }

                        return datosCreditoEquifax;
                    }

                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "WS_GENERAL",
                        Mensaje = "EQUIFAX: No existen los datos del socio.",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    return null;
                }

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "WS_GENERAL",
                    Mensaje = "EQUIFAX: No existe el tipo de credito.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }


            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Error: Obtener Datos Credito Equifax",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            return null;
        }
        catch(Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Obtener Datos Credito Equifax",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }

    /// <summary>
    /// Consume servicio web de equifax para obtener el score del socio.
    /// </summary>
    /// <param name="credenciales"></param>
    /// <param name="cedulaSocio"></param>
    /// <param name="datosCredito"></param>
    /// <param name="montoSolicitado"></param>
    /// <param name="plazoMeses"></param>
    /// <param name="tasaInteres"></param>
    /// <returns>-1: Error, -2: Sin consumir equifax por monto maximo superado para poliza, Score deudor</returns>
    public int ObtenerScoreDeudorEquifax(CredencialesEquifax credenciales, string cedulaSocio, DatosCreditoEquifax datosCredito, 
        decimal montoSolicitado, int plazoMeses, decimal tasaInteres, out string resultadoConsulta, string codigoSocio, out string sSegmentacion)
    {
        int idConsulta = 0, error = -1;
        string paramsEnviados = "";
        //paramsEnviados = "Monto: " + montoSolicitado + " PlazoMeses:" + plazoMeses + " TasaInteres:" + tasaInteres;
        string sScoreObtenido = "";
        sSegmentacion = "";
        resultadoConsulta = "OK";
        int codigoProducto = 61; //61 Codigo Credito Smart
        decimal montoSol = montoSolicitado;

        try
        {
            try
            {
                paramsEnviados += " TipoCredito:" + datosCredito.DatosTipoCred.CodigoEquifax;
                //Obtener los valores máximos de los productos smart
                var datosConexionBD = DatosConexionBD;
                DatosMaximosProductoCredito datosMax = (new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).ObtenerDatosMaximosProducto(codigoProducto,out  sPVError, out sError);
                paramsEnviados = "Monto: " + datosMax.MontoMaximo + " PlazoMeses:" + datosMax.PlazoMesesMaximo + " TasaInteres:" + datosMax.TasaInteres;

                // Esta validacion es para el caso especial del socio que podria hacer un credito de hasta $12000
                // por tener una poliza como garantia.
                if (montoSol > datosMax.MontoMaximo)
                {
                    return -2;
                }                

                // Monto maximo pongo 2500 hasta que configuren en equifax el monto maximo de $4000
                if (montoSol > 2500)
                    montoSol = 2500;

                //Plazo Maximo para el tipo de credito NCF
                if (plazoMeses > 24)
                    plazoMeses = 24;



            }
            catch { }

            clsEquifax WS_EQUIFAX = new clsEquifax();
            DataSet dtEquifax = new DataSet();
            WS_EQUIFAX.ObtenerInformacion(credenciales.Usuario, credenciales.Clave, "C", cedulaSocio, "Titular", 0, 0, 0, datosCredito.DatosSocio.TipoResidencia, datosCredito.DatosTipoCred.CodigoEquifax,
                                          montoSol, plazoMeses, datosCredito.DatosSocio.TipoDocumentoIdConyuge, datosCredito.DatosSocio.CedulaConyuge, tasaInteres.ToString().Replace(",", "."),
                                          codigoSocio, montoSolicitado,out dtEquifax, out sMensajeError, out idConsulta);

            if(sMensajeError.Length == 0)
            {
                try
                {
                    sScoreObtenido = "0";
                    if (dtEquifax.Tables["ResultadoSegmentacionCREA"].Columns.Contains("ScoreDeudor"))
                    {
                        sScoreObtenido = dtEquifax.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString().Trim().ToUpper() == "SIN SCORE" ? "0" : dtEquifax.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString().Trim();
                    }

                    sSegmentacion = "";
                    if (dtEquifax.Tables["ResultadoSegmentacionCREA"].Columns.Contains("SegmentacionCliente"))
                    {
                        sSegmentacion = dtEquifax.Tables["ResultadoSegmentacionCREA"].Rows[0]["SegmentacionCliente"].ToString().Trim().ToUpper();
                    }

                    var scoreSocio = int.Parse(sScoreObtenido);
                    return scoreSocio;

                }
                catch(Exception ex)
                {
                    resultadoConsulta = "Excepcion: No se pudo obtener el score de webservice equifax" + " PARAMETROS CONSULTA: ***" + paramsEnviados + "***" + " ***ScoreObtenido:" + sScoreObtenido + "***";
                    LogError.LogFile(new ExceptionParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "Excepcion: No se pudo obtener el score de webservice equifax" + " PARAMETROS CONSULTA: ***" + paramsEnviados + "***" + " ***ScoreObtenido:" + sScoreObtenido + "***",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Ex = ex
                    });

                    return 0;
                }
            }

            resultadoConsulta = sMensajeError + "Id Consulta: " + idConsulta + " PARAMETROS CONSULTA: ***" + paramsEnviados + "***";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = "Error: No se pudo obtener el score de webservice equifax",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sMensajeError + "Id Consulta: " + idConsulta + " PARAMETROS CONSULTA: ***" + paramsEnviados + "***"
            });
            return error;
        }
        catch(Exception ex)
        {
            resultadoConsulta = "Excepcion: No se pudo obtener el score de webservice equifax" + " PARAMETROS CONSULTA: ***" + paramsEnviados + "***" + " ***ScoreObtenido:" + sScoreObtenido + "***";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: No se pudo obtener el score de webservice equifax" + " PARAMETROS CONSULTA: ***" + paramsEnviados + "***" + " ***ScoreObtenido:" + sScoreObtenido + "***",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return error;
        }
    }

    /// <summary>
    /// Guarda el score del socio obtenido de equifax
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <param name="montoSolicitado"></param>
    /// <param name="plazoMeses"></param>
    /// <param name="scoreSocio"></param>
    /// <returns>true si se grabo, false si dio error</returns>
    public bool GrabarConsultaEquifax(long codigoSocio, decimal montoSolicitado, int plazoMeses, int scoreSocio, string plataforma, string resultadoConsulta)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            bool grabarConsultaEquifax = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                    .GuardarEquifax("1", codigoSocio.ToString(), montoSolicitado.ToString().Replace(",", "."), plazoMeses.ToString(), scoreSocio.ToString(), plataforma, resultadoConsulta, out sError);

            if (grabarConsultaEquifax && sError.Length == 0)
                return true;

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Error: Grabar consulta equifax",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            return false;

        }
        catch(Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Grabar consulta equifax",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return false;
        }
    }


    public int getScoreEquifaxNew(string codigoSocio, out string sCodigoError, out string sDescripcionError, out string sSegmentacion)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            DataSet dt = (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).
                         getScoreEquifaxNew(codigoSocio, out sPVError, out sError);

            if (sPVError.Length == 0 && sError.Length == 0 && dt.Tables[0].Rows.Count > 0)
            {
                int number;
                bool isParsable = Int32.TryParse(dt.Tables[0].Rows[0]["SCORE_INTERNO"].ToString(), out number);
                sCodigoError = "";
                sDescripcionError = "";
                sSegmentacion = dt.Tables[0].Rows[0]["CALIFICACION_INTERNA"].ToString();
                return number;
            }
            else
            {
                sCodigoError = "1";
                sDescripcionError = "Score socio no existe";
                sSegmentacion = "";
                return 0;
            }

        }
        catch (Exception ex)
        {
            //LogError.LogFile(new ExceptionParams{CodigoSocio = codigoSocio.ToString(),Forma = "WS_GENERAL",Mensaje = "Excepcion: consulta score interno",IdDispositivo = "APP",Plataforma = "APP",Ex = ex});
            sCodigoError = "-1";
            sDescripcionError = "Error al consultar Score interno socio";
            sSegmentacion = "";
            return -1;
        }
    }


}