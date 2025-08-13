namespace CapaDeDatosCredito.Modelos
{    
    public class PrecancelacionCredito
    {        
        public int CodigoMoneda { get; set; }
        public long CodigoSocio { get; set; }
        public long NumeroCredito { get; set; }
        public decimal ValorTotal { get; set; }
        public long NumeroCuenta { get; set; }
        public int CodigoSucursal { get; set; }
        public int CodigoConceptoPrecancela { get; set; }
        public int CodigoSubConceptoPrecancela { get; set; }
        public string Observaciones { get; set; }
        public string CodigoMaquina { get; set; }
        public InstitucionSPI Institucion { get; set; }
        public string Plataforma { get; set; }
    }

    public class PagoCuotasCredito
    {
        public int CodigoMoneda { get; set; }
        public decimal ValorPago { get; set; }
        public long CodigoSocio { get; set; }
        public long NumeroCredito { get; set; }
        public long NumeroCuenta { get; set; }
        public int CodigoSucursal { get; set; }
        public string Observaciones { get; set; }
        public int CodigoConceptoPrecancela { get; set; }
        public int NumeroCuotasPaga { get; set; }
        public string CodigoMaquina { get; set; }
        public string Plataforma { get; set; }
    }

    public class ComprobPagoCredito
    {
        public string NombreSocio { get; set; }
        public long NroCredito { get; set; }
        public string FechaPago { get; set; }
        public int[] CuotasCanceladas { get; set; }
        public decimal Capital { get; set; }
        public decimal Interes { get; set; }
        public decimal InteresDistribuido { get; set; }
        public decimal Mora { get; set; }
        public decimal Rubros { get; set; }
        public decimal Notificacion { get; set; }
        public decimal CostoJudicial { get; set; }
        public decimal ValorPagado { get; set; }
        public string CuotasPendientesTotalString { get; set; }
        public decimal CapitalPendiente { get; set; }
        public string FechaPrimeraCuotaPendiente { get; set; }
    }

    public class ConceptoPrecancela
    {
        public int Codigo { get; set; }
        public string Concepto { get; set; }
    }

    public class SubconceptoPrecancela
    {
        public int CodigoConcepto { get; set; }
        public int CodigoSubconcepto { get; set; }
        public string Descripcion { get; set; }
    }

    public class CreditoVigente
    {
        public long NumeroCredito { get; set; }
        public string NombreDeudor { get; set; }
        public long CodigoSocioDeudor { get; set; }
        public long CodigoSucursalDeudor { get; set; }
        public string RelacionCredito { get; set; }
        public decimal CapitalSoli { get; set; }
        public string FechaCredito { get; set; }
    }

    public class InfoCredPagoCred
    {
        public long NumeroCuenta { get; set; }
        public int CuotaMinimaPendiente { get; set; }
        public int CuotaMaximaPendiente { get; set; }
        public decimal TotalPendiente { get; set; }
    }

    public class ValoresCredito
    {
        public decimal Interes { get; set; }
        public decimal Mora { get; set; }
        public decimal Gestion { get; set; }
        public decimal Rubros { get; set; }
        public decimal Notificaciones { get; set; }
        public decimal Judicial { get; set; }
    }


    public class DatosCreditoPC
    {
        public long NumeroCredito { get; set; }
        public string NombreDeudor { get; set; }
        public long CodigoSocioDeudor { get; set; }
        public long CodigoSucursalDeudor { get; set; }
        public string RelacionCredito { get; set; }
        public decimal CapitalSoli { get; set; }
        public string FechaCredito { get; set; }
        public long NumeroCuenta { get; set; }
        public int CuotaMinimaPendiente { get; set; }
        public int CuotaMaximaPendiente { get; set; }
        public decimal TotalPendiente { get; set; }
    }

    public class TerminosCredito
    {
        public string Titulo { get; set; }
        public string Texto { get; set; }
    }

}
