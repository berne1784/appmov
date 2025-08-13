using CapaDatos;
using CapaDatosDocumentos.Utils;
using CapaDeDatosEMOV;
using CapaProductosSmart;
using iTextSharp.text;
using iTextSharp.text.pdf;
using log4net.Core;
using Microsoft.Build.Framework;
using Oracle.ManagedDataAccess.Client;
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
using TheArtOfDev.HtmlRenderer.PdfSharp;

namespace CapaDatosDocumentos
{
    public class ComprobanteEmovPdf
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static byte[] generatePdf(int secuenciaConsulta, string tipo, string referencia)
        {
            DataTable dt = getData(secuenciaConsulta);
            var listRubros = new List<RequestPagoEmovEmail.Comprobante>();
            NumberFormatInfo setPrecision = new NumberFormatInfo();
            setPrecision.NumberDecimalDigits = 2;

            if (dt.Rows.Count == 0)
            {
                throw new Exception("No se encontraron registros");
            }

            foreach (DataRow row in dt.Rows)
            {
                listRubros.Add(
                    new RequestPagoEmovEmail.Comprobante()
                    {
                        descripcion = row["DESCRIP"].ToString(),
                        valorRubro = Decimal.Parse(row["VALOR"].ToString()).ToString("N", setPrecision),
                        totalRubros = Decimal.Parse(row["TOTAL_RUBROS"].ToString()).ToString("N", setPrecision),
                        comision = Decimal.Parse(row["COMISION"].ToString()).ToString("N", setPrecision),
                        totalPago = Decimal.Parse(row["TOTAL_PAGAR"].ToString()).ToString("N", setPrecision)
                    }); ;
            }

            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ComprobantePagoEmov.html";

                _log.Info(comprobanteTemplate);

                if (Directory.Exists(dir))
                {
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    var sr = new StreamReader(fs, Encoding.UTF8);
                    string templateEmov = sr.ReadToEnd();

                    string body = "<table> <tr><td class=\"left\"> Búsqueda por " + tipo + ": " + referencia + "</td></tr>" +
                        "<tr><td></td></tr>" +
                        "<tr><th class=\"justify\">Descripción</th><th class=\"right\">Total</th></tr>";

                    foreach (var item in listRubros)
                    {
                        body += "<tr>" +
                            "<td class=\"justify\">" + item.descripcion + "</td>" +
                            "<td class=\"right\">" + item.valorRubro + "</td></tr>";
                    }

                    body += $"<tr style=\"height: 10px\"></tr>" +
                            $"<tr><th class=\"right\" > VALOR:</th><td class=\"right\"> {listRubros[0].totalRubros}</td></tr>" +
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

        private static DataTable getData(int secuenciaConsulta)
        {
            string sError;
            clsAhorroSmart smart = null;
            string[] datosConexionBD = new string[3];

            //var query = "SELECT red.TIPO_IDENTIFICACION, red.IDENTIFICACION, sdt.DESCRIP, sdt.VALOR, red.TOTAL_RUBROS, red.COMISION, red.TOTAL_PAGAR " +
            //"FROM EMOV_CONSULTA_SDTDETSERV sdt, EMOV_TRANSA_RECAUDACION red " +
            //"WHERE sdt.SECUENCIA_CONSULTA = " + secuenciaConsulta + " " +
            //"AND sdt.SECUENCIA_CONSULTA = red.SECUENCIA_CONSULTA ";

            var query = "SELECT red.TIPO_IDENTIFICACION, red.IDENTIFICACION, sdt.DESCRIP, sdt.VALOR, red.TOTAL_RUBROS, red.COMISION, red.TOTAL_PAGAR " +
            "FROM EMOV_CONSULTA_SDTDETSERV sdt, EMOV_TRANSA_RECAUDACION red " +
            "WHERE sdt.SECUENCIA_CONSULTA = " + secuenciaConsulta + " " +
            "AND sdt.SECUENCIA_CONSULTA = red.SECUENCIA_CONSULTA " +
            "AND FECHA <> '0000-00-00' ";

            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataTable dtDatos = smart.CargarDatosSql(query, out sError).Tables[0];
            return dtDatos;
        }

    }
}
