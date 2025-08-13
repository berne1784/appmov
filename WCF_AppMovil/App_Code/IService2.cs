using CapaModelo;
using CapaProductosSmart.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

[ServiceContract]
public interface IService2
{

    //************************Configuracion DPF Smart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/configuracion")]
    clsSmartJSON<ConfiguracionDPF> ConfiguracionDPFSmart(string sCodigoSocio, string sPlataforma, string sDispositivo);

    //************************Frecuencia pago DPF Smart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/frecuenciapago")]
    clsSmartJSON<List<FrecuenciaPagoDPF>> CargarFrecuenciaPagoDPF(string sCodigoSocio, string sPlataforma, string sDispositivo);

    //************************Porcentaje impuesto ret DPF Smart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/porcentajeImpRet")]
    clsSmartJSON<List<PorcentajeImpRetencionDPF>> CargarPorcentajeImpRetDPF(string sCodigoSocio, string sPlataforma, string sDispositivo);

    //************************Datos Socio DPF Smart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/datossocio")]
    clsSmartJSON<DatosSociosDPF> CargarDatosSociosDPF(string sCodigoSocio, string sPlataforma, string sDispositivo);

    //************************Parentescos DPF Smart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/parentescos")]
    clsSmartJSON<List<ParentescoDPF>> CargarParentescos(string sCodigoSocio, string sPlataforma, string sDispositivo);

    //**********************Cargar parametros certificado deposito DPF
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/certificados")]
    clsSmartJSON<CertificadoParametrosDPF> CargarCertificadoDPF(string numeroCuenta, string cproductoCO, string actividad, string codigoProducto, string codigoUsuario,
        string capital, string plazoDias, string codigoFrecuenciaPago, string codigoProcentaje, string codigoSocio, string sPlataforma, string sDispositivo);

    //**********************Generar DPFSmart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/generar")]
    clsSmartJSON<string> GenerarDPFSmart(string sSucursal, string sCodigoActFinan, string sCodigoProductoDPF,
        string sCodigoSocio, string sCuentaOrigen, string sCodigoUsuario, decimal sCapital, int sDiasPlazo, decimal sTasaInteres,
        string sTieneRet, string sFrecuenciaPago, string sCodigoReferencia, string sCodigoPorcentaje, string sNombreBenefi,
        string sCedulaBenefi, string sParentescoBenefi, string sCodParentescoBenefi, string sTipoBeneficiario, string sPlataforma,
        string sDispositivo, string sCodigoProducto, string sOficialAsesor);

    //********************Requisitos DPFSmart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/requisitos")]
    clsSmartJSON<List<RequisitosDPF>> CargarRequisitosDPF(string sCodigoSocio, string sDispositivo, string sPlataforma);

    //********************Oficiales DPFSmart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/oficiales")]
    clsSmartJSON<List<OficialesSmart>> ListarOficialesDPF();

    //********************Datos Documentos DPFSmart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/datos/documentos")]
    clsSmartJSON<List<DatosDocumentosDPF>> DatosDocumentosFirmadosDPF(string sCodigoSocio, string sFechaIncial, string sFechaFinal, string sEstado, string sDispositivo,
        string sPlataforma);

    //********************Documentos DPFSmart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/dpf/documentos")]
    clsSmartJSON<string> ObtenerDocumentoFirmadoDPF(string sCodigoSocio, string sNumeroDpf, string sCodigoDocumento, string sDispositivo, string sPlataforma);

    //********************Contrato AhorroSmart
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "smart/ahorrosmart/contrato")]
    clsSmartJSON<string> ObtenerContratoAhorroSmart(string sCodigoSocio, string sCapital, string sNumeroCuenta, string sPlazoDias, string sDispositivo, string sPlataforma);

    //***********************URL VIDEOS TUTORIALES APP WEB
    [WebGet(UriTemplate = "videotutoriales/{codigoVideoTutorial}/{tipoPlataforma}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON<string> ObtenerVideoTutorial(string codigoVideoTutorial, string tipoPlataforma);

    //************************OBTIENE SOCIO Y CUENTA DESTINO CESION DPF 
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "smart/dpf/ObtieneCuentasSocioDPF")]
    clsRespuestasJSON<ConsultaSocioDPF> ObtieneCuentasSocioDPF(string codigoidsocio);

    //************************GUARDA SOLIICTUD DE CESION DPF 
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "smart/dpf/GuardaSolicitudCesionDPF")]
    clsSmartJSON<bool> GuardaSolicitudCesionDPF(decimal codigoDPF, string tipoComprador, decimal codigoSocioCesionario, string nombres, string numeroIdentifiacion, decimal numeroCuenta, string sPlataforma, string sIdDispositivo);

    //************************OBTIENE SOLICITUDES DE CESION DPF 
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "smart/dpf/ObtieneSolicitudesCesionDPF")]
    clsRespuestasJSON<List<SolicitudCesionDPF>> ObtieneSolicitudesCesionDPF(string estado);

    //************************AUTORIZA SOLIICTUD DE CESION DPF 
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "smart/dpf/AutorizaSolicitudCesionDPF")]
    clsSmartJSON<bool> AutorizaSolicitudCesionDPF(decimal codigoSolicitudDPF, string plataforma, string idDispositivo);


    //************ Bloquear Usuario ************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "blockUser")]
    bool BlockUser(string codigoEmpresa, string codigoSocio, string estado, string codigoUsuario, string observaciones);


}
