using CapaModelo;
using System.ServiceModel;
using System.ServiceModel.Web;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de interfaz "IEncuestasService" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IEncuestasService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "encuestas")]
    clsRespuestasJSON GrabarEncuesta(string encuestaRequest);

    [WebGet(UriTemplate = "encuestas/estado/{codigoEncuesta}/{plataforma}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON VerificarEstadoEncuesta(string codigoEncuesta, string plataforma);
}
