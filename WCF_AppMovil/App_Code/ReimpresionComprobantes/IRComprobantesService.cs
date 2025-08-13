//using CapaDeDatosReimpresionComprobantes.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Descripción breve de IReimpresionComprobantes
/// </summary>
/// 

[ServiceContract]
public interface IRComprobantesService
{

    [OperationContract]
    [WebGet(UriTemplate = "listarTipoComprobantes/{nivel}/{codTipoComprobante}",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<clsTipoComprobantes>> ListarTipoComprobantes(string nivel, string codTipoComprobante);

    [OperationContract]
    [WebGet(UriTemplate = "listarCategoriasPagoServicios",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<clsCategoriaPagoServicios>> ListarCategoriasPagoServicios();

    [OperationContract]
    [WebGet(UriTemplate = "listarServiciosPagos/{grupo}/{tipoPago}",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<clsServiciosPagos>> ListarServiciosPagos(string grupo, string tipoPago);

    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest,
          UriTemplate = "listarPagosSocio")]
    clsRespuestasJSON<List<PagosSocio>> ListarPagosSocio(long entidad, long codigoSocio, string finicio, string ffinal, string filtroServicio);

    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "listarPagosSocioFacilito")]
    clsRespuestasJSON<List<PagosSocioFacilito>> ListarPagosSocioFacilito(string idProducto, long codigoSocio, string finicio, string ffinal);


    [WebInvoke(Method = "POST",
         BodyStyle = WebMessageBodyStyle.Wrapped,
         UriTemplate = "comprobantePagosServicios-pdf")]
    Stream ObtenerComprobantePdfPagosServiciosBytes(string codigoCliente, string cliente, string titularCta, string plataforma, string subtotal, string comision, string total, string fpago, string detallePago, string canal, string codigoMovimiento, string xml_reply_pagos, string idProducto);

    //---Para obtener el Comprobante de Pago de Servicios en Base64
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "comprobantes/pdf")]
    clsRespuestasJSON<string> ObtenerDocumentoDPF(string codigoSocio, string codigoCliente, string cliente, string titularCta, string plataforma, string subtotal, string comision, string total, string fpago, string detallePago, string canal, string codigoMovimiento, string idProducto, string xml_reply_pagos);

    [WebInvoke(Method = "POST",
     BodyStyle = WebMessageBodyStyle.Wrapped,
     UriTemplate = "comprobanteTransferencias-pdf")]
    Stream ObtenerDocumentoTransferenciasBytes(string nomOrdenante, string ctaOrigen, string entidadOrigen, string nomBeneficiario, string ctaDestino, string entidadDestino,
                                               string monto, string concepto, string fecha, string maquina, string codigoMovimiento);

    //---Para obtener el Comprobante de Pago de Transferencias en Base64
    [WebInvoke(Method = "POST",
       ResponseFormat = WebMessageFormat.Json,
       RequestFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "comprobanteTransferencias/pdf")]
    clsRespuestasJSON<string> ObtenerDocumentoTransferenciaPDF(string codigoSocio, string nomOrdenante, string ctaOrigen, string entidadOrigen, string nomBeneficiario, string ctaDestino, string entidadDestino,
                                                               string monto, string concepto, string fecha, string maquina, string codigoMovimiento);

    //---Para obtener el Comprobante de Pago de Transferencias en Base64 el mismo diseño de la Crea Virtual
    [WebInvoke(Method = "POST",
       ResponseFormat = WebMessageFormat.Json,
       RequestFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Wrapped,
       UriTemplate = "comprobanteTransferenciasWeb/pdf")]
    clsRespuestasJSON<string> ObtenerDocumentoTransferenciaPDFWeb(string sCodigoSocio, string sCodigoMovimiento, string sTipoTransferencia);


    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "listarTransferenciasSocio")]
    clsRespuestasJSON<List<TransferenciasSocio>> ListarTransferenciasSocio(long codigoSocio, string finicio, string ffinal);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "listarPagosMCuencaEmovSocio")]
    clsRespuestasJSON<List<PagosMCuencaEmovSocio>> ListarPagosMCuencaSocio(long codigoSocio, string finicio, string ffinal, long entidad);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "listarPagosCentroSur")]
    clsRespuestasJSON<List<PagosSocioBaniosCentroSur>> ListarPagosSocioCentroSur(long codigoSocio, string finicio, string ffinal);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "listarPagosBanios")]
    clsRespuestasJSON<List<PagosSocioBaniosCentroSur>> ListarPagosBanios(long codigoSocio, string finicio, string ffinal);

    /****************************************************
    *          Reimprimir Comprobantes INICIO WEB
    ***************************************************/
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "ReimpresionComprobanteSPI")]
    clsRespuestasJSON<clsDatosComprobante> GeneraComprobanteSPI(string sTipo, string sCodigoMovimiento, string codigoSocio);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "ReimpresionComprobantePagoTCExterno")]
    clsRespuestasJSON<clsDatosComprobante> GeneraComprobantePagoTCExterno(string sTipo, string sCodigoMovimiento, string codigoSocio);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "ReimpresionComprobantePagoDirecto")]
    clsRespuestasJSON<clsDatosComprobante> GeneraComprobantePagoDirecto(string sTipo, string sCodigoMovimiento);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "ReimpresionComprobanteTrxInterna")]
    clsRespuestasJSON<clsDatosComprobante> GeneraComprobanteTrxInterna(string sCodigoMovimiento, string sCodigoSocio);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.Wrapped,
      UriTemplate = "DownloadComprobanteTransferencia")]
    Stream DownloadComprobanteTransferencia(string sTipo, string sCodigoMovimiento, string codigoSocio, string tipoComprobante);

    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "GeneraComprobantesTransMasivo")]
    clsRespuestasJSON GeneraComprobantesTrxsMasivo(string sCodigoSocio, string sFechaInicio, string sFechaFinal);

    /****************************************************
     *           Reimprimir Comprobantes WEB FIN
     ***************************************************/

    //---Endpoint para enmascarar una cuenta bancaria o número de tarjeta. La cuenta bancaria o número de tarjeta se debe enviar cifrada
    [WebInvoke(Method = "POST",
      ResponseFormat = WebMessageFormat.Json,
      RequestFormat = WebMessageFormat.Json,
      BodyStyle = WebMessageBodyStyle.WrappedRequest,
      UriTemplate = "EnmascararCtasNumTarjetas")]
    clsRespuestasJSON<String> EnmascararCtaBancariaNumTarjeta(string CtaBancariaNumTarjeta);
}