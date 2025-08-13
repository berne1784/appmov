using CapaDeDatosWSMunicipioCuenca;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de interfaz "IEncuestasService" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IMunicipioCuencaService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultaRubros")]
    clsRespuestasJSON<List<clsConsultaDatos>> Consulta(string sIdentificacion, string sMaquina);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagos")]
    clsRespuestasJSON<secuenciaPago> Guardar(string NumeroCuentaSocio, string Referencia, string SecuenciaConsulta, string IdentificacionContribuyente, string NombreContribuyente,
                                                    Decimal TotalRubros, Decimal ValorComision, Decimal TotalPagar, string Maquina, string Plataforma, List<RequestPagoDetalleMunicipio> Detalle);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "datosImpresion")]
    clsRespuestasJSON<DatosComprobante> datosImpresion(string SecuenciaPago);    
}
