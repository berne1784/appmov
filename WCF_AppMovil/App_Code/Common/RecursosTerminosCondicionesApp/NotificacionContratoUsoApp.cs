using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Net.Mime;
using System.Text;

/// <summary>
/// Descripción breve de NotificacionContratoUsoApp
/// </summary>
public class NotificacionContratoUsoApp
{
    //
    // TODO: Agregar aquí la lógica del constructor
    //

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public void EnvioEmail(string sCorreoEnvia, string sRemitente, string sEmailDestino, string sSerCorreoSaliente, string sPuerto,
                                       string sSSL, string sWebMailPass, string sAsunto, string sEstructurasMensaje, string base64pdf,
                                       out string sMensajeError)
    {
        sMensajeError = "";
        try
        {

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.From = new System.Net.Mail.MailAddress(sCorreoEnvia, sRemitente, Encoding.UTF8);

            char[] delimiterCharsD = { ',' };
            string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

            for (int i = 0; i < wordsDes.Length; i++)
            {
                mail.To.Add(wordsDes[i]);
            }

            //Configurando el cliente SMTP
            System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            client.Host = sSerCorreoSaliente;
            client.Port = Convert.ToInt16(sPuerto);
            client.EnableSsl = Convert.ToBoolean(sSSL);
            client.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = true;
            client.Credentials = new System.Net.NetworkCredential(sCorreoEnvia, sWebMailPass);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

            //Enviando correo
            mail.Subject = sAsunto;
            mail.IsBodyHtml = true;

            string IMG = sEstructurasMensaje;

            System.Net.Mail.AlternateView ImageEn = System.Net.Mail.AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Text.Html);
            
            mail.AlternateViews.Add(ImageEn);
           
            if (!string.IsNullOrEmpty(base64pdf))
            {
                byte[] bytes = Convert.FromBase64String(base64pdf);
                mail.Attachments.Add(new System.Net.Mail.Attachment(new MemoryStream(bytes), "DocumentoPdf.pdf", MediaTypeNames.Application.Octet));
            }

            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object s, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };

            client.Send(mail);
        }
        catch (Exception e)
        {
            log.Error("REGISTRO CONTRATO APP WEB: ENVIO DE CORREO Error: Ocurrio un error al intentar enviar correo. " + e.Message);
            sMensajeError = "Ocurrio un error al intentar enviar correo.";
        }
    }

}