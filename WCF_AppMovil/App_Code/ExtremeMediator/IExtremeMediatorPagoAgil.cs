using CapaDeDatosExtremeMediator.Modelos;
using CapaDeDatosExtremeMediator.Modelos.PagoAgil;
using CapaModelo;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using System.Web.Script.Services;

/// <summary>
/// Descripción breve de Class1
/// </summary>
[ServiceContract]
public interface IExtremeMediatorPagoAgil
{
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "consultaPagoAgil")]
    clsRespuestasJSON<RespuestaConsultaServicios> ConsultaPagoAgil(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagosAgil")]
    clsRespuestasJSON<RespuestaPago> GuardarPagosAgil(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                  string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                  string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros);

    //Lista de productos Facilito2
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ProductosPagoAgil")]
    clsFacilitoJSON ListaProductosPagoAgil(string sServicio);

}