using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos
{
    public class RespuestaConsultaEtapa
    {
        public List<DeudasEtapa> deudas { get; set; }
    }

    public class DeudasEtapa
    {
        public string identificacionDeuda { get; set; }
        public string idReferencia { get; set; }
        public string tipoServicio { get; set; }
        public string servicioNombre { get; set; }
        public string clienteCod { get; set; }
        public string clienteCRP { get; set; }
        public string nombreRazonSocial { get; set; }
        public string documentosPendientes { get; set; }
        public string fechaUltimoPago { get; set; }
        public string catCliente { get; set; }
        public string deudaDocumentos { get; set; }
        public string deudaIntereses { get; set; }
        public string deudaCoactiva { get; set; }
        public string deudaActual { get; set; }
        public string estado { get; set; }
        public string medidor { get; set; }
        public string promedio { get; set; }
        public string ultLectura { get; set; }
        public string iva { get; set; }
        public string ice { get; set; }
        public string codigoRubroConta { get; set; }
        public string codigoEstado { get; set; }
    }

    public class RespuestaPagoEtapa
    {
        public string entidadExterna { get; set; }
        public string estadoSolicitud { get; set; }
        public string numTransaccion { get; set; }
        public string identificadorDeuda { get; set; }
        public string insCodReferencia { get; set; }
        public string nombresRazonSocial { get; set; }
        public string mensajeCliente { get; set; }
        public string montoPagar { get; set; }
        public string codigoEstado { get; set; }
    }

    public class ConsultaComprobante
    {
        public string identificadordeuda { get; set; }
        public string montopagar { get; set; }
        public string sPlataforma { get; set; }
        public string numtransaccion { get; set; }
        public string causaReverso { get; set; }
        
    }
}
