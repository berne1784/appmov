using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    class TarjetasCredito
    {
    }

    public class ParametroSistema
    {
        public string sCodigoParametroSistema { get; set; }
        public string sIdParametroSistema { get; set; }
        public string sValorTexto { get; set; }
        public string sTipo { get; set; }
        public string sValorNumero { get; set; }
        public string sValorFecha { get; set; }
        public string sDescripcion { get; set; }
        public string sCodigoCanal { get; set; }
        public string sCodigoPoducto { get; set; }
    }

    public class RespuestaBuroCredito
    {
        public string codResultadoEva { get; set; }
        public string resultadoEvualuacion { get; set; }
        public string modelo { get; set; }
        public string segmentacion { get; set; }
        public double ingresos { get; set; }
        public double restaGastoFinanciero { get; set; }
        public string scoreDeudor { get; set; }
        public string scoreSobreendeudamiento { get; set; }
        public double incomePredictor { get; set; }
        public string nivelIngreso { get; set; }
        public string ingresoValidado { get; set; }
        public double capacidadPago { get; set; }
        public string tipoProducto { get; set; }
        public string plazo { get; set; }
        public double cupoSugerido { get; set; }
        public double gastoFinanciero { get; set; }
        public string sCodigoConsulta { get; set; }
        public string sNumeroIdConsultada { get; set; }
    }

    public class NombrePlastico
    {
        public string id { get; set; }
        public string nombre { get; set; }
    }

    public class DireccionSocio
    {
        public string sCodigoSocio { get; set; }
        public string sCodigoEmpresa { get; set; }
        public string sCodigosDireccion { get; set; } //Pais, Ciudad, Provincia, Parroquia
        public string sCallePrincipal { get; set; }
        public string sNumeracion { get; set; }
        public string sCalleSecundaria { get; set; }
        public string sReferencia { get; set; }
    }

    public class CuentasSocios
    {
        public string sNumeroCuenta { get; set; }
        public string sNombreCuenta { get; set; }
        public string sNombreBeneficiario { get; set; } 
        public double saldo { get; set; }
    }

    public class Agencias
    {
        public string id { get; set; }
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string ciudad { get; set; }
        public string zona { get; set; }
        public string latitud { get; set; }
        public string longitud { get; set; }
    }

    public class Ciudades
    {
        public string codigo { get; set; }
        public string codigo_provincia { get; set; }
        public string ciudad { get; set; }
    }

    public class clsDatosTarjetasSocio
    {
        public string codigoSocio { get; set; }
        public string cedulaSocio { get; set; }
        public string idTarjeta { get; set; }
        public string cupo { get; set; }
        public string ctaDebitoAutomatico { get; set; }
        public string nombresPlatico { get; set; }
        public string codigoCliente { get; set; }
        public string saldoDisponible { get; set; }
        public string numeroTarjetaEnmascarada { get; set; }
    }

    public class clsDatosTarjetaActiva
    {
        public string codigoSocio { get; set; }
        public string codigoCliente { get; set; }
        public string nombrePlastico { get; set; }
        public string cupo { get; set; }
        public string codigoModoDebito { get; set; } //0: Ninguno, 1: Minimo, 2: Total
        public string formaPago { get; set; }
        public string ctaDebito { get; set; }
        public string celular { get; set; }
        public string email { get; set; }
        public string nombresCompletos { get; set; }
        public string nombreNotificacionMari { get; set; }
        public string cedula { get; set; }
    }

    public class clsDatosSocioEquifax
    {
        public string idConsulta { get; set; }
        public string numeroIdConsultada { get; set; }
        public string tipoIdentificacion { get; set; }
        public string esSocio { get; set; }
        public string fechaConsulta { get; set; }
        public string codigoCanal { get; set; }
        public string canal { get; set; }
        public int resultadoEvaluacion { get; set; }
        public string modelo { get; set; }
        public string segmentacion { get; set; }
        public string tipoProducto { get; set; }
        public string capacidadPago { get; set; }
        public string cupoAprobado { get; set; }
    }

    public class DatosSolcitudTC
    {
        public string sFechaSistema { get; set; }
        public string sTipoIdentificacion { get; set; }
        public string sNumeroIdentificacion { get; set; }
        public string sPrimerNombre { get; set; }
        public string sSegundoNombre { get; set; }
        public string sPrimerApellido { get; set; }
        public string sSegundoApellido { get; set; }
        public string sCodigoActEco { get; set; }
        public string sCodTablaIngreso { get; set; }
        public string sCodigoOficina { get; set; }
        public string sCodidoEntregaTarjeta { get; set; }
        public string sEmail { get; set; }
        public string sCupo { get; set; }
        public string sNombrePlastico { get; set; }
        public string sTipoLugarEntrega { get; set; }
        public string sDireccionEntrega { get; set; }

    }

    public class ValidacionesPresolicitudTC
    {
        public string id { get; set; }
        public string mensaje { get; set; }

    }

    public class CtaAhorroVinculadoTC
    {
        public string NumeroCuenta { get; set; }
        public string Descripcion { get; set; }
        public double SaldoDisponible { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoMoneda { get; set; }
        public string CodigoEmpresa { get; set; }
        public string Moneda { get; set; }
        public string CodigoTransaccion { get; set; }
        public string CodigoConcepto { get; set; }
    }
}