using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsFavoritosJSON
    {
        public List<Favoritos> listaFavoritos { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class Favoritos
    {
        public string CodigoProducto { get; set; }
        public string NumeroReferencia { get; set; }
        public string Descripcion { get; set; }
    }
}
