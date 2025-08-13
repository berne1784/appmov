using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCreaServicios.Modelo
{
    public class CuentasCreaModel
    {
        public List<CuentaOrigenModal> cuentasorigencrea { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class CuentaOrigenModal
    {
        public string NumeroCuenta { get; set; }
        public string Descripcion { get; set; }
        public string SaldoDisponible { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoMoneda { get; set; }
        public string CodigoEmpresa { get; set; }
        public string Moneda { get; set; }
        public string CodigoTransaccion { get; set; }
        public string CodigoConcepto { get; set; }
        public string CodigoSocio { get; set; }
        public string NombreSocio { get; set; }
    }



}
