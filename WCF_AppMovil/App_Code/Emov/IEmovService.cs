using CapaDeDatosEMOV;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

[ServiceContract]
public interface IEmovService
{
    [WebGet(UriTemplate = "tiposBusqueda",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsEmovJSON<List<TipoBusquedaEmov>> ObtenerTiposBusqueda();

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultas")]
    clsEmovJSON<RespConsultaEmov> Consultar(string codigoSocio, string idDispositivo, string codigoUsuario, string referencia, string tipoBusqueda, string sucursalSocio, string plataforma);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagos")]
    clsEmovJSON<RespPagoEmov> Pagar(decimal totalRubros, decimal totalRubrosManuales, decimal totalPagar,
            string idDispositivo, string plataforma, string numeroCuentaSocio, string referencia,
            string secuenciaConsulta, List<RequestPagoEmovEmail.RubroEmov> rubros);



    [WebInvoke(Method = "POST",
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "comprobante-pdf")]
    Stream ObtenerComprobantePdfBytes(int secuenciaConsulta, string tipo, string referencia);

}