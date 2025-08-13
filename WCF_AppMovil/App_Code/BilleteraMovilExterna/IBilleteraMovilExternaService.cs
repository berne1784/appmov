using CapaDeDatosWSMunicipioCuenca;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de interfaz "IEncuestasService" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IBilleteraMovilExternaService
{
    //*************************Inicia el proceso de Pago con Codigo QR
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "qr-generation-process")]
    clsBilleteraExternaJSON GetCodigoQr(string monto, string codigoTransaccion, string codigoInstitucion, string terminal, string identificacionSocio,
                                        string identificacionCajera, string nombreCajera, string ciudad, string direccionSucursal, string nombreSucursal,
                                        string numeroSucursal, string sucursalCooperativa);

    //*************************Valida el proceso de Pago Código QR
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "qr-payment-status-validation-process")]
    InfoResponseVerifyPaymentQr ValidaPagoCodigoQr(string codigoTransaccion);

    //*************************Reversa un pago realizado por Código QR
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.WrappedRequest,
             UriTemplate = "qr-payment-reverse-process")]
    InfoResponseReversePaymentQr ReversaPagoCodigoQr(string codigoReverso, string uuidTransaccion, string terminal, string numeroFactura, string identificacionResponsable, 
                                                    string nombreResponsable, string ciudad, string direccionSucursal, string nombreSucursal, string observacion);


}
