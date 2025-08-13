using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace CapaDeDatosRecaudacionAfiliados.Models
{
    /// <summary>
    /// Descripción breve de DatosDeudor
    /// </summary>
    public class DatosDeudor
    {
        public DatosDeudor()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public string numeroCarga { set; get; }
        public string codigoInstitucion { set; get; }
        public string codigoPersona { set; get; }
        public string numeroIdentificacion { set; get; }
        public string nombres { set; get; }
        public double valor { set; get; }
        public string concepto { set; get; }
        public string email { set; get; }
        public string idEstado { set; get; }
        public string estado { set; get; }
        public string fechaVigencia { set; get; }
    }
}

