using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CapaDatosTarjetasDeCredito
{
    public class clsWSServiciosEnLinea
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsRespNotificacionMari ConsultaMetodoPost (string sURL, string sParametros, out string sJsonResultado, out string sTipoError, out string sCodigoError, out string sDescripcionError)
        {
            sTipoError = "";
            sCodigoError = "";
            sJsonResultado = "";

            //T respt = default(T);
            clsRespNotificacionMari respt = new clsRespNotificacionMari();
            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                //request.AddHeader("Authorization", "Bearer " + token);
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                string content = response.Content;
                sJsonResultado = content;

                var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsRespNotificacionMari>(content);

                sCodigoError = sDatosLDAP.codigo_respuesta;
                sDescripcionError = sDatosLDAP.respuesta;
                sTipoError = sDatosLDAP.mensaje_respuesta;

                if (sCodigoError == null)
                    sCodigoError = "";

                if (sTipoError == null)
                    sTipoError = "";

                if (sDescripcionError == null || sDescripcionError.ToLower() == "null")
                    sDescripcionError = "";
                return respt;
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

                log.Error("Exception : WS Servicios en Linea " + ex.Message + "Número de Línea: " + linea);
                sDescripcionError = "Exception : WS Servicios en Linea...";

                return respt;
            }
        }

        public void sURL(out string sURL)
        {
            sURL = ConfigurationManager.AppSettings["urlWSServiciosEnLinea"];
            return;
        }
    }
}
