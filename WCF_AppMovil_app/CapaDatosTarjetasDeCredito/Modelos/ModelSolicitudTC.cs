using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    public class VeredictoRequisitosSolicitudTC
    {
        public List<CumpleRequisitoPoliticaSolicitudTC> Requisitos { get; set; }
        public bool CumpleRequisitos { get; set; }
        public string MensajeNoCumple { get; set; }
        public string Veredicto { get; set; } //Indica la cantidad de requisitos cumplidos y cuales no.
        public long idConsulta { get; set; } //Id unico de consulta, se envia al WS que verifica las Politicas
        public int Continua { get; set; } //1=Continua a validar Politicas. 0=Guarda en la tabla (TC_NOCUMPLE_REQUISITOS) y finaliza el proceso.
    }

    public class VeredictoPoliticasSolicitudTC
    {
        public List<CumpleRequisitoPoliticaSolicitudTC> Requisitos { get; set; }
        public bool CumpleRequisitos { get; set; }
        public string MensajeNoCumple { get; set; }
        public string Veredicto { get; set; } //Indica la cantidad de requisitos cumplidos y cuales no.
        public decimal MontoAsignado { get; set; } //Monto asignada por el Modelo
        public int Score { get; set; } //Score asignado por el modelo
        public int Rating_Code { get; set; } //Valor de AAA, AA, A, ANALISTA y RECHAZADO
        public bool excepcion { get; set; } //Para identificar si la solicitud se crea con Excepcion
    }

    public class CumpleRequisitoPoliticaSolicitudTC
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public bool Cumple { get; set; }
        public string Mensaje { get; set; }
        public bool MostrarPantalla { get; set; }
        public bool Restringe { get; set; } // campo que indica si puede generar la Solicitud y se guarda en Estado Pendiente: COOPCREA.TC_SOLICITUD_TC
        public string parametrosValidaRegla { get; set; } //Solo para guardar la auditoria
    }

    public class RequisitosModeloTC
    {
        public int orden { get; set; }
        public int codigo { get; set; }
        public string nombre { get; set; }
    }

    //---Objetos para manejar la informacion del Socio y realizar el analisis del Modelo de TC
    public class InfoSocioModeloTC
    {
        public DatosSocioModeloTC datosGenerales { get; set; }
        public SocioVinculadoModeloTC socioVinculado { get; set; }
        public SocioSentenciadoModeloTC socioSentenciado { get; set; }

    }

    public class DatosSocioModeloTC
    {
        public int anios { get; set; }
        public int mes { get; set; }
        public int dias { get; set; }
        public string cedula { get; set; }
        public int codigoPais { get; set; }
        public string nombrePais { get; set; }
        public string tipoIdentificacion { get; set; }
        public string esEmpleadoCrea { get; set; }
        public string esGarante { get; set; }
        public string tipoPersona { get; set; }
        public decimal flujoCaja { get; set; }
        public decimal patrimonio { get; set; }
        public decimal saldoCtaCertificados { get; set; }
        public int scoreEquifax { get; set; }
    }

    public class SocioVinculadoModeloTC
    {
        public string vinculado { get; set; }
        public string conyugueVinculado { get; set; }
        public string errorVinculado { get; set; }
    }

    public class SocioSentenciadoModeloTC
    {
        public string sentenciado { get; set; }
        public string errorSentenciado { get; set; }
    }

    public class GarantiasSocio
    {
        public string garantiasVencidas { get; set; }
        public string errorGarantias { get; set; }
    }

    public class FondosCesantia
    {
        public string tieneCesantia { get; set; }
        public decimal saldo { get; set; }
        public string errorCesantia { get; set; }
    }

    //***Para validar si el Socio tiene Créditos Tradicionales o Smart y que el mismo tenga pagado un cierto numero de cuotas. este dependerá de las reglas del negocio
    public class CreditosVigentesSocio
    {
        public string tieneCreditoTradicional { get; set; }
        public string tieneCreditoSmart { get; set; }
        public int cantCreditosTradicional { get; set; }
        public int cuotasPagadasCredTradicional { get; set; }
        public int numCuotasCredTradicional { get; set; }
        public int cantCreditosSmart { get; set; }
        public int cuotasPagadasCredSmart { get; set; }
        public int numCuotasCredSmart { get; set; }
    }

    public class HistorialCrediticioSocio
    {
        public int diasMora { get; set; }
        public int diasMoraPromedio { get; set; }
        public string historial { get; set; }
    }

    public class clsModeloTC<Type>
    {
        public Type entity { get; set; }
        public string error { get; set; }

        public static clsModeloTC<Type> Build()
        {
            return new clsModeloTC<Type>
            {
                entity = default(Type),
                error = default(string)
            };
        }
    }

    public class VeridictoHistorialCrediticio
    {
        public int error { get; set; } //1=Error, 0=OK, -1=Error al validar los dias de mora en un producto.
        public string mensaje { get; set; }
        public MensajesVeredictoHistorialCrediticio HistorialCrediticio { get; set; }
        public bool TieneConyuge { get; set; }
    }

    public class MensajesVeredictoHistorialCrediticio
    {
        public VeredictoAnalisisProducto CredSmart { get; set; }
        public VeredictoAnalisisProducto CredTrad { get; set; }
        public VeredictoAnalisisProducto TarjetaCredito { get; set; }
        public VeredictoAnalisisProducto CredSmartCony { get; set; }
        public VeredictoAnalisisProducto CredTradCony { get; set; }
        public VeredictoAnalisisProducto TarjetaCreditoCony { get; set; }
    }

    public class VeredictoAnalisisProducto
    {
        public bool VeredictoProducto { get; set; }
        public AnalisisProducto DiasMora { get; set; }
        public AnalisisProducto DiasMoraProm { get; set; }
        public string MensajeProducto { get; set; }
    }

    public class AnalisisProducto
    {
        public bool Veredicto { get; set; }
        public string Mensaje { get; set; }
    }


    /// <summary>
    /// Para obtener datos de la solicitud (ctas de socio, Tipo pago, Forma de pago, fecha de corte y fecha de pago)
    /// </summary>
    public class InfoSolicitudTC
    {
        public List<CuentasSocios> Cuentas { get; set; }
        public List<TipoPago> tipoPagos { get; set; }
        public List<FormasPagoTC> formasPagos { get; set; }
        public string FechaCorte { get; set; }
        public string FechaPago { get; set; }
    }

    public class TipoPago
    {
        public int id { get; set; }
        public string descripcion { get; set; }
    }

    public class FormasPagoTC
    {
        public string id { get; set; }
        public string descripcion { get; set; }
    }

    public class CupoSociedadConyugal
    {
        public decimal cupo { get; set; }
        public string tieneTarjeta { get; set; } //Valida si tiene sociedad conyugal
    }

    //---Comentarios por Defualt cuando el Modelo devuelve respuesta OK
    public class Comentarios5C
    {
        public string codigo { get; set; }
        public string observacion { get; set; }
    }

    public class SociosRequestModelo
    {
        public long codigoSocio { get; set; }
        public string cedula { get; set; }
    }

    public class MontosSolicitudTC
    {
        public decimal MontoMinimo { get; set; }
        public decimal MontoMaximo { get; set; }
    }

    public class TramasModeloTC
    {
        public string Modulo { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
    }
}
