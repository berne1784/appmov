using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsFacilitoJSON
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public string SecuenciaConsulta { get; set; }
        public string NombreDuenio { get; set; }
        public string CedulaRUCDuenio { get; set; }
        public decimal ValorPagado { get; set; }
        public decimal ValorComision { get; set; }
        public string XMLDATA { get; set; }
        public List<clsFacilitoProducto> productos { get; set; }
        public List<clsValorRecarga> valoresRecargas { get; set; }
        public List<clsListaRubrosIESS> ListaRubrosIESS { get; set; }
        public List<clsListaRubrosETAFASHION> ListaRubrosETAFASHION { get; set; }
        public List<RubroGadMorona> ListaRubrosGadMorona { get; set; }
    }

    public class clsFacilitoGuardarPago
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public string dataPago { get; set; }
    }

    public class clsFacilitoProducto
    {
        public string Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string TituloReferencia { get; set; }
    }

    public class clsValorRecarga
    {
        public string CodigoProducto { get; set; }
        public string Valor { get; set; }
    }

    public class clsListaRubrosIESS
    {
        public string sPrioridad { get; set; }
        public string sPeriodo { get; set; }
        public string sMedidor { get; set; }
        public string sTipo { get; set; }
        public string sFechaVencimiento { get; set; }
        public decimal sValorPagado { get; set; }
        public string sIdPago { get; set; }
        public string sSecPago { get; set; }
        public string sPagoParcial { get; set; }
        public string sAcciones { get; set; }
        public string sConcepto { get; set; }
        public string sXML { get; set; }
    }

    public class clsListaRubrosETAFASHION
    {
        public string sPrioridad { get; set; }
        public string sPeriodo { get; set; }
        public string sMedidor { get; set; }
        public string sTipo { get; set; }
        public decimal sValorPagado { get; set; }
        public string sIdPago { get; set; }
        public string sPagoParcial { get; set; }
        public string sXML { get; set; }
    }

    public class RubroGadMorona
    {
        public string Prioridad { get; set; }
        public string Periodo { get; set; }
        public string Descripcion { get; set; }
        public string Medidor { get; set; }
        public decimal ValorPagado { get; set; }
        public string IdPago { get; set; }
        public string MesPago { get; set; }
        public string InfoTrama { get; set; }
        public string InfoTramaSalt { get; set; }
        public string InfoTramaFirma { get; set; }
        public string Xml { get; set; }        
    }
}
