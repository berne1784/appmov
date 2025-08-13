using CapaDatos;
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
using CapaDeDatosFacilito;

namespace CapaDatosDocumentos
{
    public class ComprobanteFacilitoPDF
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static byte[] generatePdf(string codigoContrato, string codigoSecuencial, string tipo)
        {
            DataTable dt = getDatafacilito(codigoContrato, codigoSecuencial);
            var listRubros = new List<RequestPagoFacilitoMail.Comprobante>();
            NumberFormatInfo setPrecision = new NumberFormatInfo();
            setPrecision.NumberDecimalDigits = 2;

            if (dt.Rows.Count == 0)
            {
                throw new Exception("No se encontraron registros");
            }

            foreach (DataRow row in dt.Rows)
            {
                listRubros.Add(
                    new RequestPagoFacilitoMail.Comprobante()
                    {
                        descripcion = tipo,
                        subtotal = Decimal.Parse(row["VALOR_PAGADO"].ToString()).ToString("N", setPrecision),
                        comision = Decimal.Parse(row["VALOR_SUBTOTAL"].ToString()).ToString("N", setPrecision),
                        totalPago = Decimal.Parse(row["VALOR_TOTAL"].ToString()).ToString("N", setPrecision)
                    }); ;
            }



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

                    foreach (var item in listRubros)
                    {
                        body += "<tr>" +
                            "<td class=\"justify\">" + listRubros[0].descripcion + "</td>" +
                            "<td class=\"right\">" + listRubros[0].subtotal + "</td></tr>";
                    }

                    body += $"<tr style=\"height: 10px\"></tr>" +
                            $"<tr><th class=\"right\" > VALOR:</th><td class=\"right\"> {listRubros[0].subtotal}</td></tr>" +
                            $"<tr><th class=\"right\"> COMISIÓN:</th><td class=\"right\"> {listRubros[0].comision}</td></tr>" +
                            $"<tr><th class=\"right\"> TOTAL A PAGAR:</th><td class=\"right\"> {listRubros[0].totalPago}</td></tr></table>";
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


        private static DataTable getDatafacilito(string codigoContrato, string codigoSecuencial)
        {
            string sError;
            clsAhorroSmart smart = null;
            string[] datosConexionBD = new string[3];

            var query = "SELECT f.REFERENCIA, f.VALOR_PAGADO, f.VALOR_SUBTOTAL, f.VALOR_TOTAL " +
                  "FROM SERV_TRAMAS_FACILITO f " +
                  "WHERE f.REFERENCIA = '" + codigoContrato + "' " +
                  " AND f.FECHA_TRANSACCION = '" + codigoSecuencial + "' " +
                  " AND  f.TIPO_TRAMA = 'P' AND rownum <= 1"+
                  " ORDER BY f.ID_TRAMAS DESC";
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataTable dtDatos = smart.CargarDatosSql(query, out sError).Tables[0];
            return dtDatos;
        }
    }
}
