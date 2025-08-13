using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaModelo;

namespace CapaDatosRespuestas
{
    public class DatosUsuario
    {
        public Usuario _usuario { get; set; }
        public clsRespuestasLogin Respuesta { get; set; }
    }
    public class clsRespuestasLogin : clsRespuestas
    {        
        public string Mensaje { get; set; }
    }
}
