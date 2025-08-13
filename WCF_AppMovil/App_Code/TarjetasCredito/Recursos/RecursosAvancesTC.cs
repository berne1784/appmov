using CapaDatosTarjetasDeCredito.Modelos;
using CapaDatosTarjetasDeCredito;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using CapaModelo;
using System.Data;
using System.Globalization;
using CapaDeDatosCommons;
using Oracle.ManagedDataAccess.Client;

/// <summary>
/// Descripción breve de RecursosAvancesTC
/// </summary>
public class RecursosAvancesTC : RecursosBaseService
{
    public RecursosAvancesTC() : base() { }//

    const string codEmpresa = "1";
    const string codUsuario = "3";
    const string codAgencia = "1";
    const string codProducto = "101";
    const string FORMA_LOG = "RECURSOS_AVANCES_TC";

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    public clsRespuestasJSON GuardarAvance(string sAccion, string sNumeroTarjeta, string sValor, string sNumeroAutorizacion, string codigoSucursal,
                               string sEstado, string sObservacionesModifica, string sNumAutoModifica, string sFormaPago, string sPlazo, int canal,
                               string sURL, string sUsuario, string sClave, string sSoapAccion, string sTipoElemento, string sDatosPago,
                               string sNombreMaquina, string codigoSocio, clsInfoAvancesTC infoAvance, out clsRespRegistroAvanceTC respAvance,
                               out string sID, out string sMensajeError, out int ejecutaReverso)
    {
        string sMensajeErrorWebServices;
        sMensajeError = "";
        sID = "";
        respAvance = null;
        ejecutaReverso = 0;


        clsRespuestasJSON respGuardarAvance = new clsRespuestasJSON()
        {
            CodigoError = "0",
            TipoError = "OK",
            DescripcionError = "Proceso de registrar avance se realizó con éxito."
        };

        try
        {
            string tasaNominal = infoAvance == null ? "0" : infoAvance.tasaNominal;
            var datosConexionBD = DatosConexionBD;
            clsProcedimientosServiciosTC procedure = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            bool registrarAvance = procedure.RegistrarAvance(sAccion, sNumeroTarjeta, sValor, sNumeroAutorizacion, codEmpresa, codigoSucursal, codAgencia,
                                                                                        codUsuario, sNombreMaquina, sEstado, sObservacionesModifica,
                                                                                        sNumAutoModifica, sFormaPago, sPlazo, canal, infoAvance, tasaNominal,

                                                                                        //--DATOS WEB SERVICES
                                                                                        sURL, sUsuario, sClave, sSoapAccion, sTipoElemento, sDatosPago,
                                                                                        out respAvance, out sMensajeErrorWebServices, out sID,
                                                                                        out sPVError, out sError, codigoSocio, out ejecutaReverso);
            if (registrarAvance)
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = FORMA_LOG,
                            Mensaje = "WS_CAPTEC, PROCESAR AVANCE",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeErrorWebServices
                        });


                        sMensajeError = sMensajeErrorWebServices;

                        respGuardarAvance.CodigoError = "1";
                        respGuardarAvance.TipoError = "ERROR_WS_CAPTEC";
                        respGuardarAvance.DescripcionError = "WS: Ha ocurrido un error al procesar el Avance.";
                        return respGuardarAvance;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = FORMA_LOG,
                        Mensaje = "MENSAJE_BD, PROCESAR INFORMACIÓN AVANCE",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sMensajeError = sPVError;

