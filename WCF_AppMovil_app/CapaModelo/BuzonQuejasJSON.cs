using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class BuzonQuejasJSON
    {
        public string CodigoSocio { get; set; }
        public string CodigoSucursalSocio { get; set; }
        public string CodigoMotivo { get; set; }
        public string Observaciones { get; set; }
        public string PlataformaMotivo { get; set; }
        public string Plataforma { get; set; }
        public string IdDispositivoTerminal { get; set; }
        public string CodigoAgencia { get; set; }
        public string NombrePersonal { get; set; }
    }

    public class TipoMotivoQuejaJSON
    {
        public List<TipoMotivoQueja> Motivos { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class TipoMotivoQueja
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
