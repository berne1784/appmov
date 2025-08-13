using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using CapaModelo;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaConsultas.Modelos;

/// <summary>
/// Interfaz que implementa los endpoints para el proceso de TC
/// </summary>
/// 

[ServiceContract]
public interface ISolicitudTCService
{

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "consultapsistema")]
    clsRespuestasJSON<ParametroSistema> ConsultaParametroSistema(string idParametroSistema, string codigoCanal, string codigoProducto);


    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "consultaEquifax")]
    clsRespuestasJSON<RespuestaBuroCredito> ConsultaEquifax(string codigoSocio, string cedulaSocio, int codigoCanal, string nombreDispositivo, string usuario, string esSocio, string tipoIdentificacion);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "listarNombresPlastico")]
    clsRespuestasJSON<List<NombrePlastico>> ListarNombresPlastico(string codigoSocio);

    //---SOLICITUD, DONDE SE CREA EL CLIENTE Y GENERACION DEL PLASTICO EN CAPTEC
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "crearTarjetaCreditoSysCard")]
    clsRespuestasJSON<RespCreacionTCSocio> CrearTCSocio(string codigoSocio, string cedulaSocio, string codigoSucursal, string tipoPago,
                                                        string formaPago, string direccionEntrega, string nombrePlastico, int cupoAsignado,
                                                        string ctaAhorroSocio, string nombreDispositivo, string codigoLugar, string callePrin,
                                                        string numeroCasa, string calleSec, string referencia, string tipoLugarEntrega, string email,
                                                        string canal);

    //---SOLO PARA GUARDAR DATOS DE LA SOLICITUD, NO CREA NI GENERA EL PLASTICO EN CAPTEC
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "generaSolicitudTC")]
    clsRespuestasJSON<RespCreacionTCSocio> GenerarSolicitud(string codigoSocio, string cedulaSocio, string codigoSucursal, string tipoPago,
                                                    string formaPago, string direccionEntrega, string nombrePlastico, int cupoAsignado,
                                                    string ctaAhorroSocio, string nombreDispositivo, string codigoLugar, string callePrin,
                                                    string numeroCasa, string calleSec, string referencia, string tipoLugarEntrega, string email,
                                                    string canal, string tipoSolicitud, string estadoSolicitud,
                                                    string ipOrigen, string imei, string sistemaoperativo, string codigoUsuario, string sOficialAsesor );

    //--Metodo que valida los requisitos del MODELO DE TC (Solicitud TC).
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "verificaRequisitosSolicitudTC")]
    clsRespuestasJSON<VeredictoRequisitosSolicitudTC> VerificaRequisitosSolicitud(string codigoSocio, int codigoProducto, decimal montoSolicitado, int canal, int usuario, int sucursalUsuario);

    //--Metodo que valida las políticas del MODELO DE TC (Solicitud TC).
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "verificaPoliticasSolicitudTC")]
    clsRespuestasJSON<VeredictoPoliticasSolicitudTC> VerificaPoliticasModeloTC(long codigoSocio, int codigoProducto, decimal montoSolicitado, int paso, int canal, long usuario, string terminal, long idConsulta, int sucursalUsuario);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "consultarDireccionSocio")]
    clsRespuestasJSON<DireccionSocio> consultaDireccionSocio(string codigoSocio, string tipoDireccion);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "listarCuentasSocio")]
    clsRespuestasJSON<List<CuentasSocios>> ListarCuentasSocio(string codigoSocio);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "listarLugares")]
    clsRespuestasJSON<List<Lugar>> ListarLugares(string descripcion, int offset = 0, int numberOfRows = 10);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "listarAgencias")]
    clsRespuestasJSON<List<Agencias>> ListarAgencias(string codigoEmpresa);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "listarAgenciasCiudad")]
    clsRespuestasJSON<List<Agencias>> ListarAgenciasCiudad(string codigoEmpresa, string codigoCiudad, string codigoProvincia);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "listarCiudades")]
    clsRespuestasJSON<List<Ciudades>> ListarCiudades(string codigoEmpresa);


    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "validaConsultaEquifax")]
    clsRespuestasJSON ValidaConsultaEquifax(string codigoSocio, string cedula);

    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "contrato")]
    clsRespuestasJSON<string> ObtenerContrato(string codigoLugar, string tipoDireccion, long codigoSocio);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "ReprocesaConsultasEquifax")]
    clsRespuestasJSON<RespuestaBuroCredito> ReprocesaConsultaEquifax(string codigoSocio, string cedulaSocio, int codigoCanal, string nombreDispositivo,
                                                                     string usuario, string codigoIdentificacion, int codigoAgencia, int codigoSucursal, string esSocio);

    [WebGet(
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "ReprocesaTramaEquifax360")]
    clsRespuestasJSON ReprocesaTramaEquifax360();

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "ReimprimirSolicitudTC")]
    clsRespuestasJSON ReimprimeSolicitudTC(string sNroSolicitud, string codigoSocio);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "DigitalizarDocSolicitudTC")]
    clsRespuestasJSON DigitalizarDocSolicitudTC(string sNroSolicitud, string codigoSocio);

    //--WS que obtiene los datos para el flujo de solicitud (ctas socio, forma de pago, fecha corte y fecha de pago)
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "DatosSolicitud")]
    clsRespuestasJSON<InfoSolicitudTC> ObtieneDatosSolicitud(string codigoSocio);

    //--WS que valida si los requisitos de SOLICITUD del socio se analiza por Modelo de TC o con el flujo anterior.
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "SwitchVerificaRequisitos")]
    clsRespuestasJSON<bool> SocioTipoAnalisisSolicitud(string codigoSocio);


    //--WS para testear el Modelo de TC con Socios especificos.
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "MasivoModeloTC")]
    clsRespuestasJSON TestingModeloTC();

    //--WS para consulta API Modelo TC
    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest,
     UriTemplate = "ConsumeApiModelo")]
    clsRespuestasJSON<ResponseModeloTC> RequestModelTC(long codigoSocio, string cedula, int canal, long usuario, string numeroSolicitud, string terminal, long idConsulta);

    // Seguro de desgravamen
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "consultasegutotcpendiente")]
    RespConsentimiento ConsultaSeguroTcPendiente(string codigoSocio);

    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "registrosegutotcpendiente")]
    clsRespuestasJSON RegistroSeguroTcPendiente(string codigoSocio, string codigoCanal, string ipRegistro, string imei, string sistemaOperativo, string dispositivo, string obsevaciones);

    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "consultasegutodesgravamentc")]
    RespConsentimiento ConsultaSeguroDesgravamenTc(string codigoSocio);


}
