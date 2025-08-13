using CapaConsultas;
using CapaControladores;
using CapaCorreos;
using CapaDatos;
using CapaDatosDocumentos;
using CapaDatosRespuestas;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosCommons;
using CapaDeDatosCredito;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
using CapaDeDatosFacilito;
using CapaDeDatosPostgres;
using CapaDeDatosPostgresInfoSocio;
using CapaDeDatosSimuladorCredito;
using CapaModelo;
using CapaSeguridades;
using CapaTransferencias;
using CapaWebService;
using CapaWebService.Modelos;
using CapaWebServicesEQUIFAX;
using CapaWebServicesREGCIVIL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using CapaLicitudes;
using CapaDeDatosBilleteraExterna;
using CapaDatosObjetos;
using Oracle.ManagedDataAccess.Client;
using CapaDeDatosExtremeMediator.Modelos.MunicipioGualaceo;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class Service : IService
{

    clsRespuesta sRespuestaWCF = new clsRespuesta();
    RecursosSmart sRecursosSmart = new RecursosSmart();
    CultureInfo culture = new CultureInfo("es-MX");
    Usuario user = new Usuario();
    string sError, sPVError, sPV_Error, sCodigoMensaje, sMensaje;

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    private RecursosJWT recursosJWT = new RecursosJWT();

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

    //*******************************SIMULADORES******************************
    //************************************************************************
    //************************************************************************
    #region
    //******************DATOS SIMULADOR DE CREDITO*********************************
    private List<clsDatosSimuladorCredito.clsTipoCredito> ListDatosSimulador;
    private List<clsDatosSimuladorCredito.clsPeriodicidad> ListDatosPeriodicidad;
    private List<clsDatosSimuladorCredito.clsTipoTabla> ListDatosTipoTabla;
    public clsDatosSimuladorCredito.clsRespuestaDatosSuimulador DatosTipoCredito(string sUser)
    {
        clsDatosSimuladorCredito.clsRespuestaDatosSuimulador sRespuestaDatoTipoCredtio = new clsDatosSimuladorCredito.clsRespuestaDatosSuimulador();
        try
        {
            Conexion();

            DataSet ds = (new clsSimuladorCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSimular(sUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ListDatosSimulador = new List<clsDatosSimuladorCredito.clsTipoCredito>();
                    ListDatosPeriodicidad = new List<clsDatosSimuladorCredito.clsPeriodicidad>();
                    ListDatosTipoTabla = new List<clsDatosSimuladorCredito.clsTipoTabla>();

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        ListDatosSimulador.Add(new clsDatosSimuladorCredito.clsTipoCredito()
                        {
                            sCodigoGrupo = ds.Tables[0].Rows[i]["codigo_grupo"].ToString(),
                            sDescripcionGrupo = ds.Tables[0].Rows[i]["DESCRIPCION_GRUPO"].ToString(),
                            sDescripcionWeb = ds.Tables[0].Rows[i]["descripcion_web"].ToString(),
                            sOrden = ds.Tables[0].Rows[i]["orden"].ToString(),
                            sCodigoProducto = ds.Tables[0].Rows[i]["codigo_producto"].ToString(),
                            sTasaInteres = ds.Tables[0].Rows[i]["tasa_interes"].ToString().Replace(",", ".")
                        });
                        sRespuestaDatoTipoCredtio.sDatosTipoCredito = ListDatosSimulador;
                    }

                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        ListDatosPeriodicidad.Add(new clsDatosSimuladorCredito.clsPeriodicidad()
                        {
                            sCodigo = ds.Tables[1].Rows[i]["codigo"].ToString(),
                            sDescripcion = ds.Tables[1].Rows[i]["descripcion"].ToString(),
                            sDias = ds.Tables[1].Rows[i]["dias"].ToString(),
                            sOrden = ds.Tables[1].Rows[i]["orden"].ToString(),
                        });
                        sRespuestaDatoTipoCredtio.sDatosPeriodicidad = ListDatosPeriodicidad;
                    }

                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        ListDatosTipoTabla.Add(new clsDatosSimuladorCredito.clsTipoTabla()
                        {
                            sCodigo = ds.Tables[2].Rows[i]["codigo"].ToString(),
                            sDescripcion = ds.Tables[2].Rows[i]["descripcion"].ToString(),
                            sOrden = ds.Tables[2].Rows[i]["orden"].ToString(),
                        });
                        sRespuestaDatoTipoCredtio.sTipoTabla = ListDatosTipoTabla;
                    }

                    sRespuestaWCF.sCodigoError = "0";
                    sRespuestaWCF.sMensaje = "OK";

                    sRespuestaDatoTipoCredtio.s1Respuesta = sRespuestaWCF;

                    return sRespuestaDatoTipoCredtio;
                }
                else
                {
                    string mensajeError = "sPVError: Ha ocurrido un error al momento de Obtener los datos del Simulador de crédito.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "SIMULADORES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPV_Error
                    });

                    sRespuestaWCF.sCodigoError = "1";
                    sRespuestaWCF.sMensaje = sPV_Error;


                    sRespuestaDatoTipoCredtio.s1Respuesta = sRespuestaWCF;

                    return sRespuestaDatoTipoCredtio;
                }
            }
            else
            {
                string mensajeError = "sError: Ha ocurrido un error al momento de Obtener los datos del Simulador de crédito.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "SIMULADORES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaWCF.sCodigoError = "2";
                sRespuestaWCF.sMensaje = mensajeError;

                sRespuestaDatoTipoCredtio.s1Respuesta = sRespuestaWCF;

                return sRespuestaDatoTipoCredtio;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception: Ha ocurrido un error al momento de Obtener los datos del Simulador de crédito.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "SIMULADORES"
            });

            sRespuestaWCF.sCodigoError = "3";
            sRespuestaWCF.sMensaje = mensajeError;

            sRespuestaDatoTipoCredtio.s1Respuesta = sRespuestaWCF;

            return sRespuestaDatoTipoCredtio;
        }
    }

    //****************DATOS RUBROS TABLA DE AMORTIZACION***************************
    private List<clsTablas.clsRubros> ListaRubros;
    private List<clsTablas.clsTablaAmortizacion> TablaAmortizacion;
    private List<clsTablas.clsTotalesTablaAmortizacion> sTotales;
    public clsTablas.clsRespuestaDatosTablas DatosRubrosTablaAmortizacion(string sCodigoSocio, decimal sTasaInteres, string sNumeroCuotas, string sDiasPlazo,
                                                                          string sPlazoMeses, string sCantidadSolicitada, string sCodigoProducto, string sMismoDia, string sNumDias, string sPeriodoGracia,
                                                                          string sTipoTablaAmortizacion, string sTotalRubros, string sTotalRubrosSV, string sFecha, string sUser)
    {
        clsTablas.clsRespuestaDatosTablas sRespuestaDatoRubrosTablaAmortizacion = new clsTablas.clsRespuestaDatosTablas();
        try
        {
            string OUTsPeriodicidad = "";
            Conexion();

            decimal cantSolicitada = decimal.Parse(sCantidadSolicitada);
            //decimal tasaInteres = decimal.Parse(sTasaInteres);

            DataSet ds = (new clsSimuladorCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).GeneraTablas("1", "1", "1", "1", sCodigoSocio, sTasaInteres, sNumeroCuotas, sDiasPlazo,
                                                                                   sPlazoMeses, cantSolicitada, sCodigoProducto, sMismoDia, sNumDias, sPeriodoGracia,
                                                                                   sTipoTablaAmortizacion, sTotalRubros, sTotalRubrosSV, sFecha, sUser,
                                                                                   out OUTsPeriodicidad, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ListaRubros = new List<clsTablas.clsRubros>();
                    TablaAmortizacion = new List<clsTablas.clsTablaAmortizacion>();
                    sTotales = new List<clsTablas.clsTotalesTablaAmortizacion>();

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        ListaRubros.Add(new clsTablas.clsRubros()
                        {
                            sFormaAplica = ds.Tables[0].Rows[i]["forma_aplica"].ToString(),
                            sCodigoOtRubAd = ds.Tables[0].Rows[i]["codigo_ot_rub_ad"].ToString(),
                            sDescripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                            sCodigoProductoCapta = ds.Tables[0].Rows[i]["codigo_producto_capta"].ToString(),
                            sCuenNumeroCuenta = ds.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString(),
                            sTabla = ds.Tables[0].Rows[i]["tabla"].ToString(),
                            sCampo = ds.Tables[0].Rows[i]["campo"].ToString(),
                            sPorcValor = ds.Tables[0].Rows[i]["porc_valor"].ToString().Replace(",", "."),
                            sValor = ds.Tables[0].Rows[i]["valor"].ToString().Replace(",", "."),
                            sValorTotalFlat = ds.Tables[0].Rows[i]["valor_total_flat"].ToString().Replace(",", "."),
                            sValorTotalDistCansol = ds.Tables[0].Rows[i]["valor_total_dist_cansol"].ToString().Replace(",", "."),
                            sValorTotalDistSalcap = ds.Tables[0].Rows[i]["valor_total_dist_salcap"].ToString().Replace(",", "."),
                            sTipoCalculo = ds.Tables[0].Rows[i]["tipo_calculo"].ToString(),
                            sCueCodigo = ds.Tables[0].Rows[i]["cue_codigo"].ToString(),
                            sModificaValor = ds.Tables[0].Rows[i]["modifica_valor"].ToString(),
                            sTipoCta = ds.Tables[0].Rows[i]["tipo_cta"].ToString(),
                        });
                    }

                    sRespuestaDatoRubrosTablaAmortizacion.sDatosRubros = ListaRubros;

                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        TablaAmortizacion.Add(new clsTablas.clsTablaAmortizacion()
                        {
                            sOrdenCuota = ds.Tables[1].Rows[i]["orden_cuota"].ToString(),
                            sFechaVence = Convert.ToDateTime(ds.Tables[1].Rows[i]["fecha_vence"].ToString()).ToString("dd/MM/yyyy"),
                            sSaldo = ds.Tables[1].Rows[i]["saldo"].ToString().Replace(",", "."),
                            sCapital = ds.Tables[1].Rows[i]["capital"].ToString().Replace(",", "."),
                            sInteres = ds.Tables[1].Rows[i]["interes"].ToString().Replace(",", "."),
                            sPago = ds.Tables[1].Rows[i]["pago"].ToString().Replace(",", "."),
                            sRubros = ds.Tables[1].Rows[i]["rubros"].ToString().Replace(",", "."),
                            sTotal = ds.Tables[1].Rows[i]["total"].ToString().Replace(",", "."),
                        });
                    }

                    sRespuestaDatoRubrosTablaAmortizacion.sDatosTablaAmortizacion = TablaAmortizacion;

                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        sTotales.Add(new clsTablas.clsTotalesTablaAmortizacion()
                        {
                            TotalCapital = ds.Tables[2].Rows[i]["total_capital"].ToString().Replace(",", "."),
                            TotalInteres = ds.Tables[2].Rows[i]["total_interes"].ToString().Replace(",", "."),
                            TotalRubros = ds.Tables[2].Rows[i]["total_rubros"].ToString().Replace(",", "."),
                            TotalGeneral = ds.Tables[2].Rows[i]["total_general"].ToString().Replace(",", "."),
                        });
                    }

                    sRespuestaDatoRubrosTablaAmortizacion.sTotales = sTotales;
                    sRespuestaDatoRubrosTablaAmortizacion.sOUTPeriodicidad = OUTsPeriodicidad;

                    sRespuestaWCF.sCodigoError = "0";
                    sRespuestaWCF.sMensaje = "OK";

                    sRespuestaDatoRubrosTablaAmortizacion.s1Respuesta = sRespuestaWCF;

                    return sRespuestaDatoRubrosTablaAmortizacion;
                }
                else
                {
                    string mensajeError = "sPVError : DATOS RUBROS TABLAS DE AMORTIZACIÓN Ha ocurrido un error al momento de Obtener los datos del Rubro y la Tabla de Amortización.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "SIMULADORES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPV_Error
                    });

                    sRespuestaWCF.sCodigoError = "1";
                    sRespuestaWCF.sMensaje = sPV_Error;

                    sRespuestaDatoRubrosTablaAmortizacion.s1Respuesta = sRespuestaWCF;

                    return sRespuestaDatoRubrosTablaAmortizacion;
                }
            }
            else
            {
                string mensajeError = "sError : DATOS RUBROS TABLAS DE AMORTIZACIÓN Ha ocurrido un error al momento de Obtener los datos del Rubro y la Tabla de Amortización.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "SIMULADORES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaWCF.sCodigoError = "1";
                sRespuestaWCF.sMensaje = mensajeError;

                sRespuestaDatoRubrosTablaAmortizacion.s1Respuesta = sRespuestaWCF;

                return sRespuestaDatoRubrosTablaAmortizacion;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : DATOS RUBROS TABLAS DE AMORTIZACIÓN Ha ocurrido un error al momento de Obtener los datos del Rubro y la Tabla de Amortización.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "Exception : DATOS RUBROS TABLAS DE AMORTIZACIÓN Ha ocurrido un error al momento de Obtener los datos del Rubro y la Tabla de Amortización.",
                Forma = "SIMULADORES"
            });

            sRespuestaWCF.sCodigoError = "3";
            sRespuestaWCF.sMensaje = mensajeError;

            sRespuestaDatoRubrosTablaAmortizacion.s1Respuesta = sRespuestaWCF;

            return sRespuestaDatoRubrosTablaAmortizacion;
        }
    }

    //**************DATOS AHORRO PROGRAMADO*************************

    private List<clsAhorroProgramado.clsTablaAhProgramado> TablaAhProgramado = new List<clsAhorroProgramado.clsTablaAhProgramado>();
    private List<clsAhorroProgramado.clsTotalesAhProgramado> TotalesAhProgramado = new List<clsAhorroProgramado.clsTotalesAhProgramado>();
    public clsAhorroProgramado.clsRespuestaDatosAhProgramado DatosAhorroProgramado(string sCodigoProducto, string sCodigoAhProgramado,
                                                                                  string sCodigoPeriodicidad, string sNumeroCuotas, string sAportePeriodico)
    {
        clsAhorroProgramado.clsRespuestaDatosAhProgramado sRespuestaAhorroPorgramado = new clsAhorroProgramado.clsRespuestaDatosAhProgramado();

        try
        {
            string sOUTTasaInteres = "";
            Conexion();

            DataSet ds = (new clsSimuladorCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CalculaAhorrorProgramado("1", "3", "1", sCodigoProducto, sCodigoAhProgramado,
                                                                                  sCodigoPeriodicidad, sNumeroCuotas, sAportePeriodico,
                                                                                  out sOUTTasaInteres, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        TablaAhProgramado.Add(new clsAhorroProgramado.clsTablaAhProgramado()
                        {
                            sOrdenCuota = ds.Tables[0].Rows[i]["orden_cuota"].ToString(),
                            sValorCuota = ds.Tables[0].Rows[i]["valor_cuota"].ToString().Replace(",", "."),
                            sInteres = ds.Tables[0].Rows[i]["interes"].ToString().Replace(",", "."),
                            sValorRubro = ds.Tables[0].Rows[i]["valor_rubro"].ToString().Replace(",", "."),
                            sValorAcumulado = ds.Tables[0].Rows[i]["valor_acumulado"].ToString().Replace(",", "."),
                            sTotal = ds.Tables[0].Rows[i]["total"].ToString().Replace(",", "."),
                            //sFechaVence = ds.Tables[0].Rows[i]["fecha_vence"].ToString(),
                            sFechaVence = Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_vence"].ToString()).ToString("dd/MM/yyyy"),
                            sEstado = ds.Tables[0].Rows[i]["estado"].ToString()
                        });
                    }

                    sRespuestaAhorroPorgramado.sTablaAhProgramado = TablaAhProgramado;

                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        TotalesAhProgramado.Add(new clsAhorroProgramado.clsTotalesAhProgramado()
                        {
                            sTotalCapital = ds.Tables[1].Rows[i]["total_capital"].ToString().Replace(",", "."),
                            sTotalInteres = ds.Tables[1].Rows[i]["total_interes"].ToString().Replace(",", "."),
                            sTotal = ds.Tables[1].Rows[i]["total"].ToString().Replace(",", "."),
                        });
                    }

                    sRespuestaAhorroPorgramado.sTotalAhProgramado = TotalesAhProgramado;
                    sRespuestaAhorroPorgramado.sOUTTasaInteres = sOUTTasaInteres;

                    sRespuestaWCF.sCodigoError = "0";
                    sRespuestaWCF.sMensaje = "OK";

                    sRespuestaAhorroPorgramado.s1Respuesta = sRespuestaWCF;

                    return sRespuestaAhorroPorgramado;
                }
                else
                {
                    string mensajeError = "sPVError : CALCULAR AHORRO PROGRAMADO <br> Ha ocurrido un error al momento de calcular el Ahorro Programado.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "SIMULADORES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPV_Error
                    });

                    sRespuestaWCF.sCodigoError = "1";
                    sRespuestaWCF.sMensaje = sPV_Error;

                    sRespuestaAhorroPorgramado.s1Respuesta = sRespuestaWCF;

                    return sRespuestaAhorroPorgramado;
                }
            }
            else
            {
                string mensajeError = "sError : CALCULAR AHORRO PROGRAMADO <br> Ha ocurrido un error al momento de calcular el Ahorro Programado.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "SIMULADORES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPV_Error
                });

                sRespuestaWCF.sCodigoError = "1";
                sRespuestaWCF.sMensaje = sPV_Error;

                sRespuestaAhorroPorgramado.s1Respuesta = sRespuestaWCF;

                return sRespuestaAhorroPorgramado;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : CALCULAR AHORRO PROGRAMADO <br> Ha ocurrido un error al momento de calcular el Ahorro Programado.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "SIMULADORES"
            });

            sRespuestaWCF.sCodigoError = "3";
            sRespuestaWCF.sMensaje = mensajeError;

            sRespuestaAhorroPorgramado.s1Respuesta = sRespuestaWCF;

            return sRespuestaAhorroPorgramado;
        }
    }


    //**************DATOS CERTIFICADO PLAZO FIJO*************************

    private List<clsPoliza.clsParametros> Parametros = new List<clsPoliza.clsParametros>();

    public clsPoliza.clsRespuestaPoliza ParamtrosPoliza(string sCapital, string sDiasPlazo, string sCodigoSocio)
    {
        clsPoliza.clsRespuestaPoliza sRespuestaPoliza = new clsPoliza.clsRespuestaPoliza();

        try
        {
            string codigoSocio = clsEncriptacion.DecryptStringAES(sCodigoSocio);

            Conexion();
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet ds = (new clsSimuladorCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarP_Certificados_Parametros(codigoSocio, "1", "3", "1", "2", "1", "3", sCapital, sDiasPlazo, "VE", "2", out arr, out sError);
            if (sError.Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Parametros.Add(new clsPoliza.clsParametros()
                    {
                        sCodigoCaptaVista = ds.Tables[0].Rows[i]["codigo_capta_vista"].ToString(),
                        sDescripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                        sTasa = ds.Tables[0].Rows[i]["tasa"].ToString().Replace(",", "."),
                        sPeriodicidad = ds.Tables[0].Rows[i]["periodicidad"].ToString(),
                    });
                }

                sRespuestaPoliza.sParametros = Parametros;

                sRespuestaPoliza.sPermisoCambiaInt = arr[0].ToString();
                sRespuestaPoliza.sTieneRetencion = arr[1].ToString();
                sRespuestaPoliza.sTasaInteres = arr[2].ToString();
                sRespuestaPoliza.sInteres = arr[3].ToString();
                sRespuestaPoliza.sInteresMensual = arr[4].ToString();
                sRespuestaPoliza.sRetencionImpuestos = arr[5].ToString();
                sRespuestaPoliza.sTotal = arr[6].ToString();
                sRespuestaPoliza.sFechaVencimiento = arr[7].ToString();
                sRespuestaPoliza.sDiaVencimiento = arr[8].ToString();

                sRespuestaWCF.sCodigoError = "0";
                sRespuestaWCF.sMensaje = "OK";

                sRespuestaPoliza.s1Respuesta = sRespuestaWCF;

                return sRespuestaPoliza;
            }
            else
            {
                string mensajeError = "sError : CALCULAR AHORRO PROGRAMADO <br> Ha ocurrido un error al momento de calcular el Ahorro Programado.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "SIMULADORES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaWCF.sCodigoError = "1";
                sRespuestaWCF.sMensaje = mensajeError;

                sRespuestaPoliza.s1Respuesta = sRespuestaWCF;

                return sRespuestaPoliza;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : CALCULAR AHORRO PROGRAMADO <br> Ha ocurrido un error al momento de calcular el Ahorro Programado.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "SIMULADORES"
            });

            sRespuestaWCF.sCodigoError = "3";
            sRespuestaWCF.sMensaje = mensajeError;

            sRespuestaPoliza.s1Respuesta = sRespuestaWCF;

            return sRespuestaPoliza;
        }
    }

    public clsValidaValorCredito.clsRespuestaValorCredito ValidaValorCredito(string sCodigoGrupo, string sValorCredito, decimal sInputTasaInteres)
    {
        clsValidaValorCredito.clsRespuestaValorCredito sRespuestaValidaValorCredito = new clsValidaValorCredito.clsRespuestaValorCredito();
        string sOUTTasaInteres = "";
        try
        {
            Conexion();
            DataSet ds = (new clsSimuladorCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).ValidaValorCredito(sCodigoGrupo, sValorCredito, sInputTasaInteres,
                                                                                                      out sOUTTasaInteres, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    sRespuestaValidaValorCredito.sTasaInteres = sOUTTasaInteres;

                    sRespuestaWCF.sCodigoError = "0";
                    sRespuestaWCF.sMensaje = "OK";

                    sRespuestaValidaValorCredito.s1Respuesta = sRespuestaWCF;

                    return sRespuestaValidaValorCredito;
                }
                else
                {
                    string mensajeError = "sPVError : VALIDA VALOR CRÉDITO <br> Ha ocurrido un error al momento de Validar el Valor del Crédito";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "SIMULADORES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPV_Error
                    });

                    sRespuestaWCF.sCodigoError = "1";
                    sRespuestaWCF.sMensaje = sPV_Error;

                    sRespuestaValidaValorCredito.s1Respuesta = sRespuestaWCF;

                    return sRespuestaValidaValorCredito;
                }
            }
            else
            {
                string mensajeError = "sError : VALIDA VALOR CRÉDITO <br> Ha ocurrido un error al momento de Validar el Valor del Crédito";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "SIMULADORES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaWCF.sCodigoError = "1";
                sRespuestaWCF.sMensaje = mensajeError;

                sRespuestaValidaValorCredito.s1Respuesta = sRespuestaWCF;

                return sRespuestaValidaValorCredito;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : VALIDA VALOR CRÉDITO <br> Ha ocurrido un error al momento de Validar el Valor del Crédito";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "SIMULADORES"
            });

            sRespuestaWCF.sCodigoError = "3";
            sRespuestaWCF.sMensaje = mensajeError;

            sRespuestaValidaValorCredito.s1Respuesta = sRespuestaWCF;

            return sRespuestaValidaValorCredito;
        }
    }
    #endregion
    //*****************************FIN SIMULADORES****************************
    //************************************************************************
    //************************************************************************

    //***************************CERTIFICADO DIGITAL**************************
    //************************************************************************
    //************************************************************************

    //***********************FIN CERTIFICADO DIGITAL**************************
    //************************************************************************
    //************************************************************************

    //***********************Consulta Novacion
    public clsConsultaNovacion ConsultarNovacion(string sCodSocio)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<ConsultaNovacion> datos = new List<ConsultaNovacion>();
        clsConsultaNovacion resp = new clsConsultaNovacion();

        try
        {
            Conexion();
            DataSet ds = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                .ConsultaNovacion(sCodSocio, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables.Count == 1)
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            datos.Add(new ConsultaNovacion()
                            {
                                NumCredito = ds.Tables[0].Rows[i]["numero_credito"].ToString(),
                                FechaCredito = Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"),
                                MontoSolicitado = ds.Tables[0].Rows[i]["monto_solicitado"].ToString().Replace(",", "."),
                                SaldoCapital = ds.Tables[0].Rows[i]["Saldo_Capital"].ToString().Replace(",", "."),
                                Interes = ds.Tables[0].Rows[i]["interes"].ToString(),
                                Checkbox = ds.Tables[0].Rows[i]["Checkbox"].ToString() == "S",
                                Mostrar = Convert.ToDateTime(Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"))
                                    != Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"))
                            });

                        }

                    resp.datos = datos;

                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    resp.sRespuesta = sRespuesta;
                    return resp;
                }
                else
                {
                    string mensajeError = "sPVError : Consultar novacion. Ha ocurrido un problema al consultar la novacion.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuestaWCF.sCodigoError = "1";
                    sRespuestaWCF.sMensaje = sPVError;

                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sPVError;

                    resp.sRespuesta = sRespuesta;
                    return resp;
                }
            }
            else
            {
                string mensajeError = "sError : Consultar novacion. Ha ocurrido un problema al consultar la novacion.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaWCF.sCodigoError = "1";
                sRespuestaWCF.sMensaje = mensajeError;

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = sError;

                resp.sRespuesta = sRespuesta;
                return resp;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : Consultar novacion. Ha ocurrido un problema al consultar la novacion.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "WS_GENERAL"
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            resp.sRespuesta = sRespuesta;

            return resp;
        }
    }

    //*************************ACTUALIZAR FOTO
    public FotoJSON UpdatePhoto(string sCodSocio)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        FotoJSON update = new FotoJSON();

        string codigoSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        try
        {
            bool tryUpdate = false;

            Conexion();
            DataSet ds = (new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CheckPhotoUpdate(codigoSocio, out tryUpdate, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    byte[] bytes1 = (byte[])(ds.Tables[0].Rows[0]["Fotografia"]);

                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    update.sRespuesta = sRespuesta;
                    update.fotoModel = new FotoModel()
                    {
                        update = tryUpdate,
                        photo = Convert.ToBase64String(bytes1, 0, bytes1.Length)
                    };
                    return update;
                }
                else
                {
                    string mensajeError = "sPVError : Actualizar Foto. Ha ocurrido un problema al actualizar la foto del socio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    update.sRespuesta = sRespuesta;
                    update.fotoModel = new FotoModel()
                    {
                        update = false,
                        photo = null
                    };
                    return update;
                }
            }
            else
            {
                string mensajeError = "sError : Actualizar Foto. Ha ocurrido un problema al actualizar la foto del socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                update.sRespuesta = sRespuesta;
                update.fotoModel = new FotoModel()
                {
                    update = false,
                    photo = null
                };
                return update;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : Actualizar Foto. Ha ocurrido un problema al actualizar la foto del socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "WS_GENERAL"
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            update.sRespuesta = sRespuesta;
            update.fotoModel = new FotoModel()
            {
                update = false,
                photo = null
            };
            return update;
        }
    }

    //*************************GRABAR ULTIMO ACCESO
    public clsRespuestasJSON GrabarUltAcceso(string sUser, string Lat, string Lon, string Platform, string Device, string idDevice)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        try
        {
            string Usuario = clsEncriptacion.DecryptStringAES(sUser);

            Conexion();
            (new clsAutenticacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).GrabarUltimoAcceso(
                Usuario, Lat, Lon, Platform, Device, idDevice, out sPVError, out sError
            );

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    string mensajeError = "sPVError : GRABAR UTL. ACCESO. Ha ocurrido un problema al grabar el ultimo acceso.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = idDevice + " " + Device,
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;
                    return sRespuesta;
                }
            }
            else
            {
                string mensajeError = "sError : GRABAR UTL. ACCESO. Ha ocurrido un problema al grabar el ultimo acceso.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = idDevice + " " + Device,
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;
                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : GRABAR UTL. ACCESO. Ha ocurrido un problema al grabar el ultimo acceso.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = idDevice + " " + Device,
                Plataforma = "APP",
                Ex = ex,
                Mensaje = mensajeError,
                Forma = "WS_GENERAL"
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;
            return sRespuesta;
        }
    }

    //*************************CANTON/PARROQUIA
    public CantonesParroquias ObtenerCantonParroquia()
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        CantonesParroquias Parroquias = new CantonesParroquias();
        List<clsCantonParroquiaJSON> lista = new List<clsCantonParroquiaJSON>();

        try
        {
            Conexion();
            clsLineaCredito _lineacred = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacred.CargarCantonParroquia("", out sError);

            if (sError.Length == 0)
            {

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    lista.Add(new clsCantonParroquiaJSON()
                    {
                        codigo = ds.Tables[0].Rows[i]["codigo"].ToString(),
                        descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString()
                    });
                }

                Parroquias.parroquias = lista;
                Parroquias.sRespuesta = sRespuesta;

                return Parroquias;
            }
            else
            {
                string mensajeError = "sError : LUGAR. Ha ocurrido un problema al recuperar la descripcion del lugar.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                Parroquias.sRespuesta = sRespuesta;
                return Parroquias;
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : LUGAR. Ha ocurrido un problema al recuperar la descripcion del lugar.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e,
                Mensaje = mensajeError,
                Forma = "WS_GENERAL"
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            Parroquias.sRespuesta = sRespuesta;
            return Parroquias;
        }
    }

    //**************************VERIFICAR SI ES PERSONA JURIDICA O NATURAL    
    public clsRespuestasJSON VerificarPersonaJuridicaNatural(string sCodigoSocio)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        InfoPersonalJSON InfoPersonal = new InfoPersonalJSON();

        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);

            if (sError.Length == 0)
            {
                string acceso = ds.Tables[0].Rows[0]["Es_vinculado"].ToString() == "S"
                    ? "S" : ds.Tables[0].Rows[0]["sing_tipopersona"].ToString();

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = acceso;
                sRespuesta.DescripcionError = "";

                return sRespuesta;
            }
            else
            {
                string mensajeError = "sError : VALIDACION TIPO PERSONA. Ha ocurrido un problema al validar el tipo de persona.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;
                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : VALIDACION TIPO PERSONA. Ha ocurrido un problema al validar el tipo de persona.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e,
                Mensaje = mensajeError,
                Forma = "WS_GENERAL"
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //*************************INFO PERSONAL CREDILINEA
    public InfoPersonalJSON ObtenerInfoPersonal(string sCodigoSocio)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        InfoPersonalJSON InfoPersonal = new InfoPersonalJSON();

        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                InfoPersonal.sRespuesta = sRespuesta;
                InfoPersonal.id = ds.Tables[0].Rows[0]["numero_id"].ToString();
                InfoPersonal.nombres = ds.Tables[0].Rows[0]["nombres"].ToString();
                InfoPersonal.lugar_nacimiento = ds.Tables[0].Rows[0]["lug_nacimiento"].ToString();
                InfoPersonal.genero = ds.Tables[0].Rows[0]["genero"].ToString();
                InfoPersonal.fecha_nacimiento = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_nacimiento"].ToString()).ToString("dd/MM/yyyy");
                InfoPersonal.estado_civil = ds.Tables[0].Rows[0]["estado_civil"].ToString();

                return InfoPersonal;
            }
            else
            {
                string mensajeError = "sError : CREDITO SMART. Ha ocurrido un problema al cargar informacion personal.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "CREDITO_SMART",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                InfoPersonal.sRespuesta = sRespuesta;
                return InfoPersonal;
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : CREDITO SMART. Ha ocurrido un problema al cargar informacion personal.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e,
                Mensaje = mensajeError,
                Forma = "CREDITO_SMART"
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            InfoPersonal.sRespuesta = sRespuesta;
            return InfoPersonal;
        }
    }

    //*************************INFO CONTACTO CREDILINEA
    public InfoContactoJSON ObtenerInfoContacto(string sCodigoSocio)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        InfoContactoJSON InfoContacto = new InfoContactoJSON();

        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                InfoContacto.sRespuesta = sRespuesta;
                InfoContacto.telefono = ds.Tables[1].Rows[0]["NumTelf_convencional"].ToString();
                InfoContacto.celular = ds.Tables[1].Rows[0]["NumTelf_celular"].ToString();
                InfoContacto.email = ds.Tables[1].Rows[0]["email"].ToString();
                InfoContacto.codigo_canton_parroquia = ds.Tables[1].Rows[0]["codigo"].ToString();
                InfoContacto.sector = ds.Tables[1].Rows[0]["sector"].ToString();
                InfoContacto.calle_principal = ds.Tables[1].Rows[0]["calleprincipal"].ToString();
                InfoContacto.numero_casa = ds.Tables[1].Rows[0]["numero"].ToString();
                InfoContacto.calle_secundaria = ds.Tables[1].Rows[0]["callesecundaria"].ToString();
                InfoContacto.referencia = ds.Tables[1].Rows[0]["referencia"].ToString();
                InfoContacto.num_reg_dir = ds.Tables[1].Rows[0]["num_registro_dir"].ToString();

                return InfoContacto;

            }
            else
            {
                string mensajeError = "sError : CREDITO SMART. Ha ocurrido un problema al cargar informacion contacto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "CREDITO_SMART",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                InfoContacto.sRespuesta = sRespuesta;
                return InfoContacto;
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : CREDITO SMART. Ha ocurrido un problema al cargar informacion contacto.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "CREDITO_SMART",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            InfoContacto.sRespuesta = sRespuesta;
            return InfoContacto;
        }
    }

    //*************************INFO TRABAJO ACTUAL CREDILINEA
    public InfoTrabajoActualJSON ObtenerTrabajoActual(string sCodigoSocio)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        InfoTrabajoActualJSON InfoTrabajoActual = new InfoTrabajoActualJSON();

        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                InfoTrabajoActual.sRespuesta = sRespuesta;

                InfoTrabajoActual.razon_social = ds.Tables[2].Rows[0]["RAZON_SOCIAL"].ToString();
                InfoTrabajoActual.direccion = ds.Tables[2].Rows[0]["DIRECCION"].ToString();
                InfoTrabajoActual.telefono = ds.Tables[2].Rows[0]["TELEFONO"].ToString();
                InfoTrabajoActual.observaciones = ds.Tables[2].Rows[0]["OBSERVACIONES"].ToString();
                InfoTrabajoActual.num_reg_trabajo = ds.Tables[2].Rows[0]["num_registro_trab"].ToString();

                return InfoTrabajoActual;
            }
            else
            {
                string mensajeError = "sError : CREDITO SMART. Ha ocurrido un problema al cargar informacion de trabajo actual.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "CREDITO_SMART",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                InfoTrabajoActual.sRespuesta = sRespuesta;
                return InfoTrabajoActual;
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : CREDITO SMART. Ha ocurrido un problema al cargar informacion de trabajo actual.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "CREDITO_SMART",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            InfoTrabajoActual.sRespuesta = sRespuesta;
            return InfoTrabajoActual;
        }
    }

    //***********************AYUDAS SMART
    public clsSmartJSON<List<AyudasSmart>> InfoAyudasSmart()
    {
        return sRecursosSmart.InfoAyudasSmart();
    }

    //***********************TABLA AMORTIZACION CREDILINEA V2
    public TablaAmortizacionCredilinea ObtenerTablaAmortizacionCredilineaV2(string codigosocio, string codigoproducto, string monto, string plazonumcuotas, string tipoamortiza, string tipoGarantia, string referenciaGarantia, string codigoProductoGarantia, string fechaPrimerPago)
    {
        string codsocio = clsEncriptacion.DecryptStringAES(codigosocio);
        RecursosCreditoSmart recursos = new RecursosCreditoSmart(null);

        // Si no posee una garantia de plazo fijo
        if (tipoGarantia != "04")
        {
            try
            {
                DateTime fechaActual = DateTime.Now;
                DateTime fechaMin = fechaActual.AddMonths(1);
                DateTime fechaMax = fechaMin.AddDays(45);
                DateTime fecha = Convert.ToDateTime(fechaPrimerPago);

                if (fecha.Date < fechaMin.Date || fecha.Date > fechaMax.Date)
                {
                    string mensajeError = "sPVError : CREDITO SMART. Debe escoger una fecha de primer pago entre: " + fechaMin.ToString("dd/MM/yyyy") + " y " + fechaMax.ToString("dd/MM/yyyy");
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codsocio,
                        Forma = "CREDITO_SMART",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = mensajeError + " - Fecha Enviada: " + fechaPrimerPago
                    });

                    recursos.guardarRegistroFlujoCreditoSmartSocio(codsocio, "1", "", "PASO 6-1", "Consulta Tabla de Amortizacion",
                    "", "Monto: " + monto + " Plazo: " + plazonumcuotas + " TipoGrantia: " + tipoGarantia + " Garantia: " + referenciaGarantia + " Amortizacion: " + tipoamortiza, "", mensajeError, "APP");

                    return new TablaAmortizacionCredilinea()
                    {
                        sRespuesta = new clsRespuestasJSON()
                        {
                            CodigoError = "2",
                            TipoError = "ERROR DE INFORMACION",
                            DescripcionError = mensajeError,
                        },
                        listaImpCred = null,
                        listaRubros = null,
                        listaTablaAmortiza = null
                    };
                }

                if (fecha.Day <= 2 || fecha.Day >= 25)
                {
                    string mensajeError = "sPVError : CREDITO SMART. La fecha de primer pago debe estar comprendida entre los dias 3 y 24 de cada mes";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codsocio,
                        Forma = "CREDITO_SMART",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = mensajeError + " - Fecha Enviada: " + fechaPrimerPago
                    });

                    recursos.guardarRegistroFlujoCreditoSmartSocio(codsocio, "1", "", "PASO 6-1", "Consulta Tabla de Amortizacion",
                    "", "Monto: " + monto + " Plazo: " + plazonumcuotas + " TipoGrantia: " + tipoGarantia + " Garantia: " + referenciaGarantia + " Amortizacion: " + tipoamortiza, "", mensajeError, "APP");

                    return new TablaAmortizacionCredilinea()
                    {
                        sRespuesta = new clsRespuestasJSON()
                        {
                            CodigoError = "2",
                            TipoError = "ERROR DE INFORMACION",
                            DescripcionError = mensajeError,
                        },
                        listaImpCred = null,
                        listaRubros = null,
                        listaTablaAmortiza = null
                    };
                }
            }
            catch { }
        }

        try
        {
            Conexion();
            //Temporal
            //fechaPrimerPago = "2023-09-24T14:35:18.307Z";
            DataSet ds = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarTablaAmortizacionV2(codsocio, codigoproducto, monto, plazonumcuotas, tipoamortiza, tipoGarantia, referenciaGarantia, codigoProductoGarantia, fechaPrimerPago, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    List<clsImpCredJSON> listaImpCred = new List<clsImpCredJSON>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        listaImpCred.Add(new clsImpCredJSON()
                        {
                            codigo_tipo_impuesto = ds.Tables[0].Rows[i]["CODIGO_TIPO_IMPUESTO"].ToString(),
                            descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            tabla = ds.Tables[0].Rows[i]["TABLA"].ToString(),
                            campo = ds.Tables[0].Rows[i]["CAMPO"].ToString(),
                            valor_procentaje = ds.Tables[0].Rows[i]["VALOR_PORC"].ToString(),
                            valor = Convert.ToDecimal(ds.Tables[0].Rows[i]["VALOR"].ToString()).ToString("#####0.00"),
                            valor_total = Convert.ToDecimal(ds.Tables[0].Rows[i]["VALOR_TOTAL"].ToString()).ToString("#####0.00"),
                            modifica_interes = ds.Tables[0].Rows[i]["MODIFICA_INTERES"].ToString()
                        });
                    }

                    List<clsRubrosTAJSON> listaRubros = new List<clsRubrosTAJSON>();
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        listaRubros.Add(new clsRubrosTAJSON()
                        {
                            forma_aplica = ds.Tables[1].Rows[i]["FORMA_APLICA"].ToString(),
                            codigo_ot_rub_ad = ds.Tables[1].Rows[i]["CODIGO_OT_RUB_AD"].ToString(),
                            descripcion = ds.Tables[1].Rows[i]["DESCRIPCION"].ToString(),
                            codigo_producto_capta = ds.Tables[1].Rows[i]["CODIGO_PRODUCTO_CAPTA"].ToString(),
                            cuen_numero_cuenta = ds.Tables[1].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            tabla = ds.Tables[1].Rows[i]["TABLA"].ToString(),
                            campo = ds.Tables[1].Rows[i]["CAMPO"].ToString(),
                            procentaje_valor = ds.Tables[1].Rows[i]["PORC_VALOR"].ToString(),
                            valor = Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR"].ToString()).ToString("#####0.00"),
                            valor_total_flat = Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR_TOTAL_FLAT"].ToString()).ToString("#####0.00"),
                            valor_total_dist_cansol = Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR_TOTAL_DIST_CANSOL"].ToString()).ToString("#####0.00"),
                            valor_total_dist_salcap = Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR_TOTAL_DIST_SALCAP"].ToString()).ToString("#####0.00"),
                            tipo_calculo = ds.Tables[1].Rows[i]["TIPO_CALCULO"].ToString(),
                            cue_codigo = ds.Tables[1].Rows[i]["CUE_CODIGO"].ToString(),
                            modifica_valor = ds.Tables[1].Rows[i]["MODIFICA_VALOR"].ToString(),
                            tipo_cuenta = ds.Tables[1].Rows[i]["TIPO_CTA"].ToString()
                        });
                    }

                    List<clsTablaAmortizaJSON> listaTabla = new List<clsTablaAmortizaJSON>();
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        listaTabla.Add(new clsTablaAmortizaJSON()
                        {
                            orden_cuota = ds.Tables[2].Rows[i]["ORDEN_CUOTA"].ToString(),
                            fecha_vence = Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA_VENCE"].ToString()).ToString("dd/MM/yyyy"),
                            saldo = Convert.ToDecimal(ds.Tables[2].Rows[i]["SALDO"].ToString()).ToString("#####0.00"),
                            capital = Convert.ToDecimal(ds.Tables[2].Rows[i]["CAPITAL"].ToString()).ToString("#####0.00"),
                            interes = Convert.ToDecimal(ds.Tables[2].Rows[i]["INTERES"].ToString()).ToString("#####0.00"),
                            pago = Convert.ToDecimal(ds.Tables[2].Rows[i]["PAGO"].ToString()).ToString("#####0.00"),
                            rubros = Convert.ToDecimal(ds.Tables[2].Rows[i]["RUBROS"].ToString()).ToString("#####0.00"),
                            total = Convert.ToDecimal(ds.Tables[2].Rows[i]["TOTAL"].ToString()).ToString("#####0.00")
                        });
                    }
                    recursos.guardarRegistroFlujoCreditoSmartSocio(codsocio, "1", "", "PASO 6-1", "Consulta Tabla de Amortizacion",
                    "", "Monto: " + monto + " Plazo: " + plazonumcuotas + " TipoGrantia: " + tipoGarantia + " Garantia: " + referenciaGarantia + " Amortizacion: " + tipoamortiza, "Lista tabla de amortizacion", "", "APP");
                    // Validacion de Flujo de caja 31/01/2024

                    bool flujoCaja = recursos.ValidarFlujoCaja(codsocio, listaTabla[0].total, tipoGarantia);

                    if (flujoCaja)
                    {
                        return new TablaAmortizacionCredilinea()
                        {
                            sRespuesta = new clsRespuestasJSON()
                            {
                                CodigoError = "0",
                                TipoError = "",
                                DescripcionError = "",
                            },
                            listaImpCred = listaImpCred,
                            listaRubros = listaRubros,
                            listaTablaAmortiza = listaTabla
                        };

                    }
                    else
                    {
                        string mesjerr = "Estimado socio(a). El valor de la cuota seleccionada supera su capacidad de pago. Por favor, seleccione un plazo mayor, o acérquese a una de nuestras oficinas para actualizar su información de gastos.";
                        if (tipoGarantia == "04") mesjerr = "Estimado socio(a). Para continuar, es necesario actualizar su información de gastos. Por favor, acérquese a nuestra oficina más cercana. Agradecemos su colaboración.";
                        return new TablaAmortizacionCredilinea()
                        {
                            sRespuesta = new clsRespuestasJSON()
                            {
                                CodigoError = "3",
                                TipoError = "ERROR FLUJO DE CAJA",
                                DescripcionError = mesjerr
                            },
                            listaImpCred = null,
                            listaRubros = null,
                            listaTablaAmortiza = null
                        };
                    }

                    // fin de validacion flujo de caja
                }
                else
                {
                    string mensajeError = "sPVError : CREDITO SMART. Ha ocurrido un problema al obtener la tabla de amortizacion.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codsocio,
                        Forma = "CREDITO_SMART",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    recursos.guardarRegistroFlujoCreditoSmartSocio(codsocio, "1", "", "PASO 6-1", "Consulta Tabla de Amortizacion",
                    "", "Monto: " + monto + " Plazo: " + plazonumcuotas + " TipoGrantia: " + tipoGarantia + " Garantia: " + referenciaGarantia + " Amortizacion: " + tipoamortiza, "", mensajeError, "APP");

                    return new TablaAmortizacionCredilinea()
                    {
                        sRespuesta = new clsRespuestasJSON()
                        {
                            CodigoError = "2",
                            TipoError = "ERROR DE INFORMACION",
                            DescripcionError = sPVError,
                        },
                        listaImpCred = null,
                        listaRubros = null,
                        listaTablaAmortiza = null
                    };
                }
            }
            else
            {
                string mensajeError = "sError : CREDITO SMART. Ha ocurrido un problema al obtener la tabla de amortizacion.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codsocio,
                    Forma = "CREDITO_SMART",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                recursos.guardarRegistroFlujoCreditoSmartSocio(codsocio, "1", "", "PASO 6-1", "Consulta Tabla de Amortizacion",
                   "", "Monto: " + monto + " Plazo: " + plazonumcuotas + " TipoGrantia: " + tipoGarantia + " Garantia: " + referenciaGarantia + " Amortizacion: " + tipoamortiza, "", mensajeError, "APP");


                return new TablaAmortizacionCredilinea()
                {
                    sRespuesta = new clsRespuestasJSON()
                    {
                        CodigoError = "1",
                        TipoError = "ERROR DE BASE DE DATOS",
                        DescripcionError = mensajeError,
                    },
                    listaImpCred = null,
                    listaRubros = null,
                    listaTablaAmortiza = null
                };
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : CREDITO SMART. Ha ocurrido un problema al obtener la tabla de amortizacion.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codsocio,
                Forma = "CREDITO_SMART",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            recursos.guardarRegistroFlujoCreditoSmartSocio(codsocio, "1", "", "PASO 6-1", "Consulta Tabla de Amortizacion",
                   "", "Monto: " + monto + " Plazo: " + plazonumcuotas + " TipoGrantia: " + tipoGarantia + " Garantia: " + referenciaGarantia + " Amortizacion: " + tipoamortiza, "", mensajeError, "APP");


            return new TablaAmortizacionCredilinea()
            {
                sRespuesta = new clsRespuestasJSON()
                {
                    CodigoError = "3",
                    TipoError = "ERROR WEB SERVICE",
                    DescripcionError = "" + mensajeError,
                },
                listaImpCred = null,
                listaRubros = null,
                listaTablaAmortiza = null
            };
        }
    }


    //************************GRABAR CALIFICACION CREDITO NEGADO
    public clsRespuestasJSON GrabarCalificacionCreditoNegado(string codigo_socio, string nombre_socio, string codigo_producto, string telefono, string celular, string email, string motivo_no_cumple)
    {
        // codigo_socio, nombre_socio vienen encriptados
        string cod_socio = clsEncriptacion.DecryptStringAES(codigo_socio);
        string nom_socio = clsEncriptacion.DecryptStringAES(nombre_socio);

        try
        {
            Conexion();
            bool grabar = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GrabarCalificacionCredNegado("1", cod_socio, nom_socio,
                codigo_producto, telefono, celular, email, motivo_no_cumple,
                out sPVError, out sError);

            if (sError.Length == 0 && grabar)
            {
                if (sPVError.Length == 0)
                {
                    return new clsRespuestasJSON()
                    {
                        CodigoError = "0",
                        TipoError = "",
                        DescripcionError = ""
                    };
                }
                else
                {
                    string mensajeError = "sPVError : Ha ocurrido un problema al guardar calificacion de credito negado.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = cod_socio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    return new clsRespuestasJSON()
                    {
                        CodigoError = "2",
                        TipoError = "ERROR DE INFORMACION",
                        DescripcionError = sPVError
                    };
                }
            }
            else
            {
                string mensajeError = "sError : Ha ocurrido un problema al guardar calificacion de credito negado.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = cod_socio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return new clsRespuestasJSON()
                {
                    CodigoError = "1",
                    TipoError = "ERROR DE BASE DE DATOS",
                    DescripcionError = "" + mensajeError
                };
            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : Ha ocurrido un problema al guardar calificacion de credito negado.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = cod_socio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            return new clsRespuestasJSON()
            {
                CodigoError = "3",
                TipoError = "ERROR WEB SERVICE",
                DescripcionError = "" + mensajeError
            };
        }
    }

    //************************DESTINO ECONOMICO CREA EN LINEA
    public DestinosEconomicos ObtenerDestinosEconomicos(string codigogrupo)
    {
        DestinosEconomicos DestinosEcoResult = new DestinosEconomicos();
        List<clsDestinoEconomicoJSON> lista = new List<clsDestinoEconomicoJSON>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        try
        {
            Conexion();
            DataSet ds = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarDestinoEconomico(codigogrupo, out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                DestinosEcoResult.sRespuesta = sRespuesta;


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    lista.Add(new clsDestinoEconomicoJSON()
                    {
                        codigo = ds.Tables[0].Rows[i]["codigo"].ToString(),
                        descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString()
                    });
                }

                DestinosEcoResult.lista = lista;
                return DestinosEcoResult;
            }
            else
            {
                string mensajeError = "sError : Ha ocurrido un problema al obtener destinos economicos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                DestinosEcoResult.sRespuesta = sRespuesta;
                return DestinosEcoResult;

            }
        }
        catch (Exception e)
        {
            string mensajeError = "Exception : Ha ocurrido un problema al obtener destinos economicos.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            DestinosEcoResult.sRespuesta = sRespuesta;
            return DestinosEcoResult;
        }
    }

    //***********************DATOS POLIZAS GARANTIAS CREDILINEA
    public ListaPolizasGarantias ListarPolizasGarantia(string codigosocio, string plazo)
    {
        ListaPolizasGarantias resp = new ListaPolizasGarantias();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<clsPolizaCredLinea> polizas = new List<clsPolizaCredLinea>();

        try
        {
            Conexion();
            DataSet ds = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                        .ListarPolizasCredLinea("1", plazo, codigosocio, out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    polizas.Add(new clsPolizaCredLinea()
                    {
                        NumPoliza = ds.Tables[0].Rows[i]["Codigo_Plazo"].ToString(),
                        Capital = ds.Tables[0].Rows[i]["capital"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_vencimiento"].ToString()).ToString("dd/MM/yyyy")
                    });
                }

                // Para probar cuando no hay polizas
                /*polizas.Add(new clsPolizaCredLinea()
                {
                    Capital = "1000",
                    FechaVencimiento = "17/12/2019"
                });*/

                resp.sRespuesta = sRespuesta;
                resp.polizas = polizas;
                return resp;
            }
            else
            {
                string mensajeError = "sError : Ha ocurrido un problema al obtener polizas para garantia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigosocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                resp.sRespuesta = sRespuesta;
                return resp;
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception : Ha ocurrido un problema al obtener polizas para garantia.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigosocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            resp.sRespuesta = sRespuesta;
            return resp;
        }
    }

    //***********************VALIDACION GARANTIAS SOBRE POLIZA CREDILINEA    
    public clsRespuestasJSON ValidarGarantiaPoliza(string codigosocio, string sMonto, string sNumPoliza, string sPlazo)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sCodSocio = clsEncriptacion.DecryptStringAES(codigosocio);
        string mensajeError = "";

        try
        {
            Conexion();
            (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                .ValidarGarantiaSobrePoliza("1", sCodSocio, sMonto, sNumPoliza, sPlazo, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "SIN ERRORES";
                    return sRespuesta;
                }

                mensajeError = "sPVError : Ha ocurrido un problema al validar garantia sobre poliza.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                sRespuesta.CodigoError = "2";
                sRespuesta.DescripcionError = sPVError;
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                return sRespuesta;
            }

            mensajeError = "sError : Ha ocurrido un problema al validar garantia sobre poliza.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = mensajeError;
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            return sRespuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar garantia sobre poliza.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "" + mensajeError;
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            return sRespuesta;
        }
    }

    //***********************CONSULTA EQUIFAX V2
    public clsRespuestasJSON<string> ConsultarEquifaxV2(string sCedula, string sMontoSolicitado, string sTasaInteres, string sCodProducto,
        string sTipoCredito, string sCodigoSocio, string sPlazoMeses, string plataforma)
    {
        clsRespuestasJSON<string> sRespuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };
        string sUsuario, sContrasena, sMensajeError, sTipocCredito, sCedulaConyugeTitular, sScoreCompara = "0", sMensajeScoreCompara = "",
               sCedulaGarante, sCedulaConyugeGarante, sTipoDocumentoConyuge = "", sTipoViviendaSocio, sTipoViviendaGarante = "", sTipoDocumentoConyugeTitular = "";
        int sIdConsulta = 0;
        string mensajeError = "";


        clsEquifax WS_EQUIFAX = new clsEquifax();

        DataSet dsDatos = new DataSet();
        try
        {
            sCedula = clsEncriptacion.DecryptStringAES(sCedula);
            sCodigoSocio = clsEncriptacion.DecryptStringAES(sCodigoSocio);

            Conexion();
            DataSet ds = (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosUsuarioContrasenaEquifax(out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    sUsuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    sContrasena = ds.Tables[0].Rows[0]["CLAVE"].ToString();
                }
                else
                {
                    sRespuesta.sRespuesta.CodigoError = "3";
                    sRespuesta.sRespuesta.DescripcionError = "EQUIFAX: Usuario y clave vacios.";
                    sRespuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "Exception : Ha ocurrido un problema al consultar Equifax.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.sRespuesta.CodigoError = "1";
                sRespuesta.sRespuesta.DescripcionError = mensajeError;
                sRespuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                return sRespuesta;
            }

            #region
            Conexion();
            dsDatos = (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).EquifaxTipoCredito(sCodProducto, sTipoCredito, sCodigoSocio, "0", out sError);
            if (sError.Length == 0)
            {
                if (dsDatos.Tables[0].Rows.Count != 0)
                {
                    sTipocCredito = dsDatos.Tables[0].Rows[0]["CODIGO_EQUIFAX"].ToString();

                    if (dsDatos.Tables[1].Rows.Count != 0)
                    {
                        sScoreCompara = dsDatos.Tables[1].Rows[0]["SCORE_COMPARA"].ToString();
                        sMensajeScoreCompara = dsDatos.Tables[1].Rows[0]["MENSAJE_SCORE_COMPARA"].ToString();

                        // Primero consulta si ya existe en las tablas
                        #region                        
                        Conexion();
                        DataSet ds1 = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                            .ConsultarEquifaxTablas("1", sCodigoSocio, Convert.ToDecimal(sMontoSolicitado), out sError);
                        if (sError.Length == 0)
                        {
                            if (ds1.Tables[0].Rows.Count > 0)
                            {
                                string scoreSocio = ds1.Tables[0].Rows[0]["SCORE_DEUDOR"].ToString();
                                /*if (Convert.ToDecimal(scoreSocio) < Convert.ToDecimal(sScoreCompara))
                                {
                                    sRespuesta.sRespuesta.CodigoError = "3";
                                    sRespuesta.sRespuesta.DescripcionError = sMensajeScoreCompara;
                                    sRespuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                    return sRespuesta;
                                }*/

                                sRespuesta.sRespuesta.CodigoError = "0";
                                sRespuesta.sRespuesta.DescripcionError = "";
                                sRespuesta.sRespuesta.TipoError = "";
                                sRespuesta.sPayload = scoreSocio;
                                return sRespuesta;
                            }
                        }
                        else
                        {
                            mensajeError = "sError : Ha ocurrido un problema al consultar Equifax.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = sCodigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sError
                            });

                            sRespuesta.sRespuesta.CodigoError = "1";
                            sRespuesta.sRespuesta.DescripcionError = mensajeError;
                            sRespuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                            return sRespuesta;
                        }
                        #endregion

                        if (dsDatos.Tables[1].Rows[0]["sing_estado_civil"].ToString() == "1" || dsDatos.Tables[1].Rows[0]["sing_estado_civil"].ToString() == "5")
                        {
                            sCedulaConyugeTitular = dsDatos.Tables[1].Rows[0]["SING_CEDULA_CONYUGE"].ToString();
                            sTipoDocumentoConyugeTitular = "C";
                        }

                        else
                        {
                            sCedulaConyugeTitular = "";
                            sTipoDocumentoConyugeTitular = "";
                        }
                    }
                    else
                    {
                        sCedulaConyugeTitular = "";
                        sTipoDocumentoConyugeTitular = "";
                    }


                    if (dsDatos.Tables[1].Rows[0]["sing_tipo_resid"].ToString().Length != 0)
                    {
                        if (dsDatos.Tables[1].Rows[0]["sing_tipo_resid"].ToString() == "S")
                            sTipoViviendaSocio = "P";
                        else if (dsDatos.Tables[1].Rows[0]["sing_tipo_resid"].ToString() == "P")
                            sTipoViviendaSocio = "H";
                        else
                            sTipoViviendaSocio = dsDatos.Tables[1].Rows[0]["sing_tipo_resid"].ToString();
                    }
                    else
                        sTipoViviendaSocio = "P";


                    if (dsDatos.Tables[2].Rows.Count != 0)
                    {
                        sCedulaGarante = dsDatos.Tables[2].Rows[0]["NUMERO_ID"].ToString();
                        if (dsDatos.Tables[2].Rows[0]["estado_civil_garante"].ToString() == "1" || dsDatos.Tables[2].Rows[0]["estado_civil_garante"].ToString() == "5")
                        {
                            sCedulaConyugeGarante = dsDatos.Tables[2].Rows[0]["CEDULA_CONY_GARANTE"].ToString();
                            sTipoDocumentoConyuge = "C";
                        }
                        else
                        {
                            sCedulaConyugeGarante = "";
                            sTipoDocumentoConyuge = "";
                        }

                        if (dsDatos.Tables[2].Rows[0]["codigo_residencia"].ToString().Length != 0)
                        {
                            if (dsDatos.Tables[2].Rows[0]["codigo_residencia"].ToString() == "S")
                                sTipoViviendaGarante = "P";
                            else if (dsDatos.Tables[2].Rows[0]["codigo_residencia"].ToString() == "P")
                                sTipoViviendaGarante = "H";
                            else
                                sTipoViviendaGarante = dsDatos.Tables[2].Rows[0]["codigo_residencia"].ToString();
                        }
                        else
                            sTipoViviendaGarante = "P";
                    }
                    else
                    {
                        sCedulaGarante = "";
                        sCedulaConyugeGarante = "";
                    }
                }
                else
                {
                    sRespuesta.sRespuesta.CodigoError = "2";
                    sRespuesta.sRespuesta.DescripcionError = "EQUIFAX: No existe el tipo de crédito";
                    sRespuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";
                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al consultar Equifax.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.sRespuesta.CodigoError = "1";
                sRespuesta.sRespuesta.DescripcionError = mensajeError;
                sRespuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                return sRespuesta;
            }
            #endregion

            DataSet dtEquifax = new DataSet();

            WS_EQUIFAX.ObtenerInformacion(sUsuario, sContrasena, "C", sCedula, "Titular", 0, 0, 0, sTipoViviendaSocio, sTipocCredito,
                                          Convert.ToDecimal(sMontoSolicitado), int.Parse(sPlazoMeses), sTipoDocumentoConyugeTitular, sCedulaConyugeTitular, sTasaInteres.Replace('.', '.'),
                                          sCodigoSocio, Convert.ToDecimal(sMontoSolicitado), out dtEquifax, out sMensajeError, out sIdConsulta);
            if (sMensajeError.Length == 0)
            {
                string scoreSocio = dtEquifax.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString();

                Conexion();
                bool grabarConsultaEquifax = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                    .GuardarEquifax("1", sCodigoSocio, sMontoSolicitado, sPlazoMeses, scoreSocio, plataforma, "OK-Service.cs", out sError);

                if (sError.Length != 0 || !grabarConsultaEquifax)
                {
                    mensajeError = "sError : Ha ocurrido un problema al consultar Equifax.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sRespuesta.sRespuesta.CodigoError = "1";
                    sRespuesta.sRespuesta.DescripcionError = mensajeError;
                    sRespuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    return sRespuesta;
                }

                /*if (Convert.ToDecimal(scoreSocio) < Convert.ToDecimal(sScoreCompara))
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = sMensajeScoreCompara;
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    return sRespuesta;
                }*/

                sRespuesta.sRespuesta.CodigoError = "0";
                sRespuesta.sRespuesta.DescripcionError = "";
                sRespuesta.sRespuesta.TipoError = "";
                sRespuesta.sPayload = scoreSocio;
                return sRespuesta;
            }
            else
            {
                mensajeError = "sPVError : Ha ocurrido un problema al consultar Equifax.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError + "Id Consulta: " + sIdConsulta
                });

                sRespuesta.sRespuesta.CodigoError = "3";
                sRespuesta.sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.sRespuesta.TipoError = "Id Consulta: " + sIdConsulta;
                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al consultar Equifax.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.sRespuesta.CodigoError = "3";
            sRespuesta.sRespuesta.DescripcionError = "" + mensajeError;
            sRespuesta.sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            return sRespuesta;
        }
    }

    //**********************TIPOS DE CREDITOS
    public TiposCredito ObtenerTiposCredito(string codigodestinoeconomico)
    {
        TiposCredito result = new TiposCredito();
        List<clsTipoCreditoJSON> lista = new List<clsTipoCreditoJSON>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string mensajeError = "";

        try
        {
            Conexion();
            DataSet ds = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarTipoCredito("1", codigodestinoeconomico, out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                result.sRespuesta = sRespuesta;

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    lista.Add(new clsTipoCreditoJSON()
                    {
                        codigo_producto = ds.Tables[0].Rows[i]["codigo_producto"].ToString(),
                        descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString()
                    });
                }

                result.lista = lista;
                return result;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener tipos de credito.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                result.sRespuesta = sRespuesta;
                return result;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener tipos de credito.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;


            result.sRespuesta = sRespuesta;
            return result;
        }
    }

    //*********************GENERAR CREDITO    
    public clsRespuestasJSON GenerarCreditoLineaV3(string sCodSucursal, string sTasaInteres, string sNombrePdf, string sNombreSocio, string sCedula, string CodigoSocio, string CodigoProducto, string CodigoDestino, string DescripcionDestino,
                                          string MontoSolicitado, string PlazoCuotas, string TipoAmortizacion, string ObservacionCalificacionRequisitos, string sNumCredAnterior1, string sNumCredAnterior2, string sIdDispositivo, string sPlataforma,
                                          string sCodigoPlazo, string fechaPrimerPago, string cuentaDesembolso)
    {
        //string sNumCredAnterior1, string sNumCredAnterior2
        // Esas variables son para la novacion del credito en linea
        // y es porque solo se pueden novar 2 creditos
        // Solo el codigo de socio viene encriptado




        clsRespuestasJSON sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "", TipoError = "" };
        string mensajeError = "";
        string sCodigoSocio = "";

        try
        {
            Conexion();
            sCodigoSocio = clsEncriptacion.DecryptStringAES(CodigoSocio);
            RecursosCreditoSmart recursos = new RecursosCreditoSmart(null);

            bool bloqueado = recursos.sociosBloqueados(sCodigoSocio, "1", "61");

            if (bloqueado)
            {
                sRespuesta.CodigoError = "666";
                sRespuesta.TipoError = "BLOQUEADO CREDITO SMART";
                sRespuesta.DescripcionError = "No puede acceder a un crédito smart";
                return sRespuesta;
            }

            string numcredito = "", pagare = "";

            Boolean grabarTemp = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                .GenerarCredLineaTemp2("1", CodigoProducto, sCodigoSocio, MontoSolicitado, PlazoCuotas, ObservacionCalificacionRequisitos,
                    TipoAmortizacion, out numcredito, sIdDispositivo, sPlataforma, sCodigoPlazo, fechaPrimerPago, cuentaDesembolso, out sPVError, out sError);
            if (grabarTemp && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {

                    Conexion();
                    (new clsDocumentos()).GenerarDocumentos(DescripcionDestino, sNombreSocio, sCedula, sCodigoSocio, numcredito, CodigoProducto,
                        sCodSucursal, PlazoCuotas, sTasaInteres, "", "00", out pagare, out sRespuesta);

                    if (sRespuesta.CodigoError == "0")
                    {
                        Conexion();
                        Boolean grabarCred = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                        .GenerarCredLinea2("1", sCodigoSocio, CodigoProducto, CodigoDestino, DescripcionDestino,
                            MontoSolicitado, PlazoCuotas, TipoAmortizacion, ObservacionCalificacionRequisitos, sNumCredAnterior1,
                            sNumCredAnterior2, numcredito, sIdDispositivo, sPlataforma, sCodigoPlazo, fechaPrimerPago, cuentaDesembolso, out sPVError, out sError);

                        if (grabarCred && sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                sRespuesta.CodigoError = "0";
                                sRespuesta.DescripcionError = "Su credito ha sido generado exitosamente con número de crédito: " + numcredito;
                                sRespuesta.TipoError = pagare;
                                return sRespuesta;
                            }

                            mensajeError = "sPVError : Ha ocurrido un problema al generar credito smart.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = sCodigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sPVError
                            });
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = sPVError;
                            sRespuesta.TipoError = "ERROR DE INFORMACION";

                            Conexion();
                            new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                                .GuardarMensajesErrorCredLinea(numcredito, sRespuesta.DescripcionError, sRespuesta.TipoError, out sPVError, out sError);
                            return sRespuesta;
                        }

                        mensajeError = "sError : Ha ocurrido un problema al generar credito smart.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = sCodigoSocio,
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = mensajeError;
                        sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                        Conexion();
                        new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                            .GuardarMensajesErrorCredLinea(numcredito, sRespuesta.DescripcionError, sRespuesta.TipoError, out sPVError, out sError);
                        return sRespuesta;
                    }


                    // En caso de error de la firma
                    Conexion();
                    Boolean grabarError = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                        .GuardarMensajesErrorCredLinea(numcredito, sRespuesta.DescripcionError, sRespuesta.TipoError, out sPVError, out sError);
                    if (grabarError && sError.Length == 0)
                    {
                        if (sPVError.Length == 0)
                            return sRespuesta;

                        mensajeError = "sPVError : Ha ocurrido un problema al generar credito smart.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = sCodigoSocio,
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });

                        sRespuesta.CodigoError = "3";
                        sRespuesta.TipoError = "ERROR DE INFORMACION";
                        sRespuesta.DescripcionError = sPVError;
                        return sRespuesta;
                    }

                    mensajeError = "sError : Ha ocurrido un problema al generar credito smart.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = mensajeError;
                    return sRespuesta;
                }

                mensajeError = "sPVError : Ha ocurrido un problema al generar credito smart.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                sRespuesta.CodigoError = "2";
                sRespuesta.DescripcionError = sPVError;
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                Conexion();
                new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                    .GuardarMensajesErrorCredLinea(numcredito, sRespuesta.DescripcionError, sRespuesta.TipoError, out sPVError, out sError);
                return sRespuesta;
            }

            mensajeError = "sError : Ha ocurrido un problema al generar credito smart.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = mensajeError;
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            Conexion();
            new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                .GuardarMensajesErrorCredLinea(numcredito, sRespuesta.DescripcionError, sRespuesta.TipoError, out sPVError, out sError);
            return sRespuesta;
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al generar credito smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = "" + mensajeError;
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            return sRespuesta;
        }
    }

    //*********************OBTENER CREDITOS CREDITO EN LINEA
    public clsCreditosLineaCredito ObtenerCreditosCredLinea(string sCodigoSocio, string sFechaIni, string sFechaFin, string sTipoConsulta)
    {
        clsCreditosLineaCredito resp = new clsCreditosLineaCredito();
        List<CreditoLineaCredito> creditos = new List<CreditoLineaCredito>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string mensajeError = "";

        try
        {
            Conexion();
            DataSet ds = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                .ListarCreditos("1", sCodigoSocio, sFechaIni, sFechaFin, sTipoConsulta, out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.DescripcionError = "";
                sRespuesta.TipoError = "";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    creditos.Add(new CreditoLineaCredito()
                    {
                        num_cred = ds.Tables[0].Rows[i]["numero_credito"].ToString(),
                        fecha = Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"),
                        valor = ds.Tables[0].Rows[i]["monto_solicitado"].ToString(),
                        //producto = "CONSUMO PRIORITARIO",
                        producto = ds.Tables[0].Rows[i]["nombre_producto"].ToString(),
                        estado = ds.Tables[0].Rows[i]["estado_cred"].ToString()
                    });
                }

                resp.sRespuesta = sRespuesta;
                resp.creditos = creditos;
                return resp;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al listar los creditos smart.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                resp.sRespuesta = sRespuesta;
                return resp;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al listar los creditos smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = mensajeError;
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";

            resp.sRespuesta = sRespuesta;
            return resp;
        }
    }

    //*********************OBTENER DOCUMENTOS CREDITO EN LINEA
    public clsDocumentosCreditoLinea ObtenerDocumentoCreditoLinea(string sNumCredito, string sTipoDocumento)
    {
        clsDocumentosCreditoLinea resp = new clsDocumentosCreditoLinea();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        DocumentoCreditoLinea documento = new DocumentoCreditoLinea();
        List<DocumentoCreditoLinea> documentos = new List<DocumentoCreditoLinea>();
        string mensajeError = "";

        try
        {
            Conexion();
            DataSet ds = (new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                .ObtenerDocumentoCreditoLinea(sNumCredito, sTipoDocumento, out sError);
            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.DescripcionError = "";
                sRespuesta.TipoError = "";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    documentos.Add(new DocumentoCreditoLinea()
                    {
                        NumCredito = ds.Tables[0].Rows[i]["NUM_CREDITO"].ToString(),
                        CodDocumento = ds.Tables[0].Rows[i]["COD_DOCUMENTO"].ToString(),
                        Documento = ds.Tables[0].Rows[i]["DOCUMENTO"].ToString()
                    });
                }

                resp.sRespuesta = sRespuesta;
                resp.documentos = documentos;

                return resp;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener los documentos del credito smart.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                resp.sRespuesta = sRespuesta;
                return resp;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los documentos del credito smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.DescripcionError = mensajeError;
            sRespuesta.TipoError = "ERROR DE SERVICIO WEB";

            resp.sRespuesta = sRespuesta;
            return resp;
        }
    }

    //*************************TIEMPO SEGURIDAD
    public clsRespuestasJSON TiempoSeguridad(string sOpcion)
    {
        // sOpcion = TOKEN o CREDITO para credito en linea
        // Agregar a produccion

        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError = "", mensajeError = "";
        try
        {
            Conexion();
            clsConsultas _cons = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            int tiempo = _cons.ObtenerTiempoSeguridad(sOpcion, out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = Convert.ToString(tiempo);
                return sRespuesta;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener el tiempo de seguridad. [opcion]=[" + sOpcion + "]";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;
                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener el tiempo de seguridad. [opcion]=[" + sOpcion + "]";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;
            return sRespuesta;
        }
    }


    //*************************CONFIGURACION WEB
    public clsConfiguracionWebJSON Contrato(string sCodigo)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        clsConfiguracionWebJSON config = new clsConfiguracionWebJSON();
        clsContrato contrato = new clsContrato();

        string sPVError, sError, mensajeError = "";

        try
        {
            Conexion();
            clsConfiguracionWeb conf = new clsConfiguracionWeb(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = conf.ConfiguracionWeb(sCodigo, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    contrato.Codigo = ds.Tables[0].Rows[0]["CODIGO"].ToString();
                    contrato.Contrato = contrato.Codigo == "7"
                        ? CONTRATOS.CREDITO_SMART_2
                        : ds.Tables[0].Rows[0]["CONTRATO"].ToString();
                    contrato.Estado = ds.Tables[0].Rows[0]["ESTADO"].ToString();

                    config.sContrato = contrato;

                    config.sRespuesta = sRespuesta;
                    return config;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener configuracion web.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + sPVError;

                    config.sRespuesta = sRespuesta;

                    return config;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener configuracion web.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                config.sRespuesta = sRespuesta;

                return config;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener configuracion web.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            config.sRespuesta = sRespuesta;

            return config;
        }
    }
    //*************************FIN CONFIGURACION WEB

    //*************************PREMIOS APP
    public clsPremioJSON PremiosApp()
    {
        clsPremioJSON listaPremios = new clsPremioJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<Premio> premios = new List<Premio>();

        string sPVError, sError, mensajeError = "";
        Byte[] bytes1;

        try
        {
            Conexion();
            clsProcedimientosPremios procPremios = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procPremios.ListaPremios(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        bytes1 = (byte[])(ds.Tables[0].Rows[i]["FOTO"]);

                        premios.Add(new Premio()
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_OBSEQUIO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Foto = Convert.ToBase64String(bytes1, 0, bytes1.Length),
                            Valor = ds.Tables[0].Rows[i]["VALOR_EQUIVALENCIA"].ToString(),
                            Caracteristica = ds.Tables[0].Rows[i]["CARACTERISTICA"].ToString(),
                            Texto = ds.Tables[0].Rows[i]["TEXTO"].ToString(),
                            Nuevo = ds.Tables[0].Rows[i]["NUEVO"].ToString(),
                        });
                    }

                    listaPremios.premios = premios;
                    listaPremios.sRespuesta = sRespuesta;

                    return listaPremios;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener los premios.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + sPVError;

                    listaPremios.sRespuesta = sRespuesta;

                    return listaPremios;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener los premios.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                listaPremios.sRespuesta = sRespuesta;

                return listaPremios;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los premios.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            listaPremios.sRespuesta = sRespuesta;

            return listaPremios;
        }
    }
    //*************************FIN PREMIOS APP

    //*************************PREMIOS CONDICIONES
    public clsRespuestasJSON PremiosCondiciones()
    {
        Byte[] bytes1;
        string mensajeError = "";

        try
        {
            Conexion();
            DataSet ds = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerCondicionesPremios(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    bytes1 = (byte[])(ds.Tables[0].Rows[0]["FOTO"]);
                    return new clsRespuestasJSON()
                    {
                        CodigoError = "0",
                        TipoError = "",
                        DescripcionError = Convert.ToBase64String(bytes1, 0, bytes1.Length)
                    };
                }

                mensajeError = "sPVError : Ha ocurrido un problema al obtener las condiciones de los premios.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                return new clsRespuestasJSON()
                {
                    CodigoError = "2",
                    TipoError = "ERROR DE INFORMACION",
                    DescripcionError = "" + sPVError
                };
            }

            mensajeError = "sError : Ha ocurrido un problema al obtener las condiciones de los premios.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            return new clsRespuestasJSON()
            {
                CodigoError = "1",
                TipoError = "ERROR DE BASE DE DATOS",
                DescripcionError = "" + mensajeError
            };
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener las condiciones de los premios.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            return new clsRespuestasJSON()
            {
                CodigoError = "3",
                TipoError = "ERROR DE WEB SERVICE",
                DescripcionError = mensajeError
            };
        }
    }

    //************************PREMIOS EQUIVALENCIA
    public clsPremioJSON PremiosEquivApp(string valor)
    {
        clsPremioJSON premio = new clsPremioJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<PremioEquivalente> equiv = new List<PremioEquivalente>();

        string sPVError, sError, mensajeError = "";
        Byte[] bytes1;

        try
        {
            Conexion();
            clsProcedimientosPremios obsequios = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = obsequios.ListaPremiosEquivalencia(valor, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    premio.sRespuesta = sRespuesta;

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        bytes1 = (byte[])(ds.Tables[0].Rows[i]["FOTO"]);

                        equiv.Add(new PremioEquivalente()
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_OBSEQUIO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Valor = ds.Tables[0].Rows[i]["VALOR_EQUIVALENCIA"].ToString(),
                            Foto = Convert.ToBase64String(bytes1, 0, bytes1.Length),
                            Tipo = ds.Tables[0].Rows[i]["TIPO"].ToString(),
                            Predeterminado = ds.Tables[0].Rows[i]["PREDETERMINADO"].ToString(),
                            Orden = ds.Tables[0].Rows[i]["ORDEN"].ToString()
                        });
                    }

                    premio.premiosEquivalentes = equiv;
                    return premio;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener los premios equivalentes.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + sPVError;

                    premio.sRespuesta = sRespuesta;

                    return premio;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener los premios equivalentes.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = "" + mensajeError;

                premio.sRespuesta = sRespuesta;

                return premio;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los premios equivalentes.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return premio;
        }
    }
    //************************FIN PREMIOS EQUIVALENCIA


    //************************PREMIOS PARA ENCAJE
    public clsPremioJSON PremiosDisponibles(string[] puntos)
    {
        clsPremioJSON premio = new clsPremioJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<PremioEquivalente> equiv = new List<PremioEquivalente>();

        string sPVError, sError, mensajeError = "";
        Byte[] bytes1;

        try
        {
            Conexion();
            DataSet ds = null;

            for (int k = 0; k < puntos.Length; k++)
            {
                ds = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ListaPremiosEquivalencia(puntos[k], out sPVError, out sError);

                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            bytes1 = (byte[])(ds.Tables[0].Rows[i]["FOTO"]);

                            equiv.Add(new PremioEquivalente()
                            {
                                Codigo = ds.Tables[0].Rows[i]["CODIGO_OBSEQUIO"].ToString(),
                                Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                                Valor = ds.Tables[0].Rows[i]["VALOR_EQUIVALENCIA"].ToString(),
                                Foto = Convert.ToBase64String(bytes1, 0, bytes1.Length),
                                Tipo = ds.Tables[0].Rows[i]["TIPO"].ToString(),
                                Predeterminado = ds.Tables[0].Rows[i]["PREDETERMINADO"].ToString(),
                                Orden = ds.Tables[0].Rows[i]["ORDEN"].ToString()
                            });
                        }
                    }
                    else
                    {
                        mensajeError = "sPVError : Ha ocurrido un problema al obtener los premios disponibles.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });

                        sRespuesta.CodigoError = "2";
                        sRespuesta.TipoError = "ERROR DE INFORMACION";
                        sRespuesta.DescripcionError = "" + sPVError;

                        premio.sRespuesta = sRespuesta;

                        return premio;
                    }
                }
                else
                {
                    mensajeError = "sError : Ha ocurrido un problema al obtener los premios disponibles.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = "" + mensajeError;

                    premio.sRespuesta = sRespuesta;

                    return premio;
                }
            }

            sRespuesta.CodigoError = "0";
            sRespuesta.TipoError = "SIN ERRORES";
            sRespuesta.DescripcionError = "";

            premio.sRespuesta = sRespuesta;
            premio.premiosEquivalentes = equiv;
            return premio;
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los premios disponibles.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            premio.sRespuesta.CodigoError = "3";
            premio.sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            premio.sRespuesta.DescripcionError = mensajeError;

            return premio;
        }
    }

    //************************CANJE DE PREMIOS  V2 
    public clsRespuestasJSON CanjePremios2(string sCodigoPremio, string sPuntosPremio, string sPlataforma, string sCodigoSucursalRetiro, string sCantidad, string sDescripcion)
    {

        string CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string CodigoSucursal = recursosJWT.ObtenerDatosJWT().CodigoSucursal.ToString();
        string Mensaje = "", CodMoviSalida = "", CodigoMovimiento = "0", mensajeError = "";

        if (decimal.Parse(sPuntosPremio) <= 0)
        {
            return new clsRespuestasJSON()
            {
                CodigoError = "1",
                TipoError = "ERROR DE BASE DE DATOS",
                DescripcionError = "Los puntos deben ser mayores a cero"
            };
        }

        if (int.Parse(sCantidad) <= 0)
        {
            return new clsRespuestasJSON()
            {
                CodigoError = "1",
                TipoError = "ERROR DE BASE DE DATOS",
                DescripcionError = "La cantidad de los productos debe ser mayor a cero"
            };
        }

        try
        {
            Conexion();
            clsProcedimientosPremios procedimientosCanje = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            bool transaccionValida = procedimientosCanje.ValidarCanjePremio(long.Parse(CodigoSocio), int.Parse(sCodigoPremio), decimal.Parse(sPuntosPremio), int.Parse(sCantidad), out sPVError, out sError);
            if (!transaccionValida)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    mensajeError = "sError : No se pudo validar la transaccion para el canje de premio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = CodigoSocio,
                        Forma = "VALIDACION CANJE PREMIOS",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = sPlataforma,
                        Error = sError
                    });

                    return new clsRespuestasJSON()
                    {
                        CodigoError = "1",
                        TipoError = "ERROR DE BASE DE DATOS",
                        DescripcionError = "" + mensajeError
                    };
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    return new clsRespuestasJSON()
                    {
                        CodigoError = "1",
                        TipoError = "ERROR DE BASE DE DATOS",
                        DescripcionError = sPVError
                    };
                }
            }

            procedimientosCanje = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool canje = procedimientosCanje.GrabarTransaccionesPremios2("GRABAR", CodigoSocio, "10",
                                                                                          "APP", System.DateTime.Now.ToString("dd/MM/yyyy"),
                                                                                          "E", sPuntosPremio, "Canje de Puntos",
                                                                                          //"E", sPuntosPremio, "Transaccion generada desde App",
                                                                                          "1", CodigoSucursal,
                                                                                          "3", sPlataforma,
                                                                                          sCantidad, sDescripcion,
                                                                                          // Saldo transa es el codigo de sucursal donde retira el socio
                                                                                          sCodigoSucursalRetiro, "0", System.DateTime.Now.ToString("dd/MM/yyyy"), "N", CodigoMovimiento, sCodigoPremio, out CodMoviSalida, out Mensaje, out sPVError, out sError);
            if (sError.Trim().Length > 0)
            {
                mensajeError = "sError : Ha ocurrido un problema al canjear premio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = CodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = sPlataforma,
                    Error = sError
                });

                return new clsRespuestasJSON()
                {
                    CodigoError = "1",
                    TipoError = "ERROR DE BASE DE DATOS",
                    DescripcionError = "" + mensajeError
                };
            }

            if (sPVError.Trim().Length > 0)
            {
                mensajeError = "sPVError : Ha ocurrido un problema al canjear premio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = CodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = sPlataforma,
                    Error = sPVError
                });

                return new clsRespuestasJSON()
                {
                    CodigoError = "2",
                    TipoError = "ERROR DE INFORMACION",
                    DescripcionError = "" + sPVError
                };
            }

            return new clsRespuestasJSON()
            {
                CodigoError = "0",
                TipoError = "",
                DescripcionError = Mensaje
            };

        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al canjear premio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = CodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = sPlataforma,
                Ex = e
            });

            return new clsRespuestasJSON()
            {
                CodigoError = "3",
                TipoError = "ERROR DE WEB SERVICE",
                DescripcionError = mensajeError
            };
        }
    }

    //*************************CONTACTOS
    public clsContactosJSON Contactos()
    {
        clsContactosJSON contacto = new clsContactosJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError = "", mensajeError = "";

        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.obtenerContacto(out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "SIN ERRORES";
                sRespuesta.DescripcionError = "";

                contacto.sCelular = ds.Tables[0].Rows[0]["NUMERO_CELULAR"].ToString();
                contacto.sTelefono = ds.Tables[0].Rows[0]["TELEFONO"].ToString();
                contacto.sWhatsapp = ds.Tables[0].Rows[0]["NUMERO_WHATSAPP"].ToString();

                contacto.sRespuesta = sRespuesta;

                return contacto;
            }

            mensajeError = "sError : Ha ocurrido un problema al obtener contactos.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            sRespuesta.DescripcionError = mensajeError;

            contacto.sRespuesta = sRespuesta;

            return contacto;
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener contactos.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            contacto.sRespuesta = sRespuesta;

            return contacto;
        }
    }
    //*************************FIN CONTACTOS

    //*************************PUNTAJE SOCIO
    public Puntaje ListaPuntajeSocio(string sCodSocio)
    {
        Puntaje puntos = new Puntaje();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError, sPVError, mensajeError = "";

        try
        {
            Conexion();
            clsProcedimientosPremios puntajePremio = new clsProcedimientosPremios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = puntajePremio.ListaPuntaje(sCodSocio, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    puntos.puntos = ds.Tables[0].Rows[0]["SALDO_INCENTIVOS"].ToString();

                    puntos.sRespuesta = sRespuesta;
                    return puntos;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener el puntaje del socio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    puntos.sRespuesta = sRespuesta;

                    return puntos;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener el puntaje del socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                puntos.sRespuesta = sRespuesta;

                return puntos;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener el puntaje del socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            puntos.sRespuesta = sRespuesta;

            return puntos;
        }
    }
    //*************************FIN PUNTAJE SOCIO

    //*************************DIRECCIONES SUCURSALES
    public clsDirecciones DireccionSucursales()
    {
        clsDirecciones direccion = new clsDirecciones();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<clsSucursales> listaDirecciones;

        string sPVError, sError, mensajeError = "";
        byte[] bytes1;

        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.DireccionesSucursales(out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";


                    listaDirecciones = new List<clsSucursales>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        try
                        {
                            bytes1 = (byte[])(ds.Tables[0].Rows[i]["IMAGEN"]);
                        }
                        catch
                        {
                            bytes1 = null;
                        }

                        listaDirecciones.Add(new clsSucursales()
                        {
                            Codigo = ds.Tables[0].Rows[i]["codigo_sucursal"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                            Direccion = ds.Tables[0].Rows[i]["direccion"].ToString(),
                            Telefono = ds.Tables[0].Rows[i]["telefono"].ToString(),
                            Latitud = ds.Tables[0].Rows[i]["latitud"].ToString(),
                            Longitud = ds.Tables[0].Rows[i]["longitud"].ToString(),
                            RutaImagen = ds.Tables[0].Rows[i]["RUTA_IMAGEN"].ToString(),
                            Imagen = bytes1 != null ? Convert.ToBase64String(bytes1, 0, bytes1.Length) : "",
                            Zona = ds.Tables[0].Rows[i]["zona"].ToString(),
                            Ciudad = ds.Tables[0].Rows[i]["ciudad"].ToString()
                        });
                    }


                    direccion.sRespuesta = sRespuesta;
                    direccion.direccionesSucursales = listaDirecciones;

                    return direccion;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener direcciones de sucursales.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    direccion.sRespuesta = sRespuesta;

                    return direccion;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener direcciones de sucursales.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                direccion.sRespuesta = sRespuesta;

                return direccion;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener direcciones de sucursales.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            direccion.sRespuesta = sRespuesta;

            return direccion;
        }
    }

    //*************************SUCURSALES CANJE
    public clsDirecciones SucursalesCanje()
    {
        clsDirecciones direccion = new clsDirecciones();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<clsSucursales> listaDirecciones;

        string sPVError, sError, mensajeError = "";
        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.SucursalesCanje(out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";


                    listaDirecciones = new List<clsSucursales>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        listaDirecciones.Add(new clsSucursales()
                        {
                            Codigo = ds.Tables[0].Rows[i]["codigo_sucursal"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                            Direccion = "",
                            Telefono = "",
                            Latitud = "",
                            Longitud = "",
                            RutaImagen = "",
                            Imagen = "",
                            Zona = "",
                            Ciudad = ""
                        });
                    }


                    direccion.sRespuesta = sRespuesta;
                    direccion.direccionesSucursales = listaDirecciones;

                    return direccion;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener sucurales de canje de premios.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    direccion.sRespuesta = sRespuesta;

                    return direccion;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener sucurales de canje de premios.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                direccion.sRespuesta = sRespuesta;

                return direccion;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener sucurales de canje de premios.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            direccion.sRespuesta = sRespuesta;

            return direccion;
        }
    }

    //*************************DIRECCIONES ATMS
    public clsDirecciones DireccionATMS()
    {
        clsDirecciones direccion = new clsDirecciones();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<clsATMS> listaDirecciones;

        string sPVError, sError, mensajeError = "";
        byte[] bytes1;

        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.DireccionesATMS(out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";


                    listaDirecciones = new List<clsATMS>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        try
                        {
                            bytes1 = (byte[])(ds.Tables[0].Rows[i]["IMAGEN"]);
                        }
                        catch
                        {
                            bytes1 = null;
                        }

                        listaDirecciones.Add(new clsATMS()
                        {
                            CodigoSucursal = ds.Tables[0].Rows[i]["CODIGO_SUCURSAL"].ToString(),
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_CAJERO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Direccion = ds.Tables[0].Rows[i]["DIRECCION"].ToString(),
                            Latitud = ds.Tables[0].Rows[i]["LATITUD"].ToString(),
                            Longitud = ds.Tables[0].Rows[i]["LONGITUD"].ToString(),
                            Imagen = bytes1 != null ? Convert.ToBase64String(bytes1, 0, bytes1.Length) : "",
                            Zona = "",
                            Ciudad = ""
                        });
                    }


                    direccion.sRespuesta = sRespuesta;
                    direccion.direccionesCajerosAuto = listaDirecciones;

                    return direccion;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener direcciones de ATMS.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    direccion.sRespuesta = sRespuesta;

                    return direccion;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener direcciones de ATMS.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                direccion.sRespuesta = sRespuesta;

                return direccion;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener direcciones de ATMS.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            direccion.sRespuesta = sRespuesta;

            return direccion;
        }
    }

    //*************************DIRECCIONES ATMS por zonas
    public clsDirecciones DireccionATMSZonas()
    {
        clsDirecciones direccion = new clsDirecciones();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<clsATMS> listaDirecciones;

        string sPVError, sError, mensajeError = "";
        byte[] bytes1;

        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.DireccionesATMSZonas(out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";


                    listaDirecciones = new List<clsATMS>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        try
                        {
                            bytes1 = (byte[])(ds.Tables[0].Rows[i]["IMAGEN"]);
                        }
                        catch
                        {
                            bytes1 = null;
                        }

                        listaDirecciones.Add(new clsATMS()
                        {
                            CodigoSucursal = ds.Tables[0].Rows[i]["CODIGO_SUCURSAL"].ToString(),
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_CAJERO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Direccion = ds.Tables[0].Rows[i]["DIRECCION"].ToString(),
                            Latitud = ds.Tables[0].Rows[i]["LATITUD"].ToString(),
                            Longitud = ds.Tables[0].Rows[i]["LONGITUD"].ToString(),
                            Imagen = bytes1 != null ? Convert.ToBase64String(bytes1, 0, bytes1.Length) : "",
                            Zona = ds.Tables[0].Rows[i]["ZONA"].ToString(),
                            Ciudad = ds.Tables[0].Rows[i]["CIUDAD"].ToString(),
                        });
                    }


                    direccion.sRespuesta = sRespuesta;
                    direccion.direccionesCajerosAuto = listaDirecciones;

                    return direccion;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener direcciones de ATMS.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    direccion.sRespuesta = sRespuesta;

                    return direccion;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener direcciones de ATMS.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                direccion.sRespuesta = sRespuesta;

                return direccion;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener direcciones de ATMS.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            direccion.sRespuesta = sRespuesta;

            return direccion;
        }
    }

    //***********************REGISTRO DE USUARIO WEB PRIMERA VEZ*************************
    public clsRespuestasJSON registroUsuarioNuevo(string sCodSocio, string sNumId, string sUsuarioWeb, string sClave, string sCodImg, string sPin)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError = "";

        //Desencriptar variables
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string userWeb = clsEncriptacion.DecryptStringAES(sUsuarioWeb);
        string clave = clsEncriptacion.DecryptStringAES(sClave);
        string pin = clsEncriptacion.DecryptStringAES(sPin);

        try
        {
            Conexion();

            clsValidacion valida = new clsValidacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = valida.RegistrarUsuarioWeb("1", codSocio, sNumId, userWeb, clave, sCodImg, pin, out sPVError, out sError);

            if (sError.Length == 0 && r)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al registrar usuario.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al registrar usuario.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al registrar usuario.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //******************LOGIN FUNCION PARA RECUPERAR LA INFORMACION DEL USUARIO****
    public DatosUsuario LoginCipher(string sUser, string sPassword, string infoDispositivo, string canal, string datosIpString)
    {
        Conexion();
        string Usuario = clsEncriptacion.DecryptStringAES(sUser);
        string Password = clsEncriptacion.DecryptStringAES(sPassword);
        DataIP dataIP;
        if (canal == null)
        {
            dataIP = JsonConvert.DeserializeObject<DataIP>(datosIpString);
        }
        else
        {

            if (!canal.Equals("WEB"))
            {
                dataIP = JsonConvert.DeserializeObject<DataIP>(datosIpString);
            }
            else
            {
                dataIP = new DataIP()
                {
                    area_code = 0,
                    city = "",
                    continent = "",
                    country_code = "",
                    country_code3 = "",
                    country_name = "",
                    dma_code = 0,
                    ip = "",
                    isp = "",
                    latitude = 0.0,
                    longitude = 0.0,
                    metro_code = "",
                    postal_code = "",
                    region_code = "",
                    time_zone = ""
                };
            }
        }

        user.SCedulaUsuario = Usuario;
        user.SPassword = Password;
        user.infoDispositivo = infoDispositivo;
        user.dataIP = dataIP;
        user.canal = canal;
        user.datosIpString = datosIpString;

        Login _loginUser = new Login(user, datosConexionBD);
        DatosUsuario respuestaLogin = _loginUser.login();

        if (respuestaLogin.Respuesta.Mensaje == "1")
        {
            try
            {
                var codSocio = respuestaLogin._usuario.CodigoSocio;

                Socio socio = new Socio();
                socio = new RecursosSocios().ObtenerDatosSocio(codSocio);

                if (string.IsNullOrEmpty(socio.Email) || string.IsNullOrEmpty(socio.Celular))
                {
                    log.Error("NO TIENE email o celular para envia correo de INTENTO FALLIDO");
                }
                else
                {
                    string fechahora = DateTime.Now.ToString("dd'/'MM'/'yyyy HH:mm:ss");
                    var subject = "ACCESO SIN ÉXITO  ";
                    var title = "Ingreso fallido";
                    var body = "<div style=\"text-align:justify;\"> COOPERATIVA CREA le informa que se ha registrado un ACCESO SIN ÉXITO a su banca en línea APP/WEB,"
                                + " con fecha " + fechahora + "<br><br> Si Ud no realizó el intento comuníquese inmediatamente con nuestro Call Center: 075005500</div>";

                    var textmessage = "CREA informa que el " + fechahora + " se ha registrado un ACCESO SIN EXITO en APP/WEB. Si no realizo contactese al 075005500";
                    Correos.sendEmailBackgroundExtreme(socio.Email, subject, title, body, codSocio, socio.Celular, textmessage, socio.Nombres + " " + socio.Apellidos, false);
                }

            }
            catch
            {
                log.Error("NO se envia correo de INTENTO FALLIDO");
            }

        }

        if (respuestaLogin.Respuesta.CodigoError != "0")
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "LOGIN",
                Mensaje = respuestaLogin.Respuesta.Mensaje,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "Usuario: " + Usuario + "---" + respuestaLogin.Respuesta.Descripcion
            });
            return respuestaLogin;
        }


        try
        {
            RecursosJWT recursosJWT = new RecursosJWT();
            string refreshToken = recursosJWT.GenerarRefreshToken(respuestaLogin._usuario.CodigoSocioDecrypt);
            respuestaLogin._usuario.RefreshToken = refreshToken;

            // Obteneer datos de personali

            var recursosParametroSistema = new RecursosParametrosSistema();
            DatosPersonalizacion datapersonalizacion = recursosParametroSistema.getPerzonalizacionSocio(clsEncriptacion.DecryptStringAES(respuestaLogin._usuario.CodigoSocio), "1", "1");
            if (datapersonalizacion.nombrefavorito != "") respuestaLogin._usuario.NombreFavorito = datapersonalizacion.nombrefavorito;
            if (datapersonalizacion.foto != "")
            {
                string data = datapersonalizacion.foto;
                string data1 = data.Replace("data:image/png;base64,", "");
                respuestaLogin._usuario.Foto = data1;
                // Validacion tamaño de la imagen 100KB
                //byte[] imageBytes = Convert.FromBase64String(data1);
                //int imageSizeInBytes = imageBytes.Length;
                //if(imageSizeInBytes > 100000) respuestaLogin._usuario.Foto = "";
            }



            // No funcionaron las cookies en ionic
            /*var cookie = Cookies.GetRefreshTokenCookie(refreshToken);
			HttpContext.Current.Response.Cookies.Add(cookie);*/
        }
        catch
        {
            respuestaLogin.Respuesta.CodigoError = "1";
            respuestaLogin.Respuesta.Descripcion = "Ocurrió un error al momento de generar token de acceso, por favor inténtelo nuevamente.";
            respuestaLogin.Respuesta.Mensaje = "Ocurrió un error al momento de generar token de acceso, por favor inténtelo nuevamente.";
            respuestaLogin._usuario = null;
        }

        return respuestaLogin;
    }

    //***********************FUNCION PARA ENVIAR TOKEN
    public string EnvioTokenVerificacion(string sCodSocio, string sUser, string sCondicion)
    {
        Conexion();
        string Usuario = clsEncriptacion.DecryptStringAES(sUser);
        string sCodigoSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        if (sCondicion == null)
        {
            sCondicion = "NO";
        }

        user.CodigoSocio = sCodigoSocio;
        user.SCedulaUsuario = Usuario;

        GeneradorToken _genToken = new GeneradorToken(user, datosConexionBD);


        return _genToken.EnviarToken(sCondicion);
    }

    public string CreaValidaPinV2(string sPin, string sUser, string sTienePin, string Lat, string Lon, string Platform, string Device, string idDevice, string validarpin)
    {
        Conexion();
        string Usuario = clsEncriptacion.DecryptStringAES(sUser);
        user.SCedulaUsuario = Usuario;

        Pin _pin = new Pin(user, datosConexionBD);

        return _pin.CrearValidarPin2(sPin, sTienePin, Lat, Lon, Platform, Device, idDevice, validarpin);
    }

    /// <summary>
    /// Metodo graba ultimo hace por huella
    /// </summary>
    /// <param name="sUser"></param>
    /// <param name="Lat"></param>
    /// <param name="Lon"></param>
    /// <param name="Platform"></param>
    /// <param name="Device"></param>
    /// <param name="idDevice"></param>
    /// <returns></returns>
    public string GrabaUltAcceso(string sUser, string Lat, string Lon, string Platform, string Device, string idDevice)
    {
        Conexion();
        string Usuario = clsEncriptacion.DecryptStringAES(sUser);
        user.SCedulaUsuario = Usuario;

        Pin _pin = new Pin(user, datosConexionBD);

        return _pin.grabaUltAcceso(Lat, Lon, Platform, Device, idDevice);
    }

    //************************FUNCION PARA CREAR O VALIDAR PIN
    public clsRespuestasJSON ValidaTokenV2(string sToken, string sUsuario, string sAccion, string sDispositivo)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string valida_acceso = "", sError = "", mensajeError = "";

        string usuario;
        usuario = clsEncriptacion.DecryptStringAES(sUsuario);

        try
        {
            Conexion();
            clsAutenticacion _autenticacion = new clsAutenticacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            _autenticacion.ValidarTokenV2(sToken, usuario, sAccion, sDispositivo, out valida_acceso, out sError);

            if (sError.Length == 0)
            {
                if (valida_acceso.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = valida_acceso;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar Token. [" + sToken + "]";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = sDispositivo,
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar Token. [" + sToken + "]";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = sDispositivo,
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //************************FUNCION PARA OBTENER ULTIMO ACCESO PIN
    public clsUltimoAcceso ObtieneUltimoAcceso(string sUsuario)
    {
        clsUltimoAcceso acceso = new clsUltimoAcceso();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string usuario = clsEncriptacion.DecryptStringAES(sUsuario);

        string sPVError, sError, mensajeError;

        try
        {
            Conexion();
            clsConsultas consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dt = consultas.obtenerUltimoAccesoPin(usuario, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "";

                    acceso.sRespuesta = sRespuesta;

                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        acceso.FechaIngreso = dt.Tables[0].Rows[0]["FECHA_INGRESO"].ToString();
                        acceso.IdDispositivo = dt.Tables[0].Rows[0]["ID_DISPOSITIVO"].ToString();
                        acceso.Dispositivo = dt.Tables[0].Rows[0]["DISPOSITIVO"].ToString();
                        acceso.Plataforma = dt.Tables[0].Rows[0]["PLATAFORMA"].ToString();

                        return acceso;
                    }

                    acceso.FechaIngreso = DateTime.Today.ToString();
                    acceso.IdDispositivo = "Primer Acceso";
                    acceso.Dispositivo = "";
                    acceso.Plataforma = "";

                    return acceso;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener ultimo acceso.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    acceso.sRespuesta = sRespuesta;

                    return acceso;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener ultimo acceso.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                acceso.sRespuesta = sRespuesta;

                return acceso;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener ultimo acceso.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            acceso.sRespuesta = sRespuesta;

            return acceso;
        }
    }

    //*******************************FUNCION PARA REGISTRAR USUARIO
    public clsRegistraSocio RegistraSocio(string sID, string sFechaNac, string sCuentaAh)
    {
        clsRegistraSocio Registro = new clsRegistraSocio();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError, sPVerror, sCodSocio, mensajeError = "";

        //Desencriptacion
        string ID = clsEncriptacion.DecryptStringAES(sID);
        string FechaNac = clsEncriptacion.DecryptStringAES(sFechaNac);
        string CuentaAh = clsEncriptacion.DecryptStringAES(sCuentaAh);

        try
        {
            Conexion();
            clsValidacion Validacion = new clsValidacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = Validacion.RegistraUsuario("1", ID, FechaNac, CuentaAh, out sCodSocio, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    Registro.sRespuesta = sRespuesta;
                    Registro.CodigoSocio = sCodSocio;

                    return Registro;
                }
                else
                {
                    mensajeError = "sPVerror : Ha ocurrido un problema al registrar socio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVerror;

                    Registro.sRespuesta = sRespuesta;
                    Registro.CodigoSocio = null;

                    return Registro;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al registrar socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                Registro.sRespuesta = sRespuesta;
                Registro.CodigoSocio = null;

                return Registro;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al registrar socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sID,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            Registro.sRespuesta = sRespuesta;
            Registro.CodigoSocio = null;

            return Registro;
        }
    }

    //*******************************FUNCION PARA VERIFICAR EXISTENCIA DE USUARIO PARA CAMBIAR CONTRASENA
    public clsVerificacionUsuarioJSON VerificaSocio(string sId, string sFechaNac, string sCuenta)
    {
        clsVerificacionUsuarioJSON veriSocio = new clsVerificacionUsuarioJSON();

        string sPVError, sError, mensajeError = "";
        string sCodSocio, sCodImagen, usuario;

        //Desencriptar variables
        string Id = clsEncriptacion.DecryptStringAES(sId);
        string FechaNac = clsEncriptacion.DecryptStringAES(sFechaNac);
        string Cuenta = clsEncriptacion.DecryptStringAES(sCuenta);

        try
        {
            Conexion();
            clsValidacion Validacion = new clsValidacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = Validacion.VerificarUsuario(Id, FechaNac, Cuenta, out sCodSocio, out sCodImagen, out usuario, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    veriSocio.CodigoError = "0";
                    veriSocio.TipoError = "SIN ERRORES";
                    veriSocio.DescripcionError = "";
                    veriSocio.CodigoSocio = sCodSocio;
                    veriSocio.CodigoImagen = sCodImagen;
                    veriSocio.Usuario = usuario;

                    return veriSocio;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al verificar socio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    veriSocio.CodigoError = "2";
                    veriSocio.TipoError = "ERROR DE INFORMACION";
                    veriSocio.DescripcionError = sPVError;
                    veriSocio.CodigoSocio = null;
                    veriSocio.CodigoImagen = null;
                    veriSocio.Usuario = null;

                    return veriSocio;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al verificar socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                veriSocio.CodigoError = "1";
                veriSocio.TipoError = "ERROR DE BASE DE DATOS";
                veriSocio.DescripcionError = mensajeError;
                veriSocio.CodigoSocio = null;
                veriSocio.CodigoImagen = null;
                veriSocio.Usuario = null;

                return veriSocio;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al verificar socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            veriSocio.CodigoError = "3";
            veriSocio.TipoError = "ERROR WEB SERVICE";
            veriSocio.DescripcionError = mensajeError;
            veriSocio.CodigoSocio = null;
            veriSocio.CodigoImagen = null;
            veriSocio.Usuario = null;

            return veriSocio;
        }
    }

    //*************************FUNCION PARA RECUPERAR CONTRASENA
    public clsRespuestasJSON RecuperaPass(string sCodSocio, string sClave, string sCodImagen, string sID)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;

        //Desencripta
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string Clave = clsEncriptacion.DecryptStringAES(sClave);
        string CodImagen = clsEncriptacion.DecryptStringAES(sCodImagen);
        string ID = clsEncriptacion.DecryptStringAES(sID);

        try
        {
            Conexion();
            clsValidacion Validacion = new clsValidacion(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = Validacion.ActualizaUsuario("1", codSocio, Clave, CodImagen, ID, out sPVError, out sError);

            if (r && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al recuperar la contrasena.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al recuperar la contrasena.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al recuperar la contrasena.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //*******************************FUNCION PARA VER INFORMACION DEL SOCIO
    public clsInfoSocioJSON InfoSocio(string sCodSocio)
    {
        clsInfoSocioJSON datos = new clsInfoSocioJSON();
        //Desencripto cod socio
        string CodSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        string sError, sPVError;

        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet ds = consulta.verInformacionSocio(CodSocio, out sPVError, out sError);
            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                datos.Id = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                datos.Nombre = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                datos.Email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                datos.Celular = ds.Tables[0].Rows[0]["CELULAR"].ToString();
                datos.Sexo = ds.Tables[0].Rows[0]["SEXO"].ToString();
                datos.Profesion = ds.Tables[0].Rows[0]["PROFESION"].ToString();
                datos.HabilidadEspecial = ds.Tables[0].Rows[0]["HABILIDAD_ESPECIAL"].ToString();
                datos.TieneSeguro = ds.Tables[0].Rows[0]["TIENE_SEGURO"].ToString();

                return datos;
            }
            else
            {
                datos = null;
                return datos;
            }
        }
        catch
        {
            datos = null;
            return datos;
        }
    }


    //******************************************************************************
    //*****************************CONSULTAS****************************************
    //******************************************************************************

    //*************************SALDOS GRAFICO
    public clsMovimientosSocios SaldosGraph(string CodigoSocio)
    {
        clsMovimientosSocios saldos = new clsMovimientosSocios();
        List<clsSaldosGrafico> listSaldos = new List<clsSaldosGrafico>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;

        //desencriptar codigo de socio
        string sCodSocio = clsEncriptacion.DecryptStringAES(CodigoSocio);

        try
        {
            Conexion();
            clsConsultas Consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = Consultas.CargarSaldosCuentasGrafico(sCodSocio, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "Sin Errores";
                    sRespuesta.DescripcionError = "Sin Errores";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        listSaldos.Add(new clsSaldosGrafico()
                        {
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            SaldoTotal = ds.Tables[0].Rows[i]["SALDO_TOTAL"].ToString(),
                            Color = ds.Tables[0].Rows[i]["COLOR_GRAFICO"].ToString()
                        });
                    }

                    saldos.sRespuesta = sRespuesta;
                    saldos.saldosGraph = listSaldos;

                    return saldos;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener los saldos del socio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    sRespuesta.DescripcionError = sPVError;

                    saldos.sRespuesta = sRespuesta;
                    return saldos;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener los saldos del socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                sRespuesta.DescripcionError = mensajeError;

                saldos.sRespuesta = sRespuesta;
                return saldos;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los saldos del socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            saldos.sRespuesta = sRespuesta;
            return saldos;
        }
    }

    //*************************ESTADO ECONOMICO DEL SOCIO
    public clsEstadoEconomico UsuarioEstadoEconomico(string CodigoSocio)
    {
        clsEstadoEconomico EstadoEconomico = new clsEstadoEconomico();
        List<clsCuentas> sCuentas;
        List<clsCreditos> sCreditos;
        List<clsInversiones> sInversiones;
        List<clsAhorroMovil> sAhorroMovil;
        List<clsGarantias> sGarantias;
        List<clsTarjetasCredito> sTarjetasCredito;
        clsRespuestasJSON sRespuestasEstEco = new clsRespuestasJSON();

        string sError = "", mensajeError;
        string sCodSucursal, sNomSucursal, SCodAgencia, SNomAgencia, sNumID, sCamSucursal, sMenCambio, sNomSocio, sMensajeria;

        //desencriptar codigo de socio
        string sCodSocio = clsEncriptacion.DecryptStringAES(CodigoSocio);

        try
        {
            Conexion();
            clsConsultas Consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dt = Consultas.devuelveEstadoEconomicoSocio("1", sCodSocio, out sCodSucursal, out sNomSucursal, out SCodAgencia,
                                                                out SNomAgencia, out sNumID, out sCamSucursal, out sMenCambio, out sNomSocio,
                                                                out sMensajeria, out sError);
            if (sError.Length == 0)
            {
                sRespuestasEstEco.CodigoError = "0";
                sRespuestasEstEco.TipoError = "";
                sRespuestasEstEco.DescripcionError = "";

                //Respuestas
                EstadoEconomico.sRespuesta = sRespuestasEstEco;

                //Datos Estado economico
                EstadoEconomico.CodigoEmpresa = "1";
                EstadoEconomico.CodSucPertenece = sCodSucursal;
                EstadoEconomico.NomSucPertenece = sNomSucursal;
                EstadoEconomico.CodAgePertenece = SCodAgencia;
                EstadoEconomico.NomAgePertenece = SNomAgencia;
                EstadoEconomico.NumeroId = sNumID;
                EstadoEconomico.CambiaSucursal = sCamSucursal;
                EstadoEconomico.NombreSocio = sNomSocio;

                //Cuentas Socio     
                sCuentas = new List<clsCuentas>();
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    sCuentas.Add(new clsCuentas()
                    {
                        CodigoEstado = dt.Tables[0].Rows[i]["CODIGO_ESTADO"].ToString(),
                        Estado = dt.Tables[0].Rows[i]["ESTADO"].ToString(),
                        Descripcion = dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                        DescripcionMoneda = dt.Tables[0].Rows[i]["DESCRIPCION_MONEDA"].ToString(),
                        CuenNumeroCuenta = dt.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                        CuenSaldoTotal = dt.Tables[0].Rows[i]["CUEN_SALDO_TOTAL"].ToString(),
                        CuenSaldoDisp = dt.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString(),
                        CuenSaldoBloqueado = dt.Tables[0].Rows[i]["CUEN_SALDO_BLOQUEADO"].ToString(),
                        CodigoProducto = dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                        CodigoMoneda = dt.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                        Color = dt.Tables[0].Rows[i]["COLOR"].ToString()
                    });
                }
                EstadoEconomico.cuentas = sCuentas;

                //Creditos
                sCreditos = new List<clsCreditos>();
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    sCreditos.Add(new clsCreditos()
                    {
                        CodigoProducto = dt.Tables[1].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                        Descripcion = dt.Tables[1].Rows[i]["DESCRIPCION"].ToString(),
                        CodigoMoneda = dt.Tables[1].Rows[i]["CODIGO_MONEDA"].ToString(),
                        DescripcionMoneda = dt.Tables[1].Rows[i]["DESCRIPCION_MONEDA"].ToString(),
                        NumeroCredito = dt.Tables[1].Rows[i]["NUMERO_CREDITO"].ToString(),
                        FechaCredito = Convert.ToDateTime(dt.Tables[1].Rows[i]["FECHA_CREDITO"].ToString()).ToString("dd/MM/yyyy"),
                        MontoReal = dt.Tables[1].Rows[i]["MONTO_REAL"].ToString(),
                        CapitalPorPagar = dt.Tables[1].Rows[i]["CAPITAL_PORPAG"].ToString(),
                        TotalDiasMora = dt.Tables[1].Rows[i]["TOT_DIAS_MORA"].ToString(),
                        EstadoCredito = dt.Tables[1].Rows[i]["ESTADO_CRED"].ToString(),
                        DescEstadoCred = dt.Tables[1].Rows[i]["DESC_ESTADOCRED"].ToString(),
                        CodigoSucursal = dt.Tables[1].Rows[i]["CODIGO_SUCURSAL"].ToString(),
                        DescripcionSuc = dt.Tables[1].Rows[i]["DESCRIPCION_SUC"].ToString(),
                        NumCuotas = dt.Tables[1].Rows[i]["NUM_CUOTAS"].ToString(),
                        TasaInteres = dt.Tables[1].Rows[i]["TASA_INTERES"].ToString(),
                        Judicial = dt.Tables[1].Rows[i]["JUDICIAL"].ToString(),
                        CostoJudicial = dt.Tables[1].Rows[i]["COSTO_JUDICIAL"].ToString(),
                        Notificaciones = dt.Tables[1].Rows[i]["NOTIFICACIONES"].ToString(),
                        GestionCobro = dt.Tables[1].Rows[i]["GESTION_COBRO"].ToString(),
                        FechaPrimeraCuota = dt.Tables[1].Rows[i]["fecha_primera_cuota"].ToString() != "" ? Convert.ToDateTime(dt.Tables[1].Rows[i]["fecha_primera_cuota"].ToString()).ToString("dd/MM/yyyy") : "",
                        DiasMora = dt.Tables[1].Rows[i]["dias_mora"].ToString(),
                        Mora = dt.Tables[1].Rows[i]["mora"].ToString(),
                        PrimeraCuotaPendiente = dt.Tables[1].Rows[i]["prim_cuota_pendiente"].ToString(),
                        TotalPrimeraCuota = dt.Tables[1].Rows[i]["total_primera_cuota"].ToString()
                    });
                }
                EstadoEconomico.creditos = sCreditos;

                //Inversiones
                sInversiones = new List<clsInversiones>();
                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    sInversiones.Add(new clsInversiones()
                    {
                        CodigoPlazo = dt.Tables[2].Rows[i]["CODIGO_PLAZO"].ToString(),
                        Capital = dt.Tables[2].Rows[i]["CAPITAL"].ToString(),
                        TazaInteres = dt.Tables[2].Rows[i]["TASA_INTERES"].ToString(),
                        Interes = dt.Tables[2].Rows[i]["INTERES"].ToString(),
                        DiasPlazo = dt.Tables[2].Rows[i]["DIASPLAZO"].ToString(),
                        Total = dt.Tables[2].Rows[i]["TOTAL"].ToString(),
                        RetencionImpRenta = dt.Tables[2].Rows[i]["RETENCION_IMP_RENTA"].ToString(),
                        FechaCaptacion = Convert.ToDateTime(dt.Tables[2].Rows[i]["FECHA_CAPTACION"].ToString()).ToString("dd/MM/yyyy"),
                        FechaVencimiento = Convert.ToDateTime(dt.Tables[2].Rows[i]["FECHA_VENCIMIENTO"].ToString()).ToString("dd/MM/yyyy"),
                        CodigoSucursal = dt.Tables[2].Rows[i]["CODIGO_SUCURSAL"].ToString(),
                        DescripcionProd = dt.Tables[2].Rows[i]["DESCRIPCION_PROD"].ToString(),
                    });
                }
                EstadoEconomico.inversiones = sInversiones;

                //Ahorro Movil
                sAhorroMovil = new List<clsAhorroMovil>();
                for (int i = 0; i < dt.Tables[3].Rows.Count; i++)
                {
                    sAhorroMovil.Add(new clsAhorroMovil()
                    {
                        CodigoAhorroMovil = dt.Tables[3].Rows[i]["CODIGO_AHORRO_MOVIL"].ToString(),
                        Capital = dt.Tables[3].Rows[i]["CAPITAL"].ToString(),
                        TasaInteres = dt.Tables[3].Rows[i]["TASA_INTERES"].ToString(),
                        Interes = dt.Tables[3].Rows[i]["INTERES"].ToString(),
                        InteresPorGanar = dt.Tables[3].Rows[i]["INTERES_POR_GANAR"].ToString(),
                        DiasPlazo = dt.Tables[3].Rows[i]["DIAS_PLAZO"].ToString(),
                        Total = dt.Tables[3].Rows[i]["TOTAL"].ToString(),
                        ValorRetencion = dt.Tables[3].Rows[i]["VALOR_RETENCION"].ToString(),
                        FechaCaptacion = Convert.ToDateTime(dt.Tables[3].Rows[i]["FECHA_CAPTACION"].ToString()).ToString("dd/MM/yyyy"),
                        FechaVencimiento = Convert.ToDateTime(dt.Tables[3].Rows[i]["FECHA_VENCIMIENTO"].ToString()).ToString("dd/MM/yyyy"),
                        CodigoSucursal = dt.Tables[3].Rows[i]["CODIGO_SUCURSAL"].ToString(),
                        NombreSocio = ""
                    });
                }
                EstadoEconomico.ahorroMovil = sAhorroMovil;


                //Garantias
                sGarantias = new List<clsGarantias>();
                for (int i = 0; i < dt.Tables[4].Rows.Count; i++)
                {
                    sGarantias.Add(new clsGarantias()
                    {
                        NumeroCredito = dt.Tables[4].Rows[i]["NUMERO_CREDITO"].ToString(),
                        FechaCredito = Convert.ToDateTime(dt.Tables[4].Rows[i]["FECHA_CREDITO"].ToString()).ToString("dd/MM/yyyy"),
                        Deudor = dt.Tables[4].Rows[i]["DEUDOR"].ToString(),
                        MontoReal = dt.Tables[4].Rows[i]["MONTO_REAL"].ToString(),
                        CapitalPagado = dt.Tables[4].Rows[i]["CAPITAL_PAGADO"].ToString(),
                        SaldoCapital = dt.Tables[4].Rows[i]["SALDO_CAPITAL"].ToString(),
                        FechaPrimeraCuota = Convert.ToDateTime(dt.Tables[4].Rows[i]["FECHA_PRIMERA_CUOTA"].ToString()).ToString("dd/MM/yyyy"),
                        DiasMora = dt.Tables[4].Rows[i]["DIAS_MORA"].ToString(),
                        Mora = dt.Tables[4].Rows[i]["MORA"].ToString(),
                        CodSocioDeudor = dt.Tables[4].Rows[i]["CODIGO_SOCIO_DEUDOR"].ToString(),
                        EstadoCred = dt.Tables[4].Rows[i]["ESTADO_CRED"].ToString(),
                        //Esta eliminada la columna TOTAL_DEUDA del cursor inversiones en el paquete
                        TotalDeuda = "", //dt.Tables[4].Rows[i]["TOTAL_DEUDA"].ToString()        
                        PrimeraCuotaPendiente = dt.Tables[4].Rows[i]["prim_cuota_pendiente"].ToString(),
                        TotalPrimeraCuota = dt.Tables[4].Rows[i]["total_primera_cuota"].ToString()
                    });
                }
                EstadoEconomico.garantias = sGarantias;

                //************** CONSULTA SALDOS TARJETAS CAPTEC **************
                clsSaldosTarjetCredito saldosTC = null;
                double cupoUtilizado = 0;
                string fechaCorte = "";
                //creating an object of NumberFormatInfo
                NumberFormatInfo provider = new NumberFormatInfo();
                provider.NumberDecimalSeparator = ".";
                provider.NumberGroupSeparator = ",";

                if (dt.Tables[5].Rows.Count > 0)
                {
                    saldosTC = new clsSaldosTarjetCredito();
                    string idTarjeta = dt.Tables[5].Rows[0]["ID_NUMERO_TARJETA"].ToString();
                    var recursosTC = new RecursosTarjetasCredito();
                    saldosTC = recursosTC.ConsultarSaldosTarjetas(idTarjeta, sCodSocio, dt.Tables[5].Rows[0]["CUEN_NUMERO_CUENTA"].ToString());
                    fechaCorte = recursosTC.ObtieneFechaCorte();
                }

                //Tarjetas de Credito
                sTarjetasCredito = new List<clsTarjetasCredito>();

                if (saldosTC != null && fechaCorte != null)
                {
                    var rangoTcComprometidas = int.Parse(saldosTC.idTarjeta.Substring(10));// 0 - 549
                    log.Info("|CODIGO SOCIO: " + sCodSocio + " |RANGO TC: " + rangoTcComprometidas + " |SOCIO: " + saldosTC.nombreSocio + "\n\n");

                    var estado = saldosTC.estadoPlastico.Trim(); 
                    
                    if (estado == "NORMAL"
                        || estado == "SOBREGIRADO"
                        || estado == "TARJETA ROBADA"
                        || estado == "TARJETA EXTRAVIADA"
                        || estado == "TARJETA EXTRAVIADAS"
                        || estado == "TARJETA EXTRAVIADA - ROBADA"
                        || estado == "BLOQUEO SIN ENTREGA PLASTICO"
                        || estado == "BLOQUEO TEMPORAL"
                        || estado == "DIFERIDO ESPECIAL"
                        || (estado == "FRAUDE,BLOQUEO TEMPORAL" && rangoTcComprometidas > 549) // Agregado para cumplir en casos de fraude, ya que Captec retorna este valor exacto en vez de `FRAUDE`
                        || (estado == "FRAUDE" && rangoTcComprometidas > 549))
                    {
                        cupoUtilizado = Convert.ToDouble(saldosTC.saldoTotal, provider) + Convert.ToDouble(saldosTC.autorizaciones, provider);
                        for (int i = 0; i < dt.Tables[5].Rows.Count; i++)
                        {
                            sTarjetasCredito.Add(new clsTarjetasCredito()
                            {
                                CodigoSocio = dt.Tables[5].Rows[i]["CODIGO_SOCIO"].ToString(),
                                FechaSistema = dt.Tables[5].Rows[i]["FECHA_SISTEMA"].ToString() != "" ? Convert.ToDateTime(dt.Tables[5].Rows[i]["FECHA_SISTEMA"].ToString()).ToString("dd/MM/yyyy") : "",
                                CodigoCliente = dt.Tables[5].Rows[i]["CODIGO_CLIENTE"].ToString(),
                                CodigoVendedor = dt.Tables[5].Rows[i]["CODIGO_VENDEDOR"].ToString(),
                                NombrePlastico = dt.Tables[5].Rows[i]["NOMBRE_PLASTICO"].ToString(),
                                BIN = dt.Tables[5].Rows[i]["BIN"].ToString(),
                                CodigoAfinidad = dt.Tables[5].Rows[i]["CODIGO_AFINIDAD"].ToString(),
                                Cupo = dt.Tables[5].Rows[i]["CUPO"].ToString(),
                                IdNumeroTarjeta = dt.Tables[5].Rows[i]["ID_NUMERO_TARJETA"].ToString(),
                                EstadoTarjeta = dt.Tables[5].Rows[i]["ESTADO_TARJETA"].ToString(),
                                CodigoUsuarioModifica = dt.Tables[5].Rows[i]["CODIGO_USUARIO_MODIFICA"].ToString(),
                                FechaSistemaActualizacion = dt.Tables[5].Rows[i]["FECHA_SISTEMA_MODIFICA"].ToString() != "" ? Convert.ToDateTime(dt.Tables[5].Rows[i]["FECHA_SISTEMA_MODIFICA"].ToString()).ToString("dd/MM/yyyy") : "",
                                FormaPago = dt.Tables[5].Rows[i]["FORMA_PAGO"].ToString(),
                                NumeroCtaDebito = dt.Tables[5].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                                cupoUtilizado = cupoUtilizado.ToString().Replace(",", "."),
                                cupoDisponible = saldosTC.cupoDisponible,
                                totalCuota = saldosTC.saldoTotalCuota,
                                fechaCorte = fechaCorte,
                                estado = saldosTC.estadoPlastico,
                                fechaTopePago = saldosTC.fechaTopePago.ToString() != "" ? Convert.ToDateTime(saldosTC.fechaTopePago.ToString()).ToString("dd/MM/yyyy") : "",
                                saldoMinimo = saldosTC.saldoMinimo,
                                saldoDiferido = saldosTC.saldoDiferido,
                                numTarjetaEnmascarada = saldosTC.numTarjetaEnmascarada,
                                marcaTarjeta = dt.Tables[5].Rows[i]["BIN"].ToString().Equals("232027") ? "CREA MASTERCARD" : "CREA VISA"
                            });
                        }
                    }
                }

                EstadoEconomico.tarjetasCredito = sTarjetasCredito;

                return EstadoEconomico;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener el estado economico del socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestasEstEco.CodigoError = "1";
                sRespuestasEstEco.TipoError = "ERROR BASE DE DATOS";
                sRespuestasEstEco.DescripcionError = mensajeError;

                EstadoEconomico.sRespuesta = sRespuestasEstEco;
                return EstadoEconomico;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener el estado economico del socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuestasEstEco.CodigoError = "3";
            sRespuestasEstEco.TipoError = "ERROR WEB SERVICE";
            sRespuestasEstEco.DescripcionError = mensajeError;

            EstadoEconomico.sRespuesta = sRespuestasEstEco;
            return EstadoEconomico;
        }
    }

    //*************************CREDITOS AUTORIZADOS
    public clsEstadoEconomico CreditosAuto(string sCodigoSocio)
    {
        clsEstadoEconomico credAuth = new clsEstadoEconomico();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<clsCreditoAutorizar> creditos = new List<clsCreditoAutorizar>();

        string sPVError, sError, mensajeError;

        //string codSocio = clsEncriptacion.DecryptStringAES(sCodigoSocio);
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

        try
        {
            Conexion();
            clsConsultas Consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = Consultas.ObtenerCreditosParaAutorizar(codSocio, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    credAuth.sRespuesta = sRespuesta;

                    //Creditos para autorizar
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        creditos.Add(new clsCreditoAutorizar()
                        {
                            NumeroCredito = ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            FechaCredito = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_CREDITO"].ToString()).ToString("dd/MM/yyyy"),
                            MontoReal = ds.Tables[0].Rows[i]["MONTO_REAL"].ToString().Replace(",", ".")
                        });
                    }
                    credAuth.creditosParaAutorizar = creditos;

                    return credAuth;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener creditos para autorizar.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    credAuth.sRespuesta = sRespuesta;
                    return credAuth;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener creditos para autorizar.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                credAuth.sRespuesta = sRespuesta;
                return credAuth;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener creditos para autorizar.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            credAuth.sRespuesta = sRespuesta;
            return credAuth;
        }
    }

    //*************************AUTORIZACION DE CREDITO
    public clsRespuestasJSON AutorizarCredito(string sCodSocio, string sNumCredito, string sValorAutoriza,
                                           string sPlataforma, string sCodigoMaquina)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.AutorizarRetiroCredito(codSocio, codSocio, sNumCredito, sValorAutoriza, sPlataforma, sCodigoMaquina, out sPVError, out sError);

            if (sError.Length == 0 && r)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al autorizar credito.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = sPlataforma,
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al autorizar credito.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = sPlataforma,
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al autorizar credito.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = sPlataforma,
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }

    }

    //************************AUTORIZACION CAMBIO TASA
    public clsRespuestasJSON AutorizarCambioTasa(string sCodSocio, string sNumCredito,
                                           string sPlataforma, string sCodigoMaquina)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.AutorizarCambioTasa(codSocio, codSocio, sNumCredito, sPlataforma, sCodigoMaquina, out sPVError, out sError);

            if (sError.Length == 0 && r)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al autorizar cambio de tasa.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = sPlataforma,
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al autorizar cambio de tasa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = sPlataforma,
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al autorizar cambio de tasa.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = sPlataforma,
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }

    }

    //*************************MOVIMIENTOS
    public clsMovimientosSocios MovimientosSocio(string sCodProducto, string sNumCuenta, string sFechaInicio, string sFechaFin, int mes)
    {
        clsMovimientosSocios MovimientosSoc = new clsMovimientosSocios();
        List<clsSaldosMov> sSaldos;
        List<clsMovimientos> sMovimientos;
        clsRespuestasJSON sRespuestaMovimientos = new clsRespuestasJSON();

        string sError = "", mensajeError;

        //Desencriptar variables                        
        string CodProducto = clsEncriptacion.DecryptStringAES(sCodProducto);
        string NumCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);

        //Validar si la consulta es por mes
        if (mes != 0)
        {
            DateTime today = DateTime.Now;
            int days = System.DateTime.DaysInMonth(today.Year, mes);
            int year = today.Year;
            year = mes > today.Month ? year - 1 : year;
            sFechaInicio = year.ToString() + "-" + mes.ToString() + "-01";
            sFechaFin = year.ToString() + "-" + mes.ToString() + "-" + days.ToString();
        }

        //Obtener saldos y movimientos
        try
        {
            Conexion();
            clsConsultas Consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = Consultas.CargarDatosMovimientosSocios("1", "1", "1", CodProducto, NumCuenta, sFechaInicio, sFechaFin, out sError);

            if (sError.Length == 0)
            {
                sRespuestaMovimientos.CodigoError = "0";
                sRespuestaMovimientos.TipoError = "";
                sRespuestaMovimientos.DescripcionError = "";

                // Verifico error
                try
                {
                    mensajeError = ds.Tables[0].Rows[0]["error"].ToString();
                    if (mensajeError != "ok.")
                    {
                        sRespuestaMovimientos.CodigoError = "2";
                        sRespuestaMovimientos.TipoError = "ERROR INFORMACION";
                        sRespuestaMovimientos.DescripcionError = mensajeError;

                        MovimientosSoc.sRespuesta = sRespuestaMovimientos;
                        return MovimientosSoc;
                    }
                }
                catch
                { }

                //Respuestas
                MovimientosSoc.sRespuesta = sRespuestaMovimientos;

                if (CodProducto.Equals("2"))
                {
                    //Se obtiene el total de Certificados de Aportacion
                    Conexion();
                    var psc = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsCA = psc.CargarDatosSql(String.Format(@"SELECT 
                                                                        --EFECTIVO_INGRESO, CHEQUE_INGRESO, EFECTIVO_EGRESO, CHEQUE_EGRESO,
                                                                        --**nvl(EFECTIVO_INGRESO,0) + nvl(CHEQUE_INGRESO,0) -(nvl(EFECTIVO_EGRESO,0) +nvl(CHEQUE_EGRESO,0)) AS MONTO_CERTIFICADOS
                                                                        NVL(SUM(nvl(EFECTIVO_INGRESO,0) + nvl(CHEQUE_INGRESO,0) -(nvl(EFECTIVO_EGRESO,0) +nvl(CHEQUE_EGRESO,0))),0)  AS MONTO_CERTIFICADOS
                                                                        --CODTRANSACCION,
                                                                        --CODIGOCONCEPTO
                                                                    FROM (
                                                                    select MOVI_FECHA_TRANSA,abreviado,
                                                                                CASE WHEN DEB_CRE='C' THEN MOVI_TOTAL_EFEC ELSE 0 END  AS EFECTIVO_INGRESO,
                                                                                CASE WHEN DEB_CRE='C' THEN MOVI_TOTAL_cheq ELSE 0 END  AS CHEQUE_INGRESO,
                                                                                CASE WHEN DEB_CRE='D' THEN MOVI_TOTAL_EFEC ELSE 0 END  AS EFECTIVO_EGRESO,
                                                                                CASE WHEN DEB_CRE='D' THEN MOVI_TOTAL_cheq ELSE 0 END  AS CHEQUE_EGRESO,
                                                                                SALDO_TRANSA,movi_observac,TN.CODIGO_TRANSACCION AS CODIGOTRANSACCION,
                                                                                CODIGO_PRODUCTO AS CODIGOPRODUCTO,CODIGO_MONEDA AS CODIGOMONEDA ,
                                                                                CODIGO_EMPRESA AS CODIGOEMPRESA,CODIGO_TIPO_CLI AS CODIGOTIPOCLI,
                                                                                CODIGO_CONCEPTO AS CODIGOCONCEPTO,MOVI_FECHA_SISTEMA,CODIGO_USUARIO AS CODIGOUSUARIO,
                                                                                CODIGO_AGENCIA AS CODIGOAGENCIA, CODIGO_SUCURSAL AS CODIGOSUCURSAL
                                                                                ,CODIGO_MAQUINA AS TERMINAL,
                                                                                codigo_movimiento as  Num_Movimiento,
                                                                                F_OBTENER_NUMERO_COMPROB_FINAN(tn.codigo_movimiento,tn.codigo_producto, tn.codigo_transaccion, tn.codigo_concepto) Comprobante,
                                                                                CUEN_NUMERO_CUENTA,
                                                                                tn.codigo_transaccion AS CODTRANSACCION    
                                                                          FROM CAPTA_TRANSACCIONES_TN TN
                                                                                WHERE cuen_numero_cuenta = {0}
                                                                                AND    codigo_empresa = 1--Pn_Codigo_Empresa
                                                                                AND   codigo_producto = 2--Pn_Codigo_Producto
                                                                                AND   codigo_moneda = 1--Pn_Codigo_Moneda
                                                                                order by MOVI_FECHA_sistema, codigo_movimiento ,ABREVIADO
		                                                                    )
                                                                    WHERE CODIGOCONCEPTO NOT IN (14,15,16,3,10)", NumCuenta), out sError);

                    //---Se obtiene valor total de Certificados de Aportacion
                    double saldoCP = double.Parse(dsCA.Tables[0].Rows[0]["MONTO_CERTIFICADOS"].ToString());

                    //Saldos
                    sSaldos = new List<clsSaldosMov>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        sSaldos.Add(new clsSaldosMov()
                        {
                            SaldoTotal = ds.Tables[0].Rows[i]["SALDO_TOTAL"].ToString(),
                            SaldoBloqueado = ds.Tables[0].Rows[i]["SALDO_BLOQUEADO"].ToString(),
                            SaldoDisponible = ds.Tables[0].Rows[i]["SALDO_DISPONIBLE"].ToString(),
                            TotalEfectivoIngreso = ds.Tables[0].Rows[i]["TOTEFECTIVOINGRESO"].ToString(),
                            TotalEfectivoEgreso = ds.Tables[0].Rows[i]["TOTEFECTIVOEGRESO"].ToString(),
                            TotalChequeIngreso = ds.Tables[0].Rows[i]["TOTCHEQUEINGRESO"].ToString(),
                            TotalChequeEgreso = ds.Tables[0].Rows[i]["TOTCHEQUEEGRESO"].ToString(),
                            SaldoInicial = ds.Tables[0].Rows[i]["SALDOINCIAL"].ToString()
                        });
                    }
                    MovimientosSoc.saldos = sSaldos;

                    //Movimientos
                    sMovimientos = new List<clsMovimientos>();
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        if (ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString().Equals("14") ||
                            ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString().Equals("15") ||
                            ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString().Equals("16") ||
                            ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString().Equals("3") ||
                            ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString().Equals("10")
                            )
                        {
                            double saldoAux = double.Parse(ds.Tables[1].Rows[i]["SALDO"].ToString());
                            double saldo = saldoAux - saldoCP;

                            sMovimientos.Add(new clsMovimientos()
                            {
                                FechaTransa = ds.Tables[1].Rows[i]["FECHA_TRANSA"].ToString(),
                                CodigoTransaccion = ds.Tables[1].Rows[i]["CODIGO_TRANSACCION"].ToString(),
                                Transaccion = ds.Tables[1].Rows[i]["TRANSACCION"].ToString(),
                                CodigoConcepto = ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString(),
                                Concepto = ds.Tables[1].Rows[i]["CONCEPTO"].ToString(),
                                Abreviado = ds.Tables[1].Rows[i]["ABREVIADO"].ToString(),
                                EfectivoIngreso = ds.Tables[1].Rows[i]["EFECTIVO_INGRESO"].ToString(),
                                ChequeIngreso = ds.Tables[1].Rows[i]["CHEQUE_INGRESO"].ToString(),
                                EfectivoEgreso = ds.Tables[1].Rows[i]["EFECTIVO_EGRESO"].ToString(),
                                ChequeEgreso = ds.Tables[1].Rows[i]["CHEQUE_EGRESO"].ToString(),
                                Total = ds.Tables[1].Rows[i]["TOTAL"].ToString(),
                                Saldo = saldo.ToString(),
                                //Saldo = ds.Tables[1].Rows[i]["SALDO"].ToString(),
                                Observaciones = ds.Tables[1].Rows[i]["OBSERVACIONES"].ToString(),
                                FechaSistema = ds.Tables[1].Rows[i]["FECHA_SISTEMA"].ToString(),
                                Usuario = ds.Tables[1].Rows[i]["USUARIO"].ToString(),
                                Terminal = ds.Tables[1].Rows[i]["TERMINAL"].ToString(),
                                NumMovimiento = ds.Tables[1].Rows[i]["NUM_MOVIMIENTO"].ToString(),
                                Comprobante = ds.Tables[1].Rows[i]["COMPROBANTE"].ToString(),
                                AgenciaElabTransa = ds.Tables[1].Rows[i]["AGENCIA_ELAB_TRANSA"].ToString(),
                                Deposito = ds.Tables[1].Rows[i]["DEPOSITO"].ToString(),
                                Retiro = ds.Tables[1].Rows[i]["RETIRO"].ToString()
                            });
                        }
                    }
                    MovimientosSoc.movimientos = sMovimientos;
                }
                else
                {
                    //Saldos
                    sSaldos = new List<clsSaldosMov>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        sSaldos.Add(new clsSaldosMov()
                        {
                            SaldoTotal = ds.Tables[0].Rows[i]["SALDO_TOTAL"].ToString(),
                            SaldoBloqueado = ds.Tables[0].Rows[i]["SALDO_BLOQUEADO"].ToString(),
                            SaldoDisponible = ds.Tables[0].Rows[i]["SALDO_DISPONIBLE"].ToString(),
                            TotalEfectivoIngreso = ds.Tables[0].Rows[i]["TOTEFECTIVOINGRESO"].ToString(),
                            TotalEfectivoEgreso = ds.Tables[0].Rows[i]["TOTEFECTIVOEGRESO"].ToString(),
                            TotalChequeIngreso = ds.Tables[0].Rows[i]["TOTCHEQUEINGRESO"].ToString(),
                            TotalChequeEgreso = ds.Tables[0].Rows[i]["TOTCHEQUEEGRESO"].ToString(),
                            SaldoInicial = ds.Tables[0].Rows[i]["SALDOINCIAL"].ToString()
                        });
                    }
                    MovimientosSoc.saldos = sSaldos;

                    //Movimientos
                    sMovimientos = new List<clsMovimientos>();
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        sMovimientos.Add(new clsMovimientos()
                        {
                            FechaTransa = ds.Tables[1].Rows[i]["FECHA_TRANSA"].ToString(),
                            CodigoTransaccion = ds.Tables[1].Rows[i]["CODIGO_TRANSACCION"].ToString(),
                            Transaccion = ds.Tables[1].Rows[i]["TRANSACCION"].ToString(),
                            CodigoConcepto = ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString(),
                            Concepto = ds.Tables[1].Rows[i]["CONCEPTO"].ToString(),
                            Abreviado = ds.Tables[1].Rows[i]["ABREVIADO"].ToString(),
                            EfectivoIngreso = ds.Tables[1].Rows[i]["EFECTIVO_INGRESO"].ToString(),
                            ChequeIngreso = ds.Tables[1].Rows[i]["CHEQUE_INGRESO"].ToString(),
                            EfectivoEgreso = ds.Tables[1].Rows[i]["EFECTIVO_EGRESO"].ToString(),
                            ChequeEgreso = ds.Tables[1].Rows[i]["CHEQUE_EGRESO"].ToString(),
                            Total = ds.Tables[1].Rows[i]["TOTAL"].ToString(),
                            Saldo = ds.Tables[1].Rows[i]["SALDO"].ToString(),
                            Observaciones = ds.Tables[1].Rows[i]["OBSERVACIONES"].ToString(),
                            FechaSistema = ds.Tables[1].Rows[i]["FECHA_SISTEMA"].ToString(),
                            Usuario = ds.Tables[1].Rows[i]["USUARIO"].ToString(),
                            Terminal = ds.Tables[1].Rows[i]["TERMINAL"].ToString(),
                            NumMovimiento = ds.Tables[1].Rows[i]["NUM_MOVIMIENTO"].ToString(),
                            Comprobante = ds.Tables[1].Rows[i]["COMPROBANTE"].ToString(),
                            AgenciaElabTransa = ds.Tables[1].Rows[i]["AGENCIA_ELAB_TRANSA"].ToString(),
                            Deposito = ds.Tables[1].Rows[i]["DEPOSITO"].ToString(),
                            Retiro = ds.Tables[1].Rows[i]["RETIRO"].ToString()
                        });
                    }
                    MovimientosSoc.movimientos = sMovimientos;
                }

                return MovimientosSoc;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener los movimientos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaMovimientos.CodigoError = "1";
                sRespuestaMovimientos.TipoError = "ERROR BASE DE DATOS";
                sRespuestaMovimientos.DescripcionError = mensajeError;

                MovimientosSoc.sRespuesta = sRespuestaMovimientos;
                return MovimientosSoc;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los movimientos.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuestaMovimientos.CodigoError = "3";
            sRespuestaMovimientos.TipoError = "ERROR WEB SERVICE";
            sRespuestaMovimientos.DescripcionError = mensajeError;

            MovimientosSoc.sRespuesta = sRespuestaMovimientos;
            return MovimientosSoc;
        }
    }

    //*************************DETALLE CREDITOS
    public clsDetalleCreditos DetalleCreditos(string sCodSocio, string sNumCredito)
    {
        clsDetalleCreditos detalleCred = new clsDetalleCreditos();
        List<clsTablaOriginalCred> tabOriginal;
        List<clsTablaCalculadaCred> tabCalculada;
        List<clsCuotasPagadasCred> cuotasPag;
        clsRespuestasJSON sRespuestaDetallesCred = new clsRespuestasJSON();

        string sError = "", mensajeError;

        //Variables de salida
        string sCuotaPend, sCuotaPendTotal, sFecCuotaPend, sCapitalPendiente, sTotalPendiente;

        //Desencripitar parametros de entrada
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string NumCredito = clsEncriptacion.DecryptStringAES(sNumCredito);

        //Obtener Detalle de los creditos
        try
        {
            Conexion();
            clsConsultas Consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = Consultas.devuelvePagosCuotasCreditos("1", "1", codSocio, NumCredito, out sCuotaPend, out sCuotaPendTotal, out sFecCuotaPend, out sCapitalPendiente, out sTotalPendiente, out sError);

            if (sError.Length == 0)
            {
                sRespuestaDetallesCred.CodigoError = "0";
                sRespuestaDetallesCred.TipoError = "";
                sRespuestaDetallesCred.DescripcionError = "";

                //Respuestas
                detalleCred.sRespuesta = sRespuestaDetallesCred;

                //Tabla Original
                tabOriginal = new List<clsTablaOriginalCred>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    tabOriginal.Add(new clsTablaOriginalCred()
                    {
                        Orden = ds.Tables[0].Rows[i]["ORDEN"].ToString(),
                        Fecha = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA"].ToString()).ToString("dd/MM/yyyy"),
                        Saldo = ds.Tables[0].Rows[i]["SALDO"].ToString(),
                        Capital = ds.Tables[0].Rows[i]["CAPITAL"].ToString(),
                        Dias = ds.Tables[0].Rows[i]["DIASI"].ToString(),
                        Interes = ds.Tables[0].Rows[i]["INTERES"].ToString(),
                        Pago = ds.Tables[0].Rows[i]["PAGO"].ToString(),
                        Rubros = ds.Tables[0].Rows[i]["RUBROS"].ToString(),
                        Total = ds.Tables[0].Rows[i]["TOTAL"].ToString()
                    });
                }
                detalleCred.tablaOriginal = tabOriginal;

                //Tabla Calculada
                tabCalculada = new List<clsTablaCalculadaCred>();
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    tabCalculada.Add(new clsTablaCalculadaCred()
                    {
                        OrdenCal = ds.Tables[1].Rows[i]["ORDENCAL"].ToString(),
                        CapitalCal = ds.Tables[1].Rows[i]["CAPITALCAL"].ToString(),
                        FecFinCal = Convert.ToDateTime(ds.Tables[1].Rows[i]["FECFINCAL"].ToString()).ToString("dd/MM/yyyy"),
                        InteresCal = ds.Tables[1].Rows[i]["INTERESCAL"].ToString(),
                        MoraCal = ds.Tables[1].Rows[i]["MORACAL"].ToString(),
                        RubrosCal = ds.Tables[1].Rows[i]["RUBROSCAL"].ToString(),
                        FecIniCal = Convert.ToDateTime(ds.Tables[1].Rows[i]["FECINICAL"].ToString()).ToString("dd/MM/yyyy"),
                        SaldoCal = ds.Tables[1].Rows[i]["SALDOCAL"].ToString(),
                        EstadoCal = ds.Tables[1].Rows[i]["ESTADOCAL"].ToString(),
                        DiasMoraCal = ds.Tables[1].Rows[i]["DIASMORACAL"].ToString(),
                        DiasIntCal = ds.Tables[1].Rows[i]["DIASINTCAL"].ToString(),
                        GestionCobro = ds.Tables[1].Rows[i]["GESTION_COBRO"].ToString(),
                        Total = ds.Tables[1].Rows[i]["TOTAL"].ToString()
                    });
                }
                detalleCred.tablaCalculada = tabCalculada;

                //Pagos
                cuotasPag = new List<clsCuotasPagadasCred>();
                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    cuotasPag.Add(new clsCuotasPagadasCred()
                    {
                        PagoNumero = ds.Tables[2].Rows[i]["PAGO_NUMERO"].ToString(),
                        Fecha = Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA"].ToString()).ToString("dd/MM/yyyy"),
                        Valor = ds.Tables[2].Rows[i]["VALOR"].ToString(),
                        Capital = ds.Tables[2].Rows[i]["CAPITAL"].ToString(),
                        Interes = ds.Tables[2].Rows[i]["INTERES"].ToString(),
                        Mora = ds.Tables[2].Rows[i]["MORA"].ToString(),
                        DiasMora = int.Parse(ds.Tables[2].Rows[i]["DIASMORACAL"].ToString()),
                        Rubros = ds.Tables[2].Rows[i]["RUBROS"].ToString(),
                        Notificaciones = ds.Tables[2].Rows[i]["NOTIFICACIONES"].ToString(),
                        CostosJudiciales = ds.Tables[2].Rows[i]["COSTOS_JUDICIALES"].ToString(),
                        GestionCobro = ds.Tables[2].Rows[i]["GESTION_COBRO"].ToString()
                    });
                }
                detalleCred.cuotasPagadas = cuotasPag;

                return detalleCred;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener detalle de creditos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuestaDetallesCred.CodigoError = "1";
                sRespuestaDetallesCred.TipoError = "ERROR BASE DE DATOS";
                sRespuestaDetallesCred.DescripcionError = mensajeError;

                detalleCred.sRespuesta = sRespuestaDetallesCred;
                return detalleCred;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener detalle de creditos.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuestaDetallesCred.CodigoError = "3";
            sRespuestaDetallesCred.TipoError = "ERROR WEB SERVICE";
            sRespuestaDetallesCred.DescripcionError = mensajeError;

            detalleCred.sRespuesta = sRespuestaDetallesCred;
            return detalleCred;
        }

    }

    public clsTransferenciaJSON CuentasDestinoInt(string sCodSocio, string codigoProducto)
    {
        clsTransferenciaJSON transDestinoInt = new clsTransferenciaJSON();
        List<clsCuentaDestinoInt> cuentasDestinoInt;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", sPVerror = "", mensajeError;


        //Desencripta parametros de entrada
        //string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

        //Obtener cuentas de origen
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.ListarCuentasDestino("1", codSocio, codigoProducto, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    transDestinoInt.sRespuesta = sRespuesta;

                    //Cuentas Origen
                    cuentasDestinoInt = new List<clsCuentaDestinoInt>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasDestinoInt.Add(new clsCuentaDestinoInt()
                        {
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoMoneda = ds.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                            AliasCuenta = ds.Tables[0].Rows[i]["ALIAS_CUENTA"].ToString(),
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Email = ds.Tables[0].Rows[i]["E_MAIL"].ToString()
                        });
                    }

                    transDestinoInt.listaCuentasDestinoSocios = cuentasDestinoInt;
                    return transDestinoInt;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener cuentas de destino interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    sRespuesta.DescripcionError = sPVerror;

                    transDestinoInt.sRespuesta = sRespuesta;
                    return transDestinoInt;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener cuentas de destino interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                sRespuesta.DescripcionError = mensajeError;

                transDestinoInt.sRespuesta = sRespuesta;
                return transDestinoInt;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener cuentas de destino interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transDestinoInt.sRespuesta = sRespuesta;
            return transDestinoInt;
        }

    }

    public clsDatosCuentaDestinoSocio DatosDestinoSocio(string sNumCuenta, string sCodProd)
    {
        clsDatosCuentaDestinoSocio datosDestSocio = new clsDatosCuentaDestinoSocio();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", mensajeError;

        //Desencripta parametros de entrada
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string codProd = clsEncriptacion.DecryptStringAES(sCodProd);

        //Obtener Datos Cuenta Destino Socio
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.CargarCuentaDestino(numCuenta, codProd, out sError);

            if (sError.Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                //Respuestas
                datosDestSocio.sRespuesta = sRespuesta;

                //Carga de datos
                datosDestSocio.CuentaDestino = ds.Tables[0].Rows[0]["CTADESTINO"].ToString();
                datosDestSocio.Nombres = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                datosDestSocio.Cedula = ds.Tables[0].Rows[0]["CEDULA"].ToString();
                datosDestSocio.Descripcion = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                datosDestSocio.SaldoTotal = ds.Tables[0].Rows[0]["CUEN_SALDO_TOTAL"].ToString();
                datosDestSocio.SaldoBloqueado = ds.Tables[0].Rows[0]["CUEN_SALDO_BLOQUEADO"].ToString();
                datosDestSocio.SaldoDisponible = ds.Tables[0].Rows[0]["CUEN_SALDO_DISP"].ToString();
                datosDestSocio.CodigoProducto = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                datosDestSocio.CodigoMoneda = ds.Tables[0].Rows[0]["CODIGO_MONEDA"].ToString();
                datosDestSocio.CodigoEmpresa = ds.Tables[0].Rows[0]["CODIGO_EMPRESA"].ToString();
                datosDestSocio.NumeroId = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

                return datosDestSocio;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener datos de la cuenta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                datosDestSocio.sRespuesta = sRespuesta;
                return datosDestSocio;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener datos de la cuenta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            datosDestSocio.sRespuesta = sRespuesta;
            return datosDestSocio;
        }
    }

    public clsRespuestaGrabaTransInt GrabarTransInt(string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                                    string sValTrans,
                                                    string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                    string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                                    string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                                    string sErrorDescripcion, string sCliIdentificacionDestino,
                                                    string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                    string sCliCodigoCore, string sInOut, string sTipoTransferencia)
    {
        clsRespuestaGrabaTransInt RespuestaGrabaTrans = new clsRespuestaGrabaTransInt();

        string sPVerror, sNumTran, sError, mensajeError;

        //Desencripta variables
        string CodProductoOri = "1";
        string NumCuentaOri = clsEncriptacion.DecryptStringAES(sNumCuentaOri);
        string CodProDes = clsEncriptacion.DecryptStringAES(sCodProDes);
        string CodNumCuenDes = clsEncriptacion.DecryptStringAES(sCodNumCuenDes);
        string ValTrans = clsEncriptacion.DecryptStringAES(sValTrans);
        string TranPlataforma = clsEncriptacion.DecryptStringAES(sTranPlataforma);
        string TranFecha = clsEncriptacion.DecryptStringAES(sTranFecha);
        string TranDispositivo = clsEncriptacion.DecryptStringAES(sTranDispositivo);
        string TranObservaciones = clsEncriptacion.DecryptStringAES(sTranObservaciones);
        string TranSubtipo = clsEncriptacion.DecryptStringAES(sTranSubtipo);
        string SerId = clsEncriptacion.DecryptStringAES(sSerId);
        string SerNombre = clsEncriptacion.DecryptStringAES(sSerNombre);
        string EstadoTransaccion = clsEncriptacion.DecryptStringAES(sEstadoTransaccion);
        string TranMensaje = clsEncriptacion.DecryptStringAES(sTranMensaje);
        string ErrorCodigo = clsEncriptacion.DecryptStringAES(sErrorCodigo);
        string ErrorTipo = clsEncriptacion.DecryptStringAES(sErrorTipo);
        string ErrorDescripcion = clsEncriptacion.DecryptStringAES(sErrorDescripcion);
        string CliIdentificacionOrigen = recursosJWT.ObtenerDatosJWT().Id;
        string CliIdentificacionDestino = clsEncriptacion.DecryptStringAES(sCliIdentificacionDestino);
        string CliNombresCompletoDestino = clsEncriptacion.DecryptStringAES(sCliNombresCompletoDestino);
        string CodigoIndFinanciera = clsEncriptacion.DecryptStringAES(sCodigoIndFinanciera);
        string CodigoTipoCuenta = clsEncriptacion.DecryptStringAES(sCodigoTipoCuenta);
        string CliCodigoCore = clsEncriptacion.DecryptStringAES(sCliCodigoCore);
        string InOut = clsEncriptacion.DecryptStringAES(sInOut);
        string TipoTransferencia = clsEncriptacion.DecryptStringAES(sTipoTransferencia);


        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        var ctaValida = recursosSocios.ValidarCuentaSocio(NumCuentaOri, CodProductoOri, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVerror);
        if (!ctaValida)
        {
            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "1";
            RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
            RespuestaGrabaTrans.DescripcionError = sPVerror;

            return RespuestaGrabaTrans;
        }

        if (!string.IsNullOrEmpty(ValTrans) && decimal.Parse(ValTrans) < 0)
        {
            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "1";
            RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
            RespuestaGrabaTrans.DescripcionError = "El valor a transferir es invalido.";

            return RespuestaGrabaTrans;
        }


        //Proceso de transaccion
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean grabarTransa = transferencias.GuardarTransInternas(CodProductoOri, NumCuentaOri, CodProDes, CodNumCuenDes, ValTrans, TranPlataforma,
                                                                       TranFecha, TranDispositivo, TranObservaciones, TranSubtipo,
                                                                       SerId, SerNombre, EstadoTransaccion, TranMensaje, ErrorCodigo, ErrorTipo,
                                                                       ErrorDescripcion, CliIdentificacionOrigen, CliIdentificacionDestino, CliNombresCompletoDestino, CodigoIndFinanciera,
                                                                       CodigoTipoCuenta, CliCodigoCore, InOut, TipoTransferencia,
                                                                       out sPVerror, out sNumTran, out sError);

            if (sError.Length == 0 && grabarTransa)
            {
                if (sPVerror.Length == 0)
                {
                    RespuestaGrabaTrans.estadoTransaccion = true;
                    RespuestaGrabaTrans.tranNumeroMovimiento = sNumTran;
                    RespuestaGrabaTrans.tranMensaje = "La Transferencia se realizo exitosamente.";
                    RespuestaGrabaTrans.CodigoError = "0";
                    RespuestaGrabaTrans.TipoError = "Sin errores";
                    RespuestaGrabaTrans.DescripcionError = "";

                    RespuestaGrabaTrans.NumTransa = sNumTran;

                    return RespuestaGrabaTrans;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al realizar transferencia interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    RespuestaGrabaTrans.estadoTransaccion = false;
                    RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                    RespuestaGrabaTrans.tranMensaje = "";
                    RespuestaGrabaTrans.CodigoError = "2";
                    RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                    RespuestaGrabaTrans.DescripcionError = sPVerror;

                    return RespuestaGrabaTrans;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al realizar transferencia interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE BASE DE DATOS";
                RespuestaGrabaTrans.DescripcionError = mensajeError;

                return RespuestaGrabaTrans;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar transferencia interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "3";
            RespuestaGrabaTrans.TipoError = "ERROR WEB SERVICE";
            RespuestaGrabaTrans.DescripcionError = mensajeError;

            return RespuestaGrabaTrans;
        }
    }

    public clsRespuestaGrabaTransInt GrabarTransIntBilletera(string stipoPago, string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                                string sValTrans, string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                                string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                                string sErrorDescripcion, string sCliIdentificacionDestino,
                                                string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                string sCliCodigoCore, string sInOut, string sTipoTransferencia, string strCodigoQr)
    {
        clsRespuestaGrabaTransInt RespuestaGrabaTrans = new clsRespuestaGrabaTransInt();

        string sPVerror, sNumTran = "", sError = "", mensajeError;

        //Desencripta variables
        string CodProductoOri = "1";
        string NumCuentaOri = clsEncriptacion.DecryptStringAES(sNumCuentaOri);
        string CodProDes = clsEncriptacion.DecryptStringAES(sCodProDes);
        string CodNumCuenDes = clsEncriptacion.DecryptStringAES(sCodNumCuenDes);
        string ValTrans = clsEncriptacion.DecryptStringAES(sValTrans);
        string TranPlataforma = clsEncriptacion.DecryptStringAES(sTranPlataforma);
        string TranFecha = clsEncriptacion.DecryptStringAES(sTranFecha);
        string TranDispositivo = clsEncriptacion.DecryptStringAES(sTranDispositivo);
        string TranObservaciones = clsEncriptacion.DecryptStringAES(sTranObservaciones);
        string TranSubtipo = clsEncriptacion.DecryptStringAES(sTranSubtipo);
        string SerId = clsEncriptacion.DecryptStringAES(sSerId);
        string SerNombre = clsEncriptacion.DecryptStringAES(sSerNombre);
        string EstadoTransaccion = clsEncriptacion.DecryptStringAES(sEstadoTransaccion);
        string TranMensaje = clsEncriptacion.DecryptStringAES(sTranMensaje);
        string ErrorCodigo = clsEncriptacion.DecryptStringAES(sErrorCodigo);
        string ErrorTipo = clsEncriptacion.DecryptStringAES(sErrorTipo);
        string ErrorDescripcion = clsEncriptacion.DecryptStringAES(sErrorDescripcion);
        string CliIdentificacionOrigen = recursosJWT.ObtenerDatosJWT().Id;
        string CliIdentificacionDestino = clsEncriptacion.DecryptStringAES(sCliIdentificacionDestino);
        string CliNombresCompletoDestino = clsEncriptacion.DecryptStringAES(sCliNombresCompletoDestino);
        string CodigoIndFinanciera = clsEncriptacion.DecryptStringAES(sCodigoIndFinanciera);
        string CodigoTipoCuenta = clsEncriptacion.DecryptStringAES(sCodigoTipoCuenta);
        string CliCodigoCore = clsEncriptacion.DecryptStringAES(sCliCodigoCore);
        string InOut = clsEncriptacion.DecryptStringAES(sInOut);
        string TipoTransferencia = clsEncriptacion.DecryptStringAES(sTipoTransferencia);


        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();

        var ctaValida = stipoPago.Equals("0") ? recursosSocios.ValidarCuentaSocio(CodNumCuenDes, CodProductoOri, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVerror) : recursosSocios.ValidarCuentaSocio(NumCuentaOri, CodProductoOri, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVerror);

        if (!ctaValida)
        {
            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "1";
            RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
            RespuestaGrabaTrans.DescripcionError = sPVerror;
            return RespuestaGrabaTrans;
        }

        // Validacion valores negativos
        if (!string.IsNullOrEmpty(ValTrans) && decimal.Parse(ValTrans) < 0)
        {
            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "1";
            RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
            RespuestaGrabaTrans.DescripcionError = "El valor a transferir es invalido.";
            return RespuestaGrabaTrans;
        }

        //Proceso de transaccion
        try
        {
            log.Info("1.GrabarTransIntBilletera  " + strCodigoQr);
            String[] codigoQRArrayEP = new string[] { "x" };

            if (strCodigoQr != null)
            {
                codigoQRArrayEP = strCodigoQr.Split(':');
            }

            Boolean grabarTransa = false;
            if (codigoQRArrayEP.Length == 1)
            {
                // Proceso normal de cuentas CREA
                Conexion();
                clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                grabarTransa = transferencias.GuardarTransInternasBilletera(stipoPago, CodProductoOri, NumCuentaOri, CodProDes, CodNumCuenDes, ValTrans, TranPlataforma,
                                                                           TranFecha, TranDispositivo, TranObservaciones, TranSubtipo,
                                                                           SerId, SerNombre, EstadoTransaccion, TranMensaje, ErrorCodigo, ErrorTipo,
                                                                           ErrorDescripcion, CliIdentificacionOrigen, CliIdentificacionDestino, CliNombresCompletoDestino, CodigoIndFinanciera,
                                                                           CodigoTipoCuenta, CliCodigoCore, InOut, TipoTransferencia,
                                                                           out sPVerror, out sNumTran, out sError);

            }
            else
            {
                if (codigoQRArrayEP[0].ToString() == "EP")
                {
                    log.Info("1.GrabarTransIntBilletera  " + codigoQRArrayEP[0].ToString());
                    // Proceso para Empresas publicas
                    strCodigoQr = codigoQRArrayEP[1];

                    //TODO: Obtener el correo
                    grabarTransa = GuardarPagosFarmasol("108", CliCodigoCore, CliIdentificacionOrigen, NumCuentaOri, CliIdentificacionOrigen,
                        CliNombresCompletoDestino, "", "", ValTrans, "0", ValTrans, TranDispositivo, strCodigoQr, out sPVerror, out sNumTran, out sError);

                    
                }
                else
                {
                    String[] arrayEntidad = codigoQRArrayEP[1].Split('.');
                    strCodigoQr = arrayEntidad[1] + "." + arrayEntidad[2];
                    // Proceso Cuentas Empresas externas
                    Conexion();
                    clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    grabarTransa = transferencias.GuardarTransInternasBilletera(stipoPago, CodProductoOri, NumCuentaOri, CodProDes, CodNumCuenDes, ValTrans, TranPlataforma,
                                                                           TranFecha, TranDispositivo, TranObservaciones, TranSubtipo,
                                                                           SerId, SerNombre, EstadoTransaccion, TranMensaje, ErrorCodigo, ErrorTipo,
                                                                           ErrorDescripcion, CliIdentificacionOrigen, CliIdentificacionDestino, CliNombresCompletoDestino, CodigoIndFinanciera,
                                                                           CodigoTipoCuenta, CliCodigoCore, InOut, TipoTransferencia,
                                                                           out sPVerror, out sNumTran, out sError);

                    string response = "";
                    if (sError.Length == 0 && grabarTransa)
                    {
                        if (sPVerror.Length == 0)
                        {
                            response = putPayCoral(sNumTran, arrayEntidad[4]);
                            if (response.Length != 0)
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_GENERAL",
                                    Mensaje = "El estado de su transaccion se encuentra: " + response,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVerror
                                });

                                RespuestaGrabaTrans.estadoTransaccion = false;
                                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                                RespuestaGrabaTrans.tranMensaje = "";
                                RespuestaGrabaTrans.CodigoError = "2";
                                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                                RespuestaGrabaTrans.DescripcionError = "No se ha realizado la transferencias, el estado de su transacción es: " + response;

                                return RespuestaGrabaTrans;
                            }
                        }
                    }
                    else
                    {
                        mensajeError = "sPVError : Ha ocurrido un problema al realizar transferencia interna.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVerror
                        });

                        RespuestaGrabaTrans.estadoTransaccion = false;
                        RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                        RespuestaGrabaTrans.tranMensaje = "";
                        RespuestaGrabaTrans.CodigoError = "2";
                        RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                        RespuestaGrabaTrans.DescripcionError = response;

                        return RespuestaGrabaTrans;
                    }
                }

            }

            if (sError.Length == 0 && grabarTransa)
            {
                if (sPVerror.Length == 0)
                {
                    // Envia a actualizar el pago como Ok

                    RespuestaGrabaTrans.estadoTransaccion = true;
                    RespuestaGrabaTrans.tranNumeroMovimiento = sNumTran;
                    RespuestaGrabaTrans.tranMensaje = "La Transferencia se realizo exitosamente.";
                    RespuestaGrabaTrans.CodigoError = "0";
                    RespuestaGrabaTrans.TipoError = "Sin errores";
                    RespuestaGrabaTrans.DescripcionError = "";

                    RespuestaGrabaTrans.NumTransa = sNumTran;

                    if (!string.IsNullOrEmpty(strCodigoQr) && !strCodigoQr.Equals(""))
                    {
                        // Validar si el strCodigoQr contiene empresa.sucursal
                        var codigoQrArray = strCodigoQr.Split('.');
                        if (codigoQrArray.Length == 1)
                        {
                            strCodigoQr = getEmpresaSucursal(strCodigoQr);
                        }
                        // Save transaction to the report
                        Conexion();
                        clsTransferencias transferencias2 = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        Boolean registrarTransaccion = transferencias2.RegistroPagosComercios(sNumTran, NumCuentaOri, CodNumCuenDes, ValTrans, TranPlataforma,
                                                                           TranDispositivo, SerNombre, CliIdentificacionOrigen, CliIdentificacionDestino,
                                                                           CliNombresCompletoDestino, strCodigoQr, out sPVerror, out sError);

                        // Save data to promotion
                        guardarInfoPromocion(CliCodigoCore, ValTrans, strCodigoQr, sNumTran, NumCuentaOri);

                        if (codigoQRArrayEP.Length == 1)
                        {
                            if (codigoQRArrayEP[0].ToString() == "EP")
                            {
                                strCodigoQr = "EP:" + strCodigoQr;
                            }
                        }

                            Conexion();
                        clsTransferencias transferencias1 = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet ds = transferencias1.EnvioNotificacionCajarQr(strCodigoQr, sNumTran, CliIdentificacionDestino, out sPVerror, out sError);
                        log.Info("EnvioNotificacionCajarQr: " + "strCodigoQr: " + strCodigoQr + "sNumTran: " + sNumTran + "CliIdentificacionDestino: " + CliIdentificacionDestino + "sPVerror: " + sPVerror + "sError: " + sError);
                        if (sError.Length == 0)
                        {
                            if (sPVerror.Length == 0)
                            {
                                return RespuestaGrabaTrans;
                            }
                            else
                            {
                                mensajeError = "sPVError : Ha ocurrido un problema al realizar transferencia interna.";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_GENERAL",
                                    Mensaje = mensajeError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVerror
                                });

                                RespuestaGrabaTrans.estadoTransaccion = false;
                                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                                RespuestaGrabaTrans.tranMensaje = "";
                                RespuestaGrabaTrans.CodigoError = "0";
                                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION ENVIO NOTIFICACION BILLETERA ELECTRONICA";
                                RespuestaGrabaTrans.DescripcionError = sPVerror;

                                return RespuestaGrabaTrans;
                            }
                        }
                    }
                    return RespuestaGrabaTrans;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al realizar transferencia interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    RespuestaGrabaTrans.estadoTransaccion = false;
                    RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                    RespuestaGrabaTrans.tranMensaje = "";
                    RespuestaGrabaTrans.CodigoError = "2";
                    RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                    RespuestaGrabaTrans.DescripcionError = sPVerror;

                    return RespuestaGrabaTrans;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al realizar transferencia interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE BASE DE DATOS";
                RespuestaGrabaTrans.DescripcionError = mensajeError;

                return RespuestaGrabaTrans;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar transferencia interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "3";
            RespuestaGrabaTrans.TipoError = "ERROR WEB SERVICE";
            RespuestaGrabaTrans.DescripcionError = mensajeError;

            return RespuestaGrabaTrans;
        }
    }

    /**
     * Obtener el codigoEmpresa y CodigoSucursal debido a que los primeros comercios tienen otra nomenclatura. Ejm: CREASE01
     */
    private string getEmpresaSucursal(string strCodigoQr)
    {

        var connectionDB = datosConexionBD;
        // Validacion de transacciones por billetera. (Solo un pago por dia = || > a $5 cuenta para promo2)
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        DataSet getCodEmpCodSuc = ps.CargarDatosSql("select CODIGO_INSTITUCION, CBS_CODIGO from COOPCREA.CAPTA_BILLELECT_SUCURSAL WHERE CBS_IDENTIFICADOR_QR= '" + strCodigoQr + "'", out sError);
        return getCodEmpCodSuc.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString() + "." + getCodEmpCodSuc.Tables[0].Rows[0]["CBS_CODIGO"].ToString();
    }

    /**
     * Update del estado de la transaccion Empresas externas
     */
    private string putPayCoral(string codigoMovimiento, string codigoTransaccion)
    {
        try
        {
            var connectionDB1 = datosConexionBD;
            var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);

            DataSet getStateTransaction = ps1.CargarDatosSql("SELECT * FROM COOPCREA.CAPTA_BILLELECT_EXTERNA WHERE CODIGO_TRANSACCION = " + codigoTransaccion, out sError);

            if (getStateTransaction.Tables[0].Rows.Count == 0) return "pago inexistente";
            log.Info("MONTO PAGO CORAL...:" + getStateTransaction.Tables[0].Rows[0]["MONTO"].ToString());
            if (getStateTransaction.Tables[0].Rows[0]["ESTADO"].ToString() == "PENDIENTE")
            {
                //--Creo objeto para guardar el pago del Código QR
                DataTransaccionGeneraQr dataTransaccionPayment = new DataTransaccionGeneraQr()
                {
                    codigoInstitucion = getStateTransaction.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                    monto = getStateTransaction.Tables[0].Rows[0]["MONTO"].ToString().Replace(",", "."),
                    codigoTransaccion = codigoTransaccion,
                    codigoSucursal = getStateTransaction.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString(),
                    terminal = getStateTransaction.Tables[0].Rows[0]["TERMINAL"].ToString(),
                    identificacionSocio = getStateTransaction.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString(),
                    identificacionCajera = getStateTransaction.Tables[0].Rows[0]["IDENTIFICACION_CAJERA"].ToString(),
                    nombreCajera = getStateTransaction.Tables[0].Rows[0]["NOMBRE_CAJERA"].ToString(),
                    ciudad = getStateTransaction.Tables[0].Rows[0]["CIUDAD"].ToString(),
                    direccionSucursal = getStateTransaction.Tables[0].Rows[0]["DIRECCION_SUCURSAL"].ToString(),
                    nombreSucursal = getStateTransaction.Tables[0].Rows[0]["NOMBRE_SUCURSAL"].ToString(),
                    estado = "PAGADO",
                    uuid = RecursosBilleteraExterna.getUuid(),
                    codigoMovimiento = codigoMovimiento,
                    sucursalEntidadExterna = getStateTransaction.Tables[0].Rows[0]["NUMERO_SUCURSAL_ENTIDAD"].ToString()
                };

                var connectionDB = datosConexionBD;
                var procBillElect = new clsProcedimientosBilleteraExterna(connectionDB[0], connectionDB[1], connectionDB[2]);
                Boolean insert = procBillElect.GuardaDataPaymentCodigoQr(dataTransaccionPayment, out sError);
                if (!insert && sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "CORAL BE:" + getStateTransaction.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString(),
                        Forma = "Service.cs",
                        Mensaje = "sError: Guardar información del pago por Codigo QR",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    return "error al registrar el pago";
                }

                return "";
            }

            return getStateTransaction.Tables[0].Rows[0]["ESTADO"].ToString();
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "CORAL BE:",
                Forma = "Service.cs",
                Mensaje = "Exception: Ha ocurrido un error al registrar el pago del QR CORAL.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return "Exception: Ha ocurrido un error al momento de registrar el pago.";
        }
    }

    /**
    * Registrar data valida para la promocion
    **/
    private void guardarInfoPromocion(string codigoSocio, string ValTrans, string strCodigoQr, string codigoMovimiento, string numCuentaOrigen)
    {
        string sPVerror;
        var codigoQrArray = strCodigoQr.Split('.');
        var valorPayArray = ValTrans.Split('.');
        int intValueTrx = int.Parse(valorPayArray[0]);
        if (intValueTrx >= 5)
        {
            // Consulta si existe alguna trx de billetera
            Conexion();
            var connectionDB2 = datosConexionBD;
            clsTransferencias transferencias2 = new clsTransferencias(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
            DataSet getTransaccionesBilletera = transferencias2.ConsultaTransacciones(codigoSocio, out sPVerror, out sError);

            int numeroTrx = int.Parse(getTransaccionesBilletera.Tables[0].Rows[0]["N_TRANSACCIONES"].ToString());

            // Validacion de primer pago en la billetera para registro. (Si aplica para la promo1 no se registra en la BD)
            if (numeroTrx == 1)
            {
                log.Info("NO SE REGISTRA LA TRANSACCION DEBIDO A QUE YA APLICO PARA LA PROMO1: NUMERO DE TRANSACION EN BILLETERA: " + numeroTrx + " VALOR: " + intValueTrx);
            }
            else
            {
                // Validacion de transacciones por billetera. (Solo un pago por dia = || > a $5 cuenta para promo2)
                Conexion();
                var connectionDB = datosConexionBD;
                var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
                DataSet getPayToday = ps.CargarDatosSql("SELECT COUNT(*) NUM_TRX_PROMO FROM CAPTA_BILLELECT_PAGO_COMERCIOS WHERE CODIGO_SOCIO=" + codigoSocio
                     + " AND CODIGO_INSTITUCION= " + codigoQrArray[0]
                     + " AND VALOR_PAGADO >= 5"
                    + " AND TRUNC(FECHA_INGRESO) = TRUNC(SYSDATE)", out sError);
                int numPayTodayPromo2 = int.Parse(getPayToday.Tables[0].Rows[0]["NUM_TRX_PROMO"].ToString());

                if (numPayTodayPromo2 == 1)
                {
                    bool promo = BlueDays("PROMOCION_BILLETERA_BLUE_DAYS", "1", "103");
                    string estado = promo ? "AA" : "A";
                    // Guardar un registro para la promo
                    Conexion();
                    var connectionDB3 = datosConexionBD;
                    clsTransferencias transferencias3 = new clsTransferencias(connectionDB3[0], connectionDB3[1], connectionDB3[2]);
                    bool setTransaccionesBilleteraPromo = transferencias3.RegistroPagosComerciosPremios(codigoSocio, codigoMovimiento, numCuentaOrigen, ValTrans,
                        strCodigoQr, estado, out sPVerror, out sError);
                }

            }
        }
    }

    /**
     * Validacion si son dias de promocion
     **/
    public bool BlueDays(string idParametrosSistemaFechas, string canal, string codigoProducto)
    {

        try
        {
            var recursosParametroSistema = new RecursosParametrosSistema();
            ParametroSistema psistemaFechas = recursosParametroSistema.getParametroSistema(idParametrosSistemaFechas, canal, codigoProducto);

            if (psistemaFechas == null)
            {
                return false;
            }
            else
            {
                FechasMantenimiento fechas = new FechasMantenimiento();

                string respFechas = psistemaFechas.sValorTexto.ToString().Trim();
                char[] delimiterCharsFirst = { '|' };
                string[] words = respFechas.Split(delimiterCharsFirst);

                foreach (string w in words)
                {
                    if (w.Length != 0)
                    {
                        //clsTipoPago tpago = new clsTipoPago();
                        char[] delimiterCharsSecond = { '=' };
                        string[] words1 = w.Split(delimiterCharsSecond);
                        if (words1[0].Equals("FINICIO"))
                        {
                            fechas.finicio = words1[1];
                        }
                        if (words1[0].Equals("HORAINICIO"))
                        {
                            fechas.horainicio = words1[1];
                        }
                        if (words1[0].Equals("FFINAL"))
                        {
                            fechas.ffinal = words1[1];
                        }
                        if (words1[0].Equals("HORAFINAL"))
                        {
                            fechas.horafinal = words1[1];
                        }
                    }
                }

                DateTime fechaActual = DateTime.Now;
                DateTime finicio = DateTime.Parse(fechas.finicio);
                DateTime ffinal = DateTime.Parse(fechas.ffinal);
                string fechaDesde = fechas.finicio.Substring(0, 10);
                string fechaHasta = fechas.ffinal.Substring(0, 10);
                string horaActual = fechaActual.Hour.ToString() + ":" + fechaActual.Minute;
                DateTime fechaActualAux = DateTime.Parse(fechaActual.ToString("dd/MM/yyyy HH:mm"));

                int resultInit = DateTime.Compare(fechaActualAux, finicio);
                int resultEnd = DateTime.Compare(fechaActualAux, ffinal);


                if ((resultInit == 0 || resultInit > 0) && (resultEnd == 0 || resultEnd < 0))
                {
                    return true;
                }

            }
            return false;
        }
        catch (Exception ex)
        {
            string msgError = "Exception: Ha ocurrido un error al momento de obtener el mensaje de Mantenimiento";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : OBTENER MENSAJE DE MANTENIMIENTO",
                Mensaje = msgError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return false;
        }
    }

    public clsRespuestaValidaCtaDestinoTI ValidaCtaDestinoTI(string sNumCuenta, string sCodProd)
    {
        clsRespuestaValidaCtaDestinoTI validaCta = new clsRespuestaValidaCtaDestinoTI();
        string sPVerror, sError, mensajeError;

        //Desencriptacion 
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string codProd = clsEncriptacion.DecryptStringAES(sCodProd);

        //Proceso de validacion
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.ValidaCtaDestTI(numCuenta, codProd, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    validaCta.CodigoError = "0";
                    validaCta.TipoError = "SIN ERRORES";
                    validaCta.DescripcionError = "";

                    validaCta.sNumCuenta = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    validaCta.sNombres = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                    validaCta.sCedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    validaCta.sProducto = ds.Tables[0].Rows[0]["NOMBRE_PRODUCTO"].ToString();
                    validaCta.sEmail = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                    validaCta.estadoValidacion = true;

                    return validaCta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al validar cuenta de destino.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    validaCta.estadoValidacion = false;
                    validaCta.CodigoError = "2";
                    validaCta.TipoError = "ERROR DE INFORMACION";
                    validaCta.DescripcionError = sPVerror;

                    return validaCta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar cuenta de destino.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                validaCta.estadoValidacion = false;
                validaCta.CodigoError = "1";
                validaCta.TipoError = "ERROR DE BASE DE DATOS";
                validaCta.DescripcionError = mensajeError;

                return validaCta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar cuenta de destino.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            validaCta.estadoValidacion = false;
            validaCta.CodigoError = "3";
            validaCta.TipoError = "ERROR WEB SERVICE";
            validaCta.DescripcionError = mensajeError;

            return validaCta;
        }
    }


    public clsRespuestaValidaCtaDestinoTI2 ValidaCtaDestinoTIV3(string sNumCuenta, string sCodProd)
    {
        clsRespuestaValidaCtaDestinoTI2 validaCta = new clsRespuestaValidaCtaDestinoTI2();
        string sPVerror, sError, mensajeError;

        //Desencriptacion 
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string codProd = clsEncriptacion.DecryptStringAES(sCodProd);

        clsTransferenciaJSON retiros = new clsTransferenciaJSON();

        List<clsRespuestaValidaCtaDestinoTI> cuentasOrigen;



        //Proceso de validacion
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.ValidaCtaDestTIV3(numCuenta, codProd, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    validaCta.CodigoError = "0";
                    validaCta.TipoError = "SIN ERRORES";
                    validaCta.DescripcionError = "";
                    validaCta.estadoValidacion = true;

                    cuentasOrigen = new List<clsRespuestaValidaCtaDestinoTI>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasOrigen.Add(new clsRespuestaValidaCtaDestinoTI()
                        {
                            sNumCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            sNombres = ds.Tables[0].Rows[i]["SOCIO"].ToString(),
                            sCedula = ds.Tables[0].Rows[i]["MCLI_NUMERO_ID"].ToString(),
                            sProducto = ds.Tables[0].Rows[i]["NOMBRE_PRODUCTO"].ToString(),
                            sEmail = ds.Tables[0].Rows[i]["EMAIL"].ToString(),
                            estadoValidacion = true
                        });
                    }

                    validaCta.clsrespuestaValidaCtaDestinoTI2 = cuentasOrigen;
                    return validaCta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al validar cuenta de destino.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    validaCta.estadoValidacion = false;
                    validaCta.CodigoError = "2";
                    validaCta.TipoError = "ERROR DE INFORMACION";
                    validaCta.DescripcionError = "Ha ocurrido un problema al validar la cuenta de destino. Por favor verifique que la cuenta/identificación sea correcta";

                    return validaCta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al validar cuenta de destino.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                validaCta.estadoValidacion = false;
                validaCta.CodigoError = "1";
                validaCta.TipoError = "ERROR DE BASE DE DATOS";
                validaCta.DescripcionError = mensajeError;

                return validaCta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar cuenta de destino.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            validaCta.estadoValidacion = false;
            validaCta.CodigoError = "3";
            validaCta.TipoError = "ERROR WEB SERVICE";
            validaCta.DescripcionError = mensajeError;

            return validaCta;
        }
    }

    public clsRespuestasJSON GrabarCuentaDestinoTI(string sCodSocio, string sCodProducto, string sCodMoneda, string sAliasCuenta,
                                                   string sNumCuenta, string sEmail)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;

        //Desencriptacion Datos
        //string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string codProducto = clsEncriptacion.DecryptStringAES(sCodProducto);
        string codMoneda = clsEncriptacion.DecryptStringAES(sCodMoneda);
        string aliasCuenta = clsEncriptacion.DecryptStringAES(sAliasCuenta);
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string email = clsEncriptacion.DecryptStringAES(sEmail);

        //Proceso Grabar Cuenta
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarDestino = transferencias.grabarCtaDestinoTI("N", codSocio, codProducto, codMoneda, aliasCuenta, numCuenta, email, out sPVError, out sError);

            if (sError.Length == 0 && grabarDestino)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al guardar cuenta de destino interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al guardar cuenta de destino interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al guardar cuenta de destino interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //*********************************METODO PARA MODIFICAR CUENTAS DESTINO INTERNAS
    public clsRespuestasJSON ModificarCuentaDestinoTI(string sCodSocio, string sCodProducto, string sCodMoneda, string sAliasCuenta,
                                                   string sNumCuenta, string sEmail)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;

        //Desencriptacion Datos
        //string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string codProducto = clsEncriptacion.DecryptStringAES(sCodProducto);
        string codMoneda = clsEncriptacion.DecryptStringAES(sCodMoneda);
        string aliasCuenta = clsEncriptacion.DecryptStringAES(sAliasCuenta);
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string email = clsEncriptacion.DecryptStringAES(sEmail);

        //Proceso Grabar Cuenta
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarDestino = transferencias.grabarCtaDestinoTI("M", codSocio, codProducto, codMoneda, aliasCuenta, numCuenta, email, out sPVError, out sError);

            if (sError.Length == 0 && grabarDestino)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al modificar cuenta de destino interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al modificar cuenta de destino interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al modificar cuenta de destino interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //*********************************METODO PARA ELIMINAR CUENTAS DESTINO INTERNAS
    public clsRespuestasJSON EliminarCuentaDestinoTI(string sCodSocio, string sCodProducto, string sCodMoneda, string sNumCuenta)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;

        //Desencriptacion Datos
        //string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string codProducto = clsEncriptacion.DecryptStringAES(sCodProducto);
        string codMoneda = clsEncriptacion.DecryptStringAES(sCodMoneda);
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);

        //Proceso Grabar Cuenta
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarDestino = transferencias.grabarCtaDestinoTI("E", codSocio, codProducto, codMoneda, "", numCuenta, "", out sPVError, out sError);

            if (sError.Length == 0 && grabarDestino)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al eliminar cuenta de destino interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al eliminar cuenta de destino interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al eliminar cuenta de destino interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    //******************************************************************************
    //*****************************TRANSFERENCIAS SPI*******************************
    //******************************************************************************

    //*****METODO PARA LISTAR LOS TIPOS DE INSTITUCIONES FINANCIERAS****************
    public clsTransferenciaJSON ListaTiposInstitucionesFinancieras()
    {
        clsTransferenciaJSON tiposInstituciones = new clsTransferenciaJSON();
        List<clsTipoInstitucionFin> listaTiposInst = new List<clsTipoInstitucionFin>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError, sPVError, mensajeError;

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.CargarTipInsFinan(out sError, out sPVError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    //Agregar tipos de instituciones
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        listaTiposInst.Add(new clsTipoInstitucionFin()
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                        });
                    }


                    tiposInstituciones.sRespuesta = sRespuesta;
                    tiposInstituciones.listaTiposInstFin = listaTiposInst;
                    return tiposInstituciones;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al listar tipos de instituciones financieras.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    tiposInstituciones.sRespuesta = sRespuesta;
                    tiposInstituciones.listaTiposInstFin = null;
                    return tiposInstituciones;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al listar tipos de instituciones financieras.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                tiposInstituciones.sRespuesta = sRespuesta;
                tiposInstituciones.listaTiposInstFin = null;
                return tiposInstituciones;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al listar tipos de instituciones financieras.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            tiposInstituciones.sRespuesta = sRespuesta;
            tiposInstituciones.listaTiposInstFin = null;
            return tiposInstituciones;
        }
    }

    //******************METODO PARA LISTAR INSTITUCIONES FINANCIERAS****************
    public clsTransferenciaJSON ListaInstitucionesFin(string sCodInstitucion)
    {
        clsTransferenciaJSON InstitucionesFin = new clsTransferenciaJSON();
        List<clsInstitucionFin> listaInstituciones = new List<clsInstitucionFin>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError, sPVError, mensajeError;

        //Desencriptar sCodInstitucion
        string CodInstitucion = clsEncriptacion.DecryptStringAES(sCodInstitucion);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.CargarInstituciones(CodInstitucion, out sError, out sPVError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        listaInstituciones.Add(new clsInstitucionFin()
                        {
                            Nombre = ds.Tables[0].Rows[i]["NOMBRE_FINANCIERA"].ToString(),
                            CuentaCorriente = ds.Tables[0].Rows[i]["CTA_CORRIENTE"].ToString()
                        });
                    }

                    InstitucionesFin.sRespuesta = sRespuesta;
                    InstitucionesFin.listaInstitucionesFin = listaInstituciones;
                    return InstitucionesFin;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al listar instituciones financieras.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    InstitucionesFin.sRespuesta = sRespuesta;
                    InstitucionesFin.listaInstitucionesFin = null;
                    return InstitucionesFin;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al listar instituciones financieras.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                InstitucionesFin.sRespuesta = sRespuesta;
                InstitucionesFin.listaInstitucionesFin = null;
                return InstitucionesFin;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al listar instituciones financieras.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            InstitucionesFin.sRespuesta = sRespuesta;
            InstitucionesFin.listaInstitucionesFin = null;
            return InstitucionesFin;
        }
    }

    //******************METODO PARA LISTAR TIPOS DE CUENTAS SPI*********************
    public clsTransferenciaJSON ListaTiposCuentasSPI()
    {
        clsTransferenciaJSON TiposCuentasSPI = new clsTransferenciaJSON();
        List<clsTipoCuentaSPI> tiposCuentas = new List<clsTipoCuentaSPI>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError, sPVError, mensajeError;

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.CargarTipCuenta(out sError, out sPVError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        tiposCuentas.Add(new clsTipoCuentaSPI()
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                        });
                    }

                    TiposCuentasSPI.sRespuesta = sRespuesta;
                    TiposCuentasSPI.listaTiposCuentasSPI = tiposCuentas;
                    return TiposCuentasSPI;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener tipos de cuentas de destino externa.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    TiposCuentasSPI.sRespuesta = sRespuesta;
                    TiposCuentasSPI.listaTiposCuentasSPI = null;
                    return TiposCuentasSPI;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener tipos de cuentas de destino externa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                TiposCuentasSPI.sRespuesta = sRespuesta;
                TiposCuentasSPI.listaTiposCuentasSPI = null;
                return TiposCuentasSPI;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener tipos de cuentas de destino externa.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            TiposCuentasSPI.sRespuesta = sRespuesta;
            TiposCuentasSPI.listaTiposCuentasSPI = null;
            return TiposCuentasSPI;
        }
    }

    //********************METODO PARA LISTAR LAS CUENTAS DE DESTINO SPI*************
    public clsTransferenciaJSON ListarCuentasDestinoSPI(string sCodSocio, string sTipo)
    {
        clsTransferenciaJSON listaCtasDestino = new clsTransferenciaJSON();
        List<clsCuentaDestinoOtrasEntidadesFIn> cuentasDestino = new List<clsCuentaDestinoOtrasEntidadesFIn>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError, sPVError, mensajeError;

        //Desencriptar
        //string CodSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string CodSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string Tipo = clsEncriptacion.DecryptStringAES(sTipo);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.ListarCtasDestinoSPI("1", CodSocio, Tipo, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    //Listar cuentas destino
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasDestino.Add(new clsCuentaDestinoOtrasEntidadesFIn()
                        {
                            Tipo = ds.Tables[0].Rows[i]["TIPO"].ToString(),
                            AliasCuenta = ds.Tables[0].Rows[i]["ALIAS_CUENTA_DESTINO"].ToString(),
                            TipoInstitucion = ds.Tables[0].Rows[i]["TIPO_INSTFINAN_DESTINO"].ToString(),
                            NombreInstitucion = ds.Tables[0].Rows[i]["NOMBRE_INSTFINAN_DESTINO"].ToString(),
                            NombreBeneficiario = ds.Tables[0].Rows[i]["NOMBRE_BENEF_DESTINO"].ToString(),
                            TipoId = ds.Tables[0].Rows[i]["TIPOID_BENEF_DESTINO"].ToString(),
                            NumeroId = ds.Tables[0].Rows[i]["NUMEROID_BENEF_DESTINO"].ToString(),
                            TipoCuenta = ds.Tables[0].Rows[i]["TIPOCTA_BENEF_DESTINO"].ToString(),
                            DescripcionCuenta = ds.Tables[0].Rows[i]["DESC_TIP_CTA"].ToString(),
                            NumeroCuenta = ds.Tables[0].Rows[i]["NUMEROCTA_BENEF_DESTINO"].ToString(),
                            Email = ds.Tables[0].Rows[i]["E_MAIL"].ToString(),
                            NumCuentaBanco = ds.Tables[0].Rows[i]["CUENTA_CORRIENTE"].ToString(),
                            Id = ds.Tables[0].Rows[i]["ID"].ToString(),
                            CostoTransaccion = decimal.Parse(ds.Tables[0].Rows[i]["costo_transferencia"].ToString()),
                            Telefono = ds.Tables[0].Rows[i]["TELEFONO_DESTINO"].ToString(),
                        });
                    }

                    listaCtasDestino.sRespuesta = sRespuesta;
                    listaCtasDestino.listaCuentaDestinoOtrasEntiFin = cuentasDestino;
                    return listaCtasDestino;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener las cuentas de destino externas.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    listaCtasDestino.sRespuesta = sRespuesta;
                    listaCtasDestino.listaCuentaDestinoOtrasEntiFin = null;
                    return listaCtasDestino;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener las cuentas de destino externas.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                listaCtasDestino.sRespuesta = sRespuesta;
                listaCtasDestino.listaCuentaDestinoOtrasEntiFin = null;
                return listaCtasDestino;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener las cuentas de destino externas.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            listaCtasDestino.sRespuesta = sRespuesta;
            listaCtasDestino.listaCuentaDestinoOtrasEntiFin = null;
            return listaCtasDestino;
        }
    }

    //********************METODO PARA GRABAR LAS CUENTAS DE DESTINO SPI*************
    public clsRespuestasJSON GrabaCuentaDestinoSPI(string sCodSocio, string sTipo, string sAliasCuentaDest, string sTipoInstExt, string sNomInstExt,
                                             string sNomBeneficiario, string sTipoIdBenefi, string sIdBenefi, string sTipoCtaBenefi,
                                             string sNumCuentaBenefi, string sEmail, string sNumCuentaFin, string sTelefono)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError, sPVError, mensajeError;

        //Desencriptar informacion
        //string CodSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string CodSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string Tipo = clsEncriptacion.DecryptStringAES(sTipo);
        string AliasCuentaDest = clsEncriptacion.DecryptStringAES(sAliasCuentaDest);
        string TipoInstExt = clsEncriptacion.DecryptStringAES(sTipoInstExt);
        string NomInstExt = clsEncriptacion.DecryptStringAES(sNomInstExt);
        string NomBeneficiario = clsEncriptacion.DecryptStringAES(sNomBeneficiario);
        string TipoIdBenefi = clsEncriptacion.DecryptStringAES(sTipoIdBenefi);
        string IdBenefi = clsEncriptacion.DecryptStringAES(sIdBenefi);
        string TipoCtaBenefi = clsEncriptacion.DecryptStringAES(sTipoCtaBenefi);
        string NumCuentaBenefi = clsEncriptacion.DecryptStringAES(sNumCuentaBenefi);
        string Email = clsEncriptacion.DecryptStringAES(sEmail);
        string NumCuentaFin = clsEncriptacion.DecryptStringAES(sNumCuentaFin);
        string telefono = "0000000000";
        if (sTelefono != null) telefono = clsEncriptacion.DecryptStringAES(sTelefono);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.GrabarCtasDestinoSPI("N", CodSocio, Tipo, AliasCuentaDest, TipoInstExt, NomInstExt, NomBeneficiario,
                                                TipoIdBenefi, IdBenefi, TipoCtaBenefi, NumCuentaBenefi, Email, NumCuentaFin, "0", telefono,
                                                out sPVError, out sError);

            if (sError.Trim().Length == 0 && r)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "OK";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al guardar la cuenta de destino externa.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = CodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al guardar la cuenta de destino externa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = CodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al guardar la cuenta de destino externa.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = CodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }

    }

    //********************METODO PARA EDITAR CUENTA DE DESTINO SPI*******************
    public clsRespuestasJSON EditarCuentaDestinoSPI(string sCodSocio, string sTipo, string sAliasCuentaDest, string sTipoInstExt, string sNomInstExt,
                                             string sNomBeneficiario, string sTipoIdBenefi, string sIdBenefi, string sTipoCtaBenefi,
                                             string sNumCuentaBenefi, string sEmail, string sNumCuentaFin, string sNumId, string sTelefono)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError, sPVError, mensajeError;

        //Desencriptar informacion
        //string CodSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string CodSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string Tipo = clsEncriptacion.DecryptStringAES(sTipo);
        string AliasCuentaDest = clsEncriptacion.DecryptStringAES(sAliasCuentaDest);
        string TipoInstExt = clsEncriptacion.DecryptStringAES(sTipoInstExt);
        string NomInstExt = clsEncriptacion.DecryptStringAES(sNomInstExt);
        string NomBeneficiario = clsEncriptacion.DecryptStringAES(sNomBeneficiario);
        string TipoIdBenefi = clsEncriptacion.DecryptStringAES(sTipoIdBenefi);
        string IdBenefi = clsEncriptacion.DecryptStringAES(sIdBenefi);
        string TipoCtaBenefi = clsEncriptacion.DecryptStringAES(sTipoCtaBenefi);
        string NumCuentaBenefi = clsEncriptacion.DecryptStringAES(sNumCuentaBenefi);
        string Email = clsEncriptacion.DecryptStringAES(sEmail);
        string NumCuentaFin = clsEncriptacion.DecryptStringAES(sNumCuentaFin);
        string NumId = clsEncriptacion.DecryptStringAES(sNumId);
        string telefono = "0000000000";
        if (sTelefono != null) telefono = clsEncriptacion.DecryptStringAES(sTelefono);


        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.GrabarCtasDestinoSPI("M", CodSocio, Tipo, AliasCuentaDest, TipoInstExt, NomInstExt, NomBeneficiario,
                                                TipoIdBenefi, IdBenefi, TipoCtaBenefi, NumCuentaBenefi, Email, NumCuentaFin, NumId, telefono,
                                                out sPVError, out sError);

            if (sError.Trim().Length == 0 && r)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "OK";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al modificar la cuenta de destino externa.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = CodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al modificar la cuenta de destino externa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = CodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al modificar la cuenta de destino externa.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = CodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }

    }

    //********************METODO PARA ELIMINAR CUENTA DE DESTINO SPI*****************
    public clsRespuestasJSON EliminarCuentaDestinoSPI(string sCodSocio, string sNumId)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sError, sPVError, mensajeError;

        //Desencriptar informacion
        //string CodSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string CodSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string NumId = clsEncriptacion.DecryptStringAES(sNumId);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.GrabarCtasDestinoSPI("E", CodSocio, "", "", "", "", "",
                                                "", "", "", "", "", "", NumId, "", out sPVError, out sError);

            if (sError.Trim().Length == 0 && r)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "OK";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al eliminar la cuenta de destino externa.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = CodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al eliminar la cuenta de destino externa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = CodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al eliminar la cuenta de destino externa.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = CodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }

    }

    //******************METODO PARA GUARDAR TRANSFERENCIAS SPI**********************
    public clsRespuestaGrabaTransSPI GrabaTransferenciaSPI(string sNumCuentaOrigen, string sNumeroCedulaOrigen, string sValorTransferencia,
                                                           string sObservaciones, string sCuentaInsFinanciera, string sNombreDestinatario,
                                                           string sNumCuentaBanco, string sCodigoTipoCuenta, string sNumeroCedulaDestino,
                                                           string sCodigoSocio, string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                           string sTransReferencia, string sCliIdentificacion, string sTranSubTipo)
    {
        clsRespuestaGrabaTransSPI GrabaTranSPI = new clsRespuestaGrabaTransSPI();
        string sError, sPVError;

        string NumTrans, TransFecha, FechaVal, mensajeError, sNombreReceptora;
        TransFecha = DateTime.Now.ToString("dd/MM/yyyy");

        //Desencripta
        string NumCuentaOrigen = clsEncriptacion.DecryptStringAES(sNumCuentaOrigen);
        //string NumeroCedulaOrigen = clsEncriptacion.DecryptStringAES(sNumeroCedulaOrigen);
        string NumeroCedulaOrigen = recursosJWT.ObtenerDatosJWT().Id;
        string ValorTransferencia = clsEncriptacion.DecryptStringAES(sValorTransferencia);
        string Observaciones = clsEncriptacion.DecryptStringAES(sObservaciones);
        string CuentaInsFinanciera = clsEncriptacion.DecryptStringAES(sCuentaInsFinanciera);
        string NombreDestinatario = clsEncriptacion.DecryptStringAES(sNombreDestinatario);
        string NumCuentaBanco = clsEncriptacion.DecryptStringAES(sNumCuentaBanco);
        string CodigoTipoCuenta = clsEncriptacion.DecryptStringAES(sCodigoTipoCuenta);
        string NumeroCedulaDestino = clsEncriptacion.DecryptStringAES(sNumeroCedulaDestino);
        //string CodigoSocio = clsEncriptacion.DecryptStringAES(sCodigoSocio);
        string CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string TranPlataforma = clsEncriptacion.DecryptStringAES(sTranPlataforma);
        string TranFecha = clsEncriptacion.DecryptStringAES(sTranFecha);
        string TranDispositivo = clsEncriptacion.DecryptStringAES(sTranDispositivo);
        string TransReferencia = clsEncriptacion.DecryptStringAES(sTransReferencia);
        string TranSubTipo = clsEncriptacion.DecryptStringAES(sTranSubTipo);

        //ValorTransferencia = Utilities.ConvertirDecimalComa(ValorTransferencia);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            bool vD = trans.ValidaRUC_ID(NumeroCedulaDestino, out sPVError, out sError);

            if (sError.Trim().Length == 0 && vD)
            {
                if (sPVError.Trim().Length == 0)
                {
                    bool vO = trans.ValidaRUC_ID(NumeroCedulaOrigen, out sPVError, out sError);
                    if (sError.Trim().Length == 0 && vO)
                    {
                        if (sPVError.Trim().Length == 0)
                        {
                            DataSet ds = trans.Movimientos(NumCuentaOrigen, "1", "1", "4", "4", out sPVError, out sError);
                            if (sError.Trim().Length == 0)
                            {
                                if (sPVError.Trim().Length == 0)
                                {
                                    //Conexion();
                                    clsTransferencias trans1 = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                    DataSet dt = trans1.ValidaCupoSPI(CodigoSocio, "1", NumCuentaOrigen, "1", ValorTransferencia, out sPVError, out sError);

                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length == 0)
                                        {
                                            //*************OBTENEMOS EL CODIGO DE AL SUCURSAL DEL SOCIO****
                                            string sCodigoSucursal, sCodigoError, sMensajeError, sTipoError;
                                            sSucursalSocio(NumeroCedulaOrigen, out sCodigoSucursal, out sCodigoError, out sMensajeError, out sTipoError);
                                            if (sMensajeError.Length != 0)
                                            {
                                                sRespuesta.CodigoError = sCodigoError;
                                                sRespuesta.DescripcionError = sMensajeError;
                                                sRespuesta.TipoError = sTipoError;

                                                GrabaTranSPI.CodigoError = sCodigoError;
                                                GrabaTranSPI.TipoError = sTipoError;
                                                GrabaTranSPI.DescripcionError = sMensajeError;

                                                return GrabaTranSPI;
                                            }

                                            Conexion();
                                            clsTransferencias trans2 = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                            bool gSPI = trans2.GuardarSPI("1", "1", "1", "1", "1", "4", NumCuentaOrigen, NumeroCedulaOrigen, "4",
                                                                                          NumCuentaOrigen, ValorTransferencia, "0", Observaciones, sCodigoSucursal,
                                                                                          "1", "TERMINAL", "3", out NumTrans, out sPVError, TransFecha,
                                                                                          CuentaInsFinanciera, NombreDestinatario, NumCuentaBanco,
                                                                                          CodigoTipoCuenta, sCodigoSucursal, "1", out FechaVal, NumeroCedulaDestino,
                                                                                          "02", "01", "1", NumCuentaOrigen, CuentaInsFinanciera, TranPlataforma, TranFecha, TranDispositivo, TransReferencia,
                                                                                          TranSubTipo, "", "", "", "", "0", "", "", CodigoSocio, "E", "TransferenciaSPI", out sError);
                                            if (sError.Trim().Length == 0 && gSPI)
                                            {
                                                if (sPVError.Trim().Length == 0)
                                                {
                                                    var recursos = new PagoDirecto();
                                                    var subject = "Transferencia SPI";

                                                    string idDispositivoR = recursos.extraerIdDispositivoSPI(TranDispositivo);


                                                    recursos.sEntidadReceptoraSPI(NumCuentaBanco, out sNombreReceptora, out sError);
                                                    if (sError.Equals("1"))
                                                        sNombreReceptora = ".";
                                                    else
                                                        sNombreReceptora = " a " + sNombreReceptora + ".";

                                                    recursos.sendMailPagoDirecto(CodigoSocio, ValorTransferencia, subject, idDispositivoR, sNombreReceptora);
                                                    GrabaTranSPI.estadoTransaccion = true;
                                                    GrabaTranSPI.tranNumeroMovimiento = NumTrans;
                                                    GrabaTranSPI.tranMensaje = "La transferencia se ha realizado con exito.";
                                                    GrabaTranSPI.CodigoError = "0";
                                                    GrabaTranSPI.TipoError = "SIN ERRORES";
                                                    GrabaTranSPI.DescripcionError = "";

                                                    return GrabaTranSPI;
                                                }
                                                else
                                                {
                                                    mensajeError = "sPVError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                                                    LogError.LogFile(new ErrorParams
                                                    {
                                                        CodigoSocio = CodigoSocio,
                                                        Forma = "WS_GENERAL",
                                                        Mensaje = mensajeError,
                                                        IdDispositivo = "APP",
                                                        Plataforma = "APP",
                                                        Error = sPVError + " (GUARDAR TRANSFERENCIA SPI)"
                                                    });

                                                    GrabaTranSPI.estadoTransaccion = false;
                                                    GrabaTranSPI.tranNumeroMovimiento = "0";
                                                    GrabaTranSPI.tranMensaje = "";
                                                    GrabaTranSPI.CodigoError = "2";
                                                    GrabaTranSPI.TipoError = "ERROR DE INFORMACION";
                                                    GrabaTranSPI.DescripcionError = sPVError;

                                                    return GrabaTranSPI;
                                                }
                                            }
                                            else
                                            {

                                                mensajeError = "sError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                                                LogError.LogFile(new ErrorParams
                                                {
                                                    CodigoSocio = CodigoSocio,
                                                    Forma = "WS_GENERAL",
                                                    Mensaje = mensajeError,
                                                    IdDispositivo = "APP",
                                                    Plataforma = "APP",
                                                    Error = sError + " (GUARDAR TRANSFERENCIA SPI)"
                                                });

                                                GrabaTranSPI.estadoTransaccion = false;
                                                GrabaTranSPI.tranNumeroMovimiento = "0";
                                                GrabaTranSPI.tranMensaje = "";
                                                GrabaTranSPI.CodigoError = "1";
                                                GrabaTranSPI.TipoError = "ERROR DE BASE DE DATOS";
                                                GrabaTranSPI.DescripcionError = mensajeError;

                                                return GrabaTranSPI;
                                            }
                                        }
                                        else
                                        {
                                            mensajeError = "sPVError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                                            LogError.LogFile(new ErrorParams
                                            {
                                                CodigoSocio = CodigoSocio,
                                                Forma = "WS_GENERAL",
                                                Mensaje = mensajeError,
                                                IdDispositivo = "APP",
                                                Plataforma = "APP",
                                                Error = sPVError + " (VALIDA CUPOS)"
                                            });

                                            GrabaTranSPI.estadoTransaccion = false;
                                            GrabaTranSPI.tranNumeroMovimiento = "0";
                                            GrabaTranSPI.tranMensaje = "";
                                            GrabaTranSPI.CodigoError = "2";
                                            GrabaTranSPI.TipoError = "ERROR DE INFORMACION";
                                            GrabaTranSPI.DescripcionError = sPVError;

                                            return GrabaTranSPI;
                                        }
                                    }
                                    else
                                    {
                                        mensajeError = "sError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                                        LogError.LogFile(new ErrorParams
                                        {
                                            CodigoSocio = CodigoSocio,
                                            Forma = "WS_GENERAL",
                                            Mensaje = mensajeError,
                                            IdDispositivo = "APP",
                                            Plataforma = "APP",
                                            Error = sError + " (VALIDA CUPOS)"
                                        });

                                        GrabaTranSPI.estadoTransaccion = false;
                                        GrabaTranSPI.tranNumeroMovimiento = "0";
                                        GrabaTranSPI.tranMensaje = "";
                                        GrabaTranSPI.CodigoError = "1";
                                        GrabaTranSPI.TipoError = "ERROR DE BASE DE DATOS";
                                        GrabaTranSPI.DescripcionError = mensajeError;

                                        return GrabaTranSPI;
                                    }
                                }
                                else
                                {
                                    mensajeError = "sPVError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = CodigoSocio,
                                        Forma = "WS_GENERAL",
                                        Mensaje = mensajeError,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = sPVError + " (VALIDA MOVIMIENTOS)"
                                    });

                                    GrabaTranSPI.estadoTransaccion = false;
                                    GrabaTranSPI.tranNumeroMovimiento = "0";
                                    GrabaTranSPI.tranMensaje = "";
                                    GrabaTranSPI.CodigoError = "2";
                                    GrabaTranSPI.TipoError = "ERROR DE INFORMACION";
                                    GrabaTranSPI.DescripcionError = sPVError;

                                    return GrabaTranSPI;
                                }
                            }
                            else
                            {
                                mensajeError = "sError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = CodigoSocio,
                                    Forma = "WS_GENERAL",
                                    Mensaje = mensajeError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sError + " (VALIDA MOVIMIENTOS)"
                                });

                                GrabaTranSPI.estadoTransaccion = false;
                                GrabaTranSPI.tranNumeroMovimiento = "0";
                                GrabaTranSPI.tranMensaje = "";
                                GrabaTranSPI.CodigoError = "1";
                                GrabaTranSPI.TipoError = "ERROR DE BASE DE DATOS";
                                GrabaTranSPI.DescripcionError = mensajeError;

                                return GrabaTranSPI;
                            }
                        }
                        else
                        {
                            mensajeError = "sPVError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = CodigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sPVError + " (VALIDA CEDULA DESTINO)"
                            });

                            GrabaTranSPI.estadoTransaccion = false;
                            GrabaTranSPI.tranNumeroMovimiento = "0";
                            GrabaTranSPI.tranMensaje = "";
                            GrabaTranSPI.CodigoError = "2";
                            GrabaTranSPI.TipoError = "ERROR DE INFORMACION";
                            GrabaTranSPI.DescripcionError = sPVError;

                            return GrabaTranSPI;
                        }
                    }
                    else
                    {
                        mensajeError = "sError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = CodigoSocio,
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError + " (VALIDA CEDULA DESTINO)"
                        });

                        GrabaTranSPI.estadoTransaccion = false;
                        GrabaTranSPI.tranNumeroMovimiento = "0";
                        GrabaTranSPI.tranMensaje = "";
                        GrabaTranSPI.CodigoError = "1";
                        GrabaTranSPI.TipoError = "ERROR DE BASE DE DATOS";
                        GrabaTranSPI.DescripcionError = mensajeError;

                        return GrabaTranSPI;
                    }
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = CodigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError + " (VALIDA CEDULA ORIGEN)"
                    });

                    GrabaTranSPI.estadoTransaccion = false;
                    GrabaTranSPI.tranNumeroMovimiento = "0";
                    GrabaTranSPI.tranMensaje = "";
                    GrabaTranSPI.CodigoError = "2";
                    GrabaTranSPI.TipoError = "ERROR DE INFORMACION";
                    GrabaTranSPI.DescripcionError = sPVError;

                    return GrabaTranSPI;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al intentar realizar transaccion SPI.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = CodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError + " (VALIDA CEDULA ORIGEN)"
                });

                GrabaTranSPI.estadoTransaccion = false;
                GrabaTranSPI.tranNumeroMovimiento = "0";
                GrabaTranSPI.tranMensaje = "";
                GrabaTranSPI.CodigoError = "1";
                GrabaTranSPI.TipoError = "ERROR DE BASE DE DATOS";
                GrabaTranSPI.DescripcionError = mensajeError;

                return GrabaTranSPI;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al intentar realizar transaccion SPI.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = CodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            GrabaTranSPI.DescripcionError = mensajeError;
            GrabaTranSPI.estadoTransaccion = false;
            GrabaTranSPI.tranNumeroMovimiento = "0";
            GrabaTranSPI.tranMensaje = "";

            return GrabaTranSPI;
        }
    }

    /*
     * FUNCIONES PARA RETIROS
     */

    //**************METODO PARA LISTAR CUENTAS ORIGEN PARA EL DESEMBOLSO ****************
    public clsTransferenciaJSON CuentasOrigenDesembolso(string sCodSocio, string sTipo)
    {
        clsTransferenciaJSON retiros = new clsTransferenciaJSON();
        List<clsCuentaOrigen> cuentasOrigen;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", sPVError = "", mensajeError;

        //Desencripta codSocio
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        //Obtener cuentas de origen
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.CargarNumCuentaRetiroV2(codSocio, sTipo, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    retiros.sRespuesta = sRespuesta;

                    //Cuentas Origen
                    cuentasOrigen = new List<clsCuentaOrigen>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasOrigen.Add(new clsCuentaOrigen()
                        {
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            SaldoDisponible = ds.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString(),
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoMoneda = ds.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                            CodigoEmpresa = ds.Tables[0].Rows[i]["CODIGO_EMPRESA"].ToString(),
                            Moneda = ds.Tables[0].Rows[i]["MONEDA"].ToString(),
                            CodigoConcepto = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString(),
                            CodigoTransaccion = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString()

                        });
                    }

                    retiros.listaCuentasOrigen = cuentasOrigen;
                    return retiros;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al cargar cuentas de origen.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    retiros.sRespuesta = sRespuesta;
                    return retiros;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al cargar cuentas de origen.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                retiros.sRespuesta = sRespuesta;
                return retiros;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al cargar cuentas de origen.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            retiros.sRespuesta = sRespuesta;
            return retiros;
        }

    }

    //**************METODO PARA LISTAR CUENTAS ORIGEN PARA EL RETIRO****************
    public clsTransferenciaJSON CuentasOrigenRetiro(string sCodSocio, string sTipo)
    {
        clsTransferenciaJSON retiros = new clsTransferenciaJSON();
        List<clsCuentaOrigen> cuentasOrigen;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", sPVError = "", mensajeError;


        //Desencripta codSocio
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        //Obtener cuentas de origen
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.CargarNumCuentaRetiro(codSocio, sTipo, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    retiros.sRespuesta = sRespuesta;

                    //Cuentas Origen
                    cuentasOrigen = new List<clsCuentaOrigen>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasOrigen.Add(new clsCuentaOrigen()
                        {
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            SaldoDisponible = ds.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString(),
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoMoneda = ds.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                            CodigoEmpresa = ds.Tables[0].Rows[i]["CODIGO_EMPRESA"].ToString(),
                            Moneda = ds.Tables[0].Rows[i]["MONEDA"].ToString(),
                            CodigoConcepto = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString(),
                            CodigoTransaccion = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString()

                        });
                    }

                    retiros.listaCuentasOrigen = cuentasOrigen;
                    return retiros;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al cargar cuentas de origen.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    retiros.sRespuesta = sRespuesta;
                    return retiros;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al cargar cuentas de origen.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                retiros.sRespuesta = sRespuesta;
                return retiros;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al cargar cuentas de origen.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            retiros.sRespuesta = sRespuesta;
            return retiros;
        }

    }

    //**************METODO PARA GENERAR LA ORDEN DE RETIRO*************************
    public clsRespuestasJSON RealizarOrdenRetiroV2(string sNumCuenta, string sCodActFinan, string sCodTransa, string sCodConcepto, string sTotalTransa,
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, string sLugarTransa)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        var nombre = sNomBenefi;
        var nombres = nombre.Split(' ');  // Now you have an array of strings

        try
        {
            if (nombres.Length < 4)
            {
                nombre = sNomBenefi;
            }
            else if (nombres.Length < 5)
            {
                nombre = nombres[nombres.Length - 2] + " " + nombres[nombres.Length - 1];
            }
            else if (nombres.Length < 6)
            {
                nombre = nombres[nombres.Length - 3] + " " + nombres[nombres.Length - 1];
            }
            else
            {
                nombre = nombres[nombres.Length - 4] + " " + nombres[nombres.Length - 1];
            }
        }
        catch
        {

        }

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        string sCodProd = "1"; // Siempre el codigo de producto es 1 Ahorros a la vista
        var ctaValida = recursosSocios.ValidarCuentaSocio(clsEncriptacion.DecryptStringAES(sNumCuenta), sCodProd, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVError);
        if (!ctaValida)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = sPVError;

            return sRespuesta;
        }

        if (!string.IsNullOrEmpty(sTotalTransa) && decimal.Parse(sTotalTransa) < 0)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = "El valor de la transaccion es invalido.";

            return sRespuesta;
        }

        sRespuesta = sRecursosSmart.RealizarOrdenRetiro(sNumCuenta, recursosJWT.ObtenerDatosJWT().CodigoSocio, sCodProd, sCodActFinan,
            sCodTransa, sCodConcepto, sTotalTransa, sMoviObservacion, nombre, sCedulaBenefi, sEstado, sDispositivo, sLatitud,
            sLongitud, sPlataforma, sIdDispositivo, sCelular, sEmail, sLugarTransa);

        return sRespuesta;
    }

    public clsRespuestasJSON RealizarOrdenRetiroV3(string sNumCuenta, string sCodActFinan, string sCodTransa, string sCodConcepto, string sTotalTransa,
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, string sLugarTransa)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        var nombre = sNomBenefi;
        var nombres = nombre.Split(' ');  // Now you have an array of strings

        try
        {
            if (nombres.Length < 4)
            {
                nombre = sNomBenefi;
            }
            else if (nombres.Length < 5)
            {
                nombre = nombres[nombres.Length - 2] + " " + nombres[nombres.Length - 1];
            }
            else if (nombres.Length < 6)
            {
                nombre = nombres[nombres.Length - 3] + " " + nombres[nombres.Length - 1];
            }
            else
            {
                nombre = nombres[nombres.Length - 4] + " " + nombres[nombres.Length - 1];
            }
        }
        catch
        {

        }

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        string sCodProd = "1"; // Siempre el codigo de producto es 1 Ahorros a la vista
        var ctaValida = recursosSocios.ValidarCuentaSocio(clsEncriptacion.DecryptStringAES(sNumCuenta), sCodProd, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVError);
        if (!ctaValida)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = sPVError;

            return sRespuesta;
        }

        if (!string.IsNullOrEmpty(sTotalTransa) && decimal.Parse(sTotalTransa) < 0)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = "El valor de la transaccion es invalido.";

            return sRespuesta;
        }

        sRespuesta = sRecursosSmart.RealizarOrdenRetiroV3(sNumCuenta, recursosJWT.ObtenerDatosJWT().CodigoSocio, sCodProd, sCodActFinan,
            sTotalTransa, sMoviObservacion, nombre, sCedulaBenefi, sEstado, sDispositivo, sLatitud,
            sLongitud, sPlataforma, sIdDispositivo, sCelular, sEmail, sLugarTransa);

        return sRespuesta;
    }

    //**********************METODO PARA LISTAR PERSONAS AUTORIZADAS
    public clsTransferenciaJSON ListaPersonasAutorizadas(string sCodSocio)
    {
        clsTransferenciaJSON transAuto = new clsTransferenciaJSON();
        List<clsPersonaAutorizada> personasAutorizadas = new List<clsPersonaAutorizada>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;

        //Desencriptar datos
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.ListarTransaccionesAuto(codSocio, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        personasAutorizadas.Add(new clsPersonaAutorizada()
                        {
                            Nombre = ds.Tables[0].Rows[i]["NOMBRE_BENEFICIARIO"].ToString(),
                            Cedula = ds.Tables[0].Rows[i]["CEDULA_BENEFICIARIO"].ToString(),
                            TotalAutorizaciones = ds.Tables[0].Rows[i]["TOTAL"].ToString(),
                        });
                    }

                    transAuto.sRespuesta = sRespuesta;
                    transAuto.listaPersonasAutorizadas = personasAutorizadas;
                    return transAuto;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener personas autorizadas.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    transAuto.sRespuesta = sRespuesta;
                    transAuto.listaTransAutorizadas = null;
                    return transAuto;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener personas autorizadas.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                transAuto.sRespuesta = sRespuesta;
                transAuto.listaTransAutorizadas = null;
                return transAuto;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener personas autorizadas.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transAuto.sRespuesta = sRespuesta;
            transAuto.listaTransAutorizadas = null;
            return transAuto;
        }
    }

    //**********************METODO PARA LISTAR TRANSACCIONES AUTORIZADAS
    public clsTransferenciaJSON ListaTransaAutorizadas(string sCodSocio, string sCedulaBenefi)
    {
        clsTransferenciaJSON transAuto = new clsTransferenciaJSON();
        List<clsTransferenciaAutorizada> transAutorizadas = new List<clsTransferenciaAutorizada>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;

        //Desencriptar datos
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string cedulaBenfi = clsEncriptacion.DecryptStringAES(sCedulaBenefi);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.ListarDetalleTransasAuto(codSocio, cedulaBenfi, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        transAutorizadas.Add(new clsTransferenciaAutorizada()
                        {
                            NumeroAutorizacion = ds.Tables[0].Rows[i]["NUMERO_AUTORIZA_DESENCRIP"].ToString(),
                            Fecha = ds.Tables[0].Rows[i]["FECHA_SISTEMA"].ToString(),
                            FechaHasta = ds.Tables[0].Rows[i]["FHASTA"].ToString(),
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Producto = ds.Tables[0].Rows[i]["PRODUCTO"].ToString(),
                            NombreBenefi = ds.Tables[0].Rows[i]["NOMBRE_BENEFICIARIO"].ToString(),
                            CedulaBenefi = ds.Tables[0].Rows[i]["CEDULA_BENEFICIARIO"].ToString(),
                            Total = ds.Tables[0].Rows[i]["TOTAL_TRANSA"].ToString(),
                            Observaciones = ds.Tables[0].Rows[i]["MOVI_OBSERVAC"].ToString()
                        });
                    }

                    transAuto.sRespuesta = sRespuesta;
                    transAuto.listaTransAutorizadas = transAutorizadas;
                    return transAuto;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener transacciones autorizadas.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    transAuto.sRespuesta = sRespuesta;
                    transAuto.listaTransAutorizadas = null;
                    return transAuto;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener transacciones autorizadas.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                transAuto.sRespuesta = sRespuesta;
                transAuto.listaTransAutorizadas = null;
                return transAuto;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener transacciones autorizadas.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transAuto.sRespuesta = sRespuesta;
            transAuto.listaTransAutorizadas = null;
            return transAuto;
        }
    }

    //***********************METODO PARA LISTAR PERSONAS DE TRANSACCIONES EFECTIVIZADAS
    public clsTransferenciaJSON ListaPersonasTransEfectivizadas(string sCodSocio, string sFecIni, string sFecFin)
    {
        clsTransferenciaJSON transEfec = new clsTransferenciaJSON();
        List<clsPersonaAutorizada> personasEfec = new List<clsPersonaAutorizada>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;

        //Desencriptar datos
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.ListarTransPersonasEfect(codSocio, sFecIni, sFecFin, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        personasEfec.Add(new clsPersonaAutorizada()
                        {
                            Nombre = ds.Tables[0].Rows[i]["NOMBRE_BENEFICIARIO"].ToString(),
                            Cedula = ds.Tables[0].Rows[i]["CEDULA_BENEFICIARIO"].ToString(),
                            TotalAutorizaciones = ds.Tables[0].Rows[i]["TOTAL"].ToString(),
                        });
                    }

                    transEfec.sRespuesta = sRespuesta;
                    transEfec.listaPersonasAutorizadas = personasEfec;
                    return transEfec;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener personas de transacciones efectivizadas.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    transEfec.sRespuesta = sRespuesta;
                    transEfec.listaTransAutorizadas = null;
                    return transEfec;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener personas de transacciones efectivizadas.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                transEfec.sRespuesta = sRespuesta;
                transEfec.listaTransAutorizadas = null;
                return transEfec;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener personas de transacciones efectivizadas.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transEfec.sRespuesta = sRespuesta;
            transEfec.listaTransAutorizadas = null;
            return transEfec;
        }
    }

    //**********************METODO PARA LISTAR TRANSACCIONES EFECTIVIZADAS
    public clsTransferenciaJSON ListaTransEfectivizadas(string sCodSocio, string sCedulaBenefi, string sFecIni, string sFecFin)
    {
        clsTransferenciaJSON transEfec = new clsTransferenciaJSON();
        List<clsTransferenciaAutorizada> transEfectivizadas = new List<clsTransferenciaAutorizada>();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sPVError, sError, mensajeError;

        //Desencriptar datos
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string cedula = clsEncriptacion.DecryptStringAES(sCedulaBenefi);

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.ListarTransEfect(codSocio, sFecIni, sFecFin, cedula, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        transEfectivizadas.Add(new clsTransferenciaAutorizada()
                        {
                            NumeroAutorizacion = ds.Tables[0].Rows[i]["NUMERO_AUTORIZA_DESENCRIP"].ToString(),
                            Fecha = ds.Tables[0].Rows[i]["FECHA_SISTEMA"].ToString(),
                            FechaHasta = ds.Tables[0].Rows[i]["FECHA_CAMBIO_ESTADO"].ToString(),
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Producto = ds.Tables[0].Rows[i]["PRODUCTO"].ToString(),
                            NombreBenefi = ds.Tables[0].Rows[i]["NOMBRE_BENEFICIARIO"].ToString(),
                            CedulaBenefi = ds.Tables[0].Rows[i]["CEDULA_BENEFICIARIO"].ToString(),
                            Total = ds.Tables[0].Rows[i]["TOTAL_TRANSA"].ToString(),
                            Observaciones = ds.Tables[0].Rows[i]["MOVI_OBSERVAC"].ToString()
                        });
                    }

                    transEfec.sRespuesta = sRespuesta;
                    transEfec.listaTransAutorizadas = transEfectivizadas;
                    return transEfec;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener transacciones efectivizadas.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    transEfec.sRespuesta = sRespuesta;
                    transEfec.listaTransAutorizadas = null;
                    return transEfec;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener transacciones efectivizadas.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                transEfec.sRespuesta = sRespuesta;
                transEfec.listaTransAutorizadas = null;
                return transEfec;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener transacciones efectivizadas.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transEfec.sRespuesta = sRespuesta;
            transEfec.listaTransAutorizadas = null;
            return transEfec;
        }
    }

    //***********************METODO PARA ELIMINAR TRANSACCION AUTORIZADA
    public clsRespuestasJSON EliminarTransaAuto(string sNumAuto)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.EliminarTransaccionAuto(sNumAuto, out sPVError, out sError);
            if (sError.Trim().Length == 0 && r)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al eliminar transaccion autorizada #" + sNumAuto + ".";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al eliminar transaccion autorizada #" + sNumAuto + ".";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al eliminar transaccion autorizada #" + sNumAuto + ".";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }

    /*
     * METODOS REGISTRO CIVIL
     */
    public clsRegistroCivilJSON VerificaCedula(string sCedula)
    {
        clsRegistroCivilJSON sRespuestaReg = new clsRegistroCivilJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();
        string sExiste, sMensaje, sPVError, sError, mensajeError;

        try
        {
            Conexion();
            clsRegistroCivilProcedimientos RegCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsConsulta = RegCivil.ConsultaDatos(sCedula, out sExiste, out sMensaje, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    if (sExiste == "S")
                    {
                        Conexion();
                        clsRegistroCivilProcedimientos RegCivil1 = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet ds = RegCivil1.CargarDatosRegistroCivil(sCedula, out sPVError, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                sRespuestaReg.Nombre = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                sRespuestaReg.Celular = ds.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString().Equals("") ? ds.Tables[0].Rows[0]["numero_celular"].ToString() : ds.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString();
                                sRespuestaReg.Email = ds.Tables[0].Rows[0]["correo_electronico"].ToString().Equals("") ? ds.Tables[0].Rows[0]["EMAIL_SOCIO"].ToString() : ds.Tables[0].Rows[0]["correo_electronico"].ToString();
                                sRespuesta.CodigoError = "0";
                                sRespuesta.TipoError = "";
                                sRespuesta.DescripcionError = "";

                                /*if(sRespuestaReg.Celular.Length == 0 || sRespuestaReg.Email.Length == 0)
                                {
                                    sRespuestaReg.Nombre = "sin registro de nombre";
                                }

                                if (sRespuestaReg.Celular.Length == 0)
                                {
                                    sRespuestaReg.Celular = "Ej: 0000000000";
                                }

                                if (sRespuestaReg.Email.Length == 0)
                                {
                                    sRespuestaReg.Email = "ejemplo@ejemplo.com";
                                }*/

                                sRespuestaReg.sRespuesta = sRespuesta;
                                return sRespuestaReg;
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

                                sRespuesta.CodigoError = "2";
                                sRespuesta.TipoError = "ERROR DE INFORMACION";
                                sRespuesta.DescripcionError = sPVError;

                                sRespuestaReg.sRespuesta = sRespuesta;

                                return sRespuestaReg;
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

                            sRespuesta.CodigoError = "1";
                            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                            sRespuesta.DescripcionError = mensajeError;

                            sRespuestaReg.sRespuesta = sRespuesta;

                            return sRespuestaReg;
                        }
                    }
                    else
                    {

                        string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                               sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                               sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

                        byte[] sFirma, sFotografia;

                        Conexion();
                        clsRegistroCivilProcedimientos RegCivil2 = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet ds = RegCivil2.DatosAccesoWebservices(out sPVError, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {

                                /*if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                                   ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                                {
                                    lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                                    return;
                                }*/

                                ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                            ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), sCedula,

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
                                        Conexion();
                                        DataSet ds1 = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarDatosRegistroCivil(sCedula, out sPVError, out sError);
                                        if (sError.Length == 0)
                                        {
                                            if (sPVError.Length == 0)
                                            {
                                                if (ds1.Tables[0].Rows.Count > 0)
                                                {
                                                    sRespuestaReg.Nombre = ds1.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds1.Tables[0].Rows[0]["APELLIDO_MAT"].ToString() + " " + ds1.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds1.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                                    sRespuestaReg.Celular = ds1.Tables[0].Rows[0]["numero_celular"].ToString().Equals("") ? ds1.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString() : ds1.Tables[0].Rows[0]["numero_celular"].ToString();
                                                    sRespuestaReg.Email = ds1.Tables[0].Rows[0]["correo_electronico"].ToString().Equals("") ? ds1.Tables[0].Rows[0]["EMAIL_SOCIO"].ToString() : ds1.Tables[0].Rows[0]["correo_electronico"].ToString();
                                                    sRespuesta.CodigoError = "0";
                                                    sRespuesta.TipoError = "";
                                                    sRespuesta.DescripcionError = "";

                                                    if (sRespuestaReg.Celular.Length == 0)
                                                    {
                                                        sRespuestaReg.Celular = "Ej: 0000000000";
                                                    }

                                                    if (sRespuestaReg.Email.Length == 0)
                                                    {
                                                        sRespuestaReg.Email = "ejemplo@ejemplo.com";
                                                    }

                                                    sRespuestaReg.sRespuesta = sRespuesta;
                                                    return sRespuestaReg;
                                                }
                                                sRespuestaReg.Nombre = sNombre;
                                                sRespuestaReg.Celular = "Ej: 0000000000";
                                                sRespuestaReg.Email = "ejemplo@ejemplo.com";
                                                sRespuesta.CodigoError = "0";
                                                sRespuesta.TipoError = "";
                                                sRespuesta.DescripcionError = "";
                                                sRespuestaReg.sRespuesta = sRespuesta;
                                                return sRespuestaReg;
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

                                                sRespuesta.CodigoError = "2";
                                                sRespuesta.TipoError = "ERROR DE INFORMACION";
                                                sRespuesta.DescripcionError = sPVError;

                                                sRespuestaReg.sRespuesta = sRespuesta;

                                                return sRespuestaReg;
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

                                            sRespuesta.CodigoError = "1";
                                            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                                            sRespuesta.DescripcionError = mensajeError;

                                            sRespuestaReg.sRespuesta = sRespuesta;

                                            return sRespuestaReg;
                                        }



                                    }
                                    else
                                    {
                                        /*sRespuesta.CodigoError = "2";
                                        sRespuesta.TipoError = "ERROR DE INFORMACION REG.CIV.";
                                        sRespuesta.DescripcionError = "" + sError;*/

                                        sRespuesta.CodigoError = "0";
                                        sRespuesta.TipoError = "ERROR WEB SERVICE REG. CIV.";
                                        sRespuesta.DescripcionError = "";

                                        sRespuestaReg.sRespuesta = sRespuesta;
                                        sRespuestaReg.Nombre = "Sin registro de nombre";

                                        return sRespuestaReg;
                                    }
                                }
                                else
                                {

                                    /*sRespuesta.CodigoError = "2";
                                    sRespuesta.TipoError = "ERROR WEB SERVICES REG.CIV.";
                                    sRespuesta.DescripcionError = "" + sErrorCapa;*/
                                    sRespuesta.CodigoError = "0";
                                    sRespuesta.TipoError = "ERROR WEB SERVICE REG. CIV.";
                                    sRespuesta.DescripcionError = "";

                                    sRespuestaReg.sRespuesta = sRespuesta;

                                    sRespuestaReg.Nombre = "Sin registro de nombre";

                                    return sRespuestaReg;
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

                                sRespuesta.CodigoError = "2";
                                sRespuesta.TipoError = "ERROR DE INFORMACION";
                                sRespuesta.DescripcionError = sPVError;

                                sRespuestaReg.sRespuesta = sRespuesta;

                                return sRespuestaReg;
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

                            sRespuesta.CodigoError = "1";
                            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                            sRespuesta.DescripcionError = mensajeError;

                            sRespuestaReg.sRespuesta = sRespuesta;

                            return sRespuestaReg;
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

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    sRespuestaReg.sRespuesta = sRespuesta;

                    return sRespuestaReg;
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

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                sRespuestaReg.sRespuesta = sRespuesta;

                return sRespuestaReg;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al validar cedula.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            sRespuestaReg.sRespuesta = sRespuesta;

            return sRespuestaReg;
        }
    }

    private readonly System.Web.SessionState.HttpSessionState session;


    /*
     * FIN METODOS REGISTRO CIVIL
     */


    //******METODOS ACTUALIZAR DATOS***********************
    public virtual System.Web.SessionState.HttpSessionState GetSession()
    {
        return session;
    }

    //Actualizar datos en Posgresql
    public clsFacilitoJSON ActualizarDatospg(string sCodigoSocio, string sUsuarioWeb, string sLugarDireccion, string sCallePrincipal,
                                             string sCalleSecundaria, string sNumeroCasa, string sTelefono, string sPlataforma, string sDispositivo,
                                             string slugar_descripcion, string sreferencia, string sCorreo)
    {
        string sError, mensajeError;
        string sMensajeError;
        clsFacilitoJSON productos = new clsFacilitoJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        try
        {

            clsVarConexion variabes = new clsVarConexion("postgres", "crea2010*+", "10.1.100.56");

            int resultado = new clsActualizaInfoSocio(variabes)._guardarAudiInfoSocio(int.Parse(sCodigoSocio), sUsuarioWeb, sLugarDireccion, sCallePrincipal,
                                                                      sCalleSecundaria, sNumeroCasa, sTelefono, sPlataforma, sDispositivo,
                                                                      slugar_descripcion, sreferencia, sCorreo,
                                                                      out sMensajeError, out sPV_Error, out sError);

            if (resultado == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = ("Su solicitud de actualización ha sido enviada exitosamente, un operador se comunicará con usted dentro de las " +
                                                  "próximas 48 horas para la validación de información. El documento de autorización ha sido enviado a su correo " +
                                                  "registrado recientemente. Por favor verificar.");

                productos.sRespuesta = sRespuesta;
                return productos;
            }
            else if (resultado == 5)
            {
                mensajeError = "sError : Ha ocurrido un problema al actualizar sus datos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "5";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                productos.sRespuesta = sRespuesta;

                return productos;

            }

            mensajeError = "sError : Ha ocurrido un problema al actualizar sus datos.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            sRespuesta.DescripcionError = mensajeError;

            productos.sRespuesta = sRespuesta;

            return productos;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al actualizar sus datos ";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            productos.sRespuesta = sRespuesta;

            return productos;
        }
    }

    /*
     * FIN METODOS ACTUALIZAR DATOS
     */

    private void GuardarConsulta(string sTimeout, string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                            string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccion, string sDatoFactura,
                            string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                            decimal sImpuestos, byte sIndicadorReverso, short sMoneda, string sNombres, string sNumeroContrato,
                            string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                            string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                            decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                            string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sIdTramas,

                            out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                            out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                            out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                            out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                            out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                            out string sCodigoError, out string sMensajeError, out string sEtiqueta, string sCodigoSocio = "0")
    {
        string sPV_Error = "", sError = "";

        sCodigoError = "0";
        sEtiqueta = "";
        sMensajeError = "";

        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";
        clsProcedimientosFACILITO facilito;

        try
        {

            Conexion();
            facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (facilito.GrabarTramaSalida(sCodigoSocio, sTraceSw, sTokenData, sXMLAdd, sXMLData, Convert.ToString(sAbaAdquiriente), sCodigoAutorizacion, sCodigoTerminal,
                sCodigoTransaccion, sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion, Convert.ToString(sImpuestos),
                Convert.ToString(sIndicadorReverso), Convert.ToString(sMoneda), sNombres, sNumeroContrato, sNumeroFactura, Convert.ToString(sOperador), sProducto, sReferencia, sSbdPassword, sSbdsUsuario,
                Convert.ToString(sSecuenciaAdquirente), Convert.ToString(sSecuenciaSwitch), sSeguridad, Convert.ToString(sServicioBancario), Convert.ToString(sValorPagado), Convert.ToString(sValorSubtotal), Convert.ToString(sValorTotal), sTipoTrama, "S", sCodigoUsuario,
                sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sCodigoError = "2";
                    sEtiqueta = "MENSAJE BD : GUARDAR TRAMA";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sCodigoError = "1";
                sEtiqueta = "ERROR : GUARDAR TRAMA";
                sMensajeError = sError;
                return;
            }

            string sPV_ERROR_AUDI, sERROR_AUDI;

            Conexion();
            facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (facilito.GrabarTramaConsulta(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                            sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccion, sDatoFactura,
                                            sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                            sImpuestos, sIndicadorReverso, sMoneda, sNombres, sNumeroContrato,
                                            sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                            sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                            sValorPagado, sValorSubtotal, sValorTotal,
                                            sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                            sTipoTrama, "0", sIdTramas, int.Parse(sTimeout),

                                            out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                            out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                            out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                            out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,

                                            out sPV_Error, out sError))
            {
                Conexion();
                facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                if (facilito.GuardaTramaEntrada(sCodigoSocio, "E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago, Convert.ToString(sComision).Equals("") ? "0" : Convert.ToString(sComision), sDireccion,
                    sFechaCompensacion, sFechaTransaccionRet, sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet, Convert.ToString(sSecuenciaAdquirente),
                    SecuenciaSwitchRet, sTerminal, sTypeTrn, Convert.ToString(sValorTotalRet).Equals("") ? "0" : Convert.ToString(sValorTotalRet), sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                    sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop, "-1", sTipoTrama, sServicioBancario.ToString(),

                    //null,null,null,null,null,null,null,null,null,null,

                    out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sCodigoError = "2";
                        sEtiqueta = "MENSAJE BD : GUARDAR TRAMA";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sCodigoError = "1";
                    sEtiqueta = "ERROR : GUARDAR TRAMA";
                    sMensajeError = sERROR_AUDI;
                    return;
                }


                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sCodigoError = "2";
                        sEtiqueta = "ERROR DE INFORMACION";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sCodigoError = "1";
                    sEtiqueta = "ERROR DE BASE DE DATOS";
                    sMensajeError = sError;
                }
            }
            else
            {
                Conexion();
                facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                if (facilito.GuardaTramaEntrada(sCodigoSocio, "E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago, Convert.ToString(sComision).Equals("") ? "0" : Convert.ToString(sComision), sDireccion,
                    sFechaCompensacion, sFechaTransaccionRet, sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet, Convert.ToString(sSecuenciaAdquirente),
                    SecuenciaSwitchRet, sTerminal, sTypeTrn, Convert.ToString(sValorTotalRet).Equals("") ? "0" : Convert.ToString(sValorTotalRet), sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                    sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop, "-1", sTipoTrama, sServicioBancario.ToString(),

                    //null, null, null, null, null, null, null, null, null,null,

                    out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sCodigoError = "2";
                        sEtiqueta = "MENSAJE BD : GUARDAR TRAMA";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sCodigoError = "1";
                    sEtiqueta = "ERROR : GUARDAR TRAMA";
                    sMensajeError = sERROR_AUDI;
                    return;
                }

                sCodigoError = "1";
                sEtiqueta = "ERROR DE BASE DE DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEB SERVICE";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarPagoReverso(string sTimeout, string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                                string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas,

                                string sServicio, string sPlataforma, string sCodigoMaquina, Decimal sCodigoSocio,

                                string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante, decimal sValorEfectivo,
                                string sValorCheque, string sObservaciones, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                string sValorTransaCodDesglose, DataTable dtDinero, DataTable dtSeries,

                                out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,

                                out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                                out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                                out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                                out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                                out string sCodigoError, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "", sError = "", sOutIDTramas, sMensajeErrorWS;

        sCodigoError = "0";
        sEtiqueta = "";
        sMensajeError = "";
        sDevFecha = "";
        sDevConcep = "";
        sDevNumeTransaccion = "";
        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

        clsProcedimientosFACILITO facilito;
        //Socio socio = new RecursosSocios().ObtenerDatosSocio(sCodigoSocio.ToString());		

        try
        {
            Conexion();
            facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (facilito.GrabarTramaSalida(sCodigoSocio.ToString(), sTraceSw, sTokenData, sXMLAdd, sXMLData, Convert.ToString(sAbaAdquiriente),
                    sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sDatoFactura,
                    sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                    Convert.ToString(sImpuestos), Convert.ToString(sIndicadorReversoPago), Convert.ToString(sMoneda), sNombres, sNumeroContrato,
                    sNumeroFactura, Convert.ToString(sOperador), sProducto, sReferencia, sSbdPassword,
                    sSbdsUsuario, Convert.ToString(sSecuenciaAdquirente), Convert.ToString(sSecuenciaSwitch), sSeguridad, Convert.ToString(sServicioBancario),
                    Convert.ToString(sValorPagado), Convert.ToString(sValorSubtotal), Convert.ToString(sValorTotal), sTipoTrama, "S",
                    sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                    out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sCodigoError = "2";
                    sEtiqueta = "MENSAJE BD : GUARDAR TRAMA";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sCodigoError = "1";
                sEtiqueta = "ERROR : GUARDAR TRAMA";
                sMensajeError = sError;
                return;
            }

            string sPV_ERROR_AUDI, sERROR_AUDI;

            if (sCodigoTransaccionRev == "N" || sCodigoTransaccionRev.Trim().Length == 0)
            {
                sCodigoTransaccionRev = "0";
            }

            Conexion();
            facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (facilito.GrabarTramaPago(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                        sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sCodigoTransaccionRev, sDatoFactura,
                                        sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                        sImpuestos, sIndicadorReversoPago, sIndicadorReversoRev, sMoneda, sNombres, sNombresPago, sNumeroContrato,
                                        sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                        sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                        sValorPagado, sValorSubtotal, sValorTotal,
                                        sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                        sTipoTrama, sSecuenciaAdquiConsul, sIdTramas, int.Parse(sTimeout),

                                        //*****Datos Auditoria****
                                        sServicio, sPlataforma, sCodigoMaquina, sCodigoSocio,

                                        //*****Datos Transacciones***
                                        sCodigoMoneda, sCodigoTipoCliente, sCodigoProducto, sCodigoTransaccion, sCodigoConcepto,
                                        sCuentaBancos, sNumeroCuenta, sIdentificacion, sNumeroComprobante, sValorEfectivo,
                                        sValorCheque, sObservaciones, sCedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa,
                                        sValorTransaCodDesglose, dtDinero, dtSeries,

                                        out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                                        //*************************

                                        out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                        out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                        out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                        out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,
                                        out sOutIDTramas, out sMensajeErrorWS,
                                        out sPV_Error, out sError))
            {
                Conexion();

                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                // sSecuenciaAdquirente
                //	EnvioMail enviomail = UtilsFacilito.ObtenerDatosEmail(sSecuenciaAdquirente.ToString(), sCodigoUsuario.ToString());

                facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                if (facilito.GuardaTramaEntrada(sCodigoSocio.ToString(), "E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                        Convert.ToString(sComision).Equals("") ? "0" : Convert.ToString(sComision), sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                        Convert.ToString(sSecuenciaAdquirente), SecuenciaSwitchRet, sTerminal, sTypeTrn, Convert.ToString(sValorTotalRet).Equals("") ? "0" : Convert.ToString(sValorTotalRet),
                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                        sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal,
                        sCodigoAgencia, sCodigoTerminalCoop,
                        sOutIDTramas, sTipoTrama, sServicioBancario.ToString(),
                        //socio.Email, socio.Nombres +" "+ socio.Apellidos, socio.Id, socio.Celular, enviomail.NombreProducto, enviomail.Valor_Pagado, enviomail.Valor_Total, enviomail.FechaIngreso, enviomail.secuencia_switch_ret, enviomail.Referencia,
                        out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sCodigoError = "2";
                        sEtiqueta = "MENSAJE BD : GUARDAR TRAMA PAGO";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sCodigoError = "1";
                    sEtiqueta = "ERROR : GUARDAR TRAMA PAGO";
                    sMensajeError = sERROR_AUDI;
                    return;
                }

                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (sMensajeErrorWS.Length == 0)
                        {
                            if (sCodigoResultado != "000")
                            {
                                sCodigoError = "2";
                                sEtiqueta = "MENSAJE";
                                sMensajeError = sCodigoResultado + " " + sMensaje;
                                log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sMensaje + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                            }
                            else
                            {
                                sCodigoError = "0";
                                sEtiqueta = "";
                                sMensajeError = "";
                                log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sMensaje + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                            }
                        }
                        else
                        {
                            sCodigoError = "2";
                            sEtiqueta = "Exception : WS";
                            sMensajeError = sMensajeErrorWS;
                            log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sMensajeErrorWS + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                        }
                    }
                    else
                    {
                        sCodigoError = "2";
                        sEtiqueta = "ERROR DE INFORMACION";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sCodigoError = "2";
                    sEtiqueta = "ERROR DE BASE DE DATOS";
                    sMensajeError = sError;
                }
            }
            else
            {
                //EnvioMail enviomail = UtilsFacilito.ObtenerDatosEmail(sSecuenciaAdquirente.ToString(), sCodigoUsuario.ToString());
                Conexion();
                facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                if (facilito.GuardaTramaEntrada(sCodigoSocio.ToString(), "E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                        Convert.ToString(sComision).Equals("") ? "0" : Convert.ToString(sComision), sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                        Convert.ToString(sSecuenciaAdquirente), SecuenciaSwitchRet, sTerminal, sTypeTrn, Convert.ToString(sValorTotalRet).Equals("") ? "0" : Convert.ToString(sValorTotalRet),
                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                        sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal,
                        sCodigoAgencia, sCodigoTerminalCoop,
                        sOutIDTramas, sTipoTrama, sServicioBancario.ToString(),

                        //	socio.Email, socio.Nombres +" "+ socio.Apellidos, socio.Id, socio.Celular, enviomail.NombreProducto, enviomail.Valor_Pagado, enviomail.Valor_Total, enviomail.FechaIngreso, enviomail.secuencia_switch_ret, enviomail.Referencia,

                        out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sCodigoError = "2";
                        sEtiqueta = "MENSAJE BD : GUARDAR TRAMA PAGO";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sCodigoError = "1";
                    sEtiqueta = "ERROR : GUARDAR TRAMA PAGO";
                    sMensajeError = sERROR_AUDI;
                    return;
                }

                sCodigoError = "1";
                sEtiqueta = "ERROR DE BASE DE DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEBSERVICES";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void SecuenciaNum(out string sNumeroSecuencia, out string sCodigoError, out string sMensajeError, out string sEtiqueta)
    {
        sNumeroSecuencia = "";
        sCodigoError = "";
        sEtiqueta = "";
        sMensajeError = "";

        string sError;

        try
        {
            Conexion();
            clsProcedimientosFACILITO facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = facilito.Secuencia(out sError);
            if (sError.Length == 0)
            {
                sNumeroSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sCodigoError = "1";
                sEtiqueta = "ERROR DE BASE DE DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEB SERVICES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la secuencia" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void InfoProductosRecarga(string sCodigoProducto, out string sTipoTrxConsulta, out string sTipoTrxPago,
                                      out string sTipoTrxReverso, out string sIdAuxiliar, out string sCodigoProductoTRX,
                                      out string sCodigoTransaccionTRX, out string sCodigoConceptoTRX,
                                      out string sCodigoError, out string sMensajeError, out string sEtiqueta)
    {
        sTipoTrxConsulta = "";
        sTipoTrxPago = "";
        sTipoTrxReverso = "";
        sIdAuxiliar = "";
        sCodigoProductoTRX = "";
        sCodigoTransaccionTRX = "";
        sCodigoConceptoTRX = "";

        sCodigoError = "";
        sEtiqueta = "";
        sMensajeError = "";

        string sError;

        try
        {
            Conexion();
            clsProcedimientosFACILITO facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = facilito.DatosProductos(sCodigoProducto, out sError);
            if (sError.Length == 0)
            {
                sTipoTrxConsulta = ds.Tables[0].Rows[0]["TIPO_TRX_CONSULTA"].ToString();
                sTipoTrxPago = ds.Tables[0].Rows[0]["TIPO_TRX_PAGO"].ToString();
                sTipoTrxReverso = ds.Tables[0].Rows[0]["TIPO_TRX_REVERSO"].ToString();
                sIdAuxiliar = ds.Tables[0].Rows[0]["ID_AUXILIAR"].ToString();

                sCodigoProductoTRX = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_TRX_APP"].ToString();
                sCodigoTransaccionTRX = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_TRX_APP"].ToString();
                sCodigoConceptoTRX = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_TRX_APP"].ToString();

            }
            else
            {
                sCodigoError = "1";
                sEtiqueta = "ERROR DE BASE DE DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEB SERVICES";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Productos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void DatosEmpresa(out string sTrace_SW, out string sToken_Data, out string sAba_Adquiriente,
                              out string sCodigo_Terminal, out string sOperadora, out string sSbd_Password,
                              out string sSbd_Usuario, out string sNumCuentaDeposito, out string sTipoRecaudacion,
                              out string sServicioBancario,
                              out string sCodigoError, out string sTimeout, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoError = "";
        sEtiqueta = "";
        sMensajeError = "";

        sTrace_SW = ""; sToken_Data = ""; sAba_Adquiriente = "";
        sCodigo_Terminal = ""; sOperadora = ""; sSbd_Password = "";
        sSbd_Usuario = ""; sNumCuentaDeposito = ""; sTipoRecaudacion = ""; sServicioBancario = ""; sTimeout = "";

        string sError;
        try
        {
            Conexion();
            clsProcedimientosFACILITO facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = facilito.DatosEmpresa("A", "95", "2", out sError);//--DATOS PRODUCCION "A", "95", "2"
                                                                           // -- Pruebas "A", "1",  "1" 
                                                                           // Para pruebas etafashion "V" en lugar de "A"
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    sTrace_SW = ds.Tables[0].Rows[0]["TRACE_SW"].ToString();
                    sToken_Data = ds.Tables[0].Rows[0]["TOKEN_DATA"].ToString();
                    sAba_Adquiriente = ds.Tables[0].Rows[0]["ABA_ADQUIRENTE"].ToString();
                    sCodigo_Terminal = ds.Tables[0].Rows[0]["CODIGO_TERMINAL_SUCURSAL"].ToString();
                    sOperadora = ds.Tables[0].Rows[0]["OPERADOR"].ToString();
                    sSbd_Password = ds.Tables[0].Rows[0]["SBD_PASSWORD"].ToString();
                    sSbd_Usuario = ds.Tables[0].Rows[0]["SBD_USUARIO"].ToString();

                    sNumCuentaDeposito = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    sTipoRecaudacion = ds.Tables[0].Rows[0]["TIPO_RECAUDACION"].ToString();

                    sServicioBancario = ds.Tables[0].Rows[0]["SERVICIO_BANCARIO"].ToString();
                    sTimeout = ds.Tables[0].Rows[0]["TIMEOUT"].ToString();
                }
                else
                {
                    sCodigoError = "2";
                    sEtiqueta = "ERROR DE INFORMACION";
                    sMensajeError = "No existe configurado los datos de la empresa en la tabla --serv_datos_empresa--";
                }
            }
            else
            {
                sCodigoError = "1";
                sEtiqueta = "ERROR DE BASE DE DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEB SERVICES";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos de la Emprsa." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    /*
     * INICIO EMPRESA ELECTRICA
     */

    clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
    clsEmpresaElectrica Datos = new clsEmpresaElectrica();
    private void sVariables(out string sUser, out string sPassword)
    {
        clsUserPassword UsPass = new clsUserPassword();
        UsPass.UsuarioContaseña(out sUser, out sPassword);
    }
    private void DatosEmpresaElectrica(out string codigoCaja, out string codigoEmpresa, out string codOficinaCajaInterna,
                                       out string numeroGrupoSecuencial, out string sPID, out string codigoPais,
                                       out string porcentajePago, out string tipoPago,
                                       out string codigoError,
                                       out string mensajeError, out string etiqueta)
    {
        string sError;
        codigoCaja = ""; codigoEmpresa = ""; codOficinaCajaInterna = ""; numeroGrupoSecuencial = ""; sPID = ""; codigoPais = "";
        porcentajePago = ""; tipoPago = "";
        codigoError = ""; mensajeError = ""; etiqueta = "";


        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = coop.CargarDatosSql("SELECT * FROM CAPTA_SRP_DATOS_EMP_ELEC", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    codigoCaja = ds.Tables[0].Rows[0]["CODIGO_CAJA"].ToString();
                    codigoEmpresa = ds.Tables[0].Rows[0]["CODIGO_EMP_ELEC"].ToString();
                    codOficinaCajaInterna = ds.Tables[0].Rows[0]["COD_OFI_INT_CAJA_INT"].ToString();
                    numeroGrupoSecuencial = ds.Tables[0].Rows[0]["NUM_SECUENCIAL"].ToString();
                    sPID = ds.Tables[0].Rows[0]["PID"].ToString();
                    codigoPais = ds.Tables[0].Rows[0]["CODIGO_PAIS"].ToString();
                    porcentajePago = ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString();
                    tipoPago = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                }
                else
                {
                    codigoError = "2";
                    mensajeError = "Ha ocurrido un error al procesar la informacion.";
                    etiqueta = "Error de informacion.";
                }
            }
            else
            {
                codigoError = "1";
                mensajeError = sError;
                etiqueta = "Error de base de datos.";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            codigoError = "3";
            etiqueta = "ERROR WEB SERVICES Datos Empresa";
            mensajeError = "" + "Ha ocurrido un error al momento de realizar la consulta" + "<br>" +
                                               "Mensaje de Error: " + ex.Message + "<br>" +
                                               "Numero Linea: " + linea;
        }
    }

    private void DatosCooperativa(out string sNombreCooperativa, out string codigoError,
                                  out string mensajeError, out string etiqueta)
    {
        string sError;
        sNombreCooperativa = "";
        codigoError = ""; mensajeError = ""; etiqueta = "";


        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = coop.CargarDatosSql("select * from sifv_empresas", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    sNombreCooperativa = ds.Tables[0].Rows[0]["NOMBRE"].ToString();
                }
                else
                {
                    codigoError = "2";
                    mensajeError = "Ha ocurrido un error al procesar la informacion.";
                    etiqueta = "Error de informacion. Datos cooperativa.";
                }
            }
            else
            {
                codigoError = "1";
                mensajeError = sError;
                etiqueta = "Error de base de datos. Datos cooperativa.";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            codigoError = "3";
            etiqueta = "ERROR WEB SERVICES Datos Cooperativa";
            mensajeError = "" + "Ha ocurrido un error al momento de realizar la consulta" + "<br>" +
                                               "Mensaje de Error: " + ex.Message + "<br>" +
                                               "Numero Linea: " + linea;
        }
    }

    private void CargarDatosTransaAPP(string sCodigoIP, out string sCodigoProductoTRXServicio, out string sCodigoTransaTRXServcio, out string sCodigoCoceptoTRXServicio,
                                      out string sCodigoProductoTRSComision, out string sCodigoTransaTRXComision, out string sCodigoConceptoTRXComision,
                                      out string sValorPorcentaje, out string sCuenNumeroCuenta, out string sCodigoConceptoIngreso, out string sValorComision,
                                      out string sCodigoProductoTRXEmpresaElec, out string sCodigoTransaTRXEmpresaElec, out string sCodigoConceptoTRXEmpresaElec,
                                      out string sIdentificacionEmpresEletrica, out string sHoraRecaudacion, out string sCodigoError, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoError = "";
        sMensajeError = "";
        sEtiqueta = "";
        sValorComision = "";

        sCodigoProductoTRXServicio = ""; sCodigoTransaTRXServcio = ""; sCodigoCoceptoTRXServicio = "";
        sCodigoProductoTRSComision = ""; sCodigoTransaTRXComision = ""; sCodigoConceptoTRXComision = "";
        sValorPorcentaje = ""; sCuenNumeroCuenta = ""; sCodigoConceptoIngreso = "";

        sCodigoProductoTRXEmpresaElec = "";
        sCodigoTransaTRXEmpresaElec = "";
        sCodigoConceptoTRXEmpresaElec = "";
        sIdentificacionEmpresEletrica = "";
        sHoraRecaudacion = "";
        try
        {
            string sError, PV_Error;

            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = coop.DatosTransaccionesAPP("1", sCodigoIP, out PV_Error, out sError);

            if (PV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sCodigoProductoTRXServicio = ds.Tables[0].Rows[0]["codigo_producto_serv"].ToString();
                        sCodigoTransaTRXServcio = ds.Tables[0].Rows[0]["codigo_transaccion_serv"].ToString();
                        sCodigoCoceptoTRXServicio = ds.Tables[0].Rows[0]["codigo_concepto_serv"].ToString();

                        sCodigoProductoTRSComision = ds.Tables[0].Rows[0]["codigo_producto_comi"].ToString();
                        sCodigoTransaTRXComision = ds.Tables[0].Rows[0]["codigo_transaccion_comi"].ToString();
                        sCodigoConceptoTRXComision = ds.Tables[0].Rows[0]["codigo_concepto_comi"].ToString();

                        sCodigoProductoTRXEmpresaElec = ds.Tables[0].Rows[0]["codigo_producto_nc_ee"].ToString();
                        sCodigoTransaTRXEmpresaElec = ds.Tables[0].Rows[0]["codigo_transaccion_nc_ee"].ToString();
                        sCodigoConceptoTRXEmpresaElec = ds.Tables[0].Rows[0]["codigo_concepto_nc_ee"].ToString();
                        sIdentificacionEmpresEletrica = ds.Tables[0].Rows[0]["identificacion"].ToString();

                        sValorComision = ds.Tables[0].Rows[0]["valor_comision"].ToString();
                        sValorPorcentaje = ds.Tables[0].Rows[0]["valor_porcentaje"].ToString();
                        sCuenNumeroCuenta = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                        sCodigoConceptoIngreso = ds.Tables[0].Rows[0]["codigo_concepto_ingreso"].ToString();

                        sHoraRecaudacion = ds.Tables[0].Rows[0]["hora_recaudacion"].ToString();
                    }
                    else
                    {
                        sCodigoError = "2";
                        sMensajeError = "No Existe Configurado la Información de la Institucion Publica.";
                        sEtiqueta = "MENSAJE : CONFIGURACIÓN DATOS APP";
                        return;
                    }
                }
                else
                {
                    sCodigoError = "1";
                    sMensajeError = sError;
                    sEtiqueta = "ERROR : CONFIGURACIÓN DATOS APP";
                    return;
                }
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = PV_Error;
                sEtiqueta = "Advertencia";
                return;
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEB SERVICES : CONFIGURACIÓN DATOS APP";
            sMensajeError = "" + "Ha ocurrido un error al momento de cargar la configuración de la institución publica" + "<br>" +
                                 "Mensaje de Error: " + ex.Message + "<br>" +
                                 "Numero Linea: " + linea;
            return;
        }
    }

    public void DetalleUltimaFactura(string sCuentaContrato,
                                     out string sCuentaActivaEmpElec, out string sNumMedidor, out string sDirServicio, out string sDirDistritoCanton,
                                     out string sValConsumoKWH, out string sLecturaActual, out string sCliHorario, out string sMesesPendientes, out string sMontEnergia,
                                     out string sMontoSubsidios, out string sMontoComercializacion, out string sMontoAlumPub, out string sTotServiElecAlumPub,
                                     out string sTotValPendientes, out string sMontoContriBomberos, out string sMontoTasaRecoBasura, out string sTotValRecuaTerceros,
                                     out string sTotRubElectricos, out string sMontoSubsidiosCocELectrica, out string sTotalAPagar, out string sMontoSubCalenAgua, out string sMontoSubTariElec,
                                     out string sMontoSubTarifaDignidad,
                                     out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        sCuentaActivaEmpElec = ""; sNumMedidor = ""; sDirServicio = ""; sDirDistritoCanton = ""; sValConsumoKWH = "";
        sLecturaActual = ""; sCliHorario = ""; sMesesPendientes = ""; sMontEnergia = "";
        sMontoSubsidios = ""; sMontoComercializacion = ""; sMontoAlumPub = ""; sTotServiElecAlumPub = "";
        sTotValPendientes = ""; sMontoContriBomberos = ""; sMontoTasaRecoBasura = ""; sTotValRecuaTerceros = "";
        sTotRubElectricos = ""; sTotalAPagar = ""; sMontoSubsidiosCocELectrica = ""; sMontoSubCalenAgua = ""; sMontoSubTariElec = "";
        sMontoSubTarifaDignidad = ""; sCodigoError = ""; sMensajeError = ""; sTipoError = "";
        try
        {
            string sUser, sPassword, sNomCoop, codigoError, mensajeError, etiqueta;
            string codigoCaja, codigoEmpresa, codOficinaCajaInterna, numeroGrupoSecuencial, sPID, codigoPais, porcentajePago, tipoPago;

            sVariables(out sUser, out sPassword);

            DatosCooperativa(out sNomCoop, out codigoError, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                sCodigoError = codigoError;
                sMensajeError = mensajeError;
                sTipoError = etiqueta;
                return;
            }

            DatosEmpresaElectrica(out codigoCaja, out codigoEmpresa, out codOficinaCajaInterna, out numeroGrupoSecuencial, out sPID, out codigoPais,
                                  out porcentajePago, out tipoPago, out codigoError, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                sCodigoError = codigoError;
                sMensajeError = mensajeError;
                sTipoError = etiqueta;
                return;
            }

            string sIDEN;
            DateTime sFechaActual;
            sIDEN = sNomCoop;
            sFechaActual = System.DateTime.Now;

            string sErrorType, sErrorID, sNumError, sMessageError, sLog_No, sLog_Msg_NO, sMessage_v1, sMessage_v2, sMessage_v3, sMessage_v4, sParameter, sField, sSystem;
            int sRow;

            string sCuentaActiva, sNumMedidorOUT, sDirServicioOUT, sDirDistrCant, sClienteHorario;
            decimal dValComsumoKWH, dLecActual, dMontoEnergia, dMontoSubsidios, dMontoComerci, dMontoAlumbrado, dTotSerElecyAlumPub,
                    dTotPendientes, dMontoBomberos, dMontoBasura, dTotTerceros, dTotElectricidad, dTotPagar, dMontoCoccionElec, dMontoCalenAgua, dMontoTarifaElec, dMontoTariDignidad;
            int intMesesPedientes;

            Datos.DetalleUltFactura(sUser, sPassword, sIDEN, sFechaActual, codigoCaja, codigoEmpresa, sCuentaContrato,
                                    out sErrorType, out sErrorID, out sNumError, out sMessageError, out sLog_No, out sLog_Msg_NO, out sMessage_v1,
                                    out sMessage_v2, out sMessage_v3, out sMessage_v4, out sParameter, out sRow, out sField, out sSystem,

                                    out sCuentaActiva, out sNumMedidorOUT, out sDirServicioOUT, out sDirDistrCant, out dValComsumoKWH, out dLecActual, out sClienteHorario, out intMesesPedientes,
                                    out dMontoEnergia, out dMontoSubsidios, out dMontoComerci, out dMontoAlumbrado, out dTotSerElecyAlumPub, out dTotPendientes, out dMontoBomberos,
                                    out dMontoBasura, out dTotTerceros, out dTotElectricidad, out dTotPagar, out dMontoCoccionElec, out dMontoCalenAgua, out dMontoTarifaElec, out dMontoTariDignidad);
            if (sErrorType == "")
            {
                sCuentaActivaEmpElec = sCuentaActiva;
                sNumMedidor = sNumMedidorOUT;
                sDirServicio = sDirServicioOUT;
                sDirDistritoCanton = sDirDistrCant;
                sValConsumoKWH = Convert.ToDecimal(dValComsumoKWH).ToString("#####0.00");
                sLecturaActual = Convert.ToDecimal(dLecActual).ToString("#####0.00");
                sCliHorario = sClienteHorario;
                sMesesPendientes = intMesesPedientes.ToString();
                sMontEnergia = Convert.ToDecimal(dMontoEnergia).ToString("#####0.00");
                sMontoSubsidios = Convert.ToDecimal(dMontoSubsidios).ToString("#####0.00");
                sMontoComercializacion = Convert.ToDecimal(dMontoComerci).ToString("#####0.00");
                sMontoAlumPub = Convert.ToDecimal(dMontoAlumbrado).ToString("#####0.00");
                sTotServiElecAlumPub = Convert.ToDecimal(dTotSerElecyAlumPub).ToString("#####0.00");
                sTotValPendientes = Convert.ToDecimal(dTotPendientes).ToString("#####0.00");
                sMontoContriBomberos = Convert.ToDecimal(dMontoBomberos).ToString("#####0.00");
                sMontoTasaRecoBasura = Convert.ToDecimal(dMontoBasura).ToString("#####0.00");
                sTotValRecuaTerceros = Convert.ToDecimal(dTotTerceros).ToString("#####0.00");
                sTotRubElectricos = Convert.ToDecimal(dTotElectricidad).ToString("#####0.00");

                sTotalAPagar = Convert.ToDecimal(dTotPagar).ToString("#####0.00");
                sMontoSubsidiosCocELectrica = Convert.ToDecimal(dMontoCoccionElec).ToString("#####0.00");
                sMontoSubCalenAgua = Convert.ToDecimal(dMontoCalenAgua).ToString("#####0.00");
                sMontoSubTariElec = Convert.ToDecimal(dMontoTarifaElec).ToString("#####0.00");
                sMontoSubTarifaDignidad = Convert.ToDecimal(dMontoTariDignidad).ToString("#####0.00");
            }
            else
            {
                sCodigoError = "2";
                sMensajeError = sErrorType + " Mensaje:" + sMessageError;
                sTipoError = "MENSAJE ERROR : EMPRESA ELÉCTRICA DET.FACT.";
                return;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES CARGA DATOS FACTURA";
            sMensajeError = "" + "Ha ocurrido un error al momento de cargar los datos de la factura." + "<br>" +
                                    "Mensaje de Error: " + ex.Message + "<br>" +
                                    "Numero Linea: " + linea;
        }
    }

    public void DatosBeneficiario(string sCedulaSocio,
                                  out string sCedulaSocioBeneficiario, out string sNombreBeneficiario, out string sCodigoSocioBeneficiario,
                                  out string sTelefonoSocio, out string sEmailBeneficiario, out string sSocio,
                                  out string sCodigoError, out string sMensajeError, out string sTipoError)
    {

        sCedulaSocioBeneficiario = ""; sNombreBeneficiario = ""; sCodigoSocioBeneficiario = ""; sTelefonoSocio = ""; sEmailBeneficiario = "";
        sSocio = "";

        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            string PV_Error, sError;

            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = coop.BuscaBeneficiario(sCedulaSocio, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (ds.Tables.Count != 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            sCedulaSocioBeneficiario = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                            sNombreBeneficiario = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
                            sCodigoSocioBeneficiario = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                            sTelefonoSocio = ds.Tables[0].Rows[0]["numero"].ToString();
                            sEmailBeneficiario = ds.Tables[0].Rows[0]["email"].ToString();
                            sSocio = ds.Tables[0].Rows[0]["socio"].ToString();
                        }
                        else
                        {
                            sCedulaSocioBeneficiario = "";
                            sNombreBeneficiario = "";
                            sCodigoSocioBeneficiario = "";
                            sTelefonoSocio = "";
                            sEmailBeneficiario = "";
                        }
                    }
                    else
                    {
                        sCedulaSocioBeneficiario = "";
                        sNombreBeneficiario = "";
                        sCodigoSocioBeneficiario = "";
                        sTelefonoSocio = "";
                        sEmailBeneficiario = "";
                    }
                }
                else
                {
                    sCodigoError = "2";
                    sMensajeError = PV_Error;
                    sTipoError = "MENSAJE BD : CARGAR DATOS DEL BENEFICIARIO";
                }
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : CARGAR DATOS DEL BENEFICIARIO";
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES CARGAR DATOS DEL BENEFICIARIO";
            sMensajeError = "" + "Ha ocurrido un error al momento de cargar los datos del Beneficiario." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Numero Linea: " + linea;
        }
    }
    private void GuardarTransaRecuaPub(string sCedulaSocio, string sPartyRef, string sNumContrato, string sCodigoSucursal, string sCodigoAgencia,
                                       string sCedulaSocioBeneficiario, string sTelefonoSocioBene, string sNomBeneficiario,
                                       string sEmailBene, string sCodigoSocioBene, string sSocio,
                                       out string sCodigoError, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoError = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            string sAccion, sTipoProceso, sPVError, sError, sFormaPago, TransaIden, sEstado, sValComision, sValPor, sDecripBanco, sCodPais;
            string codigoCaja, codigoEmpresa, codOficinaCajaInterna, numeroGrupoSecuencial, sPID, codigoPais, porcentajePago, tipoPago;

            sFormaPago = "";
            sValComision = "0";
            sValPor = "";
            sDecripBanco = "";
            sCodPais = "";

            sAccion = "GRABAR";
            sEstado = "N";
            sTipoProceso = "C";

            TransaIden = "0";
            sDecripBanco = "";
            sCodPais = "";

            //***DATOS DE LA EMPREDA ELECTRICA****
            DatosEmpresaElectrica(out codigoCaja, out codigoEmpresa, out codOficinaCajaInterna, out numeroGrupoSecuencial, out sPID, out codigoPais,
                                  out porcentajePago, out tipoPago, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            string sTipoId = "05";
            /*CargarCodigoId(sCedulaSocio, out sTipoId, out sMensajeError, out sError);
            if(sError.Length > 0)
            {
                sEtiqueta = "ERROR AL OBTENER CODIGO DE IDENTIFICACION";
                sMensajeError = sError;
                sCodigoError = "1";
            }
            if(sMensajeError.Length > 0)
            {
                sEtiqueta = "ERROR AL OBTENER CODIGO DE IDENTIFICACION";
                sCodigoError = "2";
            }*/

            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (coop.GrabarTransaIP(sTipoId, sAccion, sPartyRef, sNumContrato, "1", "", sValComision, sValPor, "3", sCodigoSucursal,
                                    sCodigoAgencia, "1", sTipoProceso, sFormaPago, "", TransaIden, "", sEstado, "", "0",
                                    sDecripBanco, "", sCodPais, "0", "0", "", "", "0", "0", codOficinaCajaInterna + "-" + System.DateTime.Now.Year.ToString() + System.DateTime.Now.ToString("MM") + System.DateTime.Now.ToString("dd") + numeroGrupoSecuencial, "WEB",
                                    "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "",
                                    "", "", sCedulaSocioBeneficiario, sTelefonoSocioBene, sNomBeneficiario, sEmailBene, sCodigoSocioBene, sSocio, "0", out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sCodigoError = "2";
                    sMensajeError = sPVError;
                    sEtiqueta = "MENSAJE BD : GURDAR DATOS CONSULTA";
                }
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sEtiqueta = "ERROR : GURDAR DATOS CONSULTA";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sEtiqueta = "ERROR WEB SERVICES : GURDAR DATOS CONSULTA";
            sMensajeError = "" + "Ha ocurrido un error al momento de guardar los datos de la consulta." + "<br>" +
                                 "Mensaje de Error: " + ex.Message + "<br>" +
                                 "Numero Linea: " + linea;
        }
    }

    public void GenSecuencia(out string sSecuencia, out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        string sError;

        sSecuencia = "";
        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = coop.CargarDatosSql("select S_EMP_ELECTRICA.NEXTVAL SECUENCIA FROM DUAL", out sError);
            if (sError.Length == 0)
            {
                sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : GENERAR SECUENCIA";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES : GENERAR SECUENCIA";
            sMensajeError = "" + "Ha ocurrido un error al momento de cargar los datos de la factura." + "<br>" +
                                               "Mensaje de Error: " + ex.Message + "<br>" +
                                               "Numero Linea: " + linea;
        }
    }

    public void ConsultaCierreCaja(string sFechaCierre, out string sCierre, out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        string sPV_Error, sError;

        sCierre = "";
        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = coop.ConsultaCierre(sFechaCierre, out sCierre, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sCodigoError = "2";
                    sMensajeError = sError;
                    sTipoError = "MENSAJE BD : VERIFICAR CIERRE CAJA";
                }
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : VERIFICAR CIERRE CAJA";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES : VERIFICAR CIERRE CAJA";
            sMensajeError = "" + "Ha ocurrido un error al momento de verificar el cierre de caja..." + "<br>" +
                                 "Mensaje de Error: " + ex.Message + "<br>" +
                                 "Numero Linea: " + linea;
        }
    }

    public void sObtieneCedulaSocio(string sCodigoSocio, out string sCedula, out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        string sError;

        sCedula = "";
        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            //DataSet ds = coop.CargarDatosSql("select mcli_numero_id from socios where codigo_socio=" + sCodigoSocio, out sError);
            DataSet ds = coop.CargarDatosSql("select vs.mcli_numero_id from v_datos_socios vs where codigo_socio=" + sCodigoSocio, out sError);
            if (sError.Length == 0)
            {
                sCedula = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : CEDULA SOCIO";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES : CEDULA SOCIO";
            sMensajeError = "" + "Ha ocurrido un error al momento de obtener la cedula del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }
    public void sSucursalSocioCodigo(string sCodigoSocio, out string sCodigoSucursal, out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        string sError;

        sCodigoSucursal = "";
        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            //DataSet ds = coop.CargarDatosSql("select codigo_sucursal from socios where codigo_socio=" + sCodigoSocio, out sError);
            DataSet ds = coop.CargarDatosSql("select vs.codigo_sucursal from v_datos_socios vs where codigo_socio=" + sCodigoSocio, out sError);
            if (sError.Length == 0)
            {
                sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal"].ToString();
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : SUCURSAL SOCIO CÓDIGO";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES : SUCURSAL SOCIO CÓDIGO";
            sMensajeError = "" + "Ha ocurrido un error al momento de obtener la sucursal del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }
    public void sSucursalSocio(string sNumeroCedulaSocio, out string sCodigoSucursal, out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        string sError;

        sCodigoSucursal = "";
        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            //DataSet ds = coop.CargarDatosSql("select codigo_sucursal from socios where mcli_numero_id='" + sNumeroCedulaSocio + "'", out sError);
            DataSet ds = coop.CargarDatosSql("select vs.codigo_sucursal from v_datos_socios vs where vs.mcli_numero_id='" + sNumeroCedulaSocio + "'", out sError);
            if (sError.Length == 0)
            {
                sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal"].ToString();
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : SUCURSAL SOCIO";
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES : SUCURSAL SOCIO";
            sMensajeError = "" + "Ha ocurrido un error al momento de obtener la sucursal del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }


    public clsEmpresaElectricaJSON.clsRespuestaEmpresaElectrica CargarDatosEmpresaElectrica(string sCedulaSocio, string sCodContrato, string sCodigoSucursal, string sCodigoAgencia)
    {
        clsEmpresaElectricaJSON.clsRespuestaEmpresaElectrica empresaElectrica = new clsEmpresaElectricaJSON.clsRespuestaEmpresaElectrica();
        clsEmpresaElectricaJSON.clsDatosConsulta sDatosSocioEmpresaElectrica = new clsEmpresaElectricaJSON.clsDatosConsulta();
        clsEmpresaElectricaJSON.clsDatosDetalleUltimaFactura sDatosULTFactura = new clsEmpresaElectricaJSON.clsDatosDetalleUltimaFactura();
        clsDatosEmpresaElectrica sDatosEmpresaElectrica = new clsDatosEmpresaElectrica();
        string msError;

        try
        {
            #region Mensaje de Mantenimiento Empresa Electrica CENTRO SUR
            var recursosCommonsService = new RecursosCommonsService();
            var respMantenimiento = recursosCommonsService.GetMensajeMantenimiento("HORA_MANT_EMPELECTRICA", "MANTENIMIENTO_EMPELECTRICA", "1", "102");
            if (respMantenimiento.CodigoError == "0" && respMantenimiento.TipoError == "OK")
            {
                sRespuesta.CodigoError = "666";
                sRespuesta.TipoError = "MANTENIMIENTO";
                sRespuesta.DescripcionError = respMantenimiento.DescripcionError;
                empresaElectrica.sRespuesta = sRespuesta;
                return empresaElectrica;
            }
            #endregion Mensaje de Mantenimiento Empresa Electrica CENTRO SUR

            sCedulaSocio = clsEncriptacion.DecryptStringAES(sCedulaSocio);
            string sUser, sPassword;
            sVariables(out sUser, out sPassword);

            string sNomCoop;
            string codigoError, mensajeError, etiqueta;
            string codigoCaja, codigoEmpresa, codOficinaCajaInterna, numeroGrupoSecuencial, sPID, codigoPais,
                porcentajePago, tipoPago;

            string sCuentaActivaEmpElec, sNumMedidor, sDirServicio, sDirDistritoCanton, sValConsumoKWH, sLecturaActual, sCliHorario,
                   sMesesPendientes, sMontEnergia, sMontoSubsidios, sMontoComercializacion, sMontoAlumPub, sTotServiElecAlumPub,
                   sTotValPendientes, sMontoContriBomberos, sMontoTasaRecoBasura, sTotValRecuaTerceros, sTotRubElectricos,
                   sMontoSubsidiosCocELectrica, sTotalAPagar, sMontoSubCalenAgua, sMontoSubTariElec, sMontoSubTarifaDignidad,
                   sCodigoError, sMensajeError, sTipoError;

            string sCedulaSocioBeneficiario = "", sNombreBeneficiario = "", sCodigoSocioBeneficiario = "", sTelefonoSocio = "", sEmailBeneficiario = "", sSocio = "";

            string sCodigoProductoTRXServicio, sCodigoTransaTRXServicio, sCodigoCoceptoTRXServicio,
                                  sCodigoProductoTRSComision, sCodigoTransaTRXComision, sCodigoConceptoTRXComision,
                                  sValorPorcentaje, sCuenNumeroCuenta, sCodigoConceptoIngreso, sValorComisionTRX,
                                  sCodigoProductoTRXEmpresaElec, sCodigoTransaTRXEmpresaElec, sCodigoConceptoTRXEmpresaElec,
                                  sIdentificacionEmpresaElectrica, sHoraRecaudacion;

            DatosCooperativa(out sNomCoop, out codigoError, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                msError = "DATOS EMPRESA : Ha ocurrido un problema al obtener datos empresa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = msError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = mensajeError
                });

                sRespuesta.CodigoError = codigoError;
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = etiqueta;

                empresaElectrica.sRespuesta = sRespuesta;
                return empresaElectrica;
            }

            DatosEmpresaElectrica(out codigoCaja, out codigoEmpresa, out codOficinaCajaInterna, out numeroGrupoSecuencial, out sPID, out codigoPais,
                                  out porcentajePago, out tipoPago, out codigoError, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                msError = "DATOS EMPRESA ELECTRICA: Ha ocurrido un problema al obtener datos empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = msError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = mensajeError
                });

                sRespuesta.CodigoError = codigoError;
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = etiqueta;

                empresaElectrica.sRespuesta = sRespuesta;
                return empresaElectrica;
            }

            sDatosEmpresaElectrica.sPorcentajePago = porcentajePago;
            sDatosEmpresaElectrica.sTipoPago = tipoPago;

            if (sCodigoSucursal.Length == 0)
            {
                sCodigoSucursal = "1";
            }

            if (sCodigoAgencia.Length == 0)
            {
                sCodigoAgencia = "1";
            }

            if (sCodContrato.Length != 0)
            {
                if (sCodContrato.Length == 12)
                {
                    string sAccID, sReference, sFormattedName, sCodCompany, sBussArea, sTotOpen, sTotOverdue;
                    string sErrType, sErrID, sErrNumber, sErrMessage, sErrLogNo, sErrLogMsgNo, sErrMsgV1, sErrMsgV2, sErrMsgV3, sErrMsgV4, sExceptionWS,
                           sErrParameter, sErrField, sErrSystem;
                    int sErrRow;
                    int sTimeOUT = 10;
                    DateTime sFecActual;

                    sFecActual = System.DateTime.Now;

                    try
                    {
                        Datos.ConsultPatidasAbiertas(sUser, sPassword, sNomCoop, sFecActual, codigoCaja, codigoEmpresa, sCodContrato, sTimeOUT,
                                                 out sAccID, out sReference, out sFormattedName, out sCodCompany, out sBussArea, out sTotOpen, out sTotOverdue,
                                                 out sErrType, out sErrID, out sErrNumber, out sErrMessage, out sErrLogNo, out sErrLogMsgNo, out sErrMsgV1,
                                                 out sErrMsgV2, out sErrMsgV3, out sErrMsgV4, out sErrParameter, out sErrRow, out sErrField, out sErrSystem, out sExceptionWS);
                    }
                    catch (Exception ex)
                    {

                        LogError.LogFile(new ExceptionParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_CENTRO_SUR",
                            Mensaje = "CONSULTAS EMPRESA ELÉCTRICA: Ocurrió un problema al intentar conectarse con empresa eléctrica.",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + sFecActual + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sCodContrato,
                            Ex = ex
                        });

                        empresaElectrica.sRespuesta = new clsRespuestasJSON
                        {
                            CodigoError = "1",
                            DescripcionError = "CONSULTAS EMPRESA ELÉCTRICA: Ocurrió un problema al intentar conectarse con empresa eléctrica.",
                            TipoError = ""
                        };
                        return empresaElectrica;
                    }
                    if (sExceptionWS.Length == 0)
                    {
                        if (sErrType == "")
                        {
                            try
                            {
                                DetalleUltimaFactura(sCodContrato, out sCuentaActivaEmpElec, out sNumMedidor, out sDirServicio, out sDirDistritoCanton,
                                                 out sValConsumoKWH, out sLecturaActual, out sCliHorario, out sMesesPendientes, out sMontEnergia,
                                                 out sMontoSubsidios, out sMontoComercializacion, out sMontoAlumPub, out sTotServiElecAlumPub,
                                                 out sTotValPendientes, out sMontoContriBomberos, out sMontoTasaRecoBasura, out sTotValRecuaTerceros,
                                                 out sTotRubElectricos, out sMontoSubsidiosCocELectrica, out sTotalAPagar, out sMontoSubCalenAgua, out sMontoSubTariElec,
                                                 out sMontoSubTarifaDignidad,
                                                 out sCodigoError, out sMensajeError, out sTipoError);
                            }
                            catch (Exception ex)
                            {
                                LogError.LogFile(new ExceptionParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_CENTRO_SUR",
                                    Mensaje = "DETALLE UTL FACT EMPRESA ELÉCTRICA: Ocurrió un problema al intentar conectarse con empresa eléctrica.",
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + sFecActual + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sCodContrato,
                                    Ex = ex
                                });

                                empresaElectrica.sRespuesta = new clsRespuestasJSON
                                {
                                    CodigoError = "1",
                                    DescripcionError = "DETALLE UTL FACT EMPRESA ELÉCTRICA: Ocurrió un problema al intentar conectarse con empresa eléctrica.",
                                    TipoError = ""
                                };
                                return empresaElectrica;
                            }

                            if (sMensajeError.Length == 0)
                            {
                                CargarDatosTransaAPP("1", out sCodigoProductoTRXServicio, out sCodigoTransaTRXServicio, out sCodigoCoceptoTRXServicio,
                                     out sCodigoProductoTRSComision, out sCodigoTransaTRXComision, out sCodigoConceptoTRXComision,
                                     out sValorPorcentaje, out sCuenNumeroCuenta, out sCodigoConceptoIngreso, out sValorComisionTRX,
                                     out sCodigoProductoTRXEmpresaElec, out sCodigoTransaTRXEmpresaElec, out sCodigoConceptoTRXEmpresaElec,
                                     out sIdentificacionEmpresaElectrica, out sHoraRecaudacion, out sCodigoError, out sMensajeError, out sTipoError);

                                if (sMensajeError.Length != 0)
                                {
                                    msError = "DATOS TRANSACCIÓN: Ha ocurrido un problema al obtener datos para la transacción.";
                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = "0",
                                        Forma = "WS_GENERAL",
                                        Mensaje = msError,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = sMensajeError
                                    });

                                    sRespuesta.CodigoError = sCodigoError;
                                    sRespuesta.DescripcionError = sMensajeError;
                                    sRespuesta.TipoError = sTipoError;

                                    empresaElectrica.sRespuesta = sRespuesta;
                                    return empresaElectrica;
                                }

                                sDatosSocioEmpresaElectrica.sAccID = sAccID;//
                                sDatosSocioEmpresaElectrica.sReference = sReference;
                                sDatosSocioEmpresaElectrica.sFormattedName = sFormattedName;
                                sDatosSocioEmpresaElectrica.sTotOpen = sTotOpen;
                                sDatosSocioEmpresaElectrica.sTotOverdue = sTotOverdue;
                                sDatosSocioEmpresaElectrica.sComision = sValorComisionTRX;

                                sDatosSocioEmpresaElectrica.sCodCompany = sCodCompany;//--
                                sDatosSocioEmpresaElectrica.sBussArea = sBussArea;//--
                                sDatosSocioEmpresaElectrica.sErrType = sErrType;
                                sDatosSocioEmpresaElectrica.sErrID = sErrID;
                                sDatosSocioEmpresaElectrica.sErrNumber = sErrNumber;
                                sDatosSocioEmpresaElectrica.sErrMessage = sErrMessage;
                                sDatosSocioEmpresaElectrica.sErrLogNo = sErrLogNo;
                                sDatosSocioEmpresaElectrica.sErrLogMsgNo = sErrLogMsgNo;
                                sDatosSocioEmpresaElectrica.sErrMsgV1 = sErrMsgV1;
                                sDatosSocioEmpresaElectrica.sErrMsgV2 = sErrMsgV2;
                                sDatosSocioEmpresaElectrica.sErrMsgV3 = sErrMsgV3;
                                sDatosSocioEmpresaElectrica.sErrMsgV4 = sErrMsgV4;
                                sDatosSocioEmpresaElectrica.sErrParameter = sErrParameter;
                                sDatosSocioEmpresaElectrica.sErrRow = sErrRow.ToString();
                                sDatosSocioEmpresaElectrica.sErrField = sErrField;
                                sDatosSocioEmpresaElectrica.sErrSystem = sErrSystem;

                                sDatosULTFactura.sCuentaActivaEmpElec = sCuentaActivaEmpElec;
                                sDatosULTFactura.sNumMedidor = sNumMedidor;
                                sDatosULTFactura.sDirServicio = sDirServicio;
                                sDatosULTFactura.sDirDistritoCanton = sDirDistritoCanton;
                                sDatosULTFactura.sValConsumoKWH = sValConsumoKWH;
                                sDatosULTFactura.sLecturaActual = sLecturaActual;
                                sDatosULTFactura.sCliHorario = sCliHorario;
                                sDatosULTFactura.sMesesPendientes = sMesesPendientes;
                                sDatosULTFactura.sMontEnergia = sMontEnergia;
                                sDatosULTFactura.sMontoSubsidios = sMontoSubsidios;
                                sDatosULTFactura.sMontoComercializacion = sMontoComercializacion;
                                sDatosULTFactura.sMontoAlumPub = sMontoAlumPub;
                                sDatosULTFactura.sTotServiElecAlumPub = sTotServiElecAlumPub;
                                sDatosULTFactura.sTotValPendientes = sTotValPendientes;
                                sDatosULTFactura.sMontoContriBomberos = sMontoContriBomberos;
                                sDatosULTFactura.sMontoTasaRecoBasura = sMontoTasaRecoBasura;
                                sDatosULTFactura.sTotValRecuaTerceros = sTotValRecuaTerceros;
                                sDatosULTFactura.sTotRubElectricos = sTotRubElectricos;
                                sDatosULTFactura.sTotalPagar = sTotalAPagar;
                                sDatosULTFactura.sMontoSubsidiosCocELectrica = sMontoSubsidiosCocELectrica;
                                sDatosULTFactura.sMontoSubCalenAgua = sMontoSubCalenAgua;
                                sDatosULTFactura.sMontoSubTariElec = sMontoSubTariElec;
                                sDatosULTFactura.sMontoSubTarifaDignidad = sMontoSubTarifaDignidad;


                                GuardarTransaRecuaPub(sCedulaSocio, sReference, sCodContrato, sCodigoSucursal, sCodigoAgencia, sCedulaSocioBeneficiario,
                                                      sTelefonoSocio, sNombreBeneficiario, sEmailBeneficiario, sCodigoSocioBeneficiario, sSocio,
                                                      out sCodigoError, out sMensajeError, out sTipoError);
                                if (sMensajeError.Length != 0)
                                {
                                    msError = "GRABAR TRANSACCION: Ha ocurrido un problema al grabar la transaccion.";
                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = "0",
                                        Forma = "WS_GENERAL",
                                        Mensaje = msError,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = sMensajeError
                                    });

                                    sRespuesta.CodigoError = sCodigoError;
                                    sRespuesta.DescripcionError = sMensajeError;
                                    sRespuesta.TipoError = sTipoError;

                                    empresaElectrica.sRespuesta = sRespuesta;
                                    return empresaElectrica;
                                }
                                else
                                {
                                    empresaElectrica.sDatosEmpresaElectrica = sDatosEmpresaElectrica;
                                    empresaElectrica.sDatoaUltimaFactura = sDatosULTFactura;
                                    empresaElectrica.sDatosConsulta = sDatosSocioEmpresaElectrica;

                                    sRespuesta.CodigoError = "0";
                                    sRespuesta.DescripcionError = "OK";
                                    sRespuesta.TipoError = "";

                                    empresaElectrica.sRespuesta = sRespuesta;
                                    return empresaElectrica;
                                }
                            }
                            else
                            {
                                msError = "DETALLE ULTIMA FACTURA: Ha ocurrido un problema al obtener detalle de ultima factura.";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_GENERAL",
                                    Mensaje = msError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sMensajeError
                                });

                                sRespuesta.CodigoError = sCodigoError;
                                sRespuesta.DescripcionError = sMensajeError;
                                sRespuesta.TipoError = sTipoError;

                                empresaElectrica.sRespuesta = sRespuesta;
                                return empresaElectrica;
                            }
                        }
                        else
                        {
                            msError = "sErrMessage: CONSULTA PARTIDAS ABIERTAS: Ha ocurrido un problema al obtener datos partidas abiertas.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = "0",
                                Forma = "WS_GENERAL",
                                Mensaje = msError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sErrMessage
                            });

                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = sErrMessage;
                            sRespuesta.TipoError = "ERROR DE INFORMACIÓN EMPRESA ELÉCTRICA";

                            empresaElectrica.sRespuesta = sRespuesta;
                            return empresaElectrica;
                        }
                    }
                    else
                    {
                        msError = "sExceptionWS: CONSULTA PARTIDAS ABIERTAS: Ha ocurrido un problema al obtener datos partidas abiertas.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL",
                            Mensaje = msError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sExceptionWS
                        });

                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sExceptionWS;
                        sRespuesta.TipoError = "EXCEPTION DE INFORMACIÓN EMPRESA ELÉCTRICA";

                        empresaElectrica.sRespuesta = sRespuesta;
                        return empresaElectrica;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "El Número Contrato Ingresado es incorrecto <br>" +
                                                  "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.";
                    sRespuesta.TipoError = "ERROR DE INFORMACIÓN";

                    empresaElectrica.sRespuesta = sRespuesta;
                    return empresaElectrica;
                }
            }
            else
            {
                sRespuesta.CodigoError = "2";
                sRespuesta.DescripcionError = "Tiene que Ingresar el Número de Contrato...";
                sRespuesta.TipoError = "ERROR DE INFORMACIÓN";

                empresaElectrica.sRespuesta = sRespuesta;
                return empresaElectrica;
            }
        }
        catch (Exception ex)
        {
            msError = "CONSULTA EMPRESA ELECTRICA: Ha ocurrido un problema al consultar datos empresa electrica.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = msError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES CUNSULTA EMMPRESA ELECTRICA";
            sRespuesta.DescripcionError = msError;

            empresaElectrica.sRespuesta = sRespuesta;
            return empresaElectrica;
        }

    }

    private void CargarCodigoId(string sCedula, out string sTipoId, out string sMensajeError, out string sError)
    {
        sTipoId = "";
        sMensajeError = "";
        sError = "";
        string sql = "";
        try
        {
            //sql = "select codigo_identificacion from socios where mcli_numero_id='" + sCedula + "'";
            sql = "select vs.codigo_identificacion from v_datos_socios vs where vs.mcli_numero_id='" + sCedula + "'";
            Conexion();
            DataSet ds = (new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                .CargarDatosSql(sql, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string sCodigoId = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString().ToUpper();
                    if (sCodigoId == "R")
                    {
                        sTipoId = "04";
                    }
                    else if (sCodigoId == "C")
                    {
                        sTipoId = "05";
                    }
                    else if (sCodigoId == "P")
                    {
                        sTipoId = "06";
                    }
                }
                else
                {
                    sMensajeError = "No existe el usuario con identificacion " + sCedula;
                }
            }
        }
        catch (Exception e)
        {
            sMensajeError = "" + e;
        }
    }

    private void GrabarAuditoriaCentroSur(AudiCentroSur audi)
    {
        try
        {
            string sPVError, sError;
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            coop.GrabarAuditoriaCentroSur(audi, out sPVError, out sError);
        }
        catch
        { }
    }


    public clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago GuardarRecaudacionEmpresaElectrica(string sPlataforma, string sNombreSocio, string sNumeroCuentaSocio,
                                                                                                           string sNumContrato, Decimal sMontoEfec, Decimal sValorComision, Decimal sMontoPagar,
                                                                                                           string sObservaciones, string sCodigoSucursal, string sCodigoAgencia,
                                                                                                           string sNombreMaquina, string sReference,

                                                                                                           string sCuentaActivaEmpElec, string sNumMedidor, string sDirServicio, string sDirDistritoCanton,
                                                                                                           Decimal sValConsumoKWH, Decimal sLecturaActual, string sCliHorario, Decimal sMesesPendientes,
                                                                                                           Decimal sMontEnergia, Decimal sMontoSubsidios, Decimal sMontoComercializacion, Decimal sMontoAlumPub,
                                                                                                           Decimal sTotServiElecAlumPub, Decimal sTotValPendientes, Decimal sMontoContriBomberos, Decimal sMontoTasaRecoBasura,
                                                                                                           Decimal sTotValRecuaTerceros, Decimal sTotRubElectricos, Decimal sMontoSubsidiosCocELectrica,
                                                                                                           Decimal sMontoSubCalenAgua, Decimal sMontoSubTariElec, Decimal sMontoSubTarifaDignidad,
                                                                                                           Decimal sTotalPagar,

                                                                                                           string sServicio)
    {
        /**
         * sTipoId: RUC=04; CEDULA=05; PASAPORTE=06; CONSUMIDOR FINAL=07; ID DEL EXTERIOR=08.
         */
        clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago sRespuestaPagoEmpresaElectrica = new clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago();
        string sNumPagoTransa, sSecuencia, sCodigoError, sMensajeError, sTipoError, codigoCaja, codigoEmpresa,
               codOficinaCajaInterna, numeroGrupoSecuencial, sPID, codigoPais, sTipoId, mensajeError;

        try
        {
            string sCedulaSocio = recursosJWT.ObtenerDatosJWT().Id;
            // Validacion cuenta socio
            var recursosSocios = new RecursosSocios();
            var ctaValida = recursosSocios.ValidarCuentaSocio(sNumeroCuentaSocio, "1", recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPV_Error);
            if (!ctaValida)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = sPV_Error;
                sRespuesta.TipoError = "ERROR DE INFORMACIÓN";

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            // validacion de valores negativos
            if (sMontoEfec < 0 || sValorComision < 0 || sMontoPagar < 0 || sTotalPagar < 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = "Los valores del pago no deben ser negativos";
                sRespuesta.TipoError = "ERROR DE INFORMACIÓN";

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            string sCodigoProductoTRXServicio, sCodigoTransaTRXServicio, sCodigoCoceptoTRXServicio,
                   sCodigoProductoTRSComision, sCodigoTransaTRXComision, sCodigoConceptoTRXComision,
                   sValorPorcentaje, sCuenNumeroCuenta, sCodigoConceptoIngreso, sValorComisionTRX,
                   sCodigoProductoTRXEmpresaElec, sCodigoTransaTRXEmpresaElec, sCodigoConceptoTRXEmpresaElec,
                   sIdentificacionEmpresaElectrica, sHoraRecaudacion;

            // Valida Numero contrato
            if (sNumContrato.Length == 0 || sNumContrato.Length != 12)
            {
                sRespuesta.CodigoError = "2";
                sRespuesta.DescripcionError = "El Número Contrato Ingresado es incorrecto <br>" +
                                              "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.";
                sRespuesta.TipoError = "ERROR DE INFORMACIÓN";

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            string sPVError, sError, TransaIden, sDevFecha, sDevNumeTransaccion, sDevConcepto;
            DateTime dFechaActual;

            string sNomCoop = "", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
            string GrupoIden = "", sNomBanco = "";
            string sUser = "", sPassword = "";
            string sDevFechaComi, sDevConceptoComi, sDevNumeTransaccionComi, sDevFechaComiEE, sDevConcepComiEE, sDevNumeTransaccionComiEE;
            string sCedulaSocioBeneficiario, sNombreBeneficiario, sCodigoSocioBeneficiario, sTelefonoSocio, sEmailBeneficiario, sSocio, sCierre;
            string porcentajePago, tipoPago;

            //****************OBTENCION TIPO DE IDENTIFICACION
            CargarCodigoId(sCedulaSocio, out sTipoId, out sPVError, out sError);
            if (sError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = "ERROR";

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }
            if (sPVError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                sRespuesta.CodigoError = "2";
                sRespuesta.DescripcionError = sPVError;
                sRespuesta.TipoError = "ERROR";

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }



            //***OBTENEMOS LOS DATOS DE CONFIGURACION CORRESPONDIENTE A LA TRANSACCION DEL SERVICIO Y LA COMISION
            CargarDatosTransaAPP("1", out sCodigoProductoTRXServicio, out sCodigoTransaTRXServicio, out sCodigoCoceptoTRXServicio,
                                 out sCodigoProductoTRSComision, out sCodigoTransaTRXComision, out sCodigoConceptoTRXComision,
                                 out sValorPorcentaje, out sCuenNumeroCuenta, out sCodigoConceptoIngreso, out sValorComisionTRX,
                                 out sCodigoProductoTRXEmpresaElec, out sCodigoTransaTRXEmpresaElec, out sCodigoConceptoTRXEmpresaElec,
                                 out sIdentificacionEmpresaElectrica, out sHoraRecaudacion, out sCodigoError, out sMensajeError, out sTipoError);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.TipoError = sTipoError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            //***GENERA LA SECUENCIA PARA LA TRANSACCION DE LA EMPRESA ELECTRICA
            GenSecuencia(out sSecuencia, out sCodigoError, out sMensajeError, out sTipoError);
            if (sMensajeError.Length == 0)
            {
                sNumPagoTransa = sSecuencia;
                sNumPagoTransa = sNumPagoTransa.PadLeft(12, '0');
            }
            else
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.TipoError = sTipoError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            //***OBTENEMOS LOS DATOS DE LA EMPRESA ELECTRICA
            DatosEmpresaElectrica(out codigoCaja, out codigoEmpresa, out codOficinaCajaInterna, out numeroGrupoSecuencial, out sPID, out codigoPais,
                                  out porcentajePago, out tipoPago, out sCodigoError, out sMensajeError, out sTipoError);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.TipoError = sTipoError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            //***VALIDAMOS EL HORARIO DE LA RECAUDACION****************
            ConsultaCierreCaja(System.DateTime.Now.ToString("dd/MM/yyyy"), out sCierre, out sCodigoError, out sMensajeError, out sTipoError);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.TipoError = sTipoError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }

            if (sCierre == "S")
            {
                dFechaActual = System.DateTime.Now.AddDays(1);
                TransaIden = sPID + "-" + codOficinaCajaInterna + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + "-" + sNumPagoTransa;
                GrupoIden = codOficinaCajaInterna + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + numeroGrupoSecuencial;
            }
            else
            {
                TransaIden = sPID + "-" + codOficinaCajaInterna + "-" + System.DateTime.Now.Year.ToString() + System.DateTime.Now.ToString("MM") + System.DateTime.Now.ToString("dd") + "-" + sNumPagoTransa;
                dFechaActual = System.DateTime.Now;
                GrupoIden = codOficinaCajaInterna + "-" + System.DateTime.Now.Year.ToString() + System.DateTime.Now.ToString("MM") + System.DateTime.Now.ToString("dd") + numeroGrupoSecuencial;
            }

            //************************************DATOS PARA EL ENVIO DE LA INFORMACION AL WEB SERVICES DE LA EMPRESA ELECTRICA********************
            sVariables(out sUser, out sPassword);

            DatosCooperativa(out sNomCoop, out sCodigoError, out sMensajeError, out sTipoError);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.TipoError = sTipoError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }


            //***CARGAMOS LOS DATOS DEL BENEFICIARIO
            DatosBeneficiario(sCedulaSocio, out sCedulaSocioBeneficiario, out sNombreBeneficiario,
                              out sCodigoSocioBeneficiario, out sTelefonoSocio, out sEmailBeneficiario,
                              out sSocio, out sCodigoError, out sMensajeError, out sTipoError);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.DescripcionError = sMensajeError;
                sRespuesta.TipoError = sTipoError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }
            else
            {
                if (sCedulaSocioBeneficiario.Length == 0 || sCodigoSocioBeneficiario.Length == 0 || sSocio.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = "No se puede realizar el pago debido a que no se ha podido recupera información adicional del socio...";
                    sRespuesta.TipoError = "ERROR : DATOS SOCIO EM.ELEC.";

                    sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                    return sRespuestaPagoEmpresaElectrica;
                }
            }


            if (sCodigoSucursal.Length == 0)
            {
                //*************OBTENEMOS EL CODIGO DE AL SUCURSAL DEL SOCIO****
                sSucursalSocio(sCedulaSocio, out sCodigoSucursal, out sCodigoError, out sMensajeError, out sTipoError);
                if (sMensajeError.Length != 0)
                {
                    mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sMensajeError
                    });

                    sRespuesta.CodigoError = sCodigoError;
                    sRespuesta.DescripcionError = sMensajeError;
                    sRespuesta.TipoError = sTipoError;

                    sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                    return sRespuestaPagoEmpresaElectrica;
                }
            }

            if (sCodigoAgencia.Length == 0)
            {
                sCodigoAgencia = "1";
            }

            Socio socio = new RecursosSocios().ObtenerDatosSocio(recursosJWT.ObtenerDatosJWT().CodigoSocio);

            Decimal sTotPagarRubElecTerceros = sTotalPagar + sValorComision;
            int sTimeOut = 10;
            string sExceptionWS = "";
            try
            {
                Conexion();
                clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                if (coop.GuardarRecaudacion(sTipoId, "1", "1", "1", sCodigoSucursal, sCodigoAgencia, sCodigoProductoTRXServicio, sCodigoTransaTRXServicio, sCodigoCoceptoTRXServicio, "", sNumeroCuentaSocio,
                                            sCedulaSocio, sNumPagoTransa, sMontoEfec, "0", "Servicio-" + "Nom:" + sNombreSocio + "-NumCon:" + sNumContrato + "-IDTransa:" + TransaIden + "-Plataforma:" + sPlataforma,
                                            sNombreMaquina, "3", null, "0", "N", "", "", "0", out sDevNumeTransaccion,

                                            //*****************DATOS PARA GUARDAR LA COMISION*********************
                                            sCodigoProductoTRSComision, sCodigoTransaTRXComision, sCodigoConceptoTRXComision, "Comision-" + "Nom:" + sNombreSocio + "-NumCon:" + sNumContrato + "-IDTransa:" + TransaIden + "-Plataforma:" + sPlataforma,
                                            out sDevFechaComi, out sDevConceptoComi, out sDevNumeTransaccionComi,
                                            //************************************************************************************

                                            //******************DATOS PARA GUARDAR RECAUDACION PUBLICA SRP**************************
                                            "GRABAR", sReference, sNumContrato, "1", sMontoPagar, sValorComision, sValorPorcentaje, "R", "EFECTIVO", TransaIden,
                                            sObservaciones, "N", "", "0", "", "", "", sCuenNumeroCuenta, sCodigoConceptoIngreso, sReference, sNombreSocio,
                                            sMontoEfec, "0", GrupoIden, sPlataforma, sCuentaActivaEmpElec, sNumMedidor, sDirServicio, sDirDistritoCanton,
                                            sValConsumoKWH, sLecturaActual, sCliHorario, sMesesPendientes, sMontEnergia, sMontoSubsidios, sMontoComercializacion,
                                            sMontoAlumPub, sTotServiElecAlumPub, sTotValPendientes, sMontoContriBomberos, sMontoTasaRecoBasura, sTotValRecuaTerceros,
                                            sTotRubElectricos, sTotPagarRubElecTerceros, sMontoSubsidiosCocELectrica, sMontoSubCalenAgua, sMontoSubTariElec,
                                            sMontoSubTarifaDignidad, sCedulaSocioBeneficiario, sTelefonoSocio, sNombreBeneficiario, sEmailBeneficiario,
                                            sCodigoSocioBeneficiario, sSocio,
                                            //****************************************************************************************************

                                            //*****************************DATOS PAGO EN EFECTIVO EMPRESA ELECTRICA**********************************
                                            sUser, sPassword, sNomCoop, dFechaActual, codigoCaja, codigoEmpresa, GrupoIden, TransaIden, Convert.ToDecimal(sMontoEfec), "USD",
                                            "WEB", sNumContrato, sTimeOut, out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no,
                                            out Message_v1, out Message_v2, out Message_v3, out Message_v4, out Parametro, out sROW, out Field, out Sistema, out sExceptionWS,
                                            //****************************************************************************************************

                                            //**************************DATOS PAGO EN CHEQUE EMPRESA ELECTRICA***********************************************
                                            "", sNomBanco, "", "",
                                            //*******************************************************************************************


                                            //***********************DATOS PARA LA ELIMINACION Y ANULACION DE LA TRANSACCION*****************
                                            "0",
                                            //*****************************************************************************************

                                            //***************************PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                            null, "0", sNombreSocio, sCedulaSocio,

                                            //***************************PARAMETROS PARA LA N/C EN LA EMPRESA ELECTRICA****************************
                                            sCodigoProductoTRXEmpresaElec, sCodigoTransaTRXEmpresaElec, sCodigoConceptoTRXEmpresaElec, sCuenNumeroCuenta, sIdentificacionEmpresaElectrica,
                                            "N/C-EmpresaElectrica-" + "Nom:" + sNombreSocio + "-NumCon:" + sNumContrato + "-IDTransa:" + TransaIden + "-Plataforma:" + sPlataforma,
                                            out sDevFechaComiEE, out sDevConcepComiEE, out sDevNumeTransaccionComiEE,


                                            //***************PARAMETROS AUDITORIA********************
                                            sServicio, sPlataforma, decimal.Parse(recursosJWT.ObtenerDatosJWT().CodigoSocio), decimal.Parse(sNumeroCuentaSocio), 1,

                                            //*************PARAMETROS PARA ENVO MAIL/SMS*********************

                                            socio.Email, socio.Nombres + " " + socio.Apellidos, socio.Id, socio.Celular, sTotalPagar,

                                            out sPVError, out sDevFecha, out sDevConcepto, out sError))
                {
                    if (sExceptionWS.Length == 0)
                    {
                        if (sPVError.Length == 0)
                        {
                            Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                            if (Tipo == "S")
                            {
                                //envio se hace por base
                                //coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                //coop.EnviarComprobante(TransaIden, sCodigoSocio.ToString(), "1", out sPVError, out sError);


                                sRespuestaPagoEmpresaElectrica.sCodigoTransaServicio = sDevNumeTransaccion;
                                sRespuestaPagoEmpresaElectrica.sFechaTransaServicio = sDevFecha;
                                sRespuestaPagoEmpresaElectrica.sConceptoTransaServicio = sDevConcepto;

                                sRespuestaPagoEmpresaElectrica.sCodigoTransaComision = sDevNumeTransaccionComi;
                                sRespuestaPagoEmpresaElectrica.sFechaTransaComision = sDevFechaComi;
                                sRespuestaPagoEmpresaElectrica.sConceptoTransaComision = sDevConceptoComi;

                                sRespuestaPagoEmpresaElectrica.sCodigoTransaEE = sDevNumeTransaccionComiEE;
                                sRespuestaPagoEmpresaElectrica.sFechaTransaEE = sDevFechaComiEE;
                                sRespuestaPagoEmpresaElectrica.sConceptoTransaEE = sDevConcepComiEE;

                                sRespuestaPagoEmpresaElectrica.sMensajeEmpresaElectrica = Mensaje;

                                sRespuesta.CodigoError = "0";
                                sRespuesta.DescripcionError = "OK";
                                sRespuesta.TipoError = "";

                                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                                return sRespuestaPagoEmpresaElectrica;
                            }
                            else
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "0",
                                    Forma = "WS_GENERAL",
                                    Mensaje = "CENTRO SUR RETORNA TIPO: " + Tipo,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + DateTime.Now.ToString() + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sNumContrato,
                                    Error = Mensaje
                                });
                                sRespuesta.CodigoError = "2";
                                sRespuesta.DescripcionError = Mensaje;
                                sRespuesta.TipoError = "MENSAJE EMPRESA ELECTRICA : GUARDAR RECAUDACION";

                                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                                return sRespuestaPagoEmpresaElectrica;
                            }
                        }
                        else
                        {
                            mensajeError = "sPVError GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = "0",
                                Forma = "WS_GENERAL",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + DateTime.Now.ToString() + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sNumContrato,
                                Error = sPVError
                            });

                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = sPVError;
                            sRespuesta.TipoError = "MENSAJE BD: GUARDAR RECAUDACION";

                            sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                            return sRespuestaPagoEmpresaElectrica;
                        }
                    }
                    else
                    {
                        mensajeError = "sExceptionWS GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + DateTime.Now.ToString() + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sNumContrato,
                            Error = sExceptionWS
                        });

                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sExceptionWS;
                        sRespuesta.TipoError = "Exceptions: GUARDAR RECAUDACION";

                        sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                        return sRespuestaPagoEmpresaElectrica;
                    }
                }
                else
                {
                    mensajeError = "sError GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + DateTime.Now.ToString() + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sNumContrato,
                        Error = sError
                    });

                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = mensajeError;
                    sRespuesta.TipoError = "ERROR : GUARDAR RECAUDACION";

                    sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                    return sRespuestaPagoEmpresaElectrica;
                }
            }
            catch (Exception ex)
            {
                mensajeError = "GRABAR PAGO EMPRESA ELECTRICA Exception: Ha ocurrido un problema al realizar pago empresa electrica.";
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Params = "sUser:" + sUser + " sPassword:" + sPassword + " sNomCoop:" + sNomCoop + " FecActual:" + DateTime.Now.ToString() + " CodigoCaja:" + codigoCaja + "CodigoEmpresa:" + codigoEmpresa + " sCodContrato:" + sNumContrato,
                    Ex = ex
                });

                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "ERROR WEB SERVICES : GUARDAR RECAUDACIÓN";
                sRespuesta.DescripcionError = mensajeError;

                sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
                return sRespuestaPagoEmpresaElectrica;
            }
        }

        catch (Exception ex)
        {
            mensajeError = "GRABAR PAGO EMPRESA ELECTRICA Exception: Ha ocurrido un problema al realizar pago empresa electrica.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES : GUARDAR RECAUDACIÓN";
            sRespuesta.DescripcionError = mensajeError;

            sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
            return sRespuestaPagoEmpresaElectrica;
        }
    }

    /* public clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago AnularRecaudacionEmpresaElectrica(string sNumPagoTransa) {
		 clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago sRespuestaPagoEmpresaElectrica = new clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago();
		 string sUser = "", sPassword = "";
		 string sNomCoop = "", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
		 string GrupoIden = "", sNomBanco = "";
		 string sDevFechaComi, sDevConceptoComi, sDevNumeTransaccionComi, sDevFechaComiEE, sDevConcepComiEE, sDevNumeTransaccionComiEE;
		 string sCedulaSocioBeneficiario, sNombreBeneficiario, sCodigoSocioBeneficiario, sTelefonoSocio, sEmailBeneficiario, sSocio, sCierre;
		 string porcentajePago, tipoPago;
		 string sSecuencia, sCodigoError, sMensajeError, sTipoError, codigoCaja, codigoEmpresa,
			  codOficinaCajaInterna, numeroGrupoSecuencial, sPID, codigoPais, sTipoId, mensajeError;
		 string sPVError, sError, TransaIden, sDevFecha, sDevNumeTransaccion, sDevConcepto;
		 DateTime dFechaActual;

		 sVariables(out sUser, out sPassword);
		 Conexion();
		 clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);    
		 clsEmpresaElectrica Datos = new clsEmpresaElectrica();

		 DatosEmpresaElectrica(out codigoCaja, out codigoEmpresa, out codOficinaCajaInterna, out numeroGrupoSecuencial, out sPID, out codigoPais,
								  out porcentajePago, out tipoPago, out sCodigoError, out sMensajeError, out sTipoError);
		 if (sMensajeError.Length != 0)
		 {
			 mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
			 LogError.LogFile(new ErrorParams
			 {
				 CodigoSocio = "0",
				 Forma = "WS_GENERAL",
				 Mensaje = mensajeError,
				 IdDispositivo = "APP",
				 Plataforma = "APP",
				 Error = sMensajeError
			 });

			 sRespuesta.CodigoError = sCodigoError;
			 sRespuesta.DescripcionError = sMensajeError;
			 sRespuesta.TipoError = sTipoError;

			 sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
			 return sRespuestaPagoEmpresaElectrica;
		 }

		 DatosCooperativa(out sNomCoop, out sCodigoError, out sMensajeError, out sTipoError);
		 if (sMensajeError.Length != 0)
		 {
			 mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
			 LogError.LogFile(new ErrorParams
			 {
				 CodigoSocio = "0",
				 Forma = "WS_GENERAL",
				 Mensaje = mensajeError,
				 IdDispositivo = "APP",
				 Plataforma = "APP",
				 Error = sMensajeError
			 });

			 sRespuesta.CodigoError = sCodigoError;
			 sRespuesta.DescripcionError = sMensajeError;
			 sRespuesta.TipoError = sTipoError;

			 sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
			 return sRespuestaPagoEmpresaElectrica;
		 }

		 ConsultaCierreCaja(System.DateTime.Now.ToString("dd/MM/yyyy"), out sCierre, out sCodigoError, out sMensajeError, out sTipoError);
		 if (sMensajeError.Length != 0)
		 {
			 mensajeError = "GRABAR PAGO EMPRESA ELECTRICA: Ha ocurrido un problema al realizar pago empresa electrica.";
			 LogError.LogFile(new ErrorParams
			 {
				 CodigoSocio = "0",
				 Forma = "WS_GENERAL",
				 Mensaje = mensajeError,
				 IdDispositivo = "APP",
				 Plataforma = "APP",
				 Error = sMensajeError
			 });

			 sRespuesta.CodigoError = sCodigoError;
			 sRespuesta.DescripcionError = sMensajeError;
			 sRespuesta.TipoError = sTipoError;

			 sRespuestaPagoEmpresaElectrica.sRespuesta = sRespuesta;
			 return sRespuestaPagoEmpresaElectrica;
		 }

		 if (sCierre == "S")
		 {
			 dFechaActual = System.DateTime.Now.AddDays(1);
			 TransaIden = sPID + "-" + codOficinaCajaInterna + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + "-" + sNumPagoTransa;
			 GrupoIden = codOficinaCajaInterna + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + numeroGrupoSecuencial;
		 }
		 else
		 {
			 TransaIden = sPID + "-" + codOficinaCajaInterna + "-" + System.DateTime.Now.Year.ToString() + System.DateTime.Now.ToString("MM") + System.DateTime.Now.ToString("dd") + "-" + sNumPagoTransa;
			 dFechaActual = System.DateTime.Now;
			 GrupoIden = codOficinaCajaInterna + "-" + System.DateTime.Now.Year.ToString() + System.DateTime.Now.ToString("MM") + System.DateTime.Now.ToString("dd") + numeroGrupoSecuencial;
		 }
		 Datos.AnulaPago(sUser, sPassword, sNomCoop, dFechaActual, codigoCaja,codigoEmpresa, TransaIden,dFechaActual, out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no,
										 out Message_v1, out Message_v2, out Message_v3, out Message_v4, out Parametro, out sROW, out Field, out Sistema);
	 }*/

    /*
     * METODOS PARA MANTENIMIENTO Y CONSULTA DE FAVORITOS DE PAGOS
     * 
     */
    public clsRespuestasJSON MantenimientoFavoritos(string sCodSocio, string sCodProd, string sNumRef, string sDescripcion, string sOpcion)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;

        try
        {
            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool r = trans.mantenimientoFavoritos(sCodSocio, sCodProd, sNumRef, sDescripcion, sOpcion, out sPVError, out sError);

            if (r && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "SIN ERRORES";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al procesar favoritos.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = sCodSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = sPVError;
                    sRespuesta.TipoError = "ERROR DE INFORMACION";

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al procesar favoritos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = mensajeError;
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";

                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al procesar favoritos.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }
    public clsFavoritosJSON ListaFavoritos(string sCodSocio, string sCodProducto)
    {
        clsFavoritosJSON resultFavoritos = new clsFavoritosJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<Favoritos> favoritos = new List<Favoritos>();
        string sError, mensajeError;

        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.obtenerFavoritos(sCodSocio, sCodProducto, out sError);

            if (sError.Length == 0)
            {

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "SIN ERRORES";
                sRespuesta.DescripcionError = "";

                resultFavoritos.sRespuesta = sRespuesta;

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    favoritos.Add(new Favoritos()
                    {
                        CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                        NumeroReferencia = ds.Tables[0].Rows[i]["NUMERO_REFERENCIA"].ToString(),
                        Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                    });
                }

                resultFavoritos.listaFavoritos = favoritos;
                return resultFavoritos;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener favoritos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                resultFavoritos.sRespuesta = sRespuesta;
                resultFavoritos.listaFavoritos = null;
                return resultFavoritos;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener favoritos.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            resultFavoritos.sRespuesta = sRespuesta;
            resultFavoritos.listaFavoritos = null;
            return resultFavoritos;
        }
    }

    /***********************************************************************
     ****************************** AHORRO MOVIL****************************
     ***********************************************************************/

    /*
     * Grabar contrato ahorro movil
     */
    public clsSmartJSON<string> GrabarContratoAhorroMovil(string sCodSucursal,
                                     string sCodSocio,
                                     string sCodProducto,
                                     string sNumCuenta,
                                     string sCapital,
                                     string sDiasPlazo,
                                     string sHost,
                                     string sPlataforma,
                                     string sObservaciones,
                                     string sContratoGenerado,
                                     string sFechaVencimiento)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string sCodAhorroMovil = "", mensajeError;

        var respuesta = new clsSmartJSON<string>();

        try
        {
            Conexion();
            bool grabar = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GrabarContratoAhorroMovil(
                "1",
                sCodSucursal,
                "1",
                "3", // actividad financiera: Ahorro movil
                "1",
                codSocio,
                sCodProducto,
                numCuenta,
                sCapital,
                sDiasPlazo,
                "0",
                "N",
                sHost,
                sPlataforma,
                "0",
                sObservaciones,
                sFechaVencimiento,
                out sCodAhorroMovil,
                out sPVError,
                out sError
            );

            if (grabar && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    string sEtiqueta = "";
                    Conexion();
                    clsDocumentosAhorroSmart ahorroSmart = new clsDocumentosAhorroSmart();


                    respuesta = new clsSmartJSON<string>()
                    {
                        sPayload = null,
                        sRespuesta = new clsRespuestasJSON
                        {
                            CodigoError = "0",
                            DescripcionError = "Ahorro Smart realizado exitosamente.",
                            TipoError = ""
                        }
                    };

                    //ahorroSmart.GenerarNewContratoAhorroSmart(codSocio, sCodAhorroMovil, sContratoGenerado, out sEtiqueta, out sPVError);
                    var respuestaError = new clsRespuestasJSON();
                    string documentoFirmado = "";
                    ahorroSmart.GenerarDocumentoQr(codSocio, sCodAhorroMovil, sContratoGenerado, sHost, out documentoFirmado, out respuestaError);
                    
                    respuesta.sRespuesta = respuestaError;
                    if (respuesta.sRespuesta.CodigoError != "0")
                    {
                       
                        respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                        {
                            CodigoSocio = codSocio.ToString(),
                            IdDispositivo = sHost,
                            Plataforma = sPlataforma,
                            Error = respuesta.sRespuesta.CodigoError,
                            Mensaje = "[Error Fondo Smart] Ha ocurrido un error al generar el documento",
                            Forma = "AHORRO SMART"
                        });
                        return respuesta;
                    }



                    if (sPVError.Length != 0)
                    {
                        AuditoriaErrores.GrabarMensajeErrorDPF(codSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "sPVError: GENERAR AHORRO SMART",
                        sPVError, sHost, sPlataforma);

                        respuesta.sRespuesta.CodigoError = "3";
                        respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el ahorro smart.";
                        respuesta.sRespuesta.TipoError = "";

                        return respuesta;
                    }

                    respuesta.sPayload = documentoFirmado + "||";
                    respuesta.sRespuesta.CodigoError = "0";
                    respuesta.sRespuesta.DescripcionError = sCodAhorroMovil;
                    respuesta.sRespuesta.TipoError = "";

                    return respuesta;
                }

                AuditoriaErrores.GrabarMensajeErrorDPF(codSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "sPVError: GENERAR AHORRO SMART",
                sPVError, sHost, sPlataforma);

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el ahorro smart.";
                respuesta.sRespuesta.TipoError = "ERROR DE INFORMACION";

                return respuesta;
            }

            AuditoriaErrores.GrabarMensajeErrorDPF(codSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "sError: GENERAR AHORRO SMART",
            sError, sHost, sPlataforma);

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el ahorro smart.";

            return respuesta;
        }
        catch (Exception e)
        {
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el ahorro smart.";

            AuditoriaErrores.GrabarMensajeErrorDPF(codSocio, AuditoriaErrores.FormasSMART.AHORRO_SMART, "sError: GENERAR AHORRO SMART",
            e.Message, sHost, sPlataforma);

            return respuesta;
        }
    }

    /*
     * Precancelar contrato ahorro movil
     */
    public clsRespuestasJSON PrecancelarContratoAhorroMovil(string sCodigoAhorroMovil, string sPlataforma, string sTerminal)
    {
        string mensajeError;
        try
        {
            Conexion();
            bool precancelar = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).PrecancelarContratoAhorroMovil(sCodigoAhorroMovil, sPlataforma.ToUpper(), sTerminal.ToUpper(), out sPVError, out sError);
            if (precancelar && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    return new clsRespuestasJSON()
                    {
                        CodigoError = "0",
                        TipoError = "",
                        DescripcionError = ""
                    };
                }

                mensajeError = "sPVError : Ha ocurrido un problema al precancelar ahorro smart.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = sTerminal,
                    Plataforma = sPlataforma,
                    Error = sPVError
                });

                return new clsRespuestasJSON()
                {
                    CodigoError = "2",
                    TipoError = "ERROR DE INFORMACION",
                    DescripcionError = sPVError
                };
            }

            mensajeError = "sError : Ha ocurrido un problema al precancelar ahorro smart.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = sTerminal,
                Plataforma = sPlataforma,
                Error = sError
            });

            return new clsRespuestasJSON()
            {
                CodigoError = "1",
                TipoError = "ERROR DE BASE DE DATOS",
                DescripcionError = mensajeError
            };
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al precancelar ahorro smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = sTerminal,
                Plataforma = sPlataforma,
                Ex = e
            });

            return new clsRespuestasJSON()
            {
                CodigoError = "3",
                TipoError = "ERROR DE WEB SERVICE",
                DescripcionError = mensajeError
            };
        }
    }

    /*
     * Parametros ahorro movil
     */
    public clsParametrosAhorroMovil ObtenerParametrosAM(string sCodigoProducto, string sCapital)
    {
        // string capital = clsEncriptacion.DecryptStringAES(sCapital);
        string mensajeError;
        try
        {
            Conexion();
            DataSet ds = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).obtenerParametrosAhorroMovil(sCodigoProducto, sCapital, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    return new clsParametrosAhorroMovil()
                    {
                        DiasPlazo = ds.Tables[0].Rows[0]["DIAS_PLAZO"].ToString(),
                        TasaInteres = ds.Tables[0].Rows[0]["TASA_INTERES"].ToString(),
                        BaseCalculo = ds.Tables[0].Rows[0]["BASE_CALCULO"].ToString(),
                        InteresPorGanar = Convert.ToDecimal(ds.Tables[0].Rows[0]["INTERES_POR_GANAR"].ToString()).ToString("#####0.00"),
                        FechaVencimiento = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString()).ToString("dd/MM/yyyy"),
                        sRespuesta = new clsRespuestasJSON()
                        {
                            CodigoError = "0",
                            TipoError = "",
                            DescripcionError = ""
                        }
                    };
                }

                mensajeError = "sPVError : Ha ocurrido un problema al obtener parametros ahorro smart.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                return new clsParametrosAhorroMovil()
                {
                    sRespuesta = new clsRespuestasJSON()
                    {
                        CodigoError = "2",
                        TipoError = "ERROR DE INFORMACION",
                        DescripcionError = "" + sPVError
                    }
                };
            }

            mensajeError = "sError : Ha ocurrido un problema al obtener parametros ahorro smart.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            return new clsParametrosAhorroMovil()
            {
                sRespuesta = new clsRespuestasJSON()
                {
                    CodigoError = "1",
                    TipoError = "ERROR DE BASE DE DATOS",
                    DescripcionError = mensajeError
                }
            };
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener parametros ahorro smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            return new clsParametrosAhorroMovil()
            {
                sRespuesta = new clsRespuestasJSON()
                {
                    CodigoError = "3",
                    TipoError = "ERROR DE WEB SERVICE",
                    DescripcionError = mensajeError
                }
            };
        }
    }

    //*************************ESTADO PUNTUACION
    public EstadoPuntuacion EstadoPuntuacion(string CodigoSocio, string FechaInicio, string FechaFin)
    {
        List<clsEstadoPuntuacion> estados = new List<clsEstadoPuntuacion>();
        EstadoPuntuacion estado = new EstadoPuntuacion();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sCodigoSocio = clsEncriptacion.DecryptStringAES(CodigoSocio);
        string mensajeError;

        try
        {
            Conexion();
            DataSet ds = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).EstadoCuentaAhorroSmart("1", sCodigoSocio, FechaInicio, FechaFin, out sError);

            if (sError.Trim().Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";
                estado.sRespuesta = sRespuesta;

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    estados.Add(new clsEstadoPuntuacion()
                    {
                        FechaTransaccion = Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_TRANSA"].ToString()).ToString("dd/MM/yyyy"),
                        CodigoIncentObsequio = ds.Tables[1].Rows[i]["CODIGO_INCENT_OBSEQUIO"].ToString(),
                        DescripcionIncentObsequio = ds.Tables[1].Rows[i]["DESC_INCENT_OBSEQUIO"].ToString(),
                        Ingreso = ds.Tables[1].Rows[i]["INGRESOS"].ToString(),
                        Egreso = ds.Tables[1].Rows[i]["EGRESOS"].ToString(),
                        SaldoTransa = ds.Tables[1].Rows[i]["SALDO_TRANSA"].ToString(),
                        Comprobante = ds.Tables[1].Rows[i]["COMPROBANTE"].ToString(),
                        Observaciones = ds.Tables[1].Rows[i]["OBSERVACIONES"].ToString(),
                        FechaSistema = Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_SISTEMA"].ToString()).ToString("dd/MM/yyyy"),
                        NumMoviemiento = ds.Tables[1].Rows[i]["NUM_MOVIMIENTO"].ToString()
                    });
                }

                estado.estados = estados;
                return estado;
            }

            mensajeError = "sError : Ha ocurrido un problema al verificar estado puntuacion.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            sRespuesta.DescripcionError = mensajeError;

            estado.sRespuesta = sRespuesta;
            return estado;
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al verificar estado puntuacion.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            estado.sRespuesta = sRespuesta;
            return estado;
        }
    }

    //*************************DETALLE ESTADO PUNTOS
    public EstadoPuntuacion DetallePuntuacion(string CodigoSocio, string Fecha)
    {
        List<clsDetallePuntuacion> detalle = new List<clsDetallePuntuacion>();
        EstadoPuntuacion estado = new EstadoPuntuacion();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sCodigoSocio = clsEncriptacion.DecryptStringAES(CodigoSocio);
        string mensajeError;

        try
        {
            Conexion();
            DataSet ds = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).DetallePuntuacion(sCodigoSocio, Fecha, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";
                    estado.sRespuesta = sRespuesta;

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        detalle.Add(new clsDetallePuntuacion()
                        {
                            Valor = string.Format("{0:0.00}", Convert.ToDecimal(ds.Tables[0].Rows[i]["VALOR"].ToString())).Replace(",", "."),
                            Servicio = ds.Tables[0].Rows[i]["SERVICIO"].ToString(),
                            Plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString(),
                            Fecha = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_SISTEMA"].ToString()).ToString("dd/MM/yyyy")
                        });
                    }

                    estado.detallePorEstado = detalle;
                    return estado;
                }

                mensajeError = "sPVError : Ha ocurrido un problema al obtener detalle puntuacion.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                sRespuesta.CodigoError = "2";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                sRespuesta.DescripcionError = sPVError;

                estado.sRespuesta = sRespuesta;
                return estado;
            }

            mensajeError = "sError : Ha ocurrido un problema al obtener detalle puntuacion.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            sRespuesta.DescripcionError = mensajeError;

            estado.sRespuesta = sRespuesta;
            return estado;
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener detalle puntuacion.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            estado.sRespuesta = sRespuesta;
            return estado;
        }
    }
    //*************************DETALLE PUNTOS EGRESOS
    DetallePuntosEgreso IService.DetallePuntosEgreso(string CodigoSocio, string CodigoMovimiento, string Fecha)
    {
        List<DetalleEgreso> detalle = new List<DetalleEgreso>();
        DetallePuntosEgreso estado = new DetallePuntosEgreso();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sCodigoSocio = clsEncriptacion.DecryptStringAES(CodigoSocio);
        string mensajeError;
        try
        {

            Conexion();
            clsConsultas clsdb = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.DetallePuntosEgreso(sCodigoSocio, CodigoMovimiento, Fecha, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";
                    estado.sRespuesta = sRespuesta;

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        detalle.Add(new DetalleEgreso()
                        {
                            fechatransa = ds.Tables[0].Rows[i]["FECHA_TRANSA"].ToString(),
                            codigomovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString(),
                            total = ds.Tables[0].Rows[i]["TOTAL_TRANSACCION"].ToString(),
                            fechaentrega = ds.Tables[0].Rows[i]["FECHA_ENTREGA"].ToString(),
                            descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            caracteristica = ds.Tables[0].Rows[i]["CARACTERISTICA"].ToString()
                        });
                    }

                    estado.egresos = detalle;
                    return estado;
                }
            }

            mensajeError = "sError : Ha ocurrido un problema al obtener detalle puntuacion.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            sRespuesta.DescripcionError = mensajeError;

            estado.sRespuesta = sRespuesta;
            return estado;
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener detalle canje de punto";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR DE WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            estado.sRespuesta = sRespuesta;
            return estado;
        }

    }

    public Stream ObtenerComprobantePdfBytes(string codigoContrato, string tipo, string fecha)
    {
        try
        {
            if (codigoContrato == null || codigoContrato.Length > 50)
            {
                throw new Exception("Número de contrato no válido.");
            }

            log.Info(codigoContrato);
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "CentroSur_" + DateTime.Now.Ticks + ".pdf");
            byte[] pdfBytes = ComprobanteServiciosPDF.generatePdf(codigoContrato, fecha, tipo);
            return new MemoryStream(pdfBytes);
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public Stream ObtenerComprobantePdfFacilitoBytes(string codigoContrato, string secuencial, string tipo)
    {
        try
        {
            if (codigoContrato == null || codigoContrato.Length > 50)
            {
                throw new Exception("Número de contrato no válido.");
            }

            log.Info(codigoContrato);
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "Emov_" + DateTime.Now.Ticks + ".pdf");
            byte[] pdfBytes = ComprobanteFacilitoPDF.generatePdf(codigoContrato, secuencial, tipo);
            return new MemoryStream(pdfBytes);
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public Stream ObtenerComprobantePdfBaniosBytes(string cuenta, string fecha)
    {
        try
        {
            if (fecha == null || cuenta.Length > 50)
            {
                throw new Exception("Número de contrato no válido.");
            }

            log.Info(cuenta);
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "Emov_" + DateTime.Now.Ticks + ".pdf");
            byte[] pdfBytes = ComprobanteAguaBaniosPDF.generatePdfBanios(cuenta, fecha);
            return new MemoryStream(pdfBytes);
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }


    //transacciones masivas internas
    public clsRespuestaGrabaTransInt GrabarTransIntMasiva(string jsonBeneficiario,
                                                    string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                    string sTranSubtipo, string sSerId, string sSerNombre,
                                                    string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                                    string sErrorDescripcion,
                                                    string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                    string sCliCodigoCore, string sInOut, string sTipoTransferencia,
                                                    string sCodLista)
    {
        clsRespuestaGrabaTransInt RespuestaGrabaTrans = new clsRespuestaGrabaTransInt();

        string sPVerror, sError, mensajeError;
        string[] NumerosTran;
        string NumTran;

        //Desencripta variables
        string jsnBeneficiarios = clsEncriptacion.DecryptStringJsonAES(jsonBeneficiario);

        BenficiarioTransferenciaInt[] benficiarios = Newtonsoft.Json.JsonConvert.DeserializeObject<BenficiarioTransferenciaInt[]>(jsnBeneficiarios);

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        foreach (var benf in benficiarios)
        {
            // Cod producto origen siempre 1
            benf.sCodProductoOri = "1";
            var ctaValida = recursosSocios.ValidarCuentaSocio(benf.sNumCuentaOri, benf.sCodProductoOri, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVerror);
            if (!ctaValida)
            {
                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                RespuestaGrabaTrans.DescripcionError = sPVerror;

                return RespuestaGrabaTrans;
            }

            if (!string.IsNullOrEmpty(benf.sValTrans) && decimal.Parse(benf.sValTrans) < 0)
            {
                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                RespuestaGrabaTrans.DescripcionError = "El valor a transferir es invalido.";

                return RespuestaGrabaTrans;
            }
        }

        string CliIdentificacionOrigen = recursosJWT.ObtenerDatosJWT().Id;

        string TranPlataforma = clsEncriptacion.DecryptStringAES(sTranPlataforma);
        string TranFecha = clsEncriptacion.DecryptStringAES(sTranFecha);
        string TranDispositivo = clsEncriptacion.DecryptStringAES(sTranDispositivo);
        string TranSubtipo = clsEncriptacion.DecryptStringAES(sTranSubtipo);
        string SerId = clsEncriptacion.DecryptStringAES(sSerId);
        string SerNombre = clsEncriptacion.DecryptStringAES(sSerNombre);
        string EstadoTransaccion = clsEncriptacion.DecryptStringAES(sEstadoTransaccion);
        string TranMensaje = clsEncriptacion.DecryptStringAES(sTranMensaje);
        string ErrorCodigo = clsEncriptacion.DecryptStringAES(sErrorCodigo);
        string ErrorTipo = clsEncriptacion.DecryptStringAES(sErrorTipo);
        string ErrorDescripcion = clsEncriptacion.DecryptStringAES(sErrorDescripcion);
        string CodigoIndFinanciera = clsEncriptacion.DecryptStringAES(sCodigoIndFinanciera);
        string CodigoTipoCuenta = clsEncriptacion.DecryptStringAES(sCodigoTipoCuenta);
        string CliCodigoCore = clsEncriptacion.DecryptStringAES(sCliCodigoCore);
        string InOut = clsEncriptacion.DecryptStringAES(sInOut);
        string TipoTransferencia = clsEncriptacion.DecryptStringAES(sTipoTransferencia);

        string codLista = clsEncriptacion.DecryptStringAES(sCodLista);


        //ValTrans = Utilities.ConvertirDecimalComa(ValTrans);        
        string sCodigoTransMasiva;

        //Proceso de transaccion
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.CargarDatosSql("select SEQ_TRANSA_MASIVA_SERV_VIRTUALES.NEXTVAL as sec from DUAL", out sError);

            if (sError.Length != 0 || ds.Tables.Count < 1 || ds.Tables[0].Rows.Count < 1)
            {
                mensajeError = "sPVError : Ha ocurrido un problema al realizar transferencia interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "5";
                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                RespuestaGrabaTrans.DescripcionError = sError;

                return RespuestaGrabaTrans;
            }

            sCodigoTransMasiva = ds.Tables[0].Rows[0]["sec"].ToString();

            Conexion();
            transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean grabarTransa = transferencias.GuardarTransInternasMasiva(sCodigoTransMasiva, benficiarios, TranPlataforma,
                                                                       TranFecha, TranDispositivo, TranSubtipo,
                                                                       SerId, SerNombre, EstadoTransaccion, TranMensaje, ErrorCodigo, ErrorTipo,
                                                                       ErrorDescripcion, CliIdentificacionOrigen, CodigoIndFinanciera,
                                                                       CodigoTipoCuenta, CliCodigoCore, InOut, TipoTransferencia,
                                                                       TranDispositivo, "1", codLista,
                                                                       out sPVerror, out NumerosTran, out sError);
            NumTran = sCodigoTransMasiva;
            if (sError.Length == 0 && grabarTransa)
            {
                if (sPVerror.Length == 0)
                {
                    RespuestaGrabaTrans.estadoTransaccion = true;
                    RespuestaGrabaTrans.tranNumeroMovimiento = JsonConvert.SerializeObject(NumTran);
                    RespuestaGrabaTrans.tranMensaje = "La Transferencia se realizo exitosamente.";
                    RespuestaGrabaTrans.CodigoError = "0";
                    RespuestaGrabaTrans.TipoError = "Sin errores";
                    RespuestaGrabaTrans.DescripcionError = "";

                    RespuestaGrabaTrans.NumTransa = JsonConvert.SerializeObject(NumTran);

                    return RespuestaGrabaTrans;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al realizar transferencia interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    RespuestaGrabaTrans.estadoTransaccion = false;
                    RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                    RespuestaGrabaTrans.tranMensaje = "";
                    RespuestaGrabaTrans.CodigoError = "2";
                    RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                    RespuestaGrabaTrans.DescripcionError = sPVerror;

                    return RespuestaGrabaTrans;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al realizar transferencia interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE BASE DE DATOS";
                RespuestaGrabaTrans.DescripcionError = mensajeError;

                return RespuestaGrabaTrans;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar transferencia interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "3";
            RespuestaGrabaTrans.TipoError = "ERROR WEB SERVICE";
            RespuestaGrabaTrans.DescripcionError = mensajeError;

            return RespuestaGrabaTrans;
        }
    }

    public clsTransferenciaJSON ListaFavoritosMasivaCabecera()
    {
        clsTransferenciaJSON transDestinoInt = new clsTransferenciaJSON();
        List<clsListaFavoritosCabecera> listaFavoritosCabeceras;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", sPVerror = "", mensajeError, codigoLista;

        //Desencripta parametros de entrada
        //string codigoEmpresa = clsEncriptacion.DecryptStringAES(sCodEmpresa);
        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

        //Obtener cuentas de origen
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.ConsultaFavoritosCabeceraMasiva("1", codigoSocio, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    transDestinoInt.sRespuesta = sRespuesta;

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //Lista de favorios masiva
                        listaFavoritosCabeceras = new List<clsListaFavoritosCabecera>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            listaFavoritosCabeceras.Add(new clsListaFavoritosCabecera()
                            {
                                CodigoLista = ds.Tables[0].Rows[i]["codigo_secuencia"].ToString(),
                                NombreLista = ds.Tables[0].Rows[i]["nombre_lista"].ToString(),
                                ListaPorDefecto = ds.Tables[0].Rows[i]["lista_por_defecto"].ToString(),
                            });
                        }

                        transDestinoInt.listaFavoritosCabecera = listaFavoritosCabeceras;
                        return transDestinoInt;

                    }
                    else
                    {
                        transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        bool r = transferencias.MantenimientoListaFavoritoMasivaCabecera("1", "0", out codigoLista, codigoSocio, "default", "1", "INSERTAR", out sPVError, out sError);
                        if (r && sError.Length == 0 && sPVerror.Length == 0)
                        {

                            //Lista de favorios masiva
                            listaFavoritosCabeceras = new List<clsListaFavoritosCabecera>();

                            listaFavoritosCabeceras.Add(new clsListaFavoritosCabecera()
                            {
                                CodigoLista = codigoLista,
                                NombreLista = "default",
                                ListaPorDefecto = "1",
                            });

                            transDestinoInt.listaFavoritosCabecera = listaFavoritosCabeceras;
                            return transDestinoInt;
                        }
                        else
                        {
                            mensajeError = "sPVError : Ha ocurrido un problema al crea una lista de favoritos masiva.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sPVerror + "|" + sError
                            });

                            sRespuesta.CodigoError = "2";
                            sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                            sRespuesta.DescripcionError = sPVerror;

                            transDestinoInt.sRespuesta = sRespuesta;
                            return transDestinoInt;
                        }
                    }


                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener cabecera de lista de favoritos masiva.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    sRespuesta.DescripcionError = sPVerror;

                    transDestinoInt.sRespuesta = sRespuesta;
                    return transDestinoInt;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener cabecera de lista de favoritos masiva.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                sRespuesta.DescripcionError = mensajeError;

                transDestinoInt.sRespuesta = sRespuesta;
                return transDestinoInt;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener cabecera de lista de favoritos masiva.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transDestinoInt.sRespuesta = sRespuesta;
            return transDestinoInt;
        }

    }

    public clsTransferenciaJSON ListaFavoritosMasivaDetalle(string sCodCabecera)
    {
        clsTransferenciaJSON transDestinoInt = new clsTransferenciaJSON();
        List<clsCuentaDestinoIntMasivo> cuentasDestinoInt;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", sPVerror = "", mensajeError;


        //Desencripta parametros de entrada
        string codigoCabecera = clsEncriptacion.DecryptStringAES(sCodCabecera);

        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

        //Obtener cuentas de origen
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = transferencias.ConsultaFavoritosDetalleMasiva("1", codigoCabecera, codSocio, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    transDestinoInt.sRespuesta = sRespuesta;

                    //Cuentas Origen
                    cuentasDestinoInt = new List<clsCuentaDestinoIntMasivo>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasDestinoInt.Add(new clsCuentaDestinoIntMasivo()
                        {
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoMoneda = ds.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Valor = ds.Tables[0].Rows[i]["VALOR"].ToString(),
                            Habilitado = ds.Tables[0].Rows[i]["HABILITADO"].ToString(),

                            AliasCuenta = ds.Tables[0].Rows[i]["ALIAS_CUENTA"].ToString(),
                            Email = ds.Tables[0].Rows[i]["E_MAIL"].ToString(),

                            NombreBene = ds.Tables[0].Rows[i]["CUEN_NOMBRE"].ToString(),
                            Identificacion = ds.Tables[0].Rows[i]["cedula"].ToString(),
                        });
                    }

                    transDestinoInt.listaCuentasDestinoSociosMasivo = cuentasDestinoInt;
                    return transDestinoInt;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener cuentas de destino interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVerror
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    sRespuesta.DescripcionError = sPVerror;

                    transDestinoInt.sRespuesta = sRespuesta;
                    return transDestinoInt;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener cuentas de destino interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                sRespuesta.DescripcionError = mensajeError;

                transDestinoInt.sRespuesta = sRespuesta;
                return transDestinoInt;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener cuentas de destino interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            transDestinoInt.sRespuesta = sRespuesta;
            return transDestinoInt;
        }

    }

    public clsRespuestasJSON MantenimientoFavoritosMasivaDetalle(string sCodLista, string sCodProducto, string sCodMoneda, string sNumCuenta, string sHabilitado, string sValor, string sAccion)
    {
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;

        //Desencriptacion Datos
        //string codSocio = clsEncriptacion.DecryptStringAES(sCodSocio);
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string codLista = clsEncriptacion.DecryptStringAES(sCodLista);
        string codProducto = clsEncriptacion.DecryptStringAES(sCodProducto);
        string codMoneda = clsEncriptacion.DecryptStringAES(sCodMoneda);
        string numCuenta = clsEncriptacion.DecryptStringAES(sNumCuenta);
        string habilitado = clsEncriptacion.DecryptStringAES(sHabilitado);
        string valor = clsEncriptacion.DecryptStringAES(sValor);
        string accion = clsEncriptacion.DecryptStringAES(sAccion);


        //Proceso Grabar Cuenta
        try
        {
            Conexion();
            clsTransferencias transferencias = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarDestino = transferencias.MantenimientoListaFavoritoMasivaDetalle("1", codLista, codProducto, codMoneda, numCuenta, habilitado, valor, accion, out sPVError, out sError);

            if (sError.Length == 0 && grabarDestino)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "SIN ERRORES";
                    sRespuesta.DescripcionError = "";

                    return sRespuesta;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al " + accion + " cuenta de destino interna masiva en lista favorito.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;

                    return sRespuesta;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al " + accion + " cuenta de destino interna masiva en lista favorito.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.DescripcionError = mensajeError;

                return sRespuesta;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al " + accion + " cuenta de destino interna masiva en lista favorito.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            return sRespuesta;
        }
    }


    public clsTransaccionTranViaJSON ObtenerBoletosTranvia(string flag)
    {
        clsTransaccionTranViaJSON listaBoletos = new clsTransaccionTranViaJSON();
        List<clsBoletos> Boletos;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sPVError, sError, mensajeError;
        //Desencriptacion Datos
        string codSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;

        //Proceso Recuperar boletos Tranvia
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.ConsultaTranssaccionesTRanvia(codSocio, flag, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    listaBoletos.sRespuesta = sRespuesta;

                    //Cuentas Origen
                    Boletos = new List<clsBoletos>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        Boletos.Add(new clsBoletos()
                        {
                            estado_sonda = ds.Tables[0].Rows[i]["ESTADO_SONDA"].ToString(),
                            estado = ds.Tables[0].Rows[i]["ESTADO"].ToString(),
                            codigo_movimiento = Convert.ToDecimal(ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString()),
                            codigo_tranvia = ds.Tables[0].Rows[i]["CODIGO_TRANVIA_MUNICIPIO_TICKET"].ToString(),
                            trama = ds.Tables[0].Rows[i]["TRAMA"].ToString(),
                            total_boletos = Convert.ToDecimal(ds.Tables[0].Rows[i]["TOTAL_BOLETOS"].ToString()),
                            total = Convert.ToDecimal(ds.Tables[0].Rows[i]["TOTAL_PAGO"].ToString()),
                            fecha_hora_registro_tranvia = ds.Tables[0].Rows[i]["FECHA_HORA_REGISTRO_TRANVIA"].ToString(),
                            fecha_hora_inicio_tranvia = ds.Tables[0].Rows[i]["FECHA_HORA_INICIO_VIGENCIA_TRANVIA"].ToString(),
                            fecha_hora_fin_tranvia = ds.Tables[0].Rows[i]["FECHA_HORA_FIN_VIGENCIA_TRANVIA"].ToString(),
                            trama_qr = ds.Tables[0].Rows[i]["TRAMA_QR"].ToString(),
                            mensaje = ds.Tables[0].Rows[i]["MENSAJE"].ToString(),
                            tramaticket = ds.Tables[0].Rows[i]["TRAMA_TICKETS"].ToString(),
                            // Modificar mensaje en vacio 
                            msg_informativo = "Recordamos, el mal uso de la tarifa diferenciada y el no pago de la tarifa son sancionados con $135 dólares, según el art. 27 de la ordenanza."
                        });
                    }

                    listaBoletos.listaBoletos = Boletos;
                    return listaBoletos;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener cuentas de destino interna.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    sRespuesta.DescripcionError = sPVError;

                    listaBoletos.sRespuesta = sRespuesta;
                    return listaBoletos;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener cuentas de destino interna.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                sRespuesta.DescripcionError = mensajeError;

                listaBoletos.sRespuesta = sRespuesta;
                return listaBoletos;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener cuentas de destino interna.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            listaBoletos.sRespuesta = sRespuesta;
            return listaBoletos;
        }

    }

    Boolean GuardarPagosFarmasol(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string identificacionContribuyente,
       string nombreContribuyente, string telefonoContribuyente, string emailContribuyente, string totalRubros, string valorComision, string totalPagar,
       string idDispositivo, string strCodigoQr, out string sPVerror, out string sNumTran, out string sError)
    {
        sPVerror = ""; sNumTran = ""; sError = "";
        Boolean response = false;

        try
        {
            Conexion();
            var connectionDB = datosConexionBD;
            //Sacar datasocio
            var ps2 = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            //DataSet getNameSocio = ps2.CargarDatosSql("SELECT S.MCLI_NOMBRES || ' ' || S.MCLI_APELLIDO_PAT || ' ' || S.MCLI_APELLIDO_MAT AS NOMBRES_COMPLETOS_SOCIO, S.EMAIL, SNC.NUMERO " +
            //    "FROM COOPCREA.SOCIOS S, COOPCREA.SOCIOS_NUMEROS_CEL SNC WHERE S.CODIGO_SOCIO = SNC.CODIGO_SOCIO AND S.CODIGO_SOCIO = " + codigoSocio + " AND ROWNUM = 1", out sError);

            DataSet getNameSocio = ps2.CargarDatosSql("select (case when pp.codigo_tipo_persona = 1 then ppn.apellido_paterno || ' ' || ppn.apellido_materno || ' ' || ppn.nombres "
                                                    + "else ppno.razon_social end) AS NOMBRES_COMPLETOS_SOCIO, pce.correo_electronico as EMAIL, nc.numero as numero "
                                                    + "from VIMACOOP.Pers_Personas pp left "
                                                    + "join VIMACOOP.PERS_PERSONAS_NATURALES ppn on pp.codigo_persona = ppn.codigo_persona "
                                                    + "left join VIMACOOP.PERS_PERSONAS_NO_NATURALES ppno on pp.codigo_persona = ppno.codigo_persona "
                                                    + "left join VIMACOOP.Pers_Telefonos_Movil nc on pp.codigo_persona = nc.codigo_persona "
                                                    + "left join VIMACOOP.pers_correos_electronicos pce on pp.codigo_persona = pce.codigo_persona "
                                                    + "where pp.codigo_persona = " + codigoSocio + " AND ROWNUM = 1", out sError);

            string nombreSocio = getNameSocio.Tables[0].Rows[0]["NOMBRES_COMPLETOS_SOCIO"].ToString();
            string emailSocio = getNameSocio.Tables[0].Rows[0]["EMAIL"].ToString();
            string cellsocio = getNameSocio.Tables[0].Rows[0]["NUMERO"].ToString();

            //Sacar secuencial para el Pago
            Conexion();
            var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            DataSet getIdPago = ps.CargarDatosSql("SELECT MDT_PAGOSERVICIOS.SEQ_MDT_BILLETERA.nextval AS ID_PAGO FROM SYS.DUAL", out sError);
            sNumTran = getIdPago.Tables[0].Rows[0]["ID_PAGO"].ToString();

            // Sacar el impuestoNom
            Conexion();
            var ps1 = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            DataSet getImpuestoNom = ps1.CargarDatosSql("select * from MDT_PAGOSERVICIOS.MDT_SRP_RUBROS where CODIGO_CONCEPTO = 140205", out sError);
            string impuestoNom = getImpuestoNom.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString();


            List<Rubros> rubros = new List<Rubros>();
            rubros.Add(new Rubros
            {
                DeudaId = sNumTran,
                Valor = totalPagar,
                SolicitudId = sNumTran,
                multas = "0",
                iva = "0",
                mora = "0",
                descripcion = "Pago por billetera",
                descuento = "0",
                direccion = "EP:" + strCodigoQr,
                fecha = "",
                impuestoID = "140205",
                impuestoNom = "De Instrumental Médico Menor, Insumos Médicos y Medicinas" // TODO: sacar esto de la BD
            });

            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.Cuentas(codigoEntidad, out sPVError, out sError); // de aqui sale numeroCuentaNC
            string numeroCuentaNC = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();



            clsRespuestasJSON<RespuestaPago> respt = new clsRespuestasJSON<RespuestaPago>
            {
                sRespuesta = new clsRespuestasJSON
                {
                    CodigoError = "0",
                    DescripcionError = "",
                    TipoError = ""
                },
            };

            string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
                lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC;
            DataPago dataPago = new DataPago();
            dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
                out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
                out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
                out sMensajeErrorDC, out sEtiquetaDC);

            // Obtiene datos para secuencia 
            string sMensajeErrorSec, sEtiquetaSec;
            // obtener identificacionEmpresaNC para empresa NC
            dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sPVerror, out sEtiquetaSec);

            // secuencial para reverso
            dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

            if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
            {
                string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;

                dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                           nombreSocio, identificacionContribuyente, nombreContribuyente,
                                           telefonoContribuyente, emailSocio, totalRubros,
                                           valorComision, totalPagar, idDispositivo, rubros,
                                           //Datos Cuenta
                                           lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                           lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                           lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,

                                           //Secuencia
                                           secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10901", "",

                                           // Respuesta
                                           out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                           );

                if (RespCode == "0" && RespuestaReverso == "0")
                {
                    //dataPago.generaAuditoriaPuntos("FARMASOL_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                    //dataPago.sendMailPagos(emailSocio, "FARMASOL", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                    //         nombreContribuyente, identificacionContribuyente, rubros[0].descripcion.ToString(), rubros[0].DeudaId.ToString());
                    response = true;
                    respt.sRespuesta.CodigoError = "OK";
                    respt.sRespuesta.TipoError = "PAGO EXITOSO";
                    respt.sRespuesta.DescripcionError = "El Pago se realizo exitosamente.";
                    RespuestaPago respuestaPago = new RespuestaPago();
                    respuestaPago.Transaccion = secuenciaPago;
                    respuestaPago.Mensaje = MappedRespCode;
                    respuestaPago.Comprobante = RespCode;
                    respt.sPayload = respuestaPago;
                }
                else
                    respt.sRespuesta.CodigoError = "ERROR";
            }
            return response;

        }
        catch (Exception e)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = e.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });
            return response;
        }

    }

    public clsRespuestasJSON<VerificaLicitudesResponse> VerificarLicitudesPendientes()
    {
        sError = "";
        clsRespuestasJSON<VerificaLicitudesResponse> respuesta = clsRespuestasJSON<VerificaLicitudesResponse>.Build();
        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string mensajeError = string.Empty;
        int numeroLicitudes = 0;
        bool forzar = false;
        try
        {
            Conexion();
            clsLicitudes consultas = new clsLicitudes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            consultas.VerificarLicitudesPendientes(codigoSocio, out numeroLicitudes, out forzar, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                mensajeError = "sError : Ha ocurrido un problema al verificar licitudes pendientes.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                if (sPVError.IndexOf("Error al revisar licitudes pendientes..") >= 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al verificar licitudes pendientes.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }

            respuesta.sPayload = new VerificaLicitudesResponse { forzar = forzar, numeroLicitudes = numeroLicitudes };
            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al verificar licitudes pendientes.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<bool> GuardaRechazoLicitud()
    {
        sError = "";
        clsRespuestasJSON<bool> respuesta = clsRespuestasJSON<bool>.Build();
        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string mensajeError = string.Empty;
        try
        {
            Conexion();
            clsLicitudes consultas = new clsLicitudes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            consultas.GuardaRechazoLicitud(codigoSocio, "", out sPVError, out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                mensajeError = "sError : Ha ocurrido un problema al guardar rechazo de licitudes pendientes.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                if (sPVError.IndexOf("Error al revisar licitudes pendientes..") >= 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al guardar rechazo de licitudes pendientes.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }

            respuesta.sPayload = true;
            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al verificar licitudes pendientes.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<ListaLicitudesPendientes> ListarLicitudesPendientes()
    {
        clsRespuestasJSON<ListaLicitudesPendientes> respuesta = clsRespuestasJSON<ListaLicitudesPendientes>.Build();
        ListaLicitudesPendientes payload = new ListaLicitudesPendientes();
        List<LicitudPendiente> licitudes = new List<LicitudPendiente>();

        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string mensajeError = string.Empty;

        try
        {
            Conexion();
            clsLicitudes consultas = new clsLicitudes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consultas.ListarLicitudesPendientes(codigoSocio, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                mensajeError = "sError : Ha ocurrido un problema al verificar licitudes pendientes.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                if (sPVError.IndexOf("Error al revisar licitudes pendientes..") >= 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al verificar licitudes pendientes.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {

                licitudes.Add(new LicitudPendiente()
                {
                    codigo = Convert.ToInt32(ds.Tables[0].Rows[i]["codigo"].ToString()),
                    acumulado = Convert.ToDouble(ds.Tables[0].Rows[i]["acumulado"].ToString()),
                    fecha = Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha"].ToString()).ToString("dd/MM/yyyy"),
                    descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                    tipoLicitud = ds.Tables[0].Rows[i]["tipo_licitud"].ToString()
                });
            }
            payload.licitudes = licitudes;
            respuesta.sPayload = payload;
            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al verificar licitudes pendientes.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<ListaOrigenDestinoFondos> ListarOrigenFondos()
    {
        clsRespuestasJSON<ListaOrigenDestinoFondos> respuesta = clsRespuestasJSON<ListaOrigenDestinoFondos>.Build();
        ListaOrigenDestinoFondos payload = new ListaOrigenDestinoFondos();
        List<Fondos> fondos = new List<Fondos>();

        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string mensajeError = string.Empty;

        try
        {
            Conexion();
            clsLicitudes consultas = new clsLicitudes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consultas.ListarOrigenFondos(out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener origenes de fondo.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                if (sPVError.IndexOf("Error al obtener al obtener origenes de fondo..") >= 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener origenes de fondo.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {

                fondos.Add(new Fondos()
                {
                    codigo = Convert.ToInt32(ds.Tables[0].Rows[i]["codigo"].ToString()),
                    descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                });
            }
            payload.fondos = fondos;
            respuesta.sPayload = payload;
            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener origenes de fondo";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<ListaOrigenDestinoFondos> ListarDestinoFondos()
    {
        clsRespuestasJSON<ListaOrigenDestinoFondos> respuesta = clsRespuestasJSON<ListaOrigenDestinoFondos>.Build();
        ListaOrigenDestinoFondos payload = new ListaOrigenDestinoFondos();
        List<Fondos> fondos = new List<Fondos>();

        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        string mensajeError = string.Empty;

        try
        {
            Conexion();
            clsLicitudes consultas = new clsLicitudes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consultas.ListarDestinoFondos(out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener origenes de fondo.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                if (sPVError.IndexOf("Error al obtener al obtener origenes de fondo..") >= 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al obtener origenes de fondo.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {

                fondos.Add(new Fondos()
                {
                    codigo = Convert.ToInt32(ds.Tables[0].Rows[i]["codigo"].ToString()),
                    descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                });
            }
            payload.fondos = fondos;
            respuesta.sPayload = payload;
            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener origenes de fondo";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<string> GuardarDatosLicitud(GuardarDatosLicitudRequest request)
    {
        clsRespuestasJSON<string> respuesta = clsRespuestasJSON<string>.Build();

        string codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio;
        int codigoSucursal = recursosJWT.ObtenerDatosJWT().CodigoSucursal;
        string mensajeError = string.Empty;

        try
        {
            if (!string.IsNullOrWhiteSpace(request.placa))
            {
                if (request.placa.Length > 15)
                    request.placa = request.placa.Substring(0, 15);
            }

            if (!string.IsNullOrWhiteSpace(request.marca))
            {
                if (request.marca.Length > 100)
                    request.marca = request.marca.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.modelo))
            {
                if (request.modelo.Length > 100)
                    request.modelo = request.modelo.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.anio))
            {
                if (request.anio.Length > 30)
                    request.anio = request.anio.Substring(0, 30);
            }

            if (!string.IsNullOrWhiteSpace(request.comprador))
            {
                if (request.comprador.Length > 100)
                    request.comprador = request.comprador.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.tipo))
            {
                if (request.tipo.Length > 100)
                    request.tipo = request.tipo.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.direcccion))
            {
                if (request.direcccion.Length > 100)
                    request.direcccion = request.direcccion.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.duenio))
            {
                if (request.duenio.Length > 100)
                    request.duenio = request.duenio.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.remesadora))
            {
                if (request.remesadora.Length > 100)
                    request.remesadora = request.remesadora.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.pais))
            {
                if (request.pais.Length > 100)
                    request.pais = request.pais.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.nombreRemi))
            {
                if (request.nombreRemi.Length > 100)
                    request.nombreRemi = request.nombreRemi.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.parentesco))
            {
                if (request.parentesco.Length > 100)
                    request.parentesco = request.parentesco.Substring(0, 100);
            }
            if (!string.IsNullOrWhiteSpace(request.motivo))
            {
                if (request.motivo.Length > 4000)
                    request.motivo = request.motivo.Substring(0, 4000);
            }

            if (!string.IsNullOrWhiteSpace(request.lugarTrabajo))
            {
                if (request.lugarTrabajo.Length > 100)
                    request.lugarTrabajo = request.lugarTrabajo.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.ubicacionAho))
            {
                if (request.ubicacionAho.Length > 100)
                    request.ubicacionAho = request.ubicacionAho.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.tiempoAho))
            {
                if (request.tiempoAho.Length > 100)
                    request.tiempoAho = request.tiempoAho.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.antecesor))
            {
                if (request.antecesor.Length > 100)
                    request.antecesor = request.antecesor.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.otogante))
            {
                if (request.otogante.Length > 100)
                    request.otogante = request.otogante.Substring(0, 100);
            }

            if (!string.IsNullOrWhiteSpace(request.deudor))
            {
                if (request.deudor.Length > 100)
                    request.deudor = request.deudor.Substring(0, 100);
            }

            if(request.codigoFondosDestino == 18 || request.codigoFondosDestino == 17) // detino fondos otros o credito
            {
                if (string.IsNullOrWhiteSpace(request.ultizacionFondosOtros))
                {
                    mensajeError = "Debe especificar el detalle del destino de los fondos.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "LICITUDES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = mensajeError + " CodigoFondosDestino:"+request.codigoFondosDestino + " Detalle:" + request.ultizacionFondosOtros
                    });

                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                    respuesta.sRespuesta.DescripcionError = mensajeError;

                    return respuesta;
                }
            }

            Conexion();
            clsLicitudes consultas = new clsLicitudes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            request.codigoSocio = Convert.ToInt32(codigoSocio);
            r2d2 r2 = new r2d2();

            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            clsProcedimientosCommons commons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCredenciales = commons.GetCredencialesProducto(1, 8, out sError);//ambiente arriba cambiar



            if (!string.IsNullOrEmpty(sError))
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = sError;
                sRespuesta.TipoError = "";
            }

            string sUrl = dsCredenciales.Tables[0].Rows[0]["URL"].ToString();

            string r = consultas.GrabarDatosLicitud(request, codigoSucursal.ToString(), r2.pathTemp, sUrl, out sPVError, out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                mensajeError = "sError : Ha ocurrido un problema al Grabar Licitud de fondo.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "LICITUDES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            if (!string.IsNullOrWhiteSpace(sPVError))
            {
                if (sPVError.IndexOf("Error al obtener al Grabar Licitud fondo..") >= 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al Grabar Licitud de fondo.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "LICITUDES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                    respuesta.sRespuesta.DescripcionError = sPVError;

                    return respuesta;
                }

                mensajeError = "sPVError : Ha ocurrido un problema al Grabar Licitud de fondo.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "LICITUDES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.TipoError = "ERROR BASE DE DATOS || sPVError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio,
                Forma = "LICITUDES",
                Mensaje = "Licitud generada exitosamente",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = ""
            });

            // Envia correo de notificación
            string correoSocio = "";

            string sqlFechaLicitudPorHacer = @"select correo_electronico AS correo
                                                from vimacoop.pers_correos_electronicos
                                                where codigo_persona =:CodigoSocio
                                                and   principal      = 1
                                                and   estado         = 1";


            clsProcedimientosCommons commons3 = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            OracleParameter[] parameters = new OracleParameter[]
            {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = codigoSocio },
            };
            DataSet ds1 = commons3.EjecutarSql(sqlFechaLicitudPorHacer, parameters, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                correoSocio = ds1.Tables[0].Rows[0]["correo"].ToString();
            }
            else
            {
                mensajeError = "Ha ocurrido un problema al enviar mail";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "LICITUDES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.TipoError = "ERROR ENVIO MAIL || sPVError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }



            string sAsunto, sCuerpo, sMensajeError;

            
            clsProcedimientosCommons commons2 = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsDatosEmail = commons2.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=18", out sError);
;

            if (sError.Length == 0)
            {
                if (dsDatosEmail.Tables[0].Rows.Count == 0)
                {
                    mensajeError = "Ha ocurrido un problema al enviar mail";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "LICITUDES",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR ENVIO MAIL || sPVError";
                    respuesta.sRespuesta.DescripcionError = mensajeError;

                    return respuesta;
                }
            }
            else
            {
                mensajeError = "Ha ocurrido un problema al enviar mail";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "LICITUDES",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.TipoError = "ERROR ENVIO MAIL || sPVError";
                respuesta.sRespuesta.DescripcionError = mensajeError;

                return respuesta;
            }

            sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
            sAsunto = sAsunto.Replace("r¿d", "réd");

            sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("encabezado", dsDatosEmail.Tables[0].Rows[0]["imagen_encabezado_empresa"].ToString());
            sCuerpo = sCuerpo.Replace("pagina_web", dsDatosEmail.Tables[0].Rows[0]["pagina_web"].ToString());
            sCuerpo = sCuerpo.Replace("email_contactenos", dsDatosEmail.Tables[0].Rows[0]["email_contactenos"].ToString());
            sCuerpo = sCuerpo.Replace("pv_titulo", "Licitudt");

            var notificacionApp = new NotificacionEmailContrato();

            // Correo de respaldo productosmart@crea.fin.ec1
            notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", correoSocio,
                                       dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                       dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Licitud de fondos",
                                       dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString(), r, out sMensajeError);
            
            log.Info("-------------" + sPVError);


            respuesta.sPayload = r;
            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener origenes de fondo";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "LICITUDES",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON<List<TransaccionesLicitud>> ObtenerTransaccionesLicitud(int codigoSocio,int numeroSecuencia)
    {
        clsRespuestasJSON<List<TransaccionesLicitud>> respuesta = clsRespuestasJSON<List<TransaccionesLicitud>>.Build();
        List<TransaccionesLicitud> listTransacciones = new List<TransaccionesLicitud>();
        string mensajeError = string.Empty;
        
        try
        {
            Conexion();

            //----------OBTENGO LA FECHA DE LA ULTIMA LICITUD POR HACER
            DateTime ahora = DateTime.Now;
            DateTime primerDiaDelMes = new DateTime(ahora.Year, ahora.Month, 1);
            string fechaPrimeroMes = primerDiaDelMes.ToString("dd/MM/yyyy HH:mm:ss");

            string fecha1 = "";

            string sqlFechaLicitudPorHacer = @"select to_char(movi_fecha_sistema,'dd/mm/yyyy hh24:mi:ss') as fechaUltimaLicitud  
                                from CAPTA_TRANSA_LICITUD_ACUMULADO
                                where codigo_socio=:CodigoSocio
                                and SECUENCIA =:Secuencia";

            clsProcedimientosCommons procCommons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            OracleParameter[] parameters = new OracleParameter[]
            {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = codigoSocio },
                new OracleParameter(":Secuencia", OracleDbType.Int64) { Value = numeroSecuencia }
            };
            DataSet ds1 = procCommons.EjecutarSql(sqlFechaLicitudPorHacer, parameters, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                fecha1 = ds1.Tables[0].Rows[0]["fechaUltimaLicitud"].ToString();
            }          

            //-----OBTENGO LA FECHA DE LA ULTIMA LICITUD REALIZADA POR EL SOCIO
            string fecha2 = "";            

            string sqlFechaLicitudHecha = @"SELECT to_char(movi_fecha_sistema+ INTERVAL '1' SECOND,'dd/mm/yyyy hh24:mi:ss') as fechaUltimaLicitud 
                                            FROM COOPCREA.CAPTA_TRANSA_LICITUD_ACUMULADO
                                            WHERE codigo_socio=:CodigoSocio
                                            AND SECUENCIA = (
                                                SELECT MAX(SECUENCIA)
                                                FROM COOPCREA.CAPTA_TRANSA_LICITUD_ACUMULADO
                                                WHERE SECUENCIA < :Secuencia
                                            )";

            clsProcedimientosCommons procCommons2 = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            OracleParameter[] parameters2 = new OracleParameter[]
            {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = codigoSocio },
                new OracleParameter(":Secuencia", OracleDbType.Int64) { Value = numeroSecuencia }
            };
            DataSet ds2 = procCommons2.EjecutarSql(sqlFechaLicitudHecha, parameters2, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                if (ds2.Tables.Count > 0)
                {
                    if (ds2.Tables[0].Rows.Count > 0)
                    {
                        fecha2 = ds2.Tables[0].Rows[0]["fechaUltimaLicitud"].ToString();
                    }
                }
            }

            //obtengo las transacciones entre las fechas obtenidas

            string sqTransacciones = "";
            OracleParameter[] parameters3;

            if (string.IsNullOrEmpty(fecha2))
            {
                sqTransacciones = @"SELECT TR.MOVI_FECHA_TRANSA AS fecha,TR.MOVI_TOTAL_TRANSA AS valor,CCCTT.DESCRIPCION AS descripcion 
                            FROM CAPTA_TRANSACCIONES_TN_LICITUD TR
                            INNER JOIN capta_cuentas_socios SC ON TR.cuen_numero_cuenta = SC.cuen_numero_cuenta
                                                                AND TR.codigo_producto = SC.codigo_producto
                            INNER JOIN COOPCREA.CONF_CODIGO_CONCEPTOS_TRAN_TN CCCTT ON CCCTT.CODIGO_PRODUCTO = TR.CODIGO_PRODUCTO
                                                                                  AND CCCTT.CODIGO_EMPRESA = TR.CODIGO_EMPRESA
                                                                                  AND CCCTT.CODIGO_TRANSACCION = TR.CODIGO_TRANSACCION
                                                                                  AND CCCTT.CODIGO_CONCEPTO = TR.CODIGO_CONCEPTO
                                                                                  AND CCCTT.CODIGO_MONEDA = 1
                                                                                  AND CCCTT.CODIGO_TIPO_CLI = SC.CODIGO_TIPO_CLI 
                            WHERE TR.movi_fecha_transa >= TO_DATE(:FechaInicio, 'dd/mm/yyyy hh24:mi:ss') AND TR.movi_fecha_transa <= TO_DATE(:FechaFin, 'dd/mm/yyyy hh24:mi:ss')
                              AND SC.codigo_socio = :CodigoSocio
                              AND TR.codigo_producto = 1
                              AND TR.DEB_CRE = 'C'
                             ORDER BY TR.MOVI_FECHA_TRANSA ASC";

                parameters3 = new OracleParameter[]
                {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = codigoSocio },
                new OracleParameter(":FechaInicio", OracleDbType.NVarchar2) { Value = fechaPrimeroMes },
                new OracleParameter(":FechaFin", OracleDbType.NVarchar2) { Value = fecha1 }
                };
            }
            else
            {
                sqTransacciones = @"SELECT TR.MOVI_FECHA_TRANSA AS fecha,TR.MOVI_TOTAL_TRANSA AS valor,CCCTT.DESCRIPCION AS descripcion 
                            FROM CAPTA_TRANSACCIONES_TN_LICITUD TR
                            INNER JOIN capta_cuentas_socios SC ON TR.cuen_numero_cuenta = SC.cuen_numero_cuenta
                                                                AND TR.codigo_producto = SC.codigo_producto
                            INNER JOIN COOPCREA.CONF_CODIGO_CONCEPTOS_TRAN_TN CCCTT ON CCCTT.CODIGO_PRODUCTO = TR.CODIGO_PRODUCTO
                                                                                  AND CCCTT.CODIGO_EMPRESA = TR.CODIGO_EMPRESA
                                                                                  AND CCCTT.CODIGO_TRANSACCION = TR.CODIGO_TRANSACCION
                                                                                  AND CCCTT.CODIGO_CONCEPTO = TR.CODIGO_CONCEPTO
                                                                                  AND CCCTT.CODIGO_MONEDA = 1
                                                                                  AND CCCTT.CODIGO_TIPO_CLI = SC.CODIGO_TIPO_CLI 
                            WHERE TR.movi_fecha_transa >= TO_DATE(:FechaInicio, 'dd/mm/yyyy hh24:mi:ss') AND TR.movi_fecha_transa <= TO_DATE(:FechaFin, 'dd/mm/yyyy hh24:mi:ss')
                              AND SC.codigo_socio = :CodigoSocio
                              AND TR.codigo_producto = 1
                              AND TR.DEB_CRE = 'C'
                             ORDER BY TR.MOVI_FECHA_TRANSA ASC";

                parameters3 = new OracleParameter[]
                {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = codigoSocio },
                new OracleParameter(":FechaInicio", OracleDbType.NVarchar2) { Value = fecha2 },
                new OracleParameter(":FechaFin", OracleDbType.NVarchar2) { Value = fecha1 }
                };
            }

            clsProcedimientosCommons procCommons3 = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds3 = procCommons3.EjecutarSql(sqTransacciones, parameters3, out sError);


            if (!string.IsNullOrEmpty(sError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "LICITUDES",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.CodigoError = "1";
                sRespuesta.DescripcionError = sError;
                sRespuesta.TipoError = "";
            }
            else
            {
                if (ds3.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds3.Tables[0].Rows.Count; i++)
                    {
                        listTransacciones.Add(new TransaccionesLicitud()
                        {
                            fecha = DateTime.Parse(ds3.Tables[0].Rows[i]["fecha"].ToString()),
                            valor = double.Parse(ds3.Tables[0].Rows[i]["valor"].ToString()),
                            descripcion = ds3.Tables[0].Rows[i]["descripcion"].ToString()
                        });
                    }
                }
                else{
                    sqTransacciones = @"SELECT TR.MOVI_FECHA_TRANSA AS fecha,TR.MOVI_TOTAL_TRANSA AS valor,CCCTT.DESCRIPCION AS descripcion 
                            FROM CAPTA_TRANSACCIONES_TN_LICITUD TR
                            INNER JOIN capta_cuentas_socios SC ON TR.cuen_numero_cuenta = SC.cuen_numero_cuenta
                                                                AND TR.codigo_producto = SC.codigo_producto
                            INNER JOIN COOPCREA.CONF_CODIGO_CONCEPTOS_TRAN_TN CCCTT ON CCCTT.CODIGO_PRODUCTO = TR.CODIGO_PRODUCTO
                                                                                  AND CCCTT.CODIGO_EMPRESA = TR.CODIGO_EMPRESA
                                                                                  AND CCCTT.CODIGO_TRANSACCION = TR.CODIGO_TRANSACCION
                                                                                  AND CCCTT.CODIGO_CONCEPTO = TR.CODIGO_CONCEPTO
                                                                                  AND CCCTT.CODIGO_MONEDA = 1
                                                                                  AND CCCTT.CODIGO_TIPO_CLI = SC.CODIGO_TIPO_CLI 
                            WHERE TR.movi_fecha_transa >= TO_DATE(:FechaInicio, 'dd/mm/yyyy hh24:mi:ss') AND TR.movi_fecha_transa <= TO_DATE(:FechaFin, 'dd/mm/yyyy hh24:mi:ss')
                              AND SC.codigo_socio = :CodigoSocio
                              AND TR.codigo_producto = 1
                              AND TR.DEB_CRE = 'C'
                             ORDER BY TR.MOVI_FECHA_TRANSA ASC";

                    OracleParameter[] parameters4;

                    parameters4 = new OracleParameter[]
                    {
                        new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = codigoSocio },
                        new OracleParameter(":FechaInicio", OracleDbType.NVarchar2) { Value = fecha1 },
                        new OracleParameter(":FechaFin", OracleDbType.NVarchar2) { Value = fecha2 }
                    };
                    

                    clsProcedimientosCommons procCommons4 = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet ds4 = procCommons4.EjecutarSql(sqTransacciones, parameters4, out sError);

                    if (!string.IsNullOrEmpty(sError))
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "LICITUDES",
                            Mensaje = "",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });

                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "";
                    }
                    else
                    {
                        for (int i = 0; i < ds4.Tables[0].Rows.Count; i++)
                        {
                            listTransacciones.Add(new TransaccionesLicitud()
                            {
                                fecha = DateTime.Parse(ds4.Tables[0].Rows[i]["fecha"].ToString()),
                                valor = double.Parse(ds4.Tables[0].Rows[i]["valor"].ToString()),
                                descripcion = ds4.Tables[0].Rows[i]["descripcion"].ToString()
                            });
                        }
                    }
                }                

                respuesta.sPayload = listTransacciones;
            }         

            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener las transacciones";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "LICITUDES",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            respuesta.sRespuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }
    
}