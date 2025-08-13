using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CapaDatosTarjetasDeCredito
{
    public class clsWSEstadosCuentaTC
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public string ConsultaMetodoGet(string URL, string usuario, string password, out string sDescripcionError)
        {
            sDescripcionError = "";
            string documento64String;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(URL);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(usuario + ":" + password)));
                IRestResponse response = client.Execute(request);

                if (response.StatusCode.ToString().Trim().ToUpper() == "OK")
                {
                    byte[] fileContents = null;
                    fileContents = client.DownloadData(request);

                    System.IO.Stream fs = new MemoryStream(fileContents);
                    System.IO.BinaryReader br = new System.IO.BinaryReader(fs);
                    Byte[] bytes = br.ReadBytes((Int32)fs.Length);
                    documento64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    return documento64String;
                }
                else if(response.StatusCode.ToString().Trim().ToUpper() == "NOTFOUND")
                {
                    string contentResp = response.Content;
                    int iposY = 0;
                    int iposX = 0;

                    iposX = contentResp.IndexOf(@"<s:message>") + 11;
                    iposY = contentResp.IndexOf("</s:message>");
                    contentResp = contentResp.Substring(iposX, iposY - iposX);
                    sDescripcionError = "No existe Estado de Cuenta para la fecha seleccionada";
                    log.Info("NOTFOUND WS: DOCUMENTO NO ENCONTRADO  |DES.ERROR: " + contentResp + "\n\n");
                    return null;
                }
                else
                {
                    string contentResp = response.Content;
                    int iposY = 0;
                    int iposX = 0;

                    iposX = contentResp.IndexOf(@"<s:message>") + 11;
                    iposY = contentResp.IndexOf("</s:message>");
                    contentResp = contentResp.Substring(iposX, iposY - iposX);

                    sDescripcionError = "Ha ocurrido un errror al obtener el Estado de Cuenta";
                    log.Info("ERROR WS: NO SE PUEDE OBTENER EL DOCUMENTO PDF  |DES.ERROR: " + contentResp + "\n\n");
                    return null;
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

                log.Error("Exception : WS OBTIENE PDF ESTADO DE CUENTA TC |DES.ERROR: " + ex.Message + "|Número de Línea: " + linea + "\n\n");

                sDescripcionError = "WS Exception : Ha ocurrido un error al obtener el Estado de Cuenta";
                return null;
            }
        }
    }
}
