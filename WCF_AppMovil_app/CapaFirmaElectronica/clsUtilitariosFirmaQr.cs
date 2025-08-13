using log4net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using ZXing;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;

namespace CapaFirmaElectronica
{
    public static class ClsUtilitariosFirmaQr
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static bool IsDocSignedQr(string sUrl, ResponseSignDocumentQr respFirma, string numeroDocumento, string sProducto, out string sError)
        {
            sError = "";
            bool isSigned = false;

            try
            {

                if (respFirma.data.documento_base64.Length == 0 || respFirma.code != 0 || respFirma.status != 200)
                {
                    sError = "Error Firma: Url: " + sUrl + "Msg: " + respFirma.message + " Status:" + respFirma.status + " Code:" + respFirma.code;
                    return false;
                }
                else
                {
                    string pdfSigned = respFirma.data.documento_base64;

                    // Limpieza del string Base64
                    pdfSigned = pdfSigned.Trim();
                    pdfSigned = pdfSigned.Replace("\r", "").Replace("\n", "");

                    log.Info($"DOC IsDocSignedQr: {pdfSigned} \n");

                    int lastPageNumber = 0;

                    #region Obtener el numero total de paginas del PDF
                    try
                    {
                        // Verifica si el string Base64 tiene un encabezado y lo elimina
                        if (pdfSigned.StartsWith("data:application/pdf;base64,"))
                        {
                            pdfSigned = pdfSigned.Substring("data:application/pdf;base64,".Length);
                        }

                        // Convertir base64 a byte array
                        byte[] pdfBytes = Convert.FromBase64String(pdfSigned);

                        if (pdfBytes == null || pdfBytes.Length == 0)
                        {
                            throw new ArgumentException("El PDF está vacío o no es válido.");
                        }

                        // Ruta para guardar el archivo temporal
                        string tempFilePath = @"C:\verificarFirmaQR";

                        if (!Directory.Exists(tempFilePath))
                        {
                            Directory.CreateDirectory(tempFilePath);
                        }

                        tempFilePath = @"C:\verificarFirmaQR\temp.pdf";

                        // Guardar el archivo temporalmente para validación (opcional)
                        File.WriteAllBytes(tempFilePath, pdfBytes);

                        // Abrir el archivo PDF utilizando iText 5
                        using (var reader = new iTextSharp.text.pdf.PdfReader(tempFilePath))
                        {
                            // Obtener el número total de páginas
                            int totalPaginas = reader.NumberOfPages;
                            lastPageNumber = totalPaginas;

                            // Extraer texto de la primera página (opcional)
                            string firstPageText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, 1);
                            log.Info($"Texto de la primera página: {firstPageText}");
                        }
                    }
                    catch (Exception e)
                    {
                        StackTrace st = new StackTrace(e, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();

                        log.Error($"Exception obtener número de páginas: {e.Message} \n");
                        log.Error($"Error linea: {linea} \n");
                        sError = "Error Firma: Url: " + sUrl + " Msg: Error al validar la firma con código QR.";
                        return false;
                    }
                    #endregion

                    try
                    {
                        List<byte[]> listBytesImages = GetImagesFromPDF(pdfSigned, lastPageNumber, numeroDocumento, sProducto);

                        if (listBytesImages.Count > 0)
                        {
                            int cont = 1;
                            foreach (byte[] image in listBytesImages)
                            {
                                string imageBase64 = Convert.ToBase64String(image);
                                //log.Info($"POSICION: {cont} IMAGEN PDF BASE64: {imageBase64} \n");

                                // Crear una imagen desde los bytes
                                using (MemoryStream ms = new MemoryStream(image))
                                {
                                    Image img = Image.FromStream(ms);

                                    // Detectar código QR
                                    BarcodeReader reader = new BarcodeReader();
                                    var result = reader.Decode((Bitmap)img);

                                    if (result != null)
                                    {
                                        log.Info($"Firma: Url: {sUrl} Msg: Documento firmado con QR: {result.Text} \n");
                                        isSigned = true;
                                        break;
                                    }
                                    else
                                    {
                                        sError = "Error Firma: Url: " + sUrl + " Msg: Documento No firmado con QR";
                                    }
                                }
                                cont++;
                            }
                        }
                        return isSigned;
                    }
                    catch (Exception ex)
                    {
                        StackTrace st = new StackTrace(ex, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();

                        log.Error($"Exception: {ex.Message} \n");
                        log.Error($"Error linea: {linea} \n");
                        sError = "Error Firma: Url: " + sUrl + " Msg: Error al validar la firma con código QR.";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sError = "Exception Error Firma: Url: " + sUrl + " Msg: " + ex.Message + ".Linea: " + linea;
                return false;
            }
        }


        public static List<byte[]> GetImagesFromPDF(string pdfBase64, int pageNumber, string numeroDocumento, string nombreProducto)
        {
            List<byte[]> listImages = new List<byte[]>();

            try
            {
                // Convertir el PDF Base64 a un arreglo de bytes
                byte[] pdfBytes = Convert.FromBase64String(pdfBase64);

                // Definir el directorio de salida para las imágenes
                string outputDir = Path.Combine(@"C:\verificarFirmaQR\imagenes\", nombreProducto, numeroDocumento);

                // Crear el directorio si no existe
                if (!Directory.Exists(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                // Abrir el PDF usando iText 5
                using (MemoryStream pdfStream = new MemoryStream(pdfBytes))
                {
                    using (PdfReader pdfReader = new PdfReader(pdfStream))
                    {
                        // Validar que el número de página sea válido
                        if (pageNumber > 0 && pageNumber <= pdfReader.NumberOfPages)
                        {
                            // Procesar el contenido de la página para extraer imágenes
                            PdfReaderContentParser parser = new PdfReaderContentParser(pdfReader);
                            MyImageRenderListener listener = new MyImageRenderListener(outputDir, pageNumber, listImages);
                            parser.ProcessContent(pageNumber, listener);
                        }
                        else
                        {
                            throw new ArgumentOutOfRangeException(nameof(pageNumber), "El número de página está fuera de rango.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"Error al procesar el PDF en GetImagesFromPDFNew: {ex.Message} \n");
                throw;
            }

            return listImages;
        }
    }
}
