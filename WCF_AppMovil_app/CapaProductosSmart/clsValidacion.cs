using System;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace CapaProductosSmart
{
    public class clsValidacion
    {
        public string ValidaFecha(string sNumFecha, string sFechaIni, string sFechaFinal, out string sMensajeError)
        {
            DateTime date;
            sMensajeError = "";

            if (sNumFecha == "1")
            {
                if (sFechaIni.Length != 0)
                {
                    if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "La fecha ingresada no tiene el formato correcto...(dd/MM/yyyy)";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar la Fecha...";
                }
            }
            else
            {
                if (sFechaIni.Length != 0 && sFechaFinal.Length != 0)
                {
                    if (Convert.ToDateTime(sFechaIni) <= Convert.ToDateTime(sFechaFinal))
                    {
                        if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(sFechaFinal, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date))
                        {
                            sMensajeError = "Una de las fecha no tiene el formato correcto...(dd/MM/yyyy)";
                        }
                    }
                    else
                    {
                        sMensajeError = "La fecha inicial no puede ser mayor a la fecha final...";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar las Fechas...";
                }
            }
            return sMensajeError;
        }

        public string sValidaEmail(string email, out string sMensajeError)
        {
            sMensajeError = "";
            try
            {
                String expresion;
                expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
                if (Regex.IsMatch(email, expresion))
                {
                    if (Regex.Replace(email, expresion, String.Empty).Length != 0)
                    {
                        return sMensajeError = "El Correo ingresado es incorrecto...";
                    }
                }
                else
                {
                    return sMensajeError = "El Correo ingresado es incorrecto...";
                }

                return sMensajeError;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                return sMensajeError = "Ha ocurrido un error al momento de Validar el Email." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName;
            }
        }        

        public void EnvioCorreoElectronico(string sCorreoEnvia, string sRemitente, string sEmailDestino, string sSerCorreoSaliente, string sPuerto,
                                           string sSSL, string sWebMailPass, string sAsunto, string sEstructurasMensaje, string sRutasArchivos,
                                           out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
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
                System.Net.Mail.AlternateView ImagePiePag = System.Net.Mail.AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Text.Html);

                mail.AlternateViews.Add(ImageEn);
                mail.AlternateViews.Add(ImagePiePag);

                if (sRutasArchivos.Length != 0)
                {
                    char[] delimiterChars = { ',' };
                    string[] words = sRutasArchivos.Split(delimiterChars);

                    for (int i = 0; i < words.Length; i++)
                    {
                        //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                        mail.Attachments.Add(new System.Net.Mail.Attachment(words[i]));
                    }
                }

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object s, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sEtiqueta = "Exception : ENVIAR CORREO";
                sMensajeError = "Ha ocurrido un error al momento de enviar el correo electrónico" + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea;
            }
        }
    }
}
