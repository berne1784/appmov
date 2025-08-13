using CapaDatos;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosCommons;
using CapaModelo;
using CapaSeguridades;
using CapaTransferencias;
using System;
using System.Data;

/// <summary>
/// Descripción breve de RecursosPromocionesBilletera
/// </summary>
public class RecursosPromocionesBilletera
{
    string[] datosConexionBD = new string[3];
    private string sError;
    private string outCodigoProductoTN;
    private string outCodigoTransaccionTN;
    private string outCodigoConceptoTN;
    private string sMensajeError;
    private string sEtiqueta;
    private string numComprobante;
    private string sObservaciones;
    private string nombresApellidos;
    private Socio socio;
    private const string codigoEntidad = "107";
    string sDevFecha; 
    string sDevConcep; 
    string sDevNumeTransaccion;
    string sPVError;
    private string fechaDesde;
    private string fechaHasta;
    private DateTime finicio;
    private DateTime ffinal;


    public RecursosPromocionesBilletera()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    /**
     * Promosion cashback en la primera compa por billetera
     * @Param numeroCuenta
     */
    internal clsRespuestasJSON PromoBilleteraOnce(string codigoSocio, string numeroCuenta, string infoDispositivo, string valueTrans)
    {
        bool valido = GetFechaPromocion("PROMOCION_BILLETERA_MOVIL", "1", "103");
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "1", TipoError = "ERROR", DescripcionError = "No aplica promocion" };
        try
        {
            if (valido)
            {
                var connectionDB = datosConexionBD;
                // Obtener datos del socio
                socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
                nombresApellidos = socio.Nombres + " " + socio.Apellidos;
                // Validacion de transacciones por billetera
                clsTransferencias transferencias2 = new clsTransferencias(connectionDB[0], connectionDB[1], connectionDB[2]);
                DataSet getTransaccionesBilletera = transferencias2.ConsultaTransacciones(codigoSocio, out sPVError, out sError);
                if (string.IsNullOrEmpty(sError))
                {
                    var valorPayArray = valueTrans.Split('.');
                    int valueIntPay = int.Parse(valorPayArray[0]);
                    // Promo por primera compra mayor a $5
                    decimal valueTransaccionesBilletera = (decimal)getTransaccionesBilletera.Tables[0].Rows[0]["N_TRANSACCIONES"];
                    if (valueTransaccionesBilletera == 1 && valueIntPay >= 5)
                    {
                        //30 es para primera promo
                        return CashBack(1, 1, socio.CodigoSucursal, socio.CodigoAgencia, numeroCuenta, infoDispositivo, "30", false, "A");
                    }

                    // Validacion de dias azules
                    bool promo = GetFechaPromocionBlueDays("PROMOCION_BILLETERA_BLUE_DAYS", "1", "103");
                    int valueNumeroTrx = promo ? 3 : 10;
                    // AA hace referencia a Activo Azules A promo normal activa
                    string valueEstadoPromo = promo ? "AA" : "A";
                    // Promocion en 10 comercios con una compra por mas de $5
                    var connectionDB2 = datosConexionBD;
                    var ps2 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
                    string fechaAux = finicio.ToString("dd/MM/yyyy");
                    string consulta = "select COUNT(*) NUM_TRX_PROMO from COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK where ESTADO='" + valueEstadoPromo
                    + "' and CODIGO_SOCIO=" + codigoSocio
                    + " and TO_DATE(FECHA_INGRESO) >= '" + fechaAux
                    + "'";
                    DataSet getTransaccionesBilleteraPromo2 = ps2.CargarDatosSql(consulta, out sError);
                    decimal valueTransaccionesBilleteraPromo2 = (decimal)getTransaccionesBilleteraPromo2.Tables[0].Rows[0]["NUM_TRX_PROMO"];
                    if (valueTransaccionesBilleteraPromo2 >= valueNumeroTrx)
                    {
                        // 31 es para segunda promo
                        return CashBack(1, 1, socio.CodigoSucursal, socio.CodigoAgencia, numeroCuenta, infoDispositivo, "31", promo, valueEstadoPromo);
                    }
                }
            }
            else
            {
                respuesta = new clsRespuestasJSON() { CodigoError = "2", TipoError = "ERROR", DescripcionError = "Promocion caducada" };
            }

        }
        catch (Exception ex)
        {
            log.Error("Error en la : " + ex.ToString());
        }
        return respuesta;
    }

    /**
     * Devolucion de valor por la compra
     */
    private clsRespuestasJSON CashBack(int sCodigoEmpresa, int sCodigoTipoCliente, int sCodigoSucursal, int sCodigoAgencia, 
                                       string sNumeroCuenta, string sMaquina, string contaConfig, bool estadoPromoBlue, string valueEstadoPromo)
    {
        string valorAcreditar = contaConfig == "30" ? "4" : "5";
        string responsePromo = estadoPromoBlue ? "Promocion blue days aplicada por el valor de: $" + valorAcreditar
            : "Promocion aplicada por el valor de: $" + valorAcreditar;
        string disablePromoBlueDays = estadoPromoBlue ? "DA" : "D";

        clsRespuestasJSON respuesta = new clsRespuestasJSON();
        respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = responsePromo };

        // Datos contables para la transferencia
        DataPago dataPago = new DataPago();
        dataPago.getParteContableIncentivos("107", contaConfig, out outCodigoProductoTN, out outCodigoTransaccionTN, out outCodigoConceptoTN, out sMensajeError, out sEtiqueta);
        // Obtener el numero comprobante
        dataPago.getNumeroComprobanteEM(codigoEntidad, contaConfig, out numComprobante, out sMensajeError, out sEtiqueta);

        sObservaciones = "Contribuyente: " + nombresApellidos + " ID: " + socio.Id + " NumeroComprobante: " + numComprobante;
        // Acreditacion de cashback
        var connectionDB = datosConexionBD;
        clsTransferencias transferencias1 = new clsTransferencias(connectionDB[0], connectionDB[1], connectionDB[2]);
        bool acreditacionBilletera = transferencias1.AcreditacionBilletera(sCodigoEmpresa.ToString(), sCodigoTipoCliente.ToString(), sCodigoSucursal.ToString(), sCodigoAgencia.ToString(),
                                                                           outCodigoProductoTN, outCodigoTransaccionTN, outCodigoConceptoTN, sNumeroCuenta, socio.Id, numComprobante, 
                                                                           valorAcreditar, sObservaciones, sMaquina, socio.Id, socio.Nombres, out sDevFecha, out sDevConcep, 
                                                                           out sDevNumeTransaccion, out sPVError, out sError);


        if (sError.Length != 0 && sPVError.Length != 0)
        {
            respuesta = new clsRespuestasJSON() { CodigoError = "1", TipoError = "ERROR", DescripcionError = sPVError };
        }  else
        {
            // Guardar cashback
            var connectionDB2 = datosConexionBD;
            var ps2 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
            DataSet savePremioCashBack = ps2.CargarDatosSql("INSERT INTO COOPCREA.CAPTA_BILLELECT_PREMIOS (CODIGO_SOCIO, CODIGO_EMPRESA, FECHA_INGRESO, VALOR, CODIGO_MOVIMIENTO, CODIGO_CONFIGURACION, DESCRIPCION)" +
                                                            "VALUES(" + socio.CodigoSocio + ", 1, DEFAULT," + valorAcreditar + ", " + "'"+numComprobante+"'" + ", " + contaConfig + ", '" + responsePromo + "'" + ")", out sError);
            // Caducar cuando se cobre la promo
            var connectionDB3 = datosConexionBD;
            var ps23 = new clsProcedimientosConfiguraciones(connectionDB3[0], connectionDB3[1], connectionDB3[2]);
            DataSet caducarPremioCashBack = ps23.CargarDatosSql("UPDATE CAPTA_BILLELECT_PROMO_CASHBACK SET ESTADO = '" + disablePromoBlueDays + 
                "' WHERE CODIGO_SOCIO =" + socio.CodigoSocio + " AND ESTADO = '" + valueEstadoPromo + "'", out sError);// TODO: HAY QUE VALIDAR CUANDO SEAN DIAS AZULES LOS AA Y DIAS NORMALES A

        }

        return respuesta;
    }

    /**
     * Obtener los premios recibidos y parametros de la promocion
     */
    internal PremiosObtenidos PromoBilleteraOnce(string codigoSocio)
    {
        PremiosObtenidos respuesta = new PremiosObtenidos() { MaxValoresPromo = 10, MaxValoresPromoBlueDays = 3, DevolucionPromo1 = 4, DevolucionPromo2 = 5, NumeroTrxPromo = 0, NumeroTrxPromoBlueDays = 0, PrimeraPromo = false, FechaDesde = fechaDesde, FechaHasta = fechaHasta };

        // Obtener las fechas de la promocion
        GetFechaPromocion("PROMOCION_BILLETERA_MOVIL", "1", "103");

        // Validar si se cobro la primera promo
        var connectionDB = datosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        DataSet getTransaccionesBilleteraPromo2 = ps.CargarDatosSql("SELECT COUNT(*) NUM_PROMO FROM COOPCREA.CAPTA_BILLELECT_PREMIOS WHERE CODIGO_SOCIO="+ codigoSocio + " AND CODIGO_CONFIGURACION = 30", out sError);
        bool firstPromotion = (decimal)getTransaccionesBilleteraPromo2.Tables[0].Rows[0]["NUM_PROMO"] != 0;
        // Obtener el numero de trx que aplica para promo 2 
        var connectionDB2 = datosConexionBD;
        var ps2 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
        string fechaAux = finicio.ToString("dd/MM/yyyy");
        DataSet getNumero = ps2.CargarDatosSql("SELECT COUNT(*) NUM_PROMO_TWO FROM COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK WHERE CODIGO_SOCIO =" + codigoSocio
            + " and TO_DATE(FECHA_INGRESO) >= '" + fechaAux
            + "' AND ESTADO IN ('A', 'D')", out sError);
        //Compras para dias azules
        var ps3 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
        DataSet getNumeroDiasAzules = ps3.CargarDatosSql("SELECT COUNT(*) NUM_PROMO_TWO_BLUE FROM COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK WHERE CODIGO_SOCIO =" + codigoSocio
            + " and TO_DATE(FECHA_INGRESO) >= '" + fechaAux
            + "' AND ESTADO IN ('AA', 'DA')", out sError);

        int secondPromotion = int.Parse(getNumero.Tables[0].Rows[0]["NUM_PROMO_TWO"].ToString());
        int secondPromotionBlueDays = int.Parse(getNumeroDiasAzules.Tables[0].Rows[0]["NUM_PROMO_TWO_BLUE"].ToString());

        respuesta = new PremiosObtenidos() { MaxValoresPromo = 10, MaxValoresPromoBlueDays = 3, DevolucionPromo1 = 4, DevolucionPromo2 = 5, NumeroTrxPromo = secondPromotion, NumeroTrxPromoBlueDays = secondPromotionBlueDays,  PrimeraPromo = firstPromotion, FechaDesde = fechaDesde, FechaHasta = fechaHasta };

        return respuesta;
    }

    public bool GetFechaPromocion(string idParametrosSistemaFechas, string canal, string codigoProducto)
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
                finicio = DateTime.Parse(fechas.finicio);
                ffinal = DateTime.Parse(fechas.ffinal);
                fechaDesde = fechas.finicio.Substring(0, 10);
                fechaHasta = fechas.ffinal.Substring(0, 10);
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

    public bool GetFechaPromocionBlueDays(string idParametrosSistemaFechas, string canal, string codigoProducto)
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
                DateTime finicioBlue = DateTime.Parse(fechas.finicio);
                DateTime ffinalBlue = DateTime.Parse(fechas.ffinal);
                string horaActual = fechaActual.Hour.ToString() + ":" + fechaActual.Minute;
                DateTime fechaActualAux = DateTime.Parse(fechaActual.ToString("dd/MM/yyyy HH:mm"));

                int resultInit = DateTime.Compare(fechaActualAux, finicioBlue);
                int resultEnd = DateTime.Compare(fechaActualAux, ffinalBlue);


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

    internal string BatchDevolucionPromo()
    {
        string respuesta = "PROCESO EJECUTADO CORRECTAMENTE";

        var connectionDB = datosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        
        DataSet getTransaccionesBilleteraPromo = ps.CargarDatosSql("SELECT BILL.ID_PROMO_CASHBACK, BILL.CODIGO_SOCIO, CONTADO " +
            "FROM (SELECT CODIGO_SOCIO, COUNT(CODIGO_SOCIO) CONTADO FROM COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK WHERE ESTADO IN ('A', 'AA') GROUP BY CODIGO_SOCIO) " +
            "PENDIENTE, COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK BILL " +
            "WHERE PENDIENTE.CODIGO_SOCIO = BILL.CODIGO_SOCIO AND PENDIENTE.CONTADO >= 10 AND PENDIENTE.CONTADO >= 10 AND ESTADO IN ('A', 'AA') ORDER BY BILL.CODIGO_SOCIO, ID_PROMO_CASHBACK DESC", out sError);

        string auxCodigoSocio, idsPromo;

        if(getTransaccionesBilleteraPromo.Tables[0].Rows.Count > 0)
        {
            auxCodigoSocio = getTransaccionesBilleteraPromo.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
            idsPromo = getTransaccionesBilleteraPromo.Tables[0].Rows[0]["ID_PROMO_CASHBACK"].ToString();
            int caducar = 1;
            // Obtiene Informacion Socio
            socio = new RecursosSocios().ObtenerDatosSocio(auxCodigoSocio);
            nombresApellidos = socio.Nombres + " " + socio.Apellidos;
            // Obtiene Cuenta
            var connectionDB1 = datosConexionBD;
            var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
            DataSet getCuenta = ps1.CargarDatosSql("select * from COOPCREA.CAPTA_CUENTAS_SOCIOS where CODIGO_PRODUCTO = 1 and CODIGO_SOCIO = " + socio.CodigoSocio, out sError);


            for (int i = 1; i < getTransaccionesBilleteraPromo.Tables[0].Rows.Count; i++)
            {
                if (caducar == 10)
                {
                    CashBackBatch(1, 1, socio.CodigoSucursal, socio.CodigoAgencia, idsPromo, getCuenta.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(), "Batch", "31");
                    idsPromo = getTransaccionesBilleteraPromo.Tables[0].Rows[i]["ID_PROMO_CASHBACK"].ToString();
                    caducar = 0;
                }
                if (auxCodigoSocio != getTransaccionesBilleteraPromo.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString())
                {

                    auxCodigoSocio = getTransaccionesBilleteraPromo.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString();
                    idsPromo = getTransaccionesBilleteraPromo.Tables[0].Rows[i]["ID_PROMO_CASHBACK"].ToString();

                    // Obtiene Informacion Socio
                    socio = new RecursosSocios().ObtenerDatosSocio(auxCodigoSocio);
                    nombresApellidos = socio.Nombres + " " + socio.Apellidos;

                    // Obtiene Cuenta
                    var connectionDB2 = datosConexionBD;
                    var ps2 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
                    getCuenta = ps2.CargarDatosSql("select * from COOPCREA.CAPTA_CUENTAS_SOCIOS where CODIGO_PRODUCTO = 1 and CODIGO_SOCIO = " + socio.CodigoSocio, out sError);


                    caducar = 0;

                }
                else
                {
                    idsPromo = idsPromo + ", " + getTransaccionesBilleteraPromo.Tables[0].Rows[i]["ID_PROMO_CASHBACK"].ToString();
                }
                caducar++;
            }

        }
        

        var connectionDB4 = datosConexionBD;
        var ps4 = new clsProcedimientosConfiguraciones(connectionDB4[0], connectionDB4[1], connectionDB4[2]);
        ps4.CargarDatosSql("UPDATE CAPTA_BILLELECT_PROMO_CASHBACK SET ESTADO = 'A'" +
            " WHERE ESTADO = 'AA'", out sError);

        return respuesta;
    }


    private clsRespuestasJSON CashBackBatch(int sCodigoEmpresa, int sCodigoTipoCliente, int sCodigoSucursal, int sCodigoAgencia, string idsPromo,
                                       string sNumeroCuenta, string sMaquina, string contaConfig)
    {
        try
        {

            string valorAcreditar = "5";
            string responsePromo = "Promocion blue days aplicada por el valor de: $5";

            clsRespuestasJSON respuesta = new clsRespuestasJSON();
            respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = responsePromo };

            // Datos contables para la transferencia
            DataPago dataPago = new DataPago();
            dataPago.getParteContableIncentivos("107", contaConfig, out outCodigoProductoTN, out outCodigoTransaccionTN, out outCodigoConceptoTN, out sMensajeError, out sEtiqueta);
            // Obtener el numero comprobante
            dataPago.getNumeroComprobanteEM(codigoEntidad, contaConfig, out numComprobante, out sMensajeError, out sEtiqueta);

            sObservaciones = "Contribuyente: " + nombresApellidos + " ID: " + socio.Id + " NumeroComprobante: " + numComprobante;
            // Acreditacion de cashback
            var connectionDB = datosConexionBD;
            clsTransferencias transferencias1 = new clsTransferencias(connectionDB[0], connectionDB[1], connectionDB[2]);
            bool acreditacionBilletera = transferencias1.AcreditacionBilletera(sCodigoEmpresa.ToString(), sCodigoTipoCliente.ToString(), sCodigoSucursal.ToString(), sCodigoAgencia.ToString(),
                                                                               outCodigoProductoTN, outCodigoTransaccionTN, outCodigoConceptoTN, sNumeroCuenta, socio.Id, numComprobante,
                                                                               valorAcreditar, sObservaciones, sMaquina, socio.Id, socio.Nombres, out sDevFecha, out sDevConcep,
                                                                               out sDevNumeTransaccion, out sPVError, out sError);


            if (sError.Length != 0 && sPVError.Length != 0)
            {
                respuesta = new clsRespuestasJSON() { CodigoError = "1", TipoError = "ERROR", DescripcionError = sPVError };
            }
            else
            {
                // Guardar cashback
                var connectionDB2 = datosConexionBD;
                var ps2 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
                DataSet savePremioCashBack = ps2.CargarDatosSql("INSERT INTO COOPCREA.CAPTA_BILLELECT_PREMIOS (CODIGO_SOCIO, CODIGO_EMPRESA, FECHA_INGRESO, VALOR, CODIGO_MOVIMIENTO, CODIGO_CONFIGURACION, DESCRIPCION)" +
                                                                "VALUES(" + socio.CodigoSocio + ", 1, DEFAULT," + valorAcreditar + ", " + "'" + numComprobante + "'" + ", " + contaConfig + ", '" + responsePromo + "'" + ")", out sError);
                // Caducar cuando se cobre la promo
                var connectionDB3 = datosConexionBD;
                var ps23 = new clsProcedimientosConfiguraciones(connectionDB3[0], connectionDB3[1], connectionDB3[2]);
                DataSet caducarPremioCashBack = ps23.CargarDatosSql("UPDATE CAPTA_BILLELECT_PROMO_CASHBACK SET ESTADO = 'D'" +
                    " WHERE ID_PROMO_CASHBACK in (" + idsPromo + ")", out sError);

            }

            return respuesta;

        } catch (Exception ex)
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

            return new clsRespuestasJSON() { CodigoError = "1", TipoError = "ERROR", DescripcionError = sPVError };
        }
    }

}