using CapaDatosDocumentos;
using CapaDeDatosCommons;
using CapaModelo;
using CapaSeguridades;
using CapaSeguridadesAPI;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

/// <summary>
/// Descripción breve de RecursosCommonsService
/// </summary>
public class RecursosConfiguracionApp : RecursosBaseService
{
    private readonly Sesion _sesion;

    public RecursosConfiguracionApp(Sesion sesion) : base()
    {
        _sesion = sesion;
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsRespuestasJSON setVersionTiendaAPP(string versionAPP, string versionIos, string versionAndroid, string descripcion, string actualizar, string mensaje)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Registro de Version APP exitoso" };

        var datosConexionBD = DatosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean ds = ps.GuardarVersionAppTienda(versionAPP, versionIos, versionAndroid, descripcion, actualizar, mensaje, out sPVError, out sError);
        log.Info("Registra actualizacion de app en Tienda \n");
        if (!ds)
        {
            respuesta.CodigoError = "1";
            respuesta.TipoError = sError;
            respuesta.DescripcionError = sPVError;
        }
        return respuesta;
    }

    public VersionAPPResp getVersionAPPTienda(string version, string dispositivo, string plataforma)
    {

        VersionAPPResp resp = new VersionAPPResp();
        resp.versionTienda = "0";
        resp.versionSocio = "0";
        resp.actualizar = "N";
        resp.mensaje = "N";
        resp.estado = "D";
        resp.tituloMensaje = "";
        resp.textoMensaje = "";

        VersionAPP versionAPP = this.getVersionAPP();
        int versionSocio = int.Parse(this.getVersionAPPSocio());

        int versionTienda = int.Parse(versionAPP.versionTienda);
        int versionDevice = int.Parse(version);

        if (versionTienda == 0)
        {
            log.Info("No consulta informacion de version no se solicuta acutilizacion \n");
            return resp;
        }

        if (versionTienda == versionDevice)
        {
            resp.tituloMensaje = "Socio con APP Actualizada";
            if (_sesion != null)
            {
                resp.versionSocio = versionSocio.ToString();
                if (versionTienda != versionSocio)
                {
                    var datosConexionBD = DatosConexionBD;
                    var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    Boolean ds = ps.GuardarActualizacionAppSocio(_sesion.CodigoSocio, "1", versionAPP.idVersionTienda, plataforma, dispositivo, out sPVError, out sError);
                    log.Info("Registra actualizacion de app por socio: " + _sesion.CodigoSocio);
                }

            }
            return resp;
        }

        if (versionTienda > versionDevice)
        {
            log.Info("Solcita actualizacion de socio");
            resp.versionTienda = versionAPP.versionTienda.ToString();
            resp.actualizar = versionAPP.actualizar;
            resp.mensaje = versionAPP.mensaje;
            resp.estado = versionAPP.estado;
            resp.tituloMensaje = "Actualización disponible";
            resp.textoMensaje = "Estimado socio, Usted cuenta con una actualización pendiente de CREAMovil, solicitamos realizar la actualización respectiva.";
            return resp;
        }

        return resp;
    }

    private VersionAPP getVersionAPP()
    {

        VersionAPP version = new VersionAPP();
        version.actualizar = "N";
        version.idVersionTienda = "0";
        version.versionTienda = "0";
        version.estado = "A";
        version.mensaje = "N";

        try
        {

            // version cuando no esta con sesion
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaVersionTienda(out sPVError, out sError);

            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        version.actualizar = ds.Tables[0].Rows[0]["ACTUALIZAR"].ToString();
                        version.versionTienda = ds.Tables[0].Rows[0]["VERSION_CONTROL"].ToString();
                        version.idVersionTienda = ds.Tables[0].Rows[0]["CODIGO_VERSION_APP"].ToString();
                        version.estado = ds.Tables[0].Rows[0]["ESTADO"].ToString();
                        version.mensaje = ds.Tables[0].Rows[0]["MENSAJE"].ToString();
                    }
                    else
                    {
                        log.Error("getVersionAPP SIN REGISTROS EN CONSULTA ConsultaVersionTienda \n");
                    }
                }
                else
                {
                    log.Error("getVersionAPP: " + sError + "\n");
                }
            }
            else
            {
                log.Error("getVersionAPP: " + sError + "\n");
            }
        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un error al obtener version parametrizada";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "getVersionAPP"
            });
        }
        return version;
    }


    private string getVersionAPPSocio()
    {
        string resp = "0";
        try
        {
            if (_sesion != null)
            {
                // version cuando no esta con sesion
                var datosConexionBD = DatosConexionBD;
                var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet ds = ps.ConsultaVersionTiendaSocio(_sesion.CodigoSocio, out sPVError, out sError);

                if (sPVError.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            resp = ds.Tables[0].Rows[0]["VERSION_CONTROL"].ToString();
                        }
                        else
                        {
                            log.Error("getVersionAPP SIN REGISTROS EN CONSULTA ConsultaVersionTienda \n");
                        }
                    }
                    else
                    {
                        log.Error("getVersionAPP: " + sError + "\n");
                    }
                }
                else
                {
                    log.Error("getVersionAPP: " + sError + "\n");
                }
            }
        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un error al obtener version parametrizada";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "getVersionAPP"
            });
        }
        return resp;
    }

    // Consentimiento ley proteccion de datos
    public RespConsentimiento getConsentimientoLeyProteccionDatos(string identificacion)
    {

        RespConsentimiento respConsentimiento = new RespConsentimiento();
        respConsentimiento.contato = "";
        respConsentimiento.registro = "";
        respConsentimiento.tituloContrato = "";

        try
        {

            // version cuando no esta con sesion
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaConsentimientoDatosPersonales(identificacion, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        respConsentimiento.contato = ds.Tables[0].Rows[0]["CONTRATO"].ToString();
                        respConsentimiento.registro = ds.Tables[0].Rows[0]["REGISTRO"].ToString();
                        respConsentimiento.tituloContrato = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                    }
                    else
                    {
                        log.Error("getConsentimientoLeyProteccionDatos SIN REGISTROS EN CONSULTA \n");
                    }
                }
                else
                {
                    log.Error("getConsentimientoLeyProteccionDatos: " + sError + "\n");
                }
            }
            else
            {
                log.Error("getConsentimientoLeyProteccionDatos: " + sError + "\n");
            }

        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un error al obtener consentimiento del proteccion de datos";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "getConsentimientoLeyProteccionDatos"
            });
        }
        return respConsentimiento;
    }

    public clsRespuestasJSON setConsentimientoLeyProteccionDatos(string codigoSocio, string canal, string dispositivo, string contrato)
    {

        // Respuesta del proceso
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Registro de Consentimiento exitoso" };

        try { 

            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean ds = ps.GuardarRegistroLeyProteccionDeDatosAPPWEB(codigoSocio, canal, out sPVError, out sError);
            log.Info("Registra consentimiento ley proteccion de datos " + canal + " Socio " + codigoSocio);
            if (!ds)
            {
                respuesta.CodigoError = "1";
                respuesta.TipoError = sError;
                respuesta.DescripcionError = sPVError;
                log.Error("setConsentimientoLeyProteccionDatos ERROR EN REGISTO " + sPVError + " --  " + sError);
            }
            else
            {

                // Obtener la informacion del socio
                RecursosSocios recursosSocios = new RecursosSocios();
                Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);

                if (socio == null)
                {
                    log.Error("No se enentra informacio de socio en LEY PROTECCION DATOS DE SOCIO : " + codigoSocio);
                    return respuesta;
                }

                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                string comprobanteTemplate = dir + "\\ContratoGenerico.html";
                if (Directory.Exists(dir))
                {
                    // Logica para noificar
                    //Transformar el PDF
                    FileStream fileStream = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var stream = new StreamReader(fileStream, Encoding.UTF8);
                    string contratoLeyDatos = stream.ReadToEnd();
                    contratoLeyDatos = contratoLeyDatos.Replace("&CONTRATO&", contrato);

                    fileStream.Close();

                    // Combertir de HTML a PDF
                    HtmlToPdf htmlToPdf = new HtmlToPdf();

                    htmlToPdf.Options.DisplayHeader = true;
                    htmlToPdf.Header.DisplayOnFirstPage = true;
                    htmlToPdf.Header.DisplayOnOddPages = true;
                    htmlToPdf.Header.DisplayOnEvenPages = true;
                    htmlToPdf.Header.Height = 75;

                    htmlToPdf.Options.DisplayFooter = true;
                    htmlToPdf.Footer.DisplayOnFirstPage = true;
                    htmlToPdf.Footer.DisplayOnOddPages = true;
                    htmlToPdf.Footer.DisplayOnEvenPages = true;
                    htmlToPdf.Footer.Height = 50;

                    PdfHtmlSection headerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/headerdocumento2.png");
                    headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Header.Add(headerHtml);

                    PdfHtmlSection footerHtml = new PdfHtmlSection("https://ws.crea.fin.ec/PaginaWeb/Images/comprobantes/footerdocumento1.png");
                    footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
                    htmlToPdf.Footer.Add(footerHtml);

                    SelectPdf.PdfDocument doc = htmlToPdf.ConvertHtmlString(contratoLeyDatos);
                    byte[] fileContents = null;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        doc.Save(memoryStream);
                        fileContents = memoryStream.ToArray();
                        doc.Close();
                    }

                    // Datos para envio de correo electronico

                    string sAsunto, sEmail, sCuerpo;
                
                    var ps1= new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsDatosEmail = ps1.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=14", out sError);
                    if (sError.Length == 0)
                    {
                        if (dsDatosEmail.Tables[0].Rows.Count == 0)
                        {
                            respuesta.DescripcionError = "Ha ocurrido un inconveniente al envair correo.";
                            log.Error("Ha ocurrido un inconveniente obtener plantilla correo LEY PROTECCION DATOS DE SOCIO : " + codigoSocio);
                            return respuesta;
                        }
                    }
                    else
                    {
                        log.Error("Ha ocurrido un inconveniente obtener plantilla correo LEY PROTECCION DATOS DE SOCIO : " + sError + " " + codigoSocio);
                        respuesta.DescripcionError = sError;
                        return respuesta;
                    }

                    // datos canal
                    string sCanal = "CREA VIRTUAL";
                    string sDispositivo = " la máquina <b>" + dispositivo + "/<b>";
                    if (canal == "APP") {
                        sCanal = "CREA MOVIL";
                        sDispositivo = " el móvil <b>" + dispositivo + "/<b>";
                    }

                    // Nombres
                    string nomSocio = socio.Apellidos + " " + socio.Nombres;

                    // fecha hora
                    string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");

                    // Envio de correo

                    sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
                    sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("NOMBRESAPELLIDOS", nomSocio);
                    sCuerpo = sCuerpo.Replace("sCanal", sCanal);
                    sCuerpo = sCuerpo.Replace("sDispositivo", sDispositivo);
                    sCuerpo = sCuerpo.Replace("fechahora", fechahora);

                    string base64String = Convert.ToBase64String(fileContents, 0, fileContents.Length);
                    var notificacionApp = new NotificacionEmailContrato();

                    notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec," + socio.Email,
                                        dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                        dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), sAsunto,
                                        sCuerpo, base64String, out sMensajeError);

                }
                else
                {
                    // No encuentra contrato generico
                    log.Error("No se envia correo de LEY PROTECCION DATOS DE SOCIO" + codigoSocio);
                    return respuesta;
                }
            }
        } catch (Exception e)
        {
            log.Info("Exception Registra consentimiento ley proteccion de datos Socio " + codigoSocio + " Exception  " + e.Message);
            respuesta.DescripcionError = "Exception Consentimiento";
            respuesta.CodigoError = "1";
            return respuesta;
        }

        return respuesta;
    }

    public clsRespuestasJSON usurioAPP()
    {
        // Respuesta del proceso
        clsRespuestasJSON respuesta = new clsRespuestasJSON() {
            CodigoError = "1", 
            TipoError = "INFO", 
            DescripcionError = ""
        };

        try
        {
            if (_sesion != null)
            {
                respuesta.CodigoError = "0";
                respuesta.TipoError = "OK";
                respuesta.DescripcionError = _sesion.UserID + "|Usuario:|Estamos evolucionando. Recuerde que necesita su usuario y contraseña para acceder a nuestros canales. Si los olvida, puede recuperarlos en la opción '¿Olvidó su usuario?' con su número de cuenta o visitar nuestra agencia más cercana.";
                //respuesta.DescripcionError = "" + "|Estimado Socio:|Estamos evolucionando. Recuerde que necesita su usuario y contraseña para acceder a nuestros canales. Si los olvida, puede recuperarlos en la opción '¿Olvidó su usuario?' con su número de cuenta o visitar nuestra agencia más cercana.";
            }

        } catch(Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "usurioAPP"
            });
        }

           
        return respuesta;
    }
}

