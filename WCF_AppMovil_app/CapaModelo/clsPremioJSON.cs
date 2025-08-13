using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsPremioJSON
    {
        public List<Premio> premios { get; set; }
        public List<PremioEquivalente> premiosEquivalentes { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class Premio
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Valor { get; set; }
        public string Foto { get; set; }
        public string Caracteristica { get; set; }
        public string Texto { get; set; }
        public string Nuevo { get; set; }
    }

    public class PremioEquivalente
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Valor { get; set; }
        public string Foto { get; set; }
        public string Tipo { get; set; }
        public string Predeterminado { get; set; }
        public string Orden { get; set; }
    }

    public class Puntaje
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public string puntos { get; set; }
    }
}
