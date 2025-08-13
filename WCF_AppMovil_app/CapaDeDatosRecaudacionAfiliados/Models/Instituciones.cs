using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CapaDeDatosRecaudacionAfiliados.Models
{
    /// <summary>
    /// Descripción breve de Instituciones
    /// </summary>
    public class Instituciones
    {
        public Instituciones()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public string codigo { get; set; }
        public string nombre { get; set; }
        public string representante { get; set; }
        public string lugarDireccion { get; set; }
        public string callePrin { get; set; }
        public string calleSecu { get; set; }
        public string numeroCasa { get; set; }
        public string sector { get; set; }
        public string barrio { get; set; }
        public string referencia { get; set; }
        public string ruc { get; set; }
        public string ctaRecaudacion { get; set; }
        public string codProducto { get; set; }
        public string codTransaccion { get; set; }
        public string codConcepto { get; set; }
        public string email { get; set; }
    }
}

