using iText.IO.Image;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Kernel.Pdf.Xobject;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace CapaFirmaElectronica
{
    internal class ImageExtractor : IEventListener
    {
        public List<PdfImageXObject> Images { get; } = new List<PdfImageXObject>();

        void IEventListener.EventOccurred(IEventData data, EventType type)
        {
            if (type == EventType.RENDER_IMAGE)
            {
                var renderInfo = (ImageRenderInfo)data;
                var image = renderInfo.GetImage();
                if (image != null)
                {
                    Images.Add(image);
                }
            }
        }

        ICollection<EventType> IEventListener.GetSupportedEvents()
        {
            return new HashSet<EventType> { EventType.RENDER_IMAGE };
        }
    }
}
