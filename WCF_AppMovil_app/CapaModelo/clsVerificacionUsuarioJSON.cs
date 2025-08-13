using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsVerificacionUsuarioJSON : clsRespuestasJSON
    {
        public string CodigoSocio { get; set; }
        public string CodigoImagen { get; set; }
        public string Usuario { get; set; }
    }
}
