using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosEquifax360
{
    public class ClsWSEquifax360
    {
        CultureInfo culture;

        public DataSet ReporteCompleto360(string sUsuario, string sClave, string tipoDocumento, string numeroDocumento,
                                          out int codigoConsulta, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            codigoConsulta = 0;
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;


                Info = WS.ObtenerReporte360(wsCabecera, tipoDocumento, numeroDocumento, out codigoConsulta, out mensajeError, out xmlrequest, out xmlresponse);
                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }
            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelDetalleOperacionesYEntidades(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                        string calificacion, string fechaCorte, string sistema, out string mensajeError,
                                                        out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelDetalleOperacionesYEntidades(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, calificacion, fechaCorte, sistema, out mensajeError, out xmlrequest, out xmlresponse);

                //---Lleno informacion temporal para pruebas
                /*Info.Tables[0].Rows.Add(new Object[]
                {
                    DateTime.Parse(fechaCorte),
                    "OPERACION PRUEBA 2",
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    "a",
                    "b",
                    "c",
                    "d",
                    "e",
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    "operacion param",
                    1,
                    "x",
                    "y",
                    "z",
                    5,
                    "sol",
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    "e",
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    "a",
                    sistema
                });*/

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleOperacionesYEntidades: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelDetalleDeLaOperacion(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                 int codigoInstitucion, string numeroOperacion, string codigoTC, int codigoTarjeta, string fechaCorte,
                                                 string codigoTipoDeudor, string sistema, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelDetalleDeLaOperacion(idReportePadre, tipoDocumento, numeroDocumento, codigoInstitucion, numeroOperacion, codigoTC, codigoTarjeta, fechaCorte, codigoTipoDeudor, sistema, out mensajeError);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelDireccionesyTelefonos(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                         out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelDireccionesyTelefonos(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelIndexPymes(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                              out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelIndexPymes(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelHistoriaSeguridadSocial(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                           int mesesAtras, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelHistoriaSeguridadSocial(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, mesesAtras, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelTotalDeudaHistorica(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                   int mesesAtras, string tipoDeuda, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelTotalDeudaHistorica(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, mesesAtras, tipoDeuda, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                                               int mesesAtras, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, mesesAtras, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelHistoricoEstructuraVencimientos(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                                   int mesesAtras, string tipoDeuda, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelHistoricoEstructuraVencimientos(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, mesesAtras, tipoDeuda, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelOperacionesPorInstitucion(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                             int codigoInstitucion, string tipoCredito, string tipoVencimiento, string calificacion, string fechaCorte,
                                                             out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelOperacionesPorInstitucion(idReportePadre, tipoDocumento, numeroDocumento, codigoInstitucion, tipoCredito, tipoVencimiento, calificacion, fechaCorte, out mensajeError);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelSaldoPorVencerPorInstitucion(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                                int codigoInstitucion, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelSaldoPorVencerPorInstitucion(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, codigoInstitucion, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }

        public DataSet ObtenerNivelDetalleVencidoPorInstitucion(string sUsuario, string sClave, int idReportePadre, string tipoDocumento, string numeroDocumento,
                                                                string tipoDeuda, int codigoInstitucion, out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            xmlrequest = "";
            xmlresponse = "";
            DataSet Info;

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                Equifax360.wsReporte360CovidCompleto WS = new Equifax360.wsReporte360CovidCompleto();
                Equifax360.CabeceraCR wsCabecera = new Equifax360.CabeceraCR
                {
                    Usuario = sUsuario,
                    Clave = sClave,
                };

                WS.CabeceraCRValue = wsCabecera;

                Info = WS.ObtenerNivelDetalleVencidoPorInstitucion(wsCabecera, idReportePadre, tipoDocumento, numeroDocumento, tipoDeuda, codigoInstitucion, out mensajeError, out xmlrequest, out xmlresponse);

                if (mensajeError.Length != 0)
                    return null;

                return Info;
            }

            catch (Exception ex)
            {
                Info = null;
                mensajeError = "Exception - WS EQUIFAX 360 ObtenerNivelDetalleDeLaOperacion: " + ex;
                return Info;
            }
        }
    }
}
