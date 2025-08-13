using CapaDatos;
using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ServiciosTCService
/// </summary>
public class ServiciosTCService : IServiciosTCService
{
    static string sMensajeError, sEtiqueta, sCodeError;
    static string sPVError, sError;
    const string codEmpresa = "1";
    const string codUsuario = "3";
    const string codAgencia = "1";
    const string codProducto = "101";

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

    //--Consulta la tabla de amoritizacion, total a pagar, total interes, tasa nominal y valor solca (AVANCES CON DIFERIDOS)
    public clsRespuestasJSON<clsInfoAvancesTC> ConsultaDatosAvancesTC(string idTarjeta, string valorAvance, string plazo)
    {
        string Respuestas = "";
        clsRespuestasJSON<clsInfoAvancesTC> respt = new clsRespuestasJSON<clsInfoAvancesTC>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        clsInfoAvancesTC infoAvances = new clsInfoAvancesTC
        {
            tabla = null,
            total = "0",
            totalInteres = "0",
            tasaNominal = "0",
            valorSolca = "0",
            comision = "0"
        };

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        //--Se arma los datos entrada para CAPTEC
        string valorAvanceAux = valorAvance.Replace(",", ".");
        string datos = idTarjeta + "|" + valorAvanceAux + "|" + plazo;

        // ***Conversion a Double el valor del Avance
        NumberFormatInfo provider = new NumberFormatInfo();
        provider.NumberDecimalSeparator = ".";
        provider.NumberGroupSeparator = ",";
        double avance = Convert.ToDouble(valorAvanceAux, provider);

        try
        {
            //--Para Avances con Diferidos
            if (int.Parse(plazo) > 1)
            {
                (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_avance_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "CalcularTablaAmortizacion", "tarjeta", datos,
                                         out Respuestas, out sMensajeError, out sEtiqueta);

                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;
                    iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = Respuestas.IndexOf("</return>");

                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                    Respuestas = Respuestas.Replace("||", "/");

                    char[] delimiterChars = { '/' };
                    string[] words = Respuestas.Split(delimiterChars);

                    //--Agrego en una lista para luego eliminar los datos de la Tabla de Amoritizacion
                    List<string> listWords = new List<string>();
                    for (int i = 0; i < words.Length; i++)
                    {
                        listWords.Add(words[i]);
                    }

                    char[] sChars = { '|' };
                    string[] sCharsVerificar = words[0].Split(sChars);

                    List<clsTablaAmortizacionTC> listTablaAmortizacion = new List<clsTablaAmortizacionTC>();
                    if (sCharsVerificar.Length != 1)
                    {
                        //--Para establecer las fechas de pago
                        string sErrorFechas;
                        var recursosTC = new RecursosTarjetasCredito();
                        int plazoAux = int.Parse(plazo);
                        List<FechasPago> fpagos = recursosTC.getFechasPagoTC(plazoAux, out sErrorFechas);
                        if (sErrorFechas.Length > 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = "0",
                                Forma = "INFO AVANCES TC",
                                Mensaje = "ERROR : OBTENER INFO DE AVANCES TC",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = sErrorFechas
                            });

                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener las fechas de pago para el plazo seleccionado";
                            respt.sRespuesta.TipoError = "ERROR";
                            respt.sPayload = infoAvances;
                            return respt;
                        }

                        for (int i = 0; i < words.Length; i++)
                        {
                            if (words[i].Contains("|"))
                            {
                                clsTablaAmortizacionTC detalleTablaAmortizacion = new clsTablaAmortizacionTC();
                                string[] wordsChars = words[i].Split(sChars);
                                detalleTablaAmortizacion.nro = wordsChars[0];
                                detalleTablaAmortizacion.valorCuota = wordsChars[1].Replace(",", "");
                                detalleTablaAmortizacion.interes = wordsChars[2].Replace(",", "");
                                detalleTablaAmortizacion.capital = wordsChars[3].Replace(",", "");
                                detalleTablaAmortizacion.saldo = wordsChars[4].Replace(",", "");

                                for (int j = 0; j < fpagos.Count; ++j)
                                {
                                    if (i == j)
                                    {
                                        detalleTablaAmortizacion.fpago = fpagos[j].fecha;
                                    }
                                }

                                listTablaAmortizacion.Add(detalleTablaAmortizacion);
                                //--Elimino el registro de la Tabla de Amortizacion
                                listWords.Remove(words[i]);
                            }
                        }

                        infoAvances.tabla = listTablaAmortizacion;

                        //--Obtengo: TOTAL A PAGAR, TOTAL INTERES, TASA NOMINAL, VALOR SOLCA
                        if (listWords.Count == 4)
                        {
                            infoAvances.total = listWords[0];
                            infoAvances.totalInteres = listWords[1];
                            infoAvances.tasaNominal = listWords[2];
                            infoAvances.valorSolca = listWords[3];
                        }

                        infoAvances.comision = recursosTC.getComisionAvanceTC(avance);

                        //---Si todo es OK
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = sMensajeError;
                        respt.sRespuesta.TipoError = sEtiqueta;
                        respt.sPayload = infoAvances;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "1";
                        respt.sRespuesta.DescripcionError = Respuestas.Replace("/", "").Replace("|", "");
                    }
                }
                else
                {
                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = sMensajeError;
                    respt.sRespuesta.TipoError = sEtiqueta;
                }
            }
            else //--Avances al Corriente
            {
                infoAvances.comision = recursosTC.getComisionAvanceTC(avance);

                respt.sRespuesta.CodigoError = "0";
                respt.sRespuesta.DescripcionError = sMensajeError;
                respt.sRespuesta.TipoError = sEtiqueta;
                respt.sPayload = infoAvances;
            }

            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CALCULAR TABLA AMORTIZACIÓN",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CONSULTAR LA INFORMACIÓN DEL AVANCE TC |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de realizar el calculo de la Tabla de Amortización.";
            respt.sRespuesta.TipoError = "EXCEPTION : CALCULAR TABLA AMORTIZACIÓN";
            return respt;
        }
    }

    public clsRespuestasJSON<clsDatosTarjetasSocio> ConsultarSaldosTCAvance(string cedula)
    {
        string Respuestas;
        string estadoTarjeta, idTarjeta, numeroTarjetaEnmascarada;

        clsRespuestasJSON<clsDatosTarjetasSocio> respt = new clsRespuestasJSON<clsDatosTarjetasSocio>

        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };

        clsDatosTarjetasSocio clsDatosTarjetasSocio = new clsDatosTarjetasSocio();
        clsDatosTarjetaActiva dataTCActiva;

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        try
        {
            int iposY = 0;
            int iposX = 0;
            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_avance_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaTarjetasActivas", "tarjeta", cedula,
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
                    idTarjeta = words[0];
                    numeroTarjetaEnmascarada = words[1];
                    estadoTarjeta = words[2];
                    if (estadoTarjeta.Trim() == "NORMAL")
                    {
                        // ***Se obtiene los datos de la Tarjeta Activa
                        dataTCActiva = recursosTC.ConsultaDatosTarjetaActivaSocio(codEmpresa, idTarjeta);
                        if (dataTCActiva == null)
                        {
                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = "No se pudieron obtener los datos de la Tarjeta de Crédito del Socio";
                            respt.sRespuesta.TipoError = "";
                            return respt;
                        }

                        (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_avance_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaSaldoDisponible", "tarjeta", idTarjeta,
                                         out Respuestas, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                            iposY = Respuestas.IndexOf("</return>");

                            Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                            char[] delimiterChars2 = { '|' };
                            string[] words2 = Respuestas.Split(delimiterChars);

                            if (words.Length != 1)
                            {
                                clsDatosTarjetasSocio.codigoSocio = dataTCActiva.codigoSocio;
                                clsDatosTarjetasSocio.cedulaSocio = cedula;
                                clsDatosTarjetasSocio.idTarjeta = words2[0];
                                clsDatosTarjetasSocio.cupo = dataTCActiva.cupo;
                                clsDatosTarjetasSocio.ctaDebitoAutomatico = dataTCActiva.ctaDebito;
                                clsDatosTarjetasSocio.nombresPlatico = dataTCActiva.nombrePlastico;
                                clsDatosTarjetasSocio.codigoCliente = dataTCActiva.codigoCliente;
                                clsDatosTarjetasSocio.saldoDisponible = words2[1];
                                clsDatosTarjetasSocio.numeroTarjetaEnmascarada = numeroTarjetaEnmascarada;

                                respt.sRespuesta.CodigoError = "0";
                                respt.sRespuesta.DescripcionError = sMensajeError;
                                respt.sRespuesta.TipoError = sEtiqueta;
                                respt.sPayload = clsDatosTarjetasSocio;

                            }
                            else
                            {
                                sMensajeError = words2[0];
                                respt.sRespuesta.DescripcionError = sMensajeError;
                            }
                        }
                        else
                        {
                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = sMensajeError;
                            respt.sRespuesta.TipoError = sEtiqueta;
                        }
                    }
                }
                else
                {
                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = words[0];
                    respt.sRespuesta.TipoError = "ESTADO TARJETA DE CRÉDITO";
                }
            }
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR SALDOS CAPTEC",
                Mensaje = "Ha ocurrido un error al momento de realizar la consulta",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de realizar la consulta.";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTAR SALDOS CAPTEC";
            return respt;
        }
    }

    public clsRespuestasJSON<clsSaldosTarjetCredito> ConsultaSaldosTC(string codigoSocio, string cedula)
    {
        var recursosTC = new RecursosTarjetasCredito();
        return recursosTC.ConsultaSaldosTC(codigoSocio, cedula);
    }

    public clsRespuestasJSON RegistraAvanceTC(string idTarjeta, string valorAvance, string plazo, string formaPago, string codigoSucursal, string nombreMaquina,
                                              string canal, string codigoSocio, string cupoDisponible, clsInfoAvancesTC infoAvance)
    {
        log.Info("------------------------------------------------INICIA PROCESO DE AVANCE, TARJETA " + idTarjeta + "------------------------------------------------\n");
        string idAvanceCoop;
        string nombreCanal;
        string sIdAvanceAux = "";
        clsRespuestasJSON respt = new clsRespuestasJSON();
        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();
        RecursosAvancesTC recursosAvances = new RecursosAvancesTC();

        #region//--Para identificar el canal del origen que realiza el avance
        string usuarioWS;
        string estacionOrigenWS;

        if (int.Parse(canal) == 1) //CREA MOVIL
        {
            usuarioWS = "usrapp";
            estacionOrigenWS = "WEBSERVICE";
        }
        else if (int.Parse(canal) == 3) //CREA VIRTUAL
        {
            usuarioWS = "usrweb";
            estacionOrigenWS = "WEBSERVICE";
        }
        else if (int.Parse(canal) == 4) //FINANCIERO
        {
            usuarioWS = "usrven";
            estacionOrigenWS = "WEBSERVICE";
        }
        else //NO DEFINIDO, SE ENVIA CON VENTANILLA
        {
            usuarioWS = "usrven";
            estacionOrigenWS = "WEBSERVICE";
        }
        #endregion

        nombreCanal = recursosTC.getNombreCanal(codigoSocio, canal);
        if (nombreCanal == null)
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "Ha ocurrido un error al momento de obtener el nombre del Canal";
            respt.TipoError = "OBTENER_CANAL";
            return respt;
        }

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        string valorAvanceAux = valorAvance.Replace(",", ".");
        string sDatosAut = idTarjeta + "|" + valorAvanceAux + "|" + plazo + "|" + usuarioWS + "|" + estacionOrigenWS;
        clsRespRegistroAvanceTC respAvance;
        int ejecutaReverso = 0; //Para identificar si se debe realizar reverso

        try
        {
            //--Para manejar cantidades grandes y poder guardar la Tabla de Amoritizacion (Avances con Diferidos): COOPCREA.TC_TABLA_AMORITZACION
            if (infoAvance != null)
            {
                for (int i = 0; i < infoAvance.tabla.Count; i++)
                {
                    string saldoAux = infoAvance.tabla[i].saldo.Replace(",", "");
                    string interesAux = infoAvance.tabla[i].interes.Replace(",", "");
                    string capitalAux = infoAvance.tabla[i].capital.Replace(",", "");
                    string valorCuotaAux = infoAvance.tabla[i].valorCuota.Replace(",", "");

                    infoAvance.tabla[i].saldo = saldoAux;
                    infoAvance.tabla[i].interes = interesAux;
                    infoAvance.tabla[i].capital = capitalAux;
                    infoAvance.tabla[i].valorCuota = valorCuotaAux;
                    //log.Info("SOCIO: " + codigoSocio + " |DATO TABLA AMORTIZACION: C=" + infoAvance.tabla[i].capital + " - I=" + infoAvance.tabla[i].interes + " - VC=" + infoAvance.tabla[i].valorCuota + " - FP:" + infoAvance.tabla[i].fpago);
                }
            }

            //Guarda la Autorizacion del Avance
            var guardarAvance = recursosAvances.GuardarAvance("GRABAR", idTarjeta, valorAvance, "-1", codigoSucursal, "P", "", "", formaPago, plazo, int.Parse(canal),
                                                              credenciales.URL + "servicio_avance_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "GeneraAutorizacion", "datos",
                                                              sDatosAut, nombreMaquina, codigoSocio, infoAvance, out respAvance, out idAvanceCoop, out sMensajeError,
                                                              out ejecutaReverso);


            if (guardarAvance.CodigoError.Equals("0"))
            {
                //Actualiza el avance con el número de autorización que devuelve CAPTEC
                sIdAvanceAux = idAvanceCoop;
                sMensajeError = "";
                var actualizarAvance = recursosAvances.ActualizarAvances("GRABAR", idAvanceCoop, respAvance.nroAutorizacion, "-1", out sMensajeError);

                //Si al actualizar el Avance ocurre error en BD, se ejecuta el reverso
                if (!actualizarAvance.CodigoError.Equals("0"))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "SERVICIOS_TC",
                        Mensaje = "ACTUALIZA AVANCE, AUTORIZADO POR CAPTEC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = actualizarAvance.DescripcionError
                    });

                    var reverso = recursosAvances.ReversarAvance(codigoSocio, idTarjeta, respAvance.nroAutorizacion, codigoSucursal, sMensajeError, int.Parse(canal), credenciales, nombreMaquina, sIdAvanceAux);
                    return reverso;
                }
            }
            else
            {
                if (ejecutaReverso == 1)
                {
                    var reverso = recursosAvances.ReversarAvance(codigoSocio, idTarjeta, respAvance.nroAutorizacion, codigoSucursal, sMensajeError, int.Parse(canal), credenciales, nombreMaquina, sIdAvanceAux);
                    return reverso;
                }
                else
                {
                    return guardarAvance;
                }
            }


            //Guarda el Avance y realiza la NC al socio por el valor del Avance Autorizado.
            sMensajeError = "";
            if (respAvance.mensaje == "AUTORIZADO")
            {
                string numeroAutAux = respAvance.nroAutorizacion; //Auxiliar en caso de que se tenga que reversar el AVANCE
                //Datos para Consumir WS y Guardar el Avance
                string sDatosAvance = idTarjeta + "|" + respAvance.nroAutorizacion;

                clsDatosTarjetaActiva datosTarjetaActiva = new clsDatosTarjetaActiva();
                datosTarjetaActiva = recursosTC.ConsultaDatosTarjetaActivaSocio(codEmpresa, idTarjeta, codigoSocio);
                if (datosTarjetaActiva == null)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "Ha ocurrido un error al obtener los datos de la Tarjeta de Crédito del Socio";
                    respt.TipoError = "";
                    return respt;
                }

                var tcActivaCaptec = recursosCaptec.ConsultaTarjetasActivasServiceAvances(credenciales.URL, credenciales.Usuario, credenciales.Clave, datosTarjetaActiva.cedula, codigoSocio);
                if (tcActivaCaptec == null)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
                    respt.TipoError = "WS_CAPTEC";
                    return respt;
                }

                //Registra el avance con estado T=Procesado correctamente
                var respGuardarAvance = recursosAvances.GuardarAvance("REGISTRAR", idTarjeta, valorAvance, respAvance.nroAutorizacion, codigoSucursal, "T", "AVANCE REALIZADO DESDE " + nombreCanal, respAvance.nroAutorizacion, formaPago,
                              plazo, int.Parse(canal), credenciales.URL + "servicio_avance_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "RegistraAvance", "datos", sDatosAvance, nombreMaquina,
                              codigoSocio, infoAvance, out respAvance, out idAvanceCoop, out sMensajeError, out ejecutaReverso);

                if (respGuardarAvance.CodigoError.Equals("0"))
                {
                    sMensajeError = "";
                    var actualizarAvance = recursosAvances.ActualizarAvances("REGISTRAR", sIdAvanceAux, respAvance.nroAutorizacion, respAvance.nroAutorizacion, out sMensajeError);

                    if (!actualizarAvance.CodigoError.Equals("0"))
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "SERVICIOS_TC",
                            Mensaje = "ACTUALIZA AVANCE, PROCESADO POR CAPTEC",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = actualizarAvance.DescripcionError
                        });

                        if (ejecutaReverso == 1)
                        {
                            var reverso = recursosAvances.ReversarAvance(codigoSocio, idTarjeta, numeroAutAux, codigoSucursal, sMensajeError, int.Parse(canal), credenciales, nombreMaquina, sIdAvanceAux);
                            return reverso;
                        }
                    }
                    else
                    {
                        log.Info("|SOCIO: " + codigoSocio + " |MENSAJE: AVANCE REALIZADO CON ÉXITO POR EL VALOR DE $" + valorAvance + " |TRANSACCION: OK |CANAL: " + nombreCanal + "\n");

                        #region NOTIFICACIÓN EMAIL - SMS AVANCE TC
                        string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");
                        var subject = "AVANCE TARJETA DE CRÉDITO";
                        var title = "TARJETAS DE CR&Eacute;DITO CREA";
                        var bodyEmail = "<p align = \"justify\"><b>CREA MASTERCARD</b> informa que el <b>" + fechahora + "</b> realiz&oacute; un avance de efectivo de <b>$" + valorAvance + "</b> con su <b>Tarjeta de Cr&eacute;dito " + tcActivaCaptec.numTarjetaEnmascarada + ".</b></p>" +
                                        "<br>" +
                                        "<p align = \"justify\">Si. Ud no realiz&oacute; esta transacci&oacute;n comun&iacute;quese inmediatamente a nuestro Contact Center: <b>07 500 5500</b></p>";


                        tcActivaCaptec.numTarjetaEnmascarada = tcActivaCaptec.numTarjetaEnmascarada.Substring(12); //ULTIMOS 4 DIGITOS DE LA TARJETA ENMASCARADA
                        var textSMS = "CREA MASTERCARD informa que el " + fechahora + " registra avance en efectivo de $" + valorAvance + " en " + nombreCanal + ", tarjeta " + tcActivaCaptec.numTarjetaEnmascarada + ", si no realizo comuniquese al 07 5005500.";

                        recursosTC.sendMailSMSServiciosTC(codigoSocio, datosTarjetaActiva.email, datosTarjetaActiva.nombresCompletos, bodyEmail, textSMS, datosTarjetaActiva.celular, subject, title);
                        #endregion

                        #region Notificacion MARI
                        // ***Variables Notificacion MARI
                        //string tipoCanal = dataTC.getTipoCanal(canal);

                        //List<VariablesWhatsAppMari> variablesWhatMari = new List<VariablesWhatsAppMari>();
                        //variablesWhatMari.Add(new VariablesWhatsAppMari() { text = datosTarjetaActiva.nombreNotificacionMari });
                        //variablesWhatMari.Add(new VariablesWhatsAppMari() { text = "AVANCE DE EFECTIVO por $" + valorAvance });
                        //variablesWhatMari.Add(new VariablesWhatsAppMari() { text = tcActivaCaptec.numTarjetaEnmascarada });
                        //variablesWhatMari.Add(new VariablesWhatsAppMari() { text = tipoCanal });
                        //dataTC.sendNotificationMari(canal, "avance", codigoSocio, "AVANCES-TC", variablesWhatMari, out sEtiqueta, out sMensajeError);
                        #endregion

                        //SI LA ACTUALIZACION DE AVANCE ES OK
                        respt.CodigoError = "0";
                        respt.DescripcionError = "AVANCE REALIZADO CON ÉXITO";
                        respt.TipoError = sEtiqueta;
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "SERVICIOS_TC",
                        Mensaje = "ACTUALIZA AVANCE, PROCESADO POR CAPTEC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = respGuardarAvance.DescripcionError
                    });

                    if (ejecutaReverso == 1)
                    {
                        var reverso = recursosAvances.ReversarAvance(codigoSocio, idTarjeta, numeroAutAux, codigoSucursal, sMensajeError, int.Parse(canal), credenciales, nombreMaquina, sIdAvanceAux);
                        return reverso;
                    }
                    else
                    {
                        return respGuardarAvance;
                    }
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "WS_CAPTEC : GENERA AUTORIZACIÓN AVANCE",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respAvance.estado
                });

                respt.CodigoError = "1";
                respt.DescripcionError = "Ha ocurrido un error al momento de realizar el Avance, intente nuevamente.";
                respt.TipoError = "WS_CAPTEC : GENERA AUTORIZACIÓN AVANCE";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : REGISTRO AVANCE TC",
                Mensaje = "ERROR AL PROCESAR LA INFROMACIÓN DEL AVANCE",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.CodigoError = "3";
            respt.DescripcionError = "Ha ocurrido un error al momento de realizar el Avance, intente nuevamente.";
            respt.TipoError = "EXCEPTION : REGISTRO AVANCE TC";
            return respt;
        }
        return respt;
    }

    public clsRespuestasJSON<clsRespValoresDiferir> ConsultaDiferidosTC(string codigoSocio, string cedula)
    {
        var recursosDif = new RecursosDiferidosTC();
        return recursosDif.ConsultaTotalDiferidosTC(codigoSocio, cedula);
    }

    public clsRespuestasJSON RegistraDiferidoTC(string idTarjeta, string valorMinimo, string valorTotal, string valorDiferido,
                                                string plazo, string codigoSucursal, string nombreMaquina, string canal,
                                                string codigoSocio, string formaPago, string codigoAgencia, clsInfoAvancesTC tablaAmortizacion,
                                                int tipoDiferido, List<MovimientosCicloDiferir> listaMovimientosCiclo)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        string sMensajeErrorWebServices, sOUTSecuenciaDiferido = "", sMensajeWS = "";
        string sDatosPago = idTarjeta + "|" + valorDiferido + "|" + plazo;

        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();

        //tipoDiferido: 1=CONSUMOS DEL MES, 2=TOTAL DIFERIR

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        try
        {
            //PRUEBAS
            //respt.CodigoError = "1";
            //respt.DescripcionError = "No procesa diferido por pruebas";
            //respt.TipoError = "VALIDAR MONTO A DIFERIR";
            //return respt;

            double vMinimo = 0.0;
            double vTotal = 0.0;
            double vDiferir = Double.Parse(valorDiferido, CultureInfo.InvariantCulture.NumberFormat);

            //--Valida que el monto a Diferir al menos sea 50 Dolares
            if (vDiferir < 50)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "El monto mínimo a diferir es de $50";
                respt.TipoError = "VALIDAR MONTO A DIFERIR";
                return respt;
            }

            //--Validaciones para DIFERIDO CONSUMOS DEL MES
            if (tipoDiferido == 1)
            {
                if (listaMovimientosCiclo == null || listaMovimientosCiclo.Count == 0)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "No existe movimientos ciclo a actualizar.";
                    respt.TipoError = "EMPTY_NULL";
                    return respt;
                }
            }

            //--Validaciones para DIFERIDO CONSUMO TOTAL
            if (tipoDiferido == 2)
            {
                vMinimo = Double.Parse(valorMinimo, CultureInfo.InvariantCulture.NumberFormat);
                vTotal = Double.Parse(valorTotal, CultureInfo.InvariantCulture.NumberFormat);

                //--Valida que el valor minimo tenga pagado para diferir
                if (vMinimo != 0)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "Tiene que cancelar el valor mínimo para realizar el diferido. Valor mínimo: $" + vMinimo.ToString("###,##0.00");
                    respt.TipoError = "VALIDAR PAGO VALOR MINIMO";
                    return respt;
                }

                //--Validacion de valores Minimo y Total para realizar diferido
                if (vDiferir < vMinimo)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "El monto a Diferir no puede ser menor al Valor Mínimo";
                    respt.TipoError = "VALIDAR MONTO A DIFERIR";
                    return respt;
                }
                else if (vDiferir > vTotal)
                {

                    respt.CodigoError = "1";
                    respt.DescripcionError = "El monto a Diferir no puede ser mayor al Valor Total";
                    respt.TipoError = "VALIDAR MONTO A DIFERIR";
                    return respt;
                }
            }

            clsDatosTarjetaActiva datosTarjetaActiva = new clsDatosTarjetaActiva();
            datosTarjetaActiva = recursosTC.ConsultaDatosTarjetaActivaSocio(codEmpresa, idTarjeta, codigoSocio);
            if (datosTarjetaActiva == null)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "No se pudieron obtener los datos de la Tarjeta de Crédito";
                respt.TipoError = "";
                return respt;
            }

            var tcActivaCaptec = recursosCaptec.ConsultaTarjetasActivasServiceAvances(credenciales.URL, credenciales.Usuario, credenciales.Clave, datosTarjetaActiva.cedula, codigoSocio);
            if (tcActivaCaptec == null)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
                respt.TipoError = "WS_CAPTEC";
                return respt;
            }

            //--Para manejar cantidades grandes y poder guardar la Tabla de Amoritizacion: COOPCREA.TC_TABLA_AMORITZACION
            string tasaNominal = "";
            if (tablaAmortizacion != null)
            {
                for (int i = 0; i < tablaAmortizacion.tabla.Count; i++)
                {
                    string saldoAux = tablaAmortizacion.tabla[i].saldo.Replace(",", "");
                    string interesAux = tablaAmortizacion.tabla[i].interes.Replace(",", "");
                    string capitalAux = tablaAmortizacion.tabla[i].capital.Replace(",", "");
                    string valorCuotaAux = tablaAmortizacion.tabla[i].valorCuota.Replace(",", "");

                    tablaAmortizacion.tabla[i].saldo = saldoAux;
                    tablaAmortizacion.tabla[i].interes = interesAux;
                    tablaAmortizacion.tabla[i].capital = capitalAux;
                    tablaAmortizacion.tabla[i].valorCuota = valorCuotaAux;
                }
                tasaNominal = tablaAmortizacion.tasaNominal;
            }

            log.Info("DATOS DIFERIDO ===> |SOCIO: " + codigoSocio + " |VALOR_DIFERIDO: " + valorDiferido + " |TASA_NOMINAL: " + tasaNominal + " |PLAZO: " + plazo + "\n");

            Conexion();
            if ((new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                .GuardaDiferidos(idTarjeta, valorMinimo, valorTotal, valorDiferido,
                    formaPago, plazo, codEmpresa, codigoSucursal, codigoAgencia,
                    codUsuario, nombreMaquina, int.Parse(canal), tablaAmortizacion,
                    //--DATOS WEB SERVICES
                    credenciales.URL + "servicio_diferir_consumos.php?wsdl", credenciales.Usuario, credenciales.Clave, "RegistraDifieralo", "datos", sDatosPago,
                    out sMensajeErrorWebServices, out sMensajeWS, out sOUTSecuenciaDiferido,
                    out sPVError, out sError, codigoSocio))
                )
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        string nombreCanal;
                        nombreCanal = recursosTC.getNombreCanal(codigoSocio, canal);
                        if (nombreCanal == null)
                        {
                            respt.CodigoError = "1";
                            respt.DescripcionError = "Ha ocurrido un error al momento de enviar la notificación del Diferido";
                            respt.TipoError = "WS_GENERAL: OBTENER NOMBRE CANAL";
                            return respt;
                        }

                        log.Info("|SOCIO: " + codigoSocio + " |MENSAJE: DIFERIDO REALIZADO CON ÉXITO POR EL VALOR DE $" + valorDiferido + " |TRANSACCION: OK |CANAL: " + nombreCanal + "\n");

                        #region NOTIFICACIÓN EMAIL - SMS DIFERIDO TC
                        string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");
                        var subject = "DIFERIDO TARJETA DE CRÉDITO";
                        var title = "TARJETAS DE CR&Eacute;DITO CREA";
                        var bodyEmail = "<p align = \"justify\"><b>CREA MASTERCARD</b> informa que el <b>" + fechahora + "</b> realiz&oacute; un diferido de <b>$" + valorDiferido + "</b> de su <b>Tarjeta de Cr&eacute;dito " + tcActivaCaptec.numTarjetaEnmascarada + ".</b></p>" +
                                        "<br>" +
                                        "<p align = \"justify\">Si. Ud no realiz&oacute; esta transacci&oacute;n comun&iacute;quese inmediatamente a nuestro Contact Center: <b>07 500 5500</b></p>";


                        tcActivaCaptec.numTarjetaEnmascarada = tcActivaCaptec.numTarjetaEnmascarada.Substring(12); //ULTIMOS 4 DIGITOS DE LA TARJETA ENMASCARADA
                        var textSMS = "CREA MASTERCARD informa que el " + fechahora + " registra un diferido de tarjeta de credito " + tcActivaCaptec.numTarjetaEnmascarada + " por $" + valorDiferido + " en " + nombreCanal + ", si no realizo comuniquese al 07 5005500.";

                        //recursosTC.sendMailSMSServiciosTC(codigoSocio, datosTarjetaActiva.email, datosTarjetaActiva.nombresCompletos, bodyEmail, textSMS, datosTarjetaActiva.celular, subject, title);
                        #endregion

                        //--Procesa WS actualiza movimientos
                        if (tipoDiferido == 1)
                        {
                            var recursosDiferidos = new RecursosDiferidosTC();
                            var respActualizaMovCiclo = recursosDiferidos.ActualizaMovimientoCiclo(codigoSocio, idTarjeta, listaMovimientosCiclo);
                            if (respActualizaMovCiclo.CodigoError != "0")
                            {
                                log.Info("ERROR_ACTUALIZA_MOVIENTOS_CICLO>>>>>>>>" + respActualizaMovCiclo.DescripcionError + "\n");
                            }
                            else
                            {
                                log.Info(respActualizaMovCiclo.DescripcionError + "\n");
                            }
                        }

                        respt.CodigoError = "0";
                        respt.DescripcionError = "DIFERIDO REALIZADO CON ÉXITO";
                        respt.TipoError = "TRANSACCIÓN REALIZADA : OK";
                        return respt;
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_CAPTEC : PROCESAR INFORMACIÓN DIFERIDOS",
                            Mensaje = "HA OCURRIDO UN ERROR AL REALIZAR EL DIFERIDO EN CAPTEC",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeErrorWebServices
                        });
                        respt.CodigoError = "1";
                        respt.DescripcionError = "Ha ocurrido un error al momento de realizar el deferido, intente nuevamente.";
                        respt.TipoError = "ERROR _WS_CAPTEC";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL : PROCESAR INFORMACIÓN DIFERIDOS",
                        Mensaje = "MENSAJE_BD : HA OCURRIDO UN ERROR AL REALIZAR EL DIFERIDO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    respt.CodigoError = "1";
                    respt.DescripcionError = "Ha ocurrido un error al momento de realizar el deferido, intente nuevamente.";
                    respt.TipoError = "MENSAJE_BD : PROCESAR INFORMACIÓN DIFERIDOS";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL : PROCESAR INFORMACIÓN DIFERIDOS",
                    Mensaje = "ERROR : HA OCURRIDO UN ERROR AL REALIZAR EL DIFERIDO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                respt.CodigoError = "1";
                respt.DescripcionError = "Ha ocurrido un error al momento de realizar el deferido, intente nuevamente.";
                respt.TipoError = "ERROR : PROCESAR INFORMACIÓN DIFERIDOS";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_CAPTEC: REALIZAR DIFERIDO",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE REALIZAR EL DIFERIDO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            }); ;

            respt.CodigoError = "3";
            respt.DescripcionError = "Ha ocurrido un error al momento de realizar el deferido, intente nuevamente.";
            respt.TipoError = "EXCEPTION : REGISTRAR DIFERIDO";
            return respt;
        }
    }

    public clsRespuestasJSON ValidaMontoDiferirTC(string codigoSocio, string valorMinimo, string valorTotal, string valorDiferido)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        try
        {
            double vMinimo = Double.Parse(valorMinimo, CultureInfo.InvariantCulture.NumberFormat);
            double vTotal = Double.Parse(valorTotal, CultureInfo.InvariantCulture.NumberFormat);
            double vDiferir = Double.Parse(valorDiferido, CultureInfo.InvariantCulture.NumberFormat);

            if (vDiferir < vMinimo)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "El Monto a Diferir no puede ser menor al Valor Mínimo";
                respt.TipoError = "VALIDAR MONTO A DIFERIR";
                return respt;
            }
            else if (vDiferir > vTotal)
            {

                respt.CodigoError = "1";
                respt.DescripcionError = "El Monto a Diferir no puede ser mayor al Valor Total";
                respt.TipoError = "VALIDAR MONTO A DIFERIR";
                return respt;
            }
            else
            {

                respt.CodigoError = "0";
                respt.DescripcionError = "OK";
                respt.TipoError = "VALIDAR MONTO A DIFERIR";
                return respt;
            }


        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: VALIDACIÓN MONTO A DIFERIR",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE VALIDAR EL MONTO A DIFERIR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            }); ;

            respt.CodigoError = "3";
            respt.DescripcionError = "Ha ocurrido un error al momento de validar el Monto a Diferir";
            respt.TipoError = "EXCEPTION : VALIDAR MONTO A DIFERIDO";
            return respt;
        }
    }

    public clsRespuestasJSON ConsultaEstadoTC(string codigoSocio, string cedula)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        var tcActivaCaptec = recursosCaptec.ConsultaTarjetasActivasServiceAvances(credenciales.URL, credenciales.Usuario, credenciales.Clave, cedula, codigoSocio);
        if (tcActivaCaptec == null || tcActivaCaptec.mensajeWS.Trim() == "INGRESE DATOS VALIDOS")
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
            respt.TipoError = "WS_CAPTEC";
            return respt;
        }

        if (tcActivaCaptec.estado == "NORMAL")
        {
            respt.CodigoError = "0";
            respt.DescripcionError = tcActivaCaptec.estado;
            respt.TipoError = "WS_CAPTEC";
            return respt;
        }
        else
        {
            respt.CodigoError = "1";
            respt.DescripcionError = tcActivaCaptec.mensajeWS;
            respt.TipoError = "WS_CAPTEC";
            return respt;
        }
    }

    public clsRespuestasJSON<List<clsRespMovimientosTC>> ConsultaMovimientosTCCaptec(string codigoSocio, string cedula, string finicio, string ffinal)
    {
        clsRespuestasJSON<List<clsRespMovimientosTC>> respt = new clsRespuestasJSON<List<clsRespMovimientosTC>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        string Respuestas, sMensajeError, sEtiqueta;
        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        var tcActivaCaptec = recursosTC.InfoTarjetaActivaMovimientosCaptec(credenciales.URL, credenciales.Usuario, credenciales.Clave, cedula, codigoSocio);
        if (tcActivaCaptec == null || tcActivaCaptec.mensajeWS.Trim() == "NO EXISTE CUENTA" || tcActivaCaptec.mensajeWS.Trim() == "INGRESE DATOS VALIDOS")
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
            respt.sRespuesta.TipoError = "WS_CAPTEC";
            return respt;
        }

        List<clsRespMovimientosTC> listMovimientos = new List<clsRespMovimientosTC>();

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_tarjeta_movimientos.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaMovimientos", "tarjeta", tcActivaCaptec.idTarjeta, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                Respuestas = Respuestas.Replace("]]", "]");

                int iposY = 0;
                int iposX = 0;
                log.Info("RESP_MOV_CAPTEC: " + Respuestas + "\n");
                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                Respuestas = this.DecodeHtmlString(Respuestas);

                char[] delimiterChars = { ']' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                //---Movimientos TC WS-CAPTEC 
                if (sCharsVerificar.Length != 1)
                {
                    CultureInfo cultures = new CultureInfo("en-US");
                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        //--Logs Movimientos Captec
                        //log.Info("MOVIMIENTO TC => |FTRANSACCION: " + wordsChars[0] + " |DEBITOCREDITO: " + wordsChars[1] + " |DESCRIPCION: " + wordsChars[2] + " |VALOR: " + wordsChars[3] + " |LOTE: " + wordsChars[4] + " |SECUENCIA: " + wordsChars[5] + "\n");

                        //---Cast Fechas
                        DateTime fechaTranCaptect = DateTime.Parse(wordsChars[0].ToString());
                        DateTime fechaInicioFiltro = DateTime.Parse(finicio);
                        DateTime fechaFinalFiltro = DateTime.Parse(ffinal);

                        if (fechaTranCaptect.Date >= fechaInicioFiltro.Date && fechaTranCaptect.Date <= fechaFinalFiltro.Date)
                        {
                            clsRespMovimientosTC movimiento = new clsRespMovimientosTC();
                            movimiento.ftransaccion = Convert.ToDateTime(wordsChars[0]).ToString("dd/MM/yyyy");
                            movimiento.debitocredito = wordsChars[1];
                            movimiento.descripcion = wordsChars[2].Trim();
                            movimiento.valor = Convert.ToDouble(wordsChars[3], cultures);
                            movimiento.lote = wordsChars[4];
                            movimiento.secuencia = wordsChars[5];
                            listMovimientos.Add(movimiento);

                            respt.sRespuesta.CodigoError = "0";
                            respt.sRespuesta.DescripcionError = "";
                            respt.sRespuesta.TipoError = "MOVIMIENTOS TC : OK";
                            respt.sPayload = listMovimientos;
                        }
                    }

                    if (listMovimientos.Count == 0)
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No existe Movimientos";
                        respt.sRespuesta.TipoError = "FILTRO FECHAS WS_CAPTEC : CONSULTA MOVIMIENTOS TC";
                    }

                    return respt;
                }
                else if (Respuestas.Trim() == "NO EXISTE MOVIMIENTOS")
                {
                    respt.sRespuesta.CodigoError = "-1";
                    respt.sRespuesta.DescripcionError = "No existe Movimientos";
                    respt.sRespuesta.TipoError = "MENSAJE WS_CAPTEC : CONSULTA MOVIMIENTOS TC";
                    return respt;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "MENSAJE WS_CAPTEC : CONSULTA MOVIMIENTOS TC",
                        Mensaje = "ERROR AL OBTENER LOS MOVIMIENTOS DE LA TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = Respuestas
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de consultar los movimientos de la Tarjeta de Crédito";
                    respt.sRespuesta.TipoError = "MENSAJE WS_CAPTEC : CONSULTA MOVIMIENTOS TC";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "ERROR WS_CAPTEC : ERROR AL CONSULTAR MOVIMIENTOS TC",
                    Mensaje = "ERROR AL OBTENER LOS MOVIMIENTOS DE LA TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de consultar los movimientos de la Tarjeta de Crédito";
                respt.sRespuesta.TipoError = "ERROR WS_CAPTEC : CONSULTA MOVIMIENTOS TC";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_CAPTEC : CONSULTA MOVIMIENTOS TC",
                Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR LOS MOVIMIENTOS DE LA TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            }); ;

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de consultar los movimientos de la Tarjeta de Crédito";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTA MOVIMIENTOS TC";
            return respt;
        }
    }

    public clsRespuestasJSON<List<clsRespMovimientosTC>> ConsultaMovimientosTCLocal(string codigoSocio, string cedula, string finicio, string ffinal)
    {
        clsRespuestasJSON<List<clsRespMovimientosTC>> respt = new clsRespuestasJSON<List<clsRespMovimientosTC>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        //---Se obtiene los movimintos almacenados en la Base de la Cooperativa: tc_maestro_diario_transac
        List<clsRespMovimientosTC> movimientos = new List<clsRespMovimientosTC>();

        movimientos = getMovimientosTCLocalV1(finicio, ffinal, codigoSocio);

        if (movimientos != null)
        {
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.TipoError = "DATA";
            respt.sRespuesta.DescripcionError = "Se obtiene información correctamente";
            respt.sPayload = movimientos;
        }
        else
        {
            respt.sRespuesta.CodigoError = "-1";
            respt.sRespuesta.DescripcionError = "No existe Movimientos";
            respt.sRespuesta.TipoError = "MENSAJE WS_GENERAL : CONSULTA MOVIMIENTOS TC LOCAL";
        }
        return respt;
    }

    protected bool verificaListas(List<clsRespMovimientosTC> array1, List<clsRespMovimientosTC> array2)
    {
        if (array1.Count == array2.Count)
            return true;
        for (int i = 0; i < array1.Count; i++)
        {
            if (array1[i] != array2[i])
                return false;
        }
        return false;
    }

    protected List<clsRespMovimientosTC> getMovimientosTCLocal(string finicio, string ffinal, string codigoSocio)
    {
        try
        {
            Conexion();
            clsProcedimientosServiciosTC procedureServTC = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procedureServTC.ObtenerMovimientosTC(finicio, ffinal, codigoSocio, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<clsRespMovimientosTC> listMovimientos = new List<clsRespMovimientosTC>();

                        //---Movimientos TC - BASE VIMACOOP
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            clsRespMovimientosTC movimiento = new clsRespMovimientosTC();
                            bool isAvance = false;
                            bool isDiferido = false;
                            bool isInteresFinanciamiento = false;
                            int cuotaDiferido = 0;

                            if (ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper().Trim().Contains("AVANCE") || ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper().Trim().Contains("AVANCES"))
                            {
                                cuotaDiferido = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString());
                                isAvance = true;
                            }

                            //if (ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper().Trim().Contains("DIFERIDO") || ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper().Trim().Contains("DIFERIDOS"))
                            //{
                            //    cuotaDiferido = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString());
                            //    isDiferido = true;
                            //}

                            //--Cambio por consumo con diferidos en Casas Comerciales: 26/07/2024
                            if (int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString()) > 0)
                            {
                                cuotaDiferido = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString());
                                isDiferido = true;
                            }

                            //--Cambio por seguro de Desgravamen
                            if (ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper().Trim().Equals("INTERES FINANCIAMIENTO - NINGUNA"))
                            {
                                isInteresFinanciamiento = true;
                            }

                            movimiento.ftransaccion = Convert.ToDateTime(ds.Tables[0].Rows[i]["FTRANSACCION"]).ToString("dd/MM/yyyy");
                            movimiento.debitocredito = ds.Tables[0].Rows[i]["DEBITOCREDITO"].ToString();

                            if (isAvance)
                            {
                                string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                char[] delimiterChars = { '-' };
                                string[] words = descripcionAux.Split(delimiterChars);

                                if (ds.Tables[0].Rows[i]["ABREVIATURA"].ToString().Trim() == "DEFE")
                                {
                                    movimiento.descripcion = words[0];
                                }
                                else if (cuotaDiferido > 0 && ds.Tables[0].Rows[i]["ABREVIATURA"].ToString().Trim() != "DEFE")
                                {
                                    movimiento.descripcion = words[0];
                                }
                                else
                                {
                                    movimiento.descripcion = words[1];
                                }

                            }
                            else if (isDiferido)
                            {
                                string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                char[] delimiterChars = { '-' };
                                string[] words = descripcionAux.Split(delimiterChars);

                                if (ds.Tables[0].Rows[i]["ABREVIATURA"].ToString().Trim() == "CONS." && cuotaDiferido > 0)
                                {
                                    movimiento.descripcion = "CAPITAL " + words[1] + " #" + ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString();
                                }
                                else if (cuotaDiferido == 0 && ds.Tables[0].Rows[i]["ABREVIATURA"].ToString().Trim() != "CONS.")
                                {
                                    movimiento.descripcion = words[1];
                                }
                                else
                                {
                                    movimiento.descripcion = words[0] + " CUOTA #" + ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString();
                                }
                            }
                            else if (isInteresFinanciamiento)
                            {
                                string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                char[] delimiterChars = { '-' };
                                string[] words = descripcionAux.Split(delimiterChars);
                                movimiento.descripcion = words[0];
                            }
                            //--Actualizacion: 28/07/2023. Para corregir COMERCIO PARA PRUEBAS
                            else if (ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper().Trim().Equals("COMERCIO PARA PRUEBAS"))
                            {
                                string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                char[] delimiterChars = { '-' };
                                string[] words = descripcionAux.Split(delimiterChars);
                                movimiento.descripcion = words[1];
                            }
                            else
                            {
                                movimiento.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToUpper();
                            }

                            movimiento.valor = Convert.ToDouble(ds.Tables[0].Rows[i]["VALOR"].ToString());
                            movimiento.lote = ds.Tables[0].Rows[i]["LOTE"].ToString();
                            movimiento.secuencia = ds.Tables[0].Rows[i]["SECUENCIA"].ToString();
                            listMovimientos.Add(movimiento);
                        }
                        return listMovimientos;
                    }
                    else
                    {

                        return null;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER MOVIMIENTOS TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER MOVIMIENTOS TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: OBTENER MOVIMIENTOS TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE OBTENER LOS MOVIMIENTOS TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }

    /**
     * Nueva versión por comercio del Banco del Pacífico
     */
    protected List<clsRespMovimientosTC> getMovimientosTCLocalV1(string finicio, string ffinal, string codigoSocio)
    {
        try
        {
            Conexion();
            clsProcedimientosServiciosTC procedureServTC = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procedureServTC.ObtenerMovimientosTC(finicio, ffinal, codigoSocio, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<clsRespMovimientosTC> listMovimientos = new List<clsRespMovimientosTC>();

                        //---Movimientos TC - BASE VIMACOOP
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            clsRespMovimientosTC movimiento = new clsRespMovimientosTC();
                            log.Info(String.Format("DESCRIPCION: {0}, TRXRAZONNUMDOC: {1} \n", ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim(), ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim()));

                            //--INFORMACIÓN INICIAL DE MOVIMIENTOS
                            movimiento.ftransaccion = Convert.ToDateTime(ds.Tables[0].Rows[i]["FTRANSACCION"]).ToString("dd/MM/yyyy");
                            movimiento.debitocredito = ds.Tables[0].Rows[i]["DEBITOCREDITO"].ToString();

                            #region PARA OBTENER LA DESCRIPCION DEL MOVIMIENTO
                            //--CONSUMOS ROTATIVOS
                            if (long.Parse(ds.Tables[0].Rows[i]["CODIGO_COMERCIO"].ToString()) == 0)
                            {
                                movimiento.origen = "CONSUMOS ROTATIVOS";
                                //--COMPRAS: 206=COMPRAS ECUADOR. 209= COMPRAS EXTERIOR
                                if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("206") || ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("209"))
                                {
                                    movimiento.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().ToUpper();
                                }
                                //--INTERES MORA
                                else if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("11"))
                                {
                                    string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                    char[] delimiterChars = { '-' };
                                    string[] words = descripcionAux.Split(delimiterChars);
                                    movimiento.descripcion = words[0].Trim();
                                }
                                //--OTROS
                                else
                                {
                                    movimiento.descripcion = this.GetDescripcionMovimientoTC(ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim());
                                }
                            }
                            //--PAGOS
                            else if (long.Parse(ds.Tables[0].Rows[i]["CODIGO_COMERCIO"].ToString()) == 9999999401)
                            {
                                movimiento.origen = "PAGOS";
                                movimiento.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().ToUpper();
                            }
                            //--AVANCES
                            else if (long.Parse(ds.Tables[0].Rows[i]["CODIGO_COMERCIO"].ToString()) == 9999999301)
                            {
                                //--Avances con Diferidos
                                if (int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString()) > 0)
                                {
                                    movimiento.origen = "AVANCES CON DIFERIDOS";
                                    int totalCuotas = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString());
                                    int cuotaActual = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString());

                                    #region AVANCES
                                    if (long.Parse(ds.Tables[0].Rows[i]["CODIGO_COMERCIO"].ToString()) == 9999999301)
                                    {
                                        //--Capital
                                        if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("211"))
                                        {
                                            string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                            char[] delimiterChars = { '-' };
                                            string[] words = descripcionAux.Split(delimiterChars);
                                            movimiento.descripcion = words[1].Trim() + " " + cuotaActual + "/" + totalCuotas;
                                        }

                                        //--Interes
                                        if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("09"))
                                        {
                                            string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                            char[] delimiterChars = { '-' };
                                            string[] words = descripcionAux.Split(delimiterChars);
                                            movimiento.descripcion = words[0].Trim() + " " + cuotaActual + "/" + totalCuotas;
                                        }
                                    }
                                    #endregion
                                }
                                else
                                {
                                    movimiento.origen = "AVANCES AL CORRIENTE";
                                    movimiento.descripcion = this.GetDescripcionMovimientoTC(ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim());
                                }
                            }
                            //--DIFERIDOS POR CONSUMOS
                            else if (long.Parse(ds.Tables[0].Rows[i]["CODIGO_COMERCIO"].ToString()) == 999000002)
                            {
                                movimiento.origen = "DIFERIDOS POR CONSUMOS";
                                if (int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString()) > 0)
                                {
                                    int totalCuotas = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString());
                                    int cuotaActual = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString());

                                    //--Capital
                                    if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("202"))
                                    {
                                        string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                        char[] delimiterChars = { '-' };
                                        string[] words = descripcionAux.Split(delimiterChars);
                                        movimiento.descripcion = words[1].Trim() + " " + cuotaActual + "/" + totalCuotas;
                                    }

                                    //--Interes
                                    if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("09"))
                                    {
                                        string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                        char[] delimiterChars = { '-' };
                                        string[] words = descripcionAux.Split(delimiterChars);
                                        movimiento.descripcion = words[0].Trim() + " " + cuotaActual + "/" + totalCuotas;
                                    }
                                }
                                //Para rubros que forman parte de los diferidos
                                else
                                {
                                    movimiento.descripcion = this.GetDescripcionMovimientoTC(ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim());
                                }
                            }
                            //--CANAL TRANSACCION BANCO PACIFICO
                            else if (long.Parse(ds.Tables[0].Rows[i]["CODIGO_COMERCIO"].ToString()) == 1000000404)
                            {
                                //--CONSUMOS CORRIENTE
                                if (int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString()) == 0)
                                {
                                    movimiento.origen = "CANAL BDP - CORRIENTE";
                                    movimiento.descripcion = this.GetDescripcionMovimientoTC(ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim());
                                }
                                //--DIFERIDOS
                                else if (int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString()) > 0)
                                {
                                    movimiento.origen = "CANAL BDP - DIFERIDO";
                                    int totalCuotas = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString());
                                    int cuotaActual = int.Parse(ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString());

                                    string comercioDif = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().ToUpper();
                                    //--Capital
                                    if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("202"))
                                    {
                                        string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                        char[] delimiterChars = { '-' };
                                        string[] words = descripcionAux.Split(delimiterChars);
                                        movimiento.descripcion = comercioDif + ", " + words[1].Trim() + " " + cuotaActual + "/" + totalCuotas;
                                    }

                                    //--Interes
                                    if (ds.Tables[0].Rows[i]["TIPOTRX"].ToString().Equals("09"))
                                    {
                                        string descripcionAux = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim();
                                        char[] delimiterChars = { '-' };
                                        string[] words = descripcionAux.Split(delimiterChars);
                                        movimiento.descripcion = comercioDif + ", " + words[0].Trim() + " " + cuotaActual + "/" + totalCuotas;
                                    }
                                }
                                else
                                {
                                    movimiento.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().ToUpper() + " / " + ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim().ToUpper();
                                }
                            }
                            //NO DEFINIDO
                            else
                            {
                                movimiento.origen = "NO DEFINIDO";
                                movimiento.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().ToUpper();
                            }
                            #endregion

                            //--INFORMACIÓN FINAL DE MOVIMIENTOS
                            movimiento.valor = Convert.ToDouble(ds.Tables[0].Rows[i]["VALOR"].ToString());
                            movimiento.lote = ds.Tables[0].Rows[i]["LOTE"].ToString();
                            movimiento.secuencia = ds.Tables[0].Rows[i]["SECUENCIA"].ToString();

                            //Nuevos campos para más detalle del movimiento
                            movimiento.descripcionOrigen = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().ToUpper();
                            movimiento.trxRazonNumDoc = ds.Tables[0].Rows[i]["TRXRAZONNUMDOC"].ToString().Trim().ToUpper();
                            movimiento.abreviatura = ds.Tables[0].Rows[i]["ABREVIATURA"].ToString().Trim().ToUpper();
                            movimiento.saldoDiferido = Convert.ToDouble(ds.Tables[0].Rows[i]["SALDODIFERIDO"].ToString());
                            movimiento.cuotasPactadas = ds.Tables[0].Rows[i]["NUMCUOTASPACTADAS"].ToString().Trim().ToUpper();
                            movimiento.cuotaActual = ds.Tables[0].Rows[i]["NUMCUOTASCARGADAS"].ToString().Trim().ToUpper();
                            movimiento.tipoDiferido = ds.Tables[0].Rows[i]["TIPODIFERIDO"].ToString().Trim().ToUpper();
                            movimiento.giroComercio = ds.Tables[0].Rows[i]["GIROCOMERCIO"].ToString().Trim().ToUpper();

                            listMovimientos.Add(movimiento);
                        }
                        return listMovimientos;
                    }
                    else
                    {

                        return null;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER MOVIMIENTOS TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER MOVIMIENTOS TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: OBTENER MOVIMIENTOS TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE OBTENER LOS MOVIMIENTOS TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }

    public clsRespuestasJSON RegistraPagoTC(string codigoSocio, string idTarjeta, string numtarjetaEnmascarada, string valorPago, string codigoSucursal, string nombreMaquina, string canal, string motivoPago)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        string sMensajeErrorWebServices, sOUTRespPago = "", sMensajeWS = "";
        string sDatosPago = idTarjeta + "|" + valorPago + "|" + "usrweb" + "|" + "APP";
        string motivoPagoAux;
        if (motivoPago.Length == 0)
            motivoPagoAux = "OK";
        else
            motivoPagoAux = motivoPago.ToUpper();

        string ctaAhorroSocio = "";

        clsDataSolicitudTC dataTC = new clsDataSolicitudTC();

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.CodigoError = "1";
            respt.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        try
        {
            clsDatosTarjetaActiva datosTarjetaActiva = new clsDatosTarjetaActiva();
            datosTarjetaActiva = recursosTC.ConsultaDatosTarjetaActivaSocio(codEmpresa, idTarjeta, codigoSocio);
            if (datosTarjetaActiva == null)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "No se pudieron obtener los datos de la Tarjeta de Crédito";
                respt.TipoError = "";
                return respt;
            }

            var tcActivaCaptec = recursosCaptec.ConsultaTarjetaActivaServicePagos(credenciales.URL, credenciales.Usuario, credenciales.Clave, datosTarjetaActiva.cedula, codigoSocio);
            if (tcActivaCaptec == null)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
                respt.TipoError = "WS_CAPTEC";
                return respt;
            }

            Conexion();
            clsProcedimientosServiciosTC procedureTC = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCtaAhorro = procedureTC.CargarDatosSql(String.Format(SqlTC.SQL_OBTIENE_CTA_AHORRO_SOCIO, codigoSocio), out sError);
            if (dsCtaAhorro.Tables[0].Rows.Count == 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "CONSULTA SALDOS TC",
                    Mensaje = "ERROR : CONSULTA ID_NUMERO_TARJETA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.CodigoError = "1";
                respt.TipoError = "ERROR CONSULTA ID_NUMERO_TARJETA";
                respt.DescripcionError = "No se puedo obtener información de la Tarjeta de Crédito.";
                return respt;
            }
            else
            {
                ctaAhorroSocio = dsCtaAhorro.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
            }

            //--Registro el Pago TC
            Conexion();
            if ((new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])
                .GuardarPagosTarjeta(codEmpresa, codigoSucursal, codUsuario, idTarjeta, numtarjetaEnmascarada, valorPago, nombreMaquina, int.Parse(canal), motivoPagoAux, codigoSocio,
                    //--DATOS WEB SERVICES
                    credenciales.URL + "servicio_pago_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, sDatosPago,
                    out sMensajeWS, out sMensajeErrorWebServices, out sOUTRespPago, out sPVError, out sError))
                )
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        string nombreCanal;
                        nombreCanal = recursosTC.getNombreCanal(codigoSocio, canal);
                        if (nombreCanal == null)
                        {
                            respt.CodigoError = "1";
                            respt.DescripcionError = "Ha ocurrido un error al momento de enviar la notificación del Pago";
                            respt.TipoError = "WS_GENERAL: OBTENER NOMBRE CANAL";
                            return respt;
                        }

                        //---SE CONSULTA LOS SALDOS DE TC, DESPUES DE REALIZAR EL PAGO EN CAPTEC
                        var saldosTC = recursosTC.ConsultarSaldosTarjetas(tcActivaCaptec.idTarjeta, codigoSocio, ctaAhorroSocio);
                        if (saldosTC == null)
                        {
                            respt.CodigoError = "1";
                            respt.DescripcionError = "No se pudo obtener los saldos de la Tarjeta de Crédito";
                            respt.TipoError = "WS_CAPTEC";
                            return respt;
                        }

                        log.Info("|SOCIO: " + codigoSocio + " |MENSAJE: PAGO REALIZADO CON ÉXITO POR EL VALOR DE $" + valorPago + " |TRANSACCION: OK |CANAL: " + nombreCanal + "\n");
                        string saldoPostPago = saldosTC.saldoTotalCuota;
                        #region NOTIFICACIÓN EMAIL - SMS PAGO TC
                        string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");
                        var subject = "PAGO TARJETA DE CRÉDITO";
                        var title = "TARJETAS DE CR&Eacute;DITO CREA";
                        var bodyEmail = "<p align = \"justify\"><b>CREA MASTERCARD</b> informa que el <b>" + fechahora + "</b> realiz&oacute; un pago de la <b>Tarjeta de Cr&eacute;dito " + tcActivaCaptec.numTarjetaEnmascarada + "</b>" + " por el valor de <b>$" + valorPago + ",</b> su saldo pendiente es <b>$" + saldoPostPago + ".</b></p>" +
                                   "<br>" +
                                   "<p align = \"justify\">Si. Ud no realiz&oacute; esta transacci&oacute;n comun&iacute;quese inmediatamente a nuestro Contact Center: <b>07 500 5500.</b></p>";

                        tcActivaCaptec.numTarjetaEnmascarada = tcActivaCaptec.numTarjetaEnmascarada.Substring(12); //ULTIMOS 4 DIGITOS DE LA TARJETA ENMASCARADA
                        var textSMS = "CREA MASTERCARD informa que el " + fechahora + " registra un pago de la tarjeta " + tcActivaCaptec.numTarjetaEnmascarada + " por $" + valorPago + " en " + nombreCanal + ", su saldo pendiente es $" + saldoPostPago;

                        //recursosTC.sendMailSMSServiciosTC(codigoSocio, datosTarjetaActiva.email, datosTarjetaActiva.nombresCompletos, bodyEmail, textSMS, datosTarjetaActiva.celular, subject, title);
                        #endregion

                        respt.CodigoError = "0";
                        respt.DescripcionError = "TRANSACCIÓN REALIZADA CON ÉXITO";
                        respt.TipoError = "TRANSACCIÓN REALIZADA : OK";
                        return respt;
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "WS_CAPTEC: PROCESAR INFORMACIÓN PAGOS TC",
                            Mensaje = "HA OCURRIDO UN ERROR AL REALIZAR EL PAGO EN CAPTEC",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeErrorWebServices
                        });
                        respt.CodigoError = "1";
                        respt.DescripcionError = "Ha ocurrido un error al momento de realizar el Pago, intente nuevamente.";
                        respt.TipoError = "ERROR _WS_CAPTEC";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL: PROCESAR INFORMACIÓN PAGOS TC",
                        Mensaje = "MENSAJE_BD: HA OCURRIDO UN ERROR AL REALIZAR EL PAGO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    char[] delimiterChars = { ':' };
                    string[] words = sPVError.Split(delimiterChars);

                    if (words[0].Trim() == "Error Debito de Ahorros a la Vista")
                    {
                        respt.CodigoError = "1";
                        respt.DescripcionError = "Estimado socio su saldo es insuficiente para realizar el pago.";
                        respt.TipoError = "MENSAJE_BD : PROCESAR INFORMACIÓN PAGOS TC";
                        return respt;
                    }
                    else
                    {
                        respt.CodigoError = "1";
                        respt.DescripcionError = "Ha ocurrido un error al momento de realizar el Pago, intente nuevamente.";
                        respt.TipoError = "MENSAJE_BD : PROCESAR INFORMACIÓN PAGOS TC";
                        return respt;
                    }
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL: PROCESAR INFORMACIÓN PAGOS TC",
                    Mensaje = "ERROR: HA OCURRIDO UN ERROR AL REALIZAR EL PAGO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                respt.CodigoError = "1";
                respt.DescripcionError = "Ha ocurrido un error al momento de realizar el Pago, intente nuevamente.";
                respt.TipoError = "ERROR: PROCESAR INFORMACIÓN PAGOS TC";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_CAPTEC: REALIZAR PAGO TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE REALIZAR EL PAGO DE LA TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.CodigoError = "3";
            respt.DescripcionError = "Ha ocurrido un error al momento de realizar el Pago, intente nuevamente.";
            respt.TipoError = "EXCEPTION : REGISTRAR PAGO TC";
            return respt;
        }
    }

    public clsRespuestasJSON<FechaExpiracionTC> ListarMesAnioValidaTC()
    {
        clsRespuestasJSON<FechaExpiracionTC> respt = new clsRespuestasJSON<FechaExpiracionTC>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        FechaExpiracionTC fechaExpiracion;
        try
        {
            if (getMeses().Count > 0 && getAnios().Count > 0)
            {
                fechaExpiracion = new FechaExpiracionTC
                {
                    meses = getMeses(),
                    anios = getAnios()
                };

                respt.sRespuesta.CodigoError = "0";
                respt.sRespuesta.DescripcionError = "Información Correcta.";
                respt.sRespuesta.TipoError = "OK DATA";
                respt.sPayload = fechaExpiracion;
                return respt;
            }
            else
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el listado de Fecha Experiación";
                respt.sRespuesta.TipoError = "ERROR";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION WS_GENERAL: CONSULTA MES y AÑO VALIDA TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE OBTENER EL LISTADO DE MESES Y AÑOS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Meses y Años.";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTA FECHAS EXPIRACION";
            return respt;
        }
    }

    protected List<Mes> getMeses()
    {
        List<Mes> meses = new List<Mes>();
        meses.Add(new Mes("", "MES"));
        meses.Add(new Mes("01", "01"));
        meses.Add(new Mes("02", "02"));
        meses.Add(new Mes("03", "03"));
        meses.Add(new Mes("04", "04"));
        meses.Add(new Mes("05", "05"));
        meses.Add(new Mes("06", "06"));
        meses.Add(new Mes("07", "07"));
        meses.Add(new Mes("08", "08"));
        meses.Add(new Mes("09", "09"));
        meses.Add(new Mes("10", "10"));
        meses.Add(new Mes("11", "11"));
        meses.Add(new Mes("12", "12"));

        return meses;

    }

    protected List<Anio> getAnios()
    {
        List<Anio> anios = new List<Anio>();
        DateTime dateTime = DateTime.Now;
        int year = dateTime.Year;

        anios.Add(new Anio("", "AÑO"));
        int limit = year + 10;
        for (int i = year; i <= limit; i++)
        {
            Anio anio = new Anio(i.ToString(), i.ToString());
            anios.Add(anio);
        }

        return anios;
    }

    public clsRespuestasJSON ValidacionesAvances(string codigoSocio, string mesExpTC, string anioExpTC, string cupoDisponible, string valorAvance, string idTarjeta)
    {
        var recursosAvances = new RecursosAvancesTC();
        return recursosAvances.ValidacionesAvances(codigoSocio, mesExpTC, anioExpTC, cupoDisponible, valorAvance, idTarjeta);
    }

    public clsRespuestasJSON<string> ObtenerTablaComisionAvancesTC(int codigoDocumento)
    {

        var recursos = new RecursosTarjetasCredito();
        return recursos.GenerarTablaServiciosDifTC(codigoDocumento);

        //byte[] pdfBytes = clsConvertHTML.generatePdf();
        //System.IO.Stream fs = new MemoryStream(pdfBytes);
        //System.IO.BinaryReader br = new System.IO.BinaryReader(fs);
        //Byte[] bytes = br.ReadBytes((Int32)fs.Length);
        //string documento64String = Convert.ToBase64String(bytes, 0, bytes.Length);

        //clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        //respuesta.sPayload = documento64String;
        //respuesta.sRespuesta.CodigoError = "0";
        //respuesta.sRespuesta.TipoError = "OK";
        //respuesta.sRespuesta.DescripcionError = "Documento OK";
        //return respuesta;

    }

    public clsRespuestasJSON<DataTablaComisionAvances> ObtenerDataTablaComisionAvancesTC()
    {
        clsRespuestasJSON<DataTablaComisionAvances> respt = new clsRespuestasJSON<DataTablaComisionAvances>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        DataTablaComisionAvances data;
        List<ValoresComision> valoresComision = null;

        try
        {
            //---Version anterior
            //valoresComision = new List<ValoresComision>();
            //valoresComision.Add(new ValoresComision("$ 0.01 - $ 100,00", "$", "4,46"));
            //valoresComision.Add(new ValoresComision("$ 100,01 - $ 200,00", "$", "8,93"));
            //valoresComision.Add(new ValoresComision("$ 200,01 - $ 300,00", "$", "13,39"));
            //valoresComision.Add(new ValoresComision("$ 300,01 - $ 500,00", "$", "22,32"));
            //valoresComision.Add(new ValoresComision("$ 500,01 - $ 700,00", "$", "26,79"));
            //valoresComision.Add(new ValoresComision("$ 700,01 - $ 1.000,00", "$", "35,71"));
            //valoresComision.Add(new ValoresComision("$ 1.000,01 - $ 1.200,00", "$", "44,64"));
            //valoresComision.Add(new ValoresComision("$ 1.200,01 - $ 1.500,00", "$", "49,11"));
            //valoresComision.Add(new ValoresComision("$ 1.500,01 - $ 2.000,00", "$", "58,04"));
            //valoresComision.Add(new ValoresComision("$ 2.000,01 - $ 2.500,00", "$", "66,96"));
            //valoresComision.Add(new ValoresComision("$ 2.500,01 - $ 3.000,00", "$", "71,43"));
            //valoresComision.Add(new ValoresComision("$ 3.000,01 - $ 3.500,00", "$", "98,21"));
            //valoresComision.Add(new ValoresComision("$ 3.500,01 - $ 999.999.999,00", "$", "125,00"));

            //---Nueva version se lee desde BD
            var recursosTC = new RecursosTarjetasCredito();
            DataSet dsComisiones = recursosTC.getCostosAvancesTC(out sError);

            if (dsComisiones != null & sError.Length == 0)
            {
                valoresComision = new List<ValoresComision>();

                for (int i = 0; i < dsComisiones.Tables[0].Rows.Count; i++)
                {
                    //valoresComision.Add(new ValoresComision("$ 0.01 - $ 100,00", "$", "4,46"));
                    string vminimo = Convert.ToDouble(dsComisiones.Tables[0].Rows[i]["VALOR_MINIMO"].ToString()).ToString("###,##0.00");
                    string vmaximo = Convert.ToDouble(dsComisiones.Tables[0].Rows[i]["VALOR_MAXIMO"].ToString()).ToString("###,##0.00");
                    string costo = Convert.ToDouble(dsComisiones.Tables[0].Rows[i]["COSTO"].ToString()).ToString("###,##0.00");
                    valoresComision.Add(new ValoresComision("$ " + vminimo + " - $ " + vmaximo, "$", costo));
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL: CONSULTA COSTOS AVANCES TC",
                    Mensaje = "ERROR: CONSULTA COSTOS AVANCES TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar los costos de Avances.";
                respt.sRespuesta.TipoError = "ERROR CONSULTA COSTOS AVANCES TC";
                return respt;
            }

            data = new DataTablaComisionAvances
            {
                tituloHeaderRow1 = "Avances de efectivo con Tarjeta de Crédito",
                tituloHeaderRow21 = "Servicio",
                tituloHeaderRow22 = "Rango",
                tituloHeaderRow23 = "Valor",
                nombreServicio = "App/Web",
                valores = valoresComision
            };

            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.DescripcionError = "Información Correcta.";
            respt.sRespuesta.TipoError = "OK DATA";
            respt.sPayload = data;
            return respt;

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION WS_GENERAL: OBTENER DATA COMISION AVANCES TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE OBTENER DATA COMISION AVANCES TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al consultar las comisiones de Avances.";
            respt.sRespuesta.TipoError = "EXCEPTION: CONSULTA COMISIONES ATC";
            return respt;
        }
    }

    public clsRespuestasJSON<string> GenerarEstadoCuentaTC(string aniomes, string anio, string mes, string cedula)
    {
        clsRespuestasJSON<string> respt = new clsRespuestasJSON<string>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec("100");
        if (credenciales == null)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL : CONSULTA ESTADO CUENTA TC",
                Mensaje = "CREDENCIALES DE NEXTCLOUD",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "ERROR AL OBTENER CREDENCIALES SERVIDOR DE ARCHIVOS - ESTADO CUENTA TC"
            });

            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "ERROR CREDENCIALES";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error consultar el Estado de Cuenta";
            return respt;
        }


        string sErrorWS;
        string NOMBREARCHIVO = aniomes + "_" + cedula + "_232027" + ".pdf";
        string URLPATH = credenciales.URL + anio + "/" + getNombreMes(int.Parse(mes)) + "/" + NOMBREARCHIVO;

        clsWSEstadosCuentaTC estadoCta = new clsWSEstadosCuentaTC();
        var documento = estadoCta.ConsultaMetodoGet(URLPATH, credenciales.Usuario, credenciales.Clave, out sErrorWS);
        if (documento == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "ERROR";
            respt.sRespuesta.DescripcionError = sErrorWS;
            return respt;
        }
        else
        {
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.DescripcionError = "Documento obtenido correctamenta";
            respt.sPayload = documento;
            return respt;
        }
    }

    public clsRespuestasJSON<MesesConsultaEstadoCtaTC> ListarFechasConsultaEstadoCtaTC()
    {
        clsRespuestasJSON<MesesConsultaEstadoCtaTC> respt = new clsRespuestasJSON<MesesConsultaEstadoCtaTC>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        MesesConsultaEstadoCtaTC fechasConsulta;
        List<MesesConsulta> listaFechas = new List<MesesConsulta>();

        // ***Se obtiene parametro de Limite de Consulta
        string parametroLimitConsulta = "MAXCONSULTAMESDESC";
        var recursosParametroSistema = new RecursosParametrosSistema();
        var psistema = recursosParametroSistema.getParametroSistema(parametroLimitConsulta, "1", codProducto);

        if (psistema == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.TipoError = "ERROR";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el parametro " + parametroLimitConsulta;
            return respt;
        }
        int limitMounthDesc = int.Parse(psistema.sValorNumero);

        try
        {
            listaFechas = GetListMesesPorParametro(limitMounthDesc);
            if (listaFechas == null)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ERROR";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de fechas de consulta.";
                return respt;
            }
            else
            {
                if (listaFechas.Count > 0)
                {
                    fechasConsulta = new MesesConsultaEstadoCtaTC
                    {
                        fechasConsulta = listaFechas
                    };
                    respt.sRespuesta.CodigoError = "0";
                    respt.sRespuesta.TipoError = "OK";
                    respt.sRespuesta.DescripcionError = "Se obtiene la información correctamente.";
                    respt.sPayload = fechasConsulta;
                    return respt;
                }
                else
                {
                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.TipoError = "NO DATA";
                    respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                    return respt;
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION WS_GENERAL: CONSULTA FECHAS DE CONSULTA",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE OBTENER EL LISTADO DE FECHAS DE CONSULTA ESTADO DE CUENTA",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al momento de obtener el listado de fechas de consulta.";
            respt.sRespuesta.TipoError = "EXCEPTION : LISTAR FECHAS DE CONSULTA ESTADO DE CUENTA TC";
            return respt;
        }
    }

    protected List<MesesConsulta> GetListMesesPorParametro(int limitMounthDesc)
    {
        try
        {
            List<MesesConsulta> fechas = new List<MesesConsulta>();
            DateTime currentDate = DateTime.Now;

            for (int i = 0; i < limitMounthDesc; i++)
            {
                DateTime targetDate = currentDate.AddMonths(-i);
                int year = targetDate.Year;
                int month = targetDate.Month;

                DateTime firstDayMounth = new DateTime(year, month, 1);
                DateTime lastDayMonthAux = firstDayMounth.AddMonths(1).AddDays(-1);

                MesesConsulta mes = new MesesConsulta()
                {
                    Id = year.ToString().Substring(2) + formatNumber(month),
                    Name = getNombreMes(month) + " " + year,
                    Year = year.ToString(),
                    Mounth = formatNumber(month),
                    FInicial = firstDayMounth.ToString("dd/MM/yyyy"),
                    FFinal = lastDayMonthAux.ToString("dd/MM/yyyy")
                };

                fechas.Add(mes);
            }

            return fechas;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION WS_GENERAL: GENERA FECHAS DE CONSULTA",
                Mensaje = "HA OCURRIDO UN ERROR AL GENERAR LAS FECHAS DE CONSULTA PARA ESTADO DE CUENTA TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }

    protected string formatNumber(int mes)
    {
        string convert = "";

        if (mes <= 9)
        {
            convert = "0" + mes;
        }
        else
        {
            convert = mes.ToString();
        }

        return convert;
    }

    protected string getNombreMes(int mes)
    {
        string nombreMes = "";

        switch (mes)
        {

            case 1:
                nombreMes = "ENERO";
                break;

            case 2:
                nombreMes = "FEBRERO";
                break;

            case 3:
                nombreMes = "MARZO";
                break;

            case 4:
                nombreMes = "ABRIL";
                break;

            case 5:
                nombreMes = "MAYO";
                break;

            case 6:
                nombreMes = "JUNIO";
                break;

            case 7:
                nombreMes = "JULIO";
                break;

            case 8:
                nombreMes = "AGOSTO";
                break;

            case 9:
                nombreMes = "SEPTIEMBRE";
                break;

            case 10:
                nombreMes = "OCTUBRE";
                break;

            case 11:
                nombreMes = "NOVIEMBRE";
                break;

            case 12:
                nombreMes = "DICIEMBRE";
                break;

            default:
                nombreMes = "NO DEFINIDO";
                break;
        }

        return nombreMes;
    }

    public clsRespuestasJSON<List<Pais>> ListarPaises()
    {
        clsRespuestasJSON<List<Pais>> respt = new clsRespuestasJSON<List<Pais>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        List<Pais> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoPaises(out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<Pais>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Pais pais = new Pais();
                            pais.Codigo = ds.Tables[0].Rows[i]["CODIGO_PAIS"].ToString();
                            pais.Nombre = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().ToString();
                            pais.Estado = ds.Tables[0].Rows[i]["ESTADO"].ToString();
                            pais.Nacionalidad = ds.Tables[0].Rows[i]["NACIONALIDAD"].ToString();
                            pais.CodPaisCaptec = ds.Tables[0].Rows[i]["CODIGO_PAIS_CAPTEC"].ToString();
                            pais.CodNacionalidadCaptec = ds.Tables[0].Rows[i]["CODIGO_NACIONALIDAD_CAPTEC"].ToString().ToString();
                            lista.Add(pais);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO DE PAISES",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el listado de Paises";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO DE PAISES",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el listado de Paises";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION WS_GENERAL: CONSULTA PAISES",
                Mensaje = "HA OCURRIDO UN ERROR AL OBTENER EL LISTADO DE PAISES",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.TipoError = "ERROR";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el listado de Paises";
            return respt;
        }

    }

    /**
     * Metodo que consulta el estado de la/las tarjetas que posee el Socio
     */
    public clsRespuestasJSON<List<clsTarjetasActivasPagos>> ConsultaEstadoTCCaptec(string cedula, string codigoSocio)
    {
        clsRespuestasJSON<List<clsTarjetasActivasPagos>> respt = new clsRespuestasJSON<List<clsTarjetasActivasPagos>>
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
            var recursosTC = new RecursosTarjetasCredito();

            List<clsTarjetasActivasPagos> tarjetas = recursosCaptec.ConsultaTarjetasActivasServicePagos(cedula, codigoSocio);

            if (tarjetas == null)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR CONSULTA: OBTENER ESTADO DE LAS TARJETAS DEL SOCIO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar el estado de las Tarjetas de Crédito";
                respt.sRespuesta.TipoError = "ERROR CONSULTA";
                return respt;
            }
            else
            {
                respt.sRespuesta.CodigoError = "0";
                respt.sRespuesta.TipoError = "OK";
                respt.sRespuesta.DescripcionError = "OK DATA";
                respt.sPayload = tarjetas;
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: CONSULTA ESTADO TC",
                Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR EL ESTADO DE LA TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.TipoError = "ERROR";
            respt.sRespuesta.DescripcionError = "Excpetion: Ha ocurrido un error al consultar el estado de las Tarjetas de Crédito.";
            return respt;
        }
    }

    public clsRespuestasJSON validacionFechaExp(string codigoSocio, string mesExpTC, string anioExpTC, string idTarjeta)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        var recursosTC = new RecursosTarjetasCredito();

        try
        {
            var fechaExpiracionTC = recursosTC.getFechaExpiracionTC(codigoSocio, codEmpresa, idTarjeta);
            if (fechaExpiracionTC == null)
            {
                respt.CodigoError = "1";
                respt.TipoError = "FECHA EXPIRACION TC";
                respt.DescripcionError = "Ha ocurrido un error al consultar información de la Tarjeta.";
                return respt;
            }
            else
            {
                int mesExpTCAux = int.Parse(mesExpTC);
                int anioExpTCAux = int.Parse(anioExpTC);

                if (mesExpTCAux != fechaExpiracionTC.mesExpira || anioExpTCAux != fechaExpiracionTC.anioExpira)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "Verifique la Información Ingresada";
                    respt.TipoError = "VALIDACION FEXPIRACION_TC";
                    return respt;
                }
                else
                {
                    respt.CodigoError = "0";
                    respt.TipoError = "FECHA EXPIRACION TC";
                    respt.DescripcionError = "OK";
                    return respt;
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: VALIDACIONES TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE VALIDAR LA FECHA DE EXPIRACION DE LA TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.CodigoError = "3";
            respt.DescripcionError = "Ha ocurrido un error al momento de validar la información de la Tarjeta de Crédito.";
            respt.TipoError = "EXCEPTION : VALIDACIONES AVANCES_TC";
            return respt;
        }
    }

    public clsRespuestasJSON<List<string>> ObtieneEstadoDiferidos(string codigoSocio, List<ListadoDiferidos> listado)
    {
        throw new NotImplementedException();
    }

    public clsRespuestasJSON<List<FechasPago>> ObtienesFechasPagoTC(string plazo)
    {
        var recursos = new RecursosTarjetasCredito();
        return recursos.getFechasPagosTC(int.Parse(plazo));
    }

    public clsRespuestasJSON<string> ReversarAvance(string codigoSocio, string idTarjeta, string numeroAutorizacion, int canal, string terminal)
    {
        var recursos = new RecursosAvancesTC();
        return recursos.ProcesarReversoAvance(codigoSocio, idTarjeta, numeroAutorizacion, canal, terminal);
    }

    public clsRespuestasJSON<List<MovimientosCicloDiferir>> ConsultaMovimientosCicloDiferir(string codigoSocio, string cedula)
    {
        var recursos = new RecursosDiferidosTC();
        return recursos.ConsultaMovimientosDiferir(codigoSocio, cedula);
    }

    //--Para decodificar caracteres HTML
    public string DecodeHtmlString(string input)
    {
        return HttpUtility.HtmlDecode(input);
    }

    public string GetDescripcionMovimientoTC(string descripcion)
    {
        string word = "ND";
        try
        {
            string wordOriginal = descripcion;
            char[] delimiterChars = { '-' };
            string[] words = descripcion.Split(delimiterChars);

            if (wordOriginal.ToUpper().Contains("NINGUNA"))
            {
                if (words[0].Trim().ToUpper().Equals("NINGUNA"))
                {
                    word = words[1].Trim();
                }
                else if (words[1].Trim().ToUpper().Equals("NINGUNA"))
                {
                    word = words[0].Trim();
                }
            }
            else if (wordOriginal.ToUpper().Contains("NOTAS DE DEBITOS"))
            {
                if (words[0].Trim().ToUpper().Equals("NOTAS DE DEBITOS"))
                {
                    word = words[1].Trim();
                }
                else if (words[1].Trim().ToUpper().Equals("NOTAS DE DEBITOS"))
                {
                    word = words[0].Trim();
                }
            }
            else if (wordOriginal.ToUpper().Contains("NOTAS DE CREDITO"))
            {
                if (words[0].Trim().ToUpper().Equals("NOTAS DE CREDITO"))
                {
                    word = words[1].Trim();
                }
                else if (words[1].Trim().ToUpper().Equals("NOTAS DE CREDITO"))
                {
                    word = words[0].Trim();
                }
            }
            else
            {
                word = wordOriginal.Trim().ToUpper();
            }
        }
        catch (Exception ex)
        {
            log.Info(String.Format("EXCEPTION: OBTENER DESCRIPCION MOVIMIENTO TC {0} \n", ex.ToString()));
            word = "ERROR DESCRIPCION";
        }

        return word;
    }

    public clsRespuestasJSON<List<PlazoDiferido>> ObtienePlazosDiferidos(string monto, string modulo)
    {
        var recursosDiferidos = new RecursosDiferidosTC();
        return recursosDiferidos.ObtienePlazosDiferidosPorMonto(monto, modulo);
    }

    public clsRespuestasJSON ActualizaMovimientoCiclo(string codigoSocio, string idTarjeta, List<MovimientosCicloDiferir> lista)
    {
        var recursosDiferidos = new RecursosDiferidosTC();
        return recursosDiferidos.ActualizaMovimientoCiclo(codigoSocio, idTarjeta, lista);
    }
}