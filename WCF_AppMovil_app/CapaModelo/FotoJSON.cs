using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class FotoJSON
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public FotoModel fotoModel { get; set; }
    }

    public class FotoModel
    {
        public bool update { get; set; }
        public string photo { get; set; }
    }
}
