using CapaDatos;
using CapaDeDatosFacilito;
using CapaProductosSmart;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CapaWebService.clsComprobanteJSON;
using static CapaWebService.clsComprobanteJSON.RequestPagoCentroSurEmail;
using Newtonsoft.Json;

namespace CapaDatosDocumentos
{
    public class ComprobanteAguaBaniosPDF
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public string RespuestaServicios = "";
        CultureInfo culture = new CultureInfo("es-MX");
        public static byte[] generatePdfBanios(string cuenta, string fecha)
        {
            DataTable dt = getDataBanios(cuenta, fecha);
            var listRubros = new List<RequestPagoCentroSurEmail.ComprobanteBañios>();
            NumberFormatInfo setPrecision = new NumberFormatInfo();
            setPrecision.NumberDecimalDigits = 2;

            if (dt.Rows.Count == 0)
            {
                throw new Exception("No se encontraron registros");
            }

            foreach (DataRow row in dt.Rows)
            {
                listRubros.Add(
                    new RequestPagoCentroSurEmail.ComprobanteBañios()
                    {
                        request = row["REQUEST"].ToString(),
                        valor = Decimal.Parse(row["VALOR"].ToString()).ToString("N", setPrecision),
                        movi_total_transa = Decimal.Parse(row["MOVI_TOTAL_TRANSA"].ToString()).ToString("N", setPrecision),
                        movi_observac = row["MOVI_OBSERVAC"].ToString()
                    }); ;
            }
            Decimal comision = (Decimal.Parse(listRubros[0].valor) - Decimal.Parse(listRubros[0].movi_total_transa))/100;
            String comisionFinal = comision.ToString("0.00").ToString(new CultureInfo("es-MX"));
            String comisionRemplace = comisionFinal.Replace(',', '.');

            BañiosRespuesta respuestabanios = JsonConvert.DeserializeObject<BañiosRespuesta>(listRubros[0].request);
                int totales = respuestabanios.data.Count;
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobantePagoEmov.html";

                if (Directory.Exists(dir))
                {
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    var sr = new StreamReader(fs, Encoding.UTF8);
                    string templateEmov = sr.ReadToEnd();

                    string body = "<table> " +
                        "<tr><td></td></tr>" +
                        "<tr><th class=\"justify\">Descripción</th><th class=\"right\">Total</th></tr>";

                    foreach (var items in respuestabanios.data)
                    {
                        body += "<tr>" +
                            "<td class=\"justify\">" + listRubros[0].movi_observac + "</td>" +
                            "<td class=\"right\">" + items.valor + "</td></tr>";
                    }

                    body += $"<tr style=\"height: 10px\"></tr>" +
                            $"<tr><th class=\"right\" > VALOR:</th><td class=\"right\"> {listRubros[0].movi_total_transa}</td></tr>" +
                            $"<tr><th class=\"right\"> COMISIÓN:</th><td class=\"right\"> {comisionRemplace}</td></tr>" +
                            $"<tr><th class=\"right\"> TOTAL A PAGAR:</th><td class=\"right\"> {listRubros[0].valor}</td></tr></table>";
                    fs.Close();

                    templateEmov = templateEmov.Replace("[body]", body);

                    // instantiate a html to pdf converter object
                    HtmlToPdf converter = new HtmlToPdf();
                    // create a new pdf document converting an url
                    SelectPdf.PdfDocument doc = converter.ConvertHtmlString(templateEmov);

                    byte[] fileContents = null;
                    using (MemoryStream stream = new MemoryStream())
                    {
                        doc.Save(stream);
                        fileContents = stream.ToArray();
                        doc.Close();
                    }

                    return fileContents;
                }
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de comprobante no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }
        }


        private static DataTable getDataBanios(string cuenta, string fecha)
        {
            string sError;
            clsAhorroSmart smart = null;
            string[] datosConexionBD = new string[3];

            var query = "SELECT r.REQUEST, r.VALOR, c.MOVI_TOTAL_TRANSA, c.movi_observac FROM COOPCREA.CAPTA_TRANSACCIONES_TN c, " +
                  "coopcrea.T_RESPUESTA_SERVICIO r WHERE c.CUEN_NUMERO_CUENTA = r.CUENTA AND r.CUENTA = '" + cuenta + "' " +
                  "AND to_char(c.MOVI_FECHA_TRANSA , 'dd/mm/yyyy') = '" + fecha + "' " +
                  "AND to_char(r.FDESDE , 'dd/mm/yyyy') = '" + fecha + "' " +
                   "AND CODIGO_MAQUINA = 'Agua Baños' ";
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataTable dtDatos = smart.CargarDatosSql(query, out sError).Tables[0];
            return dtDatos;
        }
    }
}
