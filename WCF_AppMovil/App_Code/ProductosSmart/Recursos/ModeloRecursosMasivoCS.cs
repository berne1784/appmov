
using CapaProductosSmart.Modelos;

public class ModeloRecursosMasivoCS
    {
        public string codigoSocio { get; set; }
        public string cedulaSocio { get; set; }
        public string codigoAgencia { get; set; }
        public string nombreAgencia { get; set; }
        public string nombreSocio { get; set; }
        public string CertificadosAportacion { get; set; }
        public string InformacionSocio { get; set; }
        public string ConsultaEquifax { get; set; }
        public string scoreEquifaxTics { get; set; }
        public string segentacionEquifaxTics { get; set; }
        public string InformacionContacto { get; set; }
        public string TrabajoActual { get; set; }
        public string AnalisisModeloSocio { get; set; }
        public string DatosProductoSocio { get; set; }
        public decimal MontoMinimo { get; set; }
        public decimal MontoMaximo { get; set; }
        public int PlazoMesesMaximo { get; set; }
        public decimal TasaInteres { get; set; }
        public decimal CapacidadPago { get; set; }
        public decimal CapacidadEndeudamiento { get; set; }
        public string EsAprobado { get; set; }
        public string MensajeAnalisis { get; set; }
        public string VeredictoCredito { get; set; }
        public bool CumpleRequisitos { get; set; }
        public string MensajeNoCumple { get; set; }
        public string DataVeredictos { get; set; }

}

    public class RespScoreEquifaxMasico
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string score { get; set; }
        public string segmentacion { get; set; }
    }

    public class RespInformacion
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class RespDatosProductoSocioCredito
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public DatosProductoSocioCredito datosProductoSocio { get; set; }
    }

     public class RespVeredictoRequisitoCreditoSmart
       {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public bool CumpleRequisitos { get; set; }
        public string MensajeNoCumple { get; set; }
        public string DataVeredictos { get; set; }

     }


     public class SocioCreditoPreAprobado {
        public string codigoSocio { get; set; }
        public string cedulaSocio { get; set; }
        public string codigoAgencia { get; set; }
        public string nombreAgencia { get; set; }
        public string nombreSocio { get; set; }
    }



