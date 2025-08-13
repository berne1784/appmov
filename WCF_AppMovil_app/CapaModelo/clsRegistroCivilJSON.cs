using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsRegistroCivilJSON
    {
        public clsRespuestasJSON sRespuesta { get; set; }                
        public string Nombre { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }
    }

    public class DatosRegCivilJson
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }
    }
}
