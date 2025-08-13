 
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


[ServiceContract]
public interface IExtremeMediatorService
{

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultacomision")]
    clsRespuestasJSON<DataComision> ConsultaComision(string entidad);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "consultaopcionespago")]
    clsRespuestasJSON<List<OpcionesPago>> ConsultaOpcionesPago(string codigoEntidad);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "consultafavoritospago")]
    clsRespuestasJSON<List<Favorito>> ConsultaFavoritosPago(string codigoSocio, string codigoProducto);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "mantenimientofavoritospago")]
    clsRespuestasJSON MantenimienoFavoritosPago(string codigoFavSocio, string codigoSocio, string codigoProducto, string numSecuencia, string descripcion, string opcion);




}