using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    public class ModelosCaptec
    {
    }

    public class RespVerificaCliente
    {
        public string sCodCliente { get; set; }
        public string sEstado { get; set; }
        public string sTipoIdentificacion { get; set; }
        public string sNumeroIdentificacion { get; set; }
        public string sPrimerNombre { get; set; }
        public string sSegundoNombre { get; set; }
        public string sPrimerApellido { get; set; }
        public string sSegundoApellido { get; set; }
        public string sGenero { get; set; }
        public string sFechaNacimiento { get; set; }
        public string sCodEstadoCivil { get; set; }
        public string sCorreoElectronico { get; set; }
        public string sCodProfesion { get; set; }
        public string sCodNivelAcademico { get; set; }
        public string sCodSituacionActual { get; set; }
        public string sCodActividadEconomica { get; set; }
        public string sCodNacionalidad { get; set; }
        public string sCodPais { get; set; }
        public string sCodProvincia { get; set; }
        public string sCodCiudad { get; set; }
    }

    public class DatosSocio
    {
        public string sTipoIdentificacion { get; set; }
        public string sCedula { get; set; }
        public string sApellidoPaterno { get; set; }
        public string sApellidoMaterno { get; set; }
        public string sPrimerNombre { get; set; }
        public string sSegundoNombre { get; set; }
        public string sFechaNacimiento { get; set; }
        public string sEmail { get; set; }
        public string sEstadoCivil { get; set; }
        public string sCodigoProfesion { get; set; }
        public string sSexo { get; set; }
        public string sToTalIngresos { get; set; }
        public string sCodigosDireccion { get; set; } //Pais, Provincia, Ciudad, Parroquia
        public string sCodPais { get; set; }
        public string sNombrePais { get; set; }
        public string sCodCiudad { get; set; }
        public string sNombreCiudad { get; set; }
        public string sCodProvincia { get; set; }
        public string sNombreProvincia { get; set; }
        public string sCodParroquia { get; set; }
        public string sNombreParroquia { get; set; }
        public string sCodDireccion1 { get; set; }
        public string sDireccion1 { get; set; }
        public string sCodDireccion2 { get; set; }
        public string sDireccion2 { get; set; }
        public string sCodTelefono1 { get; set; }
        public string sTelefono1 { get; set; }
        public string sCodTelefono2 { get; set; }
        public string sTelefono2 { get; set; }
        public string sCodCiudaCaptec { get; set; }
        public string sCodActividadEcoCaptec { get; set; }
        public string sCodNacionalidadCaptec { get; set; }
        public string sCallePrincipal { get; set; }
        public string sCalleSecundaria { get; set; }
        public string sNumeroCasa { get; set; }
        public string sSector { get; set; }

        //Datos para completar la informacion de la Solicitud
        public string sNumeroCtaAhorro { get; set; }
        public string sTipoIngreso { get; set; }
        public int totalIngresos { get; set; }
    }

    public class RespCreacionTCSocio
    {
        public string sCodSocio { get; set; }
        public string sCedulaSocio { get; set; }
        public string sMensaje { get; set; }
        public string sNumeroTarjetaID { get; set; }
        public string sSecuenciaCoop { get; set; }
        public string sNumeroSolicitud { get; set; }
    }

    public class RespCreaClientePrincipal
    {
        public string sCodCliente { get; set; }
        public string sMensaje { get; set; }
    }

    public class DataCreacionTCSocio
    {
        public string sCodSocio { get; set; }
        public string sCodCliente { get; set; }
        public string sCodOficina { get; set; }
        public string sCodVendedor { get; set; }
        public string sNombrePlastico { get; set; }
        public string sBIN { get; set; }
        public string sCodAfinidad { get; set; }
        public string sCupo { get; set; }
        public string sCodModoDebito { get; set; } //MIN: VALOR MINIMO, TOT:VALOR TOTAL
        public string sNumeroCtaSocio { get; set; }
    }

    public class clsTablaAmortizacionTC
    {
        public string nro { get; set; }
        public string valorCuota { get; set; }
        public string interes { get; set; }
        public string capital { get; set; }
        public string saldo { get; set; }
        public string fpago { get; set; }
    }

    public class clsInfoAvancesTC
    {
        public List<clsTablaAmortizacionTC> tabla { get; set; }
        public string total { get; set; }
        public string totalInteres { get; set; }
        public string tasaNominal { get; set; }
        public string valorSolca { get; set; }
        public string comision { get; set; }
    }

    public class clsRespRegistroAvanceTC
    {
        public string mensaje { get; set; }
        public string nroAutorizacion { get; set; }
        public string estado { get; set; }
    }

    public class clsTarjetaActivaAvanceDiferido
    {
        public string idTarjeta { get; set; }
        public string numTarjetaEnmascarada { get; set; }
        public string estado { get; set; }
        public string mensajeWS { get; set; }
    }

    public class clsTarjetasActivasPagos
    {
        public string idTarjeta { get; set; }
        public string numTarjetaEnmascarada { get; set; }
        public string estadoCta { get; set; }
        public string estadoPlastico { get; set; }
        public string mensajeWS { get; set; }
        public string tipoTarjeta { get; set; }
    }

    public class clsSaldosTarjetCredito
    {
        public string idTarjeta { get; set; }
        public string numTarjetaEnmascarada { get; set; }
        public string nombreSocio { get; set; }
        public string saldoTotalCuota { get; set; }
        public string saldoMinimo { get; set; }
        public string estadoPlastico { get; set; }
        public string saldoTotal { get; set; }
        public string fechaTopePago { get; set; }
        public string cupoAsignado { get; set; }
        public string saldoDiferido { get; set; }
        public string autorizaciones { get; set; }
        public string cupoDisponible { get; set; }
        public string cupoUtilizado { get; set; }
        public string fechaCorte { get; set; }
        public string saldoAnterior { get; set; }
        public string valorPendientePago { get; set; }
        public string pagos { get; set; }
        public string creditos { get; set; }
        public CtaAhorroVinculadoTC ctaAhorro { get; set; } //Detalle Cta vinculada a la Tarjeta de Crédito

        public string pagosVencidos { get; set; }

        public string diasMora { get; set; }
        
    }

    public class clsRespValoresDiferir
    {
        public string idTarjeta { get; set; }
        public string valorMinimo { get; set; }
        public string valorTotal { get; set; }
    }

    public class clsRespMovimientosTC
    {
        public string ftransaccion { get; set; }
        public string debitocredito { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public string lote { get; set; }
        public string secuencia { get; set; }
        public string origen { get; set; }
        public string descripcionOrigen { get; set; }
        public string trxRazonNumDoc { get; set; }
        public string abreviatura { get; set; }
        public double saldoDiferido { get; set; }
        public string cuotasPactadas { get; set; }
        public string cuotaActual { get; set; }
        public string tipoDiferido { get; set; }
        public string giroComercio { get; set; }
    }

    //--Para generar las fechas de pago en Diferidos y Avances con Diferidos
    public class FechasPago
    {
        public int id { get; set; }
        public string fecha { get; set; }
    }

    //--Para Obtener el Estado de un DIFERIDO
    public class ListadoDiferidos
    {
        public long idDiferido { get; set; }
        public string idTarjeta { get; set; }
        public decimal valor { get; set; }
    }

    //--Para listar consumos a diferir
    public class MovimientosCicloDiferir
    {
        public string Fecha { get; set; }
        public string Comercio { get; set; }
        public string ValorTotal { get; set; }
        public string ValorNoPagado { get; set; }
        public string Lote { get; set; }
        public string Secuencia { get; set; }
        public string CodigoTipoTrx { get; set; }
        public bool isSelected { get; set; } = false;
        public bool ActualizoMovimiento { get; set; } = false;
        public string MensajeActualizaMovimiento { get; set; }
    }
}