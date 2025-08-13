using CapaModelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Servicio para compartir los comprobantes en la app
/// </summary>
/// 

[ServiceContract]
public interface IRCompartirComprobantesService
{

    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "getCompartirComprobanteSolicitudAtm")]
    Stream ComprobanteSolicitudAtm(string numeroAutorizacion, string apellidosNombres, string identificacion, string valor, string fechahora, string fechahorafin);



    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "getComprobantesApp")]
    Stream getComprobantesApp(ComprobanteAppData comprobanteAppData);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "getComprobanteTranvia")]
    Stream GetComprobanteTranvia(ComprobanteTranvia comprobanteTranvia);




}