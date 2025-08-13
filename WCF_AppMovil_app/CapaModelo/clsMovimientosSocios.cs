using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsMovimientosSocios
    {
        public List<clsSaldosGrafico> saldosGraph { get; set; }
        public List<clsSaldosMov> saldos { get; set; }
        public List<clsMovimientos> movimientos { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsSaldosMov
    {
        public string SaldoTotal { get; set; }
        public string SaldoBloqueado { get; set; }
        public string SaldoDisponible { get; set; }
        public string TotalEfectivoIngreso { get; set; }
        public string TotalEfectivoEgreso { get; set; }
        public string TotalChequeIngreso { get; set; }
        public string TotalChequeEgreso { get; set; }
        public string SaldoInicial { get; set; }
    }

    public class clsSaldosGrafico
    {
        public string CodigoProducto { get; set; }
        public string Descripcion { get; set; }
        public string SaldoTotal { get; set; }
        public string Color { get; set; }
    }

    public class clsMovimientos
    {
        public string FechaTransa { get; set; }
        public string CodigoTransaccion { get; set; }
        public string Transaccion { get; set; }
        public string CodigoConcepto { get; set; }
        public string Concepto { get; set; }
        public string Abreviado { get; set; }
        public string EfectivoIngreso { get; set; }
        public string ChequeIngreso { get; set; }
        public string EfectivoEgreso { get; set; }
        public string ChequeEgreso { get; set; }
        public string Total { get; set; }
        public string Saldo { get; set; }
        public string Observaciones { get; set; }
        public string FechaSistema { get; set; }
        public string Usuario { get; set; }
        public string Terminal { get; set; }
        public string NumMovimiento { get; set; }
        public string Comprobante { get; set; }
        public string AgenciaElabTransa { get; set; }
        public string Deposito { get; set; }
        public string Retiro { get; set; }
    }
}
