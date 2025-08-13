using CapaModelo;
using System.ServiceModel;
using System.ServiceModel.Web;
using CapaConsultas.Modelos;

[ServiceContract]
public interface IComunesSmartService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "mensajeSemillas")]
    clsRespuestasJSON<MensajesMETA> MostrarMensajeSemillas(string referencia, string productoSmart, decimal codigoSocio, string dispositivo);

    [OperationContract]
    [WebGet(UriTemplate = "datosRegCivil/{cedula}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<DatosRegCivilJson> ObtenerDatosRegCivil(string cedula);


    [OperationContract]
    [WebGet(UriTemplate = "procesarMasivoCreditoSmartFinal",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON procesaMasivo();

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "datosProcesoMasivoCreditoSmart")]
    clsRespuestasJSON datosProcesoCreditoSmart(string fecha);


}