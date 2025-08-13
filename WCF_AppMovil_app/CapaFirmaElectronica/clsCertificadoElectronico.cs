using RestSharp;
using System;
using System.Diagnostics;
using log4net;
using System.Net;
using System.Web.UI.WebControls;

namespace CapaFirmaElectronica
{
    public static class clsCertificadoElectronico
    {
        public static void subirDocumento(string sURL, Byte[] sArchivo, out string sRespuesta, out string sMensajeError)
        {
            sRespuesta = "";
            sMensajeError = "";
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            try
            {
                string fecha = (DateTime.Now).ToString("yyyyMMdd_HHmmss");
                string nameBatch = "Hipotecario_" + Environment.MachineName + "_" + fecha;
                var client = new RestClient(sURL);
                var request = new RestRequest(Method.POST);
                request.AddHeader("cache-control", "no-cache");
                request.AddFile("comprobante", sArchivo, "");
                IRestResponse response = client.Execute(request);
                var content = response.Content;

                //var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(content);

                sRespuesta = content;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sMensajeError = "Ha ocurrido un error al momento de consumir el web services. " + ex.Message + "-" + linea;
            }
        }

        public static void subirDocumentoConPosicionFirmas(string url, PayloadFirmaDoc payload, out string sRespuesta, out string sMensajeError)
        {
            sRespuesta = "";
            sMensajeError = "";
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            try
            {
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                string body = ConvertPayloadToJSON(payload);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                //log.Info("Firma Electronica Json (Peticion) ==> " + body);
                request.RequestFormat = DataFormat.Json;
                IRestResponse response = client.Execute(request);
                var content = response.Content;
                //log.Info("Firma Electronica (Respuesta) ==> " + content);
                sRespuesta = content;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();
                sMensajeError = "Ha ocurrido un error al momento de consumir el web service firma electronica. " + ex.Message + "-" + linea;
                log.Info("Firma Electronica (Error) ==> " + sMensajeError);
            }
        }

        public static void subirDocConPosFirmasLog(string url, PayloadFirmaDoc payload, out string jsonRequest, out string jsonResponse, out string sRespuesta, out string sMensajeError)
        {
            sRespuesta = "";
            sMensajeError = "";
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            jsonRequest = null;
            jsonResponse = null;
            string body = null;
            string content = null;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                body = ConvertPayloadToJSON(payload);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                jsonRequest = body;
                request.RequestFormat = DataFormat.Json;
                IRestResponse response = client.Execute(request);
                content = response.Content;
                jsonResponse = content;
                sRespuesta = content;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();
                log.Info("Peticion Json: " + body);
                log.Info("Respuesta Json: " + content);
                sMensajeError = "Ha ocurrido un error al momento de consumir el web service firma electronica. " + ex.Message + "-" + linea;
                log.Info("Error: " + sMensajeError);
                jsonResponse = sMensajeError;
            }
        }

