using CapaDeDatosRecaudacionAfiliados.Models;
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
public interface IRecaudacionAfiliadosService
{

    [OperationContract]
    [WebGet(UriTemplate = "listarInstituciones",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<Instituciones>> ListarInstituciones();

    [WebInvoke(Method = "POST",
    ResponseFormat = WebMessageFormat.Json,
    RequestFormat = WebMessageFormat.Json,
    BodyStyle = WebMessageBodyStyle.WrappedRequest,
    UriTemplate = "ConsultaDeuda")]
    clsRespuestasJSON<List<DatosDeudor>> ConsultaValoresRecaudacion(string sFiltro, string sDato, string sCodigoInstitucion);

    //************************GUARDAR TRANSFERENCIAS INTERNAS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabarTransInterna")]
    clsRespuestaGrabaTransInt GrabarPagoVarios(string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                            string sValTrans,
                                            string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                            string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                            string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                            string sErrorDescripcion, string sCliIdentificacionDestino,
                                            string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                            string sCliCodigoCore, string sInOut, string sTipoTransferencia, string sRubros,
                                            string sInstitucion, string sEmailOpcional, string sCodigoCanal, string sCuentaTarjetaPago, string sFormaPago,
                                            string sDatosTC);



}