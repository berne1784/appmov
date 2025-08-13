using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosCommons;
using CapaDeDatosCreaServicios;
using CapaDeDatosCreaServicios.Modelo;
using CapaDeDatosFacilito;
using CapaModelo;
using CapaSeguridades;
using CapaSeguridadesAPI;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Descripción breve de RecursosCuentaCrea
/// </summary>
public class RecursosCuentaCrea : RecursosBaseService
{
    private readonly Sesion _sesion;
    public RecursosCuentaCrea(Sesion sesion) : base()
    {
        _sesion = sesion;
    }


    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    // Obtiene la posicion consolidada 
    public clsEstadoEconomico getEstadoEconomico(string codigoSocio = "")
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

        string sCodSocio;
        if (codigoSocio == "" || codigoSocio == null)
        {
            sCodSocio = _sesion.CodigoSocio;
        }
        else
        {
            sCodSocio = clsEncriptacion.DecryptStringAES(codigoSocio);
        }

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreaServiciosDB cls = new clsCreaServiciosDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dt = cls.devuelveEstadoEconomicoSocio("1", sCodSocio, out sCodSucursal, out sNomSucursal, out SCodAgencia,
                                                                out SNomAgencia, out sNumID, out sCamSucursal, out sMenCambio, out sNomSocio,
                                                                out sMensajeria, out sError);
            log.Info("ERROR ESTADO_ECONOMICO_JUR..:" + sError + "\n");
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


                double valorAportacion = ValidateCuentaCertificados(sCodSocio);
                //log.Info("CODIGO_SOCIO...: " + sCodSocio + "|VALOR APORTACION...:" + valorAportacion);

