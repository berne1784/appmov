using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaProductosSmart.Modelos
{
    public class Periodicidad
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }

    public class AhorroProgSmart
    {
        public int CodigoMoneda { get; set; }
        public long CodigoSocio { get; set; }
        public decimal TasaInteres { get; set; }
        public int NumeroCuotas { get; set; }
        public string CodigoPeriodicidad { get; set; }
        public decimal AportePeriodico { get; set; }
        //public int DiasPrimerPago { get; set; }
        public string FechaPrimerDebito { get; set; }
        public int CodigoProducto { get; set; }
        public long NumeroCuenta { get; set; }
    }

    public class DatosTabAmortizaAhrrProgSmart
    {
        public int CodigoMoneda { get; set; }
        public long CodigoSocio { get; set; }
        public decimal TasaInteres { get; set; }
        public int NumeroCuotas { get; set; }
        public string CodigoPeriodicidad { get; set; }
        public decimal AportePeriodico { get; set; }
        public string FechaPrimerDebito { get; set; }
    }

    public class PagoAhorroProgSmart
    {
        public int CodigoMoneda { get; set; }
        public int OrdenCuota { get; set; }
        public decimal ValorCuota { get; set; }
        public decimal Interes { get; set; }
        public decimal ValorRubro { get; set; }
        public decimal ValorAcumulado { get; set; }
        public decimal ValorTotal { get; set; }
        public string FechaVence { get; set; }

    }

    public class BenefiAhorroProgSmart
    {
        public string Cedula { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string Parentesco { get; set; }
    }

    public class ContratoAhorroProgParams
    {
        public long CodigoSocio { get; set; }
        public long NumeroCuenta { get; set; }
        public decimal AportePeriodico { get; set; }
        public string AportePeriodicoLetras { get; set; } = "";
        public decimal TasaInteres { get; set; }
        public int NumeroCuotas { get; set; }
        public int TotalMeses { get; set; }
        public string Dias { get; set; } = "";
    }
}
