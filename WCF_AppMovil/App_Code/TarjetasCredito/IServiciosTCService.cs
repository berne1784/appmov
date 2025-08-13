using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using CapaModelo;
using CapaDatosTarjetasDeCredito.Modelos;

/// <summary>
/// Descripción breve de IServiciosTCService
/// </summary>
/// 

[ServiceContract]
public interface IServiciosTCService
{
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "ConsultaSaldosTC")]
    clsRespuestasJSON<clsSaldosTarjetCredito> ConsultaSaldosTC(string codigoSocio, string cedula);

    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "ConsultarSaldosTCAvance")]
    clsRespuestasJSON<clsDatosTarjetasSocio> ConsultarSaldosTCAvance(string cedula);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "datosAvancesTC")]
    clsRespuestasJSON<clsInfoAvancesTC> ConsultaDatosAvancesTC(string idTarjeta, string valorAvance, string plazo);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "registraAvanceTC")]
    clsRespuestasJSON RegistraAvanceTC(string idTarjeta, string valorAvance, string plazo, string formaPago, string codigoSucursal, string nombreMaquina,
                                       string canal, string codigoSocio, string cupoDisponible, clsInfoAvancesTC infoAvance);

    //--WS para consultar el valor total a Diferir
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "consultaDiferidos")]
    clsRespuestasJSON<clsRespValoresDiferir> ConsultaDiferidosTC(string codigoSocio, string cedula);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "validaMontoDiferir")]
    clsRespuestasJSON ValidaMontoDiferirTC(string codigoSocio, string valorMinimo, string valorTotal, string valorDiferido);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "registraDiferidoTC")]
    clsRespuestasJSON RegistraDiferidoTC(string idTarjeta, string valorMinimo, string valorTotal, string valorDiferido,
                                         string plazo, string codigoSucursal, string nombreMaquina, string canal,
                                         string codigoSocio, string formaPago, string codigoAgencia, clsInfoAvancesTC tablaAmortizacion,
                                         int tipoDiferido, List<MovimientosCicloDiferir> listaMovimientosCiclo);


    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "consultaEstadoTC")]
    clsRespuestasJSON ConsultaEstadoTC(string codigoSocio, string cedula);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "consultaMovimientosCaptec")]
    clsRespuestasJSON<List<clsRespMovimientosTC>> ConsultaMovimientosTCCaptec(string codigoSocio, string cedula, string finicio, string ffinal);


    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "consultaMovimientosLocal")]
    clsRespuestasJSON<List<clsRespMovimientosTC>> ConsultaMovimientosTCLocal(string codigoSocio, string cedula, string finicio, string ffinal);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "registraPagoTC")]
    clsRespuestasJSON RegistraPagoTC(string codigoSocio, string idTarjeta, string numtarjetaEnmascarada, string valorPago, string codigoSucursal, string nombreMaquina, string canal, string motivoPago);

    [OperationContract]
    [WebGet(UriTemplate = "fechasExpiracionTC",
    ResponseFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<FechaExpiracionTC> ListarMesAnioValidaTC();

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "validacionesAvancesTC")]
    clsRespuestasJSON ValidacionesAvances(string codigoSocio, string mesExpTC, string anioExpTC, string cupoDisponible, string valorAvance, string idTarjeta);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "tablaComisionAvancesTC")]
    clsRespuestasJSON<string> ObtenerTablaComisionAvancesTC(int codigoDocumento);

    [OperationContract]
    [WebGet(UriTemplate = "tablaComisionAvancesTC2",
    ResponseFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<DataTablaComisionAvances> ObtenerDataTablaComisionAvancesTC();

    [OperationContract]
    [WebGet(UriTemplate = "fechasConsultaEstadoCtaTC",
    ResponseFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<MesesConsultaEstadoCtaTC> ListarFechasConsultaEstadoCtaTC();

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "obtenerEstadoCuentaTC/pdf")]
    clsRespuestasJSON<string> GenerarEstadoCuentaTC(string aniomes, string anio, string mes, string cedula);

    [OperationContract]
    [WebGet(UriTemplate = "listadoPaises",
    ResponseFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<Pais>> ListarPaises();

    //---Consulta las tarjetas de crédito que el Socio posee.
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "consultaTarjetasSocio")]
    clsRespuestasJSON<List<clsTarjetasActivasPagos>> ConsultaEstadoTCCaptec(string cedula, string codigoSocio);

    //---Verifica la fecha de expiración de la TC
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "validacionFechaExp")]
    clsRespuestasJSON validacionFechaExp(string codigoSocio, string mesExpTC, string anioExpTC, string idTarjeta);

    //---Devuelve el estado de DIFERIDOS por Socio
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "obtieneEstadoDiferido")]
    clsRespuestasJSON<List<string>> ObtieneEstadoDiferidos(string codigoSocio, List<ListadoDiferidos> listado);

    //---Devuelve listado de Fechas de Pago, aplica para Avances y Deferidos
    [WebGet(ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "obtieneFechasPago/plazo/{plazo}")]
    clsRespuestasJSON<List<FechasPago>> ObtienesFechasPagoTC(string plazo);


    //---Reversa un avance
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "reversarAvance")]
    clsRespuestasJSON<String> ReversarAvance(string codigoSocio, string idTarjeta, string numeroAutorizacion, int canal, string terminal);

    //---Listar consumos para diferidos
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "consultaMovimientosCiclo")]
    clsRespuestasJSON<List<MovimientosCicloDiferir>> ConsultaMovimientosCicloDiferir(string codigoSocio, string cedula);

    //---Listar plazo diferido por monto
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "obtienePlazoDiferirPorMonto")]
    clsRespuestasJSON<List<PlazoDiferido>> ObtienePlazosDiferidos(string monto, string modulo);

    //---Actualiza movimientos ciclo luego de realizar el Diferido por Consumo
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "actualizaMovimientosCiclo")]
    clsRespuestasJSON ActualizaMovimientoCiclo(string codigoSocio, string idTarjeta, List<MovimientosCicloDiferir> lista);
}