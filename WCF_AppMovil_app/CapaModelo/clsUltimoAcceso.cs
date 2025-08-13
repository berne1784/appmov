using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsUltimoAcceso
    {
        public string FechaIngreso { get; set; }
        public string IdDispositivo { get; set; }
        public string Dispositivo { get; set; }
        public string Plataforma { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }
}
