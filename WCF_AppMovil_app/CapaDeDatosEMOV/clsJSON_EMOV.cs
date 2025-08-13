using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosEMOV
{
    public class clsJSON_EMOV
    {

    }

    #region JSON CONSULTA
    public class clsJsonDatosRequest
    {
        public string xKey { get; set; }
        public string xIdBusqueda { get; set; }
        public string xTipoBusqueda { get; set; }
        public string xTipoTran { get; set; }
        public string xReferencia { get; set; }

    }

    public class SdtCabServ
    {
        public string codigo { get; set; }
        public string desccrip { get; set; }
        public string rubro { get; set; }
        public string total { get; set; }
    }

    public class SdtDatos
    {
        public string identificacion { get; set; }
        public string nombreCompleto { get; set; }
        public string nombre1 { get; set; }
        public string nombre2 { get; set; }
        public string total { get; set; }
    }

    public class SdtDetServ
    {
        public string descrip { get; set; }
        public string fecha { get; set; }
        public int item { get; set; }
        public string iva { get; set; }
        public string otros { get; set; }
        public string placa { get; set; }
        public string refere { get; set; }
        public string rubro { get; set; }
        public string total { get; set; }
        public string valor { get; set; }
    }

    public class clsRootConsulta
    {
        public List<SdtCabServ> sdtCabServ { get; set; }
        public SdtDatos sdtDatos { get; set; }
        public List<SdtDetServ> sdtDetServ { get; set; }
        public string xError { get; set; }
    }
    #endregion

    #region JSON PAGO
    public class clsParametrosPagoCab
    {
        public string xKey { get; set; }
        public string xNroTransacc { get; set; }
        public string xUsuario { get; set; }
        public int xEstablecimiento { get; set; }
        public clsSdtPersona sdtPersona { get; set; }
        public List<clsSdtRecServicios> sdtRecServicios { get; set; }
        public List<clsSdtRecManual> sdtRecManual { get; set; }
    }

    public class clsSdtPersona
    {
        public string identificacion { get; set; }
        public string tipoid { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string telefono { get; set; }
        public string movil { get; set; }
        public string direccion { get; set; }
        public string mail { get; set; }
    }

    public class clsSdtRecServicios
    {
        public int lote { get; set; }
        public string rubro { get; set; }
        public decimal total { get; set; }
    }

    public class clsSdtRecManual
    {
        public string rubro { get; set; }
        public int item { get; set; }
        public decimal precio { get; set; }
        public int cantidad { get; set; }
        public decimal total { get; set; }
        public string placa { get; set; }
    }
    #endregion

    #region JSON REVERSO
    public class clsSdtReverso
    {
        public string xKey { get; set; }
        public string xNroTransacc { get; set; }
        public string xUsuarioRec { get; set; }
        public string xUsuarioApr { get; set; }
    }
    #endregion

    #region ERROR
    public class clsError
    {
        public string xError;
    }
    #endregion


    public class RequestPagoEmovEmail
    {
        public string totalRubros { get; set; }
        public string totalPagar { get; set; }
        public string comision { get; set; }
        public string secuenciaPago { get; set; }
        public decimal totalRubrosManuales { get; set; }
        public string sucursalSocio { get; set; }
        public string idDispositivo { get; set; }
        public string plataforma { get; set; }
        public string codigoUsuario { get; set; }
        public string codigoSocio { get; set; }
        public string numeroCuentaSocio { get; set; }
        public string referencia { get; set; }
        public string secuenciaConsulta { get; set; }
        public List<RubroEmov> rubros { get; set; }

        public class RubroEmov
        {
            public int pn_secuencia_pago { get; set; }
            public int pn_secuencia_consulta { get; set; }
            public int pn_codigo { get; set; }
            public string pv_rubro { get; set; }
            public decimal pn_total_rubros { get; set; }
            public string pv_descripcion_rubro { get; set; }

            // Rubros manuales
            public string pv_placa { get; set; }
            public decimal pn_valor { get; set; }
            public int pn_cantidad { get; set; }
            public decimal pn_total { get; set; }
        }


        public class Comprobante
        {
            public string descripcion { get; set; }
            public string valorRubro { get; set; }
            public string totalRubros { get; set; }
            public string comision { get; set; }
            public string totalPago { get; set; }

        }

    }


}
