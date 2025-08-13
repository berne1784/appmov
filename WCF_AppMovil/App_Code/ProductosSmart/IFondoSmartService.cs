using CapaModelo;
using System.ServiceModel;
using System.ServiceModel.Web;

[ServiceContract]
public interface IFondoSmartService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "configuracion")]
    clsSmartJSON<ConfiguracionFondoSmart> ObtenerConfiguracion(int codigoSocio, int cuentaSocio, int plazoMeses, decimal monto);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generacionFondoSmart")]
    clsSmartJSON<string> GenerarFondoSmart(int codigoProducto, long numeroCuentaAhorros, int plazoMeses, decimal monto, decimal tasaInteres, string fechaVencimiento,
        string host, string plataforma, string observaciones);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "datosFondoSmart")]
    clsSmartJSON<DatoFondoSmart> DatosFondoSmart(string codigoSocio, string numeroCuentaFS);
}