        public static void subirDocConPosFirmasLog(string url, PayloadFirmaDoc payload, string version, out string jsonRequest, out string jsonResponse, out string sRespuesta, out string sMensajeError)
        {
            sRespuesta = "";
            sMensajeError = "";
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            jsonRequest = null;
            jsonResponse = null;
            string body = null;
            string content = null;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                body = ConvertPayloadToJSON(payload, version);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                jsonRequest = body;
                request.RequestFormat = DataFormat.Json;
                IRestResponse response = client.Execute(request);
                content = response.Content;
                jsonResponse = content;
                sRespuesta = content;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();
                log.Info("Peticion Json: " + body);
                log.Info("Respuesta Json: " + content);
                sMensajeError = "Ha ocurrido un error al momento de consumir el web service firma electronica. " + ex.Message + "-" + linea;
                log.Info("Error: " + sMensajeError);
                jsonResponse = sMensajeError;
            }
        }


        public static string ConvertPayloadToJSON(PayloadFirmaDoc payload)
        {
            string body = "{";
            body += "\"cedula\":\"" + payload.Cedula + "\",";
            body += "\"nombre\":\"" + payload.Nombre + "\",";
            body += "\"ap1\":\"" + payload.Ap1 + "\",";
            body += "\"ap2\":\"" + payload.Ap2 + "\",";
            body += "\"direccion\":\"" + payload.Direccion + "\",";
            body += "\"telefono\":\"" + payload.Telefono + "\",";
            body += "\"ciudad\":\"" + payload.Ciudad + "\",";
            body += "\"provincia\":\"" + payload.Provincia + "\",";
            body += "\"pais\":\"" + payload.Pais + "\",";
            body += "\"email\":\"" + payload.Email + "\",";
            body += "\"usuario\":\"" + payload.Usuario + "\",";
            body += "\"password\":\"" + payload.Password + "\",";
            body += "\"nom\":\"" + payload.Nom + "\",";
            body += "\"generaFirma\":\"" + payload.GeneraFirma + "\",";
            body += "\"nomFirma\":\"" + payload.NomFirma + "\",";
            body += "\"pass\":\"" + payload.Pass + "\",";
            body += "\"emailEmpresa\":\"" + payload.EmailEmpresa + "\",";
            body += "\"emailEmpresaCopia\":\"" + payload.EmailEmpresaCopia + "\",";
            body += "\"idFirmanteEmpresa\":\"" + payload.IdFirmanteEmpresa + "\",";
            body += "\"identificador\":\"" + payload.Identificador + "\",";
            body += "\"envio\":\"" + payload.EnvioMail + "\",";
            body += "\"firmante\":\"" + payload.Firmante + "\",";
            body += "\"comprobante\":\"" + payload.ComprobanteBase64 + "\",";
            body += "\"posiciones\": {";

            body += "\"numPag\":\"" + payload.Posiciones.NumPag + "\",";
            body += "\"posx\":\"" + payload.Posiciones.Posx + "\",";
            body += "\"posy\":\"" + payload.Posiciones.Posy + "\",";
            body += "\"posxEmp\":\"" + payload.Posiciones.PosxEmp + "\",";
            body += "\"posyEmp\":\"" + payload.Posiciones.PosyEmp + "\",";
            body += "\"numPagEmp\":\"" + payload.Posiciones.NumPagEmp + "\",";
            body += "\"nomEtiquetaEmp\":\"" + payload.Posiciones.NomEtiquetaEmp + "\",";
            body += "\"nomEtiqueta\":\"" + payload.Posiciones.NomEtiqueta + "\",";
            body += "\"nomEtiqueta2\":\"" + payload.Posiciones.NomEtiqueta2 + "\"";
            body += "}";

            body += "}";

            return body;
        }

        public static string ConvertPayloadToJSON(PayloadFirmaDoc payload, string version)
        {
            string body = "{";

            switch (version)
            {
                case "5":
                    body += "\"cedula\":\"" + payload.Cedula + "\",";
                    body += "\"nombre\":\"" + payload.Nombre + "\",";
                    body += "\"codDactilar\":\"" + payload.CodDactilar + "\",";
                    body += "\"ap1\":\"" + payload.Ap1 + "\",";
                    body += "\"ap2\":\"" + payload.Ap2 + "\",";
                    body += "\"direccion\":\"" + payload.Direccion + "\",";
                    body += "\"telefono\":\"" + payload.Telefono + "\",";
                    body += "\"ciudad\":\"" + payload.Ciudad + "\",";
                    body += "\"provincia\":\"" + payload.Provincia + "\",";
                    body += "\"pais\":\"" + payload.Pais + "\",";
                    body += "\"email\":\"" + payload.Email + "\",";
                    body += "\"usuario\":\"" + payload.Usuario + "\",";
                    body += "\"password\":\"" + payload.Password + "\",";
                    body += "\"nom\":\"" + payload.Nom + "\",";
                    body += "\"generaFirma\":\"" + payload.GeneraFirma + "\",";
                    body += "\"nomFirma\":\"" + payload.NomFirma + "\",";
                    body += "\"pass\":\"" + payload.Pass + "\",";
                    body += "\"emailEmpresa\":\"" + payload.EmailEmpresa + "\",";
                    body += "\"emailEmpresaCopia\":\"" + payload.EmailEmpresaCopia + "\",";
                    body += "\"idFirmanteEmpresa\":\"" + payload.IdFirmanteEmpresa + "\",";
                    body += "\"identificador\":\"" + payload.Identificador + "\",";
                    body += "\"envio\":\"" + payload.EnvioMail + "\",";
                    body += "\"firmante\":\"" + payload.Firmante + "\",";
                    body += "\"comprobante\":\"" + payload.ComprobanteBase64 + "\",";
                    body += "\"posiciones\": {";

                    body += "\"numPag\":\"" + payload.Posiciones.NumPag + "\",";
                    body += "\"posx\":\"" + payload.Posiciones.Posx + "\",";
                    body += "\"posy\":\"" + payload.Posiciones.Posy + "\",";
                    body += "\"posxPagare\":\"" + payload.Posiciones.posxPagare + "\",";
                    body += "\"posyPagare\":\"" + payload.Posiciones.posyPagare + "\",";
                    body += "\"numPagPagare\":\"" + payload.Posiciones.numPagPagare + "\",";
                    body += "\"posxEmp\":\"" + payload.Posiciones.PosxEmp + "\",";
                    body += "\"posyEmp\":\"" + payload.Posiciones.PosyEmp + "\",";
                    body += "\"numPagEmp\":\"" + payload.Posiciones.NumPagEmp + "\",";
                    body += "\"nomEtiquetaEmp\":\"" + payload.Posiciones.NomEtiquetaEmp + "\",";
                    body += "\"nomEtiqueta\":\"" + payload.Posiciones.NomEtiqueta + "\",";
                    body += "\"nomEtiqueta2\":\"" + payload.Posiciones.NomEtiqueta2 + "\"";
                    body += "}";

                    body += "}";

                    break;
                default:
                    body = ConvertPayloadToJSON(payload);
                    break;
            }

            return body;
        }

        public static void uploadAndSignDocumentQr(string sURL, string jsonRequest, out string sRespuesta, out string sMensajeError)
        {
            sRespuesta = "";
            sMensajeError = "";
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            try
            {
                //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "*/*");
                request.AddParameter("application/json", jsonRequest, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);


                // Obtener el código de respuesta HTTP
                HttpStatusCode statusCode = response.StatusCode;
                int numericStatusCode = (int)statusCode;

                log.Info($"DESC: Petición Microservicio Firma QR. |STATUS_CODE: {numericStatusCode} \n");
                if (numericStatusCode == 200)
                {
                    // Respuesta exitosa
                    var content = response.Content;
                    sRespuesta = content;

                    //log.Info(String.Format("|DESC: Petición microservicio firma con código QR. |Código de respuesta: {0}. |Contenido de la respuesta: {1}. |URL: {2} \n", numericStatusCode, content, sURL));
                }
                else
                {
                    // Obtener el mensaje de error
                    string errorMessage = response.ErrorMessage;
                    string errorContent = response.Content;

                    sRespuesta = errorContent;

                    //log.Info(String.Format("|DESC: Petición microservicio firma con código QR. |Código de respuesta: {0}. |Mensaje de error: {1}. Contenido del error: {2}. |URL: {3} \n", numericStatusCode, errorMessage, errorContent, sURL));
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sMensajeError = "[FIRMA CON CODIGO QR]: Ha ocurrido un error al momento de consumir el web services. " + ex.Message + "-" + linea;
            }
        }
    }



    public class clsVariablesJson
    {
        public string resp { get; set; }
        public string nomFirma { get; set; }
        public string pass { get; set; }
    }

    public class PayloadFirmaDoc
    {
        public string Cedula { get; set; }
        public string Nombre { get; set; }

        public string CodDactilar { get; set; }

        public string Ap1 { get; set; }
        public string Ap2 { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Provincia { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
        public string Email { get; set; }
        public string Nom { get; set; }
        public string Usuario { get; set; }
        public string Password { get; set; }
        public string ComprobanteBase64 { get; set; }
        public string GeneraFirma { get; set; }
        public string NomFirma { get; set; }
        public string Pass { get; set; }
        public string EmailEmpresa { get; set; }
        public string EmailEmpresaCopia { get; set; }
        public string IdFirmanteEmpresa { get; set; }
        public string EnvioMail { get; set; }
        public string Identificador { get; set; }
        public string Firmante { get; set; }
        public PosicionFirma Posiciones { get; set; }

    }

    public class PosicionFirma
    {
        public string Posx { get; set; }
        public string Posy { get; set; }
        public string NumPag { get; set; }
        public string posxPagare { get; set; }
        public string posyPagare { get; set; }
        public string numPagPagare { get; set; }
        public string PosxEmp { get; set; }
        public string PosyEmp { get; set; }
        public string NumPagEmp { get; set; }
        public string NomEtiqueta { get; set; }
        public string NomEtiqueta2 { get; set; }
        public string NomEtiquetaEmp { get; set; }
    }

    public class RequestSignDocumentQr
    {
        public string nombre_documento { get; set; }
        public string id_documento { get; set; }
        public string identificacion { get; set; }
        public string usuario { get; set; }
        public string nombre_dispositivo { get; set; }
        public string ip_dispositivo { get; set; }
        public string validez_documento { get; set; }
        public string documento_base64 { get; set; }
        public string descripcion_documento { get; set; }
    }

    public class ResponseSignDocumentQr
    {
        public int code { get; set; }
        public DataSignDocumentQr data { get; set; }
        public string message { get; set; }
        public int status { get; set; }
    }

    public class DataSignDocumentQr
    {
        public string documento_base64 { set; get; }
    }
}
