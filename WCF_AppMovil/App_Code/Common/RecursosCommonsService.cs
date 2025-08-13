using CapaConsultas;
using CapaCorreos;
using CapaDatosDocumentos;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosCommons;
using CapaModelo;
using CapaSeguridadesAPI;
using CapaWebServicesREGCIVIL;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceModel.Channels;
using System.Web;

/// <summary>
/// Descripción breve de RecursosCommonsService
/// </summary>
public class RecursosCommonsService : RecursosBaseService
{
    public RecursosCommonsService() : base() { }



    public clsRespuestasJSON<ActualizacionTipoDebitoTC> _getActualizacionModoDebitoTCSocio(string codigoSocio, string codigoEmpresa)
    {
        clsRespuestasJSON<ActualizacionTipoDebitoTC> respuesta = new clsRespuestasJSON<ActualizacionTipoDebitoTC>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" }, sPayload = null };
        DataSet ds;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ds = ps.ConsultaModoDebitoTC(codigoSocio, codigoEmpresa, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if ((sPVError.Length == 0))
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ActualizacionTipoDebitoTC actualizacion = new ActualizacionTipoDebitoTC();
                        actualizacion.nombreSocio = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                        actualizacion.cedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        actualizacion.cupo = ds.Tables[0].Rows[0]["CUPO"].ToString();
                        actualizacion.idTarjeta = ds.Tables[0].Rows[0]["ID_NUMERO_TARJETA"].ToString();
                        actualizacion.codigoModoDebito = ds.Tables[0].Rows[0]["CODIGO_MODO_DEBITO"].ToString();
                        actualizacion.ctaAhorro = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                        actualizacion.formaPago = ds.Tables[0].Rows[0]["FORMA_PAGO"].ToString();
                        actualizacion.tieneHistorico = int.Parse(ds.Tables[0].Rows[0]["TIENE_HISTORICO"].ToString());

                        respuesta.sRespuesta.CodigoError = "0";
                        respuesta.sRespuesta.TipoError = "OK DATA";

                        if (actualizacion.codigoModoDebito.Equals("1"))
                            respuesta.sRespuesta.DescripcionError = "CREA informa que Ud. tiene registrado PAGO MÍNIMO en su tarjeta de crédito, que consiste en cancelar el 5% de los consumos que mantiene al corriente más las cuotas de diferido y costos a la fecha de corte.";
                        else
                            respuesta.sRespuesta.DescripcionError = "CREA informa que Ud. tiene registrado PAGO TOTAL en su tarjeta de crédito, que consiste en cancelar todo el valor de consumos al corriente más las cuotas de diferido y costos a la fecha de corte.";

                        respuesta.sPayload = actualizacion;
                        return respuesta;
                    }
                    else
                    {
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "NO DATA";
                        respuesta.sRespuesta.DescripcionError = "No tiene información por actualizar";
                        respuesta.sPayload = null;
                        return respuesta;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                        Mensaje = "BD_ERROR: CONSULTA TIPO DE PAGO TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    respuesta.sRespuesta.CodigoError = "2";
                    respuesta.sRespuesta.TipoError = "ERROR_BD";
                    respuesta.sRespuesta.DescripcionError = "ERROR_BD: Consulta el tipo de pago de Tarjeta de Crédito.";
                    return respuesta;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL: RECURSOS COMMONS SERVICE",
                    Mensaje = "ERROR: CONSULTA TIPO DE PAGO TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "ERROR: Consulta el tipo de pago de Tarjeta de Crédito.";
                return respuesta;
            }
        }
        catch (Exception ex)
        {

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "EXCEPTION: CONSULTA TIPO DE PAGO TC",
                Forma = "RECURSOS COMMONS SERVICE"
            });
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "EXCEPTION";
            respuesta.sRespuesta.DescripcionError = "Exception: Consulta el tipo de pago de Tarjeta de Crédito.";
            return respuesta;
        }
    }

    public clsRespuestasJSON updateTipoPagoTC(string codigoSocio, string codigoTipoPago)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if ((ps.ActualizarTipoPagoTC(codigoSocio, codigoTipoPago, out sPVError, out sError)))
            {

                if (sPVError.Length == 0)
                {
                    respuesta.CodigoError = "0";
                    respuesta.TipoError = "OK";
                    respuesta.DescripcionError = "Cambio realizado con éxito.";
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "MENSAJE_BD : ACTUALIZAR INFORMACIÓN TIPO PAGO TC",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR_BD";
                    respuesta.DescripcionError = "Error_BD: Ha ocurrido un error al momento de actualizar el tipo de pago.";
                }
            }

            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR : ACTUALIZAR INFORMACIÓN TIPO PAGO TC",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "2";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = "Error: Ha ocurrido un error al momento de actualizar el tipo de pago.";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            string msgError = "Exception: Ha ocurrido un error al momento de actualizar el tipo de pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : ACTUALIZAR INFORMACIÓN TIPO PAGO TC",
                Mensaje = msgError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "EXCEPTION";
            respuesta.DescripcionError = msgError;
            return respuesta;
        }
    }

    internal string[] Cupos()
    {
        string[] cupos = new string[2];

        try
        {
            var recursosParametroSistema = new RecursosParametrosSistema();
            ParametroSistema pcupos = recursosParametroSistema.getParametroSistema("CUPOS_WEB_MOVIL", "1", "103");

            if (pcupos != null)
            {
                cupos = pcupos.sValorTexto.Split('|');
                return cupos;
            }
            else
            {
                return cupos;
            }
        }
        catch (Exception ex)
        {
            return cupos;
            //log.Error("Error en la : " + ex.ToString());
        }
    }

    /**
* Parametrizar los nuevos cupos para las transferencias
**/
    internal Boolean SetCuposTrn(int codigoSocio, int intValue, int extValue, int numeroCuenta,
        string informacionDisp, string modeloDis, string ip, string uuid, string sistemaOperativo)
    {
        var datosConexionBD = DatosConexionBD;
        var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean putCupos = ps.ActualizarCupos(codigoSocio, intValue, extValue, numeroCuenta, out sPVError, out sError);
        if (putCupos)
        {
            var datosConexionBD1 = DatosConexionBD;
            var ps1 = new clsProcedimientosCommons(datosConexionBD1[0], datosConexionBD1[1], datosConexionBD1[2]);
            ps1.RegistrarConfiguracionCupos(codigoSocio, 1, informacionDisp, modeloDis,
            ip, uuid, intValue, extValue, numeroCuenta, sistemaOperativo, out sPVError, out sError);

            SendMailSms(codigoSocio.ToString(), modeloDis);
        }
        return putCupos;
    }

    public void SendMailSms(string codigoSocio, string dispositivo)
    {
        DateTime currentDateTime = DateTime.Now;
        string formattedDateTime = currentDateTime.ToString("MM/dd/yyyy HH:mm");
        string sError, sPVError;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsConsultas consulta = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = consulta.verInformacionSocio(codigoSocio, out sPVError, out sError);
            if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {

                var nombre = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                var email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                var celular = ds.Tables[0].Rows[0]["CELULAR"].ToString();
                var subject = "CONFIGURACIÓN CUPO DE TRANSACCIONES";
                var textEmail = "Cooperativa CREA informa que se ha realizado una CONFIGURACIÓN DE CUPOS DE TRANSACCIONES mediante CREA MOVIL, dispositivo "
                    + dispositivo + " con fecha " + formattedDateTime;
                var textSms = "CREA informa que con fecha " + formattedDateTime + " se registro una configuración de " +
                    "cupos de transacciones realizada con éxito, mediante CREA MOVIL/CREA VIRTUAL.";
                Correos.sendEmailBackgroundServicios(email, subject, subject, textEmail, codigoSocio, celular, textSms, nombre);
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : CONFIGURACION DE CUPOS ENVIO DE NOTIFICACION",
                Mensaje = "ERROR EN EL ENVIO DE NOTIFICACION",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
        }


    }
    /**
    * Obtener los cupos para el front posicion 0 Internas 1 Externas
    **/
    internal List<int> GetCupoTrn(string codigoSocio, string numeroCuenta)
    {
        List<int> cuposTrn = new List<int>();
        try
        {
            var connectionDB1 = DatosConexionBD;
            var datosConexionBD1 = DatosConexionBD;
            var ps1 = new clsProcedimientosCommons(datosConexionBD1[0], datosConexionBD1[1], datosConexionBD1[2]);
            DataSet cuposDefaultBD = ps1.CargarDatosSql(
                "SELECT CUPO_MAXIMO FROM COOPCREA.SOCIOS_SERVICIOS_CONTRATADOS WHERE CODIGO_SOCIO = " + codigoSocio +
                " AND ESTADO = 'A' AND CODIGO_SERVICIO IN (3, 4) ORDER BY CODIGO_SERVICIO ASC", out sError);
            if (string.IsNullOrEmpty(sError) && cuposDefaultBD.Tables[0].Rows.Count == 2)
            {
                cuposTrn.Add(int.Parse(cuposDefaultBD.Tables[0].Rows[0]["CUPO_MAXIMO"].ToString())); // Transferencias Internas
                cuposTrn.Add(int.Parse(cuposDefaultBD.Tables[0].Rows[1]["CUPO_MAXIMO"].ToString())); // Transferencias Externas
            }
            var connectionDB = DatosConexionBD;
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet cuposTrxInt = ps.CargarDatosSql(
                "SELECT * FROM COOPCREA.SOCIOS_DET_SERV_CONTRATADOS WHERE CODIGO_SOCIO = " + codigoSocio +
                " AND CUEN_NUMERO_CUENTA = " + numeroCuenta + " AND CODIGO_SERVICIO = 3", out sError);

            if (string.IsNullOrEmpty(sError) && cuposTrxInt.Tables[0].Rows.Count > 0)
            {
                cuposTrn[0] = int.Parse(cuposTrxInt.Tables[0].Rows[0]["CUPO_MAXIMO"].ToString());
            }
            else
            {
                var datosConexionBD3 = DatosConexionBD;
                var ps3 = new clsProcedimientosCommons(datosConexionBD3[0], datosConexionBD3[1], datosConexionBD3[2]);
                ps3.CrearCupos(codigoSocio, 3, numeroCuenta, cuposTrn[0], out sPVError, out sError);
            }

            var connectionDB2 = DatosConexionBD;
            var datosConexionBD2 = DatosConexionBD;
            var ps2 = new clsProcedimientosCommons(datosConexionBD2[0], datosConexionBD2[1], datosConexionBD2[2]);
            DataSet cuposTrxExt = ps2.CargarDatosSql(
                "SELECT * FROM COOPCREA.SOCIOS_DET_SERV_CONTRATADOS WHERE CODIGO_SOCIO = " + codigoSocio +
                " AND CUEN_NUMERO_CUENTA = " + numeroCuenta + " AND CODIGO_SERVICIO = 4", out sError);

            if (string.IsNullOrEmpty(sError) && cuposTrxExt.Tables[0].Rows.Count > 0)
            {
                cuposTrn[1] = int.Parse(cuposTrxExt.Tables[0].Rows[0]["CUPO_MAXIMO"].ToString());
            }
            else
            {
                var datosConexionBD3 = DatosConexionBD;
                var ps3 = new clsProcedimientosCommons(datosConexionBD3[0], datosConexionBD3[1], datosConexionBD3[2]);
                ps3.CrearCupos(codigoSocio, 4, numeroCuenta, cuposTrn[1], out sPVError, out sError);
            }

            return cuposTrn;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : CONFIGURACION DE CUPOS",
                Mensaje = "ERROR AL OBTENER CUPOS PARA TRANSACCIONES POR CANALES ELECTRONICOS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
            return cuposTrn;
        }
    }

    public clsRespuestasJSON mantHistoricoTipoPagoTC(string codigoSocio, string codigoTipoPago, string dispositivo, int codigoCanal, int modificaTipoPago)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if ((ps.MantHistoricoTipoPagoTC(codigoSocio, codigoTipoPago, dispositivo, codigoCanal, modificaTipoPago, out sPVError, out sError)))
            {

                if (sPVError.Length == 0)
                {
                    respuesta.CodigoError = "0";
                    respuesta.TipoError = "OK";
                    respuesta.DescripcionError = "OK";
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = "MENSAJE_BD : MANTENIMIENTO HISTORICO TIPO PAGO TC SOCIO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR_BD";
                    respuesta.DescripcionError = "Error_BD: Ha ocurrido un error al momento de actualizar el tipo de pago.";
                }
            }

            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR : MANTENIMIENTO HISTORICO TIPO PAGO TC SOCIO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "2";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = "Error: Ha ocurrido un error al momento de actualizar el tipo de pago.";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            string msgError = "Exception: Ha ocurrido un error al momento de actualizar el tipo de pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : MANTENIMIENTO HISTORICO TIPO PAGO TC SOCIO",
                Mensaje = msgError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "EXCEPTION";
            respuesta.DescripcionError = msgError;
            return respuesta;
        }
    }

    public clsRespuestasJSON GetMensajeMantenimiento(string idParametrosSistemaFechas, string idParametrosSistemaMensaje, string canal, string codigoProducto)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };

        try
        {
            var recursosParametroSistema = new RecursosParametrosSistema();
            ParametroSistema psistemaFechas = recursosParametroSistema.getParametroSistema(idParametrosSistemaFechas, canal, codigoProducto);

            if (psistemaFechas == null)
            {
                respuesta.CodigoError = "1";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = "Ha ocurrido un error al obtener el mensaje de mantenimiento.";
                return respuesta;
            }
            else
            {
                FechasMantenimiento fechas = new FechasMantenimiento();

                string respFechas = psistemaFechas.sValorTexto.ToString().Trim();
                char[] delimiterCharsFirst = { '|' };
                string[] words = respFechas.Split(delimiterCharsFirst);

                foreach (string w in words)
                {
                    if (w.Length != 0)
                    {
                        //clsTipoPago tpago = new clsTipoPago();
                        char[] delimiterCharsSecond = { '=' };
                        string[] words1 = w.Split(delimiterCharsSecond);
                        if (words1[0].Equals("FINICIO"))
                        {
                            fechas.finicio = words1[1];
                        }
                        if (words1[0].Equals("HORAINICIO"))
                        {
                            fechas.horainicio = words1[1];
                        }
                        if (words1[0].Equals("FFINAL"))
                        {
                            fechas.ffinal = words1[1];
                        }
                        if (words1[0].Equals("HORAFINAL"))
                        {
                            fechas.horafinal = words1[1];
                        }
                    }
                }

                DateTime fechaActual = DateTime.Now;
                DateTime finicio = DateTime.Parse(fechas.finicio);
                DateTime ffinal = DateTime.Parse(fechas.ffinal);
                string horaActual = fechaActual.Hour.ToString() + ":" + fechaActual.Minute;
                DateTime fechaActualAux = DateTime.Parse(fechaActual.ToString("dd/MM/yyyy HH:mm"));

                int resultInit = DateTime.Compare(fechaActualAux, finicio);
                int resultEnd = DateTime.Compare(fechaActualAux, ffinal);

                var psistemaMensaje = recursosParametroSistema.getParametroSistema(idParametrosSistemaMensaje, canal, codigoProducto);
                if (psistemaMensaje == null)
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "ERROR";
                    respuesta.DescripcionError = "Ha ocurrido un error al obtener el mensaje de mantenimiento.";
                    return respuesta;
                }
                else
                {
                    if ((resultInit == 0 || resultInit > 0) && (resultEnd == 0 || resultEnd < 0))
                    {
                        respuesta.CodigoError = "0";
                        respuesta.TipoError = "OK";
                        respuesta.DescripcionError = psistemaMensaje.sValorTexto;
                        return respuesta;
                    }
                }
            }
            return respuesta;
        }
        catch (Exception ex)
        {
            string msgError = "Exception: Ha ocurrido un error al momento de obtener el mensaje de Mantenimiento";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : OBTENER MENSAJE DE MANTENIMIENTO",
                Mensaje = msgError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "EXCEPTION";
            respuesta.DescripcionError = msgError;
            return respuesta;
        }
    }
    public clsFormaPago FormasPago()
    {
        string sPVError, sError, mensajeError;

        clsFormaPago formasPago = new clsFormaPago();
        List<FormasPago> listformasPago;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        try
        {
            // DataSet ds = (new clsProcedimientosCommons((objGeneral)Session["servidor"])).Entidades(out sPVError, out sError);
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.FormasPago(out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    listformasPago = new List<FormasPago>();
                    //  Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        listformasPago.Add(new FormasPago()
                        {
                            id_formaPago = ds.Tables[0].Rows[i]["ID_FORMAPAGO"].ToString(),
                            descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            siglas = ds.Tables[0].Rows[i]["SIGLAS"].ToString(),
                            estado = ds.Tables[0].Rows[i]["ACTIVO"].ToString()

                        });
                    }

                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";

                    //Respuestas
                    formasPago.sRespuesta = sRespuesta;

                    formasPago.formasPago = listformasPago;
                    return formasPago;
                }
                else
                {
                    mensajeError = "NOT_FOUND : No se encontraron las formas de pago.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = "DATA NOT_FOUND"
                    });

                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = mensajeError;

                    formasPago.sRespuesta = sRespuesta;
                    return formasPago;
                }
            }
            else
            {
                if (sError.Length > 0)
                {
                    mensajeError = "sError : Ha ocurrido un problema al cargar formas de pago.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = mensajeError;

                    formasPago.sRespuesta = sRespuesta;
                    return formasPago;
                }

                if (sPVError.Length > 0)
                {
                    mensajeError = "sPVError : Ha ocurrido un problema al cargar formas de pago.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = mensajeError;

                    formasPago.sRespuesta = sRespuesta;
                    return formasPago;
                }
            }
            return formasPago;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al cargar cuentas de origen.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = mensajeError;

            formasPago.sRespuesta = sRespuesta;
            return formasPago;
        }
    }


    public DatosUsuarioAplicacion loginUsuApp(string sUser, string sRol)
    {
        clsRespuestasLogin sRespuestaLogin = new clsRespuestasLogin();
        DatosUsuarioAplicacion _dataUsrApp = new DatosUsuarioAplicacion();
        UsuarioAplicacion usrApp = null;
        string sMensaje = "";
        try
        {
            var datosConexionBD = DatosConexionBD;
            var procCommons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procCommons.LoginUsuarioAplicacion(sUser, sRol, out sPVError, out sError);

            if (sError.Length == 0)
            {
                sRespuestaLogin.Mensaje = sMensaje;
                if (sPVError.Length > 0)
                    sMensaje = sPVError;

                if (sMensaje.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        usrApp = new UsuarioAplicacion();

                        sRespuestaLogin.CodigoError = "0";
                        sRespuestaLogin.Descripcion = "OK";

                        usrApp.id = ds.Tables[0].Rows[0]["CODIGO_USR_APLICACION"].ToString();
                        usrApp.usuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                        usrApp.codigoSucursal = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                        usrApp.rol = ds.Tables[0].Rows[0]["ROL"].ToString();

                        var jwtHelper = new JWTHelper();
                        usrApp.JWT = jwtHelper.GenerarJWT(new Sesion
                        {
                            CodigoSocio = ds.Tables[0].Rows[0]["ROL"].ToString(),
                            Id = ds.Tables[0].Rows[0]["CODIGO_USR_APLICACION"].ToString(),
                            UserID = sUser,
                            CodigoSucursal = int.Parse(ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString())
                        });

                        _dataUsrApp.Usuario = usrApp;
                        _dataUsrApp.Respuesta = sRespuestaLogin;
                    }
                }
                else
                {
                    sRespuestaLogin.CodigoError = "1";
                    sRespuestaLogin.Descripcion = sMensaje;

                    _dataUsrApp.Usuario = usrApp;
                    _dataUsrApp.Respuesta = sRespuestaLogin;
                }
            }
            else
            {
                sRespuestaLogin.CodigoError = "2";
                sRespuestaLogin.Descripcion = sError;
                sRespuestaLogin.Mensaje = "Sin conexion a la cooperativa.";

                _dataUsrApp.Usuario = null;
                _dataUsrApp.Respuesta = sRespuestaLogin;
            }
            return _dataUsrApp;
        }
        catch (Exception ex)
        {
            sRespuestaLogin.CodigoError = "3";
            sRespuestaLogin.Descripcion = "" + ex;

            _dataUsrApp.Respuesta = sRespuestaLogin;
            _dataUsrApp.Usuario = null;
            return _dataUsrApp;
        }
    }

    public clsRespuestasJSON ConvertBase64ToPDF(string queryConsulta)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };
        DataSet ds;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var executeSQL = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ds = executeSQL.ObtenerDocumentosBase64(queryConsulta, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {


                    //Creamos el Directorio
                    string sUnidad = "C";
                    string sNombreDirectorio = "PDF_CONVERT_ANYEL";
                    string sNombreArchivo = "";
                    string sTipoDoc = "";
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (ds.Tables[0].Rows[i]["COD_DOCUMENTO"].ToString() == "1")
                            sTipoDoc = "Pagare";
                        else
                            sTipoDoc = "TablaAmortizacion";

                        sNombreArchivo = sTipoDoc + "_" + ds.Tables[0].Rows[i]["NUM_CREDITO"].ToString();
                        string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;
                        string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";
                        Directory.CreateDirectory(sRutaPrincipal);
                        File.Delete(fic);

                        byte[] sPDFDecoded = Convert.FromBase64String(ds.Tables[0].Rows[i]["DOCUMENTO"].ToString());
                        File.WriteAllBytes(fic, sPDFDecoded);
                    }

                    respuesta.CodigoError = "0";
                    respuesta.TipoError = "OK";
                    respuesta.DescripcionError = "Sin errores. Total registros: " + ds.Tables[0].Rows.Count;
                    return respuesta;
                }
                else
                {
                    respuesta.CodigoError = "1";
                    respuesta.TipoError = "EMPTY";
                    respuesta.DescripcionError = "No se obtuvo información.";
                    return respuesta;
                }
            }
            else
            {
                respuesta.CodigoError = "2";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = "Ha ocurrido un error al obtener los datos.";
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            string msgError = "Exception: Ha ocurrido un error al momento de convertir documentos en Base 64";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONVERTIR BASE 64 A PDF",
                Mensaje = msgError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "EXCEPTION";
            respuesta.DescripcionError = msgError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<string> ValidacionSocioFallecido(string cedula, long codigoSocio)
    {
        clsRespuestasJSON<String> respuesta = new clsRespuestasJSON<String>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "OK" };

        DataSet ds;
        clsRegistroCivilProcedimientos regCivil;
        var datosConexionBD = DatosConexionBD;

        regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        ds = regCivil.CargarDatosRegistroCivilV3(cedula, out sPVError, out sError);
        RecursosRegistroCivil recRegCivil = new RecursosRegistroCivil();

        if (sError.Length == 0)
        {
            if (sPVError.Length == 0)
            {
                //--Verifico si existe información del Registro Civil del socio
                if (ds.Tables[0].Rows.Count == 0)
                {
                    //Actualizo la información
                    CredencialesWS creds = recRegCivil.ObtenerCredencialesConsumo();
                    ConsultaRegCivil consulta = recRegCivil.ConsultarRegistroCivil(creds, cedula);
                    // ****** CARCHI
                    recRegCivil.RegistrarDatosConsulta(consulta, cedula, "");
                    if (consulta.FechaFallecimiento.Length > 4)
                    {
                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.DescripcionError = "Socio fallecido.";
                    }

                    //respuesta.sPayload = "ERROR";
                    //respuesta.sRespuesta.CodigoError = "2";
                    //respuesta.sRespuesta.DescripcionError = "No posee información del Registro Civil";
                    return respuesta;
                }
                //--Existe información del Registro Civil, pero valido que exista una consulta en el ultimo mes.
                else
                {
                    var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsPS = ps.ConsultaParemetroSistema("MESES_REGISTRO_CIVIL", "1", "1", "103", out sPVError, out sError);

                    int meses = Int32.Parse(dsPS.Tables[0].Rows[0]["VNUMERO"].ToString());

                    var fechaConsulta = (DateTime)ds.Tables[0].Rows[0]["FECHA_CONSULTA"];
                    DateTime currentDateTime = DateTime.Today.AddMonths(-1 * (meses));
                    Boolean actualizarRegistro = false;
                    if (fechaConsulta.CompareTo(currentDateTime) < 0)
                    {
                        //--Actualizo información del Registro Civil
                        actualizarRegistro = true;

                        if (actualizarRegistro)
                        {
                            try
                            {
                                bool existePersona = recRegCivil.EsPersonaIngresada(cedula);
                                if (existePersona)
                                {
                                    CredencialesWS creds = recRegCivil.ObtenerCredencialesConsumo();
                                    ConsultaRegCivil consulta = recRegCivil.ConsultarRegistroCivil(creds, cedula);
                                    // ****** CARCHI
                                    //recRegCivil.ActualizaDatosConsulta(consulta, cedula, String.IsNullOrEmpty(ds.Tables[0].Rows[0]["CODIGO_DACTILAR"].ToString()) ? "" : ds.Tables[0].Rows[0]["CODIGO_DACTILAR"].ToString());
                                    recRegCivil.RegistraConsultaRegCivilPersonas(consulta, codigoSocio+"");
                                    if (consulta.FechaFallecimiento.Length > 4)
                                    {
                                        respuesta.sRespuesta.CodigoError = "1";
                                        respuesta.sRespuesta.DescripcionError = "Socio fallecido.";
                                    }
                                    return respuesta;
                                }
                            }
                            catch (Exception ex)
                            {
                                respuesta.sPayload = "ERROR";
                                Console.WriteLine(ex.Message);
                                respuesta.sRespuesta.CodigoError = "3";
                                respuesta.sRespuesta.DescripcionError = ex.Message;
                                return respuesta;
                            }
                            return respuesta;
                        }
                    }
                    else
                    {
                        if (!(ds.Tables[0].Rows[0]["FECHA_FALLECIMIENTO"] is System.DBNull))
                        {
                            respuesta.sRespuesta.CodigoError = "1";
                            respuesta.sRespuesta.TipoError = "OK";
                            //respuesta.sRespuesta.DescripcionError = "Estimado socio, su solicitud no puede ser procesada. Para más información acérquese a nuestras oficinas o comuníquese con nuestro Contac Center 07500-5500";
                            respuesta.sRespuesta.DescripcionError = "Socio fallecido.";
                            respuesta.sPayload = "OK";
                            return respuesta;
                        }
                    }
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "SOCIO FALLECIDO",
                    Mensaje = "sPVError: Error al validar socio fallecido.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sPayload = "ERROR";
                respuesta.sRespuesta.CodigoError = "2";
                respuesta.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al consultar información del Registro Civil.";
                return respuesta;
            }
        }
        else
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "SOCIO FALLECIDO",
                Mensaje = "sError: Error al validar socio fallecido.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            respuesta.sPayload = "ERROR";
            respuesta.sRespuesta.CodigoError = "2";
            respuesta.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al consultar información del Registro Civil.";
            return respuesta;
        }
        respuesta.sPayload = "OK";
        return respuesta;

    }

    //-----Convierte un archivo generado en Base64
    public static string getFileBase64(string filePath)
    {
        string file = "";
        try
        {
            byte[] fileByteArray = File.ReadAllBytes(filePath);

            System.IO.Stream fs = new MemoryStream(fileByteArray);
            System.IO.BinaryReader br = new System.IO.BinaryReader(fs);
            Byte[] bytes = br.ReadBytes((Int32)fs.Length);
            file = Convert.ToBase64String(bytes, 0, bytes.Length);

            return file;
        }
        catch (Exception ex)
        {
            Trace.WriteLine(ex.StackTrace);
            throw ex;
        }
    }

}