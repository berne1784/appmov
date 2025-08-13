using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using CapaDeDatosExtremeMediator.Modelos;
using CapaDeDatosExtremeMediator.Modelos.Citycom;
using CapaModelo;

/// <summary>
/// Descripción breve de IExtremeMediatorEtapa
/// </summary>
/// 
[ServiceContract]
public interface IExtremeMediatorEPublicas
{

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultaetapa")]
    clsRespuestasJSON<List<DeudasEtapa>> ConsultaPagosEtapa(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagoetapa")]
    clsRespuestasJSON<RespuestaPago> GuardarPagosEtapa(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                  string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                  string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultacisnergia")]
    clsRespuestasJSON<List<RespuestaConsultaCisnergia>> ConsultaPagosCisnergia(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "consultacisnergiaFecha")]
    clsRespuestasJSON<RespuestaFecha> ConsultaFechaCisnergia(string fechaActual);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagocisnergia")]
    clsRespuestasJSON<RespuestaPago> GuardarPagosCisnergia(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                  string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                  string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros);


    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "consultaParametrosTranvia")]
    clsRespuestasJSON<RespuestaConsultaTranvia> consultaParametrosTranvia(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagoTranvia")]
    clsRespuestasJSON<RespuestaPagoTranvia> pagoTranvia(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                  string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                  string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros,string totalTickets,string tarifas);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultaCityCom")]
    clsRespuestasJSON<RespuestaConsultaCitycom> ConsultaPagosComunes(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "pagocitycom")]
    clsRespuestasJSON<RespuestaPago> GuardarPagosCityCom(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                 string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                 string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros);

}