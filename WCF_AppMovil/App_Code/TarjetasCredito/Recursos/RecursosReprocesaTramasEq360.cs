using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;

/// <summary>
/// Descripción breve de RecursosReprocesaTramasEq360
/// </summary>
public class RecursosReprocesaTramasEq360 : RecursosBaseService
{
    public RecursosReprocesaTramasEq360() : base() { }

    string sEtiqueta, sCodeError;
    const string codEmpresa = "1";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsRespuestasJSON<RespuestaBuroCredito> ReprocesaConsultaEquifax(string codigoSocio, string cedulaSocio, int codigoCanal, string nombreDispositivo, string usuario, string codigoIdentificacion, int codigoAgencia, int codigoSucursal, string esSocio)
    {
        clsRespuestasJSON<RespuestaBuroCredito> respt = new clsRespuestasJSON<RespuestaBuroCredito>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        string mensajeError;
        string sUsuario, sPassword;
        int sIdCodigoConsulta;
        string xmlrequest;
        string xmlresponse;

        RespuestaBuroCredito respBC = null;
        DataSet dsReporteBuroCredito = null;

        // ***** Instancia al objeto que consulta a la BD
        clsProcedimientosSolicitudTC procTCSol;

        try
        {
            // ***** Obtiene las credenciales de EQUIFAX
            clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
            dataTC.getCredencialesEquifax(out sUsuario, out sPassword, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = sEtiqueta;
                respt.sRespuesta.DescripcionError = sMensajeError;
                return respt;
            }

            // ***** Verifica que no exista una consulta a EQUIFAX.
            var datosConexionBD = DatosConexionBD;
            procTCSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsExisteTrama = procTCSol.VerificaTramaEq360Socio(codigoSocio, cedulaSocio, out sError);
            int existe = 0;
            if (sError.Length == 0)
            {
                if (dsExisteTrama.Tables[0].Rows.Count > 0)
                {
                    existe = int.Parse(dsExisteTrama.Tables[0].Rows[0]["EXISTE"].ToString());

                    //*********************************************************************************
                    //     INICIO: Si no tiene trama consula a EQUIFAX y almacena en las tablas
                    //*********************************************************************************
                    if (existe == 0)
                    {
                        log.Info("***** SOCIO: " + codigoSocio + ", REALIZA CONSULTA A EQUIFAX ***** \n\n");
                        // ***** Consulta EQUIFAX
                        (new clsWSEquifaxTC()).consultaEquifax(sUsuario, sPassword, codigoIdentificacion, cedulaSocio, "0", "0", out dsReporteBuroCredito, out sIdCodigoConsulta, out sMensajeError, out xmlrequest, out xmlresponse);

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

                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.TipoError = "Error de conexión con Equifax";
                            respt.sRespuesta.DescripcionError = mensajeError;
                            return respt;
                        }
                        else
                        {
                            // ***** Guarda los XML en (coopcrea.eq360_tramas_consultas) en caso de Error al guardar la informacion volver a reprocesar
                            if (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarTramasConsultaEquifax360(
                                Convert.ToString(sIdCodigoConsulta), cedulaSocio, codigoIdentificacion, esSocio, codigoSocio,
                                codEmpresa, codigoAgencia, codigoSucursal, usuario, nombreDispositivo,
                                codigoCanal, xmlrequest, xmlresponse, out sPVError, out sError))
                            {
                                if (sPVError.Length == 0)
                                {

                                    // ***** GUARDA LA INFORMACION DE LA CONSULTA
                                    if (new clsProcedimientosConsultaEq360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarConsultaEquifax360(
                                        Convert.ToString(sIdCodigoConsulta), cedulaSocio, codigoIdentificacion, esSocio, codigoSocio,
                                        codEmpresa, codigoAgencia, codigoSucursal, usuario, nombreDispositivo,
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
                                            respBC.sCodigoConsulta = Convert.ToString(sIdCodigoConsulta);
                                            respBC.sNumeroIdConsultada = cedulaSocio;

                                            respt.sRespuesta.CodigoError = "0";
                                            respt.sRespuesta.TipoError = "OK";
                                            respt.sRespuesta.DescripcionError = "DATA_ACTUALIZADA_EQUIFAX_360";
                                            respt.sPayload = respBC;
                                            return respt;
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

                                            respt.sRespuesta.CodigoError = "2";
                                            respt.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                            respt.sRespuesta.DescripcionError = mensajeError;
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

                                        respt.sRespuesta.CodigoError = "1";
                                        respt.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                                        respt.sRespuesta.DescripcionError = mensajeError;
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

                                    respt.sRespuesta.CodigoError = "2";
                                    respt.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                    respt.sRespuesta.DescripcionError = mensajeError;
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

                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                                respt.sRespuesta.DescripcionError = mensajeError;
                            }
                        }
                    }
                    //*********************************************************************************
                    //      INICIO: Consulta la trama e intenta guardar en las Tablas de EQ360
                    //*********************************************************************************
                    else
                    {
                        log.Info("***** SOCIO: " + codigoSocio + ", REALIZA CONSULTA DE LA TRAMA E INTENTA GUARDAR EN LAS TABLAS DE EQ360 ***** \n\n");
                        // ***** Obtiene la trama para intentar guardar las tablas
                        //Conexion();
                        procTCSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                        DataSet dsTrama = procTCSol.ObtenerTramaEq360Socio(codigoSocio, cedulaSocio, out sError);
                        if (sError.Length != 0)
                        {
                            mensajeError = "sError : Error al obtener el XMLRESPONSE de EQUIFAX 360";
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio,
                                Forma = "WS_GENERAL EQUIFAX360",
                                Mensaje = mensajeError,
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sError
                            });

                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.TipoError = "ERROR CONSULTA XMLRESPONSE";
                            respt.sRespuesta.DescripcionError = mensajeError;
                        }
                        else
                        {
                            if (dsTrama.Tables[0].Rows.Count > 0)
                            {
                                sIdCodigoConsulta = int.Parse(dsTrama.Tables[0].Rows[0]["ID_CODIGO_CONSULTA"].ToString());
                                codigoIdentificacion = dsTrama.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                                codigoAgencia = int.Parse(dsTrama.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString());
                                codigoSucursal = int.Parse(dsTrama.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString());
                                xmlrequest = dsTrama.Tables[0].Rows[0]["XMLREQUEST"].ToString();
                                xmlresponse = dsTrama.Tables[0].Rows[0]["XMLRESPONSE"].ToString();
                                usuario = dsTrama.Tables[0].Rows[0]["CODIGO_USUARIO"].ToString();
                                nombreDispositivo = dsTrama.Tables[0].Rows[0]["NOMBRE_MAQUINA"].ToString();
                                codigoCanal = int.Parse(dsTrama.Tables[0].Rows[0]["CODIGO_CANAL"].ToString());
                                esSocio = dsTrama.Tables[0].Rows[0]["ES_SOCIO"].ToString();

                                //Ahora transforma el string en Dataset                    
                                dsReporteBuroCredito = new DataSet();
                                dsReporteBuroCredito.ReadXml(new System.Xml.XmlTextReader(new System.IO.StringReader(xmlresponse)));

                                // ***** GUARDA LA INFORMACION DE LA CONSULTA
                                //Conexion();
                                if (new clsProcedimientosConsultaEq360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarConsultaEquifax360(
                                    Convert.ToString(sIdCodigoConsulta), cedulaSocio, codigoIdentificacion, esSocio, codigoSocio,
                                    codEmpresa, codigoAgencia, codigoSucursal, usuario, nombreDispositivo,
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
                                        respBC.sCodigoConsulta = Convert.ToString(sIdCodigoConsulta);
                                        respBC.sNumeroIdConsultada = cedulaSocio;

                                        respt.sRespuesta.CodigoError = "0";
                                        respt.sRespuesta.TipoError = "OK";
                                        respt.sRespuesta.DescripcionError = "DATA_ACTUALIZADA_EQUIFAX_360";
                                        respt.sPayload = respBC;
                                        return respt;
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

                                        respt.sRespuesta.CodigoError = "2";
                                        respt.sRespuesta.TipoError = "ERROR DE INFORMACION";
                                        respt.sRespuesta.DescripcionError = mensajeError;
                                        return respt;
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

                                    respt.sRespuesta.CodigoError = "1";
                                    respt.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                                    respt.sRespuesta.DescripcionError = mensajeError;
                                    return respt;
                                }
                            }
                            else
                            {
                                mensajeError = "NOT_FOUND : No se encontro la trama de EQUIFAX 360";
                                LogError.LogFile(new ErrorParams
                                {
                                    CodigoSocio = codigoSocio,
                                    Forma = "WS_GENERAL EQUIFAX360",
                                    Mensaje = mensajeError,
                                    IdDispositivo = "APP",
                                    Plataforma = "APP",
                                    Error = "NOT_FOUND XMLRESPONSE EQUIFAX 360"
                                });

                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.TipoError = "NOT_FOUND XMLRESPONSE";
                                respt.sRespuesta.DescripcionError = mensajeError;
                                return respt;
                            }
                        }
                    }
                }
                else
                {
                    mensajeError = "NOT_FOUND : No se encontro la trama de EQUIFAX";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL EQUIFAX360",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "NOT_FOUND XMLRESPONSE EQUIFAX 360"
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.TipoError = "NOT_FOUND XMLRESPONSE";
                    respt.sRespuesta.DescripcionError = mensajeError;
                    return respt;
                }
            }
            else
            {
                mensajeError = "ERROR : No se pudo verificar la trama de consulta del Socio";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL EQUIFAX360",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ERROR CONSULTA TRAMA";
                respt.sRespuesta.DescripcionError = mensajeError;
                return respt;
            }
            return respt;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al reprocesar la informacion de EQUIFAX 360";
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
            respt.sRespuesta.TipoError = "EXCEPTION REPROCESA TRAMA EQ360";
            respt.sRespuesta.DescripcionError = mensajeError;

            return respt;
        }
    }

    public clsRespuestasJSON ReprocesaTramaEquifax360()
    {
        clsRespuestasJSON respt = new clsRespuestasJSON
        {
            CodigoError = "0",
            DescripcionError = "",
            TipoError = ""
        };

        string mensajeError;
        clsProcedimientosSolicitudTC procTCSol = null;
        try
        {
            // ***** Obtiene los datos para buscar y reprocesar la Trama
            //Conexion();
            var datosConexionBD = DatosConexionBD;
            procTCSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsData = procTCSol.DataReprocesaTramaEq360Socio(out sError);

            if (sError.Length == 0)
            {
                var datosReproceso = new List<DatosReprocesaTramaEq360>();
                if (dsData.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsData.Tables[0].Rows.Count; i++)
                    {
                        datosReproceso.Add(new DatosReprocesaTramaEq360
                        {
                            idConsulta = dsData.Tables[0].Rows[i]["ID_CODIGO_CONSULTA"].ToString(),
                            codigoSocio = dsData.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(),
                            cedula = dsData.Tables[0].Rows[i]["NUMERO_ID_CONSULTADA"].ToString()
                        });
                    }
                    return this.GenerarLotesProcesamientoEq360(datosReproceso);
                }
                else
                {
                    mensajeError = "NOT_FOUND : No se encontró la información para reprocesar la tramas de Equifax 360";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL EQUIFAX360",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.CodigoError = "1";
                    respt.TipoError = "EMPTY";
                    respt.DescripcionError = mensajeError;
                }
            }
            else
            {
                mensajeError = "sError : Error al obtener la data para buscar y reprocesar la Trama de Equifax 360";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL EQUIFAX360",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.CodigoError = "1";
                respt.TipoError = "ERROR CONSULTA DATA";
                respt.DescripcionError = mensajeError;
            }
            return respt;
        }
        catch (Exception ex)
        {
            respt.CodigoError = "3";
            respt.TipoError = "EXCEPTION REPROCESA TRAMA EQ360";
            respt.DescripcionError = ex.Message;

            return respt;
        }
    }

