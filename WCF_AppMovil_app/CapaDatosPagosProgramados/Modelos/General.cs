using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosPagosProgramados.Modelos
{
    public class General
    {
        public string deudaTotal { get; set; }
        public string tieneDeuda { get; set; }
        public string nombrePersona { get; set; }
        public string idPersona { get; set; }
        

    }

    public class respuestaProgramado
    {
        public string codRespuesta { get; set; }
        public string descripcionRespuesta { get; set; }
    }

}
