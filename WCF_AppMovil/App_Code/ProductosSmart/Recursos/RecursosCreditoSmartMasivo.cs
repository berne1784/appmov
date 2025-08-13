using CapaConsultas.Modelos;
using CapaDatos;
using CapaDatosDocumentos;
using CapaDeDatosCommons;
using CapaDeDatosCredito;
using CapaDeDatosCredito.Modelos;
using CapaDeDatosFacilito;
using CapaModelo;
using CapaProductosSmart;
using CapaProductosSmart.Modelos;
using CapaSeguridadesAPI;
using CapaWebServicesEQUIFAX;
using log4net;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.EnterpriseServices.Internal;
using System.IO;
using System.Threading;

public class RecursosCreditoSmartMasivo : RecursosBaseService
{
    public RecursosCreditoSmartMasivo() : base() 
    {
        
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    //***************************Conexion************************************    
    string[] datosConexionBD = new string[3];
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public clsRespuestasJSON ProcesarDatosFinal()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };
        try
        {
            string sPVErrorCon, sErrorCon;
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ConsultaDatosCreditosPreAprobado(out sErrorCon, out sPVErrorCon);

            if (sPVErrorCon.Length == 0)
            {
                if (sErrorCon.Length == 0)
                {
                    var datoscreditossocios = new List<SocioCreditoPreAprobado>();
                    log.Error("Numero de socios a procesar: " + ds.Tables[0].Rows.Count.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            datoscreditossocios.Add(new SocioCreditoPreAprobado
                            {
                                codigoSocio = ds.Tables[0].Rows[i]["codigo_socio"].ToString(),
                                cedulaSocio = ds.Tables[0].Rows[i]["identificacion"].ToString(),
                                codigoAgencia = ds.Tables[0].Rows[i]["codigo_agencia"].ToString(),
                                nombreAgencia = ds.Tables[0].Rows[i]["AGENCIA_SOCIO"].ToString(),
                                nombreSocio = ds.Tables[0].Rows[i]["SOCIO"].ToString()
                            });
                        }
                    }
                    log.Error("Numero de socios a indexados: " + datoscreditossocios.Count.ToString());
                    //   return respuesta;
                    return this.GenerarLotesProcesamiento(datoscreditossocios);
                }
                else
                {
                    log.Error("Error al consultar conexión Datos Socios preaprobados Exception: " + sErrorCon);
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sErrorCon;
                }
            }
            else
            {
                log.Error("Error al consultar Datos Socios preaprobados Exception: " + sPVErrorCon);
                respuesta.CodigoError = "2";
                respuesta.DescripcionError = sPVErrorCon;
            }
            return respuesta;
        }
        catch (Exception ex)
        {
            log.Error("Error Masivo Exception: " + ex.Message);
            respuesta.CodigoError = "3";
            respuesta.DescripcionError = ex.Message ;
            return respuesta;
        }
        
    }

    public clsRespuestasJSON GenerarLotesProcesamiento(List<SocioCreditoPreAprobado> creditosSociosPreaprobados)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };

        var a =  creditosSociosPreaprobados.Count;
        bool condicion = true;
        int loteIncio = 0;
        int loteFin = 500;
        int contarLote = 0;
        log.Error("Inicio procesamiento de Lotes");
        while (condicion)
        {   
            var lote = new List<SocioCreditoPreAprobado>();
            if (loteFin > a)
            {
                loteFin = a;
                condicion = false;
            }
            for (int i = loteIncio; i < loteFin; i++)
            {
                lote.Add(creditosSociosPreaprobados[i]);
            }
            loteIncio = loteFin;
            loteFin = loteFin + 500;
            contarLote++;
            //Envio a procesar lote, no interrumpe el flujo y no espera respuesta
            log.Error("Inicio Lote #" + contarLote.ToString());
            Thread thread = new Thread(() => ProcesarDatos(lote));
            thread.Start();
        }

        return respuesta;
    }
        


    public clsRespuestasJSON ProcesarDatos(List<SocioCreditoPreAprobado> lote)
    {
        decimal tasaint = Convert.ToDecimal("15,2");

        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };

        ModeloRecursosMasivoCS modeloMasivo = new ModeloRecursosMasivoCS();

        log.Error("Procesar Datos por Lote ");

        for (int i = 0; i < lote.Count; i++)
        {
           
            modeloMasivo.codigoSocio = lote[i].codigoSocio;
            modeloMasivo.cedulaSocio = lote[i].cedulaSocio;
            modeloMasivo.codigoAgencia = lote[i].codigoAgencia;
            modeloMasivo.nombreAgencia = lote[i].nombreAgencia;
            modeloMasivo.nombreSocio = lote[i].nombreSocio;

            // Proceso
            log.Error("Inicio socio: " + modeloMasivo.cedulaSocio + " - Registro # " + (i+1).ToString());
            // PASO 0 Certificados de aportacion
            RespInformacion paso0 = this.CumpleCertificados(Convert.ToInt64(modeloMasivo.codigoSocio));
            if (paso0.codigo == "0")
            {
                modeloMasivo.CertificadosAportacion = paso0.descripcion;

                // PASO 1
                RespInformacion paso1 = this.ObtenerInfoPersonal(modeloMasivo.codigoSocio);
                // Boolean paso1 = this.ObtenerInfoPersonal(modeloMasivo.codigoSocio);
                if (paso1.codigo == "0")
                {
                    modeloMasivo.InformacionSocio = paso1.descripcion;

                    // PASO 2
                    RespScoreEquifaxMasico scoreEquifax = this.ConsultarScoreEquifaxWS(Convert.ToInt64(modeloMasivo.codigoSocio), modeloMasivo.cedulaSocio, tasaint);
                    if (scoreEquifax.codigo == "0")
                    {
                        modeloMasivo.ConsultaEquifax = "OK";
                        modeloMasivo.scoreEquifaxTics = scoreEquifax.score;
                        modeloMasivo.segentacionEquifaxTics = scoreEquifax.segmentacion;

                        // PASO 3
                        RespInformacion paso3 = this.ObtenerInfoContacto(modeloMasivo.codigoSocio);
                        if (paso3.codigo == "0")
                        {
                            modeloMasivo.InformacionContacto = paso3.descripcion;

                            // PASO 4
                            RespInformacion paso4 = this.ObtenerTrabajoActual(modeloMasivo.codigoSocio);

                            if (paso4.codigo == "0")
                            {
                                modeloMasivo.TrabajoActual = paso4.descripcion;

                                // PASO 5
                                clsRespuestasJSON paso5 = this.EjecutarAnalisisDatosSocio(modeloMasivo.cedulaSocio);
                                modeloMasivo.AnalisisModeloSocio = paso5.DescripcionError;

                                // PASO 6
                                RespDatosProductoSocioCredito paso6 = this.ObtenerDatosProductoSocio(Convert.ToInt64(modeloMasivo.codigoSocio));
                                if (paso6.codigo == "0")
                                {
                                    modeloMasivo.DatosProductoSocio = paso6.descripcion;
                                    DatosProductoSocioCredito datosCredirto = paso6.datosProductoSocio;
                                    modeloMasivo.MontoMinimo = datosCredirto.MontoMinimo;
                                    modeloMasivo.MontoMaximo = datosCredirto.MontoMaximo;
                                    modeloMasivo.PlazoMesesMaximo = datosCredirto.PlazoMesesMaximo;
                                    modeloMasivo.TasaInteres = datosCredirto.TasaInteres;
                                    modeloMasivo.CapacidadPago = datosCredirto.CapacidadPago;
                                    modeloMasivo.CapacidadEndeudamiento = datosCredirto.CapacidadEndeudamiento;
                                    modeloMasivo.EsAprobado = datosCredirto.EsAprobado;
                                    modeloMasivo.MensajeAnalisis = datosCredirto.MensajeAnalisis;

                                    if (Convert.ToDecimal(modeloMasivo.MontoMaximo) > 200)
                                    {
                                        // PASO 7
                                        RespVeredictoRequisitoCreditoSmart paso7 = this.ObtenerNewCumplimientoRequisitos(Convert.ToInt64(modeloMasivo.codigoSocio), modeloMasivo.cedulaSocio, modeloMasivo.MontoMaximo, modeloMasivo.PlazoMesesMaximo, modeloMasivo.TasaInteres);
                                        if (paso7.codigo == "0")
                                        {
                                            modeloMasivo.VeredictoCredito = "OK";
                                            modeloMasivo.CumpleRequisitos = paso7.CumpleRequisitos;
                                            modeloMasivo.MensajeNoCumple = paso7.MensajeNoCumple;
                                            modeloMasivo.DataVeredictos = paso7.DataVeredictos;

                                        }
                                        else // paso 7 Veredicto
                                        {
                                            modeloMasivo.VeredictoCredito = paso7.descripcion;
                                            log.Error("Consultar cumpliminento requisitos Socio (Veredicto): " + modeloMasivo.cedulaSocio + " - Error: " + paso7.descripcion);
                                        }
                                    } else
                                    {
                                        modeloMasivo.VeredictoCredito = "NO";
                                        modeloMasivo.CumpleRequisitos = false;
                                        modeloMasivo.MensajeNoCumple = "Monto maximo (" + modeloMasivo.MontoMaximo + ") menor al minimo";
                                        modeloMasivo.DataVeredictos = "";
                                        log.Error("Regla monto mínimo Socio: " + modeloMasivo.cedulaSocio + " - Error: " + modeloMasivo.MensajeNoCumple);
                                    }



                                }
                                else // if paso 6 EjecutarAnalisisDatosSocio
                                {
                                    modeloMasivo.DatosProductoSocio = paso6.descripcion;
                                    log.Error("Consultar reglas de monto (DatosProductoSocio): " + modeloMasivo.cedulaSocio + " - Error: " + paso6.descripcion);
                                }

                            }
                            else // if paso 4 ObtenerTrabajoActual
                            {
                                modeloMasivo.TrabajoActual = paso4.descripcion;
                                log.Error("Trabajo actual socio: " + modeloMasivo.cedulaSocio + " - Error: " + paso4.descripcion);
                            }
                        }
                        else // if paso 3 ObtenerInfoContacto
                        {
                            modeloMasivo.InformacionContacto = paso3.descripcion;
                            log.Error("Informacion Contacto socio: " + modeloMasivo.cedulaSocio + " - Error: " + paso3.descripcion);
                        }
                    }
                    else // if paso 2 scoreEquifax
                    {
                        modeloMasivo.ConsultaEquifax = scoreEquifax.descripcion;
                        log.Error("Score equifax socio: " + modeloMasivo.cedulaSocio + " - Error: " + scoreEquifax.descripcion);
                    }
                }
                else // if paso 1 Informacion Socio
                {
                    modeloMasivo.InformacionSocio = paso1.descripcion;
                    log.Error("Información Personal socio: " + modeloMasivo.cedulaSocio + " - Error: " + paso1.descripcion);

                }
            }
            else // if paso 0 cretificados de aportacion
            {
                modeloMasivo.CertificadosAportacion = paso0.descripcion;
                log.Error("Cert. aportación Socio: " + modeloMasivo.cedulaSocio + " - Error: " + paso0.descripcion);
            }
            this.guardarRegistroFlujoCreditoSmartSocio(modeloMasivo);
            
            // gurardar procesamiento
        }// fin for
        log.Error("Fin Lote");
        return respuesta;
    }

    //PASO 0 - Valida certificados de aportacion
    public RespInformacion CumpleCertificados(long codigoSocio)
    {
        RespInformacion resp = new RespInformacion();
        resp.codigo = "0";
        resp.descripcion = "Cumple con Certificados de Aportacion";
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool cumple = lineaCredito.CumpleCondicionCertificadosAport(codigoSocio, out sPVError, out sMensajeError, out sError);
            if (!cumple)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    sMensajeError = "[sError] No se pudo verificar la condicion de certificados de aportacion. Por favor comunicarse con un asesor.";
                    resp.codigo = "1";
                    resp.descripcion = sMensajeError;
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    sMensajeError = "No se pudo verificar la condicion de certificados de aportacion";
                    resp.codigo = "1";
                    resp.descripcion = sMensajeError;
                }
            }
            return resp;
        }
        catch (Exception e)
        {
            log.Error("CumpleCertificados Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }

    }


         
    // PASO 1 - Obtener informacion de Socio: Service.cs
    //  public InfoPersonalJSON ObtenerInfoPersonal(string sCodigoSocio)
    public RespInformacion ObtenerInfoPersonal(string sCodigoSocio)
    {
        RespInformacion resp = new RespInformacion();
        resp.codigo = "ERROR";
        resp.descripcion = "No procesa informacion Personal Socio";
        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    resp.codigo = "0";
                    resp.descripcion = "OK";
                }
            } else
            {
                resp.codigo = "ERROR";
                resp.descripcion = sError;
            }
            return resp;
        }
        catch (Exception e)
        {
            log.Error("ObtenerInfoPersonal Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }
    }

    // PASO 2
    public RespScoreEquifaxMasico ConsultarScoreEquifaxTAB (long codigoSocio, string cedulaSocio, decimal tasaint)
    {
        RespScoreEquifaxMasico resp = new RespScoreEquifaxMasico();
        resp.codigo = "ERROR";
        resp.descripcion = "Error consulta tablas Equifax";
        try
        {
            var recursos = new RecursosCreditoSmart(null);
            var iScore = 0;
            var sSegmentacion = "";

            var recursosEquifax = new RecursosEquifax();
            iScore = recursosEquifax.ObtenerScoreDeudorTablas(codigoSocio, 5000, out sSegmentacion);
            if (iScore == -1)
            {
                resp.codigo = "1";
                resp.segmentacion = "0";
                resp.score = "0";
                resp.descripcion = "[Tablas] Error al consultar score del socio.";
                return resp;
            }
            else
            {
                resp.codigo = "0";
                resp.segmentacion = sSegmentacion;
                resp.score = Convert.ToString(iScore);
                resp.descripcion = "[Tablas] Consultar score del socio.";
                return resp;
            }
        }
        catch (Exception ex)
        {
            log.Error("ConsultarScoreEquifaxTAB Exception: " + ex.Message);
            resp.codigo = "2";
            resp.descripcion = "[Exception] Consulta tablas equifax.";
            return resp;
        }
    }

    public RespScoreEquifaxMasico ConsultarScoreEquifaxWS(long codigoSocio, string cedulaSocio, decimal tasaint)
    {
        RespScoreEquifaxMasico resp = new RespScoreEquifaxMasico();
        resp.codigo = "0";
        var recursos = new RecursosCreditoSmart(null);
        try
        {
            clsRespuestasJSON<DatosScoreCredito> respuesta = recursos.ConsultarScoreEquifax(codigoSocio, cedulaSocio, 61, 5000, 60, tasaint, "APP");
            resp.descripcion = respuesta.sRespuesta.DescripcionError;
            resp.codigo = respuesta.sRespuesta.CodigoError;
            if (respuesta.sRespuesta.CodigoError == "0")
            {
                resp.score = respuesta.sPayload.Score;
                resp.segmentacion = respuesta.sPayload.Segmentacion;
            }
            return resp;
        }
        catch (Exception e)
        {
            log.Error("ConsultarScoreEquifaxWS Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }
    }

    // PASO 3 Obtenert informacion de contacto de Socio  Service.cs
    // public InfoContactoJSON ObtenerInfoContacto(string sCodigoSocio) 
    public RespInformacion ObtenerInfoContacto(string sCodigoSocio)
    {
        RespInformacion resp = new RespInformacion();
        resp.codigo = "ERROR";
        resp.descripcion = "No procesa informacion de Contacto Socio";
        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    resp.codigo = "0";
                    resp.descripcion = "OK";
                }
            } else
            {
                resp.codigo = "ERROR";
                resp.descripcion = sError;
            }
            return resp;
        }
        catch (Exception e)
        {
            log.Error("ObtenerInfoContacto Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }
    }

    // PASO 4 trabajo Actula
    // public InfoTrabajoActualJSON ObtenerTrabajoActual(string sCodigoSocio)
    public RespInformacion ObtenerTrabajoActual(string sCodigoSocio)
    {

        RespInformacion resp = new RespInformacion();
        resp.codigo = "ERROR";
        resp.descripcion = "No procesa informacion de Trabajo Actual Socio";
        try
        {
            Conexion();
            clsLineaCredito _lineacredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _lineacredito.CargarInfoSocio(sCodigoSocio, "1", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    resp.codigo = "0";
                    resp.descripcion = "OK";
                }
            }
            else
            {
                resp.codigo = "ERROR";
                resp.descripcion = sError;
            }
            return resp;
        }
        catch (Exception e)
        {
            log.Error("ObtenerTrabajoActual Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }
    }

    // PASO 5 
    //  public clsRespuestasJSON ejecutarAnalisisDatosSocio(string codigoSocio, string cedulaSocio)
    public clsRespuestasJSON EjecutarAnalisisDatosSocio(string cedulaSocio)
    {
        var recursos = new RecursosCreditoSmart(null);
        return recursos.ejecutarAnalisisDatosSocio(cedulaSocio);
    }

    // PASO 6 Datos de condiciones producto socio
    // public clsRespuestasJSON<DatosProductoSocioCredito> ObtenerDatosProductoSocio(int codigoProducto, long codigoSocio, int tipoCredito)
    // No llamar a datosPlazoMaximo
    public RespDatosProductoSocioCredito ObtenerDatosProductoSocio(long codigoSocio)
    {
        RespDatosProductoSocioCredito resp = new RespDatosProductoSocioCredito();
        resp.codigo = "0";
        resp.descripcion = "OK";

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosProducto = credSmart.ObtenerDatosProductoSocio(61, codigoSocio, 1, out sPVError, out sError);
            if (sError.Length != 0)
            {
                resp.codigo = "1";
                resp.descripcion = sError;
            }
            if (sPVError.Length != 0)
            {
                resp.codigo = "2";
                resp.descripcion = sPVError;
            }
            if (datosProducto == null)
            {
                resp.codigo = "3";
                resp.descripcion = "No se pudieron obtener los datos del producto Credito Smart.";
            }
            resp.datosProductoSocio = datosProducto;
            return resp;
        } catch (Exception e)
        {
            log.Error("ObtenerDatosProductoSocio Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }

       
    }

    // PASO 7 Ejecuta Veredictos
    // public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
    public RespVeredictoRequisitoCreditoSmart ObtenerNewCumplimientoRequisitos(long codigoSocio, string cedulaSocio, 
        decimal montoSolicitado, int plazoMeses, decimal tasaInteres)
    {
        RespVeredictoRequisitoCreditoSmart resp = new RespVeredictoRequisitoCreditoSmart();
        var recursos = new RecursosCreditoSmart(null);

        try
        {
            clsRespuestasJSON<VeredictoRequisitoCreditoSmart> veredicto = recursos.ObtenerNewCumplimientoRequisitos2(codigoSocio, cedulaSocio, 61, 1, "0","0", montoSolicitado, plazoMeses, tasaInteres, "APP");

            RequisitoCreditoSmart[] v1 = veredicto.sPayload.Requisitos.ToArray();

            if (veredicto.sRespuesta.CodigoError == "0")
            {
                resp.codigo = "0";
                resp.descripcion = "OK";
                resp.CumpleRequisitos = veredicto.sPayload.CumpleRequisitos;
                resp.MensajeNoCumple = veredicto.sPayload.MensajeNoCumple;
                var data = "";
                for (int i = 0; i < v1.Length; i++)
                {
                    data = data + v1[i].Descripcion.ToString() + " - " + v1[i].Cumple.ToString() + " | ";
                }
                resp.DataVeredictos = data;
            }
            else
            {
                resp.codigo = "ERROR";
                resp.descripcion = veredicto.sRespuesta.DescripcionError;
            }
            return resp;

        } catch (Exception e)
        {
            log.Error("ObtenerNewCumplimientoRequisitos Exception: " + e.Message);
            resp.codigo = "ERROR";
            resp.descripcion = "Error Exception";
            return resp;
        }

       
    }


    // Proceso para registrar resultado de masicvo
    public bool guardarRegistroFlujoCreditoSmartSocio(ModeloRecursosMasivoCS registarMasivo)
    {
        try
        {
            string sPVErrorMAsivo, sErrorMasivo;
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean ds = ps.GuardarCreditoSamrtMasivoFlujoSocio(registarMasivo.codigoSocio, registarMasivo.cedulaSocio, registarMasivo.codigoAgencia, registarMasivo.nombreAgencia,
                registarMasivo.nombreSocio, registarMasivo.CertificadosAportacion, registarMasivo.InformacionSocio, registarMasivo.ConsultaEquifax, registarMasivo.scoreEquifaxTics,
                registarMasivo.segentacionEquifaxTics, registarMasivo.InformacionContacto, registarMasivo.TrabajoActual, registarMasivo.AnalisisModeloSocio,
                registarMasivo.DatosProductoSocio, Convert.ToString(registarMasivo.MontoMinimo), Convert.ToString(registarMasivo.MontoMaximo), Convert.ToString(registarMasivo.PlazoMesesMaximo), Convert.ToString(registarMasivo.TasaInteres),
                Convert.ToString(registarMasivo.CapacidadPago), Convert.ToString(registarMasivo.CapacidadEndeudamiento), registarMasivo.EsAprobado, registarMasivo.MensajeAnalisis, registarMasivo.VeredictoCredito,
                Convert.ToString(registarMasivo.CumpleRequisitos), registarMasivo.MensajeNoCumple, registarMasivo.DataVeredictos, out sPVErrorMAsivo, out sErrorMasivo);
            if (sPVErrorMAsivo.Length == 0)
            {
                if (sErrorMasivo.Length == 0)
                {
                    if (ds) //Grabo la auditoria
                    {
                        log.Error("guardarRegistroFlujoCreditoSmartSocio exitoso socio: " + registarMasivo.cedulaSocio);
                    }
                    else
                    {
                        log.Error("guardarRegistroFlujoCreditoSmartSocio no realizado socio: " + registarMasivo.cedulaSocio);
                    }
                }
                else
                {
                    log.Error("guardarRegistroFlujoCreditoSmartSocio error al guardar resultado socio: " + registarMasivo.cedulaSocio + " - Error: " + sErrorMasivo);
                }
            }
            else
            {
                log.Error("guardarRegistroFlujoCreditoSmartSocio parametro Exception socio: " + registarMasivo.cedulaSocio + " - Error: " + sPVErrorMAsivo);
            }
        }
        catch (Exception e)
        {
            log.Error("guardarRegistroFlujoCreditoSmartSocio Exception: " + e.Message);
        }
       
        return true;

    }

    public clsRespuestasJSON DatosMasivoCreditoSmart(string fecha)
    {
        string sPVError, sError, mensajeError;

        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        try
        {
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.DatosMasivoCreditoSmart(fecha, out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {

                    String Exq1 = ds.Tables[0].Rows[0]["ln_total_equifax1"].ToString();
                    String Exq2 = ds.Tables[0].Rows[0]["ln_total_equifax2"].ToString();
                    String Tab = ds.Tables[0].Rows[0]["ln_total_tabla"].ToString();
                    String Aud = ds.Tables[0].Rows[0]["ln_total_proces"].ToString();

                    String resptxt = "Exq1: " + Exq1 + " - Exq2: " + Exq2 + " - Tab: " + Tab + " - Aud: " + Aud;

                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = resptxt;

                    //Respuestas
                    return sRespuesta;
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "Sin datos";
                    return sRespuesta;
                }
            }
            else
            {
                if (sError.Length > 0)
                {

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sError;
                    return sRespuesta;
                }

                if (sPVError.Length > 0)
                {

                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = sPVError;
                    return sRespuesta;
                }
            }
            return sRespuesta;
        }
        catch (Exception ex)
        {

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = ex.Message;

            return sRespuesta;
        }
    }
}
