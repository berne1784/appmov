using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Net;
using System.Globalization;

namespace CapaDatosTarjetasDeCredito
{
    public class clsWSEquifaxTC
    {
        CultureInfo culture;

        public void consultaEquifax(string sUsuario, string sClave, string tipoDocumento, string numeroDocumento, 
                            string ingresos, string restaGastoFinanciero, out DataSet Info, out int codigoConsulta, 
                            out string mensajeError, out string xmlrequest, out string xmlresponse)
        {
            codigoConsulta = 0;
            mensajeError = "";
            xmlrequest = "";
            xmlresponse = "";
            Info = new DataSet();

            try
            {
                culture = new CultureInfo("es-MX");

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                WSEquifaxTC.wsModeloInterconnectCoopCreaTC WS = new WSEquifaxTC.wsModeloInterconnectCoopCreaTC();
                WSEquifaxTC.CabeceraCR wsCabecera = new WSEquifaxTC.CabeceraCR();

                wsCabecera.Usuario = sUsuario;
                wsCabecera.Clave = sClave;
                WS.CabeceraCRValue = wsCabecera;
                Info = WS.ObtenerReporteInterconnectCoopCreaTC(wsCabecera, tipoDocumento, numeroDocumento, ingresos, restaGastoFinanciero, out codigoConsulta, out mensajeError, out xmlrequest, out xmlresponse);
                if (mensajeError.Length != 0)
                    return;
            }
            catch (Exception ex)
            {
                mensajeError = "Exception : WS " + ex;
            }
        }
    }
}
