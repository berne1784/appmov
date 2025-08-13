using CapaFirmaElectronica;
using System;
using System.Collections.Generic;

namespace CapaLicitudes
{
    public class ListaOrigenDestinoFondos
    {
        public List<Fondos> fondos { get; set; }
    }

    public class Fondos
    {
        public int codigo { get; set; }
        public string descripcion { get; set; }
    }
    public class VerificaLicitudesResponse
    {
        public int numeroLicitudes { get; set; }
        public bool forzar { get; set; }
    }

    public class ListaLicitudesPendientes
    {
        public List<LicitudPendiente> licitudes { get; set; }
    }

    public class LicitudPendiente
    {
        public int codigo { get; set; }
        public string fecha { get; set; }
        public double acumulado { get; set; }
        public string descripcion { get; set; }
        public string tipoLicitud { get; set; }
    }

    public class GuardarDatosLicitudRequest
    {
        public int secuenciLicitud { get; set; }
        public int codigoSocio{ get; set; } 
        public string origenFondos{ get; set; } 
        public string utilizacionFondos{ get; set; }
        public int codigoFondosDestino{ get; set; }
        public int codigoFondosProve{ get; set; } 
        public string origenFondosOtro{ get; set; }
        public string ultizacionFondosOtros{ get; set; }
        public int codigoEmpresa{ get; set; }
        public string placa{ get; set; }
        public string marca{ get; set; } 
        public string modelo{ get; set; } 
        public string anio{ get; set; } 
        public string tipo{ get; set; } 
        public string direcccion{ get; set; } 
        public string duenio{ get; set; } 
        public string remesadora{ get; set; } 
        public string pais{ get; set; } 
        public string nombreRemi{ get; set; } 
        public string lugarTrabajo{ get; set; }
        public string tiempoAho{ get; set; }
        public string ubicacionAho{ get; set; }
        public string antecesor{ get; set; } 
        public string otogante{ get; set; } 
        public string deudor{ get; set; } 
        public string comprador{ get; set; } 
        public string parentesco{ get; set; } 
        public string motivo{ get; set; }
    }

    public class RequestFirmaDocumentoQr
    {
        public DatosSocioFirmaDigital datosFirma { get; set; }
        public string nombreDocumento { get; set; }
        public string base64DocumentoSinFirmar { get; set; }
        public string url { get; set; }
        public string secuenciLicitud { get; set; }
    }

    public class RequestTransaccionesLicitud
    {
        public int codigoSocio { get; set; }
        public string numeroCuenta { get; set; }
    }

    public class RequestSignDocumentQr
    {
        public string nombre_documento { get; set; }
        public string id_documento { get; set; }
        public string identificacion { get; set; }
        public string usuario { get; set; }
        public string nombre_dispositivo { get; set; }
        public string ip_dispositivo { get; set; }
        public string validez_documento { get; set; }
        public string documento_base64 { get; set; }
        public string descripcion_documento { get; set; }
        public string codigoSecuenciaLicitud { get; set; }
        public string codigoSocio { get; set; }
    }

    public class TransaccionesLicitud
    {
        public DateTime fecha { get; set; }
        public double valor { get; set; }
        public string descripcion { get; set; }
    }
}
