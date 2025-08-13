using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsDetalleCreditos
    {
        public List<clsTablaOriginalCred> tablaOriginal { get; set; }
        public List<clsTablaCalculadaCred> tablaCalculada { get; set; }
        public List<clsCuotasPagadasCred> cuotasPagadas { get; set; }
        public List<clsTotalCuotaCred> totalCuota { get; set; }

        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsTablaOriginalCred
    {
        public string Orden { get; set; }
        public string Fecha { get; set; }
        public string Saldo { get; set; }
        public string Capital { get; set; }
        public string Dias { get; set; }
        public string Interes { get; set; }
        public string Pago { get; set; }
        public string Rubros { get; set; }
        public string Total { get; set; }
    }

    public class clsTablaCalculadaCred
    {
        public string OrdenCal { get; set; }
        public string CapitalCal { get; set; }
        public string FecFinCal { get; set; }
        public string InteresCal { get; set; }
        public string MoraCal { get; set; }
        public string RubrosCal { get; set; }
        public string FecIniCal { get; set; }
        public string SaldoCal { get; set; }
        public string EstadoCal { get; set; }
        public string DiasMoraCal { get; set; }
        public string DiasIntCal { get; set; }
        public string GestionCobro { get; set; }
        public string Total { get; set; }
    }

    public class clsCuotasPagadasCred
    {
        public string PagoNumero { get; set; }
        public string Fecha { get; set; }
        public string Valor { get; set; }
        public string Capital { get; set; }
        public string Interes { get; set; }
        public string Mora { get; set; }
        public int DiasMora { get; set; }
        public string Rubros { get; set; }
        public string Notificaciones { get; set; }
        public string CostosJudiciales { get; set; }
        public string GestionCobro { get; set; }
    }

    public class clsTotalCuotaCred
    {
        public string Capital { get; set; }
        public string Interes { get; set; }
        public string Mora { get; set; }
        public string Rubros { get; set; }
        public string Cuotas { get; set; }
        public string Notificacion { get; set; }
        public string CostoJudicial { get; set; }
        public string GestionCobro { get; set; }
        public string ValorCuota { get; set; }
        public string PagoTotalCred { get;  set;}
    }
}
