using CapaDeDatosCreaServicios.Modelo;
using CapaModelo;
using System;
using System.ServiceModel;
using System.ServiceModel.Web;


[ServiceContract]
public interface ICreaService
{

    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "EstadoEcoSoc")]
    clsEstadoEconomico UsuarioEstadoEconomico(string CodigoSocio);

    [OperationContract]
    [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         RequestFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Wrapped,
         UriTemplate = "EstadoEcoSocJur")]
    clsEstadoEconomico UsuarioEstadoEconomicoJur(string CodigoSocio);


    [OperationContract]
    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "CuentasOrigen")]
    CuentasCreaModel CuentasOrigen(string sTipo);




}