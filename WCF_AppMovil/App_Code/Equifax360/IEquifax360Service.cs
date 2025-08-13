using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using CapaDatosEquifax360.Models;

/// <summary>
/// Descripción breve de IEquifax360
/// </summary>
/// 

[ServiceContract]
public interface IEquifax360Service
{

    [WebInvoke(
        Method = "POST",
        RequestFormat = WebMessageFormat.Json,
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "ConsultaEquifax360")]
    clsRespuestasJSON<ModelEquifax360> ConsultaEquifax360(long codigoSocio, string cedula, string tipoDocumento, int canal, long codigoUsuario, int esSocio, int codigoProducto, string nombreDispositivo, bool complete);

    [WebInvoke(
        Method = "POST",
        RequestFormat = WebMessageFormat.Json,
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "MasivoConsultaEquifax360")]
    clsRespuestasJSON MasivoConsultaEquifax360(int codigoProducto, string nombreArchivo, bool existeArchivo, int numeroLote, int sleep, int cantidadLote, int personalizaBatch, string fechaReproceso);

    [WebInvoke(
        Method = "POST",
        RequestFormat = WebMessageFormat.Json,
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "ReprocesaTramasEquifax360")]
    clsRespuestasJSON<ModelEquifax360> ReprocesaTramasEquifax360(long codigoSocio, string cedula);

    [WebInvoke(
        Method = "POST",
        RequestFormat = WebMessageFormat.Json,
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "ReprocesaTramasEquifax360Masivo")]
    clsRespuestasJSON ReprocesaTramasEquifax360Masivo();

    [WebInvoke(
        Method = "POST",
        RequestFormat = WebMessageFormat.Json,
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "ObtieneAudiEq360")]
    clsRespuestasJSON<List<AuditoriaMasivoEq360>> ObtieneListadoAudEq360(int numeroLote);
}