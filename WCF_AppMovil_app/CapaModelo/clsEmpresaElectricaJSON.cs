using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsEmpresaElectricaJSON
    {
        public class clsDatosConsulta
        {
            public string sAccID { get; set; }
            public string sReference { get; set; }
            public string sFormattedName { get; set; }
            public string sCodCompany { get; set; }
            public string sBussArea { get; set; }
            public string sTotOpen { get; set; }
            public string sTotOverdue { get; set; }
            public string sErrType { get; set; }
            public string sErrID { get; set; }
            public string sErrNumber { get; set; }
            public string sErrMessage { get; set; }
            public string sErrLogNo { get; set; }
            public string sErrLogMsgNo { get; set; }
            public string sErrMsgV1 { get; set; }
            public string sErrMsgV2 { get; set; }
            public string sErrMsgV3 { get; set; }
            public string sErrMsgV4 { get; set; }
            public string sErrParameter { get; set; }
            public string sErrRow { get; set; }
            public string sErrField { get; set; }
            public string sErrSystem { get; set; }
            public string sComision { get; set; }
        }

        public class clsDatosDetalleUltimaFactura
        {
            public string sCuentaActivaEmpElec { get; set; }
            public string sNumMedidor { get; set; }
            public string sDirServicio { get; set; }
            public string sDirDistritoCanton { get; set; }
            public string sValConsumoKWH { get; set; }
            public string sLecturaActual { get; set; }
            public string sCliHorario { get; set; }
            public string sMesesPendientes { get; set; }
            public string sMontEnergia { get; set; }
            public string sMontoSubsidios { get; set; }
            public string sMontoComercializacion { get; set; }
            public string sMontoAlumPub { get; set; }
            public string sTotServiElecAlumPub { get; set; }
            public string sTotValPendientes { get; set; }
            public string sMontoContriBomberos { get; set; }
            public string sMontoTasaRecoBasura { get; set; }
            public string sTotValRecuaTerceros { get; set; }
            public string sTotRubElectricos { get; set; }
            public string sMontoSubsidiosCocELectrica { get; set; }
            public string sMontoSubCalenAgua { get; set; }
            public string sMontoSubTariElec { get; set; }
            public string sMontoSubTarifaDignidad { get; set; }
            public string sTotalPagar { get; set; }
        }

        public class clsRespuestaEmpresaElectrica
        {
            public clsRespuestasJSON sRespuesta { get; set; }

            public clsDatosConsulta sDatosConsulta { get; set; }

            public clsDatosDetalleUltimaFactura sDatoaUltimaFactura { get; set; }

            public clsDatosEmpresaElectrica sDatosEmpresaElectrica { get; set; }
        }
    }

    public class clsDatosEmpresaElectrica
    {
        public string sPorcentajePago { get; set; }
        public string sTipoPago { get; set; }
    }

    public class clsEmpresaElectricaJSONPago
    {

        public class clsRespuestaEmpresaElectricaPago
        {
            public string sCodigoTransaServicio { get; set; }
            public string sFechaTransaServicio { get; set; }
            public string sConceptoTransaServicio { get; set; }
            public string sCodigoTransaComision { get; set; }
            public string sFechaTransaComision { get; set; }
            public string sConceptoTransaComision { get; set; }
            public string sCodigoTransaEE { get; set; }
            public string sFechaTransaEE { get; set; }
            public string sConceptoTransaEE { get; set; }
            public string sMensajeEmpresaElectrica { get; set; }
            public clsRespuestasJSON sRespuesta { get; set; }
        }
    }
}
