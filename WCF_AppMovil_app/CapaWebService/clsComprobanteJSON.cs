using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaWebService
{
    public class clsComprobanteJSON
    {
        public class RequestPagoCentroSurEmail
        {
            public class Comprobante
            {
                public string descripcion { get; set; }
                public string valor { get; set; }
                public string subtotal { get; set; }
                public string comision { get; set; }
                public string totalPago { get; set; }

            }

            public class ComprobanteBañios
            {
                public string request { get; set; }
                public string valor { get; set; }
                public string subtotal { get; set; }
                public string movi_total_transa { get; set; }
                public string movi_observac { get; set; }

            }

            public class BañiosRespuesta { 
                public string total { get; set; }
                public string cuenta { get; set; }
                public string identificacion { get; set; }
                public List<dataPago> data { get; set; }

                public class dataPago {

                    public string id { get; set; }
                    public string identificacion { get; set; }
                    public string valor { get; set; }
                    public string codcentro { get; set; }
                    public string cuenta { get; set; }

                }
            }

        }
    }
}
