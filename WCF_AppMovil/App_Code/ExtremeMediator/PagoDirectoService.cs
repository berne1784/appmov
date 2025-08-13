using CapaDatos;
using CapaDeDatosExtremeMediator;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using CapaDeDatosExtremeMediator.Modelos;
using CapaSeguridades;
using System.Text.RegularExpressions;

/// <summary>
/// Descripción breve de PagoDirectoService
/// </summary>
public class PagoDirectoService: IPagoDirectoService
{
    /*
    string[] datosConexionBD = new string[3];
    public void Conexion()
    {
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }
    */
    clsRespuestasJSON<InstitucionPD> IPagoDirectoService.VerificarInstucion(string cuentaInst, string codCuenta)
    {
        clsRespuestasJSON<InstitucionPD> respt = new clsRespuestasJSON<InstitucionPD>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "No es Pago Directo",
                TipoError = ""
            },
        };
        var recursos = new PagoDirecto();
        string respCode, mensajeResp;

        var inst = new InstitucionPD();

        recursos.ValidarInstitucion(cuentaInst, codCuenta, out respCode, out mensajeResp, out inst);

        if (respCode == "0")
        {
            if (mensajeResp == "Pago Directo")
            {
                respt.sRespuesta.CodigoError = "0";
                respt.sRespuesta.DescripcionError = "";
                respt.sRespuesta.TipoError = "";
                respt.sPayload = inst;
            }
        }
        return respt;
    }

    clsRespuestasJSON<PagoDirectoResp> IPagoDirectoService.RealizarTransferencia(string sterminal, string scodSocio, string svalorTransfer, 
                                                                string snomSocio, string scedSocio, string snomRec, string scedRec, string stelSocio, 
                                                                string sSenderrec, string snumCuentaOrd, string snumCuentaRec, string stipoCuentaRec,
                                                                string stelefonoRec, string sobservaciones, string snumCuentaBanco, string stipoCuentaBanco,
                                                                string stranPlataforma, string stranDispositivo)
    {

        string terminal = clsEncriptacion.DecryptStringAES(sterminal);
        string codSocio = clsEncriptacion.DecryptStringAES(scodSocio);
        string valorTransfer = clsEncriptacion.DecryptStringAES(svalorTransfer);
        string nomSocioRegex = clsEncriptacion.DecryptStringAES(snomSocio);
        string cedSocio = clsEncriptacion.DecryptStringAES(scedSocio);
        string nomRecRegex = clsEncriptacion.DecryptStringAES(snomRec);
        string cedRec = clsEncriptacion.DecryptStringAES(scedRec);
        string telSocio = clsEncriptacion.DecryptStringAES(stelSocio);
        string Senderrec = clsEncriptacion.DecryptStringAES(sSenderrec);
        string numCuentaOrd = clsEncriptacion.DecryptStringAES(snumCuentaOrd);
        string numCuentaRec = clsEncriptacion.DecryptStringAES(snumCuentaRec);
        string tipoCuentaRec = clsEncriptacion.DecryptStringAES(stipoCuentaRec);
        string telefonoRec = clsEncriptacion.DecryptStringAES(stelefonoRec);
        string observaciones = clsEncriptacion.DecryptStringAES(sobservaciones);
        string numCuentaBanco = clsEncriptacion.DecryptStringAES(snumCuentaBanco);
        string tipoCuentaBanco = clsEncriptacion.DecryptStringAES(stipoCuentaBanco);
        string tranPlataforma = clsEncriptacion.DecryptStringAES(stranPlataforma);
        string tranDispositivo = clsEncriptacion.DecryptStringAES(stranDispositivo);
        
        // validar caracteres especiales ERROR BANRED 08/11/2022
        string nomSocio= Regex.Replace(nomSocioRegex, @"[^0-9A-Za-z ]", "", RegexOptions.None);
        string nomRec = Regex.Replace(nomRecRegex, @"[^0-9A-Za-z ]", "", RegexOptions.None);

        clsRespuestasJSON<PagoDirectoResp> respt = new clsRespuestasJSON<PagoDirectoResp>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "Ha ocurrido un problema al intentar realizar transferencia.",
                TipoError = ""
            },
        };

        string respCode, mensajeResp, mensajeError, sRespuestaReverso, sNumTrans, sCodTRansaccion, sNombreReceptora, sError, responseNotif;

        var recursos = new PagoDirecto();
        
        recursos.TransferenciaPagoDirecto(terminal, 
                                          codSocio, nomSocio,
                                          cedSocio, nomRec, cedRec, telSocio, Senderrec,
                                          valorTransfer, numCuentaOrd, numCuentaRec, tipoCuentaRec,
                                          telefonoRec, observaciones, numCuentaBanco, tipoCuentaBanco,
                                          tranPlataforma, tranDispositivo,
                                          out respCode, out mensajeResp, out mensajeError,
                                          out sRespuestaReverso, out sNumTrans, out sCodTRansaccion, out responseNotif);

        if (respCode == "0")
        {
            var subject = "Transferencia Pago Directo BanRed";
            if (mensajeError != "PagoDirecto")
            {
                subject = "Transferencia SPI";
            }

            recursos.sEntidadReceptoraPD(Senderrec, out sNombreReceptora, out sError);
            if (sError.Equals("1"))
                sNombreReceptora = ".";
            else
                sNombreReceptora = " a " + sNombreReceptora + ".";

            recursos.sendMailPagoDirecto(codSocio, valorTransfer, subject, tranDispositivo, sNombreReceptora);
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.DescripcionError = mensajeResp;
            respt.sRespuesta.TipoError = mensajeError;
            var pd = new PagoDirectoResp();
            pd.codTRansaccion = sCodTRansaccion;
            pd.numTrans = sNumTrans;
            pd.responseNotif = responseNotif;
            respt.sPayload = pd;
        } else
        {
            respt.sRespuesta.CodigoError = respCode;
            respt.sRespuesta.DescripcionError = mensajeResp;
            respt.sRespuesta.TipoError = mensajeError;

        }
        return respt;
    }

}