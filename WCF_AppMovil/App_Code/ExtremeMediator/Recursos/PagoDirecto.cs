using CapaConsultas;
using CapaCorreos;
using CapaDatos;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
using CapaTransferencias;
using CapaWebService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Descripción breve de PagoDirecto
/// </summary>
public class PagoDirecto
{
   
    string[] datosConexionBD = new string[3];
    const string CODIGOIP = "4";
    public void Conexion()
    {
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public void ValidarInstitucion(string cuenta, string codigo,
                                  out string respCode, out string mensajeResp, 
                                  out InstitucionPD institucion)
    {
        respCode = "ERROR";
        mensajeResp = "";
        institucion = new InstitucionPD();
        try
        {
            Conexion();
            string sError, sexiste, sPVError, stipoInstitucionDes, stipoInstitucion;
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsExiste = clsdb.InstitucionPagoDirecto(cuenta, out sError, out sexiste, out sPVError);
            clsPagoDirectoDB clsdb1 = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsTipoDes = clsdb1.TipoInstitucionDes(codigo, out sError, out stipoInstitucionDes, out sPVError);
            clsPagoDirectoDB clsdb2 = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsTipo = clsdb2.TipoInstitucion(cuenta, out sError, out stipoInstitucion, out sPVError);
            

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (sexiste != "1")
                    {
                        respCode = "ERROR";
                        mensajeResp = "NO ES BAN RED";
                        return;
                    }

                    if (stipoInstitucion == "")
                    {
                        respCode = "ERROR";
                        mensajeResp = "NO ES BAN RED";
                        return;
                    }

                    if (stipoInstitucionDes == "")
                    {
                        respCode = "ERROR";
                        mensajeResp = "NO ES BAN RED";
                        return;
                    }

                    respCode = "0";
                    mensajeResp = "Pago Directo";
                    institucion.codigo = stipoInstitucion;
                    institucion.cuenta = cuenta;
                    institucion.desc = stipoInstitucionDes;
                }
            }
        }
        catch (Exception ex)
        {
            respCode = "ERROR";
            mensajeResp = ex.Message;
            log.Error("ERROR: validar Cuenta"+ ex.Message);
        }
    }


    public void TransferenciaPagoDirecto(
                                    string terminal,
                                    //data
                                    string codSocio, string nomSocio, 
                                    string cedSocio, string nomRec, string cedRec, string telSocio, string senderrec, 
                                    string valorTransfer, string numCuentaOrd, string numCuentaRec, string tipoCuentaRec,
                                    string telefonoRec, string observaciones, string numCuentaBanco, string tipoCuentaBanco,
                                    string tranPlataforma, string tranDispositivo,
                                    //respuesta
                                    out string respCode, out string mensajeResp, out string mensajeError, 
                                    out string sRespuestaReverso, out string sNumTrans, out string sCodTRansaccion, out string responseNotificaion)
    {
        respCode = "ERROR";
        mensajeResp = "Ha ocurrido un problema al intentar realizar transacción por Pago Directo BanRed. Por favor intente nuevamente";
        mensajeError = "ERROR GENERICO";
        sRespuestaReverso = "";
        sNumTrans = "";
        sCodTRansaccion = "";
        responseNotificaion = "";
        
        bool  trfPagoDirecto = false;
        bool trfSPI = false;


        string numComprobante, sMensajeError, sError, sCodigoError;
        
        try
        {

            Conexion();
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            /*clsdb.validaMontoTransOrd(codSocio, numCuentaOrd, valorTransfer, out sError, out sCodigoError, out sMensajeError);
            if (sMensajeError.Length > 0)
            {
                respCode = "ERROR";
                mensajeResp = sMensajeError;
                mensajeError = "CUPO MAXIMO NO PERMITIDO";
                log.Error("Error CUPO MAXIMO NO PERMITIDO Proyecto: Pago Directo BANRED");
                return;
            }*/

            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            // Proceso para realizar pago directo
            
            // validar tipo de cuenta
            if (tipoCuentaRec == "tcr")
            {
                string validacion = "";
                ValidarTipoTarjeta(numCuentaRec, out validacion);
                if (validacion != "ERROR")
                {
                    senderrec = validacion;
                }
            }

            // Obtener numero de comprobante para proceso
            GenerarSecuenciaPD(out numComprobante);
            if (numComprobante == "")
            {
                respCode = "ERROR";
                mensajeResp = "Ha ocurrido un problema al intentar realizar transacción por Pago Directo BanRed. Por favor intente nuevamente";
                mensajeError = "OBTENTER SECUENCIA PAGO DIRECTO";
                log.Error("Error OBTENTER SECUENCIA PAGO DIRECTO CONSULTA Proyecto: Pago Directo BANRED");
                return;
            }

            log.Info("SECUENCIA PAGO DIRECTO Proyecto: Pago Directo BANRED" + numComprobante);

            // Validacon de telefono de socio PENDIENTE DE LOGICA
            string numTelefono = "0000000000";
            if (!telSocio.Equals(""))
                numTelefono = telSocio;

            string sRetCode, sMensajeCore, sMsgErr, sNomRec, sPhoneRec, sOrgnEndToEndId, sErrorSPI, sErrorDescripcion, sMappedRespCode, sIdMgeOrg, idNotification;

            clsPagoDirectoWS clspdws = new clsPagoDirectoWS();

            // validacion de caracteres especiales
            string snomSocio = Regex.Replace(nomSocio, @"[^0-9A-Za-z ]", "", RegexOptions.None);
            string snomRec = Regex.Replace(nomRec, @"[^0-9A-Za-z ]", "", RegexOptions.None);

            // Realiza CONSULTA para Pago Directo
            clspdws.realizarPagoDirecto(terminal, "10210",
                codSocio,
                snomSocio, cedSocio, snomRec, cedRec, numTelefono, "consulta",
                "00005", "CCR", senderrec, numComprobante, valorTransfer,
                numCuentaOrd, numCuentaRec, tipoCuentaRec, "cuenca", "3",
                telefonoRec, "", "", observaciones,
                out sRetCode, out sMensajeCore, out sMappedRespCode, out sMsgErr,
                out sRespuestaReverso, out sNumTrans, out sCodTRansaccion,
                out sNomRec, out sPhoneRec, out sOrgnEndToEndId, out sIdMgeOrg, out idNotification);

            if (sRetCode == "0")
            {
                if (sMensajeCore == "TRANSACCION OK")
                {
                    log.Info("Consulta realizada con exito con secuencial: " + numComprobante);

                    string sErrorSPITrf, sErrorDescripcionTrf, sRetCodeTrf, numComprobanteTrf, sMensajeCoreTrf, sMappedRespCodeTrf, sMsgErrTrf,
                    sRespuestaReversoTrf, sCodigoMovimiento, sCodTRansaccionTrf, sNomRecTrf, sPhoneRecTrf, sOrgnEndToEndIdTrf, sIdMgeOrgTrf, idNotifications;

                    GenerarSecuenciaPD(out numComprobanteTrf);

                    if (numComprobanteTrf == "")
                    {
                        respCode = "ERROR";
                        mensajeResp = "Ha ocurrido un problema al intentar realizar transacción por Pago Directo BanRed. Por favor intente nuevamente";
                        mensajeError = "OBTENTER SECUENCIA PAGO DIRECTO";
                        log.Error("Error OBTENTER SECUENCIA PAGO DIRECTO TRANSFERENCIA Proyecto: Pago Directo BANRED");
                        return;
                    }

                    // validacion de caracteres especiales
                    string pnomSocio = Regex.Replace(nomSocio, @"[^0-9A-Za-z ]", "", RegexOptions.None);
                    string pnomRec = Regex.Replace(sNomRec, @"[^0-9A-Za-z ]", "", RegexOptions.None);


                    // Realiza pago directo cuando la consulta es OK
                    clspdws.realizarPagoDirecto(terminal, "10211",
                        codSocio,
                        pnomSocio, cedSocio, pnomRec, cedRec, numTelefono, "trf", // sNomRec sCedRec devuelve de la consualta
                        "00005", "CCR", senderrec, numComprobanteTrf, valorTransfer,
                        numCuentaOrd, numCuentaRec, tipoCuentaRec, "cuenca", "3",
                        sPhoneRec, "", "", observaciones,
                        out sRetCodeTrf, out sMensajeCoreTrf, out sMappedRespCodeTrf, out sMsgErrTrf,
                        out sRespuestaReversoTrf, out sCodigoMovimiento, out sCodTRansaccionTrf,
                        out sNomRecTrf, out sPhoneRecTrf, out sOrgnEndToEndIdTrf, out sIdMgeOrgTrf, out idNotifications);

                    // Validacion de transaccion para pago directo
                    log.Info("Respuesta pago  sRetCode" + sRetCode + " sMensajeCore" + sMensajeCoreTrf + " sRespuestaReverso" + sRespuestaReverso + " sCodTRansaccion" + sCodTRansaccion + " sMsgErr" + sMsgErr + " secuencia: " + numComprobante);
                    
                    if (sRetCodeTrf == "0")
                    {
                        if (sRespuestaReversoTrf != "1")
                        {
                            // Transferencias SPI realizada con exito
                            if (sMensajeCoreTrf == "TRANSACCION OK")
                            {
                                trfPagoDirecto= true;
                                // envia acreditacion de puntos
                                this.asignarPuntosPD("S-TRANSF_BR", tranPlataforma, tranDispositivo, codSocio, numCuentaOrd, numComprobanteTrf, numCuentaRec);
                                respCode = "0";
                                mensajeResp = "Se realiza la transferencia por PD exitosamente con código transacción: " + sCodigoMovimiento + " secuencial: " + numComprobante;
                                mensajeError = "PagoDirecto";
                                log.Info("Se realiza la transferencia por PD exitosamente con código transacción: " + sCodigoMovimiento + " secuencial: " + numComprobante);
                                sNumTrans = numComprobante;
                                sCodTRansaccion = sCodigoMovimiento;
                                responseNotificaion = idNotifications;
                                return;
                            }
                            // fin else TRANSACCION OK
                            else
                            {
                                log.Error("Ha ocurrido un error al momento de registrar la transferencia. " + sMensajeCoreTrf + " Proyecto: Pago Directo BANRED");
                                ObtenerError(sCodTRansaccionTrf, out sErrorSPI, out sErrorDescripcion);
                                if (sErrorSPI == "0")
                                {
                                    // 0 no envia SPI
                                    if (sRetCodeTrf == "10250")
                                    {
                                        respCode = "BANRED";
                                        mensajeResp = "BanRed informa: " + sErrorDescripcion;
                                        mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "TRANSACCION PAGO DIRECTO BANRED";
                                        log.Error("Revisar la información ingresada. " + sMensajeCoreTrf + sErrorDescripcion + " Proyecto: Pago Directo BANRED");
                                        return;
                                    }
                                    else
                                    {
                                        respCode = "ERROR";
                                        mensajeResp = "Ha ocurrido un problema al intentar realizar transacción Pago Directo BanRed";
                                        mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED";
                                        log.Error("Ocurrió el siguiente error: " + sMensajeCoreTrf + sErrorDescripcion + " Proyecto: Pago Directo BANRED");
                                        return;
                                    }
                                }
                                else
                                {
                                    log.Error("Ha ocurrido un error al momento de registrar la transferencia. " + sMensajeCoreTrf + sErrorDescripcion + " Proyecto: Pago Directo BANRED");
                                    log.Info("Se manda a pagar por SPI considerando que se no se puede hacer la transferencias en Pago Directo");
                                    //SPI
                                    TransferenciaSPI(numCuentaOrd, cedSocio, valorTransfer,
                                     observaciones, numCuentaRec, nomRec,
                                     numCuentaBanco, tipoCuentaBanco, cedRec,
                                     codSocio, tranPlataforma, tranDispositivo,
                                     "tranreferencia", "Transferencia",
                                     out respCode, out mensajeResp, out mensajeError,
                                     out sNumTrans, out sCodTRansaccion);
                                    trfSPI = true;
                                }
                            }
                        }  // fin if reverso automatico
                        else
                        {
                            if (sMensajeCoreTrf == "TRANSACCION OK") log.Info("Se produjo un error en PagoDirecto. Se realiza reverso automatico. Proyecto: Pago Directo BANRED");
                            else log.Error("Ha ocurrido un error al momento de registrar la transferencia. " + sMensajeCoreTrf + " Proyecto: Pago Directo BANRED");

                            ObtenerError(sCodTRansaccionTrf, out sErrorSPI, out sErrorDescripcion);

                            if (sErrorSPI == "0")
                            {
                                // En error SPI 0 NO envia a SPI
                                if (sRetCodeTrf == "10250")
                                {
                                    respCode = "BANRED";
                                    mensajeResp = "BanRed informa: " + sErrorDescripcion;
                                    mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "TRANSACCION PAGO DIRECTO BANRED";
                                    log.Error("Revisar la información ingresada. " + sMensajeCoreTrf + sErrorDescripcion + " Proyecto: Pago Directo BANRED");
                                    return;
                                }
                                else
                                {
                                    respCode = "ERROR";
                                    mensajeResp = "Ha ocurrido un problema al intentar realizar transacción Pago Directo BanRed";
                                    mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED";
                                    log.Error("Ocurrió el siguiente error: " + sMensajeCoreTrf + " Proyecto: Pago Directo BANRED");
                                    return;
                                }
                            }
                            else
                            {
                                log.Error("Ha ocurrido un error al momento de registrar la transferencia. " + sMensajeCoreTrf + sErrorDescripcion + " Proyecto: Pago Directo BANRED");
                                log.Info("Se manda a pagar por SPI considerando que se no se puede hacer la consulta en Pago Directo");
                                //SPI
                                TransferenciaSPI(numCuentaOrd, cedSocio, valorTransfer,
                                     observaciones, numCuentaRec, nomRec,
                                     numCuentaBanco, tipoCuentaBanco, cedRec,
                                     codSocio, tranPlataforma, tranDispositivo,
                                     "tranreferencia", "Transferencia",
                                     out respCode, out mensajeResp, out mensajeError,
                                     out sNumTrans, out sCodTRansaccion);
                                trfSPI = true;
                            }
                        } // fin else reverso automatico
                    } // fin if code OK TRS
                     // IF sRetCodeTrf Transaferencia PD
                    else if (sRetCodeTrf == "10205")
                    {
                        log.Error("Revisar la información ingresada. ERROR TIMEOUT " + sMensajeCoreTrf + " Proyecto: Pago Directo BANRED");

                        string sErrorSPIRev, sErrorDescripcionRev, sRetCodeRev, sMensajeCoreRev, sMappedRespCoderev, sMsgErrRev, sRespuestaReversoRev,
                            sCodigoMovimientoRev, sCodTRansaccionRev, sNomRecRev, sPhoneRecRev, sOrgnEndToEndIdRev, sIdMgeOrgRev;

                        // validacion de caracteres especiales
                        string rnomSocio = Regex.Replace(nomSocio, @"[^0-9A-Za-z ]", "", RegexOptions.None);
                        string rnomRec = Regex.Replace(sNomRec, @"[^0-9A-Za-z ]", "", RegexOptions.None);

                        // debemos quitar el reverso automatico
                        // clspdws.realizarPagoDirecto(terminal, "10213",
                        //         codSocio,
                        //         rnomSocio, cedSocio, rnomRec, cedRec, numTelefono, "rctrf", // sNomRec sCedRec devuelve de la consualta
                        //         "00005", "CCR", senderrec, numComprobanteTrf, valorTransfer,
                        //         numCuentaOrd, numCuentaRec, tipoCuentaRec, "cuenca", "3",
                        //         sPhoneRec, sOrgnEndToEndIdTrf, sIdMgeOrgTrf, observaciones,
                        //         out sRetCodeRev, out sMensajeCoreRev, out sMappedRespCoderev, out sMsgErrRev,
                        //         out sRespuestaReversoRev, out sCodigoMovimientoRev, out sCodTRansaccionRev,
                        //         out sNomRecRev, out sPhoneRecRev, out sOrgnEndToEndIdRev, out sIdMgeOrgRev, out idNotifications);


                        // ObtenerError(sCodTRansaccionRev, out sErrorSPIRev, out sErrorDescripcionRev);

                        // if (sErrorSPIRev == "0")
                        // {
                        //     // En error SPI 0 NO envia a SPI
                        //     if (sRetCodeRev == "10250")
                        //     {
                        //         respCode = "BANRED";
                        //         mensajeResp = "BanRed informa: " + sErrorDescripcionRev;
                        //         mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcionRev + "TRANSACCION PAGO DIRECTO BANRED";
                        //         log.Error("Revisar la información ingresada. REVERSO " + sMensajeCoreRev + sErrorDescripcionRev + " Proyecto: Pago Directo BANRED");
                        //         return;
                        //     }
                        //     else
                        //     {
                        //         respCode = "ERROR";
                        //         mensajeResp = "Ha ocurrido un problema al intentar realizar transacción REVERSO Pago Directo BanRed";
                        //         mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcionRev + "REVERSO PAGO DIRECTO BANRED";
                        //         log.Error("Ocurrió el siguiente error en REVERSO: " + sMensajeCoreRev + " Proyecto: Pago Directo BANRED");
                        //         return;
                        //     }
                        // }
                        // else
                        // {
                        //     log.Error("Ha ocurrido un error al momento de registrar EL REVERSO. " + sMensajeCoreRev + sErrorDescripcionRev + " Proyecto: Pago Directo BANRED");
                        //     log.Info("Se manda a pagar por SPI considerando que se no se puede hacer EL REVERSO en Pago Directo");
                        //     //SPI
                        //     TransferenciaSPI(numCuentaOrd, cedSocio, valorTransfer,
                        //             observaciones, numCuentaRec, nomRec,
                        //             numCuentaBanco, tipoCuentaBanco, cedRec,
                        //             codSocio, tranPlataforma, tranDispositivo,
                        //             "tranreferencia", "Transferencia",
                        //             out respCode, out mensajeResp, out mensajeError,
                        //             out sNumTrans, out sCodTRansaccion);
                        // }
                    }
                    else
                    {
                        // validar error por trama de reverso
                        ObtenerError(sCodTRansaccionTrf, out sErrorSPITrf, out sErrorDescripcionTrf);

                        if (sErrorSPITrf == "0")
                        {
                            // En error SPI 0 NO envia a SPI
                            if (sRetCodeTrf == "10250")
                            {
                                respCode = "BANRED";
                                mensajeResp = "BanRed informa: " + sErrorDescripcionTrf;
                                mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcionTrf + "TRANSACCION PAGO DIRECTO BANRED";
                                log.Error("Revisar la información ingresada. " + sMensajeCoreTrf + sErrorDescripcionTrf + " Proyecto: Pago Directo BANRED");
                                return;
                            }
                            else
                            {
                                respCode = "ERROR";
                                mensajeResp = "Ha ocurrido un problema al intentar realizar transacción Pago Directo BanRed";
                                mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcionTrf + "CONSULTA PAGO DIRECTO BANRED";
                                log.Error("Ocurrió el siguiente error: " + sMensajeCoreTrf + " Proyecto: Pago Directo BANRED");
                                return;
                            }
                        }
                        else
                        {
                            log.Error("Ha ocurrido un error al momento de registrar la transferencia. " + sMensajeCoreTrf + sErrorDescripcionTrf + " Proyecto: Pago Directo BANRED");
                            log.Info("Se manda a pagar por SPI considerando que se no se puede hacer la consulta en Pago Directo");
                            //SPI
                            if (sErrorSPITrf == "1")
                            {

                                TransferenciaSPI(numCuentaOrd, cedSocio, valorTransfer,
                                    observaciones, numCuentaRec, nomRec,
                                    numCuentaBanco, tipoCuentaBanco, cedRec,
                                    codSocio, tranPlataforma, tranDispositivo,
                                    "tranreferencia", "Transferencia",
                                    out respCode, out mensajeResp, out mensajeError,
                                    out sNumTrans, out sCodTRansaccion);
                                trfSPI = true;
                            }
                        }
                    } // fin if code OK TRS
                }  // fin if consulta TR OK
                   // fin else CONSULTA OK
                else
                {
                    // Obtien error en consulta SPI TR OK
                    ObtenerError(sCodTRansaccion, out sErrorSPI, out sErrorDescripcion);
                    if (sErrorSPI == "0")
                    {
                        // 0 en envia por SPI
                        if (sRetCode == "10250")
                        {
                            respCode = "BANRED";
                            mensajeResp = "BanRed informa: " + sErrorDescripcion;
                            mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED";
                            log.Error("Revisar la información ingresada. " + sMappedRespCode + " Proyecto: Pago Directo BANRED");
                            return;
                        }
                        else
                        {
                            respCode = "ERROR";
                            mensajeResp = "Ha ocurrido un problema al intentar realizar transacción Pago Directo BanRed";
                            mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED";
                            log.Error("Ocurrió el siguiente error: " + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED");
                            return;
                        }
                    }
                    else
                    {
                        //SPI
                        TransferenciaSPI(numCuentaOrd, cedSocio, valorTransfer,
                                     observaciones, numCuentaRec, nomRec,
                                     numCuentaBanco, tipoCuentaBanco, cedRec,
                                     codSocio, tranPlataforma, tranDispositivo,
                                     "tranreferencia", "Transferencia",
                                     out respCode, out mensajeResp, out mensajeError,
                                     out sNumTrans, out sCodTRansaccion);
                        trfSPI = true;
                    }
                }
            }
            // fin if consulta SPI
            else
            {
                
                log.Error("Codigo de respuesta Pago Directo BANRED" + sRetCode + " Secuencia:" + numComprobante);
                // Obtiene error al realizar consulta SPI
                ObtenerError(sCodTRansaccion, out sErrorSPI, out sErrorDescripcion);

                log.Error("Codigo de respuesta Pago Directo BANRED Consulta Error SPI" + sErrorSPI + " Secuencia:" + numComprobante + "Descripcion Error: " + sErrorDescripcion);

                if (sErrorSPI == "0")
                {
                    // 0 no envia error SPI
                    if (sRetCode == "10250")
                    {
                        respCode = "BANRED";
                        mensajeResp = "BanRed informa: " + sErrorDescripcion;
                        mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED";
                        log.Error("Revisar la información ingresada. " + sMappedRespCode + " Proyecto: Pago Directo BANRED");
                        return;
                    }
                    else
                    {
                        respCode = "ERROR";
                        mensajeResp = "Ha ocurrido un problema al intentar realizar transacción Pago Directo BanRed";
                        mensajeError = "Ocurrió el siguiente error:" + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED";
                        log.Error("Ocurrió el siguiente error: " + sErrorDescripcion + "CONSULTA PAGO DIRECTO BANRED");
                        return;
                    }
                }
                // ELSE sErrorSPI EnviarSPI
                else
                {
                
                    log.Error("Pago Directo BANRED Error Transferencia SPI");
                    //SPI
                    TransferenciaSPI(numCuentaOrd, cedSocio, valorTransfer,
                                        observaciones, numCuentaRec, nomRec,
                                        numCuentaBanco, tipoCuentaBanco, cedRec,
                                        codSocio, tranPlataforma, tranDispositivo,
                                        "tranreferencia", "Transferencia",
                                        out respCode, out mensajeResp, out mensajeError,
                                        out sNumTrans, out sCodTRansaccion);
                    trfSPI = true;
                }
            }
            if (trfPagoDirecto && trfSPI)
            {
                //implementar el envio de correos
                log.Error("Se acredito doble vez cedSocioORD" + cedSocio + "CedRec " +  cedRec + "numeroComprobante" + numComprobante);
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();

            respCode = "ERROR";
            mensajeResp = "Ha ocurrido un error al intentar realizar transacción Pago Directo BanRed";
            mensajeError =   "Ha ocurrido un error al mandar la transacción por PD..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del método: " + nombreMetodo + "Proyecto: Pago Directo BanRed";
            log.Error("Ha ocurrido un error al mandar la transacción por PD..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del método: " + nombreMetodo + "Proyecto: Pago Directo BanRed");
        }
    }

    private void GenerarSecuenciaPD(out string sSecuencia)
    {
        string sPVError, sError;
        sSecuencia = "";
        try
        {
            Conexion();
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.getSecuencialPagoDirecto(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    log.Error("Ha ocurrido un error al obtener secuencia. " + sPVError + " Proyecto: Pago directo BANRED");
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al obtener secuencia. " + sPVError + " Proyecto: Pago directo BANRED");
            }
        }
        catch (Exception ex)
        {
            log.Error("Ha ocurrido un error al obtener secuencia. " + ex.Message + " Proyecto: Pago directo BANRED");
        }
    }

    private void ValidarTipoTarjeta(string numerotc, out string inst)
    {
        string sPVError, sError;
        inst = "ERROR";
        try
        {
            Conexion();
            string codigotc = numerotc.Substring(0, 6);
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            clsdb.getTipoTarjeta(codigotc, out inst, out sPVError, out sError);
            
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    log.Error("Obtiene el tipo de tarjeta. " + inst + " Proyecto: Pago directo BANRED");
                }
                else
                {
                    inst = "ERROR";
                    log.Error("Ha ocurrido un error al obtener TITPO DE TARJETA. " + sPVError + " Proyecto: Pago directo BANRED");
                }
            }
            else
            {
                inst = "ERROR";
                log.Error("Ha ocurrido un error al obtener TITPO DE TARJETA. " + sPVError + " Proyecto: Pago directo BANRED");
            }
        }
        catch (Exception ex)
        {
            inst = "ERROR";
            log.Error("Ha ocurrido un error al obtener TITPO DE TARJETA. " + ex.Message + " Proyecto: Pago directo BANRED");
        }
    }
    private void ObtenerError(string codigo, out string sCodigoSPI, out string sdescripcionError)
    {
        string sPVError, sError;
        sCodigoSPI = ""; 
        sdescripcionError = "";

        try
        {

            Conexion();
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.erroresBanRed(codigo, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sCodigoSPI = ds.Tables[0].Rows[0]["SPI"].ToString();
                    sdescripcionError = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                }
                else
                {
                    log.Error("Ha ocurrido un error al obtener secuencia. " + sPVError + " Proyecto: Pago directo BANRED");
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al obtener secuencia. " + sError + " Proyecto: Pago directo BANRED");
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de obtener secuencia..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del método: " + nombreMetodo + "Proyecto: Pago directo BANRED");
        }
    }
    private void TransferenciaSPI(string NumCuentaOrigen, string NumeroCedulaOrigen, string ValorTransferencia,
                                                           string Observaciones, string CuentaInsFinanciera, string NombreDestinatario,
                                                           string NumCuentaBanco, string CodigoTipoCuenta, string NumeroCedulaDestino,
                                                           string CodigoSocio, string TranPlataforma, string TranDispositivo,
                                                           string TransReferencia, string TranSubTipo,
                                                           out string respCodeSPI, out string mensajeRespSPI, out string mensajeErrorSPI,
                                                           out string NumTransSPI, out string CodTRansaccionSPI)
    {
        respCodeSPI = "ERROR";
        mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transacción SPI";
        mensajeErrorSPI = "ERROR GENERICO";
        NumTransSPI = "";
        CodTRansaccionSPI = "";
        string NumTrans, FechaVal;
        string sError, sPVError;
        string TranFecha = DateTime.Now.ToString("dd/MM/yyyy");
        try
        {

            Conexion();
            clsTransferencias trans = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = trans.Movimientos(NumCuentaOrigen, "1", "1", "4", "4", out sPVError, out sError);
            
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    clsTransferencias trans1 = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dt = trans1.ValidaCupoSPI(CodigoSocio, "1", NumCuentaOrigen, "1", ValorTransferencia, out sPVError, out sError);
                    
                    if (sError.Trim().Length == 0)
                    {
                        if (sPVError.Trim().Length == 0)
                        {

                            //*************OBTENEMOS EL CODIGO DE AL SUCURSAL DEL SOCIO****
                            string sCodigoSucursal, sCodigoError, sMensajeError, sTipoError;
                            
                            sSucursalSocio(NumeroCedulaOrigen, out sCodigoSucursal, out sCodigoError, out sMensajeError, out sTipoError);
                            if (sMensajeError.Length != 0)
                            {
                                respCodeSPI = sCodigoError;
                                mensajeRespSPI= sMensajeError;
                                mensajeErrorSPI = sTipoError;
                                return;
                            }
                            clsTransferencias trans2 = new clsTransferencias(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                            bool gSPI = trans2.GuardarSPI("1", "1", "1", "1", "1", "4", NumCuentaOrigen, NumeroCedulaOrigen, "4",
                                                                                          NumCuentaOrigen, ValorTransferencia, "0", Observaciones, sCodigoSucursal,
                                                                                          "1", "TERMINAL", "3", out NumTrans, out sPVError, TranFecha,
                                                                                          CuentaInsFinanciera, NombreDestinatario, NumCuentaBanco,
                                                                                          CodigoTipoCuenta, sCodigoSucursal, "1", out FechaVal, NumeroCedulaDestino,
                                                                                          "02", "01", "1", NumCuentaOrigen, CuentaInsFinanciera, TranPlataforma, TranFecha, TranDispositivo, TransReferencia,
                                                                                          TranSubTipo, "", "", "", "", "0", "", "", CodigoSocio, "E", "TransferenciaSPI", out sError);
                            if (sError.Trim().Length == 0 && gSPI)
                            {
                                if (sPVError.Trim().Length == 0)
                                {
                                    respCodeSPI = "0";
                                    mensajeRespSPI = "Se realiza la transferencia por SPI exitosamente con código transacción: " + NumTrans; 
                                    mensajeErrorSPI = "SPI";
                                    log.Info("Se realiza la transferencia por SPI exitosamente con código transacción: " + NumTrans + " secuencial: ");
                                    NumTransSPI = NumTrans;
                                    CodTRansaccionSPI = "";
                                    return;
                                } else
                                {
                                    respCodeSPI = "ERROR";
                                    mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transferencia SPI";
                                    mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed";
                                    log.Error("Ha ocurrido un error al GUARDAR TRANSFERENCIA SPI" + sPVError + "Proyecto: Pago Directo BanRed");
                                    return;
                                }

                            } // fin if GuardarSPI
                            else
                            {
                                respCodeSPI = "ERROR";
                                mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transferencia SPI";
                                mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed";
                                log.Error("Ha ocurrido un error al GUARDAR TRANSFERENCIA SPI" + sPVError + "Proyecto: Pago Directo BanRed");
                                return;
                            } // fin else GuardarSPI
                        } // fin if valida sPVError
                        else
                        {
                            respCodeSPI = "ERROR";
                            mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transferencia SPI";
                            mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed";
                            log.Error("Ha ocurrido un error al VALIDA CUPOS" + sPVError + "Proyecto: Pago Directo BanRed");
                            return;
                        }// fin else valida cupos sPVError
                    } // fin if valida cupos
                    else
                    {
                        respCodeSPI = "ERROR";
                        mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transferencia SPI";
                        mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed";
                        log.Error("Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed");
                        return;
                    } // fin else valida cupos

                } // fin IF sPVError movimientos
                else
                {
                    respCodeSPI = "ERROR";
                    mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transferencia SPI";
                    mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed";
                    log.Error("Ha ocurrido un error al VALIDA MOVIMIENTOS" + sPVError + "Proyecto: Pago Directo BanRed");
                    return;
                } // fin else sPVError movimientos
            } // fin if sError movimientos
            else
            {
                respCodeSPI = "ERROR";
                mensajeRespSPI = "Ha ocurrido un problema al intentar realizar transferencia SPI";
                mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción SPI" + sPVError + "Proyecto: Pago Directo BanRed";
                log.Error("Ha ocurrido un error al VALIDA MOVIMIENTOS" + sPVError + "Proyecto: Pago Directo BanRed");
                return;
            } // fin else sError movimientos
        } catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();

            respCodeSPI = "ERROR";
            mensajeRespSPI = "Ha ocurrido un error al intentar realizar transferencia por Pago Directo BanRed";
            mensajeErrorSPI = "Ha ocurrido un error al mandar la transacción por PD..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del método: " + nombreMetodo + "Proyecto: Pago Directo BanRed";
            log.Error("Ha ocurrido un error al mandar la transacción por PD..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del método: " + nombreMetodo + "Proyecto: Pago Directo BanRed");
        }
    }


    public void sSucursalSocio(string sNumeroCedulaSocio, out string sCodigoSucursal, out string sCodigoError, out string sMensajeError, out string sTipoError)
    {
        string sError;

        sCodigoSucursal = "";
        sCodigoError = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            //DataSet ds = coop.CargarDatosSql("select codigo_sucursal from socios where mcli_numero_id='" + sNumeroCedulaSocio + "'", out sError);
            DataSet ds = coop.CargarDatosSql("select vs.codigo_sucursal from v_datos_socios vs where vs.mcli_numero_id='" + sNumeroCedulaSocio + "'", out sError);
            if (sError.Length == 0)
            {
                sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal"].ToString();
            }
            else
            {
                sCodigoError = "1";
                sMensajeError = sError;
                sTipoError = "ERROR : SUCURSAL SOCIO";
            }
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

            sCodigoError = "3";
            sTipoError = "ERROR WEB SERVICES : SUCURSAL SOCIO";
            sMensajeError = "" + "Ha ocurrido un error al momento de obtener la sucursal del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }


    public void sendMailPagoDirecto(string codigoSocio, string valorTransferencia, string ssubject, string dispositivo, string sNombreReceptora)
    {
        string sError, sPVError;
        try
        {
            Conexion();
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.verInformacionSocio(codigoSocio, out sPVError, out sError);
            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {

                DateTime fechaActual = DateTime.Now;
                string fechaFormateada = fechaActual.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                decimal transferenciaDecimal;
                string transferenciaFormateada = valorTransferencia;
                if (decimal.TryParse(valorTransferencia, out transferenciaDecimal))
                {
                    transferenciaFormateada = transferenciaDecimal.ToString("F2", CultureInfo.InvariantCulture);
                }

                int indice = dispositivo.IndexOf("|");
                string resultado = dispositivo.Substring(0, indice);

                var nombre = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                var email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                var celular = ds.Tables[0].Rows[0]["CELULAR"].ToString();
                var subject = ssubject;


                var text = "<p align = \"justify\">Cooperativa CREA informa que el <b>" + fechaFormateada + "</b> desde el dispositivo <b>" + resultado + "</b>de su cuenta de ahorros ha realizado una transferencia externa" + sNombreReceptora +
                                    "</p><br>" +
                                    "<p align = \"justify\">Si. Ud no realiz&oacute; esta transacci&oacute;n comun&iacute;quese inmediatamente a nuestro Contact Center al <b>07 500 5500</b>.</p>";

                var textsms = "CREA notifica que el "+fechaFormateada+" Ud. ha realizado una transferencia externa exitosa de $" + transferenciaFormateada + ", si no lo realizo contactese al 075005500.";
                Correos.sendEmailBackgroundServicios(email, subject, subject, text, codigoSocio, celular, textsms, nombre);
            }
        }
        catch (Exception ex)
        {
            log.Error(ex.Message);
        }       
    }

    public string extraerIdDispositivoSPI(string input)
    {
        int startIndex = input.IndexOf("V-");

        if (startIndex != -1)
        {
            return input.Substring(startIndex);
        }
        else
        {
            return "Formato de texto inválido";
        }
    }

    public string enmascarCuenta(string cuenta)
    {
        var cuentaresp = "";
        if (cuenta.Length > 3)
        {
            int a = (cuenta.Length - 3);
            var data = cuenta.Substring(a);
            cuentaresp = "XXX"+data;
        } else
        {
            cuentaresp = "XXX" + cuenta;
        }
        return cuentaresp;
    }

    public void asignarPuntosPD(string servcio, string plataforma, string maquina, string codsocio, string numcuenta, string codmovimineto, string referencia)
    {
        string sPVError, sError = "";

        try
        {
            Conexion();
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.MantinimientoAuditoriaPuntosTransfe(servcio, plataforma, maquina, codsocio, numcuenta, "1", codmovimineto, referencia, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    log.Error("Se ha hasignado los puntos correctamnete Proyecto: Pago directo BANRED");
                }
                else
                {
                    log.Error("Ha ocurrido un error al obtener secuencia. " + sPVError + " Proyecto: Pago directo BANRED");
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al obtener secuencia. " + sError + " Proyecto: Pago directo BANRED");
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de generar los puntos por PD" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del método: " + nombreMetodo + "Proyecto: Pago directo BANRED");

        }
    }

    public void sEntidadReceptoraPD(string sidEntidadRec, out string sNombreEntidadRec, out string sCodigoError)
    {
        string sError;

        sNombreEntidadRec = "";
        sCodigoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

           
                DataSet ds = coop.CargarDatosSql("select NOMBRE_FINANCIERA from COOPCREA.CAPTA_SPI_T6_INST_FINANCIERA cstif\r\nLEFT JOIN MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD mpe ON CSTIF.CTA_CORRIENTE = MPE.CUENTA_CORRIENTE\r\nWHERE MPE.ENT = '" + sidEntidadRec + "'", out sError);
                if (sError.Length == 0)
                {
                    sNombreEntidadRec = ds.Tables[0].Rows[0]["NOMBRE_FINANCIERA"].ToString();
                }
                else
                {
                    sCodigoError = "1";
                }
            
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

            sCodigoError = "1";
        }
    }

    public void sEntidadReceptoraSPI(string sidEntidadRec, out string sNombreEntidadRec, out string sCodigoError)
    {
        string sError;

        sNombreEntidadRec = "";
        sCodigoError = "";

        try
        {
            Conexion();
            clsCoopFunciones coop = new clsCoopFunciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            
                DataSet ds = coop.CargarDatosSql("select NOMBRE_FINANCIERA from COOPCREA.CAPTA_SPI_T6_INST_FINANCIERA cstif WHERE CTA_CORRIENTE = '" + sidEntidadRec + "'", out sError);
                if (sError.Length == 0)
                {
                    sNombreEntidadRec = ds.Tables[0].Rows[0]["NOMBRE_FINANCIERA"].ToString();
                }
                else
                {
                    sCodigoError = "1";
                }           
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

            sCodigoError = "1";
        }
    }
}