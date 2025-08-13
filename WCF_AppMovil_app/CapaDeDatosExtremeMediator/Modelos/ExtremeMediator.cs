using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos
{
    class ExtremeMediator
    {

    }


    public class DatosTransaRevePago
    {
        public string sAccion { get; set; }
        public string sCodigoEmpresa { get; set; }
        public string sCodigoMoneda { get; set; }
        public string sCodigoTipoCliente { get; set; }
        public string sCodigoSucursal { get; set; }
        public string sCodigoAgencia { get; set; }
        public string sCodigoProductoTN { get; set; }
        public string sCodigoTransaccionTN { get; set; }
        public string sCodigoConceptoTN { get; set; }
        public string sCuentaBancos { get; set; }
        public string sNumeroCuenta { get; set; }
        public string sIdentificacion { get; set; }
        public string sNumeroComprobante { get; set; }
        public string sValorEfectivo { get; set; }
        public string sValorCheque { get; set; }
        public string sObservaciones { get; set; }
        public string sNombreMaquina { get; set; }
        public string sCodigoUsuario { get; set; }
        public string sCedulaPersonaRealizaTransa { get; set; }
        public string sNombrePersonaRealizaTransa { get; set; }
        public string sValorTransaCodDesglose { get; set; }

    }

    public class DatosComision
    {
        public string sCodigoOTProductoOT { get; set; }
        public string sCodigoOTTransaccionesOT { get; set; }
        public string sCodigoConceptoOT { get; set; }
        public string sCuentaBancosOT { get; set; }
        public string sNumeroComprobanteOT { get; set; }
        public string sValorEfectivoOT { get; set; }
        public string sValorChequeOT { get; set; }
        public string sObservacionesOT { get; set; }
        public string sCodigoSucursalDestinoOT { get; set; }
        public string sCodTransaOTElimina { get; set; }
        public string dtDineroOT { get; set; }
        public string sExclusivoComision { get; set; }
    }

    public class DatosNotaCredito
    {
        public string sCodigoProductoNC { get; set; }
        public string sCodigoTransaccionNC { get; set; }
        public string sCodigoConceptoNC { get; set; }
        public string sIdentificacionEmpresaNC { get; set; }
        public string sNumeroCuentaNC { get; set; }
        public string sObservacionesNC  { get; set; }
    }


    public class DatosTransaccion
    {
        public string sTipoID { get; set; }
        public string sIDContribuyente { get; set; }
        public string sNombreContribuyente { get; set; }
        public string sEsSocio { get; set; }
        public string sCodigoSocio { get; set; }
        public string sPorcentajeIVA { get; set; }
        public string sTotalRubros { get; set; }
        public string sTotalPagar { get; set; }
        public string sPlataforma { get; set; }
        public string sTelefonoContribuyente { get; set; }
        public string sEmailContribuyente { get; set; }
        public string dsRubros { get; set; }
        public string sObservacionesAnula { get; set; }
        public string sSecuencia { get; set; }
        public string sCodigoIP { get; set; }
        public string scanal { get; set; }
        public string sIDPropietario { get; set; }
        public string sNombrePropietario { get; set; }
    }

    public class DatosReverso
    {
        public string sCodigoProductoReverso { get; set; }
        public string sCodigoTransaccionReverso { get; set; }
        public string sCodigoConceptoReverso { get; set; }
        public string sCodigoUsuarioTransaccion { get; set; }
        public string sCodigoSucursalTransaccion { get; set; }
        public string sCodigoAgenciaTransaccion { get; set; }
    }
    
    public class Rubros
    {
        public string DeudaId { get; set; }
        public string Valor { get; set; }
        public string SolicitudId { get; set; }
        public string multas { get; set; }
        public string iva { get; set; }
        public string mora { get; set; }
        public string descripcion { get; set; }
        public string descuento { get; set; }
        public string direccion { get; set; }
        public string fecha { get; set; }
        public string impuestoID { get; set; }
        public string impuestoNom { get; set; }
    }
    
    
    public class DatosEmpresaRecaudar
    {
        public string iservicio { get; set; }
        public string ientidadexterna { get; set; }
        public string icuentabancaria { get; set; }
        public string iformapago { get; set; }
        public string icanaltransacional { get; set; }
        public string iidentificadordeuda { get; set; }
        public string imontopagar { get; set; }
        public string inumtransaccion { get; set; }
    }

    public class DataComision
    {
        public string codCuentas { get; set; }
        public string idEdentidad { get; set; }
        public string cuenNumeroCuenta { get; set; }
        public string ctaCteIfi { get; set; }
        public string ctaCteIp { get; set; }
        public string docAprobacionBce { get; set; }
        public string valorPorcRubro { get; set; }
        public string valorComision { get; set; }
    }

    public class sParametrosJSON
    {
        public List<Rubros> rubros { get; set; }
    }

    public class RespuestaPago
    {
        public string Transaccion { get; set; }
        public string Mensaje { get; set; }
        public string Comprobante { get; set; }

    }

    public class RespuestaPagoTranvia
    {
        public string Transaccion { get; set; }
        public string Mensaje { get; set; }
        public string msg_informativo { get; set; }
        public RespuestaConsultaPagoTranvia Comprobante { get; set; }

    }


    public class OpcionesPago 
    {
        public string idProd { get; set; }
        public string nombreProd { get; set; }
        public string codigoProd { get; set; }
        public string estadoProd { get; set; }
        public string etiquetaProd { get; set; }
        public string ejemploProd { get; set; }
        public string idBusquedaProd { get; set; }
    }

    public class Favorito
    {
        public string codigoFavSocio { get; set; }
        public string numSecuencia { get; set; }
        public string descripcion { get; set; }
    }
}
