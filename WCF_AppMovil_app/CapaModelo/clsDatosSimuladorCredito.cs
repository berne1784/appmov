using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{

    public class clsRespuesta
    {
        public string sCodigoError { get; set; }
        public string sMensaje { get; set; }
    }
    public class clsDatosSimuladorCredito
    {
        public class clsTipoCredito
        {
            public string sCodigoGrupo { get; set; }
            public string sDescripcionGrupo { get; set; }
            public string sDescripcionWeb { get; set; }
            public string sOrden { get; set; }
            public string sCodigoProducto { get; set; }
            public string sTasaInteres { get; set; }
        }

        public class clsPeriodicidad
        {
            public string sCodigo { get; set; }
            public string sDescripcion { get; set; }
            public string sDias { get; set; }
            public string sOrden { get; set; }
        }

        public class clsTipoTabla
        {
            public string sCodigo { get; set; }
            public string sDescripcion { get; set; }
            public string sOrden { get; set; }
        }

        public class clsRespuestaDatosSuimulador
        {
            public clsRespuesta s1Respuesta { get; set; }

            public List<clsTipoCredito> sDatosTipoCredito { get; set; }
            public List<clsPeriodicidad> sDatosPeriodicidad { get; set; }
            public List<clsTipoTabla> sTipoTabla { get; set; }
        }
    }

    public class clsTablas
    {
        public class clsRubros
        {
            public string sFormaAplica { get; set; }
            public string sCodigoOtRubAd { get; set; }
            public string sDescripcion { get; set; }
            public string sCodigoProductoCapta { get; set; }
            public string sCuenNumeroCuenta { get; set; }
            public string sTabla { get; set; }
            public string sCampo { get; set; }
            public string sPorcValor { get; set; }
            public string sValor { get; set; }
            public string sValorTotalFlat { get; set; }
            public string sValorTotalDistCansol { get; set; }
            public string sValorTotalDistSalcap { get; set; }
            public string sTipoCalculo { get; set; }
            public string sCueCodigo { get; set; }
            public string sModificaValor { get; set; }
            public string sTipoCta { get; set; }
        }

        public class clsTablaAmortizacion
        {
            public string sOrdenCuota { get; set; }
            public string sFechaVence { get; set; }
            public string sSaldo { get; set; }
            public string sCapital { get; set; }
            public string sInteres { get; set; }
            public string sPago { get; set; }
            public string sRubros { get; set; }
            public string sTotal { get; set; }
        }

        public class clsTotalesTablaAmortizacion
        {
            public string TotalCapital { get; set; }
            public string TotalInteres { get; set; }
            public string TotalRubros { get; set; }
            public string TotalGeneral { get; set; }
        }

        public class clsRespuestaDatosTablas
        {
            public clsRespuesta s1Respuesta { get; set; }

            public string sOUTPeriodicidad { get; set; }

            public List<clsRubros> sDatosRubros { get; set; }
            public List<clsTablaAmortizacion> sDatosTablaAmortizacion { get; set; }
            public List<clsTotalesTablaAmortizacion> sTotales { get; set; }
        }
    }

    public class clsAhorroProgramado
    {
        public class clsTablaAhProgramado
        {
            public string sOrdenCuota { get; set; }
            public string sValorCuota { get; set; }
            public string sInteres { get; set; }
            public string sValorRubro { get; set; }
            public string sValorAcumulado { get; set; }
            public string sTotal { get; set; }
            public string sFechaVence { get; set; }
            public string sEstado { get; set; }
        }

        public class clsTotalesAhProgramado
        {
            public string sTotalCapital { get; set; }
            public string sTotalInteres { get; set; }
            public string sTotal { get; set; }
        }

        public class clsRespuestaDatosAhProgramado
        {
            public clsRespuesta s1Respuesta { get; set; }

            public string sOUTTasaInteres { get; set; }

            public List<clsTablaAhProgramado> sTablaAhProgramado { get; set; }
            public List<clsTotalesAhProgramado> sTotalAhProgramado { get; set; }
        }
    }

    public class clsPoliza
    {
        public class clsParametros
        {
            public string sCodigoCaptaVista { get; set; }
            public string sDescripcion { get; set; }
            public string sTasa { get; set; }
            public string sPeriodicidad { get; set; }
        }

        public class clsRespuestaPoliza
        {
            public clsRespuesta s1Respuesta { get; set; }

            public string sPermisoCambiaInt { get; set; }
            public string sTieneRetencion { get; set; }
            public string sTasaInteres { get; set; }
            public string sInteres { get; set; }
            public string sInteresMensual { get; set; }
            public string sRetencionImpuestos { get; set; }
            public string sTotal { get; set; }
            public string sFechaVencimiento { get; set; }
            public string sDiaVencimiento { get; set; }

            public List<clsParametros> sParametros { get; set; }
        }
    }
    public class clsValidaValorCredito
    {
        public class clsRespuestaValorCredito
        {
            public clsRespuesta s1Respuesta { get; set; }
            public string sTasaInteres { get; set; }
        }
    }
}
