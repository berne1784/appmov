using CapaDeDatosWSMunicipioCuenca;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de interfaz "IEncuestasService" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IBilleteraMovilService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultaMoviminetos")]
    clsRespuestasJSON<List<MovimientosBilleteraMovil>> ConsultaMovimientos(string codigoProducto, string numeroCuenta, string fechaInicio, string fechaFin);

    //*************************COMERCIOS TRANSFERENCIAS INTERNAS
    [OperationContract]
    [WebGet(UriTemplate = "comercios/{sCodigoInstitucion}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsComerciosJSON ListaComercios(string sCodigoInstitucion);

    //*************************COMERCIOS - GER QR
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "comerciosSuc")]
    clsComerciosSucJSON ListaSucursales(string sCodSocio, string sCuenta);


    //*************************COMERCIOS - ADD CONVENIO APP
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "AddComercioApp")]
    clsRespuestasJSON<string> AddComercioApp(string sCodSocio, string sCuenta, string sCedSocio, string sNombreSocio, string sEstEncrypt);


    //*************************COMERCIOS AFILIADOS
    [OperationContract]
    [WebGet(UriTemplate = "comercios",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    CategoriasConComercios ComerciosAfiliados();

    //*************************COMERCIOS AFILIADOS
    [OperationContract]
    [WebGet(UriTemplate = "ImgComercios/{cbsCodigo}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    List<string> ImgComercios(string cbsCodigo);

    //*************************COMERCIOS AFILIADOS - SOLICITUD AFILIACION
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "afiliacionComercio")]
    bool SolicitudAfiliacionComercio(string codeSocio, string store, string nameAffiliated, string cellPhone, string city, string address);

    //*************************COMERCIOS AFILIADOS - SOLICITUD AFILIACION
    [OperationContract]
    [WebGet(UriTemplate = "logosComercios/{tipo}/{codigo}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    List<LogosComercios> LogosComercios(string tipo, string codigo);

    //************************* Promocion Billetera Primera Vez


    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "primera_vez")]
    clsRespuestasJSON PromoBilleteraOnce(string codigoSocio, string numeroCuenta, string infoDispositivo, string valueTrans);

    //************************* Promociones obtenidas por el socio

    [OperationContract]
    [WebGet(UriTemplate = "get_promociones/{cbsCodigoSocio}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    PremiosObtenidos GetPromoBilletera(string cbsCodigoSocio);

    /**
     * Obtener los beneficios de los comercios.
     */
    [OperationContract]
    [WebGet(UriTemplate = "get_beneficios/{codigoEntidad}/{codigoSucursal}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    string GetBeneficios(string codigoEntidad, string codigoSucursal);


    //*************************COMERCIOS AFILIADOS
    [OperationContract]
    [WebGet(UriTemplate = "batchDevolucionPromo",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    string BatchDevolucionPromo();

}
