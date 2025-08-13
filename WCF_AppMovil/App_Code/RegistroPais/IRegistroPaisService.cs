using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de interfaz "IEncuestasService" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IRegistroPaisService
{    
    [WebGet(UriTemplate = "ultimoPaisRegistrado/{codigoSocio}/{codigoEmpresa}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<string> ObtenerUltPaisRegistrado(string codigoSocio, string codigoEmpresa);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "contratoSalidaPais")]
    clsRespuestasJSON<string> ObtenerContratoSalidaPais(string codigoSocio, string direccionIp);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "registroSalidaPais")]
    clsRespuestasJSON RegistrarSalidaPais(string codigoSocio, int codigoEmpresa, string direccionIp, string pais);
}
