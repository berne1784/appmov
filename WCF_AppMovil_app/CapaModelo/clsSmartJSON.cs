using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsSmartJSON<T>
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public T sPayload { get; set; }
    }

    public class AyudasSmart
    {
        public string id { get; set; }
        public string descripcion { get; set; }
    }

    public class ConfiguracionDPF
    {
        public string capital_minimo { get; set; }
        public string capital_maximo { get; set; }
        public string plazo_minimo { get; set; }
        public string plazo_maximo { get; set; }
        public string frecuencia_pago { get; set; }
        public string actividad_financiera { get; set; }
        public string codigo_producto { get; set; }
        public string codigo_usuario { get; set; }
    }


    public class FrecuenciaPagoDPF
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class PorcentajeImpRetencionDPF
    {
        public string descripcion { get; set; }
        public string porcentaje { get; set; }
    }

    public class DatosSociosDPF
    {
        public string usuarios_asesor { get; set; }
        public string tipo_persona { get; set; }
        public string es_financiera { get; set; }
        public string porcentaje_seleccionado { get; set; }
    }

    public class ParentescoDPF
    {
        public string codigo_parentesco { get; set; }
        public string descripcion { get; set; }
    }

    public class CertificadoParametrosDPF
    {
        public string retencion { get; set; }
        public string tasa_interes { get; set; }
        public string total_interes { get; set; }
        public string total_interes_mensual { get; set; }
        public string total_ret_imp_pago_int { get; set; }
        public string total { get; set; }
        public string fecha_vencimiento { get; set; }
        public string dia { get; set; }
        public string fecha_captacion { get; set; }
    }

    public class RequisitosDPF
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string cumple { get; set; }
        public string mensaje { get; set; }
        public string mostrar_pantalla { get; set; }
    }

    public class DatosDocumentosDPF
    {
        public string codigo_plazo { get; set; }
        public string capital { get; set; }
        public string tasa_interes { get; set; }
        public string dias_plazo { get; set; }
        public string interes { get; set; }
        public string total { get; set; }
        public string fecha_captacion { get; set; }
        public string fecha_vencimiento { get; set; }
        public string retencion_imp_renta { get; set; }
        public string forma_pago_interes { get; set; }
    }

    /**************************FONDO SMART************************/
    public class ConfiguracionFondoSmart
    {
        public decimal TasaInteres { get; set; }
        public int CodigoProducto { get; set; }
        public string FechaVencimiento { get; set; }
        public string ContratoFondoSmart { get; set; }
    }

    public class DatoFondoSmart
    {
        public decimal NumeroCuenta { get; set; }
        public decimal TasaInteres { get; set; }
        public string FechaVencimiento { get; set; }
        public string Plazo { get; set; }
        public string Meses { get; set; }
    }

    /**************************Cesion DPF************************/
    public class ConsultaSocioDPF
    {
        public SocioDPF socio { get; set; }
        public List<CuentasSocioDPF> cuentas { get; set; }
    }

    public class SocioDPF
    {
        public int CodigoSocio { get; set; }
        public string Nombres { get; set; }
        public string ID { get; set; }
        public string EsFinanciera { get; set; }
        public string Email { get; set; }
        public string TipoPoliza { get; set; }
        public int UsuarioAsesor { get; set; }
    }

    public class CuentasSocioDPF
    {
        public int CodigoProducto { get; set; }
        public int CuentaNumero { get; set; }
        public string CuentaNombre { get; set; }
        public string NombreProducto { get; set; }
    }

    public class SolicitudCesionDPF
    {
        public int CodigoSolicitud { get; set; }
        public string CesanteNombre { get; set; }
        public string CesanteID { get; set; }
        public string CesionarioNombre { get; set; }
        public string CesionarioID { get; set; }
        public float Total { get; set; }
        public string Fecha { get; set; }
        public int CodigoDPF { get; set; }
        public int NumeroCuentaCesionario { get; set; }

    }
}
