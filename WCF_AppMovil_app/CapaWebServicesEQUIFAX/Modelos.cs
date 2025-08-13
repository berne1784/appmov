using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaWebServicesEQUIFAX
{
    public class CredencialesEquifax
    {
        public string Usuario { get; set; }
        public string Clave { get; set; }
    }

    public class DatosCreditoEquifax
    {
        public DatosTipoCreditoEquifax DatosTipoCred { get; set; }
        public DatosSocioEquifax DatosSocio { get; set; }
        public DatosGaranteEquifax DatosGarante { get; set; }
    }

    public class DatosTipoCreditoEquifax
    {
        public string CodigoEquifax { get; set; }
    }

    public class DatosSocioEquifax
    {
        public int ScoreCompara { get; set; }
        public string MensajeScoreCompara { get; set; }
        public string CodigoEstadoCivil { get; set; }
        public string CedulaConyuge { get; set; }
        public string TipoDocumentoIdConyuge { get; set; }
        public string TipoResidencia { get; set; }
    }

    public class DatosGaranteEquifax 
    {
        public string CedulaGarante { get; set; }
        public string CodigoEstadoCivil { get; set; }
        public string CedulaConyuge { get; set; }
        public string TipoDocumentoIdConyuge { get; set; }
        public string TipoResidencia { get; set; }
    }

    public class DatosScoreCredito
    {
        public decimal MontoMaximo { get; set; }
        public int PlazoMesesMaximo { get; set; }
        public string Score { get; set; }
        public string Segmentacion { get; set; }
    }
}
