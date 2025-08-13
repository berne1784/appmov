using RestSharp;
using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Script.Serialization;

namespace CapaDeDatosVimaCoopV4
{

    public class clsWSVimaCoop
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static CustomResponse Post(string url, string body)
        {
            CustomResponse customResponse = new CustomResponse();
            var request = (HttpWebRequest)WebRequest.Create(url);


            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            /*ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.DefaultConnectionLimit = 9999;*/

            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(body);
                streamWriter.Flush();
                streamWriter.Close();
            }
            using (WebResponse response = request.GetResponse())
            {
                using (Stream strReader = response.GetResponseStream())
                {
                    if (strReader == null)
                        return customResponse;
                    using (StreamReader objReader = new StreamReader(strReader))
                    {
                        string responseBody = objReader.ReadToEnd();
                        // Do something with responseBody
                        Console.WriteLine(responseBody);

                        var cookies = response.Headers.GetValues("Set-Cookie");
                        if (cookies != null && cookies.Length > 0)
                            customResponse.cookie = cookies[0].Replace("; httponly", "");

                        customResponse.body = responseBody;
                        return customResponse;
                    }
                }
            }
        }

        // Token para transacciones en VIMACOOP v4
        public void ObtenerToken(string sURL, out string token, out string cookie)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"];
                var userService = ConfigurationManager.AppSettings["userWSDocumentologia"];
                var passwordService = ConfigurationManager.AppSettings["passwordWSDocumentologia"];

                var urlconsumo = urlService + sURL;

                LoginVimaCoop loginVimaCopp = new LoginVimaCoop();
                loginVimaCopp.codigoRol = 1;
                loginVimaCopp.codigoAgencia = 1;
                loginVimaCopp.usuario = userService;
                loginVimaCopp.codigoPeriodo = null;
                loginVimaCopp.clave = passwordService;
                loginVimaCopp.forzarCierreSesiones = true;

                var sParametros = new JavaScriptSerializer().Serialize(loginVimaCopp);
                log.Info("JSON_REQUEST_RG_CORE...:" + sParametros + "\n");

                CustomResponse customResponse = Post(urlconsumo, sParametros);

                RespuestaLogin respuesta = RespuestaLogin.FromJson(customResponse.body);
                if (respuesta.Codigo != 0)
                {
                    log.Error("[MS-Seguridades]:" + respuesta.Codigo + "|" + respuesta.Mensaje);

                    token = "";
                    cookie = "";
                    return;
                }
                log.Info("****** TOKEN V4 Socio > ");
                token = respuesta.Resultado.Token;
                cookie = customResponse.cookie.Replace("refreshToken=", "").Split(';')[0];      
            }
            catch (Exception ex)
            {
                log.Error("ObtenerToken VIMA COPP > " + ex.Message);
                token = "";
                cookie = "";
            }
        }

        // Obtiene imagen documentologia VIMACOOP v4
        public string ObtenerImagenDocumentologia(string urlService, string sToken, string sCookie)
        {
            try
            {
                urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"] + urlService;
                RespDocumentologia respDocu = new RespDocumentologia();

                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                var handler = new HttpClientHandler();
                using (var httpClient = new HttpClient(handler))
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sToken);
                    var cookieContainer = new CookieContainer();
                    var cookie = new Cookie("refreshToken", sCookie);
                    cookieContainer.Add(new Uri(urlService), cookie);

                    handler.CookieContainer = cookieContainer;

                    using (var apiResp = httpClient.GetAsync(urlService).ConfigureAwait(false).GetAwaiter().GetResult())
                    {
                        if (!apiResp.IsSuccessStatusCode)
                        {
                            throw new Exception($"{apiResp.StatusCode} - {apiResp.Content}");
                        }

                        log.Info("****** ObtenerImagenDocumentologia V4 Socio > "+ urlService);

                        string strResponse = apiResp.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();

                        var respuestaDocu = new JavaScriptSerializer().Deserialize<RespDocumentologia>(strResponse);

                        log.Info("****** ObtenerImagenDocumentologia V4 Socio > " + urlService + " --  " + strResponse);

                        if (respuestaDocu == null)
                        {
                            log.Error("ObtenerImagenDocumentologia VIMA COPP > Sin respuesta" + strResponse);
                            return "";
                        }

                        if (respuestaDocu.codigo == "-1")
                        {
                            log.Error("ObtenerImagenDocumentologia VIMA COPP > " + strResponse);
                            return "";
                        }


                        log.Info("ObtenerImagenDocumentologia VIMA COPP > OK ");
                        return respuestaDocu.resultado.bytesFile;
                    }
                }
            }
            catch(Exception ex)
            {
                log.Error("ObtenerImagenDocumentologia > " + ex.Message);
                return "";
            }
        }


        // Actualiza datos de personas en VIMACOOP v4
        public String ActulizarPersonaNatural(string sURL, string sToken, PersonaNatural persona)
        {

            string resp = "";

            try
            {

                var urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"];

                var urlconsumo = urlService + sURL;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var sParametros = new JavaScriptSerializer().Serialize(persona);

                var client = new RestClient(urlconsumo);
                client.Timeout = -1;
                var request = new RestRequest(Method.PUT);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", "Bearer " + sToken);
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                string content = response.Content;

                var sRespLoginVima = new JavaScriptSerializer().Deserialize<RespLoginVimaCopp>(content);
                if (sRespLoginVima.codigo == 0)
                {
                    resp = sRespLoginVima.resultado.token;
                }

            }
            catch (Exception ex)
            {
                log.Error("ActulizarPersonaNatural VIMA COPP > " + ex.Message);
                resp = "";
            }

            return resp;
        }

        //************************************
        //  Procesos para actulizar datos 
        //************************************


        // Guardar imagen base 64
        public RespuestaArchivos guardarImagenDocumentologia(string sURL, string sToken, byte[] archivo)
        {

            try
            {

                var urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"];

                var urlconsumo = urlService + sURL;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                GuardarArchivo archivoform = new GuardarArchivo();
                archivoform.formFile = new ByteArrayContent(archivo);

                var sParametros = new JavaScriptSerializer().Serialize(archivoform);

                var client = new RestClient(urlconsumo);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                request.AddHeader("Authorization", "Bearer " + sToken);
                IRestResponse response = client.Execute(request);
                string content = response.Content;

                var respuesta = new JavaScriptSerializer().Deserialize<RespuestaArchivos>(content);
                if (respuesta.codigo == "0")
                {
                    return respuesta;
                }

            }
            catch (Exception ex)
            {
                log.Error("ObtenerToken VIMA COPP > " + ex.Message);
                return null;
            }
            return null;
        }

        // Consultar persona natural
        public RespuestaConsultaPersonaNatural consultaPersonaNatural(string sURL, string sToken, int codigoSocio)
        {

            try
            {
                ConsultaPersonaNatural consultaPersonaNatural = new ConsultaPersonaNatural();
                consultaPersonaNatural.codigoPersona = codigoSocio;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"];

                var urlconsumo = urlService + sURL;

                var sParametros = new JavaScriptSerializer().Serialize(consultaPersonaNatural);

                var client = new RestClient(urlconsumo);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", "Bearer " + sToken);
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                string content = response.Content;

                content = content.Replace("'", "");
                content = content.Replace("null", "999999999");

                //  sCuerpo = sCuerpo.Replace("%CELLPHONE%", cellPhone);

                var respuestaConsultaPersonaNatural = new JavaScriptSerializer().Deserialize<RespuestaConsultaPersonaNatural>(content);
                if (respuestaConsultaPersonaNatural.codigo == "0")
                {
                    return respuestaConsultaPersonaNatural;
                }
            }
            catch (Exception ex)
            {
                log.Error("ConsultaPersonaNatural VIMA COPP > " + ex.Message);
                return null;
            }

            return null;
        }

        // Actuliza datos de Persona Natural
        public RespuestaActualizaPersonasNaturales actualizaPersonaNatural(string sURL, string sToken, PutPersonaNatural putPersonaNatural)
        {

            try
            {

                var urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"];
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var urlconsumo = urlService + sURL;

                var sParametros = new JavaScriptSerializer().Serialize(putPersonaNatural);

                sParametros = sParametros.Replace("999999999", "null");

                var client = new RestClient(urlconsumo);
                client.Timeout = -1;
                var request = new RestRequest(Method.PUT);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", "Bearer " + sToken);
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                string content = response.Content;

                var respuestaActualizaPersonasNaturales = new JavaScriptSerializer().Deserialize<RespuestaActualizaPersonasNaturales>(content);
                if (respuestaActualizaPersonasNaturales.codigo == "0")
                {
                    return respuestaActualizaPersonasNaturales;
                }
            }
            catch (Exception ex)
            {
                log.Error("ConsultaPersonaNatural VIMA COPP > " + ex.Message);
                return null;
            }

            return null;
        }

        // Actualiza ID de documento en Oracle
        public RespuestaDocumentos actualizaDocumentologia(string sURL, string sToken, Documentos documento)
        {
            try
            {

                var urlService = ConfigurationManager.AppSettings["urlWSDocumentologia"];
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var urlconsumo = urlService + sURL;

                var sParametros = new JavaScriptSerializer().Serialize(documento);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(urlconsumo);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", "Bearer " + sToken);
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                string content = response.Content;

                var respuestaDocumentos = new JavaScriptSerializer().Deserialize<RespuestaDocumentos>(content);
                if (respuestaDocumentos.codigo == "0")
                {
                    return respuestaDocumentos;
                }
            }
            catch (Exception ex)
            {
                log.Error("ConsultaPersonaNatural VIMA COPP > " + ex.Message);
                return null;
            }

            return null;
        }



    }
}
