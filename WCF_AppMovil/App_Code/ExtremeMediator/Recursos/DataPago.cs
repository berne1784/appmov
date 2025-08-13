using System;
using CapaDeDatosExtremeMediator;
using System.Data;
using CapaDatos;
using System.Collections.Generic;
using CapaDeDatosExtremeMediator.Modelos;
using System.Configuration;
using CapaCorreos;
using Newtonsoft.Json;

/// <summary>
/// Metodos de consulta de informacion necesaria para pagos de servicios mediante Extreme Mediator
/// </summary>
public class DataPago
{
    string[] datosConexionBD = new string[3];
    const string CODIGOIP = "4";
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }
    public DataPago()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public void getDataCuenta(string entidad, out string outCodigoProductoTN, out string outCodigoTransaccionTN,
                 out string outCodigoConceptoTN, out string outCodigoProductoOT, out string outCodigoTransaccionOT,
                 out string outCodigoConceptoOT, out string outCodigoProductoDT, out string outCodigoTransaccionDT, out string outCodigoConceptoDT,
                 out string sMensajeError, out string sEtiqueta)
    {
        // Nota de debito 13
        outCodigoProductoDT = "";
        outCodigoTransaccionDT = "";
        outCodigoConceptoDT = "";
        // ota de credito 10
        outCodigoProductoTN = "";
        outCodigoTransaccionTN = "";
        outCodigoConceptoTN = "";
        // data comision 14
        outCodigoProductoOT = "";
        outCodigoTransaccionOT = "";
        outCodigoConceptoOT = "";

        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.ContabiliadAPP(entidad, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            // Valores para recaudacion credito
                            if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "10")
                            {
                                outCodigoProductoTN = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                outCodigoTransaccionTN = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                outCodigoConceptoTN = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                            // valores comision
                            if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "14")
                            {
                                outCodigoProductoOT = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                outCodigoTransaccionOT = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                outCodigoConceptoOT = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                            // Valores debito
                            if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "13")
                            {
                                outCodigoProductoDT = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                outCodigoTransaccionDT = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                outCodigoConceptoDT = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>";
        }
    }
    public void getSecuencia(string entidad, out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.Secuencia(entidad, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }
    public void getEntidad(string entidad, out string infoEntidad, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        infoEntidad = "";
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.InfoEntidad(entidad, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    infoEntidad = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : IDENTIFICACION";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : IDENTIFICACION";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : IDENTIFICACION";
            sMensajeError = "Ha ocurrido un error al momento de generar la IDENTIFICACION. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }
    public void getSecuencialRecaudacion(out string secuenciaTran, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        secuenciaTran = "";
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.getSecuencialTransaRecaudacion(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        secuenciaTran = dr["SECUENCIA"].ToString();

                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la SECUENCIA. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }


    public void getNumeroComprobanteEM(string entidad, string codConfiguracion, out string numComprobante, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        numComprobante = "";
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.getNumeroComprobanteEM(entidad, codConfiguracion, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        numComprobante = dr["NUMCOMPROBANTE"].ToString();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : NUMCOMPROBANTE";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : NUMCOMPROBANTE";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : NUMCOMPROBANTE";
            sMensajeError = "Ha ocurrido un error al momento de generar numero Comprobante. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }

    public void getProductosEntidad(string sCodigoEntidad, out string sMensajeError, out string sEtiqueta, out List<OpcionesPago> opcionespago)
    {
        string sPVError, sError;
        opcionespago = null;
        sMensajeError = "";
        sEtiqueta = "";
        try
        {

            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.ProductosEntidad(sCodigoEntidad,
                out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    List<OpcionesPago> opciones = new List<OpcionesPago>();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        OpcionesPago opaux = new OpcionesPago();

                        opaux.idProd = ds.Tables[0].Rows[i]["ID_PRODUCTO"].ToString();
                        opaux.codigoProd = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                        opaux.nombreProd = ds.Tables[0].Rows[i]["NOMBRE_PRODUCTO"].ToString();
                        opaux.estadoProd = ds.Tables[0].Rows[i]["ESTADO_PRODUCTO"].ToString();
                        opaux.etiquetaProd = ds.Tables[0].Rows[i]["ETIQUETA_PRODUCTO"].ToString();
                        opaux.ejemploProd = ds.Tables[0].Rows[i]["EJEMPLO_BUSQUEDA_PRODUCTO"].ToString();
                        opaux.idBusquedaProd = ds.Tables[0].Rows[i]["ID_BUSQUEDA"].ToString();
                        opciones.Add(opaux);
                    }
                    opcionespago = opciones;
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : OPCIONES_PAGO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : OPCIONES_PAGO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : OPCIONES_PAGO";
            sMensajeError = "Ha ocurrido un error al momento de obtener las OPCIONES. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }

    public void getFavoritosPago(string codigoSocio, string codigoProducto, out string sMensajeError, out string sEtiqueta, out List<Favorito> favoritos)
    {
        string sPVError, sError;
        favoritos = null;
        sMensajeError = "";
        sEtiqueta = "";
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.ListarFavoritos(codigoSocio, codigoProducto, out sError);
            if (sError.Length == 0)
            {
                List<Favorito> favoritos1 = new List<Favorito>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Favorito faux = new Favorito();
                    faux.codigoFavSocio = ds.Tables[0].Rows[i]["CODIGO_FAVORITO_SOCIO"].ToString();
                    faux.numSecuencia = ds.Tables[0].Rows[i]["NUMERO_REFERENCIA"].ToString();
                    faux.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                    favoritos1.Add(faux);
                }
                favoritos = favoritos1;
            }
            else
            {
                sEtiqueta = "ERROR : FAVORITOS_PAGO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FAVORITOS_PAGO";
            sMensajeError = "Ha ocurrido un error al momento de obtener lOs FAVORITOS. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }

    public void mantenimientoFavoritosPago(string codigoFavSocio, string codigoSocio, string codigoProducto, string numSecuencia, string descripcion, string opcion, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean ds = clsdb.MantinimientoFavoritos(codigoFavSocio, codigoSocio, codigoProducto, numSecuencia, descripcion, opcion, out sPVError, out sError);
            if (ds)
            {
                sMensajeError = "OK";
                sEtiqueta = "Mantenimiento realizado correctamente";
            }
            else
            {
                sEtiqueta = "ERROR : FAVORITOS_MAN";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FAVORITOS_MAN";
            sMensajeError = "Ha ocurrido un error al momento de realizar mantenimiento en FAVORITOS. " +
                            "INFORMAR AL SISTEMA: " + ex.Message;
        }
    }

    public void sendMailPagos(string email, string servicio, string codigoSocio, string CellPhone, string nombreSocio,
              string subtotalFinal, string comision, string totalPagado, string nombreContribuyente, string ideContribuyente,
              string descPago, string referencia)
    {
        string fechahora = DateTime.Now.ToString("dd'/'MM'/'yyyy HH:mm:ss");
        var RUC = ConfigurationManager.AppSettings["RUCEMPRESA"];
        var subject = "Pago de Servicio: " + servicio;
        var title = "Comprobante de Recaudación";
        var body = "<center><b><big>COOPERATIVA DE AHORRO Y CR&#201;DITO CREA Ldta.</big></b></center>" +
                                       "<center><b>RUC:" + RUC + " </b></center>" +
                                       "<br>" +
                                       "<center><b>COMPROBANTE DE RECAUDACI&#211;N: " + servicio + " </b></center>" +
                                       "<br>" +
                                       "<b><br>CLIENTE: </b>" + nombreContribuyente +
                                       "<b><br>N°. IDENTIFICACI&#211;N: </b>" + ideContribuyente +
                                       "<b><br>SERVICIO: </b>" + descPago +
                                       "<b><br>REFERENCIA: </b>" + referencia +
                                       "<b><br>CANAL: </b> CREA M&#211;VIL" +
                                       "<br>" +
                                       "<b><br>VALOR RECAUDADO: </b>" + subtotalFinal +
                                       "<b><br>COMISI&#211;N: </b>" + comision +
                                       "<b><br>TOTAL: </b>" + totalPagado +
                                       "<br>" +
                                      "<b><br>FECHA HORA: </b>" + fechahora;

        var textmessage = "CREA informa que se ha registrado un pago de servicio " + servicio + "  por el Valor de: " + totalPagado + " gracias por usar CREAmovil";
        Correos.sendEmailBackgroundExtreme(email, subject, title, body, codigoSocio, CellPhone, textmessage, nombreSocio, true);
    }


    public void guardarPagoExtreme(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio,
                                       string nombreSocio, string identificacionContribuyente, string nombreContribuyente,
                                       string telefonoContribuyente, string emailContribuyente, string totalRubros,
                                       string valorComision, string totalPagar, string idDispositivo, List<Rubros> rubros,

                                       //Datos Cuenta
                                       string lblCodigoProductoTN, string lblCodigoTransaccionTN, string lblCodigoConceptoTN,
                                       string lblCodigoProductoOT, string lblCodigoTransaccionOT, string lblCodigoConceptoOT,
                                       string lblCodigoProductoDT, string lblCodigoTransaccionDT, string lblCodigoConceptoDT,

                                       //Secuencia
                                       string secuenciaTran, string numeroCuentaNC, string identificacionEmpresaNC, string TrnCode, string sParametrosServicio,

                                       // Respuesta
                                       out string Respuesta, out string MappedRespCode, out string RespCode, out string RespuestaReverso, out string secuenciaPago
                                       )
    {
        //string resp = default(T);
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
        // crear Json para xml -- DatosTransaRevePago debito 13
        DatosTransaRevePago datosTransaRevePago = new DatosTransaRevePago();
        datosTransaRevePago.sAccion = "GRABAR";
        datosTransaRevePago.sCodigoEmpresa = "1";
        datosTransaRevePago.sCodigoMoneda = "1";
        datosTransaRevePago.sCodigoTipoCliente = "1";
        datosTransaRevePago.sCodigoSucursal = socio.CodigoSucursal.ToString();
        datosTransaRevePago.sCodigoAgencia = socio.CodigoAgencia.ToString();
        datosTransaRevePago.sCodigoProductoTN = lblCodigoProductoTN;
        datosTransaRevePago.sCodigoTransaccionTN = lblCodigoTransaccionTN;
        datosTransaRevePago.sCodigoConceptoTN = lblCodigoConceptoTN;
        datosTransaRevePago.sCuentaBancos = "0";
        datosTransaRevePago.sNumeroCuenta = numeroCuentaSocio;
        datosTransaRevePago.sIdentificacion = cedulaSocio;
        datosTransaRevePago.sNumeroComprobante = "";
        datosTransaRevePago.sValorEfectivo = totalRubros.ToString();
        datosTransaRevePago.sValorCheque = "0";
        datosTransaRevePago.sObservaciones = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;
        datosTransaRevePago.sNombreMaquina = idDispositivo;
        datosTransaRevePago.sCodigoUsuario = "3";
        datosTransaRevePago.sCedulaPersonaRealizaTransa = cedulaSocio;
        datosTransaRevePago.sNombrePersonaRealizaTransa = nombreSocio;
        datosTransaRevePago.sValorTransaCodDesglose = "";

        // -- DatosComision
        DatosComision datosComision = new DatosComision();
        datosComision.sCodigoOTProductoOT = lblCodigoProductoOT;
        datosComision.sCodigoOTTransaccionesOT = lblCodigoTransaccionOT;
        datosComision.sCodigoConceptoOT = lblCodigoConceptoOT;
        datosComision.sCuentaBancosOT = "N";
        datosComision.sNumeroComprobanteOT = "";
        datosComision.sValorEfectivoOT = valorComision.ToString();
        datosComision.sValorChequeOT = "0";
        datosComision.sObservacionesOT = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;
        datosComision.sCodigoSucursalDestinoOT = "0";
        datosComision.sCodTransaOTElimina = "0";
        datosComision.dtDineroOT = null;

        // DatosNotaCredito
        DatosNotaCredito datosNotaCredito = new DatosNotaCredito();
        datosNotaCredito.sCodigoProductoNC = lblCodigoProductoDT;
        datosNotaCredito.sCodigoTransaccionNC = lblCodigoTransaccionDT;
        datosNotaCredito.sCodigoConceptoNC = lblCodigoConceptoDT;
        datosNotaCredito.sNumeroCuentaNC = numeroCuentaNC;
        datosNotaCredito.sIdentificacionEmpresaNC = identificacionEmpresaNC;
        datosNotaCredito.sObservacionesNC = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;

        // DatosTransaccion
        DatosTransaccion datosTransaccion = new DatosTransaccion();
        string sTipoID = "C";
        if (identificacionContribuyente.Length == 13) sTipoID = "R";
        datosTransaccion.sTipoID = sTipoID; // C // R
        datosTransaccion.sIDContribuyente = cedulaSocio;
        datosTransaccion.sNombreContribuyente = nombreSocio;
        datosTransaccion.sEsSocio = "S";
        datosTransaccion.sCodigoSocio = codigoSocio;
        datosTransaccion.sPorcentajeIVA = "";
        datosTransaccion.sTotalRubros = totalRubros.ToString();
        datosTransaccion.sTotalPagar = totalPagar.ToString();
        datosTransaccion.sPlataforma = "M";
        datosTransaccion.sTelefonoContribuyente = telefonoContribuyente;
        datosTransaccion.sEmailContribuyente = emailContribuyente;
        datosTransaccion.dsRubros = "";
        datosTransaccion.sObservacionesAnula = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;
        datosTransaccion.sSecuencia = "";
        datosTransaccion.sCodigoIP = codigoEntidad;
        datosTransaccion.scanal = "5";
        datosTransaccion.sIDPropietario = identificacionContribuyente;
        datosTransaccion.sNombrePropietario = nombreContribuyente;

        clsConsultaWSem cls = new clsConsultaWSem();
        //string Respuesta = "";
        if (numeroCuentaNC == "3310023") {
            if (TrnCode == "10404") {
                cls.guardarPagoTranvia(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio, "4001",
           out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);
            }
            else {
                cls.guardarPagoTranvia(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio, "4000",
           out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);
            }
            
        } else if (numeroCuentaNC == "3310031")
        {
            cls.guardarPagoEP(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio, "3001",
                       out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);
        }
        else if(codigoEntidad == "109")
        {
            cls.guardarPagoGualaceo(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio,
                       out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);

        }
        else
        {
            cls.guardarPago(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio,
                       out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);
        }
       
    }


    public void generaAuditoriaPuntos(string servicio, string maquina, string codsocio, string identificacion, string numcuenta, string secpago, string referencia)
    {
        // string servcio, string plataforma, 
        string sPVError, sError, sPVError1, sError1;
        try
        {
            Conexion();
            // string codprod, 1
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet ds = clsdb.MantinimientoAuditoriaPuntos(servicio, "APP", maquina, codsocio, numcuenta, "1", secpago, referencia, out sPVError, out sError);

            if (sError.Trim().Length != 0)
            {
                clsConsultaDBem clsdb1 = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet ds1 = clsdb1.MantinimientoAuditoriaPuntosError(sError, identificacion, "APP", maquina, codsocio, numcuenta, secpago, referencia, out sPVError1, out sError1);
            }
            if (sPVError.Trim().Length != 0)
            {
                clsConsultaDBem clsdb2 = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet ds2 = clsdb2.MantinimientoAuditoriaPuntosError(sError, identificacion, "APP", maquina, codsocio, numcuenta, secpago, referencia, out sPVError1, out sError1);
            }
        }
        catch (Exception ex)
        {
            string sPVError2, sError2;
            // enviar a guardar 
            clsConsultaDBem clsdb3 = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds2 = clsdb3.MantinimientoAuditoriaPuntosError(ex.Message, identificacion, "APP", maquina, codsocio, numcuenta, secpago, referencia, out sPVError2, out sError2);
        }

    }

    public void generaAuditoriaPuntosTranvia(string servicio, string maquina, string codsocio, string identificacion, string numcuenta, string secpago, string referencia)
    {
        // string servcio, string plataforma, 
        string sPVError, sError, sPVError1, sError1;
        try
        {
            Conexion();
            // string codprod, 1
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet ds = clsdb.MantinimientoAuditoriaPuntos(servicio, "APP", maquina, codsocio, numcuenta, "1", secpago, referencia, out sPVError, out sError);


        }
        catch (Exception ex)
        {
            string sPVError2, sError2;
            // enviar a guardar 
            clsConsultaDBem clsdb3 = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds2 = clsdb3.MantinimientoAuditoriaPuntosError(ex.Message, identificacion, "APP", maquina, codsocio, numcuenta, secpago, referencia, out sPVError2, out sError2);
        }
    
    }

    public void ReversoPagoTranviaExtreme(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio,
                                      string nombreSocio, string identificacionContribuyente, string nombreContribuyente,
                                      string telefonoContribuyente, string emailContribuyente, string totalRubros,
                                      string valorComision, string totalPagar, string idDispositivo, List<Rubros> rubros,

                                      //Datos Cuenta
                                      string lblCodigoProductoTN, string lblCodigoTransaccionTN, string lblCodigoConceptoTN,
                                      string lblCodigoProductoOT, string lblCodigoTransaccionOT, string lblCodigoConceptoOT,
                                      string lblCodigoProductoDT, string lblCodigoTransaccionDT, string lblCodigoConceptoDT,

                                      //Secuencia
                                      string secuenciaTran, string numeroCuentaNC, string identificacionEmpresaNC, string TrnCode, string sParametrosServicio,

                                      // Respuesta
                                      out string Respuesta, out string MappedRespCode, out string RespCode, out string RespuestaReverso, out string secuenciaPago
                                      )
    {
        //string resp = default(T);
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
        // crear Json para xml -- DatosTransaRevePago debito 13
        DatosTransaRevePago datosTransaRevePago = new DatosTransaRevePago();
        datosTransaRevePago.sAccion = "GRABAR";
        datosTransaRevePago.sCodigoEmpresa = "1";
        datosTransaRevePago.sCodigoMoneda = "1";
        datosTransaRevePago.sCodigoTipoCliente = "1";
        datosTransaRevePago.sCodigoSucursal = socio.CodigoSucursal.ToString();
        datosTransaRevePago.sCodigoAgencia = socio.CodigoAgencia.ToString();
        datosTransaRevePago.sCodigoProductoTN = lblCodigoProductoTN;
        datosTransaRevePago.sCodigoTransaccionTN = lblCodigoTransaccionTN;
        datosTransaRevePago.sCodigoConceptoTN = lblCodigoConceptoTN;
        datosTransaRevePago.sCuentaBancos = "0";
        datosTransaRevePago.sNumeroCuenta = numeroCuentaSocio;
        datosTransaRevePago.sIdentificacion = cedulaSocio;
        datosTransaRevePago.sNumeroComprobante = "";
        datosTransaRevePago.sValorEfectivo = totalRubros.ToString();
        datosTransaRevePago.sValorCheque = "0";
        datosTransaRevePago.sObservaciones = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;
        datosTransaRevePago.sNombreMaquina = idDispositivo;
        datosTransaRevePago.sCodigoUsuario = "3";
        datosTransaRevePago.sCedulaPersonaRealizaTransa = cedulaSocio;
        datosTransaRevePago.sNombrePersonaRealizaTransa = nombreSocio;
        datosTransaRevePago.sValorTransaCodDesglose = "";

        // -- DatosComision
        DatosComision datosComision = new DatosComision();
        datosComision.sCodigoOTProductoOT = lblCodigoProductoOT;
        datosComision.sCodigoOTTransaccionesOT = lblCodigoTransaccionOT;
        datosComision.sCodigoConceptoOT = lblCodigoConceptoOT;
        datosComision.sCuentaBancosOT = "N";
        datosComision.sNumeroComprobanteOT = "";
        datosComision.sValorEfectivoOT = valorComision.ToString();
        datosComision.sValorChequeOT = "0";
        datosComision.sObservacionesOT = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;
        datosComision.sCodigoSucursalDestinoOT = "0";
        datosComision.sCodTransaOTElimina = "0";
        datosComision.dtDineroOT = null;

        // DatosNotaCredito
        DatosNotaCredito datosNotaCredito = new DatosNotaCredito();
        datosNotaCredito.sCodigoProductoNC = lblCodigoProductoDT;
        datosNotaCredito.sCodigoTransaccionNC = lblCodigoTransaccionDT;
        datosNotaCredito.sCodigoConceptoNC = lblCodigoConceptoDT;
        datosNotaCredito.sNumeroCuentaNC = numeroCuentaNC;
        datosNotaCredito.sIdentificacionEmpresaNC = identificacionEmpresaNC;
        datosNotaCredito.sObservacionesNC = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;

        // DatosTransaccion
        DatosTransaccion datosTransaccion = new DatosTransaccion();
        string sTipoID = "C";
        if (identificacionContribuyente.Length == 13) sTipoID = "R";
        datosTransaccion.sTipoID = sTipoID; // C // R
        datosTransaccion.sIDContribuyente = cedulaSocio;
        datosTransaccion.sNombreContribuyente = nombreSocio;
        datosTransaccion.sEsSocio = "S";
        datosTransaccion.sCodigoSocio = codigoSocio;
        datosTransaccion.sPorcentajeIVA = "";
        datosTransaccion.sTotalRubros = totalRubros.ToString();
        datosTransaccion.sTotalPagar = totalPagar.ToString();
        datosTransaccion.sPlataforma = "M";
        datosTransaccion.sTelefonoContribuyente = telefonoContribuyente;
        datosTransaccion.sEmailContribuyente = emailContribuyente;
        datosTransaccion.dsRubros = "";
        datosTransaccion.sObservacionesAnula = "Contribuyente: " + nombreContribuyente + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran;
        datosTransaccion.sSecuencia = "";
        datosTransaccion.sCodigoIP = codigoEntidad;
        datosTransaccion.scanal = "5";
        datosTransaccion.sIDPropietario = identificacionContribuyente;
        datosTransaccion.sNombrePropietario = nombreContribuyente;

        clsConsultaWSem cls = new clsConsultaWSem();
        //string Respuesta = "";
        cls.ReversoPagoTranvia(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio,
            out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);
    }


    public void getParteContableIncentivos(string entidad, string configuracion, out string outCodigoProductoTN, out string outCodigoTransaccionTN,
                out string outCodigoConceptoTN,
                out string sMensajeError, out string sEtiqueta)
    {
        // Nota de credito 10
        outCodigoProductoTN = "";
        outCodigoTransaccionTN = "";
        outCodigoConceptoTN = "";

        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.ContabiliadIncentivos(entidad, configuracion,  out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {                           
                                outCodigoProductoTN = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                outCodigoTransaccionTN = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                outCodigoConceptoTN = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();                        
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>";
        }
    }
    public void guardarPagoAgil(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio,
                                   string nombreSocio, string identificacionContribuyente, string nombreContribuyente,
                                   string telefonoContribuyente, string emailContribuyente, string totalRubros,
                                   string valorComision, string totalPagar, string idDispositivo, List<Rubros> rubros,

                                   //Datos Cuenta
                                   string lblCodigoProductoTN, string lblCodigoTransaccionTN, string lblCodigoConceptoTN,
                                   string lblCodigoProductoOT, string lblCodigoTransaccionOT, string lblCodigoConceptoOT,
                                   string lblCodigoProductoDT, string lblCodigoTransaccionDT, string lblCodigoConceptoDT,

                                   //Secuencia
                                   string secuenciaTran, string numeroCuentaNC, string identificacionEmpresaNC, string TrnCode, string sParametrosServicio,

                                   // Respuesta
                                   out string Respuesta, out string MappedRespCode, out string RespCode, out string RespuestaReverso, out string secuenciaPago
                                   )
    {
        //string resp = default(T);
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
        // crear Json para xml -- DatosTransaRevePago debito 13
        DatosTransaRevePago datosTransaRevePago = new DatosTransaRevePago();
        datosTransaRevePago.sAccion = "GRABAR";
        datosTransaRevePago.sCodigoEmpresa = "1";
        datosTransaRevePago.sCodigoMoneda = "1";
        datosTransaRevePago.sCodigoTipoCliente = "1";
        datosTransaRevePago.sCodigoSucursal = socio.CodigoSucursal.ToString();
        datosTransaRevePago.sCodigoAgencia = socio.CodigoAgencia.ToString();
        datosTransaRevePago.sCodigoProductoTN = lblCodigoProductoTN;
        datosTransaRevePago.sCodigoTransaccionTN = lblCodigoTransaccionTN;
        datosTransaRevePago.sCodigoConceptoTN = lblCodigoConceptoTN;
        datosTransaRevePago.sCuentaBancos = "0";
        datosTransaRevePago.sNumeroCuenta = numeroCuentaSocio;
        datosTransaRevePago.sIdentificacion = cedulaSocio;
        datosTransaRevePago.sNumeroComprobante = "";
        datosTransaRevePago.sValorEfectivo = totalRubros.ToString();
        datosTransaRevePago.sValorCheque = "0";
        datosTransaRevePago.sObservaciones = "Contribuyente: " + nombreSocio + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran + " REF: " + identificacionContribuyente + " CANAL: APP";
        datosTransaRevePago.sNombreMaquina = idDispositivo;
        datosTransaRevePago.sCodigoUsuario = "3";
        datosTransaRevePago.sCedulaPersonaRealizaTransa = cedulaSocio;
        datosTransaRevePago.sNombrePersonaRealizaTransa = nombreSocio;
        datosTransaRevePago.sValorTransaCodDesglose = "";

        // -- DatosComision
        DatosComision datosComision = new DatosComision();
        datosComision.sCodigoOTProductoOT = lblCodigoProductoOT;
        datosComision.sCodigoOTTransaccionesOT = lblCodigoTransaccionOT;
        datosComision.sCodigoConceptoOT = lblCodigoConceptoOT;
        datosComision.sCuentaBancosOT = "N";
        datosComision.sNumeroComprobanteOT = "";
        datosComision.sValorEfectivoOT = valorComision.ToString();
        datosComision.sValorChequeOT = "0";
        datosComision.sObservacionesOT = "Contribuyente: " + nombreSocio + " ID: " + telefonoContribuyente + " Secuencia Pago: " + secuenciaTran + " REF: " + identificacionContribuyente + " CANAL: APP";
        datosComision.sCodigoSucursalDestinoOT = "0";
        datosComision.sCodTransaOTElimina = "0";
        datosComision.dtDineroOT = null;
        datosComision.sExclusivoComision = "1";

        // DatosNotaCredito
        DatosNotaCredito datosNotaCredito = new DatosNotaCredito();
        datosNotaCredito.sCodigoProductoNC = lblCodigoProductoDT;
        datosNotaCredito.sCodigoTransaccionNC = lblCodigoTransaccionDT;
        datosNotaCredito.sCodigoConceptoNC = lblCodigoConceptoDT;
        datosNotaCredito.sNumeroCuentaNC = numeroCuentaNC;
        datosNotaCredito.sIdentificacionEmpresaNC = identificacionEmpresaNC;
        datosNotaCredito.sObservacionesNC = "Contribuyente: " + nombreSocio + " ID: " + identificacionContribuyente + " Secuencia Pago: " + secuenciaTran + " REF: " + identificacionContribuyente + " CANAL: APP";

        // DatosTransaccion
        DatosTransaccion datosTransaccion = new DatosTransaccion();
        string sTipoID = "C";
        if (cedulaSocio.Length == 13) sTipoID = "R";
        datosTransaccion.sTipoID = sTipoID; // C // R
        datosTransaccion.sIDContribuyente = cedulaSocio;
        datosTransaccion.sNombreContribuyente = nombreSocio;
        datosTransaccion.sEsSocio = "S";
        datosTransaccion.sCodigoSocio = codigoSocio;
        datosTransaccion.sPorcentajeIVA = "";
        datosTransaccion.sTotalRubros = totalRubros.ToString();
        datosTransaccion.sTotalPagar = totalPagar.ToString();
        datosTransaccion.sPlataforma = "M";
        datosTransaccion.sTelefonoContribuyente = ""; // TODO: Sacar de la BD el cel de socio
        datosTransaccion.sEmailContribuyente = emailContribuyente;
        datosTransaccion.dsRubros = "";
        datosTransaccion.sObservacionesAnula = numeroCuentaNC;
        datosTransaccion.sSecuencia = "";
        datosTransaccion.sCodigoIP = codigoEntidad;
        datosTransaccion.scanal = "5";
        datosTransaccion.sIDPropietario = identificacionContribuyente;
        datosTransaccion.sNombrePropietario = nombreContribuyente;


        clsConsultaWSem cls = new clsConsultaWSem();
        cls.guardarPagoAgil(datosTransaRevePago, datosComision, datosNotaCredito, datosTransaccion, TrnCode, secuenciaTran, rubros, sParametrosServicio,
                     out RespCode, out MappedRespCode, out Respuesta, out secuenciaPago, out RespuestaReverso);


    }

}