                //Cuentas Socio     
                sCuentas = new List<clsCuentas>();
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    if (valorAportacion > 0)
                    {
                        sCuentas.Add(new clsCuentas()
                        {
                            CodigoEstado = dt.Tables[0].Rows[i]["CODIGO_ESTADO"].ToString(),
                            Estado = dt.Tables[0].Rows[i]["ESTADO"].ToString(),
                            Descripcion = (dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == "2") ? "FONDO DE CESANTIA" : dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            DescripcionMoneda = dt.Tables[0].Rows[i]["DESCRIPCION_MONEDA"].ToString(),
                            CuenNumeroCuenta = dt.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            CuenSaldoTotal = (dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == "2") ? valorAportacion.ToString() : dt.Tables[0].Rows[i]["CUEN_SALDO_TOTAL"].ToString(), //Show in front
                            CuenSaldoDisp = dt.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString(),
                            CuenSaldoBloqueado = dt.Tables[0].Rows[i]["CUEN_SALDO_BLOQUEADO"].ToString(),
                            CodigoProducto = dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoMoneda = dt.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                            Color = dt.Tables[0].Rows[i]["COLOR"].ToString()
                        });
                    }
                    else
                    {
                        if (dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() != "2")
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
                    }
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
                        //FormaPagoInteres = dt.Tables[2].Rows[i]["FORMA_PAGO_INTERES"].ToString()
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
                        NombreSocio = dt.Tables[3].Rows[i]["NOMBRE_SOCIO"].ToString(),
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
                                totalCuota = saldosTC.saldoTotalCuota.Replace(",", ""),
                                fechaCorte = fechaCorte,
                                estado = saldosTC.estadoPlastico,
                                fechaTopePago = saldosTC.fechaTopePago.ToString() != "" ? Convert.ToDateTime(saldosTC.fechaTopePago.ToString()).ToString("dd/MM/yyyy") : "",
                                saldoMinimo = saldosTC.saldoMinimo.Replace(",", ""),
                                saldoDiferido = saldosTC.saldoDiferido.Replace(",", ""),
                                numTarjetaEnmascarada = saldosTC.numTarjetaEnmascarada,
                                marcaTarjeta = dt.Tables[5].Rows[i]["BIN"].ToString().Equals("232027") ? "CREA MASTERCARD" : "CREA VISA"
                            });
                        }
                    }
                }

                EstadoEconomico.tarjetasCredito = sTarjetasCredito;
                string json = new JavaScriptSerializer().Serialize(EstadoEconomico);
                mensajeError = "OK : Estado Economico Socio.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = sCodSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = json,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = mensajeError
                });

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

    private double ValidateCuentaCertificados(string sCodSocio)
    {
        try
        {
            double valorAportacion = 0;
            var connectionDB = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            DataSet getCategorys = ps.CargarDatosSql("SELECT COUNT(*) AS EMPLEADO_CREA FROM coopcrea.nom_empleados WHERE fecha_salida IS NULL AND  codigo_socio = " + sCodSocio, out sError);
            if (getCategorys.Tables[0].Rows[0]["EMPLEADO_CREA"].ToString() == "1")
            {
                var connectionDB1 = DatosConexionBD;
                var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);

                //DataSet getValueAportacion = ps1.CargarDatosSql(String.Format(@"select nvl(SUM(CTT.MOVI_TOTAL_EFEC),0) AS MONTO_CERTIFICADOS from COOPCREA.CAPTA_CUENTAS_SOCIOS CCS
                //                                                    INNER JOIN COOPCREA.CAPTA_TRANSACCIONES_TN CTT
                //                                                    ON CCS.CUEN_NUMERO_CUENTA = CTT.CUEN_NUMERO_CUENTA
                //                                                    where CCS.CODIGO_SOCIO = {0}
                //                                                    AND CCS.CODIGO_PRODUCTO = 2      
                //                                                    AND CTT.CODIGO_CONCEPTO IN (14,15,16)", sCodSocio), out sError);                
                DataSet getValueAportacion = ps1.CargarDatosSql(String.Format(@"SELECT
                                                                                ( (
                                                                                    SELECT
                                                                                        --ctt.*
                                                                                        nvl(SUM(ctt.movi_total_efec), 0)
                                                                                    FROM
                                                                                             coopcrea.capta_cuentas_socios ccs
                                                                                        INNER JOIN coopcrea.capta_transacciones_tn ctt ON ccs.cuen_numero_cuenta = ctt.cuen_numero_cuenta
                                                                                    WHERE
                                                                                            ccs.codigo_socio = {0}
                                                                                        AND ccs.codigo_producto = 2
                                                                                        AND ctt.deb_cre = 'C'
                                                                                        AND ctt.codigo_concepto IN ( 14, 15, 16, 17 )
                                                                                        AND ctt.afecta_caja = 'N'
                                                                                ) - (
                                                                                    SELECT
                                                                                        --ctt.*
                                                                                        nvl(SUM(ctt.movi_total_efec), 0)
                                                                                    FROM
                                                                                             coopcrea.capta_cuentas_socios ccs
                                                                                        INNER JOIN coopcrea.capta_transacciones_tn ctt ON ccs.cuen_numero_cuenta = ctt.cuen_numero_cuenta
                                                                                    WHERE
                                                                                            ccs.codigo_socio = {1}
                                                                                        AND ccs.codigo_producto = 2
                                                                                        AND ctt.deb_cre = 'D'
                                                                                        AND ctt.codigo_concepto IN ( 3, 10 )
                                                                                        AND trunc(ctt.movi_fecha_transa) >= TO_DATE('01/01/2024', 'dd/mm/yyyy')
                                                                                        AND ctt.afecta_caja = 'N'
                                                                                ) ) AS monto_certificados
                                                                            FROM
                                                                                dual", sCodSocio, sCodSocio), out sError);

                return double.Parse(getValueAportacion.Tables[0].Rows[0]["MONTO_CERTIFICADOS"].ToString());
            }

            return valorAportacion;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodSocio,
                Forma = "WS_GENERAL",
                Mensaje = "ERROR AL DE CERTIFICADOS APORTACION: " + ex.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            return 0;
        }
    }


    public CuentasCreaModel CuentasOrigenRetiro(string sTipo)

    {
        CuentasCreaModel retiros = new CuentasCreaModel();
        List<CuentaOrigenModal> cuentasOrigen;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError = "", sPVError = "", mensajeError;

        if (_sesion == null)
        {
            mensajeError = "_sesion : Ha ocurrido un problema al cargar cuentas de origen.";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "No se puede obtener el código del Socio, debido a que en el header no se recibió el Token"
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR";
            sRespuesta.DescripcionError = "Ha ocurrido un error al obtener las cuentas de Socio";
            retiros.sRespuesta = sRespuesta;
            return retiros;
        }

        //Desencripta codSocio
        string sCodSocio = _sesion.CodigoSocio;

        //Obtener cuentas de origen
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreaServiciosDB cls = new clsCreaServiciosDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = cls.CargarCuentasRetiro(sCodSocio, sTipo, out sPVError, out sError);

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
                    cuentasOrigen = new List<CuentaOrigenModal>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        cuentasOrigen.Add(new CuentaOrigenModal()
                        {
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            SaldoDisponible = ds.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString(),
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoMoneda = ds.Tables[0].Rows[i]["CODIGO_MONEDA"].ToString(),
                            CodigoEmpresa = ds.Tables[0].Rows[i]["CODIGO_EMPRESA"].ToString(),
                            Moneda = ds.Tables[0].Rows[i]["MONEDA"].ToString(),
                            CodigoConcepto = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString(),
                            CodigoTransaccion = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString(),
                            NombreSocio = ds.Tables[0].Rows[i]["CUEN_NOMBRE"].ToString(),
                            CodigoSocio = ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString()
                        });
                    }

                    retiros.cuentasorigencrea = cuentasOrigen;
                    return retiros;
                }
                else
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al cargar cuentas de origen.";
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

                    retiros.sRespuesta = sRespuesta;
                    return retiros;
                }
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al cargar cuentas de origen.";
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

            retiros.sRespuesta = sRespuesta;
            return retiros;
        }

    }

    public clsEstadoEconomico getEstadoEconomicoJur(string codSocio)
    {
        //string sCodigoSocio = clsEncriptacion.DecryptStringAES(codSocio);
        clsEstadoEconomico EstadoEconomico = new clsEstadoEconomico();
        clsRespuestasJSON sRespuestasEstEco = new clsRespuestasJSON();
        string mensajeError = "";
        try
        {
            EstadoEconomico = this.getEstadoEconomico(codSocio);

            sRespuestasEstEco.CodigoError = "0";
            sRespuestasEstEco.TipoError = "OK";
            sRespuestasEstEco.DescripcionError = "Sin errores";
            EstadoEconomico.sRespuesta = sRespuestasEstEco;

            return EstadoEconomico;
        }
        catch (Exception ex)
        {

            mensajeError = "Exception : Ha ocurrido un problema al obtener el estado economico del socio.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codSocio,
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
}