    //---Ejecuta el guardado de informacion en lote de 500 mediante hilos
    public clsRespuestasJSON GenerarLotesProcesamientoEq360(List<DatosReprocesaTramaEq360> datosReproceso)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "OK" };

        var a = datosReproceso.Count;
        bool condicion = true;
        int loteIncio = 0;
        int loteFin = 500;

        while (condicion)
        {
            var lote = new List<DatosReprocesaTramaEq360>();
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
            Thread thread = new Thread(() => ProcesaDatosTramaEquifax360(lote));
            thread.Start();
        }

        return respuesta;
    }

    //---Procesa la trama de Equifax
    public clsRespuestasJSON ProcesaDatosTramaEquifax360(List<DatosReprocesaTramaEq360> lote)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "OK" };

        string mensajeError;
        int sIdCodigoConsulta;
        DataSet dsReporteBuroCredito = null;
        string xmlresponse;
        clsProcedimientosSolicitudTC procTCSol = null;

        string codigoSocio;
        string cedulaSocio;

        try
        {
            log.Info("Datos a Procesar para guardar en la tabla [[coopcrea.eq360_det_d…eu_act_rep_infocom]]...:" + lote.Count + "\n\n");
            foreach (DatosReprocesaTramaEq360 data in lote)
            {
                codigoSocio = data.codigoSocio;
                cedulaSocio = data.cedula;

                // ***** Obtiene la trama para intentar guardar las tablas
                //Conexion();
                var datosConexionBD = DatosConexionBD;
                procTCSol = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsTrama = procTCSol.ObtenerTramaEq360Socio(codigoSocio, cedulaSocio, out sError, "1");
                if (sError.Length != 0)
                {
                    mensajeError = "sError : Error al obtener el XMLRESPONSE de EQUIFAX 360";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL EQUIFAX360",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });
                }
                else
                {
                    if (dsTrama.Tables[0].Rows.Count > 0)
                    {
                        sIdCodigoConsulta = int.Parse(dsTrama.Tables[0].Rows[0]["ID_CODIGO_CONSULTA"].ToString());
                        xmlresponse = dsTrama.Tables[0].Rows[0]["XMLRESPONSE"].ToString();

                        //Ahora transforma el string en Dataset                    
                        dsReporteBuroCredito = new DataSet();
                        dsReporteBuroCredito.ReadXml(new System.Xml.XmlTextReader(new System.IO.StringReader(xmlresponse)));

                        // ***** GUARDA LA INFORMACION DE LA TRAMA
                        //Conexion();
                        if (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarReprocesaTramaEq360(
                            Convert.ToString(sIdCodigoConsulta), cedulaSocio, dsReporteBuroCredito, out sPVError, out sError))
                        {
                            if (sPVError.Length == 0)
                            {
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
                        }
                    }
                    else
                    {
                        mensajeError = "NOT_FOUND : No se encontro la trama de EQUIFAX 360 para el socio " + codigoSocio;
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_GENERAL EQUIFAX360",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = "NOT_FOUND XMLRESPONSE EQUIFAX 360"
                        });

                    }
                }
            }//Fin for

            return respuesta;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al reprocesar la informacion de EQUIFAX 360";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL EQUIFAX360",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "EXCEPTION REPROCESA TRAMA EQ360";
            respuesta.DescripcionError = mensajeError;

            return respuesta;
        }
    }
}