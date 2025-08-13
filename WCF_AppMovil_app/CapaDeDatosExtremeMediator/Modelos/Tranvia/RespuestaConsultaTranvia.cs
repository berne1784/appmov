using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos
{

    //JSON de CONSULTA
    public class RespuestaConsultaTranvia
    {
        public bool estado { get; set; }
        public data data { get; set; }
        public string mensaje { get; set; }

    }

    public class data
    {
        public int vigencia { get; set; }
        public string horario_servicio { get; set; }
        public int nro_ticket { get; set; }
        public string msg_informativo { get; set; }
        public List<tarifa> tarifas { get; set; }
        public int lapso_inicio_vigencia { get; set; }

    }

    public class tarifa
    {
        public int tar_id { get; set; }
        public double tar_valor { get; set; }
        public string tar_descripcion { get; set; }
        public string tar_codigoColor { get; set; }

    }

    public class RespuestaFechaTranvia
    {
        public string fechaSistema { get; set; }
    }


    //JSON de PAGO
    public class RespuestaConsultaPagoTranvia
    {
        public bool estado { get; set; }
        public dataPago data { get; set; }
        public string mensaje { get; set; }
        public int codigo { get; set; }        

    }

    public class dataPago
    {
        public string Id_transaccion_municipio { get; set; }
        public string Id_transaccion_ifi { get; set; }
        public string Id_transaccion_municipio_ticket { get; set; }
        public Ticket ticket { get; set; }
        public string fecha_hora_registro { get; set; }
        public string fecha_hora_inicio_vigencia { get; set; }
        public string fecha_hora_fin_vigencia { get; set; }
        public string trama_qr { get; set; }
       
    }

    public class Ticket
    {
        public List<ticket> ticket { get; set; }
        public double total { get; set; }

    }

    public class ticket
    {
        public int tipo { get; set; }
        public int cantidad { get; set; }

    }
}
