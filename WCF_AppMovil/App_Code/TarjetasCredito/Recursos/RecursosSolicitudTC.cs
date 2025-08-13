using CapaDatosEquifax360;
using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosSolicitudTC
/// </summary>
public class RecursosSolicitudTC : RecursosBaseService
{
    public RecursosSolicitudTC() : base() { }

    string sEtiqueta, sMensajeInfo, sErrorLog, sCodeError;

    RecursosTarjetasCredito recursosTC = new RecursosTarjetasCredito();

    const string codEmpresa = "1";
    const string codCanal = "1"; //Para consultar Parametros del Sistema
    const string codProducto = "101";
    const int codUsuario = 3; //Procesos Automaticos
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    //Verifica si ya tiene un registro en: COOPCREA.TC_TARJETAS_ACTIVAS
    public clsRespuestasJSON SocioTieneTajetaActivaCrea(string codigoSocio)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "", DescripcionError = "" };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean tieneTarjeta = tc.VerificaTCSocios(codigoSocio, codEmpresa, out sMensajeInfo, out sEtiqueta, out sErrorLog);
            if (sErrorLog.Length == 0 && tieneTarjeta)
            {
                respuesta.CodigoError = "0";
                respuesta.TipoError = sEtiqueta;
                respuesta.DescripcionError = sMensajeInfo;
                return respuesta;
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS SOLICITUD TC",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sErrorLog
                });

                respuesta.CodigoError = "1";
                respuesta.TipoError = sEtiqueta;
                respuesta.DescripcionError = sMensajeInfo;
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de obtener la información de la Tarjeta";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "RECURSOS SOLICITUD TC"
            });

            respuesta.CodigoError = "3";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public bool validaSolicitudNegada(string codigoSocio, out string error)
    {
        error = "";
        bool validacion = false;

        // ***Se obtiene el parametro de dias que se tiene que considerar para volver a Consultar a Equifax
        int diasConsultaEq360;
        var recursosParametroSistema = new RecursosParametrosSistema();
        string parametroConsultaEquifax = "DIACONSULTAEQUIFAX";
        var psistema = recursosParametroSistema.getParametroSistema(parametroConsultaEquifax, codCanal, codProducto);
        if (psistema == null)
        {
            error = "Error al obtener PARAMETRO_SISTEMA: " + parametroConsultaEquifax;
            return validacion;
        }
        else
        {
            diasConsultaEq360 = int.Parse(psistema.sValorNumero);
        }

        DateTime fechaActual = DateTime.Now;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proceduresSolTC.DatosSolicitudNegada(codigoSocio, codEmpresa, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DateTime fechaUltimaConsulta = DateTime.Parse(ds.Tables[0].Rows[0]["fecha_consulta_equifax"].ToString());

                        TimeSpan Diff_dates = fechaActual.Subtract(fechaUltimaConsulta);
                        if ((int)Diff_dates.Days >= diasConsultaEq360)
                        {
                            log.Info("|SOCIO: " + codigoSocio + " |DESC: SOCIO NO TIENE UNA SOLICITUD DE TC NEGADA" + " |DIAS_ULTIMA_CONSULTA_EQUI360: " + (int)Diff_dates.Days + "\n\n");
                            validacion = true;
                            error = "OK";
                        }
                        else
                        {
                            log.Info("|SOCIO: " + codigoSocio + " |DESC: SOCIO TIENE SOLICITUD DE TC NEGADA EN VIGENCIA" + "\n\n");
                            error = "TC_NEGADA_VIGENTE";
                            validacion = false;
                        }
                    }
                    else
                    {
                        log.Info("SOCIO: " + codigoSocio + " |DESC: SOCIO NO TIENE SOLICITUD DE TC NEGADA" + "\n\n");
                        error = "EMPTY";
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER DATOS SOLICITUD NEGADA",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    error = "Error : Ha ocurrido un error al consultar los datos de la Solicitud";
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER DATOS SOLICITUD NEGADA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                error = "Error BD : Ha ocurrido un error al consultar los datos de la Solicitud";
            }
            return validacion;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : CONSULTA DATOS SOLICITUD NEGADA",
                Mensaje = "OCURRIO UN ERROR AL OBTENER DATOS SOLICITUD NEGADA",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            error = "Exception : Ha ocurrido un error al consultar los datos de la Solicitud";
            return false;
        }
    }

    /// <summary>
    /// Metodo para validar reglas de negocio al Solicitar una TC a traves del Modelo de TC
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <param name="codigoProducto"></param>
    /// <param name="montoSolicitado"></param>
    /// <returns></returns>
    public clsRespuestasJSON<VeredictoPoliticasSolicitudTC> VerificaPoliticasSolicitudTC(long codigoSocio, int codigoProducto, decimal montoSolicitado, int paso, int canal, bool esMasivo, long usuario, string terminal, long idConsulta, int sucursalUsuario, decimal montoAsignado = 0, int scoreAsignado = 0, int rating_code = 0)
    {
        //--Variables Globales
        clsRespuestasJSON<VeredictoPoliticasSolicitudTC> respuesta = new clsRespuestasJSON<VeredictoPoliticasSolicitudTC> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        CumpleRequisitoPoliticaSolicitudTC cumpleReq;
        VeredictoPoliticasSolicitudTC veredicto = new VeredictoPoliticasSolicitudTC
        {
            Requisitos = new List<CumpleRequisitoPoliticaSolicitudTC>(),
            CumpleRequisitos = true,
            MensajeNoCumple = "Socio cumple con todos los requisitos",
            excepcion = false
        };

        var datosConexionBD = DatosConexionBD;
        clsProcedimientosSolicitudTC proceduresSolTC = null;
        ResponseModeloTC responseAPI = null;
        Boolean RechazadoPorModelo = false;

        try
        {
            //Decimal patrimonio = this.getPatrimonioSocio(codigoSocio.ToString());
            #region //---Se obtiene las politicas que se requiere validar en el Modelo de TC
            var politicasModelo = this.GetRequisitosModeloTC(codigoSocio, codigoProducto, paso);
            if (politicasModelo.requisitos == null)
            {
                respuesta.sRespuesta.CodigoError = politicasModelo.sRespuesta.CodigoError;
                respuesta.sRespuesta.TipoError = politicasModelo.sRespuesta.TipoError;
                respuesta.sRespuesta.DescripcionError = politicasModelo.sRespuesta.DescripcionError;
                return respuesta;
            }
            #endregion

            #region //---Se obtiene los datos del Socio para validar los requisitos del Modelo de TC
            var respJSON = new clsRespuestasJSON();
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            InfoSocioModeloTC infoSocio = proceduresSolTC.ObtenerDatosSocioModeloTC(int.Parse(codEmpresa), codigoSocio.ToString(), out respJSON, out sErrorLog);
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

                respuesta.sRespuesta.CodigoError = respJSON.CodigoError;
                respuesta.sRespuesta.TipoError = respJSON.TipoError;
                respuesta.sRespuesta.DescripcionError = respJSON.DescripcionError;

                return respuesta;
            }
            #endregion

            #region//--Se valida que tenga realizada la consulta a Equifax 360
            if (infoSocio.datosGenerales.scoreEquifax == 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "EQUIFAX 360";
                respuesta.sRespuesta.DescripcionError = "Debe realizar la consulta a Equifax.!";
                return respuesta;
            }
            #endregion

            #region //---Se obtiene los valores minimo y maximo de cupo que se otorga en una TC
            clsRespuestasJSON<MontosSolicitudTC> sRespMontos = this.GetMontosSolicitudTC(codigoProducto);

            if (sRespMontos.sRespuesta.CodigoError != "0")
            {
                respuesta.sRespuesta.CodigoError = sRespMontos.sRespuesta.CodigoError;
                respuesta.sRespuesta.TipoError = sRespMontos.sRespuesta.TipoError;
                respuesta.sRespuesta.DescripcionError = sRespMontos.sRespuesta.DescripcionError;
                return respuesta;
            }

            MontosSolicitudTC montos = sRespMontos.sPayload;
            #endregion

            #region //---Consumo el API del Modelo
            List<SociosRequestModelo> socios = new List<SociosRequestModelo> {
                new SociosRequestModelo {
                    codigoSocio = codigoSocio,
                    cedula = infoSocio.datosGenerales.cedula
                }
            };

            //--Proceso Individual
            if (!esMasivo)
            {
                log.Info("SOCIO: " + codigoSocio + " |DESC: Valida reglas de negocio, Modelo TC. \n");
                string msgError = "";
                responseAPI = this.ConsumeApiModeloTC(socios, canal, esMasivo, usuario, terminal, idConsulta, out msgError, infoSocio.datosGenerales.scoreEquifax);
                if (responseAPI == null)
                {
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR API MODELO";
                    //respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al establecer comunicación con el API Modelo TC.";
                    respuesta.sRespuesta.DescripcionError = msgError;
                    return respuesta;
                }
                else if (responseAPI.details == null)
                {
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR API MODELO";
                    //respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el Score y Monto";
                    respuesta.sRespuesta.DescripcionError = msgError;
                    return respuesta;
                }

                //--Seteo los datos que devuelve el API MODELO
                veredicto.MontoAsignado = responseAPI.montos[0].monto;
                veredicto.Score = responseAPI.details[0].score;
                veredicto.Rating_Code = responseAPI.details[0].rating_code;
            }
            //--Proceso Masivo
            else
            {
                //--Seteo los datos que devuelve el API
                veredicto.MontoAsignado = montoAsignado;
                veredicto.Score = scoreAsignado;
                veredicto.Rating_Code = rating_code;
            }
            #endregion

            #region //---Realiza la verificacion de las POLITICAS
            foreach (RequisitosModeloTC req in politicasModelo.requisitos)
            {
                //--Se verifica la calificacion del buro de credito del Socio - EQUIFAX--\\
                if (req.codigo == 5)
                {
                    int condicional = 0;
                    int score = 0;
                    bool cumple = true;
                    string mensaje = "";
                    bool mostrarPantalla = false;

                    //Se lee las condiciones para el Requisito. Aplica para validar con el Score de Equifax              
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsCondicionScore = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);

                    if (sError.Length > 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "OBTIENE CONDICIONES REQUISITO",
                            Mensaje = sError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });

                        cumple = false;
                        mensaje = "Ha ocurrido un error al obtener la condicion para validar el score del socio";
                    }
                    else
                    {
                        if (dsCondicionScore.Tables[0].Rows.Count > 0)
                        {
                            condicional = int.Parse(dsCondicionScore.Tables[0].Rows[0]["CONDICIONAL"].ToString());

                            score = infoSocio.datosGenerales.scoreEquifax;

                            //--Se valida que el socio cumpla con el score parametrizado.
                            if (score < condicional)
                            {
                                cumple = false;
                                mostrarPantalla = true;
                                mensaje = "Calificación buró de crédito es de " + score + ", necesita un puntaje de " + condicional + ".";
                            }
                            else
                            {
                                mensaje = "Socio cumple con el score parametrizado de " + condicional + " puntos. El puntaje asignado por Equifax es " + score + ".";
                            }
                        }
                        else
                        {
                            cumple = false;
                            mensaje = "No se encontro la condicion para validar el score del socio";
                        }
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = mostrarPantalla;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio + " Parametro 2=> cedula: " + infoSocio.datosGenerales.cedula;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Se valida Score interno, otorgado por el Modelo TC--\\
                else if (req.codigo == 55)
                {
                    bool cumple = true;
                    string mensaje = "";
                    bool mostrarPantalla = false;

                    //--Se valida por el Rating_Code, respuesta del Modelo. Agregado 01/08/2023
                    if (veredicto.Rating_Code == 0)
                    {
                        RechazadoPorModelo = true;
                        cumple = false;
                        mostrarPantalla = true;
                        mensaje = "Modelo le asigno una calificación de RECHAZADO.";
                    }
                    else if (veredicto.Rating_Code == 1)
                    {
                        RechazadoPorModelo = false;
                        cumple = false;
                        mostrarPantalla = true;
                        mensaje = "Modelo le asigno una calificación de ANALISTA.";
                    }
                    else
                    {
                        string calificacion = "";
                        if (veredicto.Rating_Code == 2)
                            calificacion = "A";
                        else if (veredicto.Rating_Code == 3)
                            calificacion = "AA";
                        if (veredicto.Rating_Code == 4)
                            calificacion = "AAA";

                        mensaje = "El modelo le asigno una calificación de [" + calificacion + "].";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = mostrarPantalla;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio + " Parametro 2=> cedula: " + infoSocio.datosGenerales.cedula;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Créditos en mora. Socios y Cónyuges. Además se verifica si tiene garantías en mora--\\
                else if (req.codigo == 56)
                {
                    bool cumple = true;
                    string mensaje = "";

                    //---Valida si el SOCIO tiene créditos y garantias vencidas
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    GarantiasSocio garantiasVencidas = proceduresSolTC.VerificaMoraCreditos(codigoSocio, int.Parse(codEmpresa));

                    if (garantiasVencidas.errorGarantias.Length == 0)
                    {
                        if (garantiasVencidas.garantiasVencidas.Length != 0 && garantiasVencidas.garantiasVencidas.ToUpper() != "NULL")
                        {
                            cumple = false;
                            //mensaje = "Estimado socio, su solicitud no puede ser procesada Ud. mantiene garantías pendientes.";
                            mensaje = garantiasVencidas.garantiasVencidas;
                        }
                        else
                        {
                            mensaje = "Socio no tiene créditos y garantías vencidas.";
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "SOCIO: VERIFICAR CRÉDITOS Y GARANTÍAS VENCIDAS",
                            Mensaje = garantiasVencidas.errorGarantias,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = garantiasVencidas.errorGarantias
                        });

                        mensaje = "Ha ocurrido un error al verificar créditos y garantías vencidas del Socio.";
                        cumple = false;
                    }

                    #region ---Valida si el CÓNYUGE tiene créditos y garantias vencidas
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    string sErrorCony = "";
                    long codigoSocioConyugue = proceduresSolTC.VerificaSocidadConyugal(codigoSocio, out sErrorCony);

                    if (sErrorCony.Length == 0)
                    {
                        if (codigoSocioConyugue != 0)
                        {
                            mensaje += "\n"; //-Tab para agregar textos del Cónyuge
                            //--Obtengo informacion del Conyuge
                            Socio conyuge = new RecursosSocios().ObtenerDatosSocio(codigoSocioConyugue.ToString());
                            if (conyuge == null)
                            {
                                mensaje += "Ha ocurrido un error al obtener la información del Socio Cónyuge.";
                                cumple = false;
                            }
                            else
                            {
                                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                GarantiasSocio moraCreditosCony = proceduresSolTC.VerificaMoraCreditos(codigoSocioConyugue, int.Parse(codEmpresa));

                                if (moraCreditosCony.errorGarantias.Length == 0)
                                {
                                    if (moraCreditosCony.garantiasVencidas.Length != 0 && moraCreditosCony.garantiasVencidas.ToUpper() != "NULL")
                                    {
                                        cumple = false;
                                        mensaje += moraCreditosCony.garantiasVencidas;
                                    }
                                    else
                                    {
                                        mensaje += "Cónyuge no tiene créditos y garantías vencidas.";
                                    }
                                }
                                else
                                {
                                    LogError.LogFile(new ErrorParams
                                    {
                                        CodigoSocio = codigoSocio.ToString(),
                                        Forma = "CÓNYUGE: VERIFICAR CRÉDITOS Y GARANTÍAS VENCIDAS",
                                        Mensaje = garantiasVencidas.errorGarantias,
                                        IdDispositivo = "APP",
                                        Plataforma = "APP",
                                        Error = garantiasVencidas.errorGarantias
                                    });

                                    mensaje += "Ha ocurrido un error al verificar créditos y garantías vencidas del Cónyuge.";
                                    cumple = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "CRÉDITOS EN MORA: VERIFICAR SOCIEDAD CONYUGAL",
                            Mensaje = sErrorCony,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sErrorCony
                        });

                        mensaje += "\n Ha ocurrido un error al verificar la sociedad conyugal.";
                        cumple = false;
                    }
                    #endregion

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_empresa: " + codEmpresa + " Parametro 2=> codigo_socio: " + codigoSocio;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Capacidad de pago--\\
                else if (req.codigo == 44)
                {
                    bool cumple = true;
                    string mensaje = "";

                    //--Se obtiene la condicion RCI.max
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsCondicion = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);

                    if (sError.Length == 0)
                    {
                        if (dsCondicion.Tables[0].Rows.Count > 0)
                        {
                            decimal outDecimal;
                            decimal rci;
                            decimal condicional = Decimal.TryParse(dsCondicion.Tables[0].Rows[0]["CONDICIONAL"].ToString().Replace(".", ","), out outDecimal) ? outDecimal : 0;

                            //--Se obtiene el RCI (Capacidad de pago) del Socio
                            //proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            //DataSet dsRCI = proceduresSolTC.ObtenerCapacidadPagoSocio(codigoSocio, int.Parse(codEmpresa), infoSocio.datosGenerales.cedula, out sError);

                            //--Se obtiene el RCI (Capacidad de pago) del Socio. Condiciones. Modificado 20/11/2023
                            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            rci = proceduresSolTC.ObtieneRciModeloTC(codigoSocio, infoSocio.datosGenerales.cedula, out sError);

                            if (sError.Length == 0)
                            {
                                //rci = Decimal.TryParse(dsRCI.Tables[0].Rows[0]["RCI"].ToString().Replace(".", ","), out outDecimal) ? outDecimal : 0;

                                if (rci == -1)
                                {
                                    cumple = false;
                                    mensaje = "Ha ocurrido un error al realizar el cálculo de capacidad de pago.";
                                }
                                else if (rci > condicional)
                                {
                                    cumple = false;
                                    mensaje = "Socio no cumple con la capacidad de pago " + condicional + ". Tiene un RCI de " + rci + ".";
                                }
                                else
                                {
                                    mensaje = "Socio cumple con la capacidad de pago. Tiene un RCI de " + rci + ".";
                                }
                            }
                            else if (sError.Equals("ERROR_DIVISION"))
                            {
                                cumple = false;
                                mensaje = "No se puede dividir entre cero.";
                            }
                            else
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio.ToString(),
                                    Forma = "RECURSOS SOL TC: OBTIENE RCI, CAPACIDAD DE PAGO",
                                    Mensaje = sError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sError
                                });

                                cumple = false;
                                mensaje = "Ha ocurrido un error al obtener el RCI del socio.";
                            }
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "RECURSOS SOL TC: OBTIENE CONDICION PARA RCI, CAPACIDAD DE PAGO",
                            Mensaje = sError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });

                        cumple = false;
                        mensaje = "Ha ocurrido un error al obtener la condición del requisito " + req.nombre.ToUpper() + ".";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_empresa: " + codEmpresa + " Parametro 2=> codigo_socio: " + codigoSocio;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Listas restrictivas--\\
                else if (req.codigo == 57)
                {
                    bool cumple = true;
                    string mensaje = "Socio no pertenece a ninguna lista de control.";

                    //---Valida si el SOCIO pertenece a Listas restrictivas
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    string mensajeListasControl = proceduresSolTC.VerificaListasControl(codigoSocio, infoSocio.datosGenerales.cedula, out sError);

                    if (sError.Length == 0)
                    {
                        if (mensajeListasControl.Length > 0)
                        {
                            cumple = false;
                            mensaje = mensajeListasControl;
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "RECURSOS SOLICITUD TC",
                            Mensaje = "ERROR VALIDA LISTAS CONTROL",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });
                        cumple = false;
                        mensaje = "Ha ocurrido un error al validar las listas de control.";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio + " Parametro 2=> cedula: " + infoSocio.datosGenerales.cedula;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Se valida Cupo de tarjeta individual o en sociedad conyugal--\\
                else if (req.codigo == 28)
                {
                    bool cumple = true;
                    string mensaje = "";

                    //--Variables para validar el Cupo Individual
                    decimal nuevoCupo = 0;
                    string nuevoMensaje = "";

                    //--Para verificar si el socio tiene conyugé
                    string sErrorCony = "";
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    long codigoSocioConyugue = proceduresSolTC.VerificaSocidadConyugal(codigoSocio, out sErrorCony);
                    if (sErrorCony.Length == 0)
                    {
                        //--Valida cupo individual. No tiene conyugé
                        if (codigoSocioConyugue == 0)
                        {
                            Boolean validaCupoIndividual = this.ValidaCupoTCIndividual(veredicto, montos, out nuevoCupo, out nuevoMensaje);

                            if (validaCupoIndividual)
                            {
                                mensaje = nuevoMensaje;
                                veredicto.MontoAsignado = nuevoCupo;
                            }
                            else
                            {
                                mensaje = nuevoMensaje;
                                veredicto.MontoAsignado = nuevoCupo;
                                cumple = false;
                            }
                        }
                        //--Valida cupo en sociedad conyugal. Si tiene conyugé
                        else
                        {
                            //Obtiene el cumulo del cupo de Socio y/o Sociedad conyugal
                            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                            clsModeloTC<CupoSociedadConyugal> validaCupoConyugal = proceduresSolTC.ValidaCupoTCSociedadConyugal(int.Parse(codEmpresa), codigoSocio);
                            if (validaCupoConyugal.error.Length == 0)
                            {
                                CupoSociedadConyugal cupoConyuge = validaCupoConyugal.entity;
                                if (cupoConyuge.tieneTarjeta == "S")//--Si el conyugé del socio tiene TC
                                {
                                    //--Se obtiene la condicion para validar el cumulo
                                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                    DataSet dsCondicion = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);

                                    if (sError.Length == 0)
                                    {
                                        if (dsCondicion.Tables[0].Rows.Count > 0)
                                        {
                                            decimal outDecimal;
                                            decimal cupoSociedadConyugal = cupoConyuge.cupo + veredicto.MontoAsignado;
                                            decimal condicional = Decimal.TryParse(dsCondicion.Tables[0].Rows[0]["CONDICIONAL"].ToString(), out outDecimal) ? outDecimal : 0;

                                            //--Se omite por pedido de Servicios Electronicos.
                                            //if (cupoSociedadConyugal > condicional)
                                            //{
                                            //    cumple = false;
                                            //    mensaje = "Socio supera el cumulo de $" + condicional.ToString("###,##0.00") + ". El cumulo actual es de $" + cupoSociedadConyugal.ToString("###,##0.00") + ".";
                                            //}
                                            //--Si cupo del conyuge y el cupo asignado por el modelo al socio es mayor a 20.000,00, se considera los cupos maximos
                                            if (cupoSociedadConyugal > condicional)
                                            {
                                                decimal cupoDisponible = condicional - cupoConyuge.cupo;
                                                veredicto.MontoAsignado = cupoDisponible;
                                                mensaje = "En sociedad conyugal supera el cumulo de $" + condicional.ToString("###,##0.00") + ". Por disposición de SSEE se le asigna un cupo disponible de $" + cupoDisponible.ToString("###,##0.00") + ".";
                                            }
                                            else
                                            {
                                                mensaje = "En sociedad conyugal no supera el cumulo de $" + condicional.ToString("###,##0.00") + ". El cumulo actual es de $" + cupoSociedadConyugal.ToString("###,##0.00") + ".";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        LogError.LogFile(new ErrorParams
                                        {
                                            CodigoSocio = codigoSocio.ToString(),
                                            Forma = "RECURSOS SOL TC: ERROR AL OBTENER CONDICION PARA VALIDAR MONTO DE TC EN SOCIEDAD CONYUGAL",
                                            Mensaje = sError,
                                            IdDispositivo = "APP",
                                            Plataforma = "APP",
                                            Error = sError
                                        });

                                        cumple = false;
                                        mensaje = "";
                                    }
                                }
                                else
                                {
                                    string mensajeNoSociedadConyugal = "Socio no aplica para validar cupo de tarjeta en sociedad conyugal.";
                                    cumple = true;

                                    Boolean validaCupoIndividual = this.ValidaCupoTCIndividual(veredicto, montos, out nuevoCupo, out nuevoMensaje);

                                    if (validaCupoIndividual)
                                    {
                                        mensaje = mensajeNoSociedadConyugal + "\n";
                                        mensaje += nuevoMensaje;
                                        veredicto.MontoAsignado = nuevoCupo;
                                    }
                                    else
                                    {
                                        mensaje = mensajeNoSociedadConyugal + "\n";
                                        mensaje += nuevoMensaje;
                                        veredicto.MontoAsignado = nuevoCupo;
                                        cumple = false;
                                    }
                                }
                            }
                            else
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio.ToString(),
                                    Forma = "CUPO DE TC EN SOCIEDAD CONYUGAL",
                                    Mensaje = validaCupoConyugal.error,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = validaCupoConyugal.error
                                });

                                cumple = false;
                                mensaje = "Ha ocurrido un error al verificar el Cupo de Tarjeta en sociedad conyugal.";
                            }
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "VERIFICAR SOCIEDAD CONYUGAL",
                            Mensaje = sErrorCony,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sErrorCony
                        });

                        mensaje = "Ha ocurrido un error al verificar la sociedad conyugal";
                        cumple = false;
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Historial Crediticio--\\
                else if (req.codigo == 1)
                {
                    bool cumple = true;
                    string mensaje = "";

                    VeridictoHistorialCrediticio veridictoHistorial = this.ValidaHistoricoCrediticioSocio(codigoSocio, req.codigo, codigoProducto);

                    if (veridictoHistorial.error == 1)
                    {
                        cumple = false;

                        if (veridictoHistorial.HistorialCrediticio.CredSmart.MensajeProducto.Length > 0)
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredSmart.MensajeProducto + "\n";
                        }
                        else
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredSmart.DiasMora.Mensaje + "\n";
                            mensaje += veridictoHistorial.HistorialCrediticio.CredSmart.DiasMoraProm.Mensaje + "\n";
                        }

                        if (veridictoHistorial.HistorialCrediticio.CredTrad.MensajeProducto.Length > 0)
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredTrad.MensajeProducto + "\n";
                        }
                        else
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredTrad.DiasMora.Mensaje + "\n";
                            mensaje += veridictoHistorial.HistorialCrediticio.CredTrad.DiasMoraProm.Mensaje + "\n";
                        }

                        if (veridictoHistorial.HistorialCrediticio.TarjetaCredito.MensajeProducto.Length > 0)
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCredito.MensajeProducto + "\n";
                        }
                        else
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCredito.DiasMora.Mensaje + "\n";
                            mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCredito.DiasMoraProm.Mensaje + "\n";

                        }

                        if (veridictoHistorial.TieneConyuge)
                        {
                            if (veridictoHistorial.HistorialCrediticio.CredSmartCony.MensajeProducto.Length > 0)
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredSmartCony.MensajeProducto + "\n";
                            }
                            else
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredSmartCony.DiasMora.Mensaje + "\n";
                                mensaje += veridictoHistorial.HistorialCrediticio.CredSmartCony.DiasMoraProm.Mensaje + "\n";
                            }

                            if (veridictoHistorial.HistorialCrediticio.CredTradCony.MensajeProducto.Length > 0)
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredTradCony.MensajeProducto + "\n";
                            }
                            else
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredTradCony.DiasMora.Mensaje + "\n";
                                mensaje += veridictoHistorial.HistorialCrediticio.CredTradCony.DiasMoraProm.Mensaje + "\n";
                            }

                            if (veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.MensajeProducto.Length > 0)
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.MensajeProducto + "\n";
                            }
                            else
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.DiasMora.Mensaje + "\n";
                                mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.DiasMoraProm.Mensaje + "\n";

                            }
                        }
                    }
                    else if (veridictoHistorial.error == -1)
                    {
                        cumple = false;
                        mensaje = veridictoHistorial.mensaje;
                    }
                    else
                    {

                        if (veridictoHistorial.HistorialCrediticio.CredSmart.MensajeProducto.Length > 0)
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredSmart.MensajeProducto + "\n";
                        }
                        else
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredSmart.DiasMora.Mensaje + "\n";
                            mensaje += veridictoHistorial.HistorialCrediticio.CredSmart.DiasMoraProm.Mensaje + "\n";
                        }

                        if (veridictoHistorial.HistorialCrediticio.CredTrad.MensajeProducto.Length > 0)
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredTrad.MensajeProducto + "\n";
                        }
                        else
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.CredTrad.DiasMora.Mensaje + "\n";
                            mensaje += veridictoHistorial.HistorialCrediticio.CredTrad.DiasMoraProm.Mensaje + "\n";
                        }

                        if (veridictoHistorial.HistorialCrediticio.TarjetaCredito.MensajeProducto.Length > 0)
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCredito.MensajeProducto + "\n";
                        }
                        else
                        {
                            mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCredito.DiasMora.Mensaje + "\n";
                            mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCredito.DiasMoraProm.Mensaje + "\n";

                        }

                        if (veridictoHistorial.TieneConyuge)
                        {
                            if (veridictoHistorial.HistorialCrediticio.CredSmartCony.MensajeProducto.Length > 0)
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredSmartCony.MensajeProducto + "\n";
                            }
                            else
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredSmartCony.DiasMora.Mensaje + "\n";
                                mensaje += veridictoHistorial.HistorialCrediticio.CredSmartCony.DiasMoraProm.Mensaje + "\n";
                            }

                            if (veridictoHistorial.HistorialCrediticio.CredTradCony.MensajeProducto.Length > 0)
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredTradCony.MensajeProducto + "\n";
                            }
                            else
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.CredTradCony.DiasMora.Mensaje + "\n";
                                mensaje += veridictoHistorial.HistorialCrediticio.CredTradCony.DiasMoraProm.Mensaje + "\n";
                            }

                            if (veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.MensajeProducto.Length > 0)
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.MensajeProducto + "\n";
                            }
                            else
                            {
                                mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.DiasMora.Mensaje + "\n";
                                mensaje += veridictoHistorial.HistorialCrediticio.TarjetaCreditoCony.DiasMoraProm.Mensaje + "\n";

                            }
                        }
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Cartera Castigada y Demanda Judicial--\\
                else if (req.codigo == 18)
                {
                    bool cumple = true;
                    string mensaje = "";
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsCC = proceduresSolTC.VerificaCarteraCastigada(codigoSocio.ToString(), infoSocio.datosGenerales.cedula, out sError);
                    if (sError.Length == 0)
                    {
                        Decimal sDecimal = 0;
                        Decimal demandaJudicial = 0;
                        Decimal carteraCastigada = 0;

                        if (dsCC.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsCC.Tables[0].Rows.Count; i++)
                            {
                                //--Primero validamos Cartera Castigada y Demanda Judicial
                                demandaJudicial = Decimal.TryParse(dsCC.Tables[0].Rows[i]["DEM_JUD"].ToString(), out sDecimal) ? sDecimal : 0;
                                carteraCastigada = Decimal.TryParse(dsCC.Tables[0].Rows[i]["CART_CAST"].ToString(), out sDecimal) ? sDecimal : 0;
                                if (demandaJudicial != 0)
                                {
                                    cumple = false;
                                    mensaje += "DEMANDA JUDICIAL=> |MES: " + dsCC.Tables[0].Rows[i]["FECHACORTE"].ToString() + " |SEGMENTO: " + dsCC.Tables[0].Rows[i]["SEGMENTO"].ToString() + " |VALOR: " + demandaJudicial.ToString("###,##0.00") + "\n";
                                }

                                else if (carteraCastigada != 0)
                                {
                                    cumple = false;
                                    mensaje += "CARTERA CASTIGADA=> |MES: " + dsCC.Tables[0].Rows[i]["FECHACORTE"].ToString() + " |SEGMENTO: " + dsCC.Tables[0].Rows[i]["SEGMENTO"].ToString() + " |VALOR: " + carteraCastigada.ToString("###,##0.00") + "\n";
                                }

                                //--Segundo validamos que no mantenga valores vencidos en: SB, SEPS y SICOM
                                decimal noDevengaInt = Decimal.TryParse(dsCC.Tables[0].Rows[i]["NO_DEVEN"].ToString(), out sDecimal) ? sDecimal : 0;
                                if (noDevengaInt != 0)
                                {
                                    cumple = false;
                                    decimal mes1 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES1"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes2 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES2"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes3 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES3"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes6 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES6"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes9 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES9"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes12 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES12"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes24 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES24"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mes36 = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MES36"].ToString(), out sDecimal) ? sDecimal : 0;
                                    decimal mas36meses = Decimal.TryParse(dsCC.Tables[0].Rows[i]["MAS36MESES"].ToString(), out sDecimal) ? sDecimal : 0;

                                    mensaje += "VALORES VENCIDOS=> |MES: " + dsCC.Tables[0].Rows[i]["FECHACORTE"].ToString() + " |SEGMENTO: " + dsCC.Tables[0].Rows[i]["SEGMENTO"].ToString()
                                        + " |MES 1: " + mes1.ToString("###,##0.00")
                                        + " |MES 2: " + mes2.ToString("###,##0.00")
                                        + " |MES 3: " + mes3.ToString("###,##0.00")
                                        + " |MES 6: " + mes6.ToString("###,##0.00")
                                        + " |MES 9: " + mes9.ToString("###,##0.00")
                                        + " |MES 12: " + mes12.ToString("###,##0.00")
                                        + " |MES 24: " + mes24.ToString("###,##0.00")
                                        + " |MES 36: " + mes36.ToString("###,##0.00")
                                        + " |MAS 36 MESES: " + mas36meses.ToString("###,##0.00")
                                        + "\n";
                                }
                            }
                        }

                        if (cumple)
                            mensaje = "Socio no tiene Cartera Castigada y/o Valores vencidos.";
                    }
                    else
                    {
                        mensaje = "sError: Ha ocurrido un error al verificar cartera castigada del Socio.";
                        cumple = false;
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "VERIFICA CARTERA CASTIGADA",
                            Mensaje = sError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });
                    }

                    #region Verifica cartera castigada y/o valores vencidos conyuge
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    string sErrorCony = "";
                    long codigoSocioConyugue = proceduresSolTC.VerificaSocidadConyugal(codigoSocio, out sErrorCony);

                    if (sErrorCony.Length == 0)
                    {
                        if (codigoSocioConyugue != 0)
                        {
                            //--Obtengo informacion del Conyuge
                            Socio conyuge = new RecursosSocios().ObtenerDatosSocio(codigoSocioConyugue.ToString());
                            if (conyuge == null)
                            {
                                mensaje = "Ha ocurrido un error al obtener la información del Socio Conyuge.";
                                cumple = false;
                            }
                            else
                            {
                                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                bool tineDataEquifax = proceduresSolTC.VerificaDataEq360Socio(conyuge.Id);
                                if (tineDataEquifax)
                                {
                                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                                    DataSet dsCony = proceduresSolTC.VerificaCarteraCastigada(codigoSocioConyugue.ToString(), conyuge.Id, out sError);
                                    if (sError.Length == 0)
                                    {
                                        Decimal sDecimal = 0;
                                        Decimal demandaJudicial = 0;
                                        Decimal carteraCastigada = 0;

                                        if (dsCony.Tables[0].Rows.Count > 0)
                                        {
                                            for (int i = 0; i < dsCony.Tables[0].Rows.Count; i++)
                                            {
                                                //--Primero validamos Cartera Castigada y Demanda Judicial
                                                demandaJudicial = Decimal.TryParse(dsCony.Tables[0].Rows[i]["DEM_JUD"].ToString(), out sDecimal) ? sDecimal : 0;
                                                carteraCastigada = Decimal.TryParse(dsCony.Tables[0].Rows[i]["CART_CAST"].ToString(), out sDecimal) ? sDecimal : 0;
                                                if (demandaJudicial != 0)
                                                {
                                                    cumple = false;
                                                    mensaje += "DEMANDA JUDICIAL CONYUGE=> |MES: " + dsCony.Tables[0].Rows[i]["FECHACORTE"].ToString() + " |SEGMENTO: " + dsCony.Tables[0].Rows[i]["SEGMENTO"].ToString() + " |VALOR: " + demandaJudicial.ToString("###,##0.00") + "\n";
                                                }

                                                else if (carteraCastigada != 0)
                                                {
                                                    cumple = false;
                                                    mensaje += "CARTERA CASTIGADA CONYUGE=> |MES: " + dsCony.Tables[0].Rows[i]["FECHACORTE"].ToString() + " |SEGMENTO: " + dsCony.Tables[0].Rows[i]["SEGMENTO"].ToString() + " |VALOR: " + carteraCastigada.ToString("###,##0.00") + "\n";
                                                }

                                                //--Segundo validamos que no mantenga valores vencidos en: SB, SEPS y SICOM
                                                decimal noDevengaInt = Decimal.TryParse(dsCony.Tables[0].Rows[i]["NO_DEVEN"].ToString(), out sDecimal) ? sDecimal : 0;
                                                if (noDevengaInt != 0)
                                                {
                                                    cumple = false;
                                                    decimal mes1 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES1"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes2 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES2"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes3 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES3"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes6 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES6"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes9 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES9"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes12 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES12"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes24 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES24"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mes36 = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MES36"].ToString(), out sDecimal) ? sDecimal : 0;
                                                    decimal mas36meses = Decimal.TryParse(dsCony.Tables[0].Rows[i]["MAS36MESES"].ToString(), out sDecimal) ? sDecimal : 0;

                                                    mensaje += "VALORES VENCIDOS CONYUGE=> |MES: " + dsCony.Tables[0].Rows[i]["FECHACORTE"].ToString() + " |SEGMENTO: " + dsCony.Tables[0].Rows[i]["SEGMENTO"].ToString()
                                                        + " |MES 1: " + mes1.ToString("###,##0.00")
                                                        + " |MES 2: " + mes2.ToString("###,##0.00")
                                                        + " |MES 3: " + mes3.ToString("###,##0.00")
                                                        + " |MES 6: " + mes6.ToString("###,##0.00")
                                                        + " |MES 9: " + mes9.ToString("###,##0.00")
                                                        + " |MES 12: " + mes12.ToString("###,##0.00")
                                                        + " |MES 24: " + mes24.ToString("###,##0.00")
                                                        + " |MES 36: " + mes36.ToString("###,##0.00")
                                                        + " |MAS 36 MESES: " + mas36meses.ToString("###,##0.00")
                                                        + "\n";
                                                }
                                            }
                                        }

                                        if (cumple)
                                            mensaje += "Conyuge no tiene Cartera Castigada y/o Valores vencidos.";
                                    }
                                    else
                                    {
                                        mensaje = "sError: Ha ocurrido un error al verificar cartera castigada del Socio";
                                        cumple = false;
                                        LogError.LogFile(new ErrorParams
                                        {
                                            CodigoSocio = codigoSocio.ToString(),
                                            Forma = "VERIFICA CARTERA CASTIGADA",
                                            Mensaje = sError,
                                            IdDispositivo = "APP",
                                            Plataforma = "APP",
                                            Error = sError
                                        });
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "VERIFICAR SOCIEDAD CONYUGAL",
                            Mensaje = sErrorCony,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sErrorCony
                        });

                        mensaje = "Ha ocurrido un error al verificar la sociedad conyugal";
                        cumple = false;
                    }
                    #endregion

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio + " Parametro 2=> cedula: " + infoSocio.datosGenerales.cedula;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Verifica tarjetas usadas--\\
                else if (req.codigo == 40)
                {
                    bool cumple = true;
                    string mensaje = "";
                    bool mostrarPantalla = false;

                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    int cantTarjeta = proceduresSolTC.VerificaTarjetasUsadas(infoSocio.datosGenerales.cedula);
                    if (cantTarjeta == -1)
                    {
                        cumple = false;
                        mensaje = "Ha ocurrido un error al verificar el número de tarjetas usadas.";
                    }
                    else
                    {
                        if (cantTarjeta == 0)
                        {
                            mensaje = "Socio no tiene Tarjetas de Crédito en uso.";
                        }
                        else
                        {
                            //Se lee las condiciones para el Requisito
                            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            DataSet condiciones = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);

                            if (sError.Length == 0)
                            {
                                if (condiciones.Tables[0].Rows.Count > 0)
                                {
                                    int condicionNumTarjetas = int.Parse(condiciones.Tables[0].Rows[0]["CONDICIONAL"].ToString());
                                    //--El limite de tarjetas ocupadas es 3.
                                    if (cantTarjeta > condicionNumTarjetas)
                                    {
                                        cumple = false;
                                        mensaje = String.Format("Socio tiene mas de {0} tarjetas con consumos. Tarjetas usadas: {1}.", condicionNumTarjetas, cantTarjeta);
                                    }
                                    else
                                    {
                                        mensaje = String.Format("Socio tiene menos de {0} tarjetas usadas. Tarjetas usadas: {1}.", condicionNumTarjetas, cantTarjeta);
                                    }
                                }
                                else
                                {
                                    cumple = false;
                                    mensaje = "No se encontró la condición del número de tarjetas usadas.";
                                }
                            }
                            else
                            {
                                cumple = false;
                                mensaje = "Ha ocurrido un error al obtener la condición de Tarjetas usadas.";
                            }
                        }
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = mostrarPantalla;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> cedula: " + infoSocio.datosGenerales.cedula;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Cupo de tarjeta de credito en sociedad conyugal--\\
                else if (req.codigo == 20)
                {
                    bool cumple = true;
                    string mensaje = "";
                    bool mostrarPantalla = false;

                    //Obtiene el cumulo del cupo de Socio y/o Sociedad conyugal
                    proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                    clsModeloTC<CupoSociedadConyugal> validaCupoConyugal = proceduresSolTC.ValidaCupoTCSociedadConyugal(int.Parse(codEmpresa), codigoSocio);
                    if (validaCupoConyugal.error.Length == 0)
                    {
                        CupoSociedadConyugal cupoConyuge = validaCupoConyugal.entity;
                        if (cupoConyuge.tieneTarjeta == "S")//--Si el socio tiene conyuge con TC
                        {
                            //--Se obtiene la condicion para validar el cumulo
                            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            DataSet dsCondicion = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(req.codigo, codigoProducto, out sError);

                            if (sError.Length == 0)
                            {
                                if (dsCondicion.Tables[0].Rows.Count > 0)
                                {
                                    decimal outDecimal;
                                    decimal cupoSociedadConyugal = cupoConyuge.cupo + veredicto.MontoAsignado;
                                    decimal condicional = Decimal.TryParse(dsCondicion.Tables[0].Rows[0]["CONDICIONAL"].ToString(), out outDecimal) ? outDecimal : 0;

                                    //--Se omite por pedido de Servicios Electronicos.
                                    //if (cupoSociedadConyugal > condicional)
                                    //{
                                    //    cumple = false;
                                    //    mensaje = "Socio supera el cumulo de $" + condicional.ToString("###,##0.00") + ". El cumulo actual es de $" + cupoSociedadConyugal.ToString("###,##0.00") + ".";
                                    //}
                                    //--Si cupo del conyuge y el cupo asignado por el modelo al socio es mayor a 20.000,00, se considera los cupos maximos
                                    if (cupoSociedadConyugal > condicional)
                                    {
                                        decimal cupoDisponible = condicional - cupoConyuge.cupo;
                                        veredicto.MontoAsignado = cupoDisponible;
                                        mensaje = "Socio en sociedad conyugal supera el cumulo de $" + condicional.ToString("###,##0.00") + ". Por disposición de SSEE se le asigna un cupo disponible de $" + cupoDisponible.ToString("###,##0.00") + ".";
                                        log.Info("SOCIO: " + codigoSocio + " |DESC: En sociedad conyugal supera los $" + condicional.ToString("###,##0.00") + "\n");
                                    }
                                    else
                                    {
                                        mensaje = "Socio en sociedad conyugal no supera el cumulo de $" + condicional.ToString("###,##0.00") + ". El cumulo actual es de $" + cupoSociedadConyugal.ToString("###,##0.00") + ".";
                                    }
                                }
                            }
                            else
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio.ToString(),
                                    Forma = "RECURSOS SOL TC: OBTIENE CONDICION PARA VALIDAR MONTO DE TC EN SOCIEDAD CONYUGAL",
                                    Mensaje = sError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sError
                                });

                                cumple = false;
                                mensaje = "";
                            }
                        }
                        else
                        {
                            mensaje = "Socio no aplica para validar cupo de tarjeta en sociedad conyugal.";
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "CUPO DE TC EN SOCIEDAD CONYUGAL",
                            Mensaje = validaCupoConyugal.error,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = validaCupoConyugal.error
                        });

                        cumple = false;
                        mensaje = "Ha ocurrido un error al verificar el Cupo de Tarjeta en sociedad conyugal.";
                    }

                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = cumple;
                    cumpleReq.Mensaje = mensaje;
                    cumpleReq.MostrarPantalla = mostrarPantalla;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "Parametro 1=> codigo_socio: " + codigoSocio;
                    veredicto.Requisitos.Add(cumpleReq);
                }
                //--Requisitos no analizados--\\
                else
                {
                    cumpleReq = new CumpleRequisitoPoliticaSolicitudTC();
                    cumpleReq.Codigo = req.codigo.ToString();
                    cumpleReq.Descripcion = req.nombre;
                    cumpleReq.Cumple = false;
                    cumpleReq.Mensaje = "Requisito no analizado";
                    cumpleReq.MostrarPantalla = false;
                    cumpleReq.Restringe = true;
                    cumpleReq.parametrosValidaRegla = "";
                    veredicto.Requisitos.Add(cumpleReq);
                }
            }
            #endregion

            #region //---Confirmo Veredicto
            int totalRequisitos = politicasModelo.requisitos.Count;
            var recursosPS = new RecursosParametrosSistema();
            int totalCumpleRequisitos = 0;
            int veredictoAnalisisReglas = 0; //Para actualizar el resultado del Modelo

            //---Obtengo mensaje del Veredicto. Cuando el socio no cumple con todos los requisitos
            var psistemaMensaje = recursosPS.getParametroSistema("MSGTC_NO_CUMPLE_REGLAS_NEGOCIO", "1", "105");
            if (psistemaMensaje == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar el parametro MSGTC_NO_CUMPLE_REGLAS_NEGOCIO";
                respuesta.sPayload = null;
                return respuesta;
            }

            //--Listado de requisitos no cumplidos
            List<int> listReqsNoCumple = new List<int>();
            for (int i = 0; i < veredicto.Requisitos.Count; i++)
            {
                if (veredicto.Requisitos[i].Cumple)
                    totalCumpleRequisitos++;

                if (!veredicto.Requisitos[i].Cumple)
                    listReqsNoCumple.Add(int.Parse(veredicto.Requisitos[i].Codigo));
            }

            if (totalRequisitos != totalCumpleRequisitos)
            {
                veredicto.CumpleRequisitos = false;
                veredicto.MensajeNoCumple = psistemaMensaje.sValorTexto;
            }

            veredicto.Veredicto = "De los " + totalRequisitos + " requisitos que el socio debe cumplir para solicitar una Tarjeta de Crédito, el socio cumple con " + totalCumpleRequisitos + ".";

            //--En los canales APP y CREA VIRTUAL. Se valida que si no cumplio los Requisitos asi cumpla con las Politicas se retorna FALSE
            if (canal == 1 || canal == 3)
            {
                //--Verefica si el socio ya tiene consulta y no cumplio Requisitos
                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                long noCumple = proceduresSolTC.SocioNoCumpleRequisitos(codigoSocio, idConsulta, out sError);
                if (sError.Length != 0)
                {
                    respuesta.sPayload = null;

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "POLITICAS MODELO";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al validar los Requisitos del Socio.";
                    return respuesta;
                }

                if (noCumple > 0)
                {
                    veredicto.CumpleRequisitos = false;
                    veredicto.MensajeNoCumple = psistemaMensaje.sValorTexto;
                }
            }

            if (veredicto.CumpleRequisitos)
                veredictoAnalisisReglas = 1;
            else
                veredictoAnalisisReglas = 0;

            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean updateResultadoModelo = proceduresSolTC.ActualizaResultadoModelo(veredictoAnalisisReglas, codigoSocio, infoSocio.datosGenerales.cedula, out sError);
            if (!updateResultadoModelo)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "ACTUALIZAR RESULTADO MODELO TC",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR ACTUALIZAR RESULTADO MODELO";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al actualizar el resultado del módelo";
                return respuesta;
            }
            #endregion

            #region //---Guardo la auditoria de las POLITICAS que cumple o no el Socio al solicitar una TC
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (proceduresSolTC.GuardarAuditoriaReglasModelo(codigoSocio, int.Parse(codEmpresa), codigoProducto, veredicto.Requisitos, canal, idConsulta, infoSocio.datosGenerales.cedula, veredicto.CumpleRequisitos, "P", sucursalUsuario, out sPVError, out sError))
            {
                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    //---Si todo es OK
                    respuesta.sRespuesta.CodigoError = "0";
                    respuesta.sRespuesta.TipoError = "OK";
                    respuesta.sPayload = veredicto;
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

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al guardar la auditoria del analisis de las Políticas.";
                    respuesta.sPayload = null;
                    return respuesta;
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

                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al guardar la auditoria del analisis de las Políticas.";
                    respuesta.sPayload = null;
                    return respuesta;
                }
            }
            #endregion

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al verificar las politicas de la Solicitud de Tarjeta de Crédito.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "REQUISITOS SOLICITUD TARJETA DE CRÉDITO",
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    /**
     * Metodo para obtener el Patrimonio no Comprometido del Socio.
     */
    public Decimal getPatrimonioSocio(string codigoSocio)
    {
        Decimal patrimonio = 0;
        Decimal activos = 0;
        Decimal pasivos = 0;
        Decimal sDecimal = 0;

        try
        {
            var recursosTC = new RecursosTarjetasCredito();
            DataSet ds = recursosTC.infoFinancieraSocio(codigoSocio, codEmpresa);
            if (ds != null)
            {
                for (int i = 0; i < ds.Tables["activosTC"].Rows.Count; i++)
                {
                    Decimal aux = Decimal.TryParse(ds.Tables["activosTC"].Rows[i]["Pn_Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                    activos += aux;
                }

                for (int i = 0; i < ds.Tables["pasivosTC"].Rows.Count; i++)
                {
                    Decimal aux = Decimal.TryParse(ds.Tables["pasivosTC"].Rows[i]["Pn_Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                    pasivos += aux;
                }

                patrimonio = activos - pasivos;
            }

            return patrimonio;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo obtener la información financiera del Socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "INFORMACION FINANCIERA SOCIO",
            });
            return patrimonio;
        }
    }

    public VeridictoHistorialCrediticio ValidaHistoricoCrediticioSocio(long codigoSocio, int codigoRequisito, int codigoProducto)
    {
        VeridictoHistorialCrediticio veredicto = new VeridictoHistorialCrediticio();
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC proceduresSolTC;
            MensajesVeredictoHistorialCrediticio VeredictoFinalHC = new MensajesVeredictoHistorialCrediticio();
            DataSet dsCredSmart;
            DataSet dsCredTrad;
            DataSet dsCredSmartCony = new DataSet();
            DataSet dsCredTradCony = new DataSet();


            //--Variables Globales Socio
            HistorialCrediticioSocio moraCredSmart = null;
            HistorialCrediticioSocio moraCredTradicional = null;
            HistorialCrediticioSocio moraTC = null;


            //--Variables Globales Conyuge
            bool existeConyuge = false;
            HistorialCrediticioSocio moraCredSmartCony = null;
            HistorialCrediticioSocio moraCredTradicionalCony = null;
            HistorialCrediticioSocio moraTCCony = null;

            clsModeloTC<HistorialCrediticioSocio> verificaMoraCreditosSmartCony = null;
            clsModeloTC<HistorialCrediticioSocio> verificaMoraCreditosTradicionalCony = null;
            clsModeloTC<HistorialCrediticioSocio> verificaMoraTarjetasCreditoCony = null;


            //***** Variables Veredicto Productos *****
            //--Socio
            VeredictoAnalisisProducto veredictoCredSmart = new VeredictoAnalisisProducto { VeredictoProducto = true, MensajeProducto = "" };
            AnalisisProducto veredictoDiasMoraCS = new AnalisisProducto { Veredicto = true, Mensaje = "" };
            AnalisisProducto veredictoDiasMoraPromCS = new AnalisisProducto { Veredicto = true, Mensaje = "" };

            VeredictoAnalisisProducto veredictoCredTrad = new VeredictoAnalisisProducto { VeredictoProducto = true, MensajeProducto = "" };
            AnalisisProducto veredictoDiasMoraCT = new AnalisisProducto { Veredicto = true, Mensaje = "" };
            AnalisisProducto veredictoDiasMoraPromCT = new AnalisisProducto { Veredicto = true, Mensaje = "" };

            VeredictoAnalisisProducto veredictoTarCred = new VeredictoAnalisisProducto { VeredictoProducto = true, MensajeProducto = "" };
            AnalisisProducto veredictoDiasMoraTC = new AnalisisProducto { Veredicto = true, Mensaje = "" };
            AnalisisProducto veredictoDiasMoraPromTC = new AnalisisProducto { Veredicto = true, Mensaje = "" };

            //--Conyuge
            VeredictoAnalisisProducto veredictoCredSmartCony = new VeredictoAnalisisProducto { VeredictoProducto = true, MensajeProducto = "" };
            AnalisisProducto veredictoDiasMoraCSCony = new AnalisisProducto { Veredicto = true, Mensaje = "" };
            AnalisisProducto veredictoDiasMoraPromCSCony = new AnalisisProducto { Veredicto = true, Mensaje = "" };

            VeredictoAnalisisProducto veredictoCredTradCony = new VeredictoAnalisisProducto { VeredictoProducto = true, MensajeProducto = "" };
            AnalisisProducto veredictoDiasMoraCTCony = new AnalisisProducto { Veredicto = true, Mensaje = "" };
            AnalisisProducto veredictoDiasMoraPromCTCony = new AnalisisProducto { Veredicto = true, Mensaje = "" };

            VeredictoAnalisisProducto veredictoTarCredCony = new VeredictoAnalisisProducto { VeredictoProducto = true, MensajeProducto = "" };
            AnalisisProducto veredictoDiasMoraTCCony = new AnalisisProducto { Veredicto = true, Mensaje = "" };
            AnalisisProducto veredictoDiasMoraPromTCCony = new AnalisisProducto { Veredicto = true, Mensaje = "" };

            /****************************************************************
            /             Se obtiene Historial Crediticio del Socio         /
            ****************************************************************/
            //--Creditos Smart
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            clsModeloTC<HistorialCrediticioSocio> verificaMoraCreditosSmart = proceduresSolTC.VerificaMoraCreditoSmart(int.Parse(codEmpresa), codigoSocio, out dsCredSmart);
            moraCredSmart = verificaMoraCreditosSmart.entity;

            //--Creditos Tradicional
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            clsModeloTC<HistorialCrediticioSocio> verificaMoraCreditosTradicional = proceduresSolTC.VerificaMoraCreditoTradicional(int.Parse(codEmpresa), codigoSocio, out dsCredTrad);
            moraCredTradicional = verificaMoraCreditosTradicional.entity;

            //--Tarjetas de Credito
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            clsModeloTC<HistorialCrediticioSocio> verificaMoraTarjetasCredito = proceduresSolTC.VerificaMoraTarjetasCredito(int.Parse(codEmpresa), codigoSocio);
            moraTC = verificaMoraTarjetasCredito.entity;

            /****************************************************************
            /          Se obtiene Historial Crediticio del Conyuge          /
            ****************************************************************/
            //--Se verifica si el socio tiene Conyuge
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string sErrorCony = "";
            long codigoSocioConyugue = proceduresSolTC.VerificaSocidadConyugal(codigoSocio, out sErrorCony);
            if (sErrorCony.Length == 0 && codigoSocioConyugue != 0)
            {
                existeConyuge = true;
            }

            if (existeConyuge)
            {
                //--Creditos Smart Conyuge
                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                verificaMoraCreditosSmartCony = proceduresSolTC.VerificaMoraCreditoSmart(int.Parse(codEmpresa), codigoSocioConyugue, out dsCredSmartCony);
                moraCredSmartCony = verificaMoraCreditosSmartCony.entity;

                //--Creditos Tradicional Conyuge
                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                verificaMoraCreditosTradicionalCony = proceduresSolTC.VerificaMoraCreditoTradicional(int.Parse(codEmpresa), codigoSocioConyugue, out dsCredTradCony);
                moraCredTradicionalCony = verificaMoraCreditosTradicionalCony.entity;

                //--Tarjetas de Credito Conyuge
                proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                verificaMoraTarjetasCreditoCony = proceduresSolTC.VerificaMoraTarjetasCredito(int.Parse(codEmpresa), codigoSocioConyugue);
                moraTCCony = verificaMoraTarjetasCreditoCony.entity;
            }

            //--Obtiene las condiciones para validar el Historial Crediticio del Socio
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet condicionesHC = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(codigoRequisito, codigoProducto, out sError);
            if (sError.Length == 0)
            {
                for (int i = 0; i < condicionesHC.Tables[0].Rows.Count; i++)
                {
                    int condicion = int.Parse(condicionesHC.Tables[0].Rows[i]["CONDICIONAL"].ToString());
                    int numRegistro = int.Parse(condicionesHC.Tables[0].Rows[i]["NUMERO_REGISTRO"].ToString());

                    #region Valida Historial Crediticio del Socio
                    //**** INICIO Valida dias mora en Creditos Smart
                    if (verificaMoraCreditosSmart.error.Length == 0 && moraCredSmart != null)
                    {
                        //log.Info("|SOCIO: " + codigoSocio + " |DESC: VERIFICA MORA CREDITO_SMART. |DIAS MORA: " + moraCredSmart.diasMora + " |DIAS MORA PROM: " + moraCredSmart.diasMoraPromedio + " |HISTORIAL: " + moraCredSmart.historial + " |CONDICION: " + condicion + "\n");
                        if (moraCredSmart.historial.Equals("S"))
                        {
                            if (dsCredSmart.Tables[0].Rows.Count > 0)
                            {
                                if (numRegistro == 1)
                                {
                                    bool flagCS = false;
                                    int diasMora = this.VeredictoDiasMora(dsCredSmart, condicion, codigoSocio, "CREDITOS SMART SOCIO", out flagCS);
                                    if (diasMora > 0 && flagCS)
                                    {
                                        veredictoDiasMoraCS.Mensaje = "CRÉDITO SMART: No puede continuar, Socio tiene historial con " + diasMora + " dias de mora en las cuotas pagadas.";
                                        veredictoDiasMoraCS.Veredicto = false;
                                    }
                                    else if (diasMora == -1)
                                    {
                                        veredictoDiasMoraCS.Mensaje = "CRÉDITO SMART: Ha ocurrido un error al validar días de mora.";
                                        veredictoDiasMoraCS.Veredicto = false;
                                    }
                                    else
                                    {
                                        veredictoDiasMoraCS.Mensaje = "CRÉDITO SMART: Continua, Socio tiene historial crediticio sin días de mora.";
                                    }
                                }
                                else if (numRegistro == 2)
                                {
                                    bool flagCS = false;
                                    int diasMoraProm = this.VeredictoDiasPromedioMora(dsCredSmart, condicion, codigoSocio, "CREDITOS SMART SOCIO", out flagCS);
                                    if (diasMoraProm > 0 && flagCS)
                                    {
                                        veredictoDiasMoraPromCS.Mensaje = "CRÉDITO SMART: No puede continuar, Socio tiene " + diasMoraProm + " días de mora promedio en las cuotas pagadas.";
                                        veredictoDiasMoraPromCS.Veredicto = false;
                                    }
                                    else if (diasMoraProm == -1)
                                    {
                                        veredictoDiasMoraPromCS.Mensaje = "CRÉDITO SMART: Ha ocurrido un error al validar días de mora promedio.";
                                        veredictoDiasMoraPromCS.Veredicto = false;
                                    }
                                    else
                                    {
                                        veredictoDiasMoraPromCS.Mensaje = "CRÉDITO SMART: Continua, Socio tiene historial crediticio sin días de mora promedio.";
                                    }
                                }
                            }
                            else
                            {
                                veredictoCredSmart.MensajeProducto = "CRÉDITO SMART: Continua, Socio tiene un excelente historial crediticio.";
                            }
                        }
                        else
                        {
                            veredictoCredSmart.MensajeProducto = "CRÉDITO SMART: Continua, Socio no tiene historial crediticio en CREA para validar días mora.";
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "VERIFICAR HISTORIAL CREDITICIO SOCIO - CREDITOS SMART",
                            Mensaje = verificaMoraCreditosSmart.error,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = verificaMoraCreditosSmart.error
                        });

                        veredictoCredSmart.VeredictoProducto = false;
                        veredictoCredSmart.MensajeProducto = "CRÉDITO SMART: Ha ocurrido un error al verificar los días de mora.";
                    }

                    veredictoCredSmart.DiasMora = veredictoDiasMoraCS;
                    veredictoCredSmart.DiasMoraProm = veredictoDiasMoraPromCS;
                    //**** FIN Valida dias mora en Creditos Smart

                    //**** INICIO Valida dias mora en creditos tradicional
                    if (verificaMoraCreditosTradicional.error.Length == 0 && moraCredTradicional != null)
                    {
                        //log.Info("|SOCIO: " + codigoSocio + " |DESC: VERIFICA MORA CREDITO_TRADICIONAL. |DIAS MORA: " + moraCredTradicional.diasMora + " |DIAS MORA PROM: " + moraCredTradicional.diasMoraPromedio + " |HISTORIAL: " + moraCredTradicional.historial + " |CONDICION: " + condicion + "\n");
                        if (moraCredTradicional.historial.Equals("S"))
                        {
                            if (dsCredTrad.Tables[0].Rows.Count > 0)
                            {
                                if (numRegistro == 1)
                                {

                                    bool flagCS = false;
                                    int diasMora = this.VeredictoDiasMora(dsCredTrad, condicion, codigoSocio, "CRÉDITO TRADICIONAL SOCIO", out flagCS);
                                    if (diasMora > 0 && flagCS)
                                    {
                                        veredictoDiasMoraCT.Mensaje = "CRÉDITO TRADICIONAL: No puede continuar, Socio tiene historial con " + diasMora + " dias de mora en las cuotas pagadas.";
                                        veredictoDiasMoraCT.Veredicto = false;
                                    }
                                    else if (diasMora == -1)
                                    {
                                        veredictoDiasMoraCT.Mensaje = "CRÉDITO TRADICIONAL: Ha ocurrido un error al validar días de mora.";
                                        veredictoDiasMoraCT.Veredicto = false;
                                    }
                                    else
                                    {
                                        veredictoDiasMoraCT.Mensaje = "CRÉDITO TRADICIONAL: Continua, Socio tiene historial crediticio sin días de mora.";
                                    }
                                }
                                else if (numRegistro == 2)
                                {
                                    bool flagCS = false;
                                    int diasMoraProm = this.VeredictoDiasPromedioMora(dsCredTrad, condicion, codigoSocio, "CRÉDITO TRADICIONAL SOCIO", out flagCS);
                                    if (diasMoraProm > 0 && flagCS)
                                    {
                                        veredictoDiasMoraPromCT.Mensaje = "CRÉDITO TRADICIONAL: No puede continuar, Socio tiene " + diasMoraProm + " días de mora promedio en las cuotas pagadas.";
                                        veredictoDiasMoraPromCT.Veredicto = false;
                                    }
                                    else if (diasMoraProm == -1)
                                    {
                                        veredictoDiasMoraPromCT.Mensaje = "CRÉDITO TRADICIONAL: Ha ocurrido un error al validar días de mora promedio.";
                                        veredictoDiasMoraPromCT.Veredicto = false;
                                    }
                                    else
                                    {
                                        veredictoDiasMoraPromCT.Mensaje = "CRÉDITO TRADICIONAL: Continua, Socio tiene historial crediticio sin días de mora promedio.";
                                    }
                                }
                            }
                            else
                            {
                                veredictoCredTrad.MensajeProducto = "CRÉDITO TRADICIONAL: Continua, Socio tiene un excelente historial crediticio.";
                            }
                        }
                        else
                        {
                            veredictoCredTrad.MensajeProducto = "CRÉDITO TRADICIONAL: Continua, Socio no tiene historial crediticio en CREA para validar días mora.";
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "VERIFICAR HISTORIAL CREDITICIO SOCIO - CREDITOS TRADICIONAL",
                            Mensaje = verificaMoraCreditosSmart.error,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = verificaMoraCreditosSmart.error
                        });

                        veredictoCredTrad.MensajeProducto = "CRÉDITO TRADICIONAL: Ha ocurrido un error al verificar los días de mora.";
                        veredictoCredTrad.VeredictoProducto = false;
                    }
                    veredictoCredTrad.DiasMora = veredictoDiasMoraCT;
                    veredictoCredTrad.DiasMoraProm = veredictoDiasMoraPromCT;
                    //**** FIN Valida dias mora en creditos tradicional

                    //**** INICIO Valida dias mora en Tarjetas de Crédito
                    if (verificaMoraTarjetasCredito.error.Length == 0 && moraTC != null)
                    {
                        //log.Info("|SOCIO: " + codigoSocio + " |DESC: VERIFICA MORA TC. |DIAS MORA: " + moraTC.diasMora + " |DIAS MORA PROM: " + moraTC.diasMoraPromedio + " |HISTORIAL: " + moraTC.historial + " |CONDICION: " + condicion + "\n");

                        if (moraTC.historial.Equals("S"))
                        {
                            if (moraTC.diasMora > condicion && numRegistro == 1)
                            {
                                veredictoDiasMoraTC.Mensaje = "TARJETAS CRÉDITO: No puede continuar, Socio tiene historial con " + moraTC.diasMora + " dias de mora.";
                                veredictoDiasMoraTC.Veredicto = false;
                            }
                            else if (moraTC.diasMoraPromedio > condicion && numRegistro == 2)
                            {
                                veredictoDiasMoraPromTC.Mensaje = "TARJETAS CRÉDITO: No puede continuar, Socio tiene " + moraTC.diasMoraPromedio + " días de mora promedio.";
                                veredictoDiasMoraPromTC.Veredicto = false;
                            }
                            else
                            {
                                veredictoTarCred.MensajeProducto = "TARJETAS CRÉDITO: Continua, Socio tiene excelente historial crediticio en el uso de sus tarjetas.";
                            }
                        }
                        else
                        {
                            veredictoTarCred.MensajeProducto = "TARJETAS CRÉDITO: Continua, Socio no disponse de tarjetas para validar días de mora.";
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = "VERIFICAR HISTORIAL CREDITICIO SOCIO - TARJETAS DE CREDITO",
                            Mensaje = verificaMoraTarjetasCredito.error,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = verificaMoraTarjetasCredito.error
                        });

                        veredictoTarCred.MensajeProducto = "Ha ocurrido un error al verificar los días de mora en Tarjetas de Crédito.";
                        veredictoTarCred.VeredictoProducto = false;
                    }
                    veredictoTarCred.DiasMora = veredictoDiasMoraTC;
                    veredictoTarCred.DiasMoraProm = veredictoDiasMoraPromTC;
                    //**** FIN Valida dias mora en Tarjetas de Crédito
                    #endregion

                    #region Valida Historial Crediticio del Cónyuge 
                    if (existeConyuge)
                    {
                        //**** INICIO Valida dias mora en Creditos Smart
                        if (verificaMoraCreditosSmartCony.error.Length == 0 && moraCredSmartCony != null)
                        {
                            //log.Info("|SOCIO: " + codigoSocioConyugue + " |DESC: VERIFICA CREDITO_SMART_CONYUGE. |DIAS MORA: " + moraCredSmartCony.diasMora + " |DIAS MORA PROM: " + moraCredSmartCony.diasMoraPromedio + " |HISTORIAL: " + moraCredSmartCony.historial + " |CONDICION: " + condicion + "\n");
                            if (moraCredSmartCony.historial.Equals("S"))
                            {
                                if (dsCredSmartCony.Tables[0].Rows.Count > 0)
                                {
                                    if (numRegistro == 1)
                                    {
                                        bool flagCS = false;
                                        int diasMora = this.VeredictoDiasMora(dsCredSmartCony, condicion, codigoSocioConyugue, "CREDITOS SMART CÓNYUGE", out flagCS);
                                        if (diasMora > 0 && flagCS)
                                        {
                                            veredictoDiasMoraCSCony.Mensaje = "CRÉDITO SMART CÓNYUGE: No puede continuar, Socio tiene historial con " + diasMora + " dias de mora en las cuotas pagadas.";
                                            veredictoDiasMoraCSCony.Veredicto = false;
                                        }
                                        else if (diasMora == -1)
                                        {
                                            veredictoDiasMoraCSCony.Mensaje = "CRÉDITO SMART CÓNYUGE: Ha ocurrido un error al validar días de mora.";
                                            veredictoDiasMoraCSCony.Veredicto = false;
                                        }
                                        else
                                        {
                                            veredictoDiasMoraCS.Mensaje = "CRÉDITO SMART CÓNYUGE: Continua, Socio tiene historial crediticio sin días de mora.";
                                        }
                                    }
                                    else if (numRegistro == 2)
                                    {
                                        bool flagCS = false;
                                        int diasMoraProm = this.VeredictoDiasPromedioMora(dsCredSmartCony, condicion, codigoSocioConyugue, "CREDITOS SMART CÓNYUGE", out flagCS);
                                        if (diasMoraProm > 0 && flagCS)
                                        {
                                            veredictoDiasMoraPromCSCony.Mensaje = "CRÉDITO SMART CÓNYUGE: No puede continuar, Socio tiene " + diasMoraProm + " días de mora promedio en las cuotas pagadas.";
                                            veredictoDiasMoraPromCSCony.Veredicto = false;
                                        }
                                        else if (diasMoraProm == -1)
                                        {
                                            veredictoDiasMoraPromCSCony.Mensaje = "CRÉDITO SMART CÓNYUGE: Ha ocurrido un error al validar días de mora promedio.";
                                            veredictoDiasMoraPromCSCony.Veredicto = false;
                                        }
                                        else
                                        {
                                            veredictoDiasMoraPromCSCony.Mensaje = "CRÉDITO SMART CÓNYUGE: Continua, Socio tiene historial crediticio sin días de mora promedio.";
                                        }
                                    }
                                }
                                else
                                {
                                    veredictoCredSmartCony.MensajeProducto = "CRÉDITO SMART CÓNYUGE: Continua, Socio tiene un excelente historial crediticio.";
                                }

                            }
                            else
                            {
                                veredictoCredSmartCony.MensajeProducto = "CRÉDITO SMART CÓNYUGE: Continua, Socio no tiene historial crediticio en CREA para validar días mora.";
                            }
                        }
                        else
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocioConyugue.ToString(),
                                Forma = "VERIFICAR HISTORIAL CREDITICIO CONYUGUE - CREDITOS SMART",
                                Mensaje = verificaMoraCreditosSmartCony.error,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = verificaMoraCreditosSmartCony.error
                            });

                            veredictoCredSmartCony.VeredictoProducto = false;
                            veredictoCredSmartCony.MensajeProducto = "CRÉDITO SMART CÓNYUGE: Ha ocurrido un error al verificar los días de mora.";
                        }
                        veredictoCredSmartCony.DiasMora = veredictoDiasMoraCSCony;
                        veredictoCredSmartCony.DiasMoraProm = veredictoDiasMoraPromCSCony;
                        //**** FIN Valida dias mora en Creditos Smart

                        //**** INICIO Valida dias mora en creditos tradicional
                        if (verificaMoraCreditosTradicionalCony.error.Length == 0 && moraCredTradicionalCony != null)
                        {
                            //log.Info("|SOCIO: " + codigoSocioConyugue + " |DESC: VERIFICA CREDITO_TRADICIONAL_CONYUGE. |DIAS MORA: " + moraCredTradicionalCony.diasMora + " |DIAS MORA PROM: " + moraCredTradicionalCony.diasMoraPromedio + " |HISTORIAL: " + moraCredTradicionalCony.historial + " |CONDICION: " + condicion + "\n");
                            if (moraCredTradicionalCony.historial.Equals("S"))
                            {
                                if (dsCredTradCony.Tables[0].Rows.Count > 0)
                                {
                                    if (numRegistro == 1)
                                    {

                                        bool flagCS = false;
                                        int diasMora = this.VeredictoDiasMora(dsCredTradCony, condicion, codigoSocioConyugue, "CRÉDITO TRADICIONAL CÓNYUGE", out flagCS);
                                        if (diasMora > 0 && flagCS)
                                        {
                                            veredictoDiasMoraCTCony.Mensaje = "CRÉDITO TRADICIONAL CÓNYUGE: No puede continuar, Socio tiene historial con " + diasMora + " dias de mora en las cuotas pagadas.";
                                            veredictoDiasMoraCTCony.Veredicto = false;
                                        }
                                        else if (diasMora == -1)
                                        {
                                            veredictoDiasMoraCTCony.Mensaje = "CRÉDITO TRADICIONAL CÓNYUGE: Ha ocurrido un error al validar días de mora.";
                                            veredictoDiasMoraCTCony.Veredicto = false;
                                        }
                                        else
                                        {
                                            veredictoDiasMoraCT.Mensaje = "CRÉDITO TRADICIONAL CÓNYUGE: Continua, Socio tiene historial crediticio sin días de mora.";
                                        }
                                    }
                                    else if (numRegistro == 2)
                                    {
                                        bool flagCS = false;
                                        int diasMoraProm = this.VeredictoDiasPromedioMora(dsCredTradCony, condicion, codigoSocioConyugue, "CRÉDITO TRADICIONAL CÓNYUGE", out flagCS);
                                        if (diasMoraProm > 0 && flagCS)
                                        {
                                            veredictoDiasMoraPromCTCony.Mensaje = "CRÉDITO TRADICIONAL CÓNYUGE: No puede continuar, Socio tiene " + diasMoraProm + " días de mora promedio en las cuotas pagadas.";
                                            veredictoDiasMoraPromCTCony.Veredicto = false;
                                        }
                                        else if (diasMoraProm == -1)
                                        {
                                            veredictoDiasMoraPromCTCony.Mensaje = "CRÉDITO TRADICIONAL CÓNYUGE: Ha ocurrido un error al validar días de mora promedio.";
                                            veredictoDiasMoraPromCTCony.Veredicto = false;
                                        }
                                        else
                                        {
                                            veredictoDiasMoraPromCTCony.Mensaje = "CRÉDITO TRADICIONAL CÓNYUGE: Continua, Socio tiene historial crediticio sin días de mora promedio.";
                                        }
                                    }
                                }
                                else
                                {
                                    veredictoCredTradCony.MensajeProducto = "CRÉDITO TRADICIONAL CÓNYUGE: Continua, Socio tiene un excelente historial crediticio.";
                                }
                            }
                            else
                            {
                                veredictoCredTradCony.MensajeProducto = "CRÉDITO TRADICIONAL CÓNYUGE: Continua, Socio no tiene historial crediticio en CREA para validar días mora.";
                            }
                        }
                        else
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocioConyugue.ToString(),
                                Forma = "VERIFICAR HISTORIAL CREDITICIO CONYUGUE - CREDITOS TRADICIONAL",
                                Mensaje = verificaMoraCreditosTradicionalCony.error,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = verificaMoraCreditosTradicionalCony.error
                            });

                            veredictoCredTradCony.MensajeProducto = "CRÉDITO TRADICIONAL CÓNYUGE: Ha ocurrido un error al verificar los días de mora.";
                            veredictoCredTradCony.VeredictoProducto = false;
                        }
                        veredictoCredTradCony.DiasMora = veredictoDiasMoraCTCony;
                        veredictoCredTradCony.DiasMoraProm = veredictoDiasMoraPromCTCony;
                        //**** FIN Valida dias mora en creditos tradicional

                        //**** INICIO Valida dias mora en Tarjetas de Crédito
                        if (verificaMoraTarjetasCreditoCony.error.Length == 0 && moraTCCony != null)
                        {
                            //log.Info("|SOCIO: " + codigoSocioConyugue + " |DESC: VERIFICA MORA TC_CONYUGE. |DIAS MORA: " + moraTCCony.diasMora + " |DIAS MORA PROM: " + moraTCCony.diasMoraPromedio + " |HISTORIAL: " + moraTCCony.historial + " |CONDICION: " + condicion + "\n");
                            if (moraTCCony.historial.Equals("S"))
                            {
                                if (moraTCCony.diasMora > condicion && numRegistro == 1)
                                {
                                    veredictoDiasMoraTCCony.Mensaje = "TARJETAS CRÉDITO CÓNYUGE: No puede continuar, Socio tiene historial con " + moraTC.diasMora + " dias de mora.";
                                    veredictoDiasMoraTCCony.Veredicto = false;
                                }
                                else if (moraTC.diasMoraPromedio > condicion && numRegistro == 2)
                                {
                                    veredictoDiasMoraPromTCCony.Mensaje = "TARJETAS CRÉDITO CÓNYUGE: No puede continuar, Socio tiene " + moraTC.diasMoraPromedio + " días de mora promedio.";
                                    veredictoDiasMoraPromTCCony.Veredicto = false;
                                }
                                else
                                {
                                    veredictoTarCred.MensajeProducto = "TARJETAS CRÉDITO CÓNYUGE: Continua, Socio tiene excelente historial crediticio en el uso de sus tarjetas.";
                                }
                            }
                            else
                            {
                                veredictoTarCredCony.MensajeProducto = "TARJETAS CRÉDITO CÓNYUGE: Continua, Socio no disponse de tarjetas para validar días de mora.";
                            }
                        }
                        else
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocioConyugue.ToString(),
                                Forma = "VERIFICAR HISTORIAL CREDITICIO CONYUGUE - TARJETAS DE CREDITO",
                                Mensaje = verificaMoraTarjetasCreditoCony.error,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = verificaMoraTarjetasCreditoCony.error
                            });

                            veredictoTarCredCony.MensajeProducto = "Ha ocurrido un error al verificar los días de mora en Tarjetas de Crédito del Cónyuge.";
                            veredictoTarCredCony.VeredictoProducto = false;
                        }
                        veredictoTarCredCony.DiasMora = veredictoDiasMoraTCCony;
                        veredictoTarCredCony.DiasMoraProm = veredictoDiasMoraPromTCCony;
                        //**** FIN Valida dias mora en Tarjetas de Crédito
                    }
                    #endregion
                }

                #region ---Veredicto final
                VeredictoFinalHC.CredSmart = veredictoCredSmart;
                VeredictoFinalHC.CredTrad = veredictoCredTrad;
                VeredictoFinalHC.TarjetaCredito = veredictoTarCred;

                if (existeConyuge)
                {
                    veredicto.TieneConyuge = true;
                    VeredictoFinalHC.CredSmartCony = veredictoCredSmartCony;
                    VeredictoFinalHC.CredTradCony = veredictoCredTradCony;
                    VeredictoFinalHC.TarjetaCreditoCony = veredictoTarCredCony;
                }
                else
                {
                    veredicto.TieneConyuge = false;
                }

                if (veredictoCredSmart.VeredictoProducto && veredictoCredTrad.VeredictoProducto && veredictoTarCred.VeredictoProducto)
                {
                    if (veredictoCredSmart.DiasMora.Veredicto && veredictoCredSmart.DiasMoraProm.Veredicto &&
                        veredictoCredTrad.DiasMora.Veredicto && veredictoCredTrad.DiasMoraProm.Veredicto &&
                        veredictoTarCred.DiasMora.Veredicto && veredictoTarCred.DiasMoraProm.Veredicto)
                    {
                        if (existeConyuge)
                        {
                            if (veredictoCredSmartCony.VeredictoProducto && veredictoCredTradCony.VeredictoProducto && veredictoTarCredCony.VeredictoProducto)
                            {
                                if (veredictoCredSmartCony.DiasMora.Veredicto && veredictoCredSmartCony.DiasMoraProm.Veredicto &&
                                    veredictoCredTradCony.DiasMora.Veredicto && veredictoCredTradCony.DiasMoraProm.Veredicto &&
                                    veredictoTarCredCony.DiasMora.Veredicto && veredictoTarCredCony.DiasMoraProm.Veredicto)
                                {
                                    veredicto.error = 0;
                                    veredicto.HistorialCrediticio = VeredictoFinalHC;
                                }
                                else
                                {
                                    veredicto.error = 1;
                                    veredicto.HistorialCrediticio = VeredictoFinalHC;
                                }
                            }
                            else
                            {
                                veredicto.error = -1;
                                veredicto.HistorialCrediticio = VeredictoFinalHC;
                            }
                        }
                        else
                        {
                            veredicto.error = 0;
                            veredicto.HistorialCrediticio = VeredictoFinalHC;
                        }
                    }
                    else
                    {
                        veredicto.error = 1;
                        veredicto.HistorialCrediticio = VeredictoFinalHC;
                    }
                }
                else
                {
                    veredicto.error = -1;
                    veredicto.HistorialCrediticio = VeredictoFinalHC;
                }
                #endregion
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "sError: VERIFICAR HISTORIAL CREDITICIO SOCIO",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                veredicto.mensaje = "Ha ocurrido un error al obtener las condiciones para validar el Historial Crediticio del socio";
                veredicto.error = -1;
                return veredicto;
            }
            return veredicto;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al verificar el Historial Crediticio del socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VERIFICAR HISTORIAL CREDITICIO SOCIO",
            });

            veredicto.mensaje = sMensajeError;
            veredicto.error = 1;
            return veredicto;
        }
    }

    //--Valida los dias de mora
    public int VeredictoDiasMora(DataSet ds, int condicion, long codigoSocio, string producto, out bool flag)
    {
        int diasMora = 0;
        flag = false;
        var datosConexionBD = DatosConexionBD;

        int diasMoraCredito;
        int diasMoraPromedio;
        int cuota;
        clsProcedimientosSolicitudTC procSolTC;

        try
        {
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string numCredito = ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString();
                int cuotasPagadas = int.Parse(ds.Tables[0].Rows[i]["CUOTAS_PAGADAS"].ToString());
                //log.Info("|SOCIO: " + codigoSocio + " |DESC: ANALIZANDO DIAS MORA. |CREDITO: " + numCredito + " |CUOTAS_PAGADAS: " + cuotasPagadas + "\n");
                //for (int j = cuotasPagadas; j > 0; j--)
                //{
                //    procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //    int diasMoraCred = procSolTC.ObtieneDiasMora(numCredito, j);
                //    if (diasMoraCred == -1)
                //    {
                //        diasMora = diasMoraCred;
                //        break;
                //    }

                //    if (diasMoraCred >= 0)
                //    {
                //        if (diasMoraCred > condicion)
                //        {
                //            diasMora = diasMoraCred;
                //            flag = true;
                //            break;
                //        }
                //    }
                //}

                procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                int resultado = procSolTC.VerificaDiasMoraXCredito(numCredito, cuotasPagadas, condicion, producto, codigoSocio, out diasMoraCredito, out diasMoraPromedio, out cuota);

                if (resultado == -1)
                {
                    diasMora = resultado;
                    break;
                }

                if (resultado == 0)
                {
                    if (diasMoraCredito > condicion)
                    {
                        diasMora = diasMoraCredito;
                        flag = true;
                        break;
                    }
                }
            }
            return diasMora;
        }
        catch (Exception ex)
        {
            diasMora = -1;
            flag = false;
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al validar la mora en " + producto,
                Forma = "EXCEPTION VALIDA MORA " + producto,
            });

            return diasMora;
        }
    }

    //--Valida el promedio de dias mora
    public int VeredictoDiasPromedioMora(DataSet ds, int condicion, long codigoSocio, string producto, out bool flag)
    {
        int diasMoraPro = 0;
        flag = false;
        var datosConexionBD = DatosConexionBD;
        clsProcedimientosSolicitudTC procSolTC;

        try
        {
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string numCredito = ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString();
                int cuotasPagadas = int.Parse(ds.Tables[0].Rows[i]["CUOTAS_PAGADAS"].ToString());
                //log.Info("|SOCIO: " + codigoSocio + " |DESC: ANALIZANDO MORA PROMEDIO. |CREDITO: " + numCredito + " |CUOTAS_PAGADAS: " + cuotasPagadas + "\n");

                if (cuotasPagadas > 0)
                {
                    //--Obtiene los dias mora y dias mora promedio                  
                    int DiasMora = 0;
                    int MoraPromedio = 0;
                    int CuotaMora = 0;
                    procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    int resultado = procSolTC.VerificaDiasMoraXCredito(numCredito, cuotasPagadas, condicion, producto, codigoSocio, out DiasMora, out MoraPromedio, out CuotaMora);

                    if (resultado == -1)
                    {
                        diasMoraPro = resultado;
                        break;
                    }

                    if (resultado == 0)
                    {
                        if (MoraPromedio > condicion)
                        {
                            diasMoraPro = MoraPromedio;
                            flag = true;
                            //log.Info("CREDITO DIAS MORA PROMEDIO...:" + numCredito + " CUOTAS_PAGADAS...:" + cuotasPagadas + " TOTAL DIAS MORA...:" + DiasMora + " CALCULO DIAS MORA PROMEDIO...:" + MoraPromedio + "\n");
                            break;
                        }
                    }
                }
            }
            return diasMoraPro;
        }
        catch (Exception ex)
        {
            diasMoraPro = -1;
            flag = false;
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al validar la mora en " + producto,
                Forma = "EXCEPTION VALIDA MORA PROMEDIO " + producto,
            });

            return diasMoraPro;
        }
    }

    //--Consume los API: Score y Monto TC
    public ResponseModeloTC ConsumeApiModeloTC(List<SociosRequestModelo> socios, int canal, bool esMasivo, long usuario, string terminal, long idConsulta, out string msgError, int scoreEquifax)
    {
        string jsonRequestScore;
        string jsonRequestMonto;
        string etiqueta;
        string sMensajeError;
        string codigoEquifax;
        clsWSModeloTC modeloTC = new clsWSModeloTC();
        ResponseModeloTC response = null;

        string urlScore = "";
        string urlMonto = "";
        List<TramasModeloTC> tramasModeloTC = new List<TramasModeloTC>();

        decimal decimalOut;
        int intOut;
        msgError = "";
        //--Se obtiene las credenciales de Equifax 360
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCredenciales = procSolTC.CredencialesModeloTC(1, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS SOLICITUD TC",
                    Mensaje = "ERROR CONSULTA CREDENCIALES MODELO TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                msgError = "Ha ocurrido un error al obtener credenciales del Api Modelo.";
                response = null;
                return response;
            }
            else
            {
                for (int i = 0; i < dsCredenciales.Tables[0].Rows.Count; i++)
                {
                    if (dsCredenciales.Tables[0].Rows[i]["DESCRIPCION"].ToString().Equals("SCORE"))
                    {
                        urlScore = dsCredenciales.Tables[0].Rows[i]["URL"].ToString();
                    }

                    if (dsCredenciales.Tables[0].Rows[i]["DESCRIPCION"].ToString().Equals("MONTO"))
                    {
                        urlMonto = dsCredenciales.Tables[0].Rows[i]["URL"].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "Excepcion: Consulta credenciales Modelo TC",
                Forma = "RECURSOS SOLICITUD TC",
            });
            msgError = "Exception: Ha ocurrido un error al obtener credenciales del Api Modelo.";
            return null;
        }

        //--Proceso Masivo
        if (esMasivo)
        {
            try
            {
                List<RequestModeloTC> requestList = new List<RequestModeloTC>();
                int cont = 1;
                foreach (SociosRequestModelo socio in socios)
                {
                    //--Obtengo los datos para armar el JSON request
                    var infoRequest = this.GetInfoRequestApiModelo(socio.cedula);
                    if (infoRequest.error.Length == 0)
                    {
                        log.Info("NRO: " + cont + " |CODIGO_SOCIO: " + socio.codigoSocio + " |DESC: Info request API OK. \n");

                        RequestModeloTC req = new RequestModeloTC();
                        req = infoRequest.entity;
                        requestList.Add(req);
                    }
                    else
                    {
                        log.Warn("NRO: " + cont + " |CODIGO_SOCIO: " + socio.codigoSocio + " |DESC: " + infoRequest.error + "\n");
                    }
                    cont++;
                }

                //--Consumo el API
                RequestResponseApiModeloTC requestDetails = new RequestResponseApiModeloTC
                {
                    details = requestList
                };

                //--Convierto a JSON el Request
                jsonRequestScore = JsonConvert.SerializeObject(requestDetails);

                string jsonResponseScore = modeloTC.ConsumeWSApiModeloTCScore(urlScore, jsonRequestScore, out sMensajeError, out etiqueta);
                if (sMensajeError.Length == 0 && etiqueta.Equals("OK"))
                {
                    //--Seteo la tramas de entrada y salida
                    tramasModeloTC.Add(new TramasModeloTC { Modulo = "S", Request = jsonRequestScore, Response = jsonResponseScore });

                    //--Guardo la trama de Entrada y Salida
                    Boolean saveTramaSalida = this.GuardarTramasModeloTC(0, tramasModeloTC, usuario, canal, idConsulta);
                    if (!saveTramaSalida)
                    {
                        response = null;
                        return response;
                    }

                    //--Convierto el JSON de respuesta en Objeto
                    response = JsonConvert.DeserializeObject<ResponseModeloTC>(jsonResponseScore);

                    if (response.details == null)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "ERROR WS API MODELO MASIVO",
                            Mensaje = "API MODELO NO DEVUELVE INFORMACION",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = jsonResponseScore
                        });
                    }
                    else
                    {
                        var responseDetails = response.details;

                        //--Guardo el resultado del Modelo
                        Boolean saveResultModel = this.GuardaResultadoListModeloTC(requestList, responseDetails, canal);

                        if (!saveResultModel)
                            response = null;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "ERROR WS API MODELO MASIVO",
                        Mensaje = etiqueta,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sMensajeError
                    });
                }
            }
            catch (Exception ex)
            {

                sMensajeError = "Exception WS Masivo: Ha ocurrido un error al consumir el API MODELO TC.";
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex,
                    Mensaje = sMensajeError,
                    Forma = "ERROR WS API MODELO MASIVO",
                });

                return null;
            }
        }
        //--Proceso Individual
        else
        {
            try
            {
                var datosConexionBD = DatosConexionBD;

                #region CONSUME API MODELO TC: MONTO
                clsProcedimientosSolicitudTC procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsInfoTarjetas = procSolTC.InfoTarjetasSocio(socios[0].cedula, out sError);
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = socios[0].codigoSocio.ToString(),
                        Forma = "RECURSOS SOLICITUD TC",
                        Mensaje = "ERROR INFORMACIÓN TC DEL SOCIO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    msgError = "API Monto: Ha ocurrido un error al obtener información de Tarjetas del Socio.";
                    return null;
                }

                //--Genero el Request
                RequestMontoModeloTC requestMonto = new RequestMontoModeloTC()
                {
                    details = new List<DetailRequestMontoModeloTC>() {
                        new DetailRequestMontoModeloTC()
                        {
                            CUPO_MAX_TC = Decimal.TryParse(dsInfoTarjetas.Tables[0].Rows[0]["CUPO_MAX_TC"].ToString(), out  decimalOut) ? decimalOut : 0,
                            N_TC_ACTIVAS = int.TryParse(dsInfoTarjetas.Tables[0].Rows[0]["TC_ACTIVAS"].ToString(), out   intOut) ? intOut : 0
                        }
                    }
                };

                jsonRequestMonto = JsonConvert.SerializeObject(requestMonto);

                //--Consumo el API
                string jsonResponseMonto = modeloTC.ConsumeWSApiModeloTCMonto(urlMonto, jsonRequestMonto, out sMensajeError, out etiqueta);
                if (sMensajeError.Length != 0 && !etiqueta.Equals("OK"))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = socios[0].codigoSocio.ToString(),
                        Forma = "RECURSOS SOLICITUD TC",
                        Mensaje = etiqueta,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sMensajeError
                    });
                    msgError = "MODELO TC: Ha ocurrido un error al consumir el Api Monto.";
                    return null;
                }

                //--Convierto el JSON de respuesta en Objeto
                log.Info("RESPONSE MONTO...:" + jsonResponseMonto + "\n");
                ResponseMontoModeloTC responseMonto = JsonConvert.DeserializeObject<ResponseMontoModeloTC>(jsonResponseMonto);

                //--Seteo la tramas de entrada y salida: MONTO
                tramasModeloTC.Add(new TramasModeloTC { Modulo = "M", Request = jsonRequestMonto, Response = jsonResponseMonto });
                #endregion

                #region CONSUME API MODELO TC: SCORE

                #region//--Obtengo los datos para armar el JSON request
                jsonRequestScore = this.GetJsonRequestScore(socios[0].cedula, out codigoEquifax, out sError);

                if (sError.Length == 0)
                {
                    log.Info("\t\t**********JSON_REQUEST_API-MODELO**********\n" + jsonRequestScore + "\n\n");
                    string jsonResponseScore = modeloTC.ConsumeWSApiModeloTCScore(urlScore, jsonRequestScore, out sMensajeError, out etiqueta);
                    if (sMensajeError.Length == 0 && etiqueta.Equals("OK"))
                    {
                        //--Seteo la tramas de entrada y salida: SCORE
                        tramasModeloTC.Add(new TramasModeloTC { Modulo = "S", Request = jsonRequestScore, Response = jsonResponseScore });

                        //--Guardo la trama de salida
                        Boolean saveTramaSalida = this.GuardarTramasModeloTC(socios[0].codigoSocio, tramasModeloTC, usuario, canal, idConsulta);
                        if (!saveTramaSalida)
                        {
                            msgError = "Ha ocurrido un error al guardar las tramas de entrada y salida del Modelo.";
                            response = null;
                            return response;
                        }

                        //--Convierto el JSON de respuesta en Objeto
                        string[] charsToRemove = new string[] { "0.11" };
                        string[] charsToRemove1 = new string[] { "-0.17" };

                        //jsonResponseScore = jsonResponseScore.Replace(charsToRemove[0], "AGE_CIUDAD");
                        //jsonResponseScore = jsonResponseScore.Replace(charsToRemove1[0], "AGENCIA");

                        log.Info("RESPONSE SCORE...:" + jsonResponseScore + "\n");
                        response = JsonConvert.DeserializeObject<ResponseModeloTC>(jsonResponseScore);

                        if (response.details == null)
                        {
                            //log.Info("\t\t**********ERROR: JSON_RESPONSE_API-MODELO**********\n" + jsonResponse + "\n\n");
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = socios[0].codigoSocio.ToString(),
                                Forma = "ERROR WS API MODELO SCORE",
                                Mensaje = "API MODELO NO DEVUELVE INFORMACION",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = jsonResponseScore
                            });
                            msgError = "API SCORE: Ha ocurrido un error al consultar el modelo.";
                        }
                        else
                        {
                            //log.Info("\t\t**********OK: JSON_RESPONSE_API-MODELO**********\n" + jsonResponse + "\n\n");

                            //Seteo el valor del Monto Asiganado por el Modelo TC
                            response.montos = responseMonto.details;

                            //--Guardo el resultado del Modelo
                            Boolean saveResultModel = this.GuardaResultadoModeloTC(socios[0].codigoSocio, codigoEquifax, response, canal, usuario, terminal, idConsulta, scoreEquifax);

                            if (!saveResultModel)
                            {
                                msgError = "API SCORE: Ha ocurrido un error al guardar el resultado del Modelo.";
                                response = null;
                            }
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = socios[0].codigoSocio.ToString(),
                            Forma = "ERROR WS API MODELO SCORE",
                            Mensaje = etiqueta,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });
                        msgError = "API SCORE: Ha ocurrido un error al consultar el Modelo.";
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = socios[0].codigoSocio.ToString(),
                        Forma = "sError: OBTENER INFO REQUEST API MODELO SCORE",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    msgError = "API SCORE: Ha ocurrido un error al obtener información del Socio para consultar el Modelo.";
                }
                #endregion

                #region//--Obtengo los datos para armar el JSON request Object
                /*var infoRequest = this.GetInfoRequestApiModelo(socios[0].cedula);
                RequestModeloTC request = infoRequest.entity;

                if (infoRequest.error.Length == 0)
                {
                    //--Convierto el Objeto RequestModeloTC en un JSON para consumir el API
                    RequestResponseApiModeloTC requestDetails = new RequestResponseApiModeloTC
                    {
                        details = new List<RequestModeloTC>()
                        {
                            request
                        }
                    };

                    jsonRequestScore = JsonConvert.SerializeObject(requestDetails);

                    //log.Info("\t\t**********JSON_REQUEST_API-MODELO**********\n" + jsonRequest + "\n\n");
                    string jsonResponseScore = modeloTC.ConsumeWSApiModeloTCScore(urlScore, jsonRequestScore, out sMensajeError, out etiqueta);
                    if (sMensajeError.Length == 0 && etiqueta.Equals("OK"))
                    {
                        //--Seteo la tramas de entrada y salida: SCORE
                        tramasModeloTC.Add(new TramasModeloTC { Modulo = "S", Request = jsonRequestScore, Response = jsonResponseScore });

                        //--Guardo la trama de salida
                        Boolean saveTramaSalida = this.GuardarTramasModeloTC(socios[0].codigoSocio, tramasModeloTC, usuario, canal);
                        if (!saveTramaSalida)
                        {
                            response = null;
                            return response;
                        }

                        //--Convierto el JSON de respuesta en Objeto
                        string[] charsToRemove = new string[] { "0.11" };
                        string[] charsToRemove1 = new string[] { "-0.17" };

                        jsonResponseScore = jsonResponseScore.Replace(charsToRemove[0], "AGE_CIUDAD");
                        jsonResponseScore = jsonResponseScore.Replace(charsToRemove1[0], "AGENCIA");

                        log.Info("RESPONSE SCORE...:" + jsonResponseScore + "\n");
                        response = JsonConvert.DeserializeObject<ResponseModeloTC>(jsonResponseScore);

                        if (response.details == null)
                        {
                            //log.Info("\t\t**********ERROR: JSON_RESPONSE_API-MODELO**********\n" + jsonResponse + "\n\n");
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = socios[0].codigoSocio.ToString(),
                                Forma = "ERROR WS API MODELO SCORE",
                                Mensaje = "API MODELO NO DEVUELVE INFORMACION",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = jsonResponseScore
                            });
                        }
                        else
                        {
                            //log.Info("\t\t**********OK: JSON_RESPONSE_API-MODELO**********\n" + jsonResponse + "\n\n");

                            //Seteo el valor del Monto Asiganado por el Modelo TC
                            response.montos = responseMonto.details;

                            //--Guardo el resultado del Modelo
                            Boolean saveResultModel = this.GuardaResultadoModeloTC(socios[0].codigoSocio, requestDetails.details[0], response, canal, usuario, terminal);

                            if (!saveResultModel)
                                response = null;
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = socios[0].codigoSocio.ToString(),
                            Forma = "ERROR WS API MODELO SCORE",
                            Mensaje = etiqueta,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = socios[0].codigoSocio.ToString(),
                        Forma = "sError: OBTENER INFO REQUEST API MODELO SCORE",
                        Mensaje = infoRequest.error,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = infoRequest.error
                    });
                }*/
                #endregion

                #endregion
            }
            catch (Exception ex)
            {
                sMensajeError = "Exception WS: Ha ocurrido un error al consumir el API MODELO TC.";
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = socios[0].codigoSocio.ToString(),
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex,
                    Mensaje = sMensajeError,
                    Forma = "ERROR WS API MODELO",
                });
                msgError = "API MODELO EXCEPTION: Ha ocurrido un error al consultar el MONTO y SCORE.";
                return response;
            }
        }

        return response;
    }

    //--Metodo para armar el JSON request Score
    public string GetJsonRequestScore(string cedula, out string codigoEquifax, out string sError)
    {
        string json = null;
        codigoEquifax = "0";
        var datosConexionBD = DatosConexionBD;
        clsProcedimientosSolicitudTC procSolTC;

        try
        {
            //--Se obtiene los datos del Socio
            procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsSocios = procSolTC.InfoSocioModeloTC(cedula, out sError);

            if (sError.Length == 0)
            {
                //--Se obtiene los datos de Equifax 360.
                procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsEq360 = procSolTC.InfoEquifax360ModeloTC(cedula, out sError);

                if (sError.Length == 0)
                {
                    //--Se obtiene los datos de Riesgos
                    procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsRiesgos = procSolTC.InfoRiesgosModeloTC(cedula, out sError);

                    if (sError.Length == 0)
                    {
                        if (dsSocios.Tables[0].Rows.Count > 0)
                        {
                            if (dsRiesgos.Tables[0].Rows.Count > 0)
                            {
                                if (dsEq360.Tables[0].Rows.Count > 0)
                                {
                                    codigoEquifax = dsEq360.Tables[0].Rows[0]["CODIGO_EQUIFAX"].ToString();

                                    //--Fechas
                                    string FECHA_INICIO_HIST_CRED = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["FECHA_INICIO_HIST_CRED"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["FECHA_INICIO_HIST_CRED"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                                    string SRI_FECHA_INICIO_ACTS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_FECHA_INICIO_ACTS"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["SRI_FECHA_INICIO_ACTS"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                                    string SRI_FECHA_SUSP_DEF = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_FECHA_SUSP_DEF"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["SRI_FECHA_SUSP_DEF"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");

                                    //--Lleno informacion
                                    RequestModeloTC request = new RequestModeloTC
                                    {
                                        ACTUAL_ACRS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_ACRS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_ACRS"].ToString().Replace(",", ".") /*5*/,
                                        ACTUAL_CUOTA_EST_MENS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_CUOTA_EST_MENS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_CUOTA_EST_MENS"].ToString().Replace(",", ".")/*1262.81*/  ,
                                        ACTUAL_ENDTO_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_ENDTO_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_ENDTO_COM"].ToString().Replace(",", ".")/*0.0*/  ,
                                        ACTUAL_ENDTO_FIN = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_ENDTO_FIN"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_ENDTO_FIN"].ToString().Replace(",", ".")/*20619.78*/  ,
                                        ACTUAL_OPS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_OPS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_OPS_POR_VENC"].ToString().Replace(",", ".")/*11*/  ,
                                        ACTUAL_SDOS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_SDOS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_SDOS_POR_VENC"].ToString().Replace(",", ".")/*1517.64*/  ,
                                        ACTUAL_SDO_VCDO_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_SDO_VCDO_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_SDO_VCDO_COM"].ToString().Replace(",", ".")/*0.0*/  ,
                                        ACTUAL_SDO_VCDO_FIN = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ACTUAL_SDO_VCDO_FIN"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ACTUAL_SDO_VCDO_FIN"].ToString().Replace(",", ".")/*0.0*/  ,
                                        AGENCIA = dsSocios.Tables[0].Rows[0]["AGENCIA"].ToString(),
                                        AGE_CIUDAD = dsSocios.Tables[0].Rows[0]["AGE_CIUDAD"].ToString(),
                                        AGE_PROV = dsSocios.Tables[0].Rows[0]["AGE_PROV"].ToString(),
                                        CARTERA_CSTGDA_MONTO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["CARTERA_CSTGDA_MONTO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["CARTERA_CSTGDA_MONTO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        CARTERA_CSTGDA_NRO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["CARTERA_CSTGDA_NRO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["CARTERA_CSTGDA_NRO"].ToString().Replace(",", ".")/*0*/  ,
                                        CREDITOS_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["CREDITOS_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["CREDITOS_COM"].ToString().Replace(",", ".")/*0*/  ,
                                        CREDITOS_IECE = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["CREDITOS_IECE"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["CREDITOS_IECE"].ToString().Replace(",", ".")/*0*/  ,
                                        CUOTA_EST_M = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["CUOTA_EST_M"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["CUOTA_EST_M"].ToString().Replace(",", ".")/*1262.81*/  ,
                                        DEM_JUD_MONTO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEM_JUD_MONTO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEM_JUD_MONTO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEM_JUD_NRO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEM_JUD_NRO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEM_JUD_NRO"].ToString().Replace(",", ".")/*0*/  ,
                                        DEUDA_RPTDO_RFR_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUDA_RPTDO_RFR_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUDA_RPTDO_RFR_DIAS_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_DIAS_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_DIAS_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUDA_RPTDO_RFR_NO_DEVENGA_INT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_NO_DEVENGA_INT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_NO_DEVENGA_INT"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUDA_RPTDO_RFR_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_POR_VENC"].ToString().Replace(",", ".")/*23506.52*/  ,
                                        DEUDA_RPTDO_RFR_SDO_TOT_INV = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_SDO_TOT_INV"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_SDO_TOT_INV"].ToString().Replace(",", ".")/*23506.52*/  ,
                                        DEUDA_RPTDO_RFR_TOT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_TOT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_TOT"].ToString().Replace(",", ".")/*23506.52*/  ,
                                        DEUDA_RPTDO_RFR_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SBS_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SBS_CUOTA_M = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_CUOTA_M"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_CUOTA_M"].ToString().Replace(",", ".")/*428.93*/  ,
                                        RPTDO_SBS_CUPO_MONTO_ORIG = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_CUPO_MONTO_ORIG"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_CUPO_MONTO_ORIG"].ToString().Replace(",", ".")/*18000.0*/  ,
                                        RPTDO_SBS_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SBS_NDI = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_NDI"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_NDI"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SBS_SDO_DEUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_SDO_DEUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_SDO_DEUD"].ToString().Replace(",", ".")/*1144.96*/  ,
                                        RPTDO_SBS_TOT_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_TOT_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_TOT_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SBS_TOT_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SBS_TOT_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SBS_TOT_VENC"].ToString().Replace(",", ".")/*1144.96*/  ,
                                        DEUD_HIST_CART_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_CART_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_CART_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_NO_DEVENGA_INT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_NO_DEVENGA_INT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_NO_DEVENGA_INT"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_POR_VENC"].ToString().Replace(",", ".")/*20633.78*/  ,
                                        DEUD_HIST_SALDO_DEUDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_SALDO_DEUDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_SALDO_DEUDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_M0_M1 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M0_M1"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M0_M1"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_M12_M24 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M12_M24"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M12_M24"].ToString().Replace(",", ".")/*0.0*/ ,
                                        DEUD_HIST_VCDO_M1_M2 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M1_M2"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M1_M2"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_M2_M3 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M2_M3"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M2_M3"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_M3_M6 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M3_M6"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M3_M6"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_M6_M9 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M6_M9"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M6_M9"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_M9_M12 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M9_M12"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_M9_M12"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_MAS_M24 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_MAS_M24"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_MAS_M24"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_HIST_VCDO_MAS_M36 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_MAS_M36"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_HIST_VCDO_MAS_M36"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_INFOCOM_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_INFOCOM_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_INFOCOM_DIAS_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_DIAS_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_DIAS_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_INFOCOM_NO_DEVENGA_INT_INV = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_NO_DEVENGA_INT_INV"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_NO_DEVENGA_INT_INV"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_INFOCOM_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_POR_VENC"].ToString().Replace(",", ".")/*14.0*/  ,
                                        DEUD_INFOCOM_TOT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_TOT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_TOT"].ToString().Replace(",", ".")/*14.0*/  ,
                                        DEUD_INFOCOM_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_INFOCOM_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_TOT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_TOT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_TOT"].ToString().Replace(",", ".")/*20633.78*/  ,
                                        DEUD_TOT_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_TOT_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_TOT_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_TOT_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_TOT_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_TOT_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_TOT_NO_DEVENGA_INT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_TOT_NO_DEVENGA_INT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_TOT_NO_DEVENGA_INT"].ToString().Replace(",", ".")/*0.0*/  ,
                                        DEUD_TOT_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_TOT_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_TOT_POR_VENC"].ToString().Replace(",", ".")/*20633.78*/  ,
                                        DEUD_TOT_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUD_TOT_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["DEUD_TOT_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        EDAD = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["EDAD"].ToString()) ? null : dsSocios.Tables[0].Rows[0]["EDAD"].ToString()/*32.0*/  ,
                                        EDUC_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["EDUC_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["EDUC_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        EDUC_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["EDUC_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["EDUC_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        EDUC_SDO_DEUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["EDUC_SDO_DEUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["EDUC_SDO_DEUD"].ToString().Replace(",", ".")/*24651.48*/  ,
                                        ENDTO_PROM_M36 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ENDTO_PROM_M36"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ENDTO_PROM_M36"].ToString().Replace(",", ".")/*7825.44*/  ,
                                        ENDTO_PROM_M6 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ENDTO_PROM_M6"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ENDTO_PROM_M6"].ToString().Replace(",", ".")/*21982.48*/  ,
                                        ESTR_VCTO_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ESTR_VCTO_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ESTR_VCTO_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        ESTR_VCTO_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ESTR_VCTO_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ESTR_VCTO_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        ESTR_VCTO_NO_DEVENGA_INT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ESTR_VCTO_NO_DEVENGA_INT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ESTR_VCTO_NO_DEVENGA_INT"].ToString().Replace(",", ".")/*0.0*/  ,
                                        ESTR_VCTO_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ESTR_VCTO_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ESTR_VCTO_POR_VENC"].ToString().Replace(",", ".")/*2351.01*/  ,
                                        ESTR_VCTO_SDO_DEUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ESTR_VCTO_SDO_DEUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ESTR_VCTO_SDO_DEUD"].ToString().Replace(",", ".")/*2351.01*/  ,
                                        ESTR_VCTO_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["ESTR_VCTO_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["ESTR_VCTO_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        FECHA_INICIO_HIST_CRED = FECHA_INICIO_HIST_CRED,
                                        GASTOS_TOT = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["GASTOS_TOT"].ToString()) ? null : dsSocios.Tables[0].Rows[0]["GASTOS_TOT"].ToString().Replace(",", ".")/*540.0*/  ,
                                        GENERO = dsSocios.Tables[0].Rows[0]["GENERO"].ToString(),
                                        ING_TOT = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["ING_TOT"].ToString()) ? null : dsSocios.Tables[0].Rows[0]["ING_TOT"].ToString().Replace(",", ".")/*1500.0*/  ,
                                        M12F_CUOTA_EST_MENS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12F_CUOTA_EST_MENS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12F_CUOTA_EST_MENS"].ToString().Replace(",", ".")/*599.3*/  ,
                                        M12_ACRS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12_ACRS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12_ACRS"].ToString().Replace(",", ".")/*3*/  ,
                                        M12_CUOTA_EST_MENS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12_CUOTA_EST_MENS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12_CUOTA_EST_MENS"].ToString().Replace(",", ".")/*372.07*/  ,
                                        M12_ENDTO_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12_ENDTO_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12_ENDTO_COM"].ToString().Replace(",", ".")/*11.0*/  ,
                                        M12_ENDTO_FIN = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12_ENDTO_FIN"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12_ENDTO_FIN"].ToString().Replace(",", ".")/*1801.87*/  ,
                                        M12_SDO_VCDO_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12_SDO_VCDO_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12_SDO_VCDO_COM"].ToString().Replace(",", ".")/*0.0*/  ,
                                        M12_SDO_VCDO_FIN = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M12_SDO_VCDO_FIN"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M12_SDO_VCDO_FIN"].ToString().Replace(",", ".")/*0.0*/  ,
                                        M1_M3_OPS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M1_M3_OPS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M1_M3_OPS_POR_VENC"].ToString().Replace(",", ".")/*4*/,
                                        M1_M3_SDOS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M1_M3_SDOS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M1_M3_SDOS_POR_VENC"].ToString().Replace(",", ".")/*1180.15*/  ,
                                        M3_M6_OPS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M3_M6_OPS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M3_M6_OPS_POR_VENC"].ToString().Replace(",", ".")/*3*/  ,
                                        M3_M6_SDOS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M3_M6_SDOS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M3_M6_SDOS_POR_VENC"].ToString().Replace(",", ".")/*1496.4*/  ,
                                        M6F_CUOTA_EST_MENS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6F_CUOTA_EST_MENS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6F_CUOTA_EST_MENS"].ToString().Replace(",", ".")/*599.3*/  ,
                                        M6_ACRS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_ACRS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_ACRS"].ToString().Replace(",", ".")/*3*/  ,
                                        M6_CUOTA_EST_MENS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_CUOTA_EST_MENS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_CUOTA_EST_MENS"].ToString().Replace(",", ".")/*752.55*/  ,
                                        M6_ENDTO_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_ENDTO_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_ENDTO_COM"].ToString().Replace(",", ".")/*11.0*/  ,
                                        M6_ENDTO_FIN = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_ENDTO_FIN"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_ENDTO_FIN"].ToString().Replace(",", ".")/*20627.88*/  ,
                                        M6_M12_OPS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_M12_OPS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_M12_OPS_POR_VENC"].ToString().Replace(",", ".")/*1*/  ,
                                        M6_M12_SDOS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_M12_SDOS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_M12_SDOS_POR_VENC"].ToString().Replace(",", ".")/*1649.27*/  ,
                                        M6_SDO_VCDO_COM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_SDO_VCDO_COM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_SDO_VCDO_COM"].ToString().Replace(",", ".")/*0.0*/  ,
                                        M6_SDO_VCDO_FIN = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["M6_SDO_VCDO_FIN"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["M6_SDO_VCDO_FIN"].ToString().Replace(",", ".")/*0.0*/  ,
                                        MAS_M12_OPS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["MAS_M12_OPS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["MAS_M12_OPS_POR_VENC"].ToString().Replace(",", ".")/*1*/  ,
                                        MAS_M12_SDOS_POR_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["MAS_M12_SDOS_POR_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["MAS_M12_SDOS_POR_VENC"].ToString().Replace(",", ".")/*14776.32*/  ,
                                        NAC_CIUDAD = dsSocios.Tables[0].Rows[0]["NAC_CIUDAD"].ToString(),
                                        NAC_PQA = dsSocios.Tables[0].Rows[0]["NAC_PQA"].ToString(),
                                        NAC_PROV = dsSocios.Tables[0].Rows[0]["NAC_PROV"].ToString(),
                                        OPS_EXCLUIDAS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["OPS_EXCLUIDAS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["OPS_EXCLUIDAS"].ToString().Replace(",", ".")/*0*/  ,
                                        RES_CIUDAD = dsSocios.Tables[0].Rows[0]["RES_CIUDAD"].ToString(),
                                        RES_PQA = dsSocios.Tables[0].Rows[0]["RES_PQA"].ToString(),
                                        RES_PROV = dsSocios.Tables[0].Rows[0]["RES_PROV"].ToString(),
                                        RIESGO_AGENCIA_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_AGENCIA_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_AGENCIA_INT"].ToString().Replace(",", ".")/*0.06927443249042477*/  ,
                                        RIESGO_AGENCIA_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_AGENCIA_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_AGENCIA_REP"].ToString().Replace(",", ".")/*0.04503576182209898*/  ,
                                        RIESGO_CIUDAD_NACI_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_NACI_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_NACI_INT"].ToString().Replace(",", ".")/*0.04078700807275988*/  ,
                                        RIESGO_CIUDAD_NACI_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_NACI_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_NACI_REP"].ToString().Replace(",", ".")/*0.010854764126016577*/  ,
                                        RIESGO_CIUDAD_RESI_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_RESI_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_RESI_INT"].ToString().Replace(",", ".")/*0.049232943792505056*/  ,
                                        RIESGO_CIUDAD_RESI_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_RESI_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_CIUDAD_RESI_REP"].ToString().Replace(",", ".")/*0.035486916009190295*/  ,
                                        RIESGO_COSECHA_12_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_12_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_12_INT"].ToString().Replace(",", ".")/*0.05221009806109579*/  ,
                                        RIESGO_COSECHA_12_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_12_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_12_REP"].ToString().Replace(",", ".")/*0.052210098061095826*/  ,
                                        RIESGO_COSECHA_6_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_6_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_6_INT"].ToString().Replace(",", ".")/*0.05246047572277966*/  ,
                                        RIESGO_COSECHA_6_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_6_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_COSECHA_6_REP"].ToString().Replace(",", ".")/*0.03942958844838179*/  ,
                                        RIESGO_EDAD_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_EDAD_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_EDAD_INT"].ToString().Replace(",", ".")/*0.04951782945165542*/  ,
                                        RIESGO_EDAD_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_EDAD_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_EDAD_REP"].ToString().Replace(",", ".")/*0.03296198675050376*/  ,
                                        RIESGO_INSTRUCCION_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_INSTRUCCION_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_INSTRUCCION_INT"].ToString().Replace(",", ".")/*0.06401839694063477*/  ,
                                        RIESGO_INSTRUCCION_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_INSTRUCCION_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_INSTRUCCION_REP"].ToString().Replace(",", ".")/*0.04343068837625347*/  ,
                                        RIESGO_OCUPACION_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_OCUPACION_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_OCUPACION_INT"].ToString().Replace(",", ".")/*0.04918339797709701*/  ,
                                        RIESGO_OCUPACION_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_OCUPACION_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_OCUPACION_REP"].ToString().Replace(",", ".")/*0.02649769717090406*/  ,
                                        RIESGO_PROFESION_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_PROFESION_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_PROFESION_INT"].ToString().Replace(",", ".")/*0.05475357353386394*/  ,
                                        RIESGO_PROFESION_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_PROFESION_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_PROFESION_REP"].ToString().Replace(",", ".")/*0.03612442677359972*/  ,
                                        RIESGO_VIVIENDA_REP = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_VIVIENDA_REP"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_VIVIENDA_REP"].ToString().Replace(",", ".")/*0.0356290782466323*/  ,
                                        RIESGO_VIVIENDO_INT = String.IsNullOrEmpty(dsRiesgos.Tables[0].Rows[0]["RIESGO_VIVIENDO_INT"].ToString()) ? null : dsRiesgos.Tables[0].Rows[0]["RIESGO_VIVIENDO_INT"].ToString().Replace(",", ".")/*0.05796797333420923*/  ,
                                        RPTDO_RFR_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_RFR_CUOTA_MENSUAL = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_CUOTA_MENSUAL"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_CUOTA_MENSUAL"].ToString().Replace(",", ".")/*170.37*/  ,
                                        RPTDO_RFR_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_RFR_NO_DEVENGA_INT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_NO_DEVENGA_INT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_NO_DEVENGA_INT"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_RFR_SDO_DEUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_SDO_DEUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_SDO_DEUD"].ToString().Replace(",", ".")/*5237.75*/  ,
                                        RPTDO_RFR_SDO_SIN_VCTO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_SDO_SIN_VCTO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_SDO_SIN_VCTO"].ToString().Replace(",", ".")/*5237.75*/  ,
                                        RPTDO_RFR_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_RFR_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_RFR_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        SDOS_POR_VENC_SIS_FIN_M0_M1 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M0_M1"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M0_M1"].ToString().Replace(",", ".")/*948.66*/  ,
                                        SDOS_POR_VENC_SIS_FIN_M1_M3 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M1_M3"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M1_M3"].ToString().Replace(",", ".")/*680.95*/  ,
                                        SDOS_POR_VENC_SIS_FIN_M3_M6 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M3_M6"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M3_M6"].ToString().Replace(",", ".")/*721.4*/  ,
                                        SDOS_POR_VENC_SIS_FIN_M6_M12 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M6_M12"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_M6_M12"].ToString().Replace(",", ".")/*0.0*/  ,
                                        SDOS_POR_VENC_SIS_FIN_MAS_M12 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_MAS_M12"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_MAS_M12"].ToString().Replace(",", ".")/*0.0*/  ,
                                        SDOS_POR_VENC_SIS_FIN_TOT = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_TOT"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SDOS_POR_VENC_SIS_FIN_TOT"].ToString().Replace(",", ".")/*2351.01*/  ,
                                        SDO_DISP = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["SDO_DISP"].ToString()) ? null : dsSocios.Tables[0].Rows[0]["SDO_DISP"].ToString().Replace(",", ".")/*10.86*/  ,
                                        RPTDO_SICOM_CARTERA_CSTGDA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_CARTERA_CSTGDA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_CARTERA_CSTGDA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SICOM_CUOTA_M = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_CUOTA_M"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_CUOTA_M"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SICOM_CUPO_MONTO_ORIG = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_CUPO_MONTO_ORIG"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_CUPO_MONTO_ORIG"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SICOM_DEM_JUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_DEM_JUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_DEM_JUD"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SICOM_NDI = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_NDI"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_NDI"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SICOM_SDO_DEUD = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_SDO_DEUD"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_SDO_DEUD"].ToString().Replace(",", ".")/*14.0*/  ,
                                        RPTDO_SICOM_TOT_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_TOT_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_TOT_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        RPTDO_SICOM_TOT_VENC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_TOT_VENC"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["RPTDO_SICOM_TOT_VENC"].ToString().Replace(",", ".")/*14.0*/  ,
                                        SRI_CLASE_C = dsEq360.Tables[0].Rows[0]["SRI_CLASE_C"].ToString(),
                                        SRI_ESTABLECIMIENTOS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_ESTABLECIMIENTOS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["SRI_ESTABLECIMIENTOS"].ToString().Replace(",", ".")/*1.0*/  ,
                                        SRI_ESTADO_C = dsEq360.Tables[0].Rows[0]["SRI_ESTADO_C"].ToString(),
                                        SRI_FECHA_INICIO_ACTS = SRI_FECHA_INICIO_ACTS,
                                        SRI_FECHA_SUSP_DEF = SRI_FECHA_SUSP_DEF,
                                        SRI_OBLG = dsEq360.Tables[0].Rows[0]["SRI_OBLG"].ToString(),
                                        TC_ACTIVAS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["TC_ACTIVAS"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["TC_ACTIVAS"].ToString().Replace(",", ".")/*1.0*/  ,
                                        TIPO_DOC = dsEq360.Tables[0].Rows[0]["TIPO_DOC"].ToString(),
                                        TIPO_VDA = dsSocios.Tables[0].Rows[0]["TIPO_VDA"].ToString(),
                                        TOT_CARTERA = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["TOT_CARTERA"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["TOT_CARTERA"].ToString().Replace(",", ".")/*0.0*/  ,
                                        TOT_DEM = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["TOT_DEM"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["TOT_DEM"].ToString().Replace(",", ".")/*0.0*/  ,
                                        TOT_VCDO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["TOT_VCDO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["TOT_VCDO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        VCDO_MONTO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["VCDO_MONTO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["VCDO_MONTO"].ToString().Replace(",", ".")/*0.0*/  ,
                                        VCDO_NRO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["VCDO_NRO"].ToString()) ? null : dsEq360.Tables[0].Rows[0]["VCDO_NRO"].ToString().Replace(",", ".")/*0*/
                                    };

                                    RequestResponseApiModeloTC requestDetails = new RequestResponseApiModeloTC
                                    {
                                        details = new List<RequestModeloTC>()
                                                        {
                                            request
                                        }
                                    };

                                    try
                                    {
                                        json = JsonConvert.SerializeObject(requestDetails);
                                    }
                                    catch (Exception ex)
                                    {
                                        sError = "Exception Parse Object to Json: " + ex.ToString();
                                        return json;
                                    }
                                    return json;
                                }
                                else
                                {
                                    sError = "No se encontro información Equifax 360 del Socio";
                                    return json;
                                }
                            }
                            else
                            {
                                sError = "No se encontro información de Riesgos del Socio";
                                return json;
                            }
                        }
                        else
                        {
                            sError = "No se encontro información del Socio";
                            return json;
                        }
                    }
                    else
                    {
                        sError = "INFO RIESGOS: " + sError;
                        return json;
                    }
                }
                else
                {
                    sError = "INFO EQUIFAX360: " + sError;
                    return json;
                }
            }
            else
            {
                sError = "DATOS SOCIOS: " + sError;
                return json;
            }
        }
        catch (Exception ex)
        {
            sError = ex.ToString();
            return json;
        }

    }

    //--Metodo que consulta al API Modelo TC
    public clsModeloTC<RequestModeloTC> GetInfoRequestApiModelo(string cedula)
    {
        clsModeloTC<RequestModeloTC> respuesta = new clsModeloTC<RequestModeloTC> { error = "", entity = null };
        string sError;
        decimal decimalOut = 0;
        int intOut;
        var datosConexionBD = DatosConexionBD;
        clsProcedimientosSolicitudTC procSolTC;

        try
        {
            //--Se obtiene los datos del Socio
            procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsSocios = procSolTC.InfoSocioModeloTC(cedula, out sError);

            if (sError.Length == 0)
            {
                //--Se obtiene los datos de Equifax 360.
                procSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsEq360 = procSolTC.InfoEquifax360ModeloTC(cedula, out sError);

                if (sError.Length == 0)
                {
                    RequestModeloTCV13 requestModeloTC = new RequestModeloTCV13();

                    if (dsSocios.Tables[0].Rows.Count > 0)
                    {
                        if (dsEq360.Tables[0].Rows.Count > 0)
                        {
                            requestModeloTC.CODIGO_SOCIO = dsSocios.Tables[0].Rows[0]["COD_SOCIO"].ToString();
                            requestModeloTC.CODIGO_EQUIFAX = dsEq360.Tables[0].Rows[0]["CODIGO_EQUIFAX"].ToString();
                            requestModeloTC.ACTUAL_ACRS = int.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_ACRS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.ACTUAL_CUOTA_EST_MENS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_CUOTA_EST_MENS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.ACTUAL_ENDTO_COM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_ENDTO_COM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.ACTUAL_ENDTO_FIN = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_ENDTO_FIN"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.ACTUAL_OPS_POR_VENC = int.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_OPS_POR_VENC"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.ACTUAL_SDOS_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_SDOS_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.ACTUAL_SDO_VCDO_COM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_SDO_VCDO_COM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.ACTUAL_SDO_VCDO_FIN = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ACTUAL_SDO_VCDO_FIN"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.AGENCIA = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["AGENCIA"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["AGENCIA"].ToString();
                            requestModeloTC.AGE_CIUDAD = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["AGE_CIUDAD"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["AGE_CIUDAD"].ToString();
                            requestModeloTC.AGE_LATITUD = Decimal.TryParse(dsSocios.Tables[0].Rows[0]["AGE_LATITUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.AGE_LONGITUD = Decimal.TryParse(dsSocios.Tables[0].Rows[0]["AGE_LONGITUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.AGE_PROV = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["AGE_PROV"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["AGE_PROV"].ToString();
                            requestModeloTC.CANT_OPS_MORA = int.TryParse(dsEq360.Tables[0].Rows[0]["CANT_OPS_MORA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.CANT_OPS_SIN_MORA = int.TryParse(dsEq360.Tables[0].Rows[0]["CANT_OPS_SIN_MORA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.CARTERA_CSTGDA_MONTO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["CARTERA_CSTGDA_MONTO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.CARTERA_CSTGDA_NRO = int.TryParse(dsEq360.Tables[0].Rows[0]["CARTERA_CSTGDA_NRO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.CREDITOS_COM = int.TryParse(dsEq360.Tables[0].Rows[0]["CREDITOS_COM"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.CREDITOS_IECE = int.TryParse(dsEq360.Tables[0].Rows[0]["CREDITOS_IECE"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.CUOTA_EST_M = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["CUOTA_EST_M"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.CUPO_MAX_TC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["CUPO_MAX_TC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEM_JUD_MONTO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEM_JUD_MONTO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEM_JUD_NRO = int.TryParse(dsEq360.Tables[0].Rows[0]["DEM_JUD_NRO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.DEUD_TOTAL = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUD_TOTAL"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_CARTERA_CSTGDA = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_CARTERA_CSTGDA"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_DEM_JUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_DEM_JUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_DIAS_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_DIAS_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV"].ToString();
                            requestModeloTC.DEUDA_RPTDO_RFR_NO_DEVENGA_INT = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_NO_DEVENGA_INT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_SDO_TOT_INV = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_SDO_TOT_INV"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_TOT = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_TOT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DEUDA_RPTDO_RFR_VCDO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["DEUDA_RPTDO_RFR_VCDO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.DIAS_ATRASO = int.TryParse(dsEq360.Tables[0].Rows[0]["DIAS_ATRASO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.EDAD = int.TryParse(dsSocios.Tables[0].Rows[0]["EDAD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.ENDTO_PROM_M36 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ENDTO_PROM_M36"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.ENDTO_PROM_M6 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["ENDTO_PROM_M6"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.FECHA_INHB = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["FECHA_INHB"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["FECHA_INHB"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                            requestModeloTC.FECHA_INICIO_HIST_CRED = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["FECHA_INICIO_HIST_CRED"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["FECHA_INICIO_HIST_CRED"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                            requestModeloTC.GASTOS_TOT = Decimal.TryParse(dsSocios.Tables[0].Rows[0]["GASTOS_TOT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.GENERO = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["GENERO"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["GENERO"].ToString();
                            requestModeloTC.ING_TOT = Decimal.TryParse(dsSocios.Tables[0].Rows[0]["ING_TOT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.MAX_MONTO_OTGDO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["MAX_MONTO_OTGDO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M12F_CUOTA_EST_MENS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M12F_CUOTA_EST_MENS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M12_ACRS = int.TryParse(dsEq360.Tables[0].Rows[0]["M12_ACRS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.M12_CUOTA_EST_MENS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M12_CUOTA_EST_MENS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M12_ENDTO_COM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M12_ENDTO_COM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M12_ENDTO_FIN = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M12_ENDTO_FIN"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M12_SDO_VCDO_COM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M12_SDO_VCDO_COM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M12_SDO_VCDO_FIN = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M12_SDO_VCDO_FIN"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M1_M3_OPS_POR_VENC = int.TryParse(dsEq360.Tables[0].Rows[0]["M1_M3_OPS_POR_VENC"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.M1_M3_SDOS_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M1_M3_SDOS_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M3_M6_OPS_POR_VENC = int.TryParse(dsEq360.Tables[0].Rows[0]["M3_M6_OPS_POR_VENC"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.M3_M6_SDOS_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M3_M6_SDOS_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6F_CUOTA_EST_MENS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6F_CUOTA_EST_MENS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6_ACRS = int.TryParse(dsEq360.Tables[0].Rows[0]["M6_ACRS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.M6_CUOTA_EST_MENS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6_CUOTA_EST_MENS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6_ENDTO_COM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6_ENDTO_COM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6_ENDTO_FIN = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6_ENDTO_FIN"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6_M12_OPS_POR_VENC = int.TryParse(dsEq360.Tables[0].Rows[0]["M6_M12_OPS_POR_VENC"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.M6_M12_SDOS_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6_M12_SDOS_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6_SDO_VCDO_COM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6_SDO_VCDO_COM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.M6_SDO_VCDO_FIN = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["M6_SDO_VCDO_FIN"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.MAS_M12_OPS_POR_VENC = int.TryParse(dsEq360.Tables[0].Rows[0]["MAS_M12_OPS_POR_VENC"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.MAS_M12_SDOS_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["MAS_M12_SDOS_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.MAYOR_PLAZO_VCDO_M36 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["MAYOR_PLAZO_VCDO_M36"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["MAYOR_PLAZO_VCDO_M36"].ToString();
                            requestModeloTC.MAYOR_PLAZO_VCDO_M6 = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["MAYOR_PLAZO_VCDO_M6"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["MAYOR_PLAZO_VCDO_M6"].ToString();
                            requestModeloTC.MAYOR_VAL_VCDO_M36 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["MAYOR_VAL_VCDO_M36"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.MAYOR_VAL_VCDO_M6 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["MAYOR_VAL_VCDO_M6"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.NAC_CIUDAD = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["NAC_CIUDAD"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["NAC_CIUDAD"].ToString();
                            requestModeloTC.NAC_PQA = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["NAC_PQA"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["NAC_PQA"].ToString();
                            requestModeloTC.NAC_PROV = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["NAC_PROV"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["NAC_PROV"].ToString();
                            requestModeloTC.N_DET_VCDO_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M0_M1 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M0_M1"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M1_M2 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M1_M2"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M24_M36 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M24_M36"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M2_M3 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M2_M3"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M3_M6 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M3_M6"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M6_M9 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M6_M9"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_M9_M12 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_M9_M12"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_MAS_M36 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_MAS_M36"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DET_VCDO_NO_DEVENGA_INTS_INV = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DET_VCDO_NO_DEVENGA_INTS_INV"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUDA_RPTDO_SBS_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUDA_RPTDO_SBS_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUDA_RPTDO_SBS_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUDA_RPTDO_SBS_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUDA_RPTDO_SBS_NDI = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUDA_RPTDO_SBS_NDI"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUDA_RPTDO_SBS_TOT_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUDA_RPTDO_SBS_TOT_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_CART_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_CART_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_NO_DEVENGA_INT = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_NO_DEVENGA_INT"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_RFR_CART_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_RFR_CART_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_RFR_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_RFR_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_RFR_DIAS_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_RFR_DIAS_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_RFR_NDI = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_RFR_NDI"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_RFR_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_RFR_VCDO"].ToString(), out intOut) ? intOut : 0;
                            //requestModeloTC.N_DEUD_HIST_RFR_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_RFR_VCDO"].ToString(), out intOut) ? Nullable<intOut> : Nullable<int>;
                            requestModeloTC.N_DEUD_HIST_SICOM_CART_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_SICOM_CART_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_SICOM_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_SICOM_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_SICOM_DIAS_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_SICOM_DIAS_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_SICOM_NDI = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_SICOM_NDI"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_SICOM_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_SICOM_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M0_M1 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M0_M1"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M12_M24 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M12_M24"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M1_M2 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M1_M2"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M2_M3 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M2_M3"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M3_M6 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M3_M6"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M6_M9 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M6_M9"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_M9_M12 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_M9_M12"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_MAS_M24 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_MAS_M24"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_HIST_VCDO_MAS_M36 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_HIST_VCDO_MAS_M36"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_INFOCOM_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_INFOCOM_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_INFOCOM_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_INFOCOM_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_INFOCOM_DIAS_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_INFOCOM_DIAS_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_INFOCOM_NO_DEVENGA_INT_INV = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_INFOCOM_NO_DEVENGA_INT_INV"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_INFOCOM_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_INFOCOM_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_TOT_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_TOT_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_TOT_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_TOT_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_TOT_NO_DEVENGA_INT = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_TOT_NO_DEVENGA_INT"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_DEUD_TOT_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_DEUD_TOT_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_EDUC_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_EDUC_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_EDUC_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_EDUC_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M1 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M1"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M10 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M10"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M11 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M11"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M12 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M12"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M2 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M2"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M3 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M3"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M4 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M4"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M5 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M5"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M6 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M6"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M7 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M7"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M8 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M8"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ENT_CONS_M9 = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ENT_CONS_M9"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ESTR_VCTO_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ESTR_VCTO_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ESTR_VCTO_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ESTR_VCTO_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ESTR_VCTO_NO_DEVENGA_INT = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ESTR_VCTO_NO_DEVENGA_INT"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_ESTR_VCTO_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_ESTR_VCTO_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_RPTDO_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_RPTDO_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_RPTDO_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_RPTDO_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_RPTDO_NO_DEVENGA_INT = int.TryParse(dsEq360.Tables[0].Rows[0]["N_RPTDO_NO_DEVENGA_INT"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_RPTDO_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_RPTDO_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_SICOM_RPTDO_CARTERA_CSTGDA = int.TryParse(dsEq360.Tables[0].Rows[0]["N_SICOM_RPTDO_CARTERA_CSTGDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_SICOM_RPTDO_DEM_JUD = int.TryParse(dsEq360.Tables[0].Rows[0]["N_SICOM_RPTDO_DEM_JUD"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_SICOM_RPTDO_NDI = int.TryParse(dsEq360.Tables[0].Rows[0]["N_SICOM_RPTDO_NDI"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.N_SICOM_RPTDO_TOT_VCDO = int.TryParse(dsEq360.Tables[0].Rows[0]["N_SICOM_RPTDO_TOT_VCDO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.NIVEL_RIESGO = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["NIVEL_RIESGO"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["NIVEL_RIESGO"].ToString();
                            requestModeloTC.OPS_EXCLUIDAS = int.TryParse(dsEq360.Tables[0].Rows[0]["OPS_EXCLUIDAS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.OPS_MORA = int.TryParse(dsEq360.Tables[0].Rows[0]["OPS_MORA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.OPS_PROTESTO = int.TryParse(dsEq360.Tables[0].Rows[0]["OPS_PROTESTO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.PRES_CONSULTAS = int.TryParse(dsEq360.Tables[0].Rows[0]["PRES_CONSULTAS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.PRES_DEUD_CSTGDA_DEMANDA = int.TryParse(dsEq360.Tables[0].Rows[0]["PRES_DEUD_CSTGDA_DEMANDA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.PRES_CREDITOS_HIPS = int.TryParse(dsEq360.Tables[0].Rows[0]["PRES_CREDITOS_HIPS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.PRES_MORA = int.TryParse(dsEq360.Tables[0].Rows[0]["PRES_MORA"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.RATIO_DEUD_REC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["RATIO_DEUD_REC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.RATIO_DEUD_VCDA = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["RATIO_DEUD_VCDA"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.RES_CIUDAD = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["RES_CIUDAD"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["RES_CIUDAD"].ToString();
                            requestModeloTC.RES_PQA = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["RES_PQA"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["RES_PQA"].ToString();
                            requestModeloTC.RES_PROV = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["RES_PROV"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["RES_PROV"].ToString();
                            requestModeloTC.SDO_DISP = Decimal.TryParse(dsSocios.Tables[0].Rows[0]["SDO_DISP"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.SDO_TOT_MORA = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["SDO_TOT_MORA"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.SRI_CLASE_C = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_CLASE_C"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["SRI_CLASE_C"].ToString();
                            requestModeloTC.SRI_ESTADO_C = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_ESTADO_C"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["SRI_ESTADO_C"].ToString();
                            requestModeloTC.SRI_FECHA_INICIO_ACTS = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_FECHA_INICIO_ACTS"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["SRI_FECHA_INICIO_ACTS"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                            requestModeloTC.SRI_FECHA_SUSP_DEF = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_FECHA_SUSP_DEF"].ToString()) ? "" : Convert.ToDateTime(dsEq360.Tables[0].Rows[0]["SRI_FECHA_SUSP_DEF"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                            requestModeloTC.SRI_OBLG = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["SRI_OBLG"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["SRI_OBLG"].ToString();
                            requestModeloTC.TIEMPO_DESDE_PRIMER_CREDITO = int.TryParse(dsEq360.Tables[0].Rows[0]["TIEMPO_DESDE_PRIMER_CREDITO"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.TIEMPO_INHB = int.TryParse(dsEq360.Tables[0].Rows[0]["TIEMPO_INHB"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.TIPO_DOC = String.IsNullOrEmpty(dsEq360.Tables[0].Rows[0]["TIPO_DOC"].ToString()) ? "" : dsEq360.Tables[0].Rows[0]["TIPO_DOC"].ToString();
                            requestModeloTC.TIPO_VDA = String.IsNullOrEmpty(dsSocios.Tables[0].Rows[0]["TIPO_VDA"].ToString()) ? "" : dsSocios.Tables[0].Rows[0]["TIPO_VDA"].ToString();
                            requestModeloTC.TOT_CARTERA = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["TOT_CARTERA"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.TOT_DEM = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["TOT_DEM"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.TOT_OPS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["TOT_OPS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.TOT_VCDO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["TOT_VCDO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DET_VCDO_TOT_VCDO_INV = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DET_VCDO_TOT_VCDO_INV"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUDA_RPTDO_SBS_CUOTA_M = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUDA_RPTDO_SBS_CUOTA_M"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUDA_RPTDO_SBS_CUPO_MONTO_ORIG = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUDA_RPTDO_SBS_CUPO_MONTO_ORIG"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUDA_RPTDO_SBS_TOT_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUDA_RPTDO_SBS_TOT_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUDA_RPTDO_SBS_SDO_DEUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUDA_RPTDO_SBS_SDO_DEUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_HIST_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_HIST_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_HIST_RFR_X_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_HIST_RFR_X_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_HIST_SALDO_DEUDA = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_HIST_SALDO_DEUDA"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_HIST_SICOM_X_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_HIST_SICOM_X_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_INFOCOM_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_INFOCOM_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_INFOCOM_TOT = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_INFOCOM_TOT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_TOT = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_TOT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_DEUD_TOT_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_DEUD_TOT_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_EDUC_SDO_DEUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_EDUC_SDO_DEUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_ESTR_VCTO_POR_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_ESTR_VCTO_POR_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_ESTR_VCTO_SDO_DEUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_ESTR_VCTO_SDO_DEUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_RPTDO_SDO_DEUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_RPTDO_SDO_DEUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.N_TC_ACTIVAS = int.TryParse(dsEq360.Tables[0].Rows[0]["N_TC_ACTIVAS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.T_RPTDO_SDO_SIN_VCTO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_RPTDO_SDO_SIN_VCTO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SDOS_POR_VENC_SIS_FIN_M0_M1 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SDOS_POR_VENC_SIS_FIN_M0_M1"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SDOS_POR_VENC_SIS_FIN_M1_M3 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SDOS_POR_VENC_SIS_FIN_M1_M3"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SDOS_POR_VENC_SIS_FIN_M3_M6 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SDOS_POR_VENC_SIS_FIN_M3_M6"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SDOS_POR_VENC_SIS_FIN_M6_M12 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SDOS_POR_VENC_SIS_FIN_M6_M12"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SDOS_POR_VENC_SIS_FIN_MAS_M12 = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SDOS_POR_VENC_SIS_FIN_MAS_M12"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SDOS_POR_VENC_SIS_FIN_TOT = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SDOS_POR_VENC_SIS_FIN_TOT"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SICOM_RPTDO_CUOTA_M = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SICOM_RPTDO_CUOTA_M"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SICOM_RPTDO_CUPO_MONTO_ORIG = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SICOM_RPTDO_CUPO_MONTO_ORIG"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SICOM_RPTDO_SDO_DEUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SICOM_RPTDO_SDO_DEUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.T_SICOM_RPTDO_TOT_VENC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["T_SICOM_RPTDO_TOT_VENC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.TIEMPO_SIN_OPS = int.TryParse(dsEq360.Tables[0].Rows[0]["TIEMPO_SIN_OPS"].ToString(), out intOut) ? intOut : 0;
                            requestModeloTC.UTIL_TC = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["UTIL_TC"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.VALOR_DEUD_CSTGDA_DEMANDA_JUD = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["VALOR_DEUD_CSTGDA_DEMANDA_JUD"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.VALOR_DEUD_VCDAS = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["VALOR_DEUD_VCDAS"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.VCDO_MONTO = Decimal.TryParse(dsEq360.Tables[0].Rows[0]["VCDO_MONTO"].ToString(), out decimalOut) ? decimalOut : 0;
                            requestModeloTC.VCDO_NRO = int.TryParse(dsEq360.Tables[0].Rows[0]["VCDO_NRO"].ToString(), out intOut) ? intOut : 0;

                            respuesta.entity = null;

                            return respuesta;
                        }
                        else
                        {
                            respuesta.error = "No se encontro información Equifax 360 del Socio";
                            return respuesta;
                        }
                    }
                    else
                    {
                        respuesta.error = "No se encontro información del Socio";
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.error = "INFO EQUIFAX360: " + sError;
                    return respuesta;
                }
            }
            else
            {
                respuesta.error = "DATOS SOCIOS: " + sError;
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            respuesta.error = ex.ToString();
            return respuesta;
        }
    }

    /// <summary>
    /// Metodo para verificar si el socio tiene una Tarjeta de Crédito Vigente
    /// </summary>
    /// <param name="codigoSocio"></param>
    /// <returns></returns>
    public clsRespuestasJSON verificaTCActivaSocio(string codigoSocio)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON { CodigoError = "0", TipoError = "OK", DescripcionError = "" };

        var recursosCaptec = new RecursosCaptec();
        var recursosPS = new RecursosParametrosSistema();

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "No se pudo obtener las credenciales de CAPTEC.";
            return respt;
        }

        //--Se obtiene informacion del Socio
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
        if (socio == null)
        {
            respt.CodigoError = "1";
            respt.TipoError = "ERROR DATOS SOCIO";
            respt.DescripcionError = "Ha ocurrido un error al obtener la información del Socio.";
            return respt;
        }

        try
        {
            //---CONSULTA A CAPTEC PARA VERIFICAR SI EL SOCIO TIENE LA TARJETA ACTIVA
            var tcActivaCaptec = recursosCaptec.ConsultaTarjetasActivasServiceAvances(credenciales.URL, credenciales.Usuario, credenciales.Clave, socio.Id, codigoSocio);
            //var tarjetaActiva = recursosCaptec.ConsultaTarjetaActivaServicePagos(credenciales.URL, credenciales.Usuario, credenciales.Clave, cedula, codigoSocio);
            if (tcActivaCaptec == null || tcActivaCaptec.mensajeWS.Trim() == "INGRESE DATOS VALIDOS")
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
                respt.TipoError = "WS_CAPTEC";
                return respt;
            }

            if (tcActivaCaptec.estado != null)
            {
                if (tcActivaCaptec.estado.Trim() == "NORMAL")
                {
                    var psistema = recursosPS.getParametroSistema("MENSAJEVALIDATC", codCanal, codProducto);
                    if (psistema == null)
                    {
                        respt.CodigoError = "1";
                        respt.TipoError = "ERROR";
                        respt.DescripcionError = "Ha ocurrido un error al obtener el parametro de sistema, MENSAJEVALIDATC";
                        return respt;
                    }

                    respt.CodigoError = "0";
                    respt.TipoError = "Tarjetas Crédito";
                    respt.DescripcionError = psistema.sValorTexto;
                }
            }
            else
            {
                respt.CodigoError = "1";
                respt.TipoError = "MENSAJE_WS";
                respt.DescripcionError = tcActivaCaptec.mensajeWS;
            }
            //else
            //{
            //    psistema = dataTC.getParametroSistema("MENSAJEVALIDASOLICITUDTC", codCanal, codProducto, out sMensajeError, out sEtiqueta, out sCodeError);
            //    if (sEtiqueta.Length != 0 && sMensajeError.Length != 0)
            //    {
            //        respt.CodigoError = "1";
            //        respt.TipoError = sEtiqueta;
            //        respt.DescripcionError = sMensajeError;
            //        return respt;
            //    }
            //    respt.CodigoError = "0";
            //    respt.DescripcionError = psistema.sValorTexto;
            //    respt.TipoError = sEtiqueta;
            //}
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : VERIFICAR ESTADO DE LA TARJETA",
                Mensaje = "Error al validar si el Socio tiene una Tarjeta de Crédito Activa.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            respt.CodigoError = "3";
            respt.DescripcionError = "Error al validar si el Socio tiene una Tarjeta de Crédito Activa";
            respt.TipoError = "EXCEPTION :  VERIFICAR ESTADO DE LA TARJETA";
            return respt;
        }
    }

    #region Se obtiene los requisitos que se requiere validar en el Modelo de TC
    public clsRespuestaJSONRequisitos GetRequisitosModeloTC(long codigoSocio, int codigoProducto, int paso)
    {
        clsRespuestaJSONRequisitos respt = new clsRespuestaJSONRequisitos
        {
            requisitos = null,
            sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "OK", DescripcionError = "Requisitos OK" }
        };

        clsRespuestasJSON respReq;
        var datosConexionBD = DatosConexionBD;
        clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        var listadoRequisitosModeloTC = proceduresSolTC.ObtenerRequisitosModeloTC(codigoProducto, int.Parse(codEmpresa), paso, out respReq, out sErrorLog);
        if (respReq.CodigoError != "0" && sErrorLog.Length > 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "REQUISITOS SOLICITUD TARJETA DE CRÉDITO",
                Mensaje = sErrorLog,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sErrorLog
            });

            respt.sRespuesta.CodigoError = respReq.CodigoError;
            respt.sRespuesta.TipoError = respReq.TipoError;
            respt.sRespuesta.DescripcionError = respReq.DescripcionError;
        }
        else
        {
            respt.requisitos = listadoRequisitosModeloTC;
        }
        return respt;
    }
    #endregion

    public List<CuentasSocios> GetCuentasSocio(string codigoSocio)
    {
        try
        {
            clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
            List<CuentasSocios> cuentasSocio = new List<CuentasSocios>();
            cuentasSocio = dataTC.getCuentasSocio(codigoSocio, out sMensajeError, out sEtiqueta, out sCodeError);

            if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
            {
                return cuentasSocio;
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "CUENTAS DEL SOCIO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
            }
            return cuentasSocio;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : CUENTAS DEL SOCIO",
                Mensaje = "Error al obtener las cuentas del socio.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }

    public clsRespuestasJSON<InfoSolicitudTC> GetDataSolicitudTC(string codigoSocio)
    {
        clsRespuestasJSON<InfoSolicitudTC> respuesta = new clsRespuestasJSON<InfoSolicitudTC>
        {
            sPayload = null,
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "Sin errores"
            }
        };

        ParametroSistema psistema;
        var recursosPS = new RecursosParametrosSistema();
        char[] delimiterCharsFirst = { '|' };
        char[] delimiterCharsSecond = { ':' };

        try
        {
            //--Obtiene cuentas del socio
            if (this.GetCuentasSocio(codigoSocio) == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.CodigoError = "Ha ocurrido un error al consultar las cuentas del socio.";
                return respuesta;
            }

            //--Obtiene el tipo de pago
            psistema = recursosPS.getParametroSistema("OPCIONESTIPOPAGO", codCanal, codProducto);
            if (psistema == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.CodigoError = "Ha ocurrido un error al consultar el parametro OPCIONESTIPOPAGO";
                return respuesta;
            }

            string respTipoPago = psistema.sValorTexto.ToString().Trim();
            string[] words = respTipoPago.Split(delimiterCharsFirst);

            List<TipoPago> tpagos = new List<TipoPago>();
            foreach (string w in words)
            {
                if (w.Length != 0)
                {
                    TipoPago tp = new TipoPago();
                    string[] words1 = w.Split(delimiterCharsSecond);
                    tp.id = int.Parse(words1[0]);
                    tp.descripcion = words1[1].ToUpper();
                    tpagos.Add(tp);
                }
            }

            //--Obtiene las formas de pago
            psistema = recursosPS.getParametroSistema("OPCIONESFORMAPAGO", codCanal, codProducto);
            if (psistema == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.CodigoError = "Ha ocurrido un error al consultar el parametro OPCIONESFORMAPAGO";
                return respuesta;
            }

            string respFormaPago = psistema.sValorTexto.ToString().Trim();
            string[] wordsFP = respFormaPago.Split(delimiterCharsFirst);

            List<FormasPagoTC> fpagos = new List<FormasPagoTC>();
            foreach (string w in wordsFP)
            {
                if (w.Length != 0)
                {
                    FormasPagoTC fp = new FormasPagoTC();
                    string[] words1 = w.Split(delimiterCharsSecond);
                    fp.id = words1[0];
                    fp.descripcion = words1[1].ToUpper();
                    fpagos.Add(fp);
                }
            }

            //--Obtiene la fecha de Corte
            var psistemaDiaCorte = recursosPS.getParametroSistema("DIACORTE", codCanal, codProducto);
            if (psistemaDiaCorte == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.CodigoError = "Ha ocurrido un error al consultar el parametro DIACORTE";
                return respuesta;
            }

            //--Obtiene la fecha de Pago
            var psistemaDiaPago = recursosPS.getParametroSistema("DIAPAGO", codCanal, codProducto);
            if (psistemaDiaPago == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.CodigoError = "Ha ocurrido un error al consultar el parametro DIAPAGO";
                return respuesta;
            }

            //Si todo es Correcto
            InfoSolicitudTC infoSolicitud = new InfoSolicitudTC
            {
                Cuentas = this.GetCuentasSocio(codigoSocio),
                tipoPagos = tpagos,
                formasPagos = fpagos,
                FechaCorte = recursosTC.getFormatNumber(int.Parse(psistemaDiaCorte.sValorNumero)) + " DE CADA MES",
                FechaPago = recursosTC.getFormatNumber(int.Parse(psistemaDiaPago.sValorNumero)) + " DE CADA MES"
            };

            respuesta.sPayload = infoSolicitud;
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "OK";
            respuesta.sRespuesta.DescripcionError = "Sin errores";

            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : OBTENER INFO SOLICITUD TC",
                Mensaje = "Error al obtener informacion para el flujo de Solicitud de TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return respuesta;
        }
    }

    //---Guardar la respuesta en: COOPCREA.TC_RESULTADO_MODELO
    public Boolean GuardaResultadoModeloTC(long codigoSocio, string codigoEquifax, ResponseModeloTC response, int canal, long usuario, string terminal, long idConsulta, int scoreEquifax)
    {
        Boolean save = false;
        int veredicto = 0;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC proceduresSolTC;

            //--El veredicto se valida por la Calificacion: AAA, AA, A, ANALISTA, RECHAZADO
            if (response.details[0].rating_code == 0 || response.details[0].rating_code == 1)
                veredicto = 0;
            else
                veredicto = 1;

            //--Si el Score de Equifax es negativo, guardo el resultado como ANALISTA SIN INFORMACIÓN
            if (scoreEquifax < 0)
            {
                response.details[0].rating_code = 5;//--ANALISTA SIN INFORMACIÓN
            }

            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            if (proceduresSolTC.SaveResponseModelTC(codigoSocio, idConsulta, codigoEquifax, response.montos[0].monto, response.details[0].score, usuario, veredicto, canal, response.details[0].rating_code, terminal, out sPVError, out sError))
            {
                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    //---Si todo es OK
                    save = true;
                }
            }
            else
            {
                if (sPVError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "RECURSOS SOL TC: GUARDAR RESPUESTA MODELO TC",
                        Mensaje = sPVError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    save = false;
                }

                if (sError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "RECURSOS SOL TC: GUARDAR RESPUESTA MODELO TC",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    save = false;
                }
            }
            return save;
        }
        catch (Exception ex)
        {
            save = false;
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "EXCEPTION: GUARDAR RESPUESTA MODELO TC",
                Mensaje = "Error al guardar el resultado del Modelo de TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return save;
        }
    }

    //---Guardar la respuesta en: COOPCREA.TC_RESULTADO_MODELO (MASIVO)
    public Boolean GuardaResultadoListModeloTC(List<RequestModeloTC> requestList, List<DetailsResponseModeloTC> responseList, int canal)
    {
        Boolean save = false;
        int veredicto = 0;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC proceduresSolTC;

            //Obtiene la condicion que valida la calificacion del Buro
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCondicion = proceduresSolTC.ObtenerCondicionesRequisitoModeloTC(5, 105, out sError);

            for (int i = 0; i < requestList.Count; i++)
            {
                for (int j = 0; j < responseList.Count; j++)
                {
                    if (i == j)
                    {
                        if (sError.Length == 0)
                        {
                            if (dsCondicion.Tables[0].Rows.Count > 0)
                            {
                                int limitScore = int.Parse(dsCondicion.Tables[0].Rows[0]["CONDICIONAL"].ToString());
                                if (responseList[j].score >= limitScore)
                                    veredicto = 1;
                                else
                                    veredicto = 0;
                            }
                        }
                        else
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = "MASIVO",
                                Forma = "RECURSOS SOL TC: ERROR AL OBTENER EL PARAMETRO DEL SCORE",
                                Mensaje = sError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sError
                            });

                            save = false;
                        }

                        proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        if (proceduresSolTC.SaveResponseModelTC(long.Parse("0"), 0, "0", 0/*responseList[j].monto*/, responseList[j].score, codUsuario, veredicto, canal, responseList[j].rating_code, "TERMINAL-MASIVO", out sPVError, out sError))
                        {
                            if (sPVError.Length == 0 && sError.Length == 0)
                            {
                                //---Si todo es OK
                                save = true;
                            }
                        }
                        else
                        {
                            if (sPVError.Length > 0)
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "MASIVO",
                                    Forma = "RECURSOS SOL TC: GUARDAR RESPUESTA MODELO TC",
                                    Mensaje = sPVError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sPVError
                                });
                                save = false;
                            }

                            if (sError.Length > 0)
                            {
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = "MASIVO",
                                    Forma = "RECURSOS SOL TC: GUARDAR RESPUESTA MODELO TC",
                                    Mensaje = sError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = sError
                                });
                                save = false;
                            }
                        }
                    }
                }
            }

            return save;
        }
        catch (Exception ex)
        {
            save = false;
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "MASIVO",
                Forma = "EXCEPTION: GUARDAR RESPUESTA MODELO TC",
                Mensaje = "Error al guardar el resultado del Modelo de TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return save;
        }
    }

    //--Metodo para obtener los socios parametrizados para pruebas controladas del Modelo de TC
    public List<string> ObtenerSociosPruebasModelo()
    {
        List<string> socios = null;
        try
        {
            //---Obtengo Socios para pruebas Individuales del Modelo
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet dsSocios = proceduresSolTC.ObtieneListadoSociosTestModelo("I", out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS SOL TC: OBTENER SOCIOS DE PRUEBAS",
                    Mensaje = "Ha ocurrido un error al consultar socios para pruebas unitarias del Modelo",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                return null;
            }

            if (dsSocios.Tables[0].Rows.Count > 0)
            {
                socios = new List<string>();

                for (int i = 0; i < dsSocios.Tables[0].Rows.Count; i++)
                {
                    socios.Add(dsSocios.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS SOL TC: OBTENER SOCIOS DE PRUEBAS",
                    Mensaje = "No se encontro resultados de socios para pruebas unitarias del Modelo de TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = "EMPTY"
                });

                socios = null;
            }

            return socios;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: OBTENER SOCIOS PARAMETRIZADOS",
                Mensaje = "Error al obtener socios para pruebas controlados en Ambiente Productivo (MODELO TC)",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return socios;
        }
    }

    //---Guarda las tramas de entrada y salida en: COOPCREA.TC_TRAMAS_IN_OUT_MODELO
    public Boolean GuardarTramasModeloTC(long codigoSocio, List<TramasModeloTC> tramas, long codigoUsuario, int canal, long idConsulta)
    {
        Boolean save = false;

        try
        {
            var datosConexionBD = DatosConexionBD;

            clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (proceduresSolTC.SaveTramasInOutModelTC(codigoSocio, tramas, codigoUsuario, canal, idConsulta, out sError))
            {
                if (sError.Length == 0)
                {
                    //---Si todo es OK
                    save = true;
                }
            }
            else
            {
                if (sError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "RECURSOS SOL TC: GUARDAR TRAMAS IN_OUT MODELO TC",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                    save = false;
                }
            }
            return save;
        }
        catch (Exception ex)
        {
            save = false;
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "EXCEPTION: GUARDAR TRAMAS IN_OUT MODELO TC",
                Mensaje = "Error al guardar las tramas de entrada y salida del Modelo de TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return save;
        }
    }

    //--Se obtiene los valores minimo y maximo de cupo que se otorga en una TC
    public clsRespuestasJSON<MontosSolicitudTC> GetMontosSolicitudTC(int codigoProducto)
    {
        decimal valDecimalOut;
        decimal vCupoMinimo;
        decimal vCupoMaximo;
        var datosConexionBD = DatosConexionBD;

        clsRespuestasJSON<MontosSolicitudTC> respuesta = new clsRespuestasJSON<MontosSolicitudTC>
        {
            sPayload = null,
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "Sin errores"
            }
        };

        try
        {
            clsProcedimientosSolicitudTC proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsMontos = proceduresSolTC.ObtieneDatosProductoModelo(codigoProducto, out sError);

            if (sError.Length == 0)
            {
                if (dsMontos.Tables[0].Rows.Count > 0)
                {
                    vCupoMinimo = Decimal.TryParse(dsMontos.Tables[0].Rows[0]["MONTO_INICIAL"].ToString(), out valDecimalOut) ? valDecimalOut : 0;
                    vCupoMaximo = Decimal.TryParse(dsMontos.Tables[0].Rows[0]["MONTO_FINAL"].ToString(), out valDecimalOut) ? valDecimalOut : 0;

                    MontosSolicitudTC montos = new MontosSolicitudTC
                    {
                        MontoMinimo = vCupoMinimo,
                        MontoMaximo = vCupoMaximo
                    };

                    respuesta.sPayload = montos;
                }
                else
                {
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR";
                    respuesta.sRespuesta.DescripcionError = "No se pudo obtener los valores mínimo y máximo del cupo de la Tarjeta de Crédito";
                    return respuesta;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "OBTIENE PARAMETRIZACION DE CUPOS TC",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los valores mínimos y máximos para el cupo de la Tarjeta.";
                return respuesta;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: OBTENER MONTOS DE SOLICITUD TC",
                Mensaje = "Error al obtener los montos de la solicitud de TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "ERROR";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los valores mínimos y máximos para el cupo de la Tarjeta.";
            return respuesta;
        }
    }

    public Boolean ValidaCupoTCIndividual(VeredictoPoliticasSolicitudTC veredicto, MontosSolicitudTC montos, out decimal cupo, out string mensaje)
    {
        Boolean cumple;
        cupo = 0;
        try
        {
            if (veredicto.MontoAsignado < montos.MontoMinimo)
            {
                mensaje = "El cupo asignado por el modelo es de $" + veredicto.MontoAsignado.ToString("###,##0.00") + ". Mínimo debe tener un cupo de $" + montos.MontoMinimo.ToString("###,##0.00") + ".";
                cumple = false;
                cupo = veredicto.MontoAsignado;
            }
            //else if (veredicto.MontoAsignado > montos.MontoMaximo)
            //{
            //    mensaje = "El cupo asignado por el modelo es de $" + veredicto.MontoAsignado + ". Máximo debe tener un cupo de $" + montos.MontoMaximo;
            //    cumple = false;
            //}
            //--Si el monto que asigna el modelo es mayor al monto máximo parametrizado, se asigna el valor máximo.
            else if (veredicto.MontoAsignado > montos.MontoMaximo)
            {
                cumple = true;
                cupo = montos.MontoMaximo;
                mensaje = "El cupo asignado por el modelo es de $" + veredicto.MontoAsignado.ToString("###,##0.00") + ". Supera el valor máximo, por ende se le asigna un cupo de $" + cupo.ToString("###,##0.00") + ".";
            }
            else
            {
                cumple = true;
                cupo = veredicto.MontoAsignado;
                mensaje = "El cupo asignado, está dentro del rango de $" + montos.MontoMinimo.ToString("###,##0.00") + " a $" + montos.MontoMaximo.ToString("###,##0.00") + ". El modelo le asigno un cupo de $" + veredicto.MontoAsignado.ToString("###,##0.00") + ".";
            }

            return cumple;
        }
        catch (Exception ex)
        {
            cumple = false;
            mensaje = ex.ToString();
            return cumple;
        }
    }

    public RespConsentimiento SolicitarAceptacionSeguroDesgravamen(string codigoSocio)
    {

        RespConsentimiento respuesta = new RespConsentimiento();
        respuesta.contato = "";
        respuesta.registro = "";
        respuesta.tituloContrato = "";

        try
        {

            clsProcedimientosSolicitudTC proceduresSolTC = null;
            var datosConexionBD = DatosConexionBD;
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proceduresSolTC.ConsultaSeguroPendinte(codigoSocio, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        // obtener contrato
                        respuesta.contato = ds.Tables[0].Rows[0]["CONTRATO"].ToString();
                        respuesta.registro = ds.Tables[0].Rows[0]["REGISTRO"].ToString();
                        respuesta.tituloContrato = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();

                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "RECURSOS TC : CONSULTA SEGUROS PENDIENTES",
                            Mensaje = "No se encontro parametro del sistema para el SOCIO: " + codigoSocio,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = "SOCIO NO ENCONTRADO"
                        });

                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RECURSOS TC : CONSULTA SEGUROS PENDIENTES",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS TC : CONSULTA SEGUROS PENDIENTES",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
            }


        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: CONSULTA SOCIOS PENDIENTES DE ACEPTACION SEGURO DESGRAVAMEN TC",
                Mensaje = "Error al obtener datos de socios pendientes de aceptar seguro de desgravamen TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

        }

        return respuesta;
    }


    public clsRespuestasJSON RegistroSeguroTcPendiente(string codigoSocio, string codigoCanal, string ipRegistro, string imei, string sistemaOperativo, string dispositivo, string obsevaciones)
    {
        clsRespuestasJSON resp = new clsRespuestasJSON();

        resp.CodigoError = "0";
        resp.DescripcionError = "";
        resp.TipoError = "";

        try
        {

            clsProcedimientosSolicitudTC proceduresSolTC = null;
            var datosConexionBD = DatosConexionBD;
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool b = proceduresSolTC.ActulizaSeguroDesgravamen(codigoSocio, codigoCanal, ipRegistro, imei, sistemaOperativo, dispositivo, obsevaciones, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (b) // realiza proceso para notificar
                    {
                        RecursosNotificacionSeguroDesgravamen notificacionSeguroDesgravamen = new RecursosNotificacionSeguroDesgravamen();
                        notificacionSeguroDesgravamen.notificarConstanciaSeguroDesgravamen(codigoSocio, codigoCanal, dispositivo, out sEtiqueta, out sMensajeError);
                        log.Info("Proceso: " + sEtiqueta + " Mensaje " + sMensajeError);
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RECURSOS TC : ACTUALIZA SEGUROS PENDIENTES",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS TC : ACTUALIZA SEGUROS PENDIENTES",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
            }

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: REGISTRO SOCIOS PENDIENTES DE ACEPTACION SEGURO DESGRAVAMEN TC",
                Mensaje = "Error al actualizar datos de socios pendientes de aceptar seguro de desgravamen TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
        }

        return resp;
    }


    public RespConsentimiento ConsultaSeguroDesgravamen(string codigoSocio)
    {

        RespConsentimiento respuesta = new RespConsentimiento();
        respuesta.contato = "";
        respuesta.registro = "";
        respuesta.tituloContrato = "";

        try
        {

            clsProcedimientosSolicitudTC proceduresSolTC = null;
            var datosConexionBD = DatosConexionBD;
            proceduresSolTC = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proceduresSolTC.ConsultaSeguroDesgravamen(codigoSocio, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        // obtener contrato
                        respuesta.contato = ds.Tables[0].Rows[0]["CONTRATO"].ToString();
                        respuesta.registro = ds.Tables[0].Rows[0]["REGISTRO"].ToString();
                        respuesta.tituloContrato = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();

                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "RECURSOS TC : CONSULTA SEGURO DESGRAVAMEN",
                            Mensaje = "No se encontro parametro del sistema para el SOCIO: " + codigoSocio,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = "SOCIO NO ENCONTRADO"
                        });

                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RECURSOS TC : CONSULTA SEGURO DESGRAVAMEN",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS TC : CONSULTA SEGURO DESGRAVAMEN",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
            }


        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: CONSULTA SEGURO DESGRAVAMEN TC",
                Mensaje = "Error al obtener seguro de desgravamen TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

        }

        return respuesta;
    }

    public bool GuardaSocioNoCumpleRequisitos(long idConsulta, long codigoSocio, string observacion, int codigoCanal)
    {
        bool save = false;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (procSol.InsertSocioNoCumpleRequisitos(idConsulta, codigoSocio, observacion, codigoCanal, out sError))
            {
                if (sError.Length == 0)
                {
                    save = true;
                }
            }
            else
            {
                if (sError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "REQUISITOS MODELO: GUARDAR TC_NOCUMPLE_REQUISITOS",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    save = false;
                }
            }
            return save;
        }
        catch (Exception ex)
        {
            save = false;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : REQUISITOS MODELO",
                Mensaje = "Ha ocurrido un error al momento de procesar la información",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return save;
        }
    }

    public bool GuardaSolicitudModelo(int sucursalUsuario, long codigoSocio, int codigoCanal)
    {
        bool save = false;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC procSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (procSol.InsertSolicitudModelo(sucursalUsuario, codigoSocio, codigoCanal, out sError))
            {
                if (sError.Length == 0)
                {
                    save = true;
                }
            }
            else
            {
                if (sError.Length > 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "REQUISITOS MODELO: GUARDAR TC_SOLICITUD_MODELO",
                        Mensaje = sError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    save = false;
                }
            }
            return save;
        }
        catch (Exception ex)
        {
            save = false;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : PROCESAR INFORMACION",
                Mensaje = "Ha ocurrido un error al momento de procesar la información",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return save;
        }
    }
}