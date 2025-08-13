using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CantonesParroquias
    {
        public List<clsCantonParroquiaJSON> parroquias { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }
    public class clsCantonParroquiaJSON
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class InfoPersonalJSON
    {
        public string id { get; set; }
        public string nombres { get; set; }
        public string lugar_nacimiento { get; set; }
        public string genero { get; set; }
        public string fecha_nacimiento { get; set; }
        public string estado_civil { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class InfoContactoJSON
    {
        public string telefono { get; set; }
        public string celular { get; set; }
        public string email { get; set; }
        public string codigo_canton_parroquia { get; set; }
        public string sector { get; set; }
        public string calle_principal { get; set; }
        public string numero_casa { get; set; }
        public string calle_secundaria { get; set; }
        public string referencia { get; set; }
        public string num_reg_dir { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class InfoTrabajoActualJSON
    {
        public string razon_social { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string observaciones { get; set; }
        public string num_reg_trabajo { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class DestinosEconomicos
    {
        public List<clsDestinoEconomicoJSON> lista { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsDestinoEconomicoJSON
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class DatosTipoCredito
    {
        public List<clsAprobacionRequisitoCreditoJSON> c_aprobacion { get; set; }
        public clsDatosProductoCreditoJSON datos_producto { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsAprobacionRequisitoCreditoJSON
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string cumple { get; set; }
        public string mensaje { get; set; }

        public string mostrarPantalla { get; set; }
    }

    public class clsDatosProductoCreditoJSON
    {        
        public string monto_minimo { get; set; }
        public string monto_maximo { get; set; }
        public string plazo_maximo { get; set; }
        public string tasa_interes { get; set; }
        public string capacidad_pago { get; set; }
        public string capacidad_endeudamiento { get; set; }
    }

    public class TiposCredito
    {
        public List<clsTipoCreditoJSON> lista { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsTipoCreditoJSON
    {
        public string codigo_producto { get; set; }
        public string descripcion { get; set; }
    }

    public class TablaAmortizacionCredilinea
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public List<clsImpCredJSON> listaImpCred { get; set; }
        public List<clsRubrosTAJSON> listaRubros { get; set; }
        public List<clsTablaAmortizaJSON> listaTablaAmortiza { get; set; }
    }

    public class clsImpCredJSON
    {
        public string codigo_tipo_impuesto { get; set; }
        public string descripcion { get; set; }
        public string tabla { get; set; }
        public string campo { get; set; }
        public string valor_procentaje { get; set; }
        public string valor { get; set; }
        public string valor_total { get; set; }
        public string modifica_interes { get; set; }
    }

    public class clsRubrosTAJSON
    {
        public string forma_aplica { get; set; }
        public string codigo_ot_rub_ad { get; set; }
        public string descripcion { get; set; }
        public string codigo_producto_capta { get; set; }
        public string cuen_numero_cuenta { get; set; }
        public string tabla { get; set; }
        public string campo { get; set; }
        public string procentaje_valor { get; set; }
        public string valor { get; set; }
        public string valor_total_flat { get; set; }
        public string valor_total_dist_cansol { get; set; }
        public string valor_total_dist_salcap { get; set; }
        public string tipo_calculo { get; set; }
        public string cue_codigo { get; set; }
        public string modifica_valor { get; set; }
        public string tipo_cuenta { get; set; }
    }

    public class clsTablaAmortizaJSON
    {
        public string orden_cuota { get; set; }
        public string fecha_vence { get; set; }
        public string saldo { get; set; }
        public string capital { get; set; }
        public string interes { get; set; }
        public string pago { get; set; }
        public string rubros { get; set; }
        public string total { get; set; }
    }

    public class ListaPolizasGarantias
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public List<clsPolizaCredLinea> polizas { get; set; }
    }

    public class clsPolizaCredLinea
    {
        public string NumPoliza { get; set; }
        public string Capital { get; set; }
        public string FechaVencimiento { get; set; }
    }

    public class clsConsultaNovacion
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public List<ConsultaNovacion> datos { get; set; }
    }

    public class ConsultaNovacion
    {        
        public string NumCredito { get; set; }
        public string FechaCredito { get; set; }
        public string MontoSolicitado { get; set; }
        public string SaldoCapital { get; set; }
        public string Interes { get; set; }
        public bool Checkbox { get; set; }
        public bool Mostrar { get; set; }
    }

    public class clsCreditosLineaCredito
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public List<CreditoLineaCredito> creditos { get; set; }
    }

    public class CreditoLineaCredito
    {
        public string num_cred { get; set; }
        public string fecha { get; set; }
        public string valor { get; set; }
        public string producto { get; set; }
        public string estado { get; set; }
    }

    public class clsDocumentosCreditoLinea
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public List<DocumentoCreditoLinea> documentos { get; set; }
    }

    public class DocumentoCreditoLinea
    {
        public string NumCredito { get; set; }
        public string CodDocumento { get; set; }
        public string Documento { get; set; }
    }
}
