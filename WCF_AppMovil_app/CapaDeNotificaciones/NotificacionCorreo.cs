using System;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CapaDeNotificaciones
{
    public class NotificacionCorreo : INotificador
    {
        private ParametrosCorreo _parametros;

        public NotificacionCorreo(ParametrosCorreo parametros)
        {
            _parametros = parametros;
        }
        public void Notificar()
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(_parametros.ServerWebMail, _parametros.Remitente, Encoding.UTF8);

                char[] delimiterCharsD = { ',' };
                string[] wordsDes = _parametros.CorreoDestino.Split(delimiterCharsD);

                for (int i = 0; i < wordsDes.Length; i++)
                {
                    mail.To.Add(wordsDes[i]);
                }

                //Configurando el cliente SMTP
                SmtpClient client = new SmtpClient();
                client.Host = _parametros.Host;
                client.Port = Convert.ToInt16(_parametros.Puerto);
                client.EnableSsl = _parametros.Ssl;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(_parametros.ServerWebMail, _parametros.ServerWebPassword);
                //MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

                //Enviando correo
                mail.Subject = _parametros.Asunto;
                mail.IsBodyHtml = true;

                LinkedResource ImgEncabezado = new LinkedResource(_parametros.RutaEncabezado, MediaTypeNames.Image.Jpeg);
                ImgEncabezado.ContentId = "ImagenEncabezado";

                LinkedResource ImgPiePagina = new LinkedResource(_parametros.RutaPiePagina, MediaTypeNames.Image.Jpeg);
                ImgPiePagina.ContentId = "ImagenPiePagina";

                /*string contenido = "<table style=" + "width:100%" + "> " +
                                 "<tr> " +
                                   "<td style=" + "text-align:center" + "> " +
                                      "<img src='cid:ImagenEncabezado'  width='100%' height='150'/> " +
                                   "</td> " +
                                 "</tr> " +
                              "</table>" +
                              " <br><br><br>" +
                              "<table>" +
                                  "<tr> " +
                                      "<td style=" + "text-align:justify" + "> " +
                                         sMensaje + "<br><br>" +
                                      "</td> " +
                                  "</tr>" +
                                  "<tr>" +
                                      "<td> " +
                                         "Telefono: " + sTelefono + "<br><br>" +
                                      "</td> " +
                                  "</tr>" +
                                  "<tr>" +
                                      "<td> " +
                                         "Fecha de Envio: " + System.DateTime.Now +
                                      "</td> " +
                                  "</tr> " +
                              "</table>" +
                              "<br><br><br>" +
                              "<table style=" + "width:100%" + "> " +
                              "<tr> " +
                                   "<td style=" + "text-align:center" + "> " +
                                      "<img src='cid:ImagenPiePagina' width='100%' height='300' /> " +
                                      "<p>Desarrollado por <a href='http://www.vimasistem.com/'><img src='http://vimasistem.com/imgs/logoVima.png' width='10%'></a></p>" +
                                      "</td> " +
                                 "</tr> " +
                              "</table>";*/


                AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(_parametros.Contenido, Encoding.UTF8, MediaTypeNames.Text.Html);
                AlternateView ImagePiePag = AlternateView.CreateAlternateViewFromString(_parametros.Contenido, Encoding.UTF8, MediaTypeNames.Text.Html);


                ImageEn.LinkedResources.Add(ImgEncabezado);
                ImagePiePag.LinkedResources.Add(ImgPiePagina);

                //mail.AlternateViews.Add(Text);
                mail.AlternateViews.Add(ImageEn);
                mail.AlternateViews.Add(ImagePiePag);


                if (_parametros.RutasArchivosAdjuntos != null)
                {
                    foreach(string ruta in _parametros.RutasArchivosAdjuntos)
                    {
                        mail.Attachments.Add(new Attachment(ruta));
                    }
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
            }
            catch
            {
                throw;
            }
        }
    }
}
