using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Descripción breve de ICommonsService
/// </summary>
/// 

[ServiceContract]
public interface ICommonsService
{
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "consultapsistema")]
    clsRespuestasJSON<ParametroSistema> ConsultaParametroSistema(string idParametroSistema, string codigoCanal, string codigoProducto);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "versionapp")]
    VersionAPPResp ObtenerVersionAPP(string versionAPP, string dispositivo, string plataforma);

    [WebInvoke(Method = "POST",
     ResponseFormat = WebMessageFormat.Json,
     RequestFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.Wrapped,
     UriTemplate = "guardaversionapptienda")]
    clsRespuestasJSON GuardaVersionAppTienda(string versionAPP, string versionIos, string versionAndroid, string descripcion, string actualizar, string mensaje);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "verificatipopagotc")]
    clsRespuestasJSON<ActualizacionTipoDebitoTC> VerificaModoDebitoTC(string codigoSocio, string codigoEmpresa);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "actualizatipopagotc")]
    clsRespuestasJSON ActualizarTipoPagoTC(string codigoSocio, string codigoTipoPago);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "historicotipopagotc")]
    clsRespuestasJSON MantHistoricoTipoPagoTC(string codigoSocio, string codigoTipoPago, string dispositivo, int codigoCanal, int modificaTipoPago);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "obtienemensajemantenimiento")]
    clsRespuestasJSON ObtieneMensajeMantenimiento(string idParametrosSistemaFechas, string idParametrosSistemaMensaje, string canal, string codigoProducto);

    // Metodo para registrar la aceptacion de terminos y condiciones de la app crea
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "TerminosCondiciones")]
    clsRespuestasJSON RegistarTerminosCondiciones(string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "TerminosCondicionesSinMail")]
    clsRespuestasJSON<TerminosCondiciones> RegistarTerminosCondicionesSinMail(string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones);


    [OperationContract]
    [WebGet(UriTemplate = "consultaTerminosCondiciones",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON ConsultaTerminosCondiciones();

    //************************Obtener contrato app web
    [OperationContract]
    [WebGet(UriTemplate = "getContratoAppWeb/{sIdentificacion}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON<string> GetContratoAppWeb(string sIdentificacion);

    [OperationContract]
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "formasPago")]
    clsFormaPago ListarFormasPago();
    //**************OBTIENE LOS DATOS DEL USUARIO APLICACION***
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "LoginUsrApp")]
    DatosUsuarioAplicacion LoginCipher(string sUser, string sRol);

    // Registro de dispositivo movil
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "setDispositivo")]
    clsRespuestasJSON SetDispositivo(RegistroDispositivo registroDispositivo);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "ConvierteBase64ToPdf")]
    clsRespuestasJSON ConvierteBase64ToPdf(string sql);

    // Consentimiento ley proteccion de datos
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "consultaConsentimientoLeyDatos")]
    RespConsentimiento ConsultaConsentimientoLeyDatos(string identificacion);


    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "guardarConsentimientoLeyDatos")]
    clsRespuestasJSON GuardarConsentimientoLeyDatos(string codigoSocio, string canal, string dispositivo, string contrato);
    //************************* Obtener los cupos 
    [OperationContract]
    [WebGet(UriTemplate = "cupoTran/{codigoSocio}/{numeroCuenta}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    List<int> GetCupoTrn(string codigoSocio, string numeroCuenta);

    //************************* Parametrizar los cupos 
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "setCupos")]
    Boolean SetCupos(int codigoSocio, int intValue, int extValue, int numeroCuenta,
        string informacionDisp, string modeloDis, string ip, string uuid, string sistemaOperativo);

    //************************* Obtener los cupos 
    [OperationContract]
    [WebGet(UriTemplate = "cupos",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    string[] Cupos();



    //--Valida si el socio esta fallecido. WS Registro Civil
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "validaSocioFallecido")]
    clsRespuestasJSON<string> ValidaSocioFallecido(string cedula, long codigoSocio);


    //-- Convivencia
    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "fotopersonavimacoopv4")]
    clsRespuestasJSON<string> fotoPersonaVimaCoop(string codigoPersona);


    //************************* Mensaje APP
    [OperationContract]
    [WebGet(UriTemplate = "mensajenuevaapp",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON MensajeNuevaAPP();

}

