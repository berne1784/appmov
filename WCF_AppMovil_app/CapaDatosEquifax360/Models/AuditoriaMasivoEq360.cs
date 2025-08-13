using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosEquifax360.Models
{
    public class AuditoriaMasivoEq360
    {
        public string Id { get; set; }
        public string IdConsultaEquifax { get; set; }
        public string CodgoSocio { get; set; }
        public string Cedula { get; set; }
        public string FechaSistema { get; set; }
        public string FechaConsulta { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoError { get; set; }
        public string DescripcionError { get; set; }
        public string NumeroLote { get; set; }
    }
}
