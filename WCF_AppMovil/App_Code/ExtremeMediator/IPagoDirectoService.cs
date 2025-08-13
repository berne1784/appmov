using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using CapaDeDatosExtremeMediator.Modelos;

[ServiceContract]
public interface IPagoDirectoService
{

    //*************************VALIDAR SI INSTITUCION TIENE PAGO DIRECO
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest,
            UriTemplate = "pagodirecto/verificarinstucion")]
    clsRespuestasJSON<InstitucionPD> VerificarInstucion(string cuentaInst, string codCuenta);



    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest,
            UriTemplate = "pagodirecto/realizarTransferencias")]
    clsRespuestasJSON<PagoDirectoResp> RealizarTransferencia(string sterminal, string scodSocio, string svalorTransfer,
                                    string snomSocio, string scedSocio, string snomRec, string scedRec, string stelSocio, 
                                    string sSenderrec, string snumCuentaOrd, string snumCuentaRec, string stipoCuentaRec,
                                    string stelefonoRec, string sobservaciones, string snumCuentaBanco, string stipoCuentaBanco,
                                    string stranPlataforma, string stranDispositivo);


}