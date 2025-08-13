using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    /**
     * JSON Response: 1. /qr-generation-process
     */
    public class clsBilleteraExternaJSON
    {
        public CodigoQr data { get; set; }
        public string codigoTransaccion { get; set; }
        public string mensaje { get; set; }
        public List<ErroresArrayQr> errores { get; set; }
    }

    public class CodigoQr
    {
        public string qr { get; set; }
    }

    public class ErroresArrayQr
    {
        public string etiqueta { get; set; }
        public string mensaje { get; set; }
    }

    public class DataTransaccionGeneraQr
    {
        public string codigoInstitucion { get; set; }
        public string nombreUsuario { get; set; }
        public string contrasena { get; set; }
        public string monto { get; set; }
        public string codigoTransaccion { get; set; }
        public string codigoSucursal { get; set; }
        public string terminal { get; set; }
        public string identificacionSocio { get; set; }
        public string identificacionCajera { get; set; }
        public string nombreCajera { get; set; }
        public string ciudad { get; set; }
        public string direccionSucursal { get; set; }
        public string nombreSucursal { get; set; }
        public string estado { get; set; }
        public string sucursalEntidadExterna { get; set; }
        //Datos Pago
        public string uuid { get; set; }
        public string codigoMovimiento { get; set; }
        //Datos Reverso
        public string codigoReverso { get; set; }
        public string numeroFactura { get; set; }
        public string observacionReverso { get; set; }
    }

    /**
     * JSON para validar los pagos con Código QR
     */
    public class InfoRequestVerifyPaymentQr
    {
        public string nombreUsuario { get; set; }
        public string contrasena { get; set; }
        public string codigoTransaccion { get; set; }
    }

    public class InfoResponseVerifyPaymentQr
    {
        public InfoDataVerifyPaymentQr data { get; set; }
        public string mensaje { get; set; }
        public List<ErroresArrayQr> errores { get; set; }
    }

    public class InfoDataVerifyPaymentQr
    {
        public string documentoTransaccion { get; set; } //Codigo_Movimiento: coopcrea.capta_billelect_externa | Numero_Transfer: coopcrea.capta_transf_entre_cuen
        public string estado { get; set; }
        public string uuidTransaccion { get; set; }
        public string monto { get; set; }
    }

    /**
    * JSON para reversar el pago con Código QR
    */
    public class InfoResponseReversePaymentQr
    {
        public InfoDataReversePaymentQr data { get; set; }
        public string mensaje { get; set; }
        public List<ErroresArrayQr> errores { get; set; }
    }

    public class InfoDataReversePaymentQr
    {
        public string documentoTransaccion { get; set; } //Codigo_Movimiento: coopcrea.capta_billelect_externa | Numero_Transfer: coopcrea.capta_transf_entre_cuen
        public string monto { get; set; }
        public string codigoTransaccion { get; set; }//CORAL
    }

    public class DataMovementTransactionQr 
    {
        public string tipo { get; set; }
        public string cedula { get; set; } 
        public string codigoMovimiento { get; set; }
    }
}