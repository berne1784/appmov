using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeNotificaciones
{
    public class ParametrosCorreo
    {
        public string Remitente { get; set; }
        public string CorreoDestino { get; set;  }
        public string Asunto { get; set; }
        public string Contenido { get; set; }          
        public string RutaEncabezado { get; set; }
        public string RutaPiePagina { get; set; }
        public List<string> RutasArchivosAdjuntos { get; set; }
        public string ServerWebMail { get; set; }
        public string ServerWebPassword { get; set; }
        public string Host { get; set; }
        public int Puerto { get; set; }
        public bool Ssl { get; set; }
    }
}
