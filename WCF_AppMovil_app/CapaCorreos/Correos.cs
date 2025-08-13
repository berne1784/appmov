using CapaCorreos.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static CapaCorreos.Model.Notificaciones;
using static CapaCorreos.Model.NotificacionesMail;

namespace CapaCorreos
{
    public static class Correos
    {
        private static string endPointTextEmov = "send-emov";
        private static string endPointTextFacilito = "send";
        private static string endPointSendMail = "send-email"; //--Solo para enviar mails y un diseño personalizado
        private static string endPointTextAdjunt = "send-adjunto";

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static async void sendMail(string ToEmail, string Subject, string Title, string Body)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"]; if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new Mail()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = true,
                    Body = JObject.Parse(Body)
                };
                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray)); httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(mail);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointTextEmov, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }

        private static async void sendOnlyMail(string ToEmail, string Subject, string Title, string Body, string nombre)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"]; if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new MAILOnly()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = false,
                    Body = Body,
                    PartnerName = nombre
                };

                var email = new NotificacionesMail()
                {
                    mail = mail
                };

                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(email);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointTextFacilito, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }

        //---Envia solo mails con diseño personalizado
        private static async void sendMailUniversal(string ToEmail, string Subject, string Title, string Body, string nombre)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"]; if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new NotificacionesMailUniversal()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = false,
                    Body = Body,
                    PartnerName = nombre
                };

                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(mail);
                    log.Info("REQUEST SEND MAIL UNIVERSAL...: |ASUNTO: " + mail.Subject + " |JSON_REQUEST: " + json + "\n\n");
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointSendMail, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }

        private static async void sendMailServicios(string ToEmail, string Subject, string Title, string Body, string CodigoSocio,
            string CellPhone, string TextMessage, string nombre)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"]; if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new MAIL()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = false,
                    Body = Body,
                    PartnerName = nombre
                };
                var sms = new Sms()
                {
                    CodigoSocio = CodigoSocio,
                    CellPhone = CellPhone,
                    TextMessage = TextMessage
                };
                var email = new Notificaciones()
                {
                    mail = mail,
                    sms = sms
                };
                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(email);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointTextFacilito, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }

        private static async void sendMailPagoExtreme(string ToEmail, string Subject, string Title, string Body, string CodigoSocio,
           string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"]; if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new MAIL()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = vouncher,
                    Body = Body,
                    PartnerName = nombre
                };
                var sms = new Sms()
                {
                    CodigoSocio = CodigoSocio,
                    CellPhone = CellPhone,
                    TextMessage = TextMessage
                };
                var email = new Notificaciones()
                {
                    mail = mail,
                    sms = sms
                };
                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(email);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointTextFacilito, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }

        private static async void sendMailTC(string ToEmail, string Subject, string Title, string Body, string CodigoSocio,
           string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"];

                if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new MAIL()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = vouncher,
                    Body = Body,
                    PartnerName = nombre
                };
                var sms = new Sms()
                {
                    CodigoSocio = CodigoSocio,
                    CellPhone = CellPhone,
                    TextMessage = TextMessage
                };
                var email = new Notificaciones()
                {
                    mail = mail,
                    sms = sms
                };
                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(email);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointTextFacilito, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }

        public static string getTemplateGenericoMailCrea()
        {
            string template = null;
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\CreaGenericoTemplateMail.html";

                if (Directory.Exists(dir))
                {
                    //--Se lee la plantilla [CreaGenericoTemplateMail.html] para reemplazar los campos
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var sr = new StreamReader(fs, Encoding.UTF8);
                    template = sr.ReadToEnd();

                    fs.Close();

                    return template;
                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de mail no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }
        }

        public static void sendEmailBackground(string ToEmail, string Subject, string Title, string Body)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMail(ToEmail, Subject, Title, Body));
            thread.Start();
        }

        public static void sendEmailBackgroundOnlyMail(string ToEmail, string Subject, string Title, string Body, string nombre)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendOnlyMail(ToEmail, Subject, Title, Body, nombre));
            thread.Start();
        }

        public static void sendBackgroundMailUniversal(string ToEmail, string Subject, string Title, string Body, string nombre)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMailUniversal(ToEmail, Subject, Title, Body, nombre));
            thread.Start();
        }

        public static void sendEmailBackgroundServicios(string ToEmail, string Subject, string Title, string Body,
            string CodigoSocio, string CellPhone, string TextMessage, string nombre)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMailServicios(ToEmail, Subject, Title, Body, CodigoSocio, CellPhone, TextMessage, nombre));
            thread.Start();
        }

        public static void sendEmailBackgroundExtreme(string ToEmail, string Subject, string Title, string Body,
           string CodigoSocio, string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMailPagoExtreme(ToEmail, Subject, Title, Body, CodigoSocio, CellPhone, TextMessage, nombre, vouncher));
            thread.Start();
        }

        public static void sendEmailBackgroundTC(string ToEmail, string Subject, string Title, string Body,
            string CodigoSocio, string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMailTC(ToEmail, Subject, Title, Body, CodigoSocio, CellPhone, TextMessage, nombre, vouncher));
            thread.Start();
        }
    }
}

