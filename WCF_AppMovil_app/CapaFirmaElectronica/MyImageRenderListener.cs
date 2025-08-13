using iTextSharp.text.pdf.parser;
using log4net;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaFirmaElectronica
{
    internal class MyImageRenderListener : IRenderListener
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly string outputDir;
        private readonly int pageNumber;
        private readonly List<byte[]> listImages;
        private int imageIndex = 1;

        public MyImageRenderListener(string outputDir, int pageNumber, List<byte[]> listImages)
        {
            this.outputDir = outputDir;
            this.pageNumber = pageNumber;
            this.listImages = listImages;
        }

        public void BeginTextBlock()
        {

        }

        public void EndTextBlock()
        {

        }

        public void RenderImage(ImageRenderInfo renderInfo)
        {
            try
            {
                PdfImageObject image = renderInfo.GetImage();
                if (image != null)
                {
                    // Obtener los bytes de la imagen
                    byte[] imageBytes = image.GetImageAsBytes();
                    listImages.Add(imageBytes);

                    // Guardar la imagen en el directorio de salida
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        using (var img = Image.FromStream(ms))
                        {
                            string outputPath = Path.Combine(outputDir, $"page_{pageNumber}_image_{imageIndex}.png");
                            img.Save(outputPath, ImageFormat.Png);
                            imageIndex++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"Error al extraer la imagen: {ex.Message} \n");
            }
        }

        public void RenderText(TextRenderInfo renderInfo)
        {
        }
    }
}
