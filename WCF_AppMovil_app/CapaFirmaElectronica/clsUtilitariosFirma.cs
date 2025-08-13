using CapaDatos;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.IO;
using System.Web.Script.Serialization;

namespace CapaFirmaElectronica
{
    public static class clsUtilitariosFirma
    {
        public static bool IsDocSigned(string sUrl, string respuestaFirma, out string sError)
        {
            sError = "";

            try
            {
                string resp = "";
                string respOrig = "";
                var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(respuestaFirma);
                respOrig = entity.resp;
                resp = respOrig.ToUpper();
                string sNomFirma = entity.nomFirma;
                string sPass = entity.pass;

                if (resp.Length == 0 || resp == null || resp.IndexOf("ERROR(") >= 0
                    || sNomFirma.Length == 0 || sPass.Length == 0)
                {
                    sError = "Error Firma: Url: " + sUrl + "Msg: " + resp + " sNomFirma:" + sNomFirma + " sPass:" + sPass;
                    return false;
                }
                else
                {
                    //Valida que fectivamente se firmo
                    byte[] srcBytes = Convert.FromBase64String(respOrig);
                    PdfReader reader = new PdfReader(new MemoryStream(srcBytes));
                    if (reader.AcroFields.GetSignatureNames().Count > 0)
                    {
                        return true;
                    }
                    else
                    {
                        sError = "Error Firma: Url: " + sUrl + "Msg: Documento No firmado";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                sError = "Error Firma: Url: " + sUrl + "Msg: " + ex.Message;
                return false;
            }
        }

        public static bool IsDocLoad(string sUrl, string respuestaFirma, out string sError)
        {
            sError = "";

            try
            {
                string resp = "";
                string respOrig = "";
                var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(respuestaFirma);
                respOrig = entity.resp;
                resp = respOrig.ToUpper();
                string sNomFirma = entity.nomFirma;
                string sPass = entity.pass;

                if (resp.Length == 0 || resp == null || resp.IndexOf("ERROR(") >= 0
                    || sNomFirma.Length == 0 || sPass.Length == 0)
                {
                    sError = "Error Firma: Url: " + sUrl + "Msg: " + resp + " sNomFirma:" + sNomFirma + " sPass:" + sPass;
                    return false;
                }
            }
            catch (Exception ex)
            {
                sError = "Error Firma: Url: " + sUrl + "Msg: " + ex.Message;
                return false;
            }
            return true;
        }

        public static DatosSocioFirmaDigital ObtenerDatosFirma(string codigoSocio, string codigoProducto, out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";

            try
            {
                var datosConexionBD = new string[3];
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsProcsFirmaDigital procsFirma = new clsProcsFirmaDigital(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet ds = procsFirma.DatosSociosFirmaDigital(codigoSocio, codigoProducto, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        return null;
                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    return null;
                }

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    sPVError = "No se pudieron encontrar los datos del socio para la firma de los documentos.";
                    return null;
                }

                var datosFirma = new DatosSocioFirmaDigital
                {
                    Url = ds.Tables[0].Rows[0]["URL"].ToString(),
                    NumeroCedula = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(),
                    Email = ds.Tables[0].Rows[0]["email"].ToString(),
                    Nombre = ds.Tables[0].Rows[0]["mcli_nombres"].ToString(),
                    Apellido1 = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString(),
                    Apellido2 = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString(),
                    Direccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                             ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                             ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString(),
                    Telefono = ds.Tables[0].Rows[0]["numero"].ToString(),
                    Ciudad = ds.Tables[0].Rows[0]["ciudad"].ToString(),
                    Pais = ds.Tables[0].Rows[0]["pais"].ToString(),
                    Usuario = ds.Tables[0].Rows[0]["usuario"].ToString(),
                    Provincia = ds.Tables[0].Rows[0]["provincia"].ToString(),
                    CorreoFirma = ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString(),
                    CopiaCorreoFirma = ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString(),
                    IdFirmante = ds.Tables[0].Rows[0]["ID_FIRMANTE"].ToString(),
                    Password = ds.Tables[0].Rows[0]["PASSWORD"].ToString(),
                    Identificador = ds.Tables[0].Rows[0]["IDENTIFICADOR"].ToString()
                };

                return datosFirma;
            }
            catch
            {
                sPVError = @"[FIRMA DIGITAL] Estimado socio(a) sus datos no se pudieron obtener para la firma de documentos. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                return null;
            }
        }

        public static clsVariablesJson ObtenerResultadoServicio(string strResultado)
        {
            var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(strResultado);
            return entity;
        }
    }

    public class DatosSocioFirmaDigital
    {
        public string Url { get; set; }
        public string NumeroCedula { get; set; }
        public string Email { get; set; }
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
        public string Usuario { get; set; }
        public string Provincia { get; set; }
        public string CorreoFirma { get; set; }
        public string CopiaCorreoFirma { get; set; }
        public string IdFirmante { get; set; }
        public string Password { get; set; }
        public string Identificador { get; set; }
    }
}
