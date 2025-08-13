using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos.MunicipioGualaceo
{

    public class RespuestaProceso
    {
        public string estado { get; set; }
        public Proceso procesos { get; set; }

        public RespuestaConsultaGualaceo respuesta { get; set; }

        public string codigoMediator { get; set; }

    }

    public class RespuestaConsultaGualaceo
    {
        public Contribuyente contribuyente { get; set; }

        public Detalles detalles { get; set; }

    }

    public class Proceso
    {
        public string claveProceso { get; set; }
        public Mensaje mensajes { get; set; }

    }

    public class Mensaje
    {
        public string identificador { get; set; }
        public string mensaje { get; set; }
        public string informacionAdicional { get; set; }
        public string tipo { get; set; }

    }

    public class Contribuyente
    {
        public string identificacion { get; set; }
        public string nombres { get; set; }
        public string direccion { get; set; }

    }


    public class Detalles
    {
        public List<Detalle> detalle { get; set; }
    }


    public class Detalle
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string descuento_recargo { get; set; }
        public string direccion { get; set; }
        public string emision { get; set; }
        public string exoneracion { get; set; }
        public string impuestoId { get; set; }
        public string interes { get; set; }
        public string referencia { get; set; }
        public string rubro { get; set; }
        public string subtotal { get; set; }
        public string valor { get; set; }
        public bool item { get; set; }


    }


}
