using CapaModelo;
using CapaSeguridadesAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

[ServiceContract]
public interface IRefreshTokenService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "refresh")]
    clsRespuestasJSON<RefreshTokenResp> ObtenerNuevoJWT(string token);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "update")]
    clsRespuestasJSON<RefreshTokenResp> SolicitudGenerarJWTToken(string sesion);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "verificar")]
    clsRespuestasJSON<RefreshTokenResp> GenerarJWTToken(string sesion, string codigo, string device);

}
