using CapaDatosPagosProgramados.Modelos;
using CapaDeDatosExtremeMediator.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Descripción breve de IPagosProgramados
/// </summary>
[ServiceContract]
public interface IPagosProgramadosService
{
    [OperationContract]
    [WebGet(UriTemplate = "listarCategoriasPagoServicios",
     ResponseFormat = WebMessageFormat.Json,
     BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<clsCategoriaPagoServicios>> ListarCategoriasPagoServicios();

    [OperationContract]
    [WebGet(UriTemplate = "listarServiciosPagos/{grupo}",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<clsServiciosPagos>> ListarServiciosPagos(string grupo);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "consultageneral")]
    clsRespuestasJSON<General> ConsultaGeneral(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta,
        string referencia, string codSocio, string categoria, string servicio, string empresa);

    [OperationContract]
    [WebGet(UriTemplate = "ListarCodigoMediator/{idEntidad}",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<CodigosMediator>> ListarCodigoMediator(string idEntidad);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "generarContratoProgramado")]
    clsRespuestasJSON<respuestaProgramado> generarContratoProgramado(string codigoSocio, string formaPago, string cuentaTarjetaDebito, string categoriaId, string servicioId, string empresaId, string referenciaServicio, string descripcionServicio, string finicio,
                                                 string ffinal, string contratoIndefinido, string estado, string emailNotificador, string tipoReferencia, string empresaNombre, string categoriaNombre,
                                                 string cuentaTarjeta, string nombreDeudor, string idDeudor, string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estadoPP,
                                               string observaciones);

    [OperationContract]
    [WebGet(UriTemplate = "listarPagosContratos/{codigoSocio}",
   ResponseFormat = WebMessageFormat.Json,
   BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<ListaContratos>> listarPagosContratos(string codigoSocio);

    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "eliminarContratoProgramado")]
    clsRespuestasJSON<respuestaProgramado> eliminarContratoProgramado(string codigo_contrato, string codigoSocio);

    [OperationContract]
    [WebGet(UriTemplate = "listarHistorialPagos/{codigoSocio}/{empresa}/{categoria}/{finicio}/{ffinal}",
   ResponseFormat = WebMessageFormat.Json,
   BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<historialPagos>> listarHistorialPagos(string codigoSocio, string empresa, string categoria, string finicio, string ffinal);

    [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         RequestFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.WrappedRequest,
         UriTemplate = "contrato")]
    clsRespuestasJSON<string> ObtenerContrato(string formaPago, string categoria, string servicio, string referencia, long codigoSocio, string cuentaTarjeta, string fechaFin, long canal);
}
