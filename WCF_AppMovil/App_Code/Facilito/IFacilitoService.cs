using CapaModelo;
using System;
using System.ServiceModel;
using System.ServiceModel.Web;


[ServiceContract]
public interface IFacilitoService
{
    //***METODO PARA LISTAR VALORES DE RECARGAS
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ValoresRecargas")]
    clsFacilitoJSON ListaValoresRecargas(string sIdProducto);

    //Lista de productos Facilito
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ProductosFacilito")]
    clsFacilitoJSON ListaProductos(string sServicio);

    //Lista de productos Facilito2
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ProductosFacilito2")]
    clsFacilitoJSON ListaProductos2(string sServicio);

    //***METODO PARA LA CONSULTA DE PLANES DE CELULARES
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ConsultaRecargas")]
    clsFacilitoJSON GuardarConsultaV2(string idProducto, string sCodigoProducto, string sNumeroCelular);

    //***METODO PARA LA CONSULTA DE RISE
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ConsultaRISE")]
    clsFacilitoJSON GuardarConsultaRise(string idProducto, string sCodigoProducto, string sNumeroCelular, string sTipoServicio, string sTipoRubro);

    //***METODO PARA LA CONSULTA DE IESS
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ConsultaIESS")]
    clsFacilitoJSON GuardarConsultaIESS(string idProducto, string sCodigoProducto, string sReferencia);

    //***METODO PARA LA CONSULTA DE ETAFASHION
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ConsultaETAFASHION")]
    clsFacilitoJSON GuardarConsultaETAFASHION(string idProducto, string sCodigoProducto, string sReferencia);

    //***METODO PARA LA CONSULTA PENSIONES ALIMENTICIAS
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ConsultaPENSIONES")]
    clsFacilitoJSON GuardarConsultaPENSIONESALIMENTICIAS(string idProducto, string sCodigoProducto, string sReferencia, string sNumeroCuotasPenAli, string sIDOrdenPenAli);

    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "consultas/morona/v2")]
    clsFacilitoJSON GuardarConsultaMoronaV2(string idProducto, string sCodigoProducto, string sNumeroCelular);

    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "pagos/morona/v2")]
    clsFacilitoGuardarPago RegistrarPagoMoronaV2(string idProducto, string sCodigoProducto, string sXML_DATA, string sTipoServicio, string sCedula, string sNombreDuenio, string sNumeroCelular,
                                        decimal sValorPagado, decimal sValorComision, decimal sValorTotal, string sSecuenciaAdquiConsul, string sNombreProducto, string sNumCuentaDepositoSocio,
                                        string sServicio, string sPlataforma, string sCodigoMaquina);

    //***METODO PARA GUARDAR EL PAGO DE LOS SERVICIOS
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "GuardarPagos")]
    clsFacilitoGuardarPago RegistrarPago(string idProducto, string sCodigoProducto, string sXML_DATA, string sTipoServicio, string sCedula, string sNombreDuenio, string sNumeroCelular,
                                        decimal sValorPagado, decimal sValorComision, decimal sValorTotal, string sSecuenciaAdquiConsul, string sNombreProducto, string sNumCuentaDepositoSocio,
                                        string sServicio, string sPlataforma, string sCodigoMaquina);

    //***METODO PARA GUARDAR EL PAGO DE LOS PENSIONES ALIMENTICIAS
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "GuardarPagosPENSIONES")]
    clsFacilitoGuardarPago RegistrarPagoPENSIONESALIMEN(string idProducto, string sCodigoProducto, string sXML_DATA, string sTipoServicio, string sCedula,
                                                        string sNombreDuenio, string sNumeroCelular, decimal sValorPagado, decimal sValorComision,
                                                        decimal sValorTotal, string sSecuenciaAdquiConsul, string sNombreProducto, string sNumCuentaDepositoSocio,
                                                        string sServicio, string sPlataforma, string sCodigoMaquina, string sNumeroCuotasPenAli,
                                                        string sIDOrdenPenAli);
     //*** Actualizar Favoritos 28/09/2022
    [OperationContract]
    [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         RequestFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Wrapped,
         UriTemplate = "ActualizarFavoritos")]
    clsRespuestasJSON MantenimientoFavoritos(string sCodSocio, string sCodProd, string sNumRef, string sDescripcion, string sNumRefN, string sDescripcionN);
}