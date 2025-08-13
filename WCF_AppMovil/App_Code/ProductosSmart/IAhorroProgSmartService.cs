using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using CapaProductosSmart.Modelos;

[ServiceContract]
public interface IAhorroProgSmartService
{
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "contrato")]
    clsRespuestasJSON<string> ObtenerContrato(long codigoSocio, long numeroCuenta, decimal aportePeriodico, decimal tasaInteres,
        int numeroCuotas, int totalMeses, string sdia);

    [OperationContract]
    [WebGet(UriTemplate = "periodicidades",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON<List<Periodicidad>> ListarPeriodicidades();
    
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "tasaInteres")]
    clsRespuestasJSON<string> ObtenerTasaInteres(string codigoPeriodicidad, int numeroCuotas, decimal aportePeriodico);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "generacion")]
    clsSmartJSON<string> GenerarAhorro(long codigoSocio, decimal tasaInteres, int numeroCuotas, string codigoPeriodicidad,
        decimal aportePeriodico, string fechaPrimerDebito, int codigoProducto, long numeroCuenta, string cedulaBenefi, string apellidosBenefi,
        string nombresBenefi, string parentescoBenefi, string contrato,string sHost);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "tablaAmortiza")]
    clsRespuestasJSON<List<PagoAhorroProgSmart>> ObtenerTablaAmortiza(long codigoSocio, decimal tasaInteres, int numeroCuotas, string codigoPeriodicidad,
        decimal aportePeriodico, string fechaPrimerDebito);
}