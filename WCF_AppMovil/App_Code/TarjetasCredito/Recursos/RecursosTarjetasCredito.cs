using CapaCorreos;
using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosTarjetasCredito
/// </summary>
public class RecursosTarjetasCredito : RecursosBaseService
{
    public RecursosTarjetasCredito() : base() { }

    string sEtiqueta, sCodeError;
    const string codEmpresa = "1";
    const string codCanal = "1"; //Para consultar Parametros del Sistema
    const string codProducto = "101";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    RecursosCaptec recursosCaptec = new RecursosCaptec();

    public clsRespuestasJSON<string> ObtenerContrato(string codigoLugar, string tipoDireccion, long codigoSocio)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string contrato = tc.GenerarContratoTC(codigoLugar, tipoDireccion, codigoSocio, out sPVError, out sError);

            if (sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de obtener el contrato.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO TARJETA DE CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO TARJETA DE CREDITO",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sPayload = contrato;
            respuesta.sRespuesta.TipoError = "CONTRATO DE EMISIÓN Y USO DE LA TARJETA DE CRÉDITO COOPERATIVA CREA MASTERCARD";
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de generar el contrato.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CONTRATO TARJETA DE CREDITO"
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    /// <summary>
    /// CONSULTA SALDOS DE LA TC EN CAPTEC
    /// </summary>
    /// <param name="sIDTarjeta"></param>
    /// <returns>clsSaldosTarjetCredito</returns>
    public clsSaldosTarjetCredito ConsultarSaldosTarjetas(string sIDTarjeta, string codigoSocio, string ctaAhorro)
    {
        string Respuestas;
        string sMensajeError, sEtiqueta;
        string sError = "";
        string cedula;
        CtaAhorroVinculadoTC cuentaOrigenTC = new CtaAhorroVinculadoTC();

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_CAPTEC : CONSULTA SALDOS TC",
                Mensaje = "No se pudieron obtener las credenciales de CAPTEC.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "CREDENCIALES CAPTEC"
            });
            return null;
        }

        //--Consulta saldos de la cta de Ahorro vinculado a la TC
        var datosConexionBD = DatosConexionBD;
        clsProcedimientosServiciosTC procedureServiciosTC = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        DataSet dsCtaAhorro = procedureServiciosTC.CargarDatosSql(string.Format(SqlTC.SQL_SALDO_CTA_AHORRO, codigoSocio, ctaAhorro), out sError);
        if (sError.Length == 0)
        {
            //Cuentas Origen
            if (dsCtaAhorro.Tables[0].Rows.Count > 0)
            {
                cuentaOrigenTC = new CtaAhorroVinculadoTC
                {
                    NumeroCuenta = dsCtaAhorro.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(),
                    Descripcion = dsCtaAhorro.Tables[0].Rows[0]["DESCRIPCION"].ToString(),
                    SaldoDisponible = Convert.ToDouble(dsCtaAhorro.Tables[0].Rows[0]["CUEN_SALDO_DISP"].ToString()),
                    CodigoProducto = dsCtaAhorro.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString(),
                    CodigoMoneda = dsCtaAhorro.Tables[0].Rows[0]["CODIGO_MONEDA"].ToString(),
                    CodigoEmpresa = dsCtaAhorro.Tables[0].Rows[0]["CODIGO_EMPRESA"].ToString(),
                    Moneda = dsCtaAhorro.Tables[0].Rows[0]["MONEDA"].ToString(),
                    CodigoConcepto = dsCtaAhorro.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString(),
                    CodigoTransaccion = dsCtaAhorro.Tables[0].Rows[0]["CODIGO_TRANSACCION"].ToString()
                };
            }
        }
        else
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio,
                Forma = "RECURSOS TC : CONSULTA SALDOS CTA AHORRO",
                Mensaje = "ERROR : CONSULTA SALDO CUENTA DE AHORRO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
        }

        //--Consulta cedula Socio
        clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        string sql = @"SELECT
                        p.numero_identificacion cedula
                    FROM
                        vimacoop.pers_personas           p
                        LEFT JOIN vimacoop.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                    WHERE
                        p.codigo_persona = {0}";
        DataSet dsCedula = tc.CargarDatosSql(string.Format(sql, codigoSocio), out sError);
        clsTarjetasActivasPagos datosTarjeta = new clsTarjetasActivasPagos();
        if (sError.Length != 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio,
                Forma = "RECURSOS TC : CONSULTA CEDULA SOCIO",
                Mensaje = "ERROR : CONSULTA CEDULA SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            return null;
        }
        else
        {
            cedula = dsCedula.Tables[0].Rows[0]["CEDULA"].ToString();
            if (cedula == null)
                return null;

            datosTarjeta = this.ConsultaTarjetaActivaCaptec(cedula, codigoSocio);
        }

        try
        {
            log.Info(clsConsumeWSCaptec.LogRequest(codigoSocio, "ConsultaSaldo", "tarjeta", sIDTarjeta, ""));
            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_pago_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaSaldo", "tarjeta", sIDTarjeta,
                                                     out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                if (words.Length != 1)
                {
                    //creating an object of NumberFormatInfo
                    NumberFormatInfo provider = new NumberFormatInfo();
                    provider.NumberDecimalSeparator = ".";
                    provider.NumberGroupSeparator = ",";

                    string fechaCorte = this.ObtieneFechaCorte();
                    if (fechaCorte == null)
                    {
                        return null;
                    }
                    log.Info(clsConsumeWSCaptec.LogResponse(codigoSocio, "ConsultaSaldo", "tarjeta", Respuestas, sMensajeError));

                    //words[11]: Saldo anterior
                    //words[12]: Pagos
                    //words[13]: Créditos

                    double valorPendientePagoAux = Convert.ToDouble(words[11], provider) - (Convert.ToDouble(words[12], provider) + Convert.ToDouble(words[13], provider));
                    double valorPendientePago;

                    //--Se valida si el Saldo pendiente a pagar es negativo se iguala a 0. 
                    if (valorPendientePagoAux < 0)
                        valorPendientePago = 0.0;
                    else
                        valorPendientePago = valorPendientePagoAux;

                    return new clsSaldosTarjetCredito
                    {
                        idTarjeta = words[0],
                        nombreSocio = words[1],
                        saldoTotalCuota = words[2],
                        saldoMinimo = words[3],
                        estadoPlastico = words[4],
                        saldoTotal = words[5],
                        fechaTopePago = Convert.ToDateTime(words[6]).ToString("dd/MM/yyyy"),
                        cupoAsignado = words[7],
                        saldoDiferido = words[8],
                        autorizaciones = words[9],
                        cupoDisponible = words[10],
                        cupoUtilizado = (Convert.ToDouble(words[5], provider) + Convert.ToDouble(words[9], provider)).ToString().Replace(",", "."),
                        fechaCorte = fechaCorte,
                        numTarjetaEnmascarada = datosTarjeta.numTarjetaEnmascarada,
                        saldoAnterior = words[11],
                        pagos = words[12],
                        creditos = words[13],
                        valorPendientePago = Convert.ToString(valorPendientePago).Replace(",", "."),
                        ctaAhorro = cuentaOrigenTC,
                        pagosVencidos = words[14],
                        diasMora = words[15]
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC - WS_CAPTEC : CONSULTA SALDOS TC",
                        Mensaje = "RESPUESTA WS_CAPTEC CONSULTAS SALDOS TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC - WS_CAPTEC : CONSULTA SALDOS TC",
                    Mensaje = "Error la consultar el Saldo de la Tarjeta de Crédito",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "WS_CAPTEC : CONSULTA SALDOS TC",
                Mensaje = "Excepcion: Obtener saldos Tarjeta de Crédito",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public string ObtieneFechaCorte()
    {
        string idParametroSistema = "DIACORTE";
        string codigoProducto = "101";
        string fechaCorte = "";

        DateTime fechaActual = DateTime.Now;
        int diaActual = fechaActual.Day;
        try
        {
            var datosConexionBD = DatosConexionBD;
            /*clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.ConsultaParemetrizacionTC(idParametroSistema, "1", "1", codigoProducto, out sPVError, out sError); ;

            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    int diaCorte = int.Parse(ds.Tables[0].Rows[0]["VNUMERO"].ToString());
                    string formatDiaCorte = getFormatNumber(diaCorte);


                    //Asi obtenemos el primer dia del mes actual
                    DateTime firstDayMounth = new DateTime(fechaActual.Year, fechaActual.Month, 1);
                    DateTime lastDayMonthAux = new DateTime(fechaActual.Year, fechaActual.Month, 1).AddMonths(1).AddDays(-1);
                    DateTime nextMounthAux = new DateTime(fechaActual.Year, fechaActual.Month, 1).AddMonths(1);

                    int nextmount = int.Parse(nextMounthAux.ToString("MM"));
                    int lasDayMounth = int.Parse(lastDayMonthAux.ToString("dd"));

                    int mes = 0;
                    string formatMesActual;
                    // ***Se valida la fecha de Corte
                    if (fechaActual.Month == nextmount)
                    {
                        mes = fechaActual.Month + 1;
                        formatMesActual = getFormatNumber(mes);
                        fechaCorte = formatDiaCorte + "/" + formatMesActual + "/" + fechaActual.Year;
                    }
                    else
                    {
                        fechaCorte = formatDiaCorte + "/" + getFormatNumber(fechaActual.Month) + "/" + fechaActual.Year;
                    }
                    return fechaCorte;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RECURSOS TC : CONSULTA PARAMETRO DEL SISTEMA",
                        Mensaje = "No se encontro parametro del sistema para el PRODUCTO: " + codigoProducto + " - ID PARAMETRO: " + idParametroSistema,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "PARAMETRO NO ENCONTRADO"
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS TC : CONSULTA PARAMETRO DEL SISTEMA",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }*/

            //---Se obtiene fechas de corte: PARAMETRIZACION DB
            clsProcedimientosServiciosTC procServices = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCicloFacturacion = procServices.ObtieneCicloFacturacion(fechaActual.Year.ToString(), fechaActual.Month.ToString(), out sError);

            if (sError.Length > 0)
            {
                log.Error("sError Ciclo Facturacion: " + sError + "\n");
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RECURSOS TC : FECHAS CICLO FACTURACION TC",
                    Mensaje = "Ha ocurrido un error al consultar las fechas de ciclo facturacion",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }

            int diaCorte = int.Parse(dsCicloFacturacion.Tables[0].Rows[0]["TCIC_DIACORTE"].ToString());
            //fechaCorte = dsCicloFacturacion.Tables[0].Rows[0]["TCIC_FECHACORTE"].ToString();
            fechaCorte = getFormatNumber(diaCorte) + "/" + getFormatNumber(fechaActual.Month) + "/" + fechaActual.Year;

            return fechaCorte;

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION RECURSOS TC : CONSULTA PARAMETRO DIACORTE",
                Mensaje = "Exception : Ha ocurrido un problema al obtener la parametrización del sistema.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public string getFormatNumber(int dato)
    {
        string formatDato = "";
        if (dato <= 9)
        {
            formatDato = "0" + dato.ToString();
        }
        else
        {
            formatDato = dato.ToString();
        }
        return formatDato;
    }

    public clsDatosTarjetaActiva ConsultaDatosTarjetaActivaSocio(string codigoEmpresa, string idTarjeta, string codigoSocio = "0")
    {
        log.Info(String.Format("SOCIO: {0} |MENSAJE: CONSULTA DATOS TC ACTIVA LOCAL. |ID_TARJETA: {1} \n", codigoSocio, idTarjeta));
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = (new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ConsultaDatosTCActiva(codigoEmpresa, idTarjeta, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return new clsDatosTarjetaActiva
                    {
                        codigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(),
                        codigoCliente = ds.Tables[0].Rows[0]["CODIGO_CLIENTE"].ToString(),
                        nombrePlastico = ds.Tables[0].Rows[0]["NOMBRE_PLASTICO"].ToString(),
                        cupo = ds.Tables[0].Rows[0]["CUPO"].ToString(),
                        codigoModoDebito = ds.Tables[0].Rows[0]["CODIGO_MODO_DEBITO"].ToString(),
                        formaPago = ds.Tables[0].Rows[0]["FORMA_PAGO"].ToString(),
                        ctaDebito = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(),
                        celular = ds.Tables[0].Rows[0]["CELULAR"].ToString(),
                        email = ds.Tables[0].Rows[0]["EMAIL"].ToString(),
                        nombresCompletos = ds.Tables[0].Rows[0]["NOMBRESOCIO"].ToString(),
                        nombreNotificacionMari = ds.Tables[0].Rows[0]["NOMNOTIFICACIONMARI"].ToString(),
                        cedula = ds.Tables[0].Rows[0]["CEDULA"].ToString()
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC : DATOS_TARJETA",
                        Mensaje = "No se encontraron resultados",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "NO DATA : DATOS_TARJETA"
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC : DATOS_TARJETA",
                    Mensaje = "Error al obtener Datos de la Tarjeta de Crédito",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION RECURSOS TC : DATOS_TARJETA",
                Mensaje = "Exception : Ha ocurrido un problema al obtener los Datos de la Tarjeta de Crédito.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public DataSet getCostosAvancesTC(out string sError)
    {
        DataSet ds = null;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ds = tc.CargarDatosSql("SELECT * FROM tc_costos_avances_tarjetas ORDER BY codigo_costo", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count == 0)
                {
                    sError = "No se encontraron resultados de los Costos de Avances de Tarjeta de Crédito";
                }
            }
            return ds;
        }
        catch (Exception ex)
        {
            sError = "EXCEPTION OBTIENE COSTOS AVANCES...:" + ex.ToString();
            return ds;
        }
    }

    public string getComisionAvanceTC(double avance)
    {
        string comision = "0";

        DataSet dsComisiones = this.getCostosAvancesTC(out sError);
        if (dsComisiones != null & sError.Length == 0)
        {
            for (int i = 0; i < dsComisiones.Tables[0].Rows.Count; i++)
            {
                double vminimo = Convert.ToDouble(dsComisiones.Tables[0].Rows[i]["VALOR_MINIMO"].ToString());
                double vmaximo = Convert.ToDouble(dsComisiones.Tables[0].Rows[i]["VALOR_MAXIMO"].ToString());

                if (avance >= vminimo && avance <= vmaximo)
                {
                    comision = dsComisiones.Tables[0].Rows[i]["COSTO"].ToString().Replace(",", ".");
                }
            }
        }
        return comision;
    }

    public clsDatosSocioEquifax ConsultaDatosSocioEquifax(string cedula, string codigoSocio)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.ConsultaDatosSocioEquifax(cedula, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return new clsDatosSocioEquifax
                    {
                        idConsulta = ds.Tables[0].Rows[0]["ID_CODIGO_CONSULTA"].ToString(),
                        numeroIdConsultada = ds.Tables[0].Rows[0]["NUMERO_ID_CONSULTADA"].ToString(),
                        tipoIdentificacion = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString(),
                        esSocio = ds.Tables[0].Rows[0]["ES_SOCIO"].ToString(),
                        fechaConsulta = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy"),
                        codigoCanal = ds.Tables[0].Rows[0]["CODIGO_CANAL"].ToString(),
                        canal = ds.Tables[0].Rows[0]["CANAL"].ToString(),
                        resultadoEvaluacion = int.Parse(ds.Tables[0].Rows[0]["RESULTADOEVALUACION"].ToString()),
                        modelo = ds.Tables[0].Rows[0]["MODELO"].ToString(),
                        segmentacion = ds.Tables[0].Rows[0]["SEGMENTACION"].ToString(),
                        tipoProducto = ds.Tables[0].Rows[0]["TIPODEPRODUCTO"].ToString(),
                        capacidadPago = ds.Tables[0].Rows[0]["CAPACIDADDEPAGO"].ToString(),
                        cupoAprobado = ds.Tables[0].Rows[0]["CUPOAPROBADO"].ToString(),
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSO TC : DATOS_SOCIO_EQUIFAX",
                        Mensaje = "NO DATA : DATOS_SOCIO_EQUIFAX",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "No se encontraron resultados"
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC : DATOS_SOCIO_EQUIFAX",
                    Mensaje = "ERROR BASE DATOS : DATOS_SOCIO_EQUIFAX",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : DATOS_SOCIO_EQUIFAX",
                Mensaje = "Exception : Ha ocurrido un problema al obtener los Datos del Socio.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public clsRespuestasJSON<List<ValidacionesPresolicitudTC>> getValidacionesPresolicitudTC(string codigoSocio, string codigoEmpresa)
    {
        clsRespuestasJSON<List<ValidacionesPresolicitudTC>> respt = new clsRespuestasJSON<List<ValidacionesPresolicitudTC>>
        {
            sPayload = null,
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = ""
            }
        };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.ConsultaValidacionesPresolicitudTC(codigoSocio, codigoEmpresa, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<ValidacionesPresolicitudTC> listValidaciones = new List<ValidacionesPresolicitudTC>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["MENSAJE"].ToString().Length > 0)
                            {
                                ValidacionesPresolicitudTC faux = new ValidacionesPresolicitudTC();
                                faux.id = ds.Tables[0].Rows[i]["ID"].ToString();
                                faux.mensaje = ds.Tables[0].Rows[i]["MENSAJE"].ToString();
                                listValidaciones.Add(faux);
                            }
                        }

                        respt.sPayload = listValidaciones;
                        return respt;
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "RECURSOS TC : VALIDACIONES PRESOLICITUD TC",
                            Mensaje = "NO SE OBTUVIERON RESULTADOS DE VALIDACIONES PRESOLICITUD TC",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = "NO_DATA"
                        });
                        sCodeError = "EMPTY";
                        return null;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC : VALIDACIONES PRESOLICITUD TC",
                        Mensaje = "ERROR BASE DATOS : AL CONSULTAR LAS VALIDACIONES PRESOLICITUD TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.TipoError = "ERROR";
                    respt.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al obtener los Requisitos para solicitar una Tarjeta de Crédito.";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC : VALIDACIONES PRESOLICITUD TC",
                    Mensaje = "ERROR : AL CONSULTAR LAS VALIDACIONES PRESOLICITUD TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ERROR";
                respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al obtener los Requisitos para solicitar una Tarjeta de Crédito.";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : VALIDACIONES PRESOLICITUD TC",
                Mensaje = "EXCEPTION : HA OCURRIDO UN ERROR AL OBTENER LAS VALIDACIONES DE LA PRESOLICITUD TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.TipoError = "ERROR";
            respt.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al obtener los Requisitos para solicitar una Tarjeta de Crédito.";
            return respt;
        }
    }

    //--DATOS FLUJO DE CAJA
    public DataSet infoFinancieraSocio(string codigoSocio, string codigoEmpresa)
    {
        DataSet dsInfoSocio = null;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.datosSocioSolicitud(codigoEmpresa, codigoSocio, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[2].Rows.Count > 0 && ds.Tables[3].Rows.Count > 0)
                {
                    dsInfoSocio = new DataSet();

                    //--INFO FINANCIERA TC
                    DataTable dt = new DataTable("infofinancieraTC");
                    dsInfoSocio.Tables.Add(dt);

                    //--INGRESOS
                    DataTable dtI = new DataTable("ingresosTC");
                    dtI.Columns.Add("Pv_Cue_Codigo");
                    dtI.Columns.Add("Pv_Cue_Descripcion");
                    dtI.Columns.Add("Pn_Valor");
                    dtI.Columns.Add("Pv_Observacion");

                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        if (ds.Tables[2].Rows[i]["codigo"].ToString() != "4.02")
                        {
                            DataRow dw = dtI.NewRow();

                            dw["Pv_Cue_Codigo"] = ds.Tables[2].Rows[i]["codigo"].ToString();
                            dw["Pv_Cue_Descripcion"] = ds.Tables[2].Rows[i]["descripcion"].ToString();
                            dw["Pn_Valor"] = ds.Tables[2].Rows[i]["valor"].ToString();
                            dw["Pv_Observacion"] = ds.Tables[2].Rows[i]["observacion"].ToString();

                            dtI.Rows.Add(dw);
                        }
                    }
                    dsInfoSocio.Tables.Add(dtI);

                    //--EGRESOS
                    DataTable dtE = new DataTable("egresosTC");
                    dtE.Columns.Add("Pv_Cue_Codigo");
                    dtE.Columns.Add("Pv_Cue_Descripcion");
                    dtE.Columns.Add("Pn_Valor");
                    dtE.Columns.Add("Pv_Observacion");
                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        DataRow dw = dtE.NewRow();

                        dw["Pv_Cue_Codigo"] = ds.Tables[3].Rows[i]["codigo"].ToString();
                        dw["Pv_Cue_Descripcion"] = ds.Tables[3].Rows[i]["descripcion"].ToString();
                        dw["Pn_Valor"] = ds.Tables[3].Rows[i]["valor"].ToString();
                        dw["Pv_Observacion"] = ds.Tables[3].Rows[i]["observacion"].ToString();

                        dtE.Rows.Add(dw);
                    }
                    dsInfoSocio.Tables.Add(dtE);

                    //--ACTIVOS
                    DataTable dtA = new DataTable("activosTC");
                    dtA.Columns.Add("Pv_Cue_Codigo");
                    dtA.Columns.Add("Pv_Cue_Descripcion");
                    dtA.Columns.Add("Pn_Valor");
                    dtA.Columns.Add("Pv_Observacion");
                    for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                    {
                        DataRow dw = dtA.NewRow();

                        dw["Pv_Cue_Codigo"] = ds.Tables[4].Rows[i]["cue_codigo"].ToString();
                        dw["Pv_Cue_Descripcion"] = ds.Tables[4].Rows[i]["descripcion"].ToString();
                        dw["Pn_Valor"] = ds.Tables[4].Rows[i]["valor"].ToString();
                        dw["Pv_Observacion"] = ds.Tables[4].Rows[i]["observacion"].ToString();

                        dtA.Rows.Add(dw);
                    }
                    dsInfoSocio.Tables.Add(dtA);

                    //--PASIVOS
                    DataTable dtP = new DataTable("pasivosTC");
                    dtP.Columns.Add("Pv_Cue_Codigo");
                    dtP.Columns.Add("Pv_Cue_Descripcion");
                    dtP.Columns.Add("Pn_Valor");
                    dtP.Columns.Add("Pv_Observacion");
                    for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                    {
                        DataRow dw = dtP.NewRow();

                        dw["Pv_Cue_Codigo"] = ds.Tables[5].Rows[i]["cue_codigo"].ToString();
                        dw["Pv_Cue_Descripcion"] = ds.Tables[5].Rows[i]["descripcion"].ToString();
                        dw["Pn_Valor"] = ds.Tables[5].Rows[i]["valor"].ToString();
                        dw["Pv_Observacion"] = ds.Tables[5].Rows[i]["observacion"].ToString();

                        dtP.Rows.Add(dw);
                    }
                    dsInfoSocio.Tables.Add(dtP);

                    return dsInfoSocio;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC : INFORMACIÓN FINANCIERA DEL SOCIO",
                        Mensaje = "NO DATA : REVISAR INFORMACIÓN FLUJO CAJA DEL SOCIO",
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
                    Forma = "RECURSOS TC : INFORMACIÓN FINANCIERA DEL SOCIO",
                    Mensaje = "ERROR : AL CONSULTAR LA INFORMACIÓN FINANCIERA DEL SOCIO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : INFORMACIÓN FINANCIERA DEL SOCIO",
                Mensaje = "EXCEPTION : HA OCURRIDO UN ERROR AL OBTENER LA INFORMACIÓN FINANCIERA DEL SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public int validaSolicitudTCVigenteSocio(string codigoSocio, string codigoEmpresa)
    {
        int resp;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.ValidaSolicitudSocio(codigoSocio, codigoEmpresa, out resp, out sError);
            if (sError.Length == 0)
            {
                return resp;
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC : VALIDA SOLICITUD TC SOCIO",
                    Mensaje = "ERROR : AL CONSULTAR LA SOLICITUD TC DEL SOCIO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return -1;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : VALIDA SOLICITUD TC SOCIO",
                Mensaje = "EXCEPTION : HA OCURRIDO UN ERROR AL CONSULTAR LA SOLICITUD TC DEL SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return -1;
        }
    }

    public void sendMailSMSServiciosTC(string codigoSocio, string email, string nombreSocio, string bodyEmail, string textSMS, string CellPhone, string subject, string title)
    {
        Correos.sendEmailBackgroundTC(email, subject, title, bodyEmail, codigoSocio, CellPhone, textSMS, nombreSocio, false);
        log.Info("|SOCIO: " + codigoSocio + "|FORMA: RECURSOS TC NOTIFICACIONES EMAIL - SMS |SERVICIO.NOTIFIACION: " + subject.ToUpper() + " |BODY.EMAIL: " + bodyEmail + " |BODY.SMS: " + textSMS + "\n");
    }

    public string getNombreCanal(string codigoSocio, string codigoCanal)
    {
        string nombreCanal;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosSolicitudTC tc = new clsProcedimientosSolicitudTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.ConsultaNombreCanal(codigoCanal, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    sCodeError = "0";
                    sEtiqueta = "";
                    sMensajeError = "";
                    return nombreCanal = ds.Tables[0].Rows[0]["DESCRIPCION_CANAL"].ToString();
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC : OBTENER NOMBRE DEL CANAL",
                        Mensaje = "NO DATA",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "NO SE ENCONTRARON RESULTADOS PARA EL CODIGO_CANAL: " + codigoCanal
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC : OBTENER NOMBRE DEL CANAL",
                    Mensaje = "RECURSOS TC ERROR BASE DATOS : NOMBRE_CANAL",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : OBTENER NOMBRE CANAL",
                Mensaje = "EXCEPTION : HA OCURRIDO UN ERROR AL OBTENER EL NOMBRE DEL CANAL",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public DatosFechaExpiracionTC getFechaExpiracionTC(string codigoSocio, string codigoEmpresa, string idTarjeata)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosServiciosTC tc = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = tc.ConsultaFechaExpiracionTC(codigoSocio, codigoEmpresa, idTarjeata, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        return new DatosFechaExpiracionTC
                        {
                            codigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(),
                            idNumeroTarjeta = ds.Tables[0].Rows[0]["ID_NUMERO_TARJETA"].ToString(),
                            fechaExpira = ds.Tables[0].Rows[0]["FECHAEXPIRA"].ToString(),
                            anioExpira = int.Parse(ds.Tables[0].Rows[0]["ANIO_EXPIRA"].ToString()),
                            mesExpira = int.Parse(ds.Tables[0].Rows[0]["MES_EXPIRA"].ToString()),
                            estadoTarjeta = ds.Tables[0].Rows[0]["ESTADO_TARJETA"].ToString(),
                            estadoTarjetaDes = ds.Tables[0].Rows[0]["ESTADOSTAR_DESC"].ToString()
                        };
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "RECURSOS_TC: FECHA EXPIRACION TC",
                            Mensaje = "NO DATA: NO SE ENCONTRO RESULTADOS",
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
                        Forma = "RECURSOS_TC: FECHA EXPIRACION TC",
                        Mensaje = "ERROR CONSULTA: ERROR AL OBTENER LA FECHA DE EXPIRACION DE LA TC",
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
                    Forma = "RECURSOS_TC: FECHA EXPIRACION TC",
                    Mensaje = "ERROR BD: ERROR AL OBTENER LA FECHA DE EXPIRACION DE LA TC",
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
                Forma = "EXCEPTION : RECURSOS_TC FECHA EXPIRACION TC",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CONSULTAR LA FECHA DE EXPIRACION DE LA TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return null;
        }
    }

    public clsRespuestasJSON<string> GenerarTablaServiciosDifTC(int codigoConfig)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosServiciosTC tc = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string contrato = tc.ObtenerTablaServiciosDiferenciadosTC(codigoConfig, out sPVError, out sError);

            if (sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de obtener la Tabla de Servicios Diferenciados TC";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "TABLA DE SERVICIOS DIFERENCIADO PARA TC",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR CONSULTA";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener la Tabla de Servicios Diferenciados TC";
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "TABLA DE SERVICIOS DIFERENCIADO PARA TC",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR BD";
                respuesta.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al momento de obtener la Tabla de Servicios Diferenciados TC";
                return respuesta;
            }

            if (contrato.Length == 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "NO DATA";
                respuesta.sRespuesta.DescripcionError = "No se encontraron resultados";
                return respuesta;
            }
            else
            {
                respuesta.sPayload = contrato;
                respuesta.sRespuesta.TipoError = "Servicios con cargos diferenciado";
                respuesta.sRespuesta.DescripcionError = "Avances de efectivo con Tarjeta de Crédito";
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de obtener la Tabla de Servicios Diferenciados TC";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TABLA DE SERVICIOS DIFERENCIADO PARA TC"
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    //----Consulta Estado de la TC : PAGOS
    public clsTarjetasActivasPagos ConsultaTarjetaActivaCaptec(string cedula, string codigoSocio)
    {
        string Respuestas = "";
        string sEtiqueta;

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_CAPTEC : CONSULTA SALDOS TC",
                Mensaje = "No se pudieron obtener las credenciales de CAPTEC.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "CREDENCIALES CAPTEC"
            });
            return null;
        }

        try
        {
            int iposY = 0;
            int iposX = 0;

            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_pago_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaTarjetas", "datos", cedula,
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
                    return new clsTarjetasActivasPagos
                    {
                        idTarjeta = words[0],
                        numTarjetaEnmascarada = words[1],
                        estadoCta = words[2],
                        estadoPlastico = words[3],
                        tipoTarjeta = "MASTERCARD STANDAR"
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC - WS_CAPTEC : CONSULTA ESTADO TARJETA",
                        Mensaje = "NO SE OBTUVIERON RESULTADOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });
                    return null;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC - WS_CAPTEC : CONSULTA ESTADO TARJETA",
                    Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR ESTADO DE LA TARJETA DE CRÉDITO |--RESP.JSON : " + Respuestas + "--|",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION RECURSOS TC - WS_CAPTEC : CONSULTA ESTADO TARJETA",
                Mensaje = "ERROR AL CONSULTAR EL ESTADO DE LA TC |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public clsTarjetaActivaAvanceDiferido InfoTarjetaActivaMovimientosCaptec(string sURL, string sUsuario, string sPassword, string cedula, string codigoSocio)
    {
        string Respuestas = "";
        string sEtiqueta;
        try
        {
            int iposY = 0;
            int iposX = 0;

            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(sURL + "servicio_tarjeta_movimientos.php?wsdl", sUsuario, sPassword, "ConsultaTarjetasActivas", "tarjeta", cedula,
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
                    return new clsTarjetaActivaAvanceDiferido
                    {
                        idTarjeta = words[0],
                        numTarjetaEnmascarada = words[1],
                        estado = words[2],
                        mensajeWS = "."
                    };
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "RECURSOS TC - WS_CAPTEC : ESTADO TC MOVIMIENTOS",
                        Mensaje = "NO SE OBTUVIERON RESULTADOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });
                    return new clsTarjetaActivaAvanceDiferido
                    {
                        mensajeWS = words[0],
                    };
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "RECURSOS TC - WS_CAPTEC : ESTADO TC MOVIMIENTOS",
                    Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR ESTADO DE LA TARJETA DE CRÉDITO |--RESP.JSON : " + Respuestas + "--|",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });
                return null;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION RECURSOS TC - WS_CAPTEC : ESTADO TC MOVIMIENTOS",
                Mensaje = "ERROR AL CONSULTAR EL ESTADO DE LA TC |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return null;
        }
    }

    public List<FechasPago> getFechasPagoTC(int plazo, out string sErrors)
    {
        sErrors = "";
        var datosConexionBD = DatosConexionBD;

        int diaPago;// = 5;
        int diaCorte;// = 18;

        List<FechasPago> fechas = new List<FechasPago>();
        DateTime fechaActual = DateTime.Now;
        int year = fechaActual.Year;
        int mounth = fechaActual.Month;
        int diaActual = fechaActual.Day;
        int mounthStart = mounth;
        int yearAux = 0;
        int countAnual = int.Parse(fechaActual.Year.ToString().Substring(2));

        try
        {
            //---Se obtiene fechas de corte
            clsProcedimientosServiciosTC procServices = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCicloFacturacion = procServices.ObtieneCicloFacturacion(year.ToString(), mounth.ToString(), out sError);

            if (sError.Length > 0)
            {
                sErrors = sError;
                log.Error("sError Ciclo Facturacion: " + sError + "\n");
                return fechas;
            }

            diaCorte = int.Parse(dsCicloFacturacion.Tables[0].Rows[0]["TCIC_DIACORTE"].ToString());

            string[] fechaPagoArray = dsCicloFacturacion.Tables[0].Rows[0]["TCIC_PROXIMOPAGO"].ToString().Split('/');
            diaPago = int.Parse(fechaPagoArray[0]);

            int cont = 1;
            for (int i = 0; i < plazo; i++)
            {
                FechasPago fpago = new FechasPago();
                if (diaActual <= diaCorte)
                {
                    mounth++;
                    if (mounth == 13)
                    {
                        mounth = 1;
                        yearAux = year + 1;
                        countAnual++;
                    }

                    if (mounthStart == 12 || year != yearAux)
                    {
                        string newYear = year.ToString().Substring(0, 2) + countAnual.ToString();
                        fpago.id = cont;
                        fpago.fecha = getFormatNumber(diaPago) + "/" + getFormatNumber(mounth) + "/" + newYear;
                        fechas.Add(fpago);
                    }
                    else
                    {
                        fpago.id = cont;
                        fpago.fecha = getFormatNumber(diaPago) + "/" + getFormatNumber(mounth) + "/" + year;
                        fechas.Add(fpago);
                    }
                    mounthStart = mounth;
                }
                else
                {
                    //Si el mes es Diciembre le sumo 2 al mes y cambio de año
                    if (i == 0 && mounth >= 12)
                    {
                        mounth = 2;
                        countAnual++;

                    }
                    else if ((i == 0 && mounth < 12))
                    {
                        mounth += 2;
                    }

                    //Reseteo los meses del año
                    if (mounth > 12)
                    {
                        mounth = 1;
                        yearAux = year + 1;
                        countAnual++;
                    }

                    if (mounth == 12 || year != yearAux)
                    {
                        string newYear = year.ToString().Substring(0, 2) + countAnual.ToString();
                        fpago.id = cont;
                        fpago.fecha = getFormatNumber(diaPago) + "/" + getFormatNumber(mounth) + "/" + newYear;
                        fechas.Add(fpago);
                    }
                    else
                    {
                        fpago.id = cont;
                        fpago.fecha = getFormatNumber(diaPago) + "/" + getFormatNumber(mounth) + "/" + year;
                        fechas.Add(fpago);
                    }
                    mounth++;
                }
                cont++;
            }
        }
        catch (Exception ex)
        {
            sError = ex.ToString();
            log.Error("Exception Fechas Pago: " + ex.ToString() + "\n");
        }

        return fechas;
    }

    public clsRespuestasJSON<List<FechasPago>> getFechasPagosTC(int plazo)
    {
        List<FechasPago> fechas = new List<FechasPago>();
        clsRespuestasJSON<List<FechasPago>> response = new clsRespuestasJSON<List<FechasPago>>()
        {
            sPayload = fechas,
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Sin Errores" }
        };

        try
        {
            fechas = this.getFechasPagoTC(plazo, out sError);

            if (sError.Length > 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosTarjetasCredito.cs",
                    Mensaje = "sError: Error al obtener las fechas de pago para el plazo " + plazo,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                response.sRespuesta.CodigoError = "1";
                response.sRespuesta.TipoError = "sError";
                response.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener las fechas de pago " + plazo + ".";
            }
            else
            {
                response.sPayload = fechas;
            }

            return response;

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "RecursosTarjetasCredito.cs",
                Mensaje = "Exception: Error al obtener las fechas de pago para el plazo " + plazo,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            response.sRespuesta.CodigoError = "3";
            response.sRespuesta.TipoError = "Exception";
            response.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener las fechas de pago.";
            return response;
        }
    }

    public clsRespuestasJSON<clsSaldosTarjetCredito> ConsultaSaldosTC(string codigoSocio, string cedula)
    {
        clsRespuestasJSON<clsSaldosTarjetCredito> respt = new clsRespuestasJSON<clsSaldosTarjetCredito>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        //var tcActivaCaptec = recursosTC.getInfoTarjetaActivaCaptec(credenciales.URL, credenciales.Usuario, credenciales.Clave, cedula, codigoSocio);
        //if (tcActivaCaptec == null || tcActivaCaptec.mensajeWS.Trim() == "INGRESE DATOS VALIDOS")
        //{
        //    respt.sRespuesta.CodigoError = "1";
        //    respt.sRespuesta.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
        //    respt.sRespuesta.TipoError = "WS_CAPTEC";
        //    return respt;
        //}

        //--Consulta el numero ID de la tarjeta
        string sql = @"SELECT
							id_numero_tarjeta
						FROM
							coopcrea.tc_tarjetas_activas a
						WHERE
								a.codigo_socio = {0}
							AND estado_tarjeta IN ( 0, 4, 5, 6, 99 )
							AND codigo_empresa = 1
							AND a.secuencia_tarjeta_coop = (
								SELECT
									MAX(secuencia_tarjeta_coop)
								FROM
									coopcrea.tc_tarjetas_activas
								WHERE
										codigo_socio = a.codigo_socio
									AND codigo_empresa = 1
							)";

        string idNumTarjeta = "";
        string ctaAhorroSocio = "";

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosServiciosTC procedureTC;
            procedureTC = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsIdTC = procedureTC.CargarDatosSql(String.Format(sql, codigoSocio), out sError);

            if (sError.Length != 0)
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

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ERROR CONSULTA ID_NUMERO_TARJETA";
                respt.sRespuesta.DescripcionError = "No se puedo obtener información de la Tarjeta de Crédito.";
                return respt;
            }

            sError = String.Empty;
            procedureTC = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCtaAhorro = procedureTC.CargarDatosSql(String.Format(SqlTC.SQL_OBTIENE_CTA_AHORRO_SOCIO, codigoSocio), out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "CONSULTA SALDOS TC",
                    Mensaje = "ERROR : CONSULTA CTA AHORRO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ERROR CONSULTA CTA AHORRO";
                respt.sRespuesta.DescripcionError = "No se puedo obtener información de la Cta de Ahorro vinculada a la Tarjeta de Crédito.";
                return respt;
            }

            if (dsIdTC.Tables[0].Rows.Count == 0 || dsCtaAhorro.Tables[0].Rows.Count == 0)
            {
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ID_NUMERO_TARJETA - CTA AHORRO";
                respt.sRespuesta.DescripcionError = "No se encontró información de la Tarjeta de Crédito.";
                return respt;
            }
            else
            {
                idNumTarjeta = dsIdTC.Tables[0].Rows[0]["ID_NUMERO_TARJETA"].ToString();
                ctaAhorroSocio = dsCtaAhorro.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
            }

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : CONSULTA ID_NUMERO_TARJETA",
                Mensaje = "ERROR AL CONSULTAR ID_NUMERO_TARJETA",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener información de la Tarjeta de Crédito.";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTA ID_NUMERO_TARJETA";
            return respt;
        }

        //var saldosTC = recursosTC.ConsultarSaldosTarjetas(tcActivaCaptec.idTarjeta, codigoSocio);
        var saldosTC = this.ConsultarSaldosTarjetas(idNumTarjeta, codigoSocio, ctaAhorroSocio);
        if (saldosTC == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "No se pudo obtener los saldos de la Tarjeta de Crédito";
            respt.sRespuesta.TipoError = "WS_CAPTEC";
            return respt;
        }
        else
        {
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.DescripcionError = "Saldos de la Tarjeta de Crédito Ok";
            respt.sRespuesta.TipoError = "WS_CAPTEC";
            respt.sPayload = saldosTC;
            return respt;
        }
    }

}