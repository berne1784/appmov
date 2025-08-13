using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosWSMunicipioCuenca
{
    public class clsJson
    {
        public string abonos { get; set; }
        public string anio { get; set; }
        public string claveCatastral { get; set; }
        public string codgrupo { get; set; }
        public string codigoRubro { get; set; }
        public string descuento { get; set; }
        public string direccion { get; set; }
        public string exoneracion { get; set; }
        public string fechaEmision { get; set; }
        public string indentificacion { get; set; }
        public string intereses { get; set; }
        public string nombre { get; set; }
        public string nombreRubro { get; set; }
        public string porcentajeExoneracion { get; set; }
        public string recargo { get; set; }
        public string titulo { get; set; }
        public string totalAPagar { get; set; }
        public string valorEmision { get; set; }
    }

    public class clsDatosConsulta
    {
        public List<clsJson> clsJson { get; set; }
    }

    public class RespuestaError
    {
        public int codigo { get; set; }
        public string mensaje { get; set; }
        public string descripcion { get; set; }
    }


    //*****PAGOS***

    public class Titulo
    {
        public string titulo { get; set; }
        public int anio { get; set; }
        public string rubro { get; set; }
    }

    public class CabTitulos
    {
        public string fechaHoraLocal { get; set; }
        public string fechaCompensacion { get; set; }
        public string adquiriente { get; set; }
        public string secuencia { get; set; }
        public string autorizacion { get; set; }
        public string terminal { get; set; }
        public List<Titulo> titulos { get; set; }
    }

    //*****RESPUESTA ERROR
    public class clsRespuestaPago
    {
        public string autorizacion { get; set; }
        public string codigo { get; set; }
        public string mensaje { get; set; }
        public string descripcion { get; set; }
    }

    #region CONSULTA APP WEB
    //---CONSULTA APP WEB
    public class clsRespuestaConsulta
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string mensaje { get; set; }
        public List<clsConsultaDatos>ConsultaDatos { get; set; }
    }
    public class clsConsultaDatos
    {
        public int id_consulta { get; set; }
        public string clavecatastral { get; set; }
        public string codigorubro { get; set; }
        public string nombrerubro { get; set; }
        public Decimal total_pagar_rub { get; set; }
        public string clave { get; set; }
        public string nombreContribuyente { get; set; }
        public string identificacionContribuyente { get; set; }
        public Decimal valorComision { get; set; }

        public List<clsConsultaRubros> ConsutaRubros { get; set; }
    }

    public class clsConsultaRubros
    {
        public int id_consulta { get; set; }
        public string id_contribuyente { get; set; }
        public Decimal abonos { get; set; }
        public int anio { get; set; }
        public string clavecatastral { get; set; }
        public string codgrupo { get; set; }
        public string codigorubro { get; set; }
        public Decimal descuento { get; set; }
        public string direccion { get; set; }
        public Decimal exoneracion { get; set; }
        public string fechaemision { get; set; }
        public Decimal intereses { get; set; }
        public string nombre { get; set; }
        public string nombrerubro { get; set; }
        public Decimal porcentajeexoneracion { get; set; }
        public Decimal recargo { get; set; }
        public string titulo { get; set; }
        public Decimal totalapagar { get; set; }
        public Decimal valoremision { get; set; }
        public string id_clave_catastral { get; set; }
        public string clave { get; set; }
        public int num_registro { get; set; }
    }
    #endregion

    #region PAGO APP WEB
    public class RequestPagoMunicipio
    {
        public string CodigoSocio { get; set; }
        public string CedulaSocio { get; set; }
        public string NumeroCuentaSocio { get; set; }
        public string Referencia { get; set; }
        public string SecuenciaConsulta { get; set; }
        public string IdentificacionContribuyente { get; set; }
        public string NombreContribuyente { get; set; }
        public Decimal TotalRubros { get; set; }
        public Decimal ValorComision { get; set; }
        public Decimal TotalPagar { get; set; }
        public string Maquina { get; set; }
        public string Plataforma { get; set; }
       public List<RequestPagoDetalleMunicipio> Detalle { get; set; }
    }

    public class RequestPagoDetalleMunicipio
    {
        public Decimal num_registro { get; set; }
        public int anio { get; set; }
        public string clavecatastral { get; set; }
        public string titulo { get; set; }
        public string codigorubro { get; set; }
        public Decimal total_rubros { get; set; }
    }

    public class secuenciaPago
    {
        public string SecuenciaPago { get; set; }
    }
    #endregion

    #region DATOS COMPROBANTE
    public class DatosComprobante
    {
        public string nombre_contribuyente { get; set; }
        public string id_contribuyente { get; set; }
        public string autorizacion { get; set; }
        public Decimal total_rubros { get; set; }
        public Decimal comision { get; set; }
        public decimal total_pagar { get; set; }
        public string fecha_registro { get; set; }

        public List<DatosDetComprobante> Detalle { get; set; }
    }

    public class DatosDetComprobante
    {
        public string clavecatastral { get; set; }
        public string codigorubro { get; set; }
        public string nombrerubro { get; set; }
        public string titulo { get; set; }
        public int anio { get; set; }
        public Decimal totalapagar { get; set; }
    }
    #endregion
}
