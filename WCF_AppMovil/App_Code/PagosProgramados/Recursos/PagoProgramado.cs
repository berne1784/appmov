using CapaConsultas;
using CapaCorreos;
using CapaDatos;
using CapaDatosPagosProgramados;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;

/// <summary>
/// Descripción breve de PagoProgramado
/// </summary>
public class PagoProgramado
{
    string[] datosConexionBD = new string[3];
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    public PagoProgramado()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public void Conexion()
    {
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }



    public void sendMailCancelacionProgramado(string codigoContrato, string codigoSocio)
    {
        string sError, sPVError, empresa, servicio, codigoReferencia, formaDePago, formaPago, mailNotificador = "";
        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet ds = consulta.verInformacionSocio(codigoSocio, out sPVError, out sError);
            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                ListarCategoriasPagoServicios(codigoContrato, out empresa, out servicio, out codigoReferencia, out formaDePago, out sError, out sPVError);

                if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
                {

                    if (formaDePago == "DEBITO A LA CUENTA")
                        formaPago = "CUENTA DE AHORROS";
                    else
                        formaPago = "TARJETA DE CRÉDITO EJ: MASTERCARD";

                    string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");

                    var nombre = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                    var email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                    var celular = ds.Tables[0].Rows[0]["CELULAR"].ToString();
                    var subject = "PAGO PROGRAMADO CANCELADO";
                    //var subject = ssubject;

                    var text = "<p align = \"justify\" >Cooperativa CREA informa que el " + fechaActual + " se realizó su solicitud de CANCELACIÓN de contrato de PAGO PROGRAMADO con la empresa "+ empresa + " " +
                        "por el servicio de " + servicio + " al código " + codigoReferencia + " con su " + formaPago + "." + "<br>" + "<br>"+ 
                        "Si Ud. no realizó esta transacción comuníquese inmediatamente con nuestro Contact Center 0750005500.</p>";

                    //Correos.sendEmailBackgroundServicios(email, subject, subject, text, codigoSocio, celular, text, nombre);

                    Conexion();
                    clsConsultas consulta2 = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                    DataSet dtmailNotificador = consulta2.CargarDatosSql("SELECT EMAIL_NOTIFICACION FROM MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO pcs WHERE CODIGO_CONTRATO =" + codigoContrato, out sError);
                    if (sError.Length != 0)
                    {
                        log.Error("Ocurrio un error al momento de obtener mail de notificacion extra para el contrato cancelado");
                    }
                    else
                        mailNotificador = dtmailNotificador.Tables[0].Rows[0]["EMAIL_NOTIFICACION"].ToString();

                    if(mailNotificador.Length>0)
                        Correos.sendEmailBackgroundOnlyMail(mailNotificador, subject, subject, text, nombre);


                    Correos.sendEmailBackgroundOnlyMail(email, subject, subject, text, nombre);


                }
            }
        }
        catch (Exception ex)
        {
            log.Error("Ocurrio un error al momento de enviar notificacion para el contrato cancelado" + ex.Message);
        }
    }

    public void sendMailPagoProgramado(string codigoContrato, string servicio, string empresa, string formaDePago, string codigoSocio, string mailOtro)
    {
        string sError, sPVError, codigoReferencia, formaPago;
        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet ds = consulta.verInformacionSocio(codigoSocio, out sPVError, out sError);
            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)           {

                if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
                {
                    if (formaDePago == "1")
                        formaPago = "CUENTA DE AHORROS";
                    else
                        formaPago = "TARJETA DE CRÉDITO EJ: MASTERCARD";

                    string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");

                    var nombre = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                    var email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                    var celular = ds.Tables[0].Rows[0]["CELULAR"].ToString();
                    var subject = "PAGO PROGRAMADO";
                    //var subject = ssubject;
                    

                    var text = "<p align = \"justify\" >Cooperativa CREA informa que el " + fechaActual + " se ha realizado un convenido de PAGO PROGRAMADO con la empresa " + empresa + " " +
                        "por el servicio de " + servicio + " al código " + codigoContrato + " con su " + formaPago + "." + "<br>" + "<br>" 
                        + "Si Ud. no realizó esta transacción comuníquese inmediatamente con nuestro Contact Center 0750005500.</p>";

                    // Correos.sendEmailBackgroundServicios(email, subject, subject, text, codigoSocio, celular, text, nombre);
                    Correos.sendEmailBackgroundOnlyMail(email, subject, subject, text, nombre);

                    if(mailOtro.Length>0)
                        Correos.sendEmailBackgroundOnlyMail(mailOtro, subject, subject, text, nombre);
                }
            }
        }
        catch (Exception ex)
        {
            log.Error("Ocurrio un error al momento de enviar notificacion para el contrato cancelado" + ex.Message);
        }
    }


    public void ListarCategoriasPagoServicios(string codigoContrato, out string empresa, out string servicio, out string codigoReferencia, out string formaPago, out string sError, out string sPVError)
        {

        empresa = ""; servicio = ""; codigoReferencia = ""; sError = ""; sPVError = ""; formaPago = "";
            try
            {
                ListaContratos contratos = new ListaContratos();
                Conexion();
                
                DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObteneInfoContratos(codigoContrato, out sPVError, out sError));
                if (sPVError.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {                            
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {                              

                                contratos.codigo_contrato = ds.Tables[0].Rows[i]["CODIGO_CONTRATO"].ToString();
                                contratos.empresa = ds.Tables[0].Rows[i]["EMPRESA"].ToString();
                                contratos.servicio = ds.Tables[0].Rows[i]["SERVICIO"].ToString();
                                contratos.referencia_pago = ds.Tables[0].Rows[i]["REFERENCIA_PAGO"].ToString();
                                contratos.nombre_contribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                                contratos.fecha_inicio = ds.Tables[0].Rows[i]["FINICIO"].ToString();
                                contratos.fecha_final = ds.Tables[0].Rows[i]["FFINAL"].ToString();
                                contratos.forma_pago = ds.Tables[0].Rows[i]["FORMA_PAGO"].ToString();
                                contratos.cuenta_tarjeta = ds.Tables[0].Rows[i]["CUENTA_TARJETA_REGISTRO"].ToString();
                            }

                        empresa = contratos.empresa;
                        servicio = contratos.servicio;
                        formaPago = contratos.forma_pago;
                        codigoReferencia = contratos.referencia_pago;

                        }
                        else
                        {
                            
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = "0",
                            Forma = "WS_GENERAL",
                            Mensaje = "ERROR CONSULTA: OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sError
                        });

                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR BD: OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                }
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = "0",
                    Forma = "EXCEPTION : OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS",
                    Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO DE CATEGORIAS",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex
                });

            }
        }    
}