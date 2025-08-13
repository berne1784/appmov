using System.Collections.Generic;

namespace CapaModelo
{
    public class EncuestaJSON
    {
        public int CodigoParamEncuesta { get; set; }
        public string CodigoTerminal { get; set; }
        public string Observaciones { get; set; }        
        public List<CuestionarioJSON> Cuestionario { get; set; }
    }

    public class CuestionarioJSON
    {
        public int CodigoPregunta { get; set; }
        public int CodigoElemento { get; set; }
        public string InfoAdicional { get; set; }
    }
}
