using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos
{
    public class PagoDirecto
    { }
    public class Instituciones
    {
        public string entidad { get; set; }
        public string ord { get; set; }
        public string rec { get; set; }
        public string ababin { get; set; }
        public string nombre { get; set; }
    }

    public class TipoCuentas
    {
        public string desc { get; set; }
        public string nombre { get; set; }
    }


}
