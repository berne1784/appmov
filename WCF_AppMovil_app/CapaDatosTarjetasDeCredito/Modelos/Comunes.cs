using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    public class Comunes
    {
    }

    public class CredencialesCaptec
    {
        public string URL { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }
    }

    public class ReponseDocSeguro
    {
        public string code { get; set; }
        public string message { get; set; }
        public string status { get; set; }
        public DataDocSeguro data { get; set; }
    }

    public class DataDocSeguro
    {
        public string PDF_BASE64 { get; set; }
    }

    public class PlazoDiferido
    {
        public string id { get; set; }
        public string descripcion { get; set; }
    }
}
