 
using CapaModelo;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using CapaDeDatosExtremeMediator.Modelos.MunicipioMacas;
using CapaDeDatosExtremeMediator.Modelos.MunicipioGualaceo;
using CapaDeDatosExtremeMediator.Modelos.Cabecera;


[ServiceContract]
public interface IExtremeMediatorMunicipios
{

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultamacas")]
    clsRespuestasJSON<RespuestaConsultaMacas> ConsultaPagosMacas(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "pagomacas")]
    clsRespuestasJSON<RespuestaPago> GuardarPagosMacas(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                  string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                  string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros);

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "consultagualaceo")]
    clsRespuestasJSON<RespuestaProceso> ConsultaPagosGualaceo(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "pagogualaceo")]
    clsRespuestasJSON<RespuestaPago> GuardarPagosGualaceo(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                              string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                              string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros);


    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consulta")]
    clsRespuestasJSON<CabeceraExtreme> ConsultaPagosExtreme(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio);


    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "pago")]
    clsRespuestasJSON<RespuestaPago> GuardarPagos(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                          string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                          string totalRubros, string valorComision, string totalPagar, string idDispositivo, string trnCode, string numeroCuentaNC, List<Rubros> rubros);

}