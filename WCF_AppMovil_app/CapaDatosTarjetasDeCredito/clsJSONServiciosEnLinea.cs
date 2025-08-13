using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito
{
    public class clsJSONServiciosEnLinea
    {
    }

    // ***JSON Envio Notificaciones Mari
    public class DatosNotificacionJSON
    {
        public string canal { get; set; }
        public string origen { get; set; }
        public string template { get; set; }
        public string tipoBusqueda { get; set; }
        public string filtro { get; set; }
        public string celular { get; set; }
        public List<VariablesWhatsAppMari> listVariables { get; set; }
    }

    public class VariablesWhatsAppMari
    {
        public string text { get; set; }
    }

    public class clsRespNotificacionMari
    {
        public string codigo_respuesta { get; set; }
        public string mensaje_respuesta { get; set; }
        public string respuesta { get; set; }
        public string respuesta_adicional { get; set; }
    }

    public class clsRespuestasJSONSEL
    {
        public string codigo_respuesta { get; set; }
        public string mensaje_respuesta { get; set; }
        public string respuesta { get; set; }
        public string respuesta_adicional { get; set; }

        public static clsRespuestasJSONSEL Build()
        {
            return new clsRespuestasJSONSEL
            {
                codigo_respuesta = "0",
                mensaje_respuesta = "",
                respuesta = "",
                respuesta_adicional = ""
            };
        }
    }

    public class clsRespuestasJSONGen<Type>
    {
        public clsRespuestasJSONSEL sRespuesta { get; set; }
        public Type sPayload { get; set; }

        public static clsRespuestasJSONGen<Type> Build()
        {
            return new clsRespuestasJSONGen<Type>
            {
                sRespuesta = clsRespuestasJSONSEL.Build(),
                sPayload = default(Type)
            };
        }
    }
}
