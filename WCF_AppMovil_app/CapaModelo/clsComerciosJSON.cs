using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsComerciosJSON
    {
        public List<Comercio> comercios { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class Comercio
    {
        public string CodigoInstitucion { get; set; }
        public string NombreInstitucion { get; set; }
        public string ClaveInstitucion { get; set; }
        public string Estado { get; set; }
        public string FechaVigenciaInicial { get; set; }
        public string FechaVigenciaFinal { get; set; }
        public string ResonsableInstitucion { get; set; }
        public string CedulaResponsable { get; set; }
        public string Observaciones { get; set; }
        public string NumeroCuenta { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoSocio { get; set; }
        public string Email { get; set; }
        public string Imagen { get; set; }
    }
}