                    respGuardarAvance.CodigoError = "1";
                    respGuardarAvance.TipoError = "MENSAJE_BD: PROCESAR INFORMACIÓN";
                    respGuardarAvance.DescripcionError = "sPVError: Ha ocurrido un error al guardar la información del Avance";
                    return respGuardarAvance;
                }
            }
            else
            {
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = FORMA_LOG,
                        Mensaje = "ERROR, PROCESAR INFORMACIÓN AVANCE",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sMensajeError = sError;

                    respGuardarAvance.CodigoError = "2";
                    respGuardarAvance.TipoError = "ERROR: PROCESAR INFORMACIÓN";
                    respGuardarAvance.DescripcionError = "sError: Ha ocurrido un error al guardar la información del Avance.";
                    return respGuardarAvance;
                }

                if (sMensajeErrorWebServices.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = FORMA_LOG,
                        Mensaje = "WS_CAPTEC, NO PROCESA AVANCE",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sMensajeErrorWebServices
                    });

                    sMensajeError = sMensajeErrorWebServices;

                    respGuardarAvance.CodigoError = "2";
                    respGuardarAvance.TipoError = "ERROR_WS: PROCESAR AVANCE";
                    respGuardarAvance.DescripcionError = "WS: Ha ocurrido un error al procesar el Avance. Intente nuevamente.";
                    return respGuardarAvance;
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = FORMA_LOG,
                Mensaje = "EXCEPTION, PROCESAR INFORMACIÓN AVANCES TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sMensajeError = ex.ToString();

            respGuardarAvance.CodigoError = "3";
            respGuardarAvance.TipoError = "Exception : PROCESAR INFORMACIÓN";
            respGuardarAvance.DescripcionError = "Exception: Ha ocurrido un error al momento de guardar el Avance.";
            return respGuardarAvance;
        }
        return respGuardarAvance;
    }

    public clsRespuestasJSON ActualizarAvances(string sAccion, string sID, string sNumeroAutorizacion, string sNumAutoAnula, out string sMensajeError)
    {
        sMensajeError = "";
        clsRespuestasJSON respUpdateAvance = new clsRespuestasJSON()
        {
            CodigoError = "0",
            TipoError = "OK",
            DescripcionError = "Proceso de actualizar avance se realizó con éxito."
        };

        try
        {
            var datosConexionBD = DatosConexionBD;
            if ((new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ActualizarAvances(sAccion, sID, sNumeroAutorizacion, sNumAutoAnula, out sPVError, out sError)))
            {
                if (sPVError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = FORMA_LOG,
                        Mensaje = "MENSAJE_BD, ACTUALIZAR INFORMACIÓN AVANCE",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    sMensajeError = sPVError;

                    respUpdateAvance.CodigoError = "1";
                    respUpdateAvance.TipoError = "MENSAJE_BD";
                    respUpdateAvance.DescripcionError = "sPVError: Ha ocurrido un error al actualizar información del Avance.";
                }
            }
            else
            {
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = FORMA_LOG,
                        Mensaje = "ERROR, ACTUALIZAR INFORMACIÓN AVANCE",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    sMensajeError = sError;

                    respUpdateAvance.CodigoError = "2";
                    respUpdateAvance.TipoError = "ERROR";
                    respUpdateAvance.DescripcionError = "sError: Ha ocurrido un error al actualizar información del Avance.";
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = FORMA_LOG,
                Mensaje = "EXCEPTION, ACTUALIZAR INFORMACIÓN AVANCES TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sMensajeError = ex.ToString();

            respUpdateAvance.CodigoError = "3";
            respUpdateAvance.TipoError = "EXCEPTION";
            respUpdateAvance.DescripcionError = "Exception: Ha ocurrido un error al momento de actualizar la información Avances TC.";
        }

        return respUpdateAvance;
    }

    public clsRespuestasJSON ReversarAvance(string codigoSocio, string idTarjeta, string numeroAutorizacion, string codigoSucursal, string error, int canal, CredencialesCaptec credenciales, string nombreMaquina, string idAvanceCoop)
    {
        sMensajeError = "";
        int ejecutaReverso = 0;
        clsRespuestasJSON resp = new clsRespuestasJSON()
        {
            CodigoError = "100", //Codigo para identificar que se realizo un reverso del AVANCE. Importante porque se utiliza en el FRONT
            TipoError = "OK",
            DescripcionError = "Su solicitidud de avance fue reversada. Intentente nuevamente."
        };

        try
        {
            //Se valida que existe el numero de autorizacion para proceder con el reverso
            if (numeroAutorizacion.Length == 0)
            {
                resp.CodigoError = "1";
                resp.TipoError = "ERROR";
                resp.DescripcionError = "No realiza el proceso de reverso, no existe número de autorización.";
                return resp;
            }

            log.Info(String.Format("REVERSO AVANCE: |SOCIO: {0}. |ID_TARJETA: {1}. |NUMERO_AUTORIZACION: {2}. \n", codigoSocio, idTarjeta, numeroAutorizacion));
            string sDatosRev = idTarjeta + "|" + numeroAutorizacion;
            clsRespRegistroAvanceTC respRev;
            string idRev;

            var respGuardarAvance = GuardarAvance("REVERSO", idTarjeta, "0", numeroAutorizacion, codigoSucursal, "R", "Transacción reversada por, " + error, "", "-1", "0", canal,
                                                   credenciales.URL + "servicio_avance_tarjeta.php?wsdl", credenciales.Usuario, credenciales.Clave, "ReversaAutorizacion", "datos",
                                                   sDatosRev, nombreMaquina, codigoSocio, null, out respRev, out idRev, out sMensajeError,
                                                   out ejecutaReverso);

            if (respGuardarAvance.CodigoError.Equals("0") && sMensajeError.Length == 0)
            {
                sMensajeError = "";
                ActualizarAvances("REVERSO", idAvanceCoop, respRev.nroAutorizacion, respRev.nroAutorizacion, out sMensajeError);

                if (sMensajeError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = FORMA_LOG,
                        Mensaje = "WS REVERSO_AVANCE",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sMensajeError
                    });

                    resp.CodigoError = "1";
                    resp.TipoError = "ERROR_REVERSO";
                    //resp.DescripcionError = "Error al reversar avance, " + "Nro. Autorización.: " + numeroAutorizacion + ". Comuníquese inmediatamente a nuestro Contact Center 07 500 5500.";
                    resp.DescripcionError = "Ocurrio un error al procesar su avance. Comuníquese inmediatamente a nuestro Contact Center 07 500 5500.";
                }
            }
            else
            {
                resp.CodigoError = "1";
                resp.TipoError = "ERROR_REVERSO";
                //resp.DescripcionError = "Error al reversar avance, " + "Nro. Autorización.: " + numeroAutorizacion + ". Comuníquese inmediatamente a nuestro Contact Center 07 500 5500.";
                resp.DescripcionError = "Ocurrio un error al procesar su avance. Comuníquese inmediatamente a nuestro Contact Center 07 500 5500.";
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = FORMA_LOG,
                Mensaje = "EXCEPTION: REVERSO AVANCE TC",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            resp.CodigoError = "3";
            resp.TipoError = "EXCEPTION_REVERSO";
            //resp.DescripcionError = "Error al reversar avance, Nro. Autorización.: " + numeroAutorizacion + ". Comuníquese inmediatamente a nuestro Contact Center 07 500 5500.";
            resp.DescripcionError = "Ocurrio un error al procesar su avance. Comuníquese inmediatamente a nuestro Contact Center 07 500 5500.";
        }

        return resp;
    }


    public clsRespuestasJSON<string> ProcesarReversoAvance(string codigoSocio, string idTarjeta, string numeroAutorizacion, int canal, string terminal)
    {
        clsRespuestasJSON<String> resp = new clsRespuestasJSON<String>()
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "Su solicitidud fue reversado. Intentente nuevamente."
            },
            sPayload = null
        };

        try
        {

            var datosConexionBD = DatosConexionBD;
            clsProcedimientosServiciosTC procedure = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            #region Verifica que la solicitud este como Pendiente para realizar Reverso
            bool existeReverso = procedure.ValidarReversoAvance(numeroAutorizacion, idTarjeta, out sError);

            if (existeReverso)
            {
                if (sError.Length == 0)
                {
                    resp.sRespuesta.CodigoError = "0";
                    resp.sRespuesta.TipoError = "EXISTE_AVANCE";
                    resp.sRespuesta.DescripcionError = "El reverso del avance ya fue procesado.";
                    resp.sPayload = "El reverso no puede aplicarse al número de autorización " + numeroAutorizacion + ", dado que ya ha sido procesado.";
                    return resp;
                }
            }
            #endregion

            //Se obtiene datos del Avance a Reversar
            sError = "";
            procedure = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = procedure.ObtenerDatosReversoAvance(numeroAutorizacion, idTarjeta, out sError);

            if (sError.Length != 0)
            {
                resp.sRespuesta.CodigoError = "1";
                resp.sRespuesta.TipoError = "ERROR DATOS AVANCE";
                resp.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener datos del avance";
                return resp;
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                resp.sRespuesta.CodigoError = "1";
                resp.sRespuesta.TipoError = "NO DATA";
                resp.sRespuesta.DescripcionError = "No existe datos para el numero de autorización " + numeroAutorizacion + ".";
                return resp;
            }

            RecursosCaptec recursosCaptec = new RecursosCaptec();
            var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
            if (credenciales == null)
            {
                resp.sRespuesta.CodigoError = "1";
                resp.sRespuesta.TipoError = "CREDENCIALES CAPTEC";
                resp.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
                return resp;
            }

            //Ejecuta el reverso
            var ejecutaReverso = ReversarAvance(codigoSocio, idTarjeta, numeroAutorizacion, ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString(), "SOLICITUD REVERSO POR WS", canal, credenciales, terminal, ds.Tables[0].Rows[0]["ID"].ToString());

            if (ejecutaReverso.CodigoError.Equals("100"))
            {
                resp.sRespuesta.CodigoError = ejecutaReverso.CodigoError;
                resp.sRespuesta.TipoError = "OK";
                resp.sRespuesta.DescripcionError = ejecutaReverso.DescripcionError;
                resp.sPayload = "El reverso de la autorización nro. " + numeroAutorizacion + " fue procesado con éxito.";
                return resp;
            }
            else
            {
                resp.sRespuesta.CodigoError = ejecutaReverso.CodigoError;
                resp.sRespuesta.TipoError = ejecutaReverso.TipoError;
                resp.sRespuesta.DescripcionError = ejecutaReverso.DescripcionError;
                return resp;
            }
        }
        catch (Exception e)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = FORMA_LOG,
                Mensaje = "EXCEPTION: REVERSO AVANCE TC WS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            resp.sRespuesta.CodigoError = "3";
            resp.sRespuesta.TipoError = "ERROR DATOS AVANCE";
            resp.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener datos del avance";
        }

        return resp;
    }

    public clsRespuestasJSON ValidacionesAvances(string codigoSocio, string mesExpTC, string anioExpTC, string cupoDisponible, string valorAvance, string idTarjeta)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        var recursosTC = new RecursosTarjetasCredito();

        log.Info("SOCIO: " + codigoSocio + "|MENSAJE: VALIDACIONES_AVANCES |CUPO DISPONIBLE: " + cupoDisponible + "|VALOR AVANCE: " + valorAvance + "|ID_TARJETA: " + idTarjeta + "\n");
        try
        {
            //--Agregado por Adrian Carchipulla: 15/11/2024
            //--No puede realizar Avances si tiene MONTO MINIMO pendiente de pago y si FACTUAL >= FPAGO
            double valorMinimo = 0.0;
            Boolean validaAvance = this.ValidaMontoMinimoAvance(codigoSocio, out valorMinimo, out sError);
            if (!String.IsNullOrEmpty(sError))
            {
                respt.CodigoError = "1";
                respt.DescripcionError = sError;
                respt.TipoError = "VALIDACIONES_AVANCES";
                return respt;
            }

            if (validaAvance)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = String.Format("Solicitud no procesada, para continuar debe realizar el pago mínimo ${0}", valorMinimo.ToString("###,##0.00"));
                respt.TipoError = "VALIDACIONES_AVANCES";
                return respt;
            }

            sError = String.Empty;

            double vCupoDisponible = Double.Parse(cupoDisponible, CultureInfo.InvariantCulture.NumberFormat);
            double vAvance = Double.Parse(valorAvance, CultureInfo.InvariantCulture.NumberFormat);

            //--Se valida que el valor del Avance no sea superior al Saldo Disponible de la Tarjeta.
            if (vAvance > vCupoDisponible)
            {
                respt.CodigoError = "1";
                respt.DescripcionError = "El valor del Avance no puede ser superior a $" + vCupoDisponible.ToString("###,##0.00");
                respt.TipoError = "VALIDACIONES_AVANCES";
                return respt;
            }

            #region Se valida que el valor del Avance no supere el 80% del Saldo Disponible de la TC
            double vAvanceAprobado = (80 * vCupoDisponible) / 100;
            //if (vAvance > vAvanceAprobado)
            //{
            //    respt.CodigoError = "1";
            //    //respt.DescripcionError = "El valor del Avance no puede superar el 80% de su Saldo Disponible. El valor máximo es $" + vAvanceAprobado.ToString("###,##0.00");
            //    respt.DescripcionError = "El valor del Avance no puede ser superior a $" + vAvanceAprobado.ToString("###,##0.00");
            //    respt.TipoError = "VALIDACION VALOR AVANCE";
            //    return respt;
            //}
            #endregion

            //--Valida la Fecha de Expiracion de la TC
            var fechaExpiracionTC = recursosTC.getFechaExpiracionTC(codigoSocio, codEmpresa, idTarjeta);
            if (fechaExpiracionTC == null)
            {
                respt.CodigoError = "1";
                respt.TipoError = "FECHA EXPIRACION TC";
                respt.DescripcionError = "Ha ocurrido un error al consultar información de la Tarjeta.";
                return respt;
            }
            else
            {
                int mesExpTCAux = int.Parse(mesExpTC);
                int anioExpTCAux = int.Parse(anioExpTC);

                if (mesExpTCAux != fechaExpiracionTC.mesExpira || anioExpTCAux != fechaExpiracionTC.anioExpira)
                {
                    respt.CodigoError = "1";
                    respt.DescripcionError = "Verifique la Información Ingresada";
                    respt.TipoError = "VALIDACION FEXPIRACION_TC";
                    return respt;
                }
                else
                {
                    respt.CodigoError = "0";
                    respt.TipoError = "FECHA EXPIRACION TC";
                    respt.DescripcionError = "OK";
                    return respt;
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_GENERAL: VALIDACIONES AVANCES_TC",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE VALIDAR EL AVANCE TC A REALIZAR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.CodigoError = "3";
            respt.DescripcionError = "Ha ocurrido un error al momento de validar el Avance";
            respt.TipoError = "EXCEPTION : VALIDACIONES AVANCES_TC";
            return respt;
        }
    }

    private Boolean ValidaMontoMinimoAvance(string codigoSocio, out double valorMinimo, out string sError)
    {
        log.Info(String.Format(">>>> SOCIO: {0}. INGRESA PROCESO VALIDACION AVANCE CON VMINIMO FACTUAL >= A LA FPAGO \n", codigoSocio));

        sError = "";
        valorMinimo = 0.0;

        try
        {
            string sqlFechaPago = @"SELECT
                                        to_char(tcic_fechacorte, 'dd/mm/yyyy') AS fecha_corte_actual,
                                        (
                                            SELECT
                                                to_char(tcic_fechacorte, 'dd/mm/yyyy')
                                            FROM
                                                coopcrea.tc_ciclo_facturacion a
                                            WHERE
                                                    a.tcic_aniocierre = CASE
                                                                            WHEN to_number(to_char(sysdate, 'MM')) = 1 THEN
                                                                                to_char(to_number(to_char(sysdate, 'YYYY')) - 1)
                                                                            ELSE
                                                                                to_char(sysdate, 'YYYY')
                                                                        END
                                                AND to_number(a.tcic_mescierre) = CASE
                                                                                      WHEN to_number(to_char(sysdate, 'MM')) = 1 THEN
                                                                                          12
                                                                                      ELSE
                                                                                          to_number(to_char(sysdate, 'MM')) - 1
                                                                                  END
                                        )                                      AS fecha_corte_anterior,
                                        CASE
                                            WHEN to_date(sysdate, 'dd/mm/yyyy') <= to_date(a.tcic_fechacorte, 'dd/mm/yyyy') THEN
                                                (
                                                    SELECT
                                                        to_char(tcic_proximopago, 'dd/mm/yyyy')
                                                    FROM
                                                        coopcrea.tc_ciclo_facturacion
                                                    WHERE
                                                            tcic_aniocierre = CASE
                                                                                  WHEN to_number(to_char(sysdate, 'MM')) = 1 THEN
                                                                                      to_char(to_number(to_char(sysdate, 'YYYY')) - 1)
                                                                                  ELSE
                                                                                      to_char(sysdate, 'YYYY')
                                                                              END
                                                        AND to_number(tcic_mescierre) = CASE
                                                                                            WHEN to_number(to_char(sysdate, 'MM')) = 1 THEN
                                                                                                12
                                                                                            ELSE
                                                                                                to_number(to_char(sysdate, 'MM')) - 1
                                                                                        END
                                                )
                                            ELSE
                                                to_char(tcic_proximopago, 'dd/mm/yyyy')
                                        END                                    AS fecha_pago
                                    FROM
                                        coopcrea.tc_ciclo_facturacion a
                                    WHERE
                                            a.tcic_aniocierre = to_char(sysdate, 'YYYY')
                                        AND to_number(a.tcic_mescierre) = to_number(to_char(sysdate, 'MM'))";

            var datosConexionBD = DatosConexionBD;
            OracleParameter[] parameters = new OracleParameter[] { };
            clsProcedimientosCommons commons = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsFechas = commons.EjecutarSql(sqlFechaPago, null, out sError);

            if (!String.IsNullOrEmpty(sError))
            {
                sError = "Error ejecución SQL: " + sError;
                return false;
            }

            if (dsFechas.Tables[0].Rows.Count == 0)
            {
                sError = "No existe parametrizado la fecha de pago";
                return false;
            }

            DateTime fpago = DateTime.Parse(dsFechas.Tables[0].Rows[0]["FECHA_PAGO"].ToString());
            //DateTime fpago = DateTime.Parse("15/11/2024"); //Pruebas

            //--Consulta saldos de la tarjeta
            sError = String.Empty;
            var recursosTC = new RecursosTarjetasCredito();
            var saldosTC = recursosTC.ConsultaSaldosTC(codigoSocio, "");

            if (saldosTC.sRespuesta.CodigoError != "0")
            {
                sError = saldosTC.sRespuesta.DescripcionError;
                return false;
            }

            sError = String.Empty;
            //DateTime now = new DateTime(2024, 12, 06);//Solo para pruebas
            //if (now >= fpago) //Solo para pruebas
            if (DateTime.Now >= fpago)
            {
                double montoMinimo;
                string saldoMinimoString = saldosTC.sPayload.saldoMinimo.Replace(",", "");
                //string saldoMinimoString = "1050,80"; //--Pruebas

                if (Double.TryParse(saldoMinimoString, NumberStyles.Any, new CultureInfo("es-MX"), out montoMinimo))
                //if (true)
                {
                    if (montoMinimo > 0)
                    {
                        valorMinimo = montoMinimo;
                        log.Info(String.Format(">>>> SOCIO: {0}. VALIDACION AVANCES, FACTUAL >= A LA FPAGO. TIENE MONTO MINIMO ${1} \n", codigoSocio, montoMinimo));
                        return true;
                    }
                }
                else
                {
                    sError = "El valor de saldoMinimo no es válido.";
                    return false;
                }
            }
            else
            {
                log.Info(String.Format(">>>> SOCIO: {0}. VALIDACION AVANCES, FACTUAL ES MENOR A LA FPAGO \n", codigoSocio));
                return false;
            }
        }
        catch (Exception ex)
        {
            sError += ex.ToString();
        }

        return false;
    }
}