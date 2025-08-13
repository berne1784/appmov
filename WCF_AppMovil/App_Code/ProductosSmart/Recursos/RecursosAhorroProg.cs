using CapaDatosDocumentos;
using CapaModelo;
using CapaProductosSmart;
using CapaProductosSmart.Modelos;
using System;
using System.Collections.Generic;

public class RecursosAhorroProg : RecursosBaseService
{    
    public RecursosAhorroProg(): base() { }

    public clsRespuestasJSON<string> ObtenerContrato(ContratoAhorroProgParams parametros)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsAhorroProgSmart ahorroProg = new clsAhorroProgSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string contrato = ahorroProg.GenerarContratoAhorroProg(parametros, out sPVError, out sError);

            if(sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de obtener el contrato.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO AHORRO PROGRAMADO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if(sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO AHORRO PROGRAMADO SMART",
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
            return respuesta;

        }
        catch(Exception ex)
        {           
            sMensajeError = "Exception: Ha ocurrido un error al momento de generar el contrato.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CONTRATO AHORRO PROGRAMADO SMART"
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<Periodicidad>> ListarPeriodicidades(int codigoMoneda = 1)
    {
        clsRespuestasJSON<List<Periodicidad>> respuesta = new clsRespuestasJSON<List<Periodicidad>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsAhorroProgSmart ahorroProg = new clsAhorroProgSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            List<Periodicidad> periodicidades = ahorroProg.ListarPeriodicidades(codigoMoneda, out sError);

            if (sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de obtener las periodicidades.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "PERIODICIDADES AHORRO PROG SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = periodicidades;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de obtener las periodicidades.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "PERIODICIDADES AHORRO PROG SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<string> ObtenerTasaInteres(string codigoPeriodicidad, int numeroCuotas, decimal aportePeriodico, int codigoMoneda = 1)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsAhorroProgSmart ahorroProg = new clsAhorroProgSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string tasaInteres = ahorroProg.ObtenerTasaInteres(codigoMoneda, codigoPeriodicidad, numeroCuotas, aportePeriodico, out sPVError, out sError);

            if (sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de obtener la tasa de interes.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "TASA INTERES AHORRO PROGRAMADO SMART",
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
                    Forma = "TASA INTERES AHORRO PROGRAMADO SMART",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sPayload = tasaInteres;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de obtener la tasa de interes.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TASA INTERES AHORRO PROGRAMADO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsSmartJSON<string> GenerarAhorro(AhorroProgSmart datosAhorro, BenefiAhorroProgSmart beneficiario, string sHost)
    {
        int codigoEmpresa = 1;
        var respuesta = new clsSmartJSON<string>();
        clsRespuestasJSON Srespuesta = new clsRespuestasJSON() { CodigoError = "0" };
        try
        {
            var datosConexionBD = DatosConexionBD;
            decimal secuenciaAhorro = 0;
            clsAhorroProgSmart ahorroProg = new clsAhorroProgSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool grabarAhorro = ahorroProg.GrabarAhorroProg(codigoEmpresa, datosAhorro, beneficiario, out secuenciaAhorro, out sPVError, out sError);
            
            respuesta = new clsSmartJSON<string>()
            {
                sPayload = null,
                sRespuesta = new clsRespuestasJSON
                {
                    CodigoError = "0",
                    DescripcionError = "Ahorro Smart realizado exitosamente.",
                    TipoError = ""
                }
            };

            if (sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de generar ahorro programado.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = datosAhorro.CodigoSocio.ToString(),
                    Forma = "AHORRO PROGRAMADO SMART",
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
                    CodigoSocio = datosAhorro.CodigoSocio.ToString(),
                    Forma = "AHORRO PROGRAMADO SMART",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }
            
            string etiqueta;
            clsDocumentosAhorroProgSmart docs = new clsDocumentosAhorroProgSmart();
            //docs.GenerarNuevoContratoAhorroSmart(datosAhorro.CodigoSocio, secuenciaAhorro, datosAhorro.NumeroCuenta, datosAhorro.CodigoPeriodicidad,
            //datosAhorro.AportePeriodico, datosAhorro.TasaInteres, datosAhorro.NumeroCuotas, datosAhorro.FechaPrimerDebito, out etiqueta, out sPVError);
            var respuestaError = new clsRespuestasJSON();
            string documentoFirmado = "";
            docs.GenerarDocumentoQr(datosAhorro.CodigoSocio, secuenciaAhorro, datosAhorro.NumeroCuenta, datosAhorro.CodigoPeriodicidad,
                datosAhorro.AportePeriodico, datosAhorro.TasaInteres, datosAhorro.NumeroCuotas, datosAhorro.FechaPrimerDebito,
                datosAhorro.CodigoProducto.ToString(), sHost, out documentoFirmado, out respuestaError);

            respuesta.sRespuesta = respuestaError;
            if (respuesta.sRespuesta.CodigoError != "0")
            {

                respuesta.sRespuesta = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = datosAhorro.CodigoSocio.ToString(),
                    IdDispositivo = sHost,
                    Plataforma = "APP",
                    Error = respuesta.sRespuesta.CodigoError,
                    Mensaje = "[Error Fondo Smart] Ha ocurrido un error al generar el documento",
                    Forma = "AHORRO PROGRAMADO SMART"
                });
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = datosAhorro.CodigoSocio.ToString(),
                    Forma = "AHORRO PROGRAMADO SMART",
                    Mensaje = "Ocurrio un error al intentar enviar correo con contrato de ahorro programado smart.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al generar el ahorro smart.";
                respuesta.sRespuesta.TipoError = "";

                return respuesta;
            }
            
            respuesta.sPayload = documentoFirmado + "||";
            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sRespuesta.TipoError = "";

            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de generar ahorro programado.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = datosAhorro.CodigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "AHORRO PROGRAMADO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<PagoAhorroProgSmart>> ObtenerTabAmortiza(DatosTabAmortizaAhrrProgSmart datosAhorro)
    {
        clsRespuestasJSON<List<PagoAhorroProgSmart>> respuesta = new clsRespuestasJSON<List<PagoAhorroProgSmart>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = new List<PagoAhorroProgSmart>() };
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsAhorroProgSmart ahorroProg = new clsAhorroProgSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var tabAmortiza = ahorroProg.GenerarTablaAmortiza(1, datosAhorro, out sPVError, out sError);

            if (sError.Length != 0)
            {
                sMensajeError = "sError: Ha ocurrido un error al momento de generar la tabla de amortizacion.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "TABLA AMORTIZA AHORRO PROGRAMADO SMART",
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
                    Forma = "TABLA AMORTIZA AHORRO PROGRAMADO SMART",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sPayload = tabAmortiza;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de obtener la tabla de amortizacion.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TABLA AMORTIZA AHORRO PROGRAMADO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }
}