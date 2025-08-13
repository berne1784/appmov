using CapaDeDatosCommons;
using CapaModelo;
using CapaSeguridades;
using CapaSeguridadesAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using CapaDeDatosReimpresionComprobantes;
using CapaDeDatosFacilito;
using Org.BouncyCastle.Ocsp;

/// <summary>
/// Registro 
/// </summary>
public class RecursosContratoUsoApp : RecursosBaseService
{
    private readonly Sesion _sesion;
    public RecursosContratoUsoApp(Sesion sesion) : base()
    {
        _sesion = sesion;
    }
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    public clsRespuestasJSON getConsultaTerminosCondiciones()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON();
        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaTerminosCondiciones(_sesion.CodigoSocio, out sPVError, out sError);

            if (sError.Length == 0 && sPVError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Cuenta con " + ds.Tables.Count + " registro de terminos y condiciones activo" };
                }
                else
                {
                    respuesta = new clsRespuestasJSON() { CodigoError = "1", TipoError = "OK", DescripcionError = "No existen registro de terminos y condiciones" };
                }
            }
            else
            {
                log.Error("CONTRATO APP WEB : sPVError: " + sError + "sPVError: " + sPVError);
                respuesta.CodigoError = "2";
                respuesta.TipoError = "sPVError: " + sError + "sPVError: " + sPVError;
                respuesta.DescripcionError = "Error en la consulta de base de datos";
                return respuesta;
            }
        }
        catch (Exception e)
        {
            log.Error("CONTRATO APP WEB : Error: " + e.Message);
            respuesta.CodigoError = "3";
            respuesta.TipoError = sError;
            respuesta.DescripcionError = e.ToString();
            return respuesta;
        }
        return respuesta;
    }

    public clsRespuestasJSON setTerminosCondiciones(string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones)
    {
        
        string cedulaSocio = clsEncriptacion.DecryptStringAES(cedulaSocioEnc);
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { 
            CodigoError = "0", 
            TipoError = "OK", 
            DescripcionError = "Registro de terminos y condiciones correcta" 
        };
        
        var connectionDB = DatosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        Boolean ds = ps.GuardarRegistroTerminosCondiciones(cedulaSocio, uuidDispositivo, plataformaDispositivo, sLatitud, sLongitud, ipDispositivo, estado, codigoContrato, observaciones, out sPVError, out sError);

                
        if (!ds)
        {
            respuesta.CodigoError = "1";
            respuesta.TipoError = sError;
            respuesta.DescripcionError = sPVError;
            return respuesta;
        }
        else
        {
            // Obtener la informacion del socio
            RecursosSocios recursosSocios = new RecursosSocios();
            var socio = new Socio();
            socio = recursosSocios.ObtenerDatosSocioContratoAPPWeb(cedulaSocio);

            if (socio == null )
            {
                respuesta.CodigoError = "6";
                respuesta.TipoError = "";
                respuesta.DescripcionError = "";
                // rollback
                var connectionDB1 = DatosConexionBD;
                var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
                Boolean ds1 = ps1.ReversioRegistroTerminosCondiciones(cedulaSocio, "Reverso sin parametros email", out sPVError, out sError);
                
                return respuesta;
            }
            
            // Obtener la informacion para el correo
            DataSet dsDatosEmail = ps.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=11", out sError);
            
            if (sError.Length == 0)
            {
                if (dsDatosEmail.Tables[0].Rows.Count == 0)
                {
                    sMensajeError = "Ha ocurrido un inconveniente al obtener parametros de envio de correo.";
                    respuesta.CodigoError = "2";
                    respuesta.TipoError = sError;
                    respuesta.DescripcionError = sPVError;
                    // rollback
                    var connectionDB1 = DatosConexionBD;
                    var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
                    Boolean ds1 = ps1.ReversioRegistroTerminosCondiciones(cedulaSocio, "Reverso sin parametros email", out sPVError, out sError);
                    log.Error("REGISTRO CONTRATO APP WEB: Reverso 2: " + cedulaSocio + " sError " + sError + " sPVError " + sPVError);
                    return respuesta;
                }
            }
            else
            {
                sMensajeError = sError;
                respuesta.CodigoError = "3";
                respuesta.TipoError = sError;
                respuesta.DescripcionError = sPVError;
                // rollback
                var connectionDB1 = DatosConexionBD;
                var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
                Boolean ds1 = ps1.ReversioRegistroTerminosCondiciones(cedulaSocio, "Reverso sin parametros email", out sPVError, out sError);
                log.Error("REGISTRO CONTRATO APP WEB: Reverso 3: " + cedulaSocio + " sError " + sError + " sPVError " + sPVError);
                return respuesta;
            }

            string sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString();
            string sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("{{NOMBRESAPELLIDOS}}", socio.Nombres + " " + socio.Apellidos);

            var connectionDBCont = DatosConexionBD;
            var pscont = new clsProcedimientosConfiguraciones(connectionDBCont[0], connectionDBCont[1], connectionDBCont[2]);
            string contrato = pscont.GetContratoAppWeb(cedulaSocio, out sPVError, out sError);

            if (sPVError.Length == 0)
            { 
                if (sError.Length == 0)
                {
                    // Obtener PDF
                    byte[] pdfBytes = ComprobantePagoServiciosPDF.generatePdfContrato(contrato);
                    string base64String = Convert.ToBase64String(pdfBytes, 0, pdfBytes.Length);

                    // Envio de Email
                    var notificacionContratoUsoApp = new NotificacionContratoUsoApp();

                    if (socio.Email != "" && socio.Email != null && socio.Email != "null")
                    {
                        notificacionContratoUsoApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", socio.Email,
                                                                dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                                                dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Aceptación contrato Terminos y condiciones App Crea",
                                                                sCuerpo, base64String, out sMensajeError);

                    }
                    // Enviar a: productosmart@crea.fin.ec
                       notificacionContratoUsoApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", "productosmart@crea.fin.ec",
                                                                     dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                                                     dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Aceptación contrato Terminos y condiciones App Crea " + cedulaSocio,
                                                                     sCuerpo, base64String, out sMensajeError);

                    if (sMensajeError.Length != 0)
                    {
                        sMensajeError = sError;
                        respuesta.CodigoError = "4";
                        respuesta.TipoError = "Envio email";
                        respuesta.DescripcionError = sMensajeError;
                        // roollback
                        var connectionDB1 = DatosConexionBD;
                        var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
                        Boolean ds1 = ps1.ReversioRegistroTerminosCondiciones(cedulaSocio, "Reverso sin parametros email", out sPVError, out sError);
                        log.Error("REGISTRO CONTRATO APP WEB: Reverso 4: " + cedulaSocio + " sError " + sError + " sPVError " + sPVError);
                        return respuesta;
                    }
                }
                else
                {
                    sMensajeError = sError;
                    respuesta.CodigoError = "5";
                    respuesta.TipoError = "Contrato PDF";
                    respuesta.DescripcionError = sMensajeError;
                    // roollback
                    var connectionDB1 = DatosConexionBD;
                    var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
                    log.Error("REGISTRO CONTRATO APP WEB: Reverso 5: " + cedulaSocio + " sError " + sError + " sPVError " + sPVError);
                    Boolean ds1 = ps1.ReversioRegistroTerminosCondiciones(cedulaSocio, "Reverso generar contrato PDF", out sPVError, out sError);
                    return respuesta;
                }
            } else
            {
                sMensajeError = sPVError;
                respuesta.CodigoError = "6";
                respuesta.TipoError = "Contrato PDF";
                respuesta.DescripcionError = sMensajeError;
                // roollback
                var connectionDB1 = DatosConexionBD;
                var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
                log.Error("REGISTRO CONTRATO APP WEB: Reverso 6: " + cedulaSocio + " sError " + sError + " sPVError " + sPVError);
                Boolean ds1 = ps1.ReversioRegistroTerminosCondiciones(cedulaSocio, "Reverso generar contrato PDF", out sPVError, out sError);
                return respuesta;
            }
        }
        return respuesta;
    }

    public clsRespuestasJSON<TerminosCondiciones> setTerminosCondicionesSinMail(string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones)
    {
        clsRespuestasJSON<TerminosCondiciones> respuesta = new clsRespuestasJSON<TerminosCondiciones>()
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        try
        {
            log.Info("REGISTRO CONTRATO APP WEB: Inicia registro de contratos socio cedEnc: [info] " + cedulaSocioEnc);
          //  string cedulaSocio = clsEncriptacion.DecryptStringAES(cedulaSocioEnc);
            

            string idTerminoCondiciones = "";

            var connectionDB = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            Boolean ds = ps.GuardarRegistroTerminosCondicionesAPPWEB(cedulaSocioEnc, uuidDispositivo, plataformaDispositivo, sLatitud, sLongitud, ipDispositivo,
                                                                    estado, codigoContrato, observaciones, out idTerminoCondiciones, out sPVError, out sError);

            log.Error("REGISTRO CONTRATO APP WEB: Inicia registro de contratos socio: [sError] - " + sError + "[sPVError]" + sPVError);

            if (!ds)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = sError;
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }
            else
            {
                TerminosCondiciones tercond = new TerminosCondiciones();

                tercond.idTerminosCondiciones = idTerminoCondiciones;


                respuesta.sRespuesta.CodigoError = "0";
                respuesta.sRespuesta.TipoError = "Contrato de terminos y condiciones guardado con exito";
                respuesta.sRespuesta.DescripcionError = "";
                respuesta.sPayload = tercond;
                return respuesta;
            }
        }
        catch (Exception e)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e,
                Mensaje = "Exception: Ha ocurrido un error al momento de aceptar terminos y condiciones",
                Forma = "CONTRATO DE ACEPTACION DE USO DE APP"
            });
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de aceptar terminos y condiciones.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<string> GetContratoAppWeb(string sIdentificacion)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        try
        {
            //string cedulaSocio = clsEncriptacion.DecryptStringAES(sIdentificacion);
            var connectionDB = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            string contrato = ps.GetContratoAppWeb(sIdentificacion, out sPVError, out sError);

            if (sError.Length != 0)
            {
                string sMensajeError = "Ha ocurrido un error al momento de obtener el contrato. Por favor acérquese actualizar sus datos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO DE ACEPTACION DE USO DE APP",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO USO DE APP",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sPayload = contrato;
            respuesta.sRespuesta.TipoError = "CONTRATO DE ACEPTACION DE USO DE APP";
            return respuesta;
        }
        catch (Exception e)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e,
                Mensaje = "Exception: Ha ocurrido un error al momento de generar el contrato.",
                Forma = "CONTRATO DE ACEPTACION DE USO DE APP"
            });
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el contrato. Por favor acérquese actualizar sus datos.";
            return respuesta;
        }
    }
}