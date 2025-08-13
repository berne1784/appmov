using CapaModelo;
using System.ServiceModel;
using System.ServiceModel.Web;
using CapaProductosSmart.Modelos;
using CapaConsultas.Modelos;
using CapaDeDatosCredito.Modelos;
using System.Collections.Generic;
using CapaWebServicesEQUIFAX;
using System;

[ServiceContract]
public interface ICreditoSmartService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "datosMaximosProducto")]
    clsRespuestasJSON<DatosMaximosProductoCredito> ObtenerDatosMaximosProducto(int codigoProducto);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "datosProductoSocio")]
    clsRespuestasJSON<DatosProductoSocioCredito> ObtenerDatosProductoSocio(int codigoProducto, long codigoSocio, int tipoCredito);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "datosProducto")]
    clsRespuestasJSON<DatosProductoCredito> ObtenerDatosProducto(int codigoProducto, long codigoSocio, int tipoCredito);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "ObtenerDatosProductoCredito")]
    clsRespuestasJSON<DatosProductoCredito> ObtenerDatosProducto1(int codigoProducto, long codigoSocio, int tipoCredito);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "datosPlazoMaximo")]
    clsRespuestasJSON<int> ObtenerPlazoMaximo(decimal montoSolicitado, decimal codigoSocio);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "datosProdPlazoMaximo")]
    clsRespuestasJSON<int> ObtenerProdPlazoMaximo(decimal montoSolicitado, decimal codigoSocio, decimal codigoProducto);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "datosRangosMaximosCredito")]
    clsRespuestasJSON<DatosMaximosProductoCredito> ObtenerRangoDatosMaximosCredito(decimal montoSolicitado);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "analisisDatosSocio")]
    clsRespuestasJSON ejecutarAnalisisDatosSocio(string codigoSocio, string cedulaSocio);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "veredictoRequisitos")]
    clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP");

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "veredictoNewRequisitos")]
    clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP");

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "veredictoNewRequisitos2")]
    clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos2(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, string numCredNovado1, string numCredNovado2, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP");

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "obtenerScoreEquifax")]
    clsRespuestasJSON<DatosScoreCredito> ObtenerScoreEquifax(long codigoSocio, string cedulaSocio, int codigoProducto,
        decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP");

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultarScoreEquifax")]
    clsRespuestasJSON<DatosScoreCredito> ConsultarScoreEquifax(long codigoSocio, string cedulaSocio, int codigoProducto,
        decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP");

    [OperationContract]
    [WebGet(UriTemplate = "mensajesCreditoPreAprobado/{codigoSocio}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<MensajesMETA> ObtenerMensajeCredPreAprobado(string codigoSocio);
    
    [OperationContract]
    [WebGet(UriTemplate = "tiposGarantia",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<CredTipoGarantia>> ObtenerTiposGarantias();

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "tiposGarantiasSocio")]
    clsRespuestasJSON<List<CredTipoGarantia>> ObtenerTiposGarantiasSocio(string tipoCredito, decimal sNumeroCredNovado1, decimal sNumeroCredNovado2);

    [OperationContract]
    [WebGet(UriTemplate = "garantiasDisponibles/{codigoProducto}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<CredGarantia>> ObtenerGarantiasDisponibles(string codigoProducto);

    [OperationContract]
    [WebGet(UriTemplate = "garantiasDisponiblesTipo/{codigoProducto}/{tipoCredito}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest)]
      clsRespuestasJSON<List<CredGarantia>> ObtenerGarantiasDisponiblesTipo(string codigoProducto,string tipoCredito);
    

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "verificaNewCondicionesGarantia")]
    clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCondicionesGarantia(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, string numCredNovado1, string numCredNovado2, decimal refGarantia, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP");

    [OperationContract]
    [WebGet(UriTemplate = "verificacionCondicionCertAporta",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON VerificarCondicionCertAporta();


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generacionCreditoSmart")]
    clsRespuestasJSON GenerarCreditoSmart(string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1, string numCredNovado2, string sOficialAsesor);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generacionNewCreditoSmart")]
    clsRespuestasJSON GenerarNewCreditoSmart(string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1, string numCredNovado2, string sOficialAsesor, string tasaInteres);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "notificarCredSmartSocio")]
    clsRespuestasJSON Notificar_DocCredSmart_Socio(string numeroCred, string codProdCreditoSmart, string tipoGarantia, string codProdGarantia, string refGarantia,
       string sCodSocio);

    //*******************************************************************************
    //--------------------Auxiliar---------------------------------------------------
    //*******************************************************************************
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generarDocsCreditoSmart")]
    clsRespuestasJSON GenerarDocsCredSmart(string numeroCred, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1, string numCredNovado2, string sOficialAsesor, string tasaInteres, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generarSolCreditoSmart")]
    clsRespuestasJSON GenerarSolCredSmart(string numeroCred, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1, string numCredNovado2, string sOficialAsesor, string tasaInteres, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generarTablaCreditoSmart")]
    clsRespuestasJSON GenerarTabCredSmart(string numeroCred, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1, string numCredNovado2, string sOficialAsesor, string tasaInteres, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal);

    //********************************************************************************
    //*********************************PAGOS DE CREDITO*******************************
    //********************************************************************************
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/precancelacion")]
    clsRespuestasJSON<ComprobPagoCredito> RealizarPrecancelacionCredito(int codigoMoneda, long codigoSocioDeudor, long numeroCredito,
        decimal valorTotal, long numeroCuentaDebito, int codigoSucursalDeudor, int codigoConceptoPrecancela,
        int codigoSubconceptoPrecancela, string observaciones, string idDispositivo, int codigoTipoInstFinan,
        string nombreInstFinan, string cuentaCorrienteInstFinan, string plataforma);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/anticipoCuotas")]
    clsRespuestasJSON<ComprobPagoCredito> RealizarAnticipoPagoCuotasCredito(int codigoMoneda, decimal valorPago, long codigoSocioDeudor,
        long nroCredito, long nroCuenta, int codigoSucursalDeudor,
        string observaciones, int codigoConceptoPrecancela, int nroCuotasPaga, string idDispositivo, string plataforma);

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "creditos/anticipoCuotas/valorAPagar")]
    clsRespuestasJSON<decimal> ObtenerValorAPagarCuotas(long numeroCredito, int nroCuotas, int codigoMoneda);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/conceptosPrecancela")]
    clsRespuestasJSON<List<ConceptoPrecancela>> ObtenerConceptosPrecancela();

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/subconceptosPrecancela")]
    clsRespuestasJSON<List<SubconceptoPrecancela>> ObtenerSubConceptosPrecancela(int codigoConcepto);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/vigentes")]
    clsRespuestasJSON<List<CreditoVigente>> ObtenerCreditosVigentes(int codigoMoneda);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/infoCredito")]
    clsRespuestasJSON<DatosCreditoPC> ObtenerInfoCredito(long numeroCredito, int codigoMoneda);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/valoresCredito")]
    clsRespuestasJSON<ValoresCredito> ObtenerValoresCredito(long numeroCredito);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/precancelacion/terminos")]
    clsRespuestasJSON<string> ObtenerTerminosPrecancelacion(long numeroCredito);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/anticipoCuotas/terminos")]
    clsRespuestasJSON<string> ObtenerTerminosAnticipoCuotas(long numeroCredito, decimal valorAnticipo);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/precancelacion/terminosup")]
    clsRespuestasJSON<TerminosCredito> ObtenerTerminosPrecancelacionPopUp(long numeroCredito);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/anticipoCuotas/terminosup")]
    clsRespuestasJSON<TerminosCredito> ObtenerTerminosAnticipoCuotasPopUp(long numeroCredito, decimal valorAnticipo);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "creditos/testCorreo")]
    clsRespuestasJSON<string> EnviarCorreoTest(long codigoSocio, string base64Pdf);

    /*******************
     Lista de oficiales credito 
     */

    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "creditos/oficiales")]
    clsRespuestasJSON<List<OficialesSmart>> ListarOficialesCredito();

    /*******************
    Lista de oficiales credito ListarOficialesTarjetasCredito
    */

    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "creditos/oficialestc")]
    clsRespuestasJSON<List<OficialesSmart>> ListarOficialesTarjetasCredito();

    /*******************
     Prueba de vida
     */

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "obtenerTokenPV")]
    clsRespuestasJSON<string> ObtenerTokenPV();

   

    /*******************
     Actualizacion del Registro Civil
     */

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "actualizaValidacionSmart")]
    clsRespuestasJSON<string> ActualizaRegistroCivil(string codigoDactilar);

    /*******************
     Actualizacion del Registro Civil
     */

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "validacionCreditoSmart")]
    clsRespuestasJSON<string> ValidacionCreditoSmart();

    /*******************
     Actualizacion del Registro Civil
     */

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "verificarSocioVV")]
    clsRespuestasJSON VerificarSocioValidacionVida();

    /*******************
     Verificacion pago de anticipo de couta credito por mes
     */

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "creditos/verificacionPagoAnticipoCuotasCreditoMes")]
    clsRespuestasJSON<bool> VerificacionPagoAnticipoCuotasCreditoMes(long nroCredito);

    /*******************
     Verificacion de acceso a anticipo de credito
     */

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "creditos/verificacionAccesoAnticipoCredito")]
    clsRespuestasJSON<bool> VerificacionAccesoAnticipoCredito(string codigoSocio);


}