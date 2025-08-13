using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsComerciosSucJSON
    {
        public List<ComercioSuc> comerciosSuc { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class ComercioSuc
    {
        public string CodigoInstitucion { get; set; }
        public string NombreInstitucion { get; set; }
        public string FechaVigenciaInicial { get; set; }
        public string FechaVigenciaFinal { get; set; }
        public string ResonsableInstitucion { get; set; }
        public string CedulaResponsable { get; set; }
        public string Observaciones { get; set; }
        public string NumeroCuenta { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoSocio { get; set; }
        public string Direccion { get; set; }
        public string Estado { get; set; }
        public string Email { get; set; }
        public string Contacto { get; set; }
        public string Telefono { get; set; }
        public string QR { get; set; }
        public string QRCode { get; set; }
        public string IdentificadorQr { get; set; }
        public string TipoSuc { get; set; }
        public string ListaCorreosNot { get; set; }
    }
}
