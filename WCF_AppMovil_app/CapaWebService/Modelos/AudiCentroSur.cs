using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaWebService.Modelos
{
    public class AudiCentroSur
    {
        public long CodigoSocio { get; set;  }
        public string Plataforma { get; set; }
        public long CodigoMovimiento { get; set; }
        public long CodigoMovimientoOT { get; set; }
        public long CodigoMovimientoNC { get; set; }
        public string CodigoTransaccionIP { get; set; }
        public string CodigoContrato { get; set; }
        public decimal Valor { get; set; }
        public decimal Comision { get; set; }
        public string TipoTrama { get; set; }
        public string Tipo { get; set; }
        public string Ident { get; set; }
        public string Numero { get; set; }
        public string Mensaje { get; set; }
        public string LogoNo { get; set; }
        public string LogoMsgNo { get; set; }
        public string MessageV1 { get; set; }
        public string MessageV2 { get; set; }
        public string MessageV3 { get; set; }
        public string MessageV4 { get; set; }
        public string Parametro { get; set; }
        public string sRow { get; set; }
        public string Field { get; set; }
        public string Sistema { get; set; }
        public int CodigoEmpresa { get; set; }
        public int CodigoAgencia { get; set; }
        public int CodigoSucursal { get; set; }
        public int CodigoUsuario { get; set; }
        public string NombreMaquina { get; set; }
        public string TipoError { get; set; }
        public string Error { get; set; }                                                              
    }
}
