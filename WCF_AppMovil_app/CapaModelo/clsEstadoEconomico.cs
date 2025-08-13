using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsEstadoEconomico
    {

        //public string CodigoEmpresa { get; set; }
        //public string CodigoSocio { get; set; }
        public string CodigoEmpresa { get; set; }
        public string CodSucPertenece { get; set; }
        public string NomSucPertenece { get; set; }
        public string CodAgePertenece { get; set; }
        public string NomAgePertenece { get; set; }
        public string NumeroId { get; set; }
        public string CambiaSucursal { get; set; }
        public string NombreSocio { get; set; }

        public clsRespuestasJSON sRespuesta { get; set; }

        public List<clsCuentas> cuentas { get; set; }

        public List<clsCreditos> creditos { get; set; }

        public List<clsInversiones> inversiones { get; set; }

        public List<clsAhorroMovil> ahorroMovil { get; set; }

        public List<clsGarantias> garantias { get; set; }
        public List<clsCreditoAutorizar> creditosParaAutorizar { get; set; }
        public List<clsTarjetasCredito> tarjetasCredito { get; set; }
    }
    public class DetallePuntosEgreso
    {
        public List<DetalleEgreso> egresos { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class DetalleEgreso
    {
        public string fechatransa { get; set; }
        public string codigomovimiento { get; set; }
        public string total { get; set; }
        public string fechaentrega { get; set; }
        public string descripcion { get; set; }
        public string caracteristica { get; set; }
    }

    public class EstadoPuntuacion
    {
        public List<clsEstadoPuntuacion> estados { get; set; }
        public List<clsDetallePuntuacion> detallePorEstado { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }
    public class clsEstadoPuntuacion
    {
        public string FechaTransaccion { get; set; }
        public string CodigoIncentObsequio { get; set; }
        public string DescripcionIncentObsequio { get; set; }
        public string Ingreso { get; set; }
        public string Egreso { get; set; }
        public string SaldoTransa { get; set; }
        public string Comprobante { get; set; }
        public string Observaciones { get; set; }
        public string FechaSistema { get; set; }
        public string NumMoviemiento { get; set; }
    }

    public class clsDetallePuntuacion
    {
        public string Valor { get; set; }
        public string Servicio { get; set; }
        public string Plataforma { get; set; }
        public string Fecha { get; set; }
    }

    public class clsCuentas
    {
        public string CodigoEstado { get; set; }
        public string Estado { get; set; }
        public string Descripcion { get; set; }
        public string DescripcionMoneda { get; set; }
        public string CuenNumeroCuenta { get; set; }
        public string CuenSaldoTotal { get; set; }
        public string CuenSaldoDisp { get; set; }
        public string CuenSaldoBloqueado { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoMoneda { get; set; }
        public string Color { get; set; }
    }

    public class clsCreditos
    {
        public string CodigoProducto { get; set; }
        public string Descripcion { get; set; }
        public string CodigoMoneda { get; set; }
        public string DescripcionMoneda { get; set; }
        public string NumeroCredito { get; set; }
        public string FechaCredito { get; set; }
        public string MontoReal { get; set; }
        public string CapitalPorPagar { get; set; }
        public string TotalDiasMora { get; set; }
        public string EstadoCredito { get; set; }
        public string DescEstadoCred { get; set; }
        public string CodigoSucursal { get; set; }
        public string DescripcionSuc { get; set; }
        public string NumCuotas { get; set; }
        public string TasaInteres { get; set; }
        public string Judicial { get; set; }
        public string CostoJudicial { get; set; }
        public string Notificaciones { get; set; }
        public string GestionCobro { get; set; }
        public string FechaPrimeraCuota { get; set; }
        public string DiasMora { get; set; }
        public string Mora { get; set; }
        public string PrimeraCuotaPendiente { get; set; }
        public string TotalPrimeraCuota { get; set; }                
    }

    public class clsInversiones
    {
        public string CodigoPlazo { get; set; }
        public string Capital { get; set; }
        public string TazaInteres { get; set; }
        public string Interes { get; set; }
        public string DiasPlazo { get; set; }
        public string Total { get; set; }
        public string RetencionImpRenta { get; set; }
        public string FechaCaptacion { get; set; }
        public string FechaVencimiento { get; set; }
        public string CodigoSucursal { get; set; }
        public string FormaPagoInteres { get; set; }
        public string DescripcionProd { get; set; }
    }

    public class clsAhorroMovil
    {
        public string CodigoAhorroMovil { get; set; }
        public string Capital { get; set; }
        public string TasaInteres { get; set; }
        public string Interes { get; set; }
        public string InteresPorGanar { get; set; }
        public string DiasPlazo { get; set; }
        public string Total { get; set; }
        public string ValorRetencion { get; set; }
        public string FechaCaptacion { get; set; }
        public string FechaVencimiento { get; set; }
        public string CodigoSucursal { get; set; }
        public string NombreSocio { get; set; }
    }

    public class clsParametrosAhorroMovil
    {
        public string DiasPlazo { get; set; }
        public string TasaInteres { get; set; }
        public string BaseCalculo { get; set; }
        public string InteresPorGanar { get; set; }
        public string FechaVencimiento { get; set; }

        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsGarantias
    {
        public string NumeroCredito { get; set; }
        public string FechaCredito { get; set; }
        public string Deudor { get; set; }
        public string MontoReal { get; set; }
        public string CapitalPagado { get; set; }
        public string SaldoCapital { get; set; }
        public string FechaPrimeraCuota { get; set; }
        public string DiasMora { get; set; }
        public string Mora { get; set; }
        public string CodSocioDeudor { get; set; }
        public string EstadoCred { get; set; }
        public string TotalDeuda { get; set; }
        public string PrimeraCuotaPendiente { get; set; }
        public string TotalPrimeraCuota { get; set; }               
    }

    public class clsCreditoAutorizar
    {
        public string NumeroCredito { get; set; }
        public string Descripcion { get; set; }
        public string FechaCredito { get; set; }
        public string MontoReal { get; set; }
    }

    public class clsCreditosNoAplazados : clsRespuestasJSON
    {
        public List<clsCreditos> Creditos { get; set; }
    }

    public class clsTarjetasCredito
    {
        public string CodigoSocio { get; set; }
        public string FechaSistema { get; set; }
        public string CodigoCliente { get; set; }
        public string CodigoVendedor { get; set; }
        public string NombrePlastico { get; set; }
        public string BIN { get; set; }
        public string CodigoAfinidad { get; set; }
        public string Cupo { get; set; }
        public string IdNumeroTarjeta { get; set; }
        public string EstadoTarjeta { get; set; }
        public string CodigoUsuarioModifica { get; set; }
        public string FechaSistemaActualizacion { get; set; }
        public string FormaPago { get; set; }
        public string NumeroCtaDebito { get; set; }
        public string cupoUtilizado { get; set; }
        public string cupoDisponible { get; set; }
        public string totalCuota { get; set; }
        public string fechaCorte { get; set; }
        public string estado { get; set; }
        public string fechaTopePago { get; set; }
        public string saldoMinimo { get; set; }
        public string saldoDiferido { get; set; }
        public string numTarjetaEnmascarada { get; set; }
        public string marcaTarjeta { get; set; }
    }

}
