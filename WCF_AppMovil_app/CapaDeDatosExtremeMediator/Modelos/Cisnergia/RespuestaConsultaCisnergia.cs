using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos
{
    public class RespuestaConsultaCisnergia
    {
        public string queryNumber { get; set; }
        public string contractAccountID { get; set; }
        public string partyReference { get; set; }
        public string partyFormattedName { get; set; }
        public string companyCode { get; set; }
        public string businessArea { get; set; }
        public string amountTotalOpen { get; set; }
        public string amountTotalOverdue { get; set; }
        public string duoDate { get; set; }
        public string codigoOpenMediator { get; set; }
        public string openSummaryResultado { get; set; }
    }

    public class RespuestaFecha
    {
        public string fechaSistema { get; set; }
    }
}
