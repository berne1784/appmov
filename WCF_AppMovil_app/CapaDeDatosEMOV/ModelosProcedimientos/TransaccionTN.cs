using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosEMOV.ModelosProcedimientos
{
    public class TransaccionTN
    {
        public int CodigoEmpresa { get; set; }
        public int CodigoMoneda { get; set; }
        public int CodigoTipoCliente { get; set; }
        public int CodigoSucursal { get; set; }
        public int CodigoAgencia { get; set; }
        public int CodigoProducto { get; set; }
        public int CodigoTransaccion { get; set; }
        public int CodigoConcepto { get; set; }
        public string CuentaBancos { get; set; }            
        public int NumeroCuenta { get; set; }            
        public string Identificacion { get; set; }
        public string NumeroComprobante { get; set; }
        public decimal ValorEfectivo { get; set; }
        public decimal ValorCheque { get; set; }
        public string Observaciones { get; set; }
        public string Maquina { get; set; }
        public int CodigoUsuario { get; set; }
        public string CedulaRealizaTransa { get; set; }
        public string NombrePersonaRealizaTransa { get; set; }
        public string CuentaContable { get; set; }
    }
}
