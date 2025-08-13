using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using CapaDatos;
using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using System.Diagnostics;
using CapaConsultas.Modelos;
using CapaConsultas;
using System.Web.Script.Serialization;
using System.Globalization;
using CapaDatosDocumentos;
using System.Threading;
using System.Runtime.ConstrainedExecution;
using CapaDatosObjetos;
using CapaDeDatosCommons;
using Org.BouncyCastle.Crypto.Tls;

/// <summary>
/// Descripción breve de TarjetasCreditoService
/// </summary>
public class SolicitudTCService : ISolicitudTCService
{

    string sError, sPVError, sMensajeError, sEtiqueta, sCodeError, sErrorLog;
    const string codUsuario = "3";
    const string codEmpresa = "1";
    const string codVendedorWeb = "7";
    const string codVendedorApp = "8";
    const string codCanal = "1"; //Para consultar Parametros del Sistema
    const string codProducto = "101";
    const string codAgencia = "1";

    RecursosSolicitudTC recursosSolicitud = new RecursosSolicitudTC();
    RecursosCaptec recursosCaptec = new RecursosCaptec();
    RecursosTarjetasCredito recursosTC = new RecursosTarjetasCredito();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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

    public clsRespuestasJSON<ParametroSistema> ConsultaParametroSistema(string idParametroSistema, string codigoCanal, string codigoProducto)
    {
        clsRespuestasJSON<ParametroSistema> respt = new clsRespuestasJSON<ParametroSistema>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        ParametroSistema psistema = new ParametroSistema();
        psistema = dataTC.getParametroSistema(idParametroSistema, codigoCanal, codigoProducto, out sMensajeError, out sEtiqueta, out sCodeError);
        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.TipoError = "OK : PARAMETRO_SISTEMA";
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sPayload = psistema;
        }
        else
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sRespuesta.TipoError = sEtiqueta;
            respt.sRespuesta.DescripcionError = sMensajeError;
        }
        return respt;
    }

    //--- Extrae la informacion consultada o Realiza la consulta a EQUIFAX y guarda la informacion
    public clsRespuestasJSON<RespuestaBuroCredito> ConsultaEquifax(string codigoSocio, string cedulaSocio, int codigoCanal, string nombreDispositivo, string usuario, string esSocio, string tipoIdentificacion)
    {
        string sMensajeError, sEtiqueta = "";

        clsRespuestasJSON<RespuestaBuroCredito> respt = new clsRespuestasJSON<RespuestaBuroCredito>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        try
        {
            clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
            // ***Se obtiene el dia de Consulta para Equifax
            ParametroSistema psistema = new ParametroSistema();
            int diaConsulta;
            psistema = dataTC.getParametroSistema("DIACONSULTAEQUIFAX", codCanal, codProducto, out sMensajeError, out sEtiqueta, out sCodeError);
            if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = sEtiqueta;
                respt.sRespuesta.DescripcionError = sMensajeError;
                return respt;
            }
            else
            {
                diaConsulta = int.Parse(psistema.sValorNumero);
            }

            DateTime fechaActual = DateTime.Now;

            RespuestaBuroCredito respBC = new RespuestaBuroCredito();
            DataSet dsInfoScore = null;

            // ***Verifica si ya tiene data de Equifax Guardada
            dataTC.ConsultaInfoBase(codigoSocio, cedulaSocio, out dsInfoScore, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {

                if (dsInfoScore.Tables[0].Rows.Count > 0 && dsInfoScore.Tables[1].Rows.Count > 0)
                {
                    DateTime fechaUltimaConsulta = DateTime.Parse(dsInfoScore.Tables[0].Rows[0]["fecha_consulta"].ToString());

                    TimeSpan Diff_dates = fechaActual.Subtract(fechaUltimaConsulta);

                    if ((int)Diff_dates.Days <= diaConsulta)
                    {
                        respBC.modelo = dsInfoScore.Tables[1].Rows[0]["modelo"].ToString();
                        respBC.segmentacion = dsInfoScore.Tables[1].Rows[0]["segmentacion"].ToString();

                        // ***** RESULTADO SEGMENTACION
                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "0")
                            respBC.resultadoEvualuacion = "ANALISTA SIN INFORMACIÓN";

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "1")
                            respBC.resultadoEvualuacion = "ANALISTA";

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "2")
                            respBC.resultadoEvualuacion = "APROBADO"; //A, AA y AAAA

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "3")
                            respBC.resultadoEvualuacion = "RECHAZADO";

                        respBC.codResultadoEva = dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString();
                        respBC.ingresos = Double.Parse(dsInfoScore.Tables[1].Rows[0]["ingresos"].ToString());
                        respBC.restaGastoFinanciero = Double.Parse(dsInfoScore.Tables[1].Rows[0]["restagastofinanciero"].ToString());
                        respBC.scoreDeudor = dsInfoScore.Tables[1].Rows[0]["scoredeudor"].ToString();
                        respBC.scoreSobreendeudamiento = dsInfoScore.Tables[1].Rows[0]["scoresobreendeudamiento"].ToString();
                        respBC.incomePredictor = Double.Parse(dsInfoScore.Tables[1].Rows[0]["incomepredictor"].ToString());
                        respBC.nivelIngreso = dsInfoScore.Tables[1].Rows[0]["niveldeingreso"].ToString();
                        respBC.ingresoValidado = dsInfoScore.Tables[1].Rows[0]["ingresovalidado"].ToString();
                        respBC.capacidadPago = Double.Parse(dsInfoScore.Tables[1].Rows[0]["capacidaddepago"].ToString());
                        respBC.tipoProducto = dsInfoScore.Tables[1].Rows[0]["tipodeproducto"].ToString();
                        respBC.plazo = "";
                        respBC.cupoSugerido = Double.Parse(dsInfoScore.Tables[1].Rows[0]["cupoaprobado"].ToString());
                        respBC.gastoFinanciero = Double.Parse(dsInfoScore.Tables[1].Rows[0]["gastofinanciero"].ToString());
                        respBC.sCodigoConsulta = dsInfoScore.Tables[1].Rows[0]["id_codigo_consulta"].ToString();
                        respBC.sNumeroIdConsultada = dsInfoScore.Tables[1].Rows[0]["numero_id_consultada"].ToString();

                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.TipoError = "OK";
                        respt.sRespuesta.DescripcionError = "DATA_BD_CREA";
                        respt.sPayload = respBC;
                    }
                    else
                    {
                        respBC = getDataActualEquifax(codigoSocio, cedulaSocio, nombreDispositivo, usuario, codigoCanal, esSocio, tipoIdentificacion, out sMensajeError, out sEtiqueta, out sCodeError);
                        if (sCodeError.Equals("0") && sEtiqueta.Equals("OK"))
                        {
                            respt.sRespuesta.CodigoError = sCodeError;
                            respt.sRespuesta.DescripcionError = sMensajeError;
                            respt.sRespuesta.TipoError = "OK";
                            respt.sPayload = respBC;
                        }
                        else
                        {
                            respt.sRespuesta.CodigoError = sCodeError;
                            respt.sRespuesta.DescripcionError = sMensajeError;
                            respt.sRespuesta.TipoError = sEtiqueta;
                            respt.sPayload = null;
                        }
                    }
                }
                else
                {
                    respBC = getDataActualEquifax(codigoSocio, cedulaSocio, nombreDispositivo, usuario, codigoCanal, esSocio, tipoIdentificacion, out sMensajeError, out sEtiqueta, out sCodeError);
                    if (sCodeError.Equals("0") && sEtiqueta.Equals("OK"))
                    {
                        respt.sRespuesta.CodigoError = sCodeError;
                        respt.sRespuesta.DescripcionError = sMensajeError;
                        respt.sRespuesta.TipoError = "OK";
                        respt.sPayload = respBC;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = sCodeError;
                        respt.sRespuesta.DescripcionError = sMensajeError;
                        respt.sRespuesta.TipoError = sEtiqueta;
                        respt.sPayload = null;
                    }
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "DATA EQUIFAX BD",
                    Mensaje = "BD CREA : ERROR AL CONSULTAR DATA EQUIFAX",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Ocurrio un error al obtener la información de Equifax";
                respt.sRespuesta.TipoError = "ERROR AL CONSULTAR DATA EQUIFAX BD";
            }
            return respt;
        }
        catch (Exception ex)
        {
            string mensajeError = "Exception EQUIFAX 360: Ha ocurrido un error al momento de consultar el buró del crédito";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL EQUIFAX360",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.TipoError = "EXCEPTION ERROR WS_EQUIFAX360";
            respt.sRespuesta.DescripcionError = mensajeError;

            return respt;
        }
    }

    /// <summary>
    /// Consulta a Equifax para obtener data actualizada
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <param name="cedulaSocio"></param>
    /// <param name="nombreDispositivo"></param>
    /// <param name="usuario"></param>
    /// <param name="codigoCanal"></param>
    /// <param name="esSocio"></param>
    /// <param name="sMensajeErrors"></param>
    /// <param name="sEtiquetas"></param>
    /// <param name="sCodeErrors"></param>
    /// <returns>RespuestaBuroCredito</returns>
    public RespuestaBuroCredito getDataActualEquifax(string codigoSocio, string cedulaSocio, string nombreDispositivo, string usuario, int codigoCanal, string esSocio,
                                                        string tipoIdentificacion, out string sMensajeErrors, out string sEtiquetas, out string sCodeErrors)
    {
        log.Info("CONSULTA INFO_EQUIFAX_360 - DATA_ACTUALIZADA_EQUIFAX => |CODIGO_SOCIO: " + codigoSocio + " |CEDULA: " + cedulaSocio + "\n");
        RespuestaBuroCredito respBC = null;

        string sUsuario, sPassword;
        sMensajeErrors = ""; sEtiquetas = ""; sCodeErrors = "";
        DataSet dsReporteBuroCredito = null;
        int sIDCodigoConsulta = 0;
        string mensajeError = "";
        string xmlrequest;
        string xmlresponse;


        //Datos Socio
        string sCodigoIdentificacion = "";
        int CodigoSucursal;
        int CodigoAgencia;
        string CodigoEmpresa;

        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        dataTC.getCredencialesEquifax(out sUsuario, out sPassword, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            sCodeErrors = "1";
            sEtiquetas = sEtiqueta;
            sMensajeErrors = sMensajeError;
            return respBC;
        }

        try
        {
            //---Solo para APP y WEB
            if (codigoCanal == 1 || codigoCanal == 3)
            {
                esSocio = "S";
            }

            //---Verifica si la cedula a consultar es de un Socio
            if (esSocio.Equals("S"))
            {
                Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
                if (socio.TipoId != null)
                {
                    if (socio.TipoId.Trim() == "CED")
                    {
                        sCodigoIdentificacion = "C";
                    }
                    else if (socio.TipoId.Trim() == "PAS")
                    {
                        sCodigoIdentificacion = "P";
                    }
                    else
                    {
                        sCodigoIdentificacion = "R";
                    }
                }

                CodigoAgencia = socio.CodigoAgencia;
                CodigoSucursal = socio.CodigoSucursal;
                CodigoEmpresa = socio.CodigoEmpresa.ToString();
            }
            else //--Si la consulta viene desde el FINANCIERO
            {
                CodigoAgencia = 0;
                CodigoSucursal = 0;
                CodigoEmpresa = codEmpresa;
                sCodigoIdentificacion = tipoIdentificacion;
            }


            (new clsWSEquifaxTC()).consultaEquifax(sUsuario, sPassword, sCodigoIdentificacion, cedulaSocio, "0", "0", out dsReporteBuroCredito, out sIDCodigoConsulta, out sMensajeError, out xmlrequest, out xmlresponse);

            if (sMensajeError.Length != 0)
            {
                mensajeError = "ERROR AL COSUMIR WS DE EQUIFAX";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL EQUIFAX360",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sCodeErrors = "1";
                sEtiquetas = "Error de conexión con Equifax";
                sMensajeErrors = mensajeError;
                //return respBC;
            }
            else
            {
                // ***** GUARDA EN TABLA AUDITORIA (coopcrea.eq360_tramas_consultas) LA CONSULTA Y EN CASO DE ERROR, INTENTA GUARDAR DESDE EL XML GUARDADO EN ESTA TABLA
                Conexion();
                if (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarTramasConsultaEquifax360(
                    Convert.ToString(sIDCodigoConsulta), cedulaSocio, sCodigoIdentificacion, esSocio, codigoSocio,
                    CodigoEmpresa, CodigoAgencia, CodigoSucursal, usuario, nombreDispositivo,
                    codigoCanal, xmlrequest, xmlresponse, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {

                        // ***** GUARDA LA INFORMACION DE LA CONSULTA
                        Conexion();
                        if (new clsProcedimientosConsultaEq360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarConsultaEquifax360(
                            Convert.ToString(sIDCodigoConsulta), cedulaSocio, sCodigoIdentificacion, esSocio, codigoSocio,
                            CodigoEmpresa, CodigoAgencia, CodigoSucursal, usuario, nombreDispositivo,
                            dsReporteBuroCredito, codigoCanal, xmlrequest, xmlresponse, out sPVError, out sError))
                        {
                            if (sPVError.Length == 0)
                            {
                                respBC = new RespuestaBuroCredito(); //Instancia el Objecto de Buro de Credito
                                                                     //Data que se devuelve al FRONT
                                respBC.modelo = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["Modelo"].ToString();
                                respBC.segmentacion = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["Segmentacion"].ToString();

                                // ***** RESULTADO SEGMENTACION
                                if (dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["resultadoevaluacion"].ToString() == "0")
                                    respBC.resultadoEvualuacion = "ANALISTA SIN INFORMACIÓN";

                                if (dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["resultadoevaluacion"].ToString() == "1")
                                    respBC.resultadoEvualuacion = "ANALISTA";

                                if (dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["resultadoevaluacion"].ToString() == "2")
                                    respBC.resultadoEvualuacion = "APROBADO"; //A, AA y AAAA

                                if (dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["resultadoevaluacion"].ToString() == "3")
                                    respBC.resultadoEvualuacion = "RECHAZADO";

                                respBC.codResultadoEva = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["resultadoevaluacion"].ToString();
                                respBC.ingresos = Double.Parse(dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["Ingresos"].ToString());
                                respBC.restaGastoFinanciero = Double.Parse(dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["RestaGastoFinanciero"].ToString());
                                respBC.scoreDeudor = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["ScoreDeudor"].ToString();
                                respBC.scoreSobreendeudamiento = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["ScoreSobreendeudamiento"].ToString();
                                respBC.incomePredictor = Double.Parse(dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["IncomePredictor"].ToString());
                                respBC.nivelIngreso = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["NiveldeIngreso"].ToString();
                                respBC.ingresoValidado = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["IngresoValidado"].ToString();
                                respBC.capacidadPago = Double.Parse(dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["CapacidaddePago"].ToString());
                                respBC.tipoProducto = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["TipodeProducto"].ToString();
                                respBC.plazo = dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["Plazo"].ToString();
                                respBC.cupoSugerido = Double.Parse(dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["CupoAprobado"].ToString());
                                respBC.gastoFinanciero = Double.Parse(dsReporteBuroCredito.Tables["ResultadoSegmentacion"].Rows[0]["GastoFinanciero"].ToString());
                                respBC.sCodigoConsulta = Convert.ToString(sIDCodigoConsulta);
                                respBC.sNumeroIdConsultada = cedulaSocio;

                                sCodeErrors = "0";
                                sEtiquetas = "OK";
                                sMensajeErrors = "DATA_ACTUALIZADA_EQUIFAX_360";
                                //return respBC;
                            }
                            else
                            {
                                mensajeError = "sPVError : Ha ocurrido un error al momento de guardar la informacion de EQUIFAX 360.";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio,
                                    Forma = "WS_GENERAL EQUIFAX360",
                                    Mensaje = mensajeError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });

                                sCodeErrors = "2";
                                sEtiquetas = "ERROR DE INFORMACION";
                                sMensajeErrors = mensajeError;
                                //return respBC;
                            }
                        }
                        else
                        {
                            mensajeError = "sError : Ha ocurrido un error al momento de guardar la informacion de EQUIFAX 360.";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL EQUIFAX360",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sError
                            });

                            sCodeErrors = "1";
                            sEtiquetas = "ERROR DE BASE DE DATOS";
                            sMensajeErrors = mensajeError;
                            //return respBC;
                        }
                    }
                    else
                    {
                        mensajeError = "sPVError : Ha ocurrido un error al momento de guardar las tramas de consulta EQUIFAX 360.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_GENERAL EQUIFAX360",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });

                        sCodeErrors = "2";
                        sEtiquetas = "ERROR DE INFORMACION";
                        sMensajeErrors = mensajeError;
                        //return respBC;
                    }
                }
                else
                {
                    mensajeError = "sError : Ha ocurrido un error al momento de guardar las tramas de consulta EQUIFAX 360.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL EQUIFAX360",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sCodeErrors = "1";
                    sEtiquetas = "ERROR DE BASE DE DATOS";
                    sMensajeErrors = mensajeError;
                }
            }
            return respBC;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception EQ360: Ha ocurrido un problema al consultar el buró del crédito del socio";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL EQUIFAX360",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sCodeErrors = "3";
            sEtiquetas = "EXCEPTION ERROR DE WEB SERVICE";
            sMensajeErrors = mensajeError;

            return respBC;
        }
    }

    public clsRespuestasJSON<RespCreacionTCSocio> CrearTCSocio(string codigoSocio, string cedulaSocio, string codigoSucursal, string tipoPago,
                                                               string formaPago, string direccionEntrega, string nombrePlastico, int cupoAsignado,
                                                               string ctaAhorroSocio, string nombreDispositivo,
                                                               //Datos para guardar en: TC_DIRECCIONES_ENTREGA_TAR
                                                               string codigoLugar, string callePrin, string numeroCasa, string calleSec,
                                                               string referencia, string tipoLugarEntrega, string email, string canal)
    {
        RespCreacionTCSocio respCreaTC = new RespCreacionTCSocio();
        RespVerificaCliente verificaCliente = new RespVerificaCliente();
        string sMensaje;
        string rutaArchivo;
        tipoLugarEntrega = tipoLugarEntrega.ToUpper();
        callePrin = callePrin.ToUpper();
        numeroCasa = numeroCasa.ToUpper();
        calleSec = calleSec.ToUpper();
        referencia = referencia.ToUpper();
        string direccionEntregaTC;

        if (direccionEntrega == "0")
        {
            string[] splitDirAgencia = calleSec.Split(':');
            direccionEntregaTC = splitDirAgencia[1].Trim().ToUpper();
        }
        else
        {
            direccionEntregaTC = callePrin + " " + numeroCasa + " " + calleSec;
        }


        //string sURL, sUsuario, sPassword;

        //Datos de Entrada y Salida WS CAPTEC
        string sDatos = "", sCodigoCliente, sMensajeErrorWebServices;

        //Variables de Retorno WS CAPTEC
        string sNumeroTarjeta = ""; string sSecuenciaCoop = "";

        clsRespuestasJSON<RespCreacionTCSocio> respt = new clsRespuestasJSON<RespCreacionTCSocio>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();

        var credencialesCAPTEC = recursosCaptec.ObtenerCredencialesCaptec();
        if (credencialesCAPTEC == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "No se pudieron obtener usuario y clave de CAPTEC.";
            return respt;
        }

        try
        {
            // ***Se obtiene los datos del Socio para crear CLIENTE PRINCIPAL
            DatosSocio datosSocio = new DatosSocio();
            datosSocio = dataTC.getDatosSocioCrearClientePrincipal(codigoSocio, out sMensajeError, out sEtiqueta, out sCodeError);
            if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = sEtiqueta;
                respt.sRespuesta.DescripcionError = sMensajeError;
                return respt;
            }

            // ***Se obtiene el BIN de Mastercard
            ParametroSistema psistema = new ParametroSistema();
            string BIN = "";
            psistema = dataTC.getParametroSistema("BINMASTERCARD", codCanal, codProducto, out sMensajeError, out sEtiqueta, out sCodeError);
            if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = sEtiqueta;
                respt.sRespuesta.DescripcionError = sMensajeError;
                return respt;
            }
            else
            {
                BIN = psistema.sValorNumero;
            }

            // ***Para obtener el codigo Vendedor por Canal
            string codVendedorTC = "";
            if (canal == "1")
                codVendedorTC = codVendedorApp;
            else
                codVendedorTC = codVendedorWeb;

            // ***Datos Para crear la TC
            DataCreacionTCSocio dataSocioTC = new DataCreacionTCSocio();
            dataSocioTC.sCodSocio = codigoSocio;
            dataSocioTC.sCodOficina = codigoSucursal;
            dataSocioTC.sCodVendedor = codVendedorTC;
            dataSocioTC.sNombrePlastico = nombrePlastico;
            dataSocioTC.sBIN = BIN;
            dataSocioTC.sCodAfinidad = "00"; //AFINIDAD POR DEFAULT 00
            dataSocioTC.sCupo = cupoAsignado.ToString();
            dataSocioTC.sCodModoDebito = tipoPago;
            dataSocioTC.sNumeroCtaSocio = ctaAhorroSocio;

            string nombresSocio = datosSocio.sApellidoPaterno + " " + datosSocio.sApellidoMaterno + " " + datosSocio.sPrimerNombre + " " + datosSocio.sSegundoNombre;

            // ***Variables Notificacion MARI
            string tipoCanal = dataTC.getTipoCanal(canal);

            List<VariablesWhatsAppMari> variablesWhatMari = new List<VariablesWhatsAppMari>();
            variablesWhatMari.Add(new VariablesWhatsAppMari() { text = datosSocio.sPrimerNombre + " " + datosSocio.sApellidoPaterno });
            variablesWhatMari.Add(new VariablesWhatsAppMari() { text = "CREA MASTERCARD" });
            variablesWhatMari.Add(new VariablesWhatsAppMari() { text = tipoCanal });

            // ***Se verifica que el socio no tenga una Tarjeta Activa
            verificaCliente = new clsConsumeWSCaptec().ConsultarClienteTarjeta(credencialesCAPTEC.URL, credencialesCAPTEC.Usuario, credencialesCAPTEC.Clave, cedulaSocio, out sMensaje, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                if (sMensajeError.Trim() == "NO EXISTE CLIENTE")
                {
                    if (verificaCliente == null)
                    {
                        //Se valida la informacion del Socio
                        if (datosSocio.sTipoIdentificacion == "" || datosSocio.sSexo == "" || datosSocio.sFechaNacimiento == "" || datosSocio.sEstadoCivil == "" ||
                            datosSocio.sCodNacionalidadCaptec == "" || datosSocio.sCodActividadEcoCaptec == "" || datosSocio.sCodCiudaCaptec == "" || datosSocio.sCodDireccion1 == "" ||
                            datosSocio.sDireccion1 == "" || datosSocio.sCodTelefono1 == "" || datosSocio.sTelefono1 == "" || datosSocio.sCodDireccion2 == "" ||
                            datosSocio.sDireccion2 == "" || datosSocio.sCodTelefono2 == "" || datosSocio.sTelefono2 == "" || email == "" ||
                            datosSocio.sToTalIngresos == "")
                        {
                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = "No se puede proceder con la Solicitud. Acérquese a la Cooperativa y actualice sus datos.";
                            respt.sRespuesta.TipoError = sEtiqueta;
                            return respt;
                        }
                        //Obtiene el Codigo Tabla Ingreso
                        double totIngresos = double.Parse(datosSocio.sToTalIngresos);
                        int totIngresosEnt = (int)totIngresos;
                        string tipoIngreso = getCodTablaIngreso(totIngresosEnt);

                        // ***Se arma los datos para crear ClientePrincipal en CAPTEC
                        sDatos = datosSocio.sTipoIdentificacion + "|";//-- TIPO IDENTIFICACION|
                        sDatos = sDatos + cedulaSocio + "|";//-- NUMERO IDENTIFICACION|
                        sDatos = sDatos + datosSocio.sPrimerNombre + "|";//--  PRIMER NOMBRE|
                        sDatos = sDatos + datosSocio.sSegundoNombre + "|";//-- SEGUNDO NOMBRE|
                        sDatos = sDatos + datosSocio.sApellidoPaterno + "|";//-- PRIMER APELLIDO|
                        sDatos = sDatos + datosSocio.sApellidoMaterno + "|";//-- SEGUNDO APELLIDO|
                        sDatos = sDatos + datosSocio.sSexo + "|";//-- CODIGO GENERO|
                        sDatos = sDatos + datosSocio.sFechaNacimiento + "|";//-- FECHA NACIMIENTO|
                        sDatos = sDatos + datosSocio.sEstadoCivil + "|";//-- CODIGO ESTADO CIVIL|
                        sDatos = sDatos + datosSocio.sCodNacionalidadCaptec + "|";//-- COD NACIONALIDAD|
                        sDatos = sDatos + datosSocio.sCodActividadEcoCaptec + "|";//-- COD ACTIVIDAD ECONOMICA|
                        sDatos = sDatos + tipoIngreso + "|";//-- COD TABLA INGRESO|     ///ddlTipoIngresos.SelectedValue
                        sDatos = sDatos + codigoSucursal + "|";//-- CODIGO OFICINA|
                        sDatos = sDatos + datosSocio.sCodCiudaCaptec + "|";//-- COD CIUDAD|
                        sDatos = sDatos + codigoSucursal + "|";//-- COD ENTREGA TARJETA|
                        sDatos = sDatos + codigoSucursal + "|";//-- COD ENTREGA ESTADO CUENTA|
                        sDatos = sDatos + datosSocio.sCodDireccion1 + "|";//-- COD DIRECCION 1|
                        sDatos = sDatos + datosSocio.sDireccion1 + "|";//-- DIRECCION 1|
                        sDatos = sDatos + datosSocio.sCodTelefono1 + "|";//-- COD TELEFONO 1|
                        sDatos = sDatos + datosSocio.sTelefono1 + "|";//-- NUMERO TELEFONO 1|
                        sDatos = sDatos + datosSocio.sCodDireccion2 + "|";//-- COD DIRECCION 2|
                        sDatos = sDatos + datosSocio.sDireccion2 + "|";//-- DIRECCION 2|
                        sDatos = sDatos + datosSocio.sCodTelefono2 + "|";//-- COD TELEFONO 2|
                        sDatos = sDatos + datosSocio.sTelefono2 + "|";//-- NUMERO TELEFONO 2|
                        sDatos = sDatos + email + "|";//-- EMAIL|
                        sDatos = sDatos + totIngresosEnt.ToString() + "|";//-- TOTAL INGRESOS|
                        sDatos = sDatos + ctaAhorroSocio;//-- NUMERO CUENTA.

                        //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
                        dataTC.GuardarTramasEntrada(cedulaSocio, "SOLICITUD", sDatos, nombreDispositivo, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = sMensajeError;
                            respt.sRespuesta.TipoError = sEtiqueta;
                            return respt;
                        }
                        //---

                        Conexion();
                        if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarSolicitud(true, "GRABAR", codEmpresa, codigoSucursal, codUsuario, datosSocio.sTipoIdentificacion,
                                                                                    datosSocio.sCedula, datosSocio.sPrimerNombre, datosSocio.sSegundoNombre, datosSocio.sApellidoPaterno, datosSocio.sApellidoMaterno,
                                                                                    datosSocio.sSexo, datosSocio.sFechaNacimiento, datosSocio.sEstadoCivil, datosSocio.sCodNacionalidadCaptec, datosSocio.sCodActividadEcoCaptec,
                                                                                    tipoIngreso, codigoSucursal, datosSocio.sCodCiudaCaptec, codigoSucursal, codigoSucursal,
                                                                                    datosSocio.sCodDireccion1, datosSocio.sDireccion1, datosSocio.sCodTelefono1, datosSocio.sTelefono1, datosSocio.sCodDireccion2, datosSocio.sDireccion2,
                                                                                    datosSocio.sCodTelefono2, datosSocio.sTelefono2, email, totIngresosEnt.ToString(), ctaAhorroSocio, "SOLICITUD", sDatos, nombreDispositivo,

                                                                                    //--DATOS WEB SERVICES
                                                                                    credencialesCAPTEC.URL + "servicio_tarjeta_principal.php?wsdl", credencialesCAPTEC.Usuario, credencialesCAPTEC.Clave, sDatos, out sCodigoCliente, out sMensajeErrorWebServices,
                                                                                    out sPVError, out sError)))
                        {
                            if (sPVError.Length == 0)
                            {
                                if (sMensajeErrorWebServices.Length == 0)
                                {
                                    dataTC.GuardarTramasSalida(cedulaSocio, "SOLICITUD", sDatos, "RESPUESTA : CLIENTE REGISTRADO " + "CODIGO CLIENTE: " + sCodigoCliente, nombreDispositivo, out sMensajeError, out sEtiqueta);
                                    if (sMensajeError.Length != 0)
                                    {
                                        respt.sRespuesta.CodigoError = "1";
                                        respt.sRespuesta.DescripcionError = sMensajeError;
                                        respt.sRespuesta.TipoError = sEtiqueta;
                                        return respt;
                                    }

                                    // ***Se actualiza TC_SOLICITUD, para agregar el CODIGO CLIENTE CAPTEC
                                    dataTC.UpdateCodigoCliente(int.Parse(sCodigoCliente), codEmpresa, codigoSocio, cedulaSocio, out sMensajeError, out sEtiqueta, out sCodeError);
                                    if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
                                    {
                                        respt.sRespuesta.CodigoError = sCodeError;
                                        respt.sRespuesta.DescripcionError = sMensajeError;
                                        respt.sRespuesta.TipoError = sEtiqueta;
                                        return respt;
                                    }

                                    // ***Datos Para crear la TC
                                    dataSocioTC.sCodCliente = sCodigoCliente;

                                    // ***Se ejecuta la Generacion del Plastico en CAPTEC
                                    CrearTarjeta(dataSocioTC, cedulaSocio, nombreDispositivo, codigoSucursal, credencialesCAPTEC.URL,
                                                credencialesCAPTEC.URL, credencialesCAPTEC.Clave, formaPago, out sMensajeError, out sEtiqueta, out sCodeError,
                                                out sNumeroTarjeta, out sMensaje, out sMensajeErrorWebServices, out sSecuenciaCoop,
                                            //--DATOS LUGAR ENTREGA
                                            codigoLugar, callePrin, numeroCasa, calleSec, referencia, tipoLugarEntrega);

                                    if (sMensajeError.Length == 0 && sEtiqueta.Length == 0 && sMensajeErrorWebServices.Length == 0)
                                    {
                                        respCreaTC.sCodSocio = codigoSocio;
                                        respCreaTC.sCedulaSocio = cedulaSocio;
                                        respCreaTC.sMensaje = sMensaje;
                                        respCreaTC.sNumeroTarjetaID = sNumeroTarjeta;
                                        respCreaTC.sSecuenciaCoop = sSecuenciaCoop;

                                        // ***Se genera documento de Solicitud TC
                                        clsRespuestasJSON respDocumento = new clsRespuestasJSON();
                                        Conexion();
                                        (new clsDocumentosTC()).GeneraDocSolicitudTC(sCodigoCliente, codigoSocio, codigoSucursal, cupoAsignado.ToString(), nombrePlastico, tipoLugarEntrega, direccionEntregaTC, out respDocumento, out rutaArchivo);

                                        if (respDocumento.CodigoError == "0")
                                        {
                                            //Se envía la notificación
                                            dataTC.sendMailSMSSolicitud(email, nombresSocio, nombreDispositivo, datosSocio.sTelefono1, codigoSocio, canal);

                                            //Se envía Notificación MARI
                                            //dataTC.sendNotificationMari(canal, "solicitud", codigoSocio, "SOLICITUD-TC", variablesWhatMari, out sEtiqueta, out sMensajeError);

                                            LogError.LogFile(new ErrorParams
                                            {
                                                CodigoSocio = codigoSocio,
                                                Forma = "WS_GENERAL - SOLICITUD TC",
                                                Mensaje = "SOLICITUD TC GENERADA CORRECTAMENTE |SECUENCIA: " + sSecuenciaCoop,
                                                IdDispositivo = "APP",
                                                Plataforma = "APP",
                                                Error = "SOLICITUD TC GENERADA CORRECTAMENTE"
                                            });

                                            respt.sRespuesta.CodigoError = "0";
                                            respt.sRespuesta.DescripcionError = "Su solicitud de Tarjeta de Crédito ha sido enviada."; ;
                                            respt.sRespuesta.TipoError = "GENERACION DE PLASTICO : OK";
                                            respt.sPayload = respCreaTC;
                                            return respt;
                                        }
                                        else
                                        {
                                            LogError.LogFile(new ErrorParams
                                            {
                                                CodigoSocio = codigoSocio,
                                                Forma = "WS_GENERAL",
                                                Mensaje = respDocumento.DescripcionError,
                                                IdDispositivo = "APP",
                                                Plataforma = "APP",
                                                Error = respDocumento.DescripcionError
                                            });

                                            respt.sRespuesta.CodigoError = respDocumento.CodigoError;
                                            respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                                            respt.sRespuesta.TipoError = "ERROR AL GENERAR DOCUMENTO DE SOLICITUD TC";
                                            return respt;
                                        }
                                    }
                                    else
                                    {
                                        LogError.LogFile(new ErrorParams
                                        {
                                            CodigoSocio = codigoSocio,
                                            Forma = "WS_CAPTEC",
                                            Mensaje = "ERROR AL CREAR LA TARJETA PRINCIPAL EN CAPTEC",
                                            IdDispositivo = "APP",
                                            Plataforma = "APP",
                                            Error = sMensajeErrorWebServices
                                        });

                                        respt.sRespuesta.CodigoError = "1";
                                        respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                                        respt.sRespuesta.TipoError = sMensajeErrorWebServices;
                                        return respt;
                                    }
                                }
                                else
                                {
                                    dataTC.GuardarTramasSalida(cedulaSocio, "SOLICITUD", sDatos, "MENSAJE CAPTEC: " + sMensajeErrorWebServices, nombreDispositivo, out sMensajeError, out sEtiqueta);
                                    if (sMensajeError.Length != 0)
                                    {
                                        respt.sRespuesta.CodigoError = "1";
                                        respt.sRespuesta.DescripcionError = sMensajeError;
                                        respt.sRespuesta.TipoError = sEtiqueta;
                                        return respt;
                                    }
                                    respt.sRespuesta.CodigoError = "1";
                                    respt.sRespuesta.DescripcionError = sMensajeErrorWebServices;
                                    respt.sRespuesta.TipoError = "MENSAJE CAPTEC: CLIENTE PRINCIPAL";
                                    return respt;
                                }
                            }
                            else
                            {
                                dataTC.GuardarTramasSalida(cedulaSocio, "SOLICITUD", sDatos, "MENSAJE BD: REGISTRAR CLIENTE " + sPVError, nombreDispositivo, out sMensajeError, out sEtiqueta);
                                if (sMensajeError.Length != 0)
                                {
                                    respt.sRespuesta.CodigoError = "1";
                                    respt.sRespuesta.DescripcionError = sMensajeError;
                                    respt.sRespuesta.TipoError = sEtiqueta;
                                    return respt;
                                }
                                //Retorno WS APPMOVIL
                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.DescripcionError = sPVError;
                                respt.sRespuesta.TipoError = "MENSAJE BD: SOLICITUD - REGISTRAR CLIENTE";
                                return respt;
                            }
                        }
                        else
                        {
                            dataTC.GuardarTramasSalida(cedulaSocio, "SOLICITUD", sDatos, "ERROR: REGISTRAR CLIENTE " + sError, nombreDispositivo, out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length != 0)
                            {

                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.DescripcionError = sMensajeError;
                                respt.sRespuesta.TipoError = sEtiqueta;
                                return respt;
                            }
                            //Retorno WS APPMOVIL
                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = sError;
                            respt.sRespuesta.TipoError = sEtiqueta;
                            return respt;
                        }
                    }
                }
                else
                {
                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = sMensajeError;
                    respt.sRespuesta.TipoError = sEtiqueta;
                    return respt;
                }
            }
            else
            {
                string codigoCliente;
                // ***Se obtiene el CODIGO CLIENTE CAPTEC de TC_SOLICITUD.
                dataTC.getCodigoClienteCaptec(codigoSocio, codEmpresa, cedulaSocio, out codigoCliente, out sMensajeError, out sEtiqueta, out sCodeError);
                if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
                {
                    respt.sRespuesta.CodigoError = sCodeError;
                    respt.sRespuesta.DescripcionError = sMensajeError;
                    respt.sRespuesta.TipoError = sEtiqueta;
                    return respt;
                }

                //**
                //Si ya esta creado el Cliente Principal y Tarjeta Principal en Captec y solo necesita generar el Documento Solicitud TC y Enviar la notificacion
                //**
                //if (verificaCliente != null && (new clsDataSolicitudTC()).getSolicitudTCSocio(codigoSocio, codEmpresa, out sMensajeError, out sEtiqueta))
                //{
                //    // ***Se genera documento de Solicitud TC
                //    clsRespuestasJSON respDocumento = new clsRespuestasJSON();
                //    Conexion();
                //    (new clsDocumentosTC()).GeneraDocSolicitudTC(codigoCliente, codigoSocio, codigoSucursal, cupoAsignado.ToString(), nombrePlastico, tipoLugarEntrega, direccionEntregaTC, out respDocumento, out rutaArchivo);
                //    if (respDocumento.CodigoError == "0")
                //    {
                //        respCreaTC.sCodSocio = codigoSocio;
                //        respCreaTC.sCedulaSocio = cedulaSocio;
                //        respCreaTC.sMensaje = sMensaje;
                //        respCreaTC.sNumeroTarjetaID = sNumeroTarjeta;
                //        respCreaTC.sSecuenciaCoop = sSecuenciaCoop;

                //        //Se envía la notificación
                //        //dataTC.sendMailSMSSolicitud(email, nombresSocio, nombreDispositivo, datosSocio.sTelefono1, codigoSocio, canal);
                //        log.Info("Ruta archivo............: "+rutaArchivo);
                //        LogError.LogFile(new ErrorParams
                //        {
                //            CodigoSocio = codigoSocio,
                //            Forma = "WS_GENERAL - SOLICITUD TC",
                //            Mensaje = "SOLICITUD TC GENERADA CORRECTAMENTE |SECUENCIA: " + sSecuenciaCoop,
                //            IdDispositivo = "APP",
                //            Plataforma = "APP",
                //            Error = "SOLICITUD TC GENERADA CORRECTAMENTE"
                //        });

                //        respt.sRespuesta.CodigoError = "0";
                //        respt.sRespuesta.DescripcionError = "Su solicitud de Tarjeta de Crédito ha sido enviada.";
                //        respt.sRespuesta.TipoError = "GENERACION DE PLASTICO : OK";
                //        respt.sPayload = respCreaTC;
                //        return respt;
                //    }
                //    else
                //    {
                //        LogError.LogFile(new ErrorParams
                //        {
                //            CodigoSocio = codigoSocio,
                //            Forma = "WS_GENERAL - GENERAR DOCUMENTO SOLICITUD TC",
                //            Mensaje = respDocumento.DescripcionError,
                //            IdDispositivo = "APP",
                //            Plataforma = "APP",
                //            Error = respDocumento.DescripcionError
                //        });

                //        respt.sRespuesta.CodigoError = "1";
                //        respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                //        respt.sRespuesta.TipoError = "ERROR AL GENERAR DOCUMENTO DE SOLICITUD TC";
                //        respt.sPayload = null;
                //        return respt;
                //    }
                //}
                //Se ejecuta siempre y cuando ocurrio un error al Generar el Plastico
                //else if (verificaCliente != null)
                if (verificaCliente != null)
                {
                    // ****Se verifica que no tenga la TC Creada en la BD Crea. Esto para la solicitud de TC
                    var jsonResp = recursosSolicitud.SocioTieneTajetaActivaCrea(codigoSocio);
                    if (jsonResp.CodigoError == "0")
                    {
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "LA SOLICITUD DE TARJETA DE CRÉDITO YA FUE PROCESADA";
                        respt.sRespuesta.TipoError = sEtiqueta;
                        return respt;
                    }
                    else
                    {
                        if (sMensajeError.Trim() == "EMPTY")
                        {
                            // ***Datos Para crear la TC
                            dataSocioTC.sCodCliente = codigoCliente;

                            // ***Se ejecuta la Creacion de la Tarjeta Principal en CAPTEC                              
                            CrearTarjeta(dataSocioTC, cedulaSocio, nombreDispositivo, codigoSucursal, credencialesCAPTEC.URL,
                                    credencialesCAPTEC.Usuario, credencialesCAPTEC.Clave, formaPago, out sMensajeError, out sEtiqueta, out sCodeError,
                                    out sNumeroTarjeta, out sMensaje, out sMensajeErrorWebServices, out sSecuenciaCoop,
                                //--DATOS LUGAR ENTREGA
                                codigoLugar, callePrin, numeroCasa, calleSec, referencia, tipoLugarEntrega);

                            if (sMensajeError.Length == 0 && sEtiqueta.Length == 0 && sMensajeErrorWebServices.Length == 0)
                            {
                                respCreaTC.sCodSocio = codigoSocio;
                                respCreaTC.sCedulaSocio = cedulaSocio;
                                respCreaTC.sMensaje = sMensaje;
                                respCreaTC.sNumeroTarjetaID = sNumeroTarjeta;
                                respCreaTC.sSecuenciaCoop = sSecuenciaCoop;

                                // ***Se genera documento de Solicitud TC
                                clsRespuestasJSON respDocumento = new clsRespuestasJSON();
                                Conexion();
                                (new clsDocumentosTC()).GeneraDocSolicitudTC(codigoCliente, codigoSocio, codigoSucursal, cupoAsignado.ToString(), nombrePlastico, tipoLugarEntrega, direccionEntregaTC, out respDocumento, out rutaArchivo);
                                if (respDocumento.CodigoError == "0")
                                {
                                    //Se envía la notificación
                                    dataTC.sendMailSMSSolicitud(email, nombresSocio, nombreDispositivo, datosSocio.sTelefono1, codigoSocio, canal);

                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = codigoSocio,
                                        Forma = "WS_GENERAL - SOLICITUD TC",
                                        Mensaje = "SOLICITUD TC GENERADA CORRECTAMENTE |SECUENCIA: " + sSecuenciaCoop,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = "SOLICITUD TC GENERADA CORRECTAMENTE"
                                    });

                                    respt.sRespuesta.CodigoError = "0";
                                    respt.sRespuesta.DescripcionError = "Su solicitud de Tarjeta de Crédito ha sido enviada.";
                                    respt.sRespuesta.TipoError = "GENERACION DE PLASTICO : OK";
                                    respt.sPayload = respCreaTC;
                                    return respt;

                                    //Se envía Notificación MARI
                                    //dataTC.sendNotificationMari(canal, "solicitud", codigoSocio, "SOLICITUD-TC", variablesWhatMari, out sEtiqueta, out sMensajeError);
                                }
                                else
                                {
                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = codigoSocio,
                                        Forma = "WS_GENERAL",
                                        Mensaje = respDocumento.DescripcionError,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = respDocumento.DescripcionError
                                    });

                                    respt.sRespuesta.CodigoError = "1";
                                    respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                                    respt.sRespuesta.TipoError = "ERROR AL GENERAR DOCUMENTO DE SOLICITUD TC";
                                    respt.sPayload = respCreaTC;
                                    return respt;
                                }
                            }
                            else
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio,
                                    Forma = "WS_CAPTEC",
                                    Mensaje = "ERROR AL CREAR LA TARJETA PRINCIPAL EN CAPTEC",
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sMensajeErrorWebServices
                                });

                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                                respt.sRespuesta.TipoError = sMensajeErrorWebServices;
                                return respt;
                            }
                        }
                        else
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = "ERROR AL RECUPERAR LA INFORMACION DEL CLIENTE PRINCIPAL CREADO : TC_TARJETAS_ACTIVAS" +
                                "",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sMensajeError
                            });

                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = sMensajeError;
                            respt.sRespuesta.TipoError = sEtiqueta;
                            return respt;
                        }
                    }
                }
            }
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL : REGISTRAR SOLICITUD TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE REALIZAR LA SOLICITUD TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            }); ;

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
            respt.sRespuesta.TipoError = "EXCEPTION : REGISTRAR SOLICITUD TC";
            return respt;
        }
    }

    /// <summary>
    /// Validacion de Requisitos al Solicitar una TC, antes del MODELO
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <returns></returns>
    public clsRespuestasJSON verificaReqSolTCNoModelo(string codigoSocio)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON
        {
            CodigoError = "0",
            DescripcionError = "",
            TipoError = "OK"
        };

        ParametroSistema psistema;
        var recursosPS = new RecursosParametrosSistema();

        try
        {
            // ***Consulta si el Socio tiene una SOLICITUD TC
            int flagSol = recursosTC.validaSolicitudTCVigenteSocio(codigoSocio, codEmpresa);
            if (flagSol == -1)
            {
                respt.CodigoError = "1";
                respt.TipoError = "VALIDACION SOLICITUD TC";
                respt.DescripcionError = "Ha ocurrido un error al validar la Solicitud de Tarjeta de Crédito";
                return respt;
            }

            //--Se obtiene informacion del Socio
            Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
            if (socio == null)
            {
                respt.CodigoError = "1";
                respt.TipoError = "ERROR DATOS SOCIO";
                respt.DescripcionError = "Ha ocurrido un error al obtener la información del Socio";
                return respt;
            }

            // ***Verifica si tiene Solicitud Negada
            string errorSolNegada;
            bool esSolicitudNegada = recursosSolicitud.validaSolicitudNegada(codigoSocio, out errorSolNegada);

            // ***CONSULTA VALIDACIONES PRESOLICITUD TC
            var listValidacionesSolTC = new List<ValidacionesPresolicitudTC>();
            clsRespuestasJSON<List<ValidacionesPresolicitudTC>> jsonGetReq = recursosTC.getValidacionesPresolicitudTC(codigoSocio, codEmpresa);

            if (jsonGetReq.sRespuesta.CodigoError != "0")
            {
                respt.CodigoError = jsonGetReq.sRespuesta.CodigoError;
                respt.DescripcionError = jsonGetReq.sRespuesta.DescripcionError;
                respt.TipoError = "WS_GENERAL";
                return respt;
            }
            listValidacionesSolTC = jsonGetReq.sPayload;

            var jsonResp = recursosSolicitud.SocioTieneTajetaActivaCrea(codigoSocio);
            if (jsonResp.CodigoError == "0")//---SI TIENE TARJETA ACTIVA : TC_TARJETAS_ACTIVAS
            {
                //---Valida si tiene una Tarjeta Activa en CAPTEC
                return recursosSolicitud.verificaTCActivaSocio(codigoSocio);
            }
            else if (listValidacionesSolTC.Count > 0) //---VALIDACIONES GENERALES AL SOLICITAR LA TARJETA
            {
                foreach (ValidacionesPresolicitudTC error in listValidacionesSolTC)
                {
                    log.Info("|CODIGO_SOCIO: " + codigoSocio + " |REQUISITO: " + error.id + " |DESCRIPCION: " + error.mensaje + "\n\n");
                }

                foreach (ValidacionesPresolicitudTC error in listValidacionesSolTC)
                {
                    if (error.id == "EDAD" && error.mensaje.Length > 0)
                    {
                        respt.CodigoError = "0";
                        respt.DescripcionError = error.mensaje;
                        respt.TipoError = "VALIDACION SOLICITUD TC: EDAD";
                        return respt;
                    }

                    if (error.id == "VINCULADO" && error.mensaje.Length > 0)
                    {
                        respt.CodigoError = "0";
                        respt.DescripcionError = error.mensaje;
                        respt.TipoError = "VALIDACION SOLICITUD TC: SOCIO VINCULADO";
                        return respt;
                    }

                    if (error.id == "EXTRANJERO" && error.mensaje.Length > 0)
                    {
                        respt.CodigoError = "0";
                        respt.DescripcionError = error.mensaje;
                        respt.TipoError = "VALIDACION SOLICITUD TC: SOCIO EXTRANJERO";
                        return respt;
                    }

                    if (error.id == "DEUDOR" && error.mensaje.Length > 0)
                    {
                        respt.CodigoError = "0";
                        respt.DescripcionError = error.mensaje;
                        respt.TipoError = "VALIDACION SOLICITUD TC: SOCIO DEUDOR";
                        return respt;
                    }

                    if (error.id == "GARANTE" && error.mensaje.Length > 0)
                    {
                        respt.CodigoError = "0";
                        respt.DescripcionError = error.mensaje;
                        respt.TipoError = "VALIDACION SOLICITUD TC: SOCIO GARANTE";
                        return respt;
                    }
                }
            }
            else if (esSolicitudNegada && errorSolNegada == "OK")
            { //SOLICITUD NEGADA Y HAYA PASADO 30 DIAS DESDE LA ULTIMA CONSULTA A EQUIFAX. EL SOCIO PUEDE VOLVER A SOLICITAR LA TC
                respt.CodigoError = "EMPTY";
                respt.DescripcionError = "Socio genera nueva solicitud";
                respt.TipoError = "NUEVA_SOLICITUD";
                return respt;
            }
            else if (flagSol == 1)//SOLICITUD TC GENERADA
            {
                if (errorSolNegada == "TC_NEGADA_VIGENTE")
                {
                    string paramMsgSolNegada = "VALIDACONSULTAEQUI360SOL";
                    var recursosParametroSistema = new RecursosParametrosSistema();
                    var paramsistema = recursosParametroSistema.getParametroSistema(paramMsgSolNegada, codCanal, codProducto);
                    if (paramsistema == null)
                    {
                        respt.CodigoError = "1";
                        respt.TipoError = "ERROR CONSULTA PSISTEMA";
                        respt.DescripcionError = "Error al obtener PARAMETRO_SISTEMA: " + paramMsgSolNegada;
                        return respt;
                    }

                    respt.CodigoError = "0";
                    respt.DescripcionError = paramsistema.sValorTexto;
                    respt.TipoError = "SOLICTUD_NEGADA";
                }
                else
                {
                    psistema = recursosPS.getParametroSistema("VALIDACONSULTAEQUI360SOL", codCanal, codProducto);
                    if (psistema == null)
                    {
                        respt.CodigoError = "1";
                        respt.TipoError = "ERROR CONSULTA PSISTEMA";
                        respt.DescripcionError = "Ha ocurrido un error al obtener el parametro VALIDACONSULTAEQUI360SOL";
                        return respt;
                    }
                    respt.CodigoError = "0";
                    respt.DescripcionError = psistema.sValorTexto;
                }
            }
            else //---VERIFICA EL RESULTADO DE EVALUACION EQUIFAX
            {
                clsDatosSocioEquifax datosSocioEqui = new clsDatosSocioEquifax();
                string sMensajeErrorEqui, sEtiquetaEqui, sCodeErrorEqui;

                clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
                datosSocioEqui = dataTC.getDatosSocioEquifax(socio.Id, out sMensajeErrorEqui, out sEtiquetaEqui, out sCodeErrorEqui);
                if (datosSocioEqui == null && sCodeErrorEqui.Trim() != "EMPTY")
                {
                    respt.CodigoError = sCodeErrorEqui;
                    respt.TipoError = sEtiquetaEqui;
                    respt.DescripcionError = sMensajeErrorEqui;
                    return respt;
                }
                else
                {
                    //--Socio no tiene consulta a EQUIFAX 360
                    if (sCodeErrorEqui.Trim() == "EMPTY")
                    {
                        respt.CodigoError = "EMPTY";
                        respt.DescripcionError = "SOCIO NO TIENE TARJETA DE CRÉDITO";
                        respt.TipoError = "SIN DATA EQ360";
                    }
                }

                if (datosSocioEqui != null)
                {
                    int cupoAproEqui;
                    if (datosSocioEqui.cupoAprobado != "0")
                    {
                        double cupoAproEquiAux = double.Parse(datosSocioEqui.cupoAprobado);
                        cupoAproEqui = (int)cupoAproEquiAux;
                    }
                    else
                    {
                        cupoAproEqui = 0;
                    }

                    //--ANALISTA Ó ANALISTA SIN INFORMACION
                    if (datosSocioEqui.resultadoEvaluacion == 0 || datosSocioEqui.resultadoEvaluacion == 1)
                    {
                        psistema = recursosPS.getParametroSistema("VALIDACONSULTAEQUI360SOL", codCanal, codProducto);
                        if (psistema == null)
                        {
                            respt.CodigoError = "1";
                            respt.TipoError = "ERROR CONSULTA PSISTEMA";
                            respt.DescripcionError = "Ha ocurrido un error al obtener el parametro VALIDACONSULTAEQUI360SOL";
                            return respt;
                        }
                        respt.CodigoError = "0";
                        respt.DescripcionError = psistema.sValorTexto;
                        respt.TipoError = "INFO EQ360 ANALISTA";
                    }
                    //--RECHAZADO
                    else if (datosSocioEqui.resultadoEvaluacion == 3)
                    {
                        respt.CodigoError = "1";
                        respt.DescripcionError = "Ud cuenta con una consulta realizada. Para más información comuníquese con nuestro contact center 07500 5500.";
                        respt.TipoError = "INFO EQ360 RECHAZADA";
                    }
                    //--NUEVA SOLICITUD/REALIZA DE NUEVO EL PROCESO DE SOLICITUD
                    else
                    {
                        respt.CodigoError = "EMPTY";
                        respt.DescripcionError = "SOCIO NO TIENE TARJETA DE CRÉDITO";
                        respt.TipoError = "NUEVA SOL TC";
                    }
                }
            }
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : VALIDACIONES PRESOLICITUD TC",
                Mensaje = "Error al validar si el Socio tiene una Tarjeta de Crédito Activa.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respt.CodigoError = "3";
            respt.DescripcionError = "Error al validar si el Socio tiene una Tarjeta de Crédito Activa";
            respt.TipoError = "EXCEPTION : VALIDACIONES PRESOLICITUD TC";
            return respt;
        }
    }

    /// <summary>
    /// Metodo para validar requisitos Anteriores y del Modelo en Solicitudes de TC
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <param name="codigoProducto"></param>
    /// <param name="montoSolicitado"></param>
    /// <returns></returns>
    public clsRespuestasJSON<VeredictoRequisitosSolicitudTC> VerificaRequisitosSolicitud(string codigoSocio, int codigoProducto, decimal montoSolicitado, int canal, int usuario, int sucursalUsuario)
    {
        clsRespuestasJSON<VeredictoRequisitosSolicitudTC> respt = new clsRespuestasJSON<VeredictoRequisitosSolicitudTC>()
        {
            sPayload = null,
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "Sin errores",
                TipoError = "OK"
            }
        };

        clsProcedimientosSolicitudTC procSol;
        VeredictoRequisitosSolicitudTC veredictoReq = new VeredictoRequisitosSolicitudTC()
        {
            Requisitos = new List<CumpleRequisitoPoliticaSolicitudTC>(),
            CumpleRequisitos = true,
            MensajeNoCumple = "Socio cumple con todos los requisitos.",
            Veredicto = "OK",
            idConsulta = 0,
            Continua = 1
        };

        try
        {
            #region //--Se obtiene los datos del Socio para validar los requisitos que el socio debe cumplir al Solicitar una TC
            var respJSON = new clsRespuestasJSON();
            Conexion();
            procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            InfoSocioModeloTC infoSocio = procSol.ObtenerDatosSocioModeloTC(int.Parse(codEmpresa), codigoSocio, out respJSON, out sErrorLog);
            if (respJSON.CodigoError != "0" && sErrorLog.Length > 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "DATOS DEL SOCIO PARA EL ANALISIS DEL MODELO DE TC",
                    Mensaje = sErrorLog,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sErrorLog
                });

                respt.sPayload = null;

                respt.sRespuesta.CodigoError = respJSON.CodigoError;
                respt.sRespuesta.TipoError = respJSON.TipoError;
                respt.sRespuesta.DescripcionError = respJSON.DescripcionError;

                return respt;
            }
            #endregion

            #region //--VALIDACIONES GENERALES ANTES DE VALIDAR REQUISITOS TC
            //--Tarjeta Activa
            var jsonResp = recursosSolicitud.SocioTieneTajetaActivaCrea(codigoSocio);
            if (jsonResp.CodigoError == "0")//--Socio tiene registro de TC activa en CREA: TC_TARJETAS_ACTIVAS
            {
                var respJsonTCActiva = recursosSolicitud.verificaTCActivaSocio(codigoSocio);//Esto valida en CAPTEC

                respt.sRespuesta.CodigoError = "10"/*respJsonTCActiva.CodigoError*/;
                respt.sRespuesta.TipoError = respJsonTCActiva.TipoError;
                respt.sRespuesta.DescripcionError = respJsonTCActiva.DescripcionError;

                //veredictoReq.CumpleRequisitos = false;
                // veredictoReq.MensajeNoCumple = respJsonTCActiva.DescripcionError;
                //respt.sPayload = veredictoReq;
                respt.sPayload = null;
                return respt;
            }

            //--Verefica si el socio ya tiene consulta y no cumplio Requisitos
            Conexion();
            procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            long exiteReqNoCumple = procSol.VerificaRequisitosNoCumpleSocio(long.Parse(codigoSocio), out sError);
            if (sError.Length != 0)
            {
                respt.sPayload = null;

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.TipoError = "SOLICITUD TC";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener información del Socio.";
                return respt;
            }
            else
            {
                if (exiteReqNoCumple > 0)
                {
                    respt.sPayload = null;

                    respt.sRespuesta.CodigoError = "10";
                    respt.sRespuesta.TipoError = "SOLICITUD TC";
                    respt.sRespuesta.DescripcionError = "Estimado(a) socio(a), Ud. cuenta con una solicitud de tarjeta de crédito, para más información acérquese a nuestras oficinas.";
                    return respt;
                }
            }

            //--Valida Solicitud Vigente
            int flagSol = recursosTC.validaSolicitudTCVigenteSocio(codigoSocio, codEmpresa);
            if (flagSol == -1)
            {
                //veredictoReq.CumpleRequisitos = false;
                //veredictoReq.MensajeNoCumple = "Ha ocurrido un error al validar la Solicitud de Tarjeta de Crédito";
                //veredictoReq.Veridicto = "ERROR";
                //respt.sPayload = veredictoReq;
                respt.sPayload = null;

                respt.sRespuesta.CodigoError = "10";
                respt.sRespuesta.TipoError = "SOLICITUD TC";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al validar la Solicitud de Tarjeta de Crédito";
                return respt;
            }
            else if (flagSol == 1)
            {
                //veredictoReq.CumpleRequisitos = false;
                //veredictoReq.MensajeNoCumple = "Estimado(a) socio(a), Ud. cuenta con una solicitud de tarjeta de crédito, un asesor se pondrá en contacto.";
                //respt.sPayload = veredictoReq;
                respt.sPayload = null;

                respt.sRespuesta.CodigoError = "10";
                respt.sRespuesta.TipoError = "SOLICITUD TC";
                respt.sRespuesta.DescripcionError = "Estimado(a) socio(a), Ud. cuenta con una solicitud de tarjeta de crédito, un asesor se pondrá en contacto.";
                return respt;
            }

            //--Valida que solo puede realizar una consulta al mes si no cumple las Reglas de negocio
            Conexion();
            procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            if (canal != 4)
            {

                int verifica = procSol.VerificaConsultaModelo(int.Parse(codEmpresa), long.Parse(codigoSocio));

            if (verifica == -1)
            {
                //veredictoReq.CumpleRequisitos = false;
                //veredictoReq.MensajeNoCumple = "Ha ocurrido un error al verificar la consulta al Modelo TC.";
                //veredictoReq.Veridicto = "ERROR";
                //respt.sPayload = veredictoReq;
                respt.sPayload = null;

                respt.sRespuesta.CodigoError = "10";
                respt.sRespuesta.TipoError = "SOLICITUD TC";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al verificar la consulta al Modelo TC.";
                return respt;
            }
            else
            {
                if (verifica > 0)
                {
                    //veredictoReq.CumpleRequisitos = false;
                    //veredictoReq.MensajeNoCumple = "Estimado(a) Socio(a), ud solo dispone de una consulta por mes.";
                    //respt.sPayload = veredictoReq;
                    respt.sPayload = null;

                    respt.sRespuesta.CodigoError = "10";
                    respt.sRespuesta.TipoError = "SOLICITUD TC";
                    respt.sRespuesta.DescripcionError = "Estimado(a) socio(a), Ud. cuenta con una solicitud de tarjeta de crédito, para más información acérquese a nuestras oficinas.";
                    return respt;
                    }
                }
            }
            #endregion

            #region //--Se obtiene los requisitos que se requiere validar en el Modelo de TC
            var requisitosModelo = recursosSolicitud.GetRequisitosModeloTC(long.Parse(codigoSocio), codigoProducto, 1);
            if (requisitosModelo.requisitos == null)
            {
                veredictoReq.CumpleRequisitos = false;
                veredictoReq.MensajeNoCumple = requisitosModelo.sRespuesta.DescripcionError;
                veredictoReq.Veredicto = "ERROR";
                respt.sPayload = veredictoReq;

                respt.sRespuesta.CodigoError = requisitosModelo.sRespuesta.CodigoError;
                respt.sRespuesta.TipoError = requisitosModelo.sRespuesta.TipoError;
                respt.sRespuesta.DescripcionError = requisitosModelo.sRespuesta.DescripcionError;
                return respt;
            }
            #endregion

            #region //--Verifica que el Socio cumpla con todos los requisitos.
            CumpleRequisitoPoliticaSolicitudTC cumpleReq;

            foreach (RequisitosModeloTC req in requisitosModelo.requisitos)
            {
                //---Persona natural
                if (req.codigo == 49)
                {
                    bool cumple = true;
                    string mensaje = "Socio es una persona natural.";
                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();

                    if (infoSocio.datosGenerales.tipoPersona != "N")
                    {
                        cumple = false;
                        mensaje = "Socio es una persona jurídica.";
                    }

                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //---Documento de apertura, cédula
                else if (req.codigo == 54)
                {
                    bool cumple = true;
                    string mensaje = "Documento de apertura de cuenta del Socio es una cédula.";
                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();

                    if (!infoSocio.datosGenerales.tipoIdentificacion.Equals("C"))
                    {
                        cumple = false;
                        mensaje = "Documento de apertura de cuenta del Socio no es una cédula.";
                    }

                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //---Socio extranjero
                else if (req.codigo == 13)
                {
                    bool cumple = true;
                    string mensaje = "Socio es nacido en ECUADOR.";
                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();

                    if (infoSocio.datosGenerales.codigoPais != 1)
                    {
                        cumple = false;
                        mensaje = "Socio extranjero, su país de nacimiento es " + infoSocio.datosGenerales.nombrePais + ".";
                    }

                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //---Edad del Socio
                else if (req.codigo == 2)
                {
                    //Se lee las condiciones para el Requisito
                    procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet condiciones = procSol.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);
                    if (sError.Length == 0)
                    {
                        if (condiciones.Tables[0].Rows.Count > 0)
                        {
                            bool cumple = true;
                            string mensaje = "";

                            for (int i = 0; i < condiciones.Tables[0].Rows.Count; i++)
                            {
                                int condicional = int.Parse(condiciones.Tables[0].Rows[i]["CONDICIONAL"].ToString());
                                int num_reg = int.Parse(condiciones.Tables[0].Rows[i]["NUMERO_REGISTRO"].ToString());

                                //--Valida primera condicion
                                if (infoSocio.datosGenerales.anios < condicional && num_reg == 1)
                                {
                                    cumple = false;
                                }
                                //--Valida segunda condicion
                                else if (infoSocio.datosGenerales.anios >= condicional && num_reg == 2)
                                {
                                    cumple = false;
                                }
                            }

                            cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                            if (!cumple)
                            {
                                mensaje = "Socio no cumple con el requisito de edad.";
                            }
                            else
                            {
                                mensaje = "Socio cumple con el requisito de edad. Tiene " + infoSocio.datosGenerales.anios + " años, " + infoSocio.datosGenerales.mes + " mes(es) y " + infoSocio.datosGenerales.dias + " días.";
                            }

                            cumpleReq.Codigo = req.codigo.ToString();
                            cumpleReq.Descripcion = req.nombre;
                            cumpleReq.Cumple = cumple;
                            cumpleReq.Mensaje = mensaje;
                            cumpleReq.MostrarPantalla = false;
                            cumpleReq.Restringe = true;
                            cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                            veredictoReq.Requisitos.Add(cumpleReq);
                        }
                    }
                }
                //---Socio fallecido
                else if (req.codigo == 53)
                {
                    bool cumple = true;
                    string mensaje = "Socio(a) no fallecido(a).";

                    var recursosCommons = new RecursosCommonsService();

                    if (infoSocio.datosGenerales.tipoIdentificacion.Equals("C"))
                    {
                        var jsonValida = recursosCommons.ValidacionSocioFallecido(infoSocio.datosGenerales.cedula, long.Parse(codigoSocio));

                        if (!jsonValida.sRespuesta.CodigoError.Equals("0"))
                        {
                            cumple = false;
                            mensaje = jsonValida.sRespuesta.DescripcionError;
                        }
                    }
                    else
                    {
                        if (infoSocio.datosGenerales.tipoIdentificacion.Equals("P") || infoSocio.datosGenerales.tipoIdentificacion.Equals("R"))
                        {
                            cumple = false;
                            mensaje = "No registra cédula de identidad para validar socio fallecido.";
                        }
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> cedula: " + infoSocio.datosGenerales.cedula + " Parametro 2=> codigo_socio: " + codigoSocio;
                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //---Fondos en cuenta de certificados
                else if (req.codigo == 50)
                {
                    bool cumple = true;
                    string mensaje = "Socio cumple con certificados de aportación.";

                    //Se lee las condiciones para el Requisito
                    procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet condiciones = procSol.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);
                    if (sError.Length == 0)
                    {
                        if (condiciones.Tables[0].Rows.Count > 0)
                        {
                            int condicional = int.Parse(condiciones.Tables[0].Rows[0]["CONDICIONAL"].ToString());

                            if (infoSocio.datosGenerales.saldoCtaCertificados < condicional)
                            {
                                cumple = false;
                                mensaje = "Socio no cumple con certificados de aportación.";
                            }
                        }
                        else
                        {
                            cumple = false;
                            mensaje = "No se encontrarón las condiciones para el requisito.";
                        }
                    }
                    else
                    {
                        cumple = false;
                        mensaje = sError;
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC()
                    {
                        Codigo = req.codigo.ToString(),
                        Descripcion = req.nombre,
                        Cumple = cumple,
                        Mensaje = mensaje,
                        MostrarPantalla = false,
                        Restringe = true,
                        parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio
                    };

                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //--Flujo de caja
                else if (req.codigo == 51)
                {
                    bool cumple = true;
                    string mensaje = "Socio cumple con el requisito de Flujo de caja.";

                    if (infoSocio.datosGenerales.flujoCaja <= 0)
                    {
                        cumple = false;
                        mensaje = "No cumple con el Flujo de caja, su valor es de $" + Convert.ToDecimal(infoSocio.datosGenerales.flujoCaja).ToString("##,##0.00") + ".";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC()
                    {
                        Codigo = req.codigo.ToString(),
                        Descripcion = req.nombre,
                        Cumple = cumple,
                        Mensaje = mensaje,
                        MostrarPantalla = false,
                        Restringe = true,
                        parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio
                    };

                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //--Patrimonio
                else if (req.codigo == 7)
                {
                    bool cumple = true;
                    string mensaje = "";

                    if (infoSocio.datosGenerales.patrimonio <= 0)
                    {
                        cumple = false;
                        mensaje = "Socio no cumple con Patrimonio, su valor es de $" + Convert.ToDecimal(infoSocio.datosGenerales.patrimonio).ToString("##,##0.00") + ".";
                    }
                    else
                    {
                        mensaje = "Socio cumple con Patrimonio, su valor es de $" + Convert.ToDecimal(infoSocio.datosGenerales.patrimonio).ToString("##,##0.00") + ".";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC()
                    {
                        Codigo = req.codigo.ToString(),
                        Descripcion = req.nombre,
                        Cumple = cumple,
                        Mensaje = mensaje,
                        MostrarPantalla = false,
                        Restringe = true,
                        parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio
                    };

                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //--Afiliado al IESS
                else if (req.codigo == 52)
                {
                    bool cumple = true;
                    string mensaje = "";

                    if (true)
                    {
                        cumple = false;
                        mensaje = "Pendiente implementar la revisión de afiliación al IESS";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC()
                    {
                        Codigo = req.codigo.ToString(),
                        Descripcion = req.nombre,
                        Cumple = cumple,
                        Mensaje = mensaje,
                        MostrarPantalla = false,
                        Restringe = true,
                        parametrosValidaRegla = "Parametro 1=> cedula: " + infoSocio.datosGenerales.cedula
                    };

                    veredictoReq.Requisitos.Add(cumpleReq);
                }
                //--Vinculados
                else if (req.codigo == 6)
                {
                    bool cumple = true;
                    string mensaje = "";
                    if (infoSocio.socioVinculado.errorVinculado.Length == 0)
                    {
                        cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                        if (infoSocio.socioVinculado.vinculado.Length > 0 || infoSocio.socioVinculado.conyugueVinculado.Length > 0)
                        {
                            cumple = false;
                            mensaje = "Socio vinculado.";
                        }
                        else
                        {
                            mensaje = "Socio no vinculado.";
                        }

                        cumpleReq.Codigo = req.codigo.ToString();
                        cumpleReq.Descripcion = req.nombre;
                        cumpleReq.Cumple = cumple;
                        cumpleReq.Mensaje = mensaje;
                        cumpleReq.MostrarPantalla = false;
                        cumpleReq.Restringe = false;
                        cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio + " Parametro 2=> cedula: " + infoSocio.datosGenerales.cedula;
                        veredictoReq.Requisitos.Add(cumpleReq);
                    }
                }
            }
            #endregion

            #region //--Obtengo el Id de consulta
            //--Obtengo el Id de Consulta por Procedimiento
            Conexion();
            procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            long idConsulta = procSol.ObtenerIdConsulta(out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "MODELO TC: ID DE CONSULTA MODELO",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.TipoError = "ERROR";
                respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al obtener el ID de consulta";
                respt.sPayload = null;
                return respt;
            }
            #endregion

            #region //--Confirmo Veredicto de los Requisitos
            int totalCumpleRequisitos = 0;
            int totalRequisitos = veredictoReq.Requisitos.Count;
            bool sociocumpleRequisitos = false;

            for (int i = 0; i < veredictoReq.Requisitos.Count; i++)
            {
                if (veredictoReq.Requisitos[i].Cumple)
                    totalCumpleRequisitos++;
            }

            if (totalRequisitos == totalCumpleRequisitos)
                sociocumpleRequisitos = true;
            else
                sociocumpleRequisitos = false;

            //--Seteo el id de Consulta
            veredictoReq.idConsulta = idConsulta;

            //--Verifico si los requisitos que no cumple el socio es: SOCIO FALLECIDO, SOCIO CON PASAPORTE, SOCIO MENOR DE EDAD, PERSONA JURÍDICA (PARA REPORTE)
            List<int> ReqNoAptos = new List<int> { 53, 13, 2, 49 };
            string observacionNoCumple = "";

            bool continua = true;
            for (int i = 0; i < veredictoReq.Requisitos.Count; i++)
            {
                foreach (int rna in ReqNoAptos)
                {
                    if (!veredictoReq.Requisitos[i].Cumple && (int.Parse(veredictoReq.Requisitos[i].Codigo) == rna))
                    {
                        if (infoSocio.datosGenerales.tipoIdentificacion.Equals("P") && rna == 13)
                        {
                            observacionNoCumple += "Socio con pasaporte.\t";
                            continua = false;
                        }
                        else if (infoSocio.datosGenerales.anios < 18 && rna == 2)
                        {
                            observacionNoCumple += "Socio menor de edad.\t";
                            continua = false;
                        }
                        else if (rna == 53)
                        {
                            continua = false;
                            observacionNoCumple += veredictoReq.Requisitos[i].Mensaje + "\t";
                        }
                        else if (rna == 49)
                        {
                            continua = false;
                            observacionNoCumple += veredictoReq.Requisitos[i].Mensaje + "\t";
                        }
                    }
                }
            }

            if (!continua)
                veredictoReq.Continua = 0;

            //--Almaceno Información en la tabla: COOPCREA.TC_NOCUMPLE_REQUISITOS
            if (veredictoReq.Continua == 0)
            {
                bool saveNoCumpleReq = recursosSolicitud.GuardaSocioNoCumpleRequisitos(idConsulta, long.Parse(codigoSocio), observacionNoCumple, canal);
                if (!saveNoCumpleReq)
                {
                    respt.sRespuesta.CodigoError = "2";
                    respt.sRespuesta.TipoError = "ERROR";
                    respt.sRespuesta.DescripcionError = "Ha ocurrido un error al guardar resultado de requisitos que no cumple el Socio";
                    respt.sPayload = null;
                    return respt;
                }
            }

            //--Si no cumple con los requisitos
            if (!sociocumpleRequisitos)
            {
                string msgVeredicto = "Estimado(a) Socio(a), ud no cumple con los requisitos para solicitar la Tarjeta de Crédito. Para más información acérquese a nuestras oficinas.";
                veredictoReq.CumpleRequisitos = false;
                veredictoReq.MensajeNoCumple = msgVeredicto;
                veredictoReq.Veredicto = "De los " + totalRequisitos + " requisitos que el socio debe cumplir para solicitar una Tarjeta de Crédito, el socio cumple con " + totalCumpleRequisitos + ".";

                ////--Genero la solicitud del modelo
                //bool saveSolModelo = recursosSolicitud.GuardaSolicitudModelo(sucursalUsuario, long.Parse(codigoSocio), canal);
                //if (!saveSolModelo)
                //{
                //    respt.sRespuesta.CodigoError = "2";
                //    respt.sRespuesta.TipoError = "ERROR";
                //    respt.sRespuesta.DescripcionError = "Ha ocurrido un error al guardar la solicitud.";
                //    respt.sPayload = null;
                //    return respt;
                //}

                respt.sRespuesta.DescripcionError = msgVeredicto;
                respt.sRespuesta.TipoError = "NO CUMPLE REQUISTIOS";
            }
            //--Socio si cumple con los requisitos y procede a consultar a EQUIFAX 360. Y continua con el flujo de la Solicitud
            else
            {
                //--Socio no tiene tarjeta
                veredictoReq.CumpleRequisitos = true;
                respt.sRespuesta.CodigoError = "99";
                respt.sRespuesta.DescripcionError = "Socio no tiene tarjeta";
                respt.sRespuesta.TipoError = "CUMPLE PASO 1";
            }
            #endregion

            #region //--Guardo la auditoria de los REQUISITOS que cumple o no el Socio
            Conexion();
            procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (procSol.GuardarAuditoriaReglasModelo(long.Parse(codigoSocio), int.Parse(codEmpresa), codigoProducto, veredictoReq.Requisitos, canal, idConsulta, infoSocio.datosGenerales.cedula, veredictoReq.CumpleRequisitos, "R", sucursalUsuario, out sPVError, out sError))
            {
                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    //---Si todo es OK
                    //respt.sRespuesta.CodigoError = "0";
                    //respt.sRespuesta.TipoError = "OK";
                    respt.sPayload = veredictoReq;
                }
            }
            else
            {
                if (sPVError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "MODELO TC: GUARDAR AUDITORIA DE REGLAS DE NEGOCIO",
                        Mensaje = sPVError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respt.sRespuesta.CodigoError = "2";
                    respt.sRespuesta.TipoError = "ERROR";
                    respt.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al guardar la auditoria del analisis de las reglas de negocio";
                    respt.sPayload = null;
                    return respt;
                }

                if (sError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "MODELO TC: GUARDAR AUDITORIA DE REGLAS DE NEGOCIO",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "2";
                    respt.sRespuesta.TipoError = "ERROR";
                    respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al guardar la auditoria del analisis de las reglas de negocio";
                    respt.sPayload = null;
                    return respt;
                }
            }
            #endregion

            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : VALIDACIONES PRESOLICITUD TC",
                Mensaje = "Error al validar los requisitos del Modelo.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al validar los requisitos del Modelo.";
            respt.sRespuesta.TipoError = "EXCEPTION : VALIDACIONES REQUISITOS MODELO";
            return respt;
        }
    }

    public clsRespuestasJSON<List<NombrePlastico>> ListarNombresPlastico(string codigoSocio)
    {
        clsRespuestasJSON<List<NombrePlastico>> respt = new clsRespuestasJSON<List<NombrePlastico>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        List<NombrePlastico> nombresPlastico = new List<NombrePlastico>();
        string sMensajeError, sEtiqueta;
        dataTC.getNombresPlastico(codigoSocio, codEmpresa, out sMensajeError, out sEtiqueta, out nombresPlastico);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = "0";
            respt.sPayload = nombresPlastico;
        }
        else
        {
            respt.sRespuesta.CodigoError = "ERROR";
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;
    }

    public clsRespuestasJSON<DireccionSocio> consultaDireccionSocio(string codigoSocio, string tipoDireccion)
    {
        clsRespuestasJSON<DireccionSocio> respt = new clsRespuestasJSON<DireccionSocio>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        DireccionSocio direccionSocio = new DireccionSocio();
        direccionSocio = dataTC.getDireccionSocio(codigoSocio, tipoDireccion, out sMensajeError, out sEtiqueta);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = "0";
            respt.sPayload = direccionSocio;
        }
        else
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;
    }

    public clsRespuestasJSON<List<CuentasSocios>> ListarCuentasSocio(string codigoSocio)
    {
        clsRespuestasJSON<List<CuentasSocios>> respuesta = new clsRespuestasJSON<List<CuentasSocios>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "OK",
                TipoError = ""
            },
        };

        List<CuentasSocios> cuentas = recursosSolicitud.GetCuentasSocio(codigoSocio);
        if (cuentas == null)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.TipoError = "ERROR";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener las cuentas del socio.";
        }
        else
        {
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "OK";
            respuesta.sPayload = cuentas;
        }
        return respuesta;
    }

    #region CREAR TC
    protected void CrearTarjeta(DataCreacionTCSocio dataSocioTC, string cedulaSocio, string nombreMaquina, string codSucursal, string URL,
                                string sUsuario, string sPassword, string sFormaPago, out string sMensajeError, out string sEtiqueta,
                                out string sCodeError,
                                //**Respuesta WS CAPTEC
                                out string sNumeroTarjeta, out string sMensaje, out string sMensajeErrorWebServices, out string sSecuenciaCoop,
                                //--DATOS LUGAR ENTREGA
                                string codigoLugar, string callePrin, string numeroCasa, string calleSec, string referencia, string tipoLugarEntrega)
    {
        sMensajeError = ""; sEtiqueta = ""; sCodeError = "";
        string sDatos = "";
        sNumeroTarjeta = ""; sMensaje = ""; sMensajeErrorWebServices = ""; sSecuenciaCoop = "";

        clsDataSolicitudTC clsdataTC = new clsDataSolicitudTC();
        try
        {
            sDatos = dataSocioTC.sCodCliente + "|"
                    + dataSocioTC.sCodOficina + "|"
                    + dataSocioTC.sCodVendedor + "|"
                    + dataSocioTC.sNombrePlastico + "|"
                    + dataSocioTC.sBIN + "|"
                    + dataSocioTC.sCodAfinidad + "|"
                    + dataSocioTC.sCupo + "|"
                    + dataSocioTC.sCodModoDebito;


            //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
            clsdataTC.GuardarTramasEntrada(cedulaSocio, "CREAR TARJETA", sDatos, nombreMaquina, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                sCodeError = "1";
                return;
            }
            //---

            Conexion();
            if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CrearTarjeta("GRABAR", codEmpresa, codSucursal, codUsuario, dataSocioTC.sCodSocio, dataSocioTC.sCodCliente,
                                                                                                    dataSocioTC.sCodOficina, dataSocioTC.sCodVendedor, dataSocioTC.sNombrePlastico, dataSocioTC.sBIN, dataSocioTC.sCodAfinidad, dataSocioTC.sCupo,
                                                                                                    dataSocioTC.sCodModoDebito, "0000", dataSocioTC.sNumeroCtaSocio, nombreMaquina, sFormaPago,

                                                                                                    //--DATOS WEB SERVICES
                                                                                                    URL + "servicio_tarjeta_principal.php?wsdl", sUsuario, sPassword, sDatos, out sNumeroTarjeta, out sMensaje, out sMensajeErrorWebServices,
                                                                                                    out sSecuenciaCoop, out sPVError, out sError)))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        clsdataTC.GuardarTramasSalida(cedulaSocio, "CREAR TARJETA", sDatos, sMensaje + " SEC: " + sSecuenciaCoop, nombreMaquina, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            sCodeError = "1";
                            return;
                        }

                        ActualizarTarjeta(sSecuenciaCoop, sNumeroTarjeta, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            sCodeError = "1";
                            return;
                        }

                        // ***Se guarda el Lugar de Entrega TC
                        clsdataTC.SaveLugarEntregaTC(codEmpresa, dataSocioTC.sCodSocio, codigoLugar, callePrin, numeroCasa, calleSec,
                                                  referencia, tipoLugarEntrega, "NUMERO_SOLICITUD", out sMensajeError, out sEtiqueta, out sCodeError);
                        if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = dataSocioTC.sCodSocio,
                                Forma = "WS_GENERAL - SOLICITUD TC",
                                Mensaje = "ERROR AL GUARDAR EL LUGAR DE ENTREGA TC",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sMensajeError
                            });

                            sCodeError = "1";
                            return;
                        }
                    }
                    else
                    {
                        clsdataTC.GuardarTramasSalida(cedulaSocio, "CREAR TARJETA", sDatos, "MENSAJE WS " + sMensajeErrorWebServices, nombreMaquina, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            sCodeError = "1";
                            return;
                        }
                        sMensajeError = sPVError;
                        sEtiqueta = "MENSAJE WS : CREAR TARJETA";
                        return;
                    }
                }
                else
                {
                    clsdataTC.GuardarTramasSalida(cedulaSocio, "CREAR TARJETA", sDatos, "MENSAJE BD : CREAR TARJETA " + sPVError, nombreMaquina, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        sCodeError = "1";
                        return;
                    }
                    sMensajeError = sPVError;
                    sEtiqueta = "MENSAJE BD : CREAR TARJETA";
                    return;
                }
            }
            else
            {
                if (sError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length != 0)
                    {
                        clsdataTC.GuardarTramasSalida(cedulaSocio, "CREAR TARJETA", sDatos, "MENSAJE WS " + sMensajeErrorWebServices, nombreMaquina, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            sCodeError = "1";
                            return;
                        }
                    }
                }
                else
                {
                    clsdataTC.GuardarTramasSalida(cedulaSocio, "CREAR TARJETA", sDatos, "ERROR : CREAR TARJETA" + sError, nombreMaquina, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        sCodeError = "1";
                        return;
                    }
                    sCodeError = "1";
                    sEtiqueta = "ERROR : CREAR TARJETA";
                    sMensajeError = sError;
                }
            }
        }
        catch (Exception ex)
        {

            clsdataTC.GuardarTramasSalida(cedulaSocio, "CREAR TARJETA", sDatos, "Exception : CREAR TARJETA" + ex.Message, nombreMaquina, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                sCodeError = "1";
                return;
            }

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CREAR TARJETA",
                Mensaje = "Ha ocurrido un error al momento de procesar la información",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sCodeError = "3";
            sEtiqueta = "Exception : CREAR TARJETA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información.";
        }
    }

    private void ActualizarTarjeta(string sSecuenciaCoop, string sNumeroTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            Conexion();
            if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ActualizaTarjeta(codEmpresa, sSecuenciaCoop, sNumeroTarjeta, out sPVError, out sError)))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : ACTUALIZAR TARJETA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR TARJETA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : ACTUALIZAR TARJETA",
                Mensaje = "Ha ocurrido un error al momento de procesar la información",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sCodeError = "3";
            sEtiqueta = "Exception: ACTUALIZAR TARJETA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información.";
        }
    }
    #endregion

    #region Obtiene el codigo de ingreso, esto es para CAPTEC
    protected string getCodTablaIngreso(int totalIngresos)
    {
        string cod = "";
        if (totalIngresos > 0 && totalIngresos <= 400)
        {
            cod = "01"; //BAJO
        }
        else if (totalIngresos > 400 && totalIngresos <= 800)
        {
            cod = "02"; //MEDIO
        }
        else if (totalIngresos > 800 && totalIngresos <= 1500)
        {
            cod = "03"; //MEDIO ALTO
        }
        else if (totalIngresos > 1500 && totalIngresos <= 2800)
        {
            cod = "04"; //ALTO 1
        }
        else if (totalIngresos > 2800 && totalIngresos <= 4200)
        {
            cod = "05"; //ALTO 2
        }
        else if (totalIngresos > 4200 && totalIngresos <= 6000)
        {
            cod = "06"; //ALTO 3
        }
        else if ((totalIngresos > 6000 && totalIngresos <= 8000) || totalIngresos >= 8000)
        {
            cod = "07"; //SUPERIOR
        }
        return cod;
    }
    #endregion

    public clsRespuestasJSON<List<Lugar>> ListarLugares(string descripcion, int offset = 0, int numberOfRows = 10)
    {
        clsRespuestasJSON<List<Lugar>> respt = new clsRespuestasJSON<List<Lugar>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };
        try
        {
            Conexion();
            clsIngresoSocios consultas = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            List<Lugar> lugares = new List<Lugar>();
            lugares = consultas.ObtenerLugares(descripcion, offset, numberOfRows, out sMensajeError);

            if (!string.IsNullOrEmpty(sMensajeError))
            {
                respt.sRespuesta.CodigoError = "0";
                respt.sRespuesta.TipoError = "LUGARES : OK";
                respt.sPayload = lugares;
            }
            else
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = sMensajeError;
                respt.sRespuesta.TipoError = "ERROR AL OBTENER LUGARES";
            }
            return respt;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "[Exception] Ocurrió un error al obtener lugares.";
            return respt;
        }
    }

    public clsRespuestasJSON<List<Agencias>> ListarAgencias(string codigoEmpresa)
    {
        clsRespuestasJSON<List<Agencias>> respt = new clsRespuestasJSON<List<Agencias>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        List<Agencias> agencias = new List<Agencias>();
        string sMensajeError, sEtiqueta;
        dataTC.getListadoAgencias(codigoEmpresa, out sMensajeError, out sEtiqueta, out sCodeError, out agencias);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sPayload = agencias;
        }
        else
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;
    }

    public clsRespuestasJSON<List<Agencias>> ListarAgenciasCiudad(string codigoEmpresa, string codigoCiudad, string codigoProvincia)
    {
        clsRespuestasJSON<List<Agencias>> respt = new clsRespuestasJSON<List<Agencias>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        List<Agencias> agencias = new List<Agencias>();
        string sMensajeError, sEtiqueta;
        dataTC.getListadoAgenciasCiudad(codigoEmpresa, codigoCiudad, codigoProvincia, out sMensajeError, out sEtiqueta, out sCodeError, out agencias);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sPayload = agencias;
        }
        else
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;
    }

    public clsRespuestasJSON<List<Ciudades>> ListarCiudades(string codigoEmpresa)
    {
        clsRespuestasJSON<List<Ciudades>> respt = new clsRespuestasJSON<List<Ciudades>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        List<Ciudades> ciudades = new List<Ciudades>();
        string sMensajeError, sEtiqueta;
        dataTC.getListadoCiudades(codigoEmpresa, out sMensajeError, out sEtiqueta, out sCodeError, out ciudades);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sPayload = ciudades;
        }
        else
        {
            respt.sRespuesta.CodigoError = sCodeError;
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;
    }

    public clsRespuestasJSON ValidaConsultaEquifax(string codigoSocio, string cedula)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        var recursosTC = new RecursosTarjetasCredito();
        var dataEquifax = new clsDatosSocioEquifax();

        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        ParametroSistema psistema = new ParametroSistema();

        dataEquifax = recursosTC.ConsultaDatosSocioEquifax(cedula, codigoSocio);

        if (dataEquifax == null)
        {
            respt.CodigoError = "1";
            respt.TipoError = "DATA SOCIO EQUIFAX";
            respt.DescripcionError = "Ocurrio un error al obtener la información del Socio";
            return respt;
        }

        if (dataEquifax.resultadoEvaluacion == 0 || dataEquifax.resultadoEvaluacion == 1)
        {//ANALISTA SIN INFORMACIÓN ó ANALISTA 

            psistema = dataTC.getParametroSistema("RESPUESTAEQUIFAXANALISTA", codCanal, codProducto, out sMensajeError, out sEtiqueta, out sCodeError);
            if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            {
                respt.CodigoError = "ERROR";
                respt.TipoError = sEtiqueta;
                respt.DescripcionError = sMensajeError;
                return respt;
            }

            respt.CodigoError = "1";
            respt.TipoError = "ANALISTA";
            respt.DescripcionError = psistema.sValorTexto;
            return respt;
        }
        else if (dataEquifax.resultadoEvaluacion == 3)
        {//RECHAZADO

            psistema = dataTC.getParametroSistema("SOLICITUDRECHAZADA", codCanal, codProducto, out sMensajeError, out sEtiqueta, out sCodeError);
            if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            {
                respt.CodigoError = "1";
                respt.TipoError = sEtiqueta;
                respt.DescripcionError = sMensajeError;
                return respt;
            }

            respt.CodigoError = "3";
            respt.TipoError = "RECHAZADO";
            respt.DescripcionError = psistema.sValorTexto;
            return respt;
        }
        else
        {
            respt.CodigoError = "2";
            respt.TipoError = "APROBADO";
            respt.DescripcionError = "El flujo de Solicitud de Tarjeta de Crédito continua.";
            return respt;
        }

    }

    public clsRespuestasJSON<string> ObtenerContrato(string codigoLugar, string tipoDireccion, long codigoSocio)
    {
        var recursos = new RecursosTarjetasCredito();
        return recursos.ObtenerContrato(codigoLugar, tipoDireccion, codigoSocio);
    }

    public clsRespuestasJSON<RespCreacionTCSocio> GenerarSolicitud(string codigoSocio, string cedulaSocio, string codigoSucursal, string tipoPago, string formaPago,
                                                                 string codDireccionEntrega, string nombrePlastico, int cupoAsignado, string ctaAhorroSocio, string nombreDispositivo,
                                                                 string codigoLugar, string callePrin, string numeroCasa, string calleSec, string referencia,
                                                                 string tipoLugarEntrega, string email, string canal, string tipoSolicitud, string estadoSolicitud,
                                                               string ipOrigen, string imei, string sistemaoperativo, string codigoUsuario, string sOficialAsesor )
    {
        clsRespuestasJSON<RespCreacionTCSocio> respt = new clsRespuestasJSON<RespCreacionTCSocio>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        RespCreacionTCSocio respCreaTC = new RespCreacionTCSocio();
        RespVerificaCliente verificaCliente = new RespVerificaCliente();
        string sMensaje = "";
        string rutaArchivo;
        string fechaSolicitud = System.DateTime.Today.ToString();
        tipoLugarEntrega = tipoLugarEntrega.ToUpper();
        string direccionEntregaTC;

        //--Se obtiene datos del Socio
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio.ToString());
        if (socio == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "ERROR WS EQ360";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener información del Socio.";
            return respt;
        }

        //Reemplazo cedula, codigo_sucursal, email
        cedulaSocio = socio.Id;
        /*if (int.Parse(canal) != 4)
            codigoSucursal = codigoLugar/*Convert.ToString(socio.CodigoSucursal);*/
        email = socio.Email;

        //--Se valida el número de cédula del Socio
        if (!socio.Id.Trim().Equals(cedulaSocio.Trim()))
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "DATOS SOCIOS";
            respt.sRespuesta.DescripcionError = "La cédula no corresponde al socio.";
            return respt;
        }

        //--Se obtiene las direcciones del socio. TRABAJO y DOMICILIO
        if (codDireccionEntrega.Equals("01") || codDireccionEntrega.Equals("02"))
        {
            try
            {
                clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
                DireccionSocio direccionSocio = dataTC.getDireccionSocio(codigoSocio, codDireccionEntrega, out sMensajeError, out sEtiqueta);

                if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
                {
                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Direcciones: Ha ocurrido un error al obtener información del Socio.";
                    respt.sRespuesta.TipoError = sEtiqueta;
                    return respt;
                }

                //Reemplazo datos de la direccion
                callePrin = direccionSocio.sCallePrincipal;
                numeroCasa = direccionSocio.sNumeracion;
                calleSec = direccionSocio.sCalleSecundaria;
                referencia = direccionSocio.sReferencia;
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "EXCEPTION WS_GENERAL : OBTIENE DIRECCION SOCIO",
                    Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE REALIZAR LA SOLICITUD TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex
                });

                respt.sRespuesta.CodigoError = "3";
                respt.sRespuesta.DescripcionError = "Direcciones: Ha ocurrido un error al obtener información del Socio.";
                respt.sRespuesta.TipoError = sEtiqueta;
                return respt;
            }
        }

        //--Se obtiene el nombre de la Agencia. Esto para generar el documento de Solicitud TC
        //log.Info("CODIGO_LUGAR....:" + codigoLugar + "\n");
        if (codDireccionEntrega == "0")
        {
            Conexion();
            string sqlNomAgencia = String.Format("SELECT * FROM COOPCREA.SIFV_SUCURSALES WHERE CODIGO_SUCURSAL = {0} AND CODIGO_EMPRESA = 1", codigoLugar);
            DataSet ds = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarDatosSql(sqlNomAgencia, out sError);
            if (ds.Tables[0].Rows.Count == 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL - SOLICITUD TC",
                    Mensaje = "ERROR AL OBTENER EL NOMBRE DE LA AGENCIA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "CONSULTAR NOMBRE AGENCIA";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el nombre de la Agencia";
                return respt;
            }
            //--Reemplazo direcciones, lugar entrega AGENCIA
            callePrin = ds.Tables[0].Rows[0]["DIRECCION"].ToString();
            numeroCasa = "S/N";
            calleSec = "Nombre Agencia: " + ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
            referencia = "Ciudad: " + ds.Tables[0].Rows[0]["CIUDAD"].ToString();

            direccionEntregaTC = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString().Trim();
        }
        else
        {
            direccionEntregaTC = callePrin + " " + numeroCasa + " " + calleSec;
        }

        //Se obtiene los Datos de EQUIFAX 360
        Conexion();
        string sqlEQUIFAX = String.Format(@"SELECT
                                                rm.score           score_modelo,
                                                decode(rm.rating_code, 0, 'RECHAZADO', 1, 'ANALISTA',
                                                       2, 'A', 3, 'AA', 4,
                                                       'AAA')      segmentacion_modelo,
                                                'TARJETA STANDARD' tipo_producto,
                                                sc.s410_score      score_equifax,
                                                rm.cupo_asignado,
                                                ''                 modelo,
                                                ''                 resultadoevaluacion,
                                                '0'                ingresos,
                                                '0'                restagastofinanciero,
                                                '0'                capacidaddepago
                                            FROM
                                                vimacoop.pers_personas                    a
                                                LEFT JOIN vimacoop.pers_personas_naturales          pn ON pn.codigo_persona = a.codigo_persona
                                                INNER JOIN coopcrea.tc_resultado_modelo              rm ON rm.codigo_socio = a.codigo_persona
                                                                                              AND rm.codigo_empresa = 1
                                                                                              AND rm.fecha_registro = (
                                                    SELECT
                                                        MAX(fecha_registro)
                                                    FROM
                                                        coopcrea.tc_resultado_modelo
                                                    WHERE
                                                            codigo_socio = a.codigo_persona
                                                        AND codigo_empresa = 1
                                                )
                                                INNER JOIN datacred.datamodel_cab_consulta           cab ON cab.ccon_codigosocio = a.codigo_persona
                                                                                                  AND cab.ccon_codigoempresa = 1
                                                INNER JOIN datacred.datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta
                                                INNER JOIN datacred.datamodel_trama_xml_score_v4_v10 sc ON sc.s410_id_tramaxml = det.txml_id_tramaxml
                                                                                                           AND sc.s410_numero_identificacion = cab.ccon_numero_identificacion
                                            WHERE
                                                    a.codigo_persona = {0} 
                                                AND cab.ccon_codigo_equifax = (
                                                    SELECT
                                                        MAX(ccon_codigo_equifax)
                                                    FROM
                                                        datacred.datamodel_cab_consulta
                                                    WHERE
                                                            ccon_numero_identificacion = cab.ccon_numero_identificacion
                                                        AND ccon_codigosocio = cab.ccon_codigosocio
                                                )
                                                AND cab.ccon_codigosocio = {1}
                                                AND cab.ccon_codigoempresa = {2}
                                                AND det.txml_metodo = 'ObtenerReporte360'"
                            , codigoSocio, codigoSocio, codEmpresa);
        DataSet dsEquifaxSocio = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).CargarDatosSql(sqlEQUIFAX, out sError);
        if (dsEquifaxSocio.Tables[0].Rows.Count == 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_GENERAL - SOLICITUD TC",
                Mensaje = "ERROR AL OBTENER DATOS EQUIFAX 360 SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "CONSULTAR DATOS CALIFICACION EQUIFAX";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la información del Buró de Crédito";
            return respt;
        }

        CalificacionEquifax calificacionEquifax = new CalificacionEquifax();
        try
        {
            calificacionEquifax.resultadoEvaluacion = dsEquifaxSocio.Tables[0].Rows[0]["RESULTADOEVALUACION"].ToString();
            calificacionEquifax.modelo = dsEquifaxSocio.Tables[0].Rows[0]["MODELO"].ToString();
            calificacionEquifax.segmentacion = dsEquifaxSocio.Tables[0].Rows[0]["SEGMENTACION_MODELO"].ToString();
            calificacionEquifax.ingresos = dsEquifaxSocio.Tables[0].Rows[0]["INGRESOS"].ToString();
            calificacionEquifax.restaGastoFinanciero = dsEquifaxSocio.Tables[0].Rows[0]["RESTAGASTOFINANCIERO"].ToString();
            calificacionEquifax.capacidadPago = dsEquifaxSocio.Tables[0].Rows[0]["CAPACIDADDEPAGO"].ToString();
            calificacionEquifax.modeloTarjeta = dsEquifaxSocio.Tables[0].Rows[0]["TIPO_PRODUCTO"].ToString();
            calificacionEquifax.cupoSugerido = dsEquifaxSocio.Tables[0].Rows[0]["CUPO_ASIGNADO"].ToString();
            calificacionEquifax.scoreDeudor = long.Parse(dsEquifaxSocio.Tables[0].Rows[0]["SCORE_EQUIFAX"].ToString());
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL : CONSULTAR DATOS EQUIFAX",
                Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR CALIFICACION EQUIFAX",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            }); ;

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la información del Buró de Crédito";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTAR DATOS CALIFICACION EQUIFAX";
            return respt;
        }

        //Variables de Retorno WS CAPTEC
        string sNumeroTarjeta = ""; string sSecuenciaCoop = "";

        clsDataSolicitudTC clsdataTC = new clsDataSolicitudTC();
        var recursosTC = new RecursosTarjetasCredito();

        //--Se valida que el socio no tenga una Solicitud
        int flagSol = recursosTC.validaSolicitudTCVigenteSocio(codigoSocio, codEmpresa);
        if (flagSol == -1)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "VALIDACION SOLICITUD TC";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al validar la Solicitud de Tarjeta de Crédito";
            return respt;
        }
        else if (flagSol == 1)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "VALIDACION SOLICITUD TC";
            respt.sRespuesta.DescripcionError = "LA SOLICITUD DE TARJETA DE CRÉDITO YA FUE PROCESADA";
            return respt;
        }

        // ***Se obtiene el BIN de Mastercard
        string BIN = "";
        var psistema = clsdataTC.getParametroSistema("BINMASTERCARD", codCanal, codProducto, out sMensajeError, out sEtiqueta, out sCodeError);
        if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = sEtiqueta;
            respt.sRespuesta.DescripcionError = sMensajeError;
            return respt;
        }
        else
        {
            BIN = psistema.sValorNumero;
        }

        //---Para seter el codigo de Usuario
        if (int.Parse(canal) != 4)
            codigoUsuario = codUsuario;

        // ***Para obtener el codigo Vendedor por Canal
        string nombreCanal;
        if (canal == "1")
            nombreCanal = "APP";
        else
            nombreCanal = "WEB";

        string outNumeroSolicitud;

        //--Se obtiene la Información Financiera del Socio
        DataSet dsInfoFinSocio = new DataSet();
        dsInfoFinSocio = recursosTC.infoFinancieraSocio(codigoSocio, codEmpresa);
        if (dsInfoFinSocio == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "INFORMACIÓN FINANCIERA DEL SOCIO";
            respt.sRespuesta.DescripcionError = "Error al obtener la información finaciera del Socio";
            return respt;
        }

        try
        {
            // ***Se obtiene los datos del Socio para crear CLIENTE PRINCIPAL (COOPCREA.TC_SOLICITUD)
            DatosSocio datosSocio = new DatosSocio();
            datosSocio = clsdataTC.getDatosSocioCrearClientePrincipal(codigoSocio, out sMensajeError, out sEtiqueta, out sCodeError);
            if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = sEtiqueta;
                respt.sRespuesta.DescripcionError = sMensajeError;
                return respt;
            }

            string nombresSocio = datosSocio.sApellidoPaterno + " " + datosSocio.sApellidoMaterno + " " + datosSocio.sPrimerNombre + " " + datosSocio.sSegundoNombre;

            //Se valida la informacion del Socio
            if (datosSocio.sTipoIdentificacion == "" || datosSocio.sSexo == "" ||
                datosSocio.sFechaNacimiento == "" || datosSocio.sEstadoCivil == "" || datosSocio.sCodNacionalidadCaptec == "" ||
                /*datosSocio.sCodActividadEcoCaptec == "" ||*/ datosSocio.sCodCiudaCaptec == "" || datosSocio.sCodDireccion1 == "" ||
                datosSocio.sDireccion1 == "" || datosSocio.sCodTelefono1 == "" || datosSocio.sTelefono1 == "" || datosSocio.sCodDireccion2 == "" ||
                datosSocio.sDireccion2 == "" || datosSocio.sCodTelefono2 == "" || datosSocio.sTelefono2 == "" || email == "" ||
                datosSocio.sToTalIngresos == "")
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "No se puede proceder con la Solicitud. Acérquese a la Cooperativa y actualice sus datos.";
                respt.sRespuesta.TipoError = sEtiqueta;
                return respt;
            }

            //--Se llena los comentarios 5C cuando la solicitud esta en estado R.
            List<Comentarios5C> listComentarios5C = new List<Comentarios5C>();
            if (estadoSolicitud.Trim() == "R")
            {
                listComentarios5C.Add(new Comentarios5C() { codigo = "01", observacion = "MODELO TC, SOCIO TIENE BUENA CALIFICACION" }); //CARÁCTER
                listComentarios5C.Add(new Comentarios5C() { codigo = "02", observacion = "MODELO TC, SOCIO TIENE INGRESOS SUSTENTABLES" }); //CAPACIDAD DE GESTIÓN
                listComentarios5C.Add(new Comentarios5C() { codigo = "03", observacion = "MODELO TC, SOCIO CUMPLE CON LOS INGRESOS" }); //CAPITAL
                listComentarios5C.Add(new Comentarios5C() { codigo = "04", observacion = "MODELO TC, SOCIO TIENE PORCENTAJE LIBRE PARA SUSTENTAR LA TARJETA DE CREDITO" }); //COLATERAL
                listComentarios5C.Add(new Comentarios5C() { codigo = "05", observacion = "MODELO TC, USO PERSONAL SE RECOMIENDA UN CUPO DE $ " + cupoAsignado }); //CONDICIONES

                //Obtiene el Codigo Tabla Ingreso
                double totIngresos = double.Parse(datosSocio.sToTalIngresos);
                int totIngresosEnt = (int)totIngresos;
                string tipoIngreso = getCodTablaIngreso(totIngresosEnt);

                datosSocio.sTipoIngreso = tipoIngreso;
                datosSocio.sNumeroCtaAhorro = ctaAhorroSocio;
                datosSocio.totalIngresos = totIngresosEnt;
            }

            #region ---INICIO SOLICITUD EN ESTADO P=PENDIENTE | R=REVISION
            int excepcion = 0; //Parametro que identifica si la solicitud tiene excepcion.
            string estadoTCRevision = "";//Parametro que indica que la solicitud pasa de P=Pendiente a R=Revision.
            string observaciones = "SOLICITUD TC - " + nombreCanal;
            if (estadoSolicitud.Trim().Equals("R") && tipoSolicitud.Equals("M"))
                estadoTCRevision = "R";

            if (estadoSolicitud.Trim().Equals("X") && tipoSolicitud.Equals("M"))
            {
                observaciones = "SOLICITUD TC - " + nombreCanal + ", CON EXCEPCIÓN";
                excepcion = 1;
            }

            Conexion();
            if ((new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarSolicitudFlujoVimaCoop(
                                    codEmpresa, "NEW", codigoSocio, fechaSolicitud, codigoUsuario, ctaAhorroSocio,
                                    formaPago, cupoAsignado.ToString(), BIN, tipoPago, nombrePlastico, tipoLugarEntrega, direccionEntregaTC,
                                    "N", "P", observaciones, codigoSucursal, "1", email, "N",
                                    nombreDispositivo, codigoUsuario, "txtTotalEndeudamiento 0", " txtCuotaMensual 0", "OBSERVACIONES 5C",
                                    dsInfoFinSocio, canal, calificacionEquifax, tipoSolicitud, listComentarios5C, datosSocio, estadoTCRevision, excepcion,
                                    //---Parametros para guardar el lugar de entrega
                                    codigoLugar, callePrin, numeroCasa, calleSec, referencia, tipoLugarEntrega,
                                    ipOrigen, imei, sistemaoperativo,
                                    out outNumeroSolicitud, out sPVError, out sError)))
            {
                if (sPVError.Length == 0)
                {
                    respCreaTC.sCodSocio = codigoSocio;
                    respCreaTC.sCedulaSocio = cedulaSocio;
                    respCreaTC.sMensaje = sMensaje;
                    respCreaTC.sNumeroTarjetaID = sNumeroTarjeta;
                    respCreaTC.sSecuenciaCoop = sSecuenciaCoop;
                    respCreaTC.sNumeroSolicitud = outNumeroSolicitud;

                    // ***Se genera documento de Solicitud TC
                    clsRespuestasJSON respDocumento = new clsRespuestasJSON();
                    //Conexion();
                    // (new clsDocumentosTC()).GeneraDocSolicitudTC(outNumeroSolicitud, codigoSocio, codigoSucursal, cupoAsignado.ToString(), nombrePlastico, tipoLugarEntrega, direccionEntregaTC.ToUpper(), out respDocumento, out rutaArchivo);

                    //--Obtengo el documento solicitud TC con el formato del FINANCIERO
                    GenerarDocumentosTC generaDocs = new GenerarDocumentosTC();
                    respDocumento = generaDocs.ImpresionSolicitud(outNumeroSolicitud, codigoSocio, out rutaArchivo);
                    if (respDocumento.CodigoError == "0")
                    {
                        log.Info("|SOCIO: " + codigoSocio + " |MENSAJE: SOLICITUD TC NRO.- " + outNumeroSolicitud + " GENERADA CORRECTAMENTE" + "\n\n");

                        #region//--Se digitaliza el documento de Solicitud
                        string CODIGO_OPCION = "TAR_SOLI_TARJETA", sSubCodigo = "DOC_TAR_SOLI_TARJETA", sNumeroImagenOut;
                        string documentoBase64 = RecursosCommonsService.getFileBase64(rutaArchivo);
                        byte[] sDocumento = System.Convert.FromBase64String(documentoBase64);

                        Conexion();
                        clsProcedimientosCommons procCommons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        bool saveDocument = procCommons.GuardarDocumentos(CODIGO_OPCION, sSubCodigo,
                                                                                         "35", "174", codigoSocio, outNumeroSolicitud,
                                                                                         sDocumento, "1", codigoUsuario,
                                                                                         "Solicitud_" + outNumeroSolicitud + ".pdf", "GRABAR", DateTime.Now.ToString("dd-MM-yyyy"), "", "0",
                                                                                         "", out sNumeroImagenOut, out sPVError, out sError);

                        if (sPVError.Length != 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = "MENSAJE BD : ERROR AL DIGITALIZAR DOCUMENTO SOLICITUD TC",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sPVError
                            });

                            respt.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al digitalizar el documento de la Solicitud.";
                            respt.sRespuesta.TipoError = "DIGITALIZACIÓN DE SOLICITUD TC";
                            respt.sPayload = respCreaTC;
                            return respt;
                        }

                        if (sError.Length != 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = "ERROR : ERROR AL DIGITALIZAR DOCUMENTO SOLICITUD TC",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sError
                            });

                            respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al digitalizar el documento de la Solicitud.";
                            respt.sRespuesta.TipoError = "DIGITALIZACIÓN DE SOLICITUD TC";
                            respt.sPayload = respCreaTC;
                            return respt;
                        }
                        #endregion

                        //Se envía la notificación
                        clsdataTC.sendMailSMSSolicitud(email, nombresSocio, nombreDispositivo, datosSocio.sTelefono1, codigoSocio, canal);
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "SOLICITUD REALIZADA CON ÉXITO.";
                        respt.sRespuesta.TipoError = "GENERACION DE SOLICITUD TC : OK";
                        respt.sPayload = respCreaTC;

                        //***** Registro de ejecutivo ******
                        RecursosSmart recursosSmart = new RecursosSmart();
                        if (sOficialAsesor != null && sOficialAsesor != "") recursosSmart.registroOficialAsesor(sOficialAsesor, "TCS_APP", null, 0, "", nombreCanal, codigoSocio, "1", 0, 0, null);

                        return respt;
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_GENERAL",
                            Mensaje = respDocumento.DescripcionError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = respDocumento.DescripcionError
                        });

                        respt.sRespuesta.CodigoError = respDocumento.CodigoError;
                        respt.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el documento de la Solicitud, intente nuevamente.";
                        respt.sRespuesta.TipoError = "ERROR AL GENERAR DOCUMENTO DE SOLICITUD TC";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "MENSAJE BD : ERROR AL GUARDAR LA SOLICITUD TC FLUJO VIMACOOP",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                    respt.sRespuesta.TipoError = "MENSAJE BD: GUARDAR SOLICITUD TC FLUJO VIMACOOP";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR : ERROR AL GUARDAR LA SOLICITUD TC FLUJO VIMACOOP",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
                respt.sRespuesta.TipoError = "ERROR : GUARDAR SOLICITUD TC FLUJO VIMACOOP";

            }
            #endregion ---FIN SOLICITUD EN ESTADO P=PENDIENTE
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL : REGISTRAR SOLICITUD TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE REALIZAR LA SOLICITUD TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ocurrio un error al enviar su solicitud, intente nuevamente.";
            respt.sRespuesta.TipoError = "EXCEPTION : REGISTRAR SOLICITUD TC";
            return respt;
        }
    }

    public clsRespuestasJSON<RespuestaBuroCredito> ReprocesaConsultaEquifax(string codigoSocio, string cedulaSocio, int codigoCanal, string nombreDispositivo, string usuario, string codigoIdentificacion, int codigoAgencia, int codigoSucursal, string esSocio)
    {
        var recursosReprocesoTramas = new RecursosReprocesaTramasEq360();
        return recursosReprocesoTramas.ReprocesaConsultaEquifax(codigoSocio, cedulaSocio, codigoCanal, nombreDispositivo, usuario, codigoIdentificacion, codigoAgencia, codigoSucursal, esSocio);
    }

    public clsRespuestasJSON ReprocesaTramaEquifax360()
    {
        var recursosReprocesaTramas = new RecursosReprocesaTramasEq360();
        return recursosReprocesaTramas.ReprocesaTramaEquifax360();
    }

    public clsRespuestasJSON ReimprimeSolicitudTC(string sNroSolicitud, string codigoSocio)
    {
        var recursosDocsTC = new GenerarDocumentosTC();
        string rutaArchivo = "";
        return recursosDocsTC.ImpresionSolicitud(sNroSolicitud, codigoSocio, out rutaArchivo);
    }

    public clsRespuestasJSON<VeredictoPoliticasSolicitudTC> VerificaPoliticasModeloTC(long codigoSocio, int codigoProducto, decimal montoSolicitado, int paso, int canal, long usuario, string terminal, long idConsulta, int sucursalUsuario)
    {
        return recursosSolicitud.VerificaPoliticasSolicitudTC(codigoSocio, codigoProducto, montoSolicitado, paso, canal, false, usuario, terminal, idConsulta, sucursalUsuario);
    }

    public clsRespuestasJSON<InfoSolicitudTC> ObtieneDatosSolicitud(string codigoSocio)
    {
        return recursosSolicitud.GetDataSolicitudTC(codigoSocio);
    }

    #region Ejecuta Pruebas de Modelo de Tarjetas de Crédito
    public clsRespuestasJSON<bool> SocioTipoAnalisisSolicitud(string codigoSocio)
    {
        clsRespuestasJSON<bool> respuesta = new clsRespuestasJSON<bool> { sPayload = false, sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "OK", DescripcionError = "Sin errores" } };
        bool analisisModelo;
        try
        {
            //**CAMBIO PARA QUE SIEMPRE SE ANALICE POR MODELO TC
            analisisModelo = true;

            //Se obtiene los socios para pruebas controladas 
            /*List<string> sociosTestModeloTC = recursosSolicitud.ObtenerSociosPruebasModelo();

            if (sociosTestModeloTC == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR SOCIOS PRUEBAS MODELO";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener información para pruebas del Modelo";

                analisisModelo = false;
                respuesta.sPayload = analisisModelo;
                return respuesta;
            }

            if (sociosTestModeloTC.Contains(codigoSocio))
            {
                analisisModelo = true;
            }
            else
            {
                analisisModelo = false;
            }*/

            respuesta.sPayload = analisisModelo;
            return respuesta;
        }
        catch (Exception ex)
        {
            analisisModelo = false;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL : SWITCH ANALISIS DE REQUISITOS",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE VALIDAR SI EL SOCIO SE ANALIZA POR MODELO O FLUJO ANTERIOR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sPayload = analisisModelo;
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR";
            respuesta.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al validar el tipo de analisis a los requisitos de la Solicitud.";

            return respuesta;
        }
    }

    //---Pruebas Masiva
    public clsRespuestasJSON TestingModeloTC()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Sin errores" };
        try
        {
            //--Obtiene el listado de Socios
            Conexion();
            clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet listSocios = proceduresSolTC.ObtieneListadoSociosTestModelo("M", out sError);

            if (sError.Length == 0)
            {
                if (listSocios.Tables[0].Rows.Count > 0)
                {
                    List<SociosRequestModelo> socios = new List<SociosRequestModelo>();
                    for (int i = 0; i < listSocios.Tables[0].Rows.Count; i++)
                    {
                        if (listSocios.Tables[0].Rows[i]["CEDULA"].ToString().Length != 0)
                        {
                            socios.Add(new SociosRequestModelo
                            {
                                codigoSocio = long.Parse(listSocios.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString()),
                                cedula = listSocios.Tables[0].Rows[i]["CEDULA"].ToString()
                            });
                        }
                    }
                    return this.GenerarLotesSociosTestModelo(socios);
                }
                else
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "EMPTY";
                    respuesta.DescripcionError = "No existe datos de Socios.";
                }
            }
            else
            {
                respuesta.CodigoError = "1";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            respuesta.CodigoError = "3";
            respuesta.TipoError = "Exception Test Modelo TC";
            respuesta.DescripcionError = ex.ToString();
            return respuesta;
        }
    }

    public clsRespuestasJSON GenerarLotesSociosTestModelo(List<SociosRequestModelo> datosReproceso)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "OK" };

        var a = datosReproceso.Count;
        bool condicion = true;
        int loteIncio = 0;
        int loteFin = 500;

        while (condicion)
        {
            var lote = new List<SociosRequestModelo>();
            if (loteFin > a)
            {
                loteFin = a;
                condicion = false;
            }
            for (int i = loteIncio; i < loteFin; i++)
            {
                lote.Add(datosReproceso[i]);
            }
            loteIncio = loteFin;
            loteFin = loteFin + 500;
            // Envio a procesar lote, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() =>
                ProcessTestModelo(lote)
            );
            thread.Start();
        }

        return respuesta;
    }

    //--Proceso Masivo
    public clsRespuestasJSON ProcessTestModelo(List<SociosRequestModelo> socios)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "OK" };
        clsProcedimientosSolicitudTC proceduresSolTC;

        try
        {
            //---Valida Consulta a Equifax
            log.Info("************PROCESA TEST MODELO TC************\n");
            log.Info("************1.- VERIFICA DATA EQUIFAX 360 ************\n");
            for (int i = 0; i < socios.Count; i++)
            {
                //log.Info("|SOCIO: " + socios[i].codigoSocio + " |CEDULA: " + socios[i].cedula + "\n");

                //--Verifica si el Socio tiene informacion de Equifax 360
                Conexion();
                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                if (!proceduresSolTC.VerificaDataEq360Socio(socios[i].cedula))
                {
                    this.getDataActualEquifax(socios[i].codigoSocio.ToString(), socios[i].cedula, "MOVIL-TEST MODELOTC", codUsuario, 5, "S", "C", out sMensajeError, out sEtiqueta, out sCodeError);
                    if (sCodeError.Equals("0") && sEtiqueta.Equals("OK"))
                    {
                        log.Info("SOCIO: " + socios[i].codigoSocio + " |DESC: Consulta a EQUIFAX 360 OK \n");
                    }
                    else
                    {
                        log.Info("SOCIO: " + socios[i].codigoSocio + " |DESC: Consulta a EQUIFAX 360 ERROR \n");
                    }
                }
                else
                {
                    log.Info("SOCIO: " + socios[i].codigoSocio + " |DESC: Tiene Data Equifax 360 \n");
                }
            }

            //--Obtiene Calificacion y Monto del Modelo
            log.Info("************2.- CONSULTA API MODELO. TOTAL: " + socios.Count + " ************\n");
            recursosSolicitud.ConsumeApiModeloTC(socios, 5, true, 3, "PROCESO-MASIVO", 0, out sError, 0);
            //--Consulta el Score y Cupo asignado por el Modelo

            Conexion();
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsResultadoModelo = proceduresSolTC.ObtieneResultadoModelo(out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "OBTIENE RESULTADO MODELO TC - PROCESO MASIVO",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
            }

            //--Valida las reglas de Negocio
            if (dsResultadoModelo != null)
            {
                int cont = 1;
                decimal decimalOut = 0;
                log.Info("************3.- VALIDA REGLAS DE NEGOCIO. TOTAL: " + dsResultadoModelo.Tables[0].Rows.Count + "************\n");
                for (int i = 0; i < dsResultadoModelo.Tables[0].Rows.Count; i++)
                {
                    long codSocio = long.Parse(dsResultadoModelo.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                    decimal monto = Decimal.TryParse(dsResultadoModelo.Tables[0].Rows[i]["CUPO_ASIGNADO"].ToString(), out decimalOut) ? decimalOut : 0;
                    int score = int.Parse(dsResultadoModelo.Tables[0].Rows[i]["SCORE"].ToString());
                    int rating_code = int.Parse(dsResultadoModelo.Tables[0].Rows[i]["RATING_CODE"].ToString());
                    log.Info("NRO: " + cont + " |SOCIO: " + codSocio + " |DESC: Inicia proceso de Validar Reglas de negocio\n");
                    recursosSolicitud.VerificaPoliticasSolicitudTC(codSocio, 105, 0, 2, 5, true, long.Parse(codUsuario), "PROCESO-MASIVO", 0, 0, monto, score, rating_code);
                    cont++;
                }
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            respuesta.CodigoError = "3";
            respuesta.TipoError = "ERROR";
            respuesta.DescripcionError = ex.ToString();
            return respuesta;
        }
    }
    #endregion

    public clsRespuestasJSON<ResponseModeloTC> RequestModelTC(long codigoSocio, string cedula, int canal, long usuario, string numeroSolicitud, string terminal, long idConsulta)
    {
        clsRespuestasJSON<ResponseModeloTC> respuesta = new clsRespuestasJSON<ResponseModeloTC> { sPayload = null, sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "OK", DescripcionError = "Sin errores" } };

        //--Consumo el API del Modelo
        List<SociosRequestModelo> socios = new List<SociosRequestModelo> {
                new SociosRequestModelo {
                    codigoSocio = codigoSocio,
                    cedula = cedula
                }
            };

        log.Info("SOCIO: " + codigoSocio + " |DESC: Consulta modelo TC. |CANAL: " + canal + " \n");
        ResponseModeloTC responseAPI = recursosSolicitud.ConsumeApiModeloTC(socios, canal, false, usuario, terminal, idConsulta, out sError, 0);
        if (responseAPI == null)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.TipoError = "ERROR API MODELO";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al establecer comunicación con el API Modelo TC.";
            return respuesta;
        }
        else if (responseAPI.details == null)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.TipoError = "ERROR API MODELO";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el Score y Monto";
            return respuesta;
        }

        //--Seteo los datos que devuelve del API MODELO
        ResponseModeloTC responseModeloTC = responseAPI;
        respuesta.sPayload = responseModeloTC;

        //--Actualizo el cupo de la Solicitud
        Conexion();
        clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean updateSolicitud = proceduresSolTC.ActualizaCupoSolicitud(numeroSolicitud, codigoSocio.ToString(), responseModeloTC.montos[0].monto, out sError);
        if (!updateSolicitud)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "ACTUALIZAR CUPO TC DESDE API MODELO TC",
                Mensaje = sError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.TipoError = "ERROR ACTUALIZAR CUPO";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al actualizar el cupo asignado por el módelo";
            return respuesta;
        }
        return respuesta;
    }

    RespConsentimiento ISolicitudTCService.ConsultaSeguroTcPendiente(string codigoSocio)
    {
        return recursosSolicitud.SolicitarAceptacionSeguroDesgravamen(codigoSocio);
    }

    clsRespuestasJSON ISolicitudTCService.RegistroSeguroTcPendiente(string codigoSocio, string codigoCanal, string ipRegistro, string imei, string sistemaOperativo, string dispositivo, string obsevaciones)
    {
        return recursosSolicitud.RegistroSeguroTcPendiente(codigoSocio, codigoCanal, ipRegistro, imei, sistemaOperativo, dispositivo, obsevaciones);
    }

    RespConsentimiento ISolicitudTCService.ConsultaSeguroDesgravamenTc(string codigoSocio)
    {
        return recursosSolicitud.ConsultaSeguroDesgravamen(codigoSocio);
    }

    public clsRespuestasJSON DigitalizarDocSolicitudTC(string sNroSolicitud, string codigoSocio)
    {
        string rutaArchivo;
        clsRespuestasJSON jsonResp = new clsRespuestasJSON
        {
            TipoError = "OK",
            CodigoError = "0",
            DescripcionError = "Documento digitalizado correctamente"
        };

        try
        {
            //--Verifico que no existe digitalizado el documento
            Conexion();
            clsProcedimientosSolicitudTC procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            int existeDigitalizacion = procSolTC.VerificaDocSoliDigitalizado(sNroSolicitud, out sError);
            if (sError.Length == 0)
            {
                if (existeDigitalizacion == 0)
                {
                    // ***Se genera documento de Solicitud TC
                    clsRespuestasJSON respDocumento = new clsRespuestasJSON();

                    GenerarDocumentosTC generaDocs = new GenerarDocumentosTC();
                    respDocumento = generaDocs.ImpresionSolicitud(sNroSolicitud, codigoSocio, out rutaArchivo);
                    if (respDocumento.CodigoError == "0")
                    {
                        #region//--Se digitaliza el documento de Solicitud
                        string CODIGO_OPCION = "TAR_SOLI_TARJETA", sSubCodigo = "DOC_TAR_SOLI_TARJETA", sNumeroImagenOut;
                        string documentoBase64 = RecursosCommonsService.getFileBase64(rutaArchivo);
                        byte[] sDocumento = System.Convert.FromBase64String(documentoBase64);

                        Conexion();
                        clsProcedimientosCommons procCommons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        bool saveDocument = procCommons.GuardarDocumentos(CODIGO_OPCION, sSubCodigo,
                                                                                         "35", "174", codigoSocio, sNroSolicitud,
                                                                                         sDocumento, "1", codigoSocio,
                                                                                         "Solicitud_" + sNroSolicitud + ".pdf", "GRABAR", DateTime.Now.ToString("dd-MM-yyyy"), "", "0",
                                                                                         "", out sNumeroImagenOut, out sPVError, out sError);

                        if (sPVError.Length != 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = "MENSAJE BD : ERROR AL DIGITALIZAR DOCUMENTO SOLICITUD TC",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sPVError
                            });

                            jsonResp.DescripcionError = "sPVError: Ha ocurrido un error al digitalizar el documento de la Solicitud.";
                            jsonResp.TipoError = "DIGITALIZACIÓN DE SOLICITUD TC";
                            return jsonResp;
                        }

                        if (sError.Length != 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL",
                                Mensaje = "ERROR : ERROR AL DIGITALIZAR DOCUMENTO SOLICITUD TC",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sError
                            });

                            jsonResp.DescripcionError = "sError: Ha ocurrido un error al digitalizar el documento de la Solicitud.";
                            jsonResp.TipoError = "DIGITALIZACIÓN DE SOLICITUD TC";
                            return jsonResp;
                        }

                        log.Info("|SOCIO: " + codigoSocio + " |MENSAJE: DIGITALIZA SOLICITUD TC NRO.- " + sNroSolicitud + " GENERADA CORRECTAMENTE" + "\n");
                        #endregion
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_GENERAL",
                            Mensaje = respDocumento.TipoError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = respDocumento.DescripcionError
                        });

                        jsonResp.CodigoError = respDocumento.CodigoError;
                        jsonResp.DescripcionError = "Ha ocurrido un error al generar el documento de la Solicitud, intente nuevamente.";
                        jsonResp.TipoError = "ERROR AL GENERAR DOCUMENTO DE SOLICITUD TC";
                        return jsonResp;
                    }
                }
                else
                {
                    jsonResp.DescripcionError = "Ya se encuentra digitalizado el documento de Solicitud.";
                    jsonResp.TipoError = "DIGITALIZACIÓN DE SOLICITUD TC";
                    jsonResp.CodigoError = "0";
                    return jsonResp;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "MENSAJE BD : ERROR AL VALIDAR DIGITALIZACION DOC SOLICITUD TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                jsonResp.DescripcionError = "sError: Ha ocurrido un error al validar la digitalizacion del documento de Solicitud TC.";
                jsonResp.TipoError = "DIGITALIZACIÓN DE SOLICITUD TC";
                return jsonResp;
            }

            return jsonResp;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: DIGITALIZAR SOLICITUD",
                Mensaje = "HA OCURRIDO UN ERROR AL DIGITALIZAR DOC SOLICITUD TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            jsonResp.CodigoError = "3";
            jsonResp.DescripcionError = "Exception: Ocurrio un error al digitalizar el Documento Solicitud.";
            jsonResp.TipoError = "EXCEPTION: DIGITALIZAR SOLICITUD";
            return jsonResp;

        }
    }
}