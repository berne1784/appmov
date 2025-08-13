using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosEMOV.ModelosProcedimientos
{
    public class WSPagoEmov
    {
        public string Url { get; set; }
        public string Json { get; set; }
        public string CodigoError { get; set; }
        public string MensajeError { get; set; }
    }
}
