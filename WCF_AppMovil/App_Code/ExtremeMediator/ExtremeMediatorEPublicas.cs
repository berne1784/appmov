using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
using CapaDeDatosExtremeMediator.Modelos.Citycom;
using CapaModelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

/// <summary>
/// Descripción breve de ExtremeMediatorEtapa
/// </summary>
public class ExtremeMediatorEPublicas : IExtremeMediatorEPublicas
{

    clsRespuestasJSON<List<DeudasEtapa>> IExtremeMediatorEPublicas.ConsultaPagosEtapa(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        clsRespuestasJSON<List<DeudasEtapa>> respt = new clsRespuestasJSON<List<DeudasEtapa>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string MsgErr, MappedRespCode, Respuesta = "", RetCode;
        clsConsultaWSem cls = new clsConsultaWSem();
        cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
        respt.sRespuesta.CodigoError = MappedRespCode;
        respt.sRespuesta.TipoError = "";
        respt.sRespuesta.DescripcionError = MsgErr;

        if (Respuesta.Length != 0)
        {
            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);
            List<DeudasEtapa> resp = JsonConvert.DeserializeObject<List<DeudasEtapa>>(res);
            respt.sRespuesta.CodigoError = "OK";
            respt.sPayload = resp;
        }
        return respt;
    }

    clsRespuestasJSON<RespuestaPago> IExtremeMediatorEPublicas.GuardarPagosEtapa(string codigoEntidad, string codigoSocio, string cedulaSocio,
       string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio, string identificacionContribuyente,
       string nombreContribuyente, string telefonoContribuyente, string emailContribuyente, string totalRubros, string valorComision, string totalPagar,
       string idDispositivo, string numeroCuentaNC, List<Rubros> rubros)
    {
        clsRespuestasJSON<RespuestaPago> respt = new clsRespuestasJSON<RespuestaPago>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
            lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC;
        DataPago dataPago = new DataPago();
        dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
            out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
            out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
            out sMensajeErrorDC, out sEtiquetaDC);
        // Obtiene datos para secuencia 
        string sMensajeErrorSec, sEtiquetaSec;
        // obtener identificacionEmpresaNC para empresa NC
        dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
        // secuencial para reverso
        dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

        if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
        {
            string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;

            dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                       nombreSocio, identificacionContribuyente, nombreContribuyente,
                                       telefonoContribuyente, emailContribuyente, totalRubros,
                                       valorComision, totalPagar, idDispositivo, rubros,
                                       //Datos Cuenta
                                       lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                       lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                       lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,

                                       //Secuencia
                                       secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10101", "",

                                       // Respuesta
                                       out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                       );

            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);

            List<RespuestaPagoEtapa> resp = JsonConvert.DeserializeObject<List<RespuestaPagoEtapa>>(res);

            respt.sRespuesta.TipoError = resp[0].codigoEstado;
            respt.sRespuesta.DescripcionError = resp[0].estadoSolicitud;

            if (RespCode == "0" && resp[0].codigoEstado.Equals("PAG"))
            {
                dataPago.generaAuditoriaPuntos("ETAPA_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                dataPago.sendMailPagos(mailsocio, "ETAPA EP", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                         nombreContribuyente, identificacionContribuyente, rubros[0].descripcion.ToString(), rubros[0].DeudaId.ToString());

                respt.sRespuesta.CodigoError = "OK";
                respt.sRespuesta.TipoError = "PAGO EXITOSO";
                respt.sRespuesta.DescripcionError = "El Pago se realizo exitosamente.";
                RespuestaPago respuestaPago = new RespuestaPago();
                respuestaPago.Transaccion = secuenciaPago;
                respuestaPago.Mensaje = MappedRespCode;
                respuestaPago.Comprobante = RespCode;
                respt.sPayload = respuestaPago;
            }
            else
                respt.sRespuesta.CodigoError = "ERROR";
        }
        return respt;
    }

    clsRespuestasJSON<List<RespuestaConsultaCisnergia>> IExtremeMediatorEPublicas.ConsultaPagosCisnergia(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        clsRespuestasJSON<List<RespuestaConsultaCisnergia>> respt = new clsRespuestasJSON<List<RespuestaConsultaCisnergia>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string MsgErr, MappedRespCode, Respuesta = "", mensajeError, sParametros, RetCode;
        clsConsultaWSem cls = new clsConsultaWSem();

        DataConsulta dataConsulta = new DataConsulta();
        dataConsulta.ObtenertramaCisnergia(out mensajeError, out sParametros);

        cls.consultaPago(terminal, codTransaccion, tipoServicio, sParametros, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
        respt.sRespuesta.CodigoError = RetCode;
        respt.sRespuesta.TipoError = "";
        respt.sRespuesta.DescripcionError = MsgErr;

        if (Respuesta.Length != 0)
        {
            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);
            List<RespuestaConsultaCisnergia> resp = JsonConvert.DeserializeObject<List<RespuestaConsultaCisnergia>>(res);
            // respt.sRespuesta.CodigoError = "OK";
            respt.sPayload = resp;
        }
        return respt;
    }

    clsRespuestasJSON<RespuestaFecha> IExtremeMediatorEPublicas.ConsultaFechaCisnergia(string fechaActual)
    {
        clsRespuestasJSON<RespuestaFecha> respt = new clsRespuestasJSON<RespuestaFecha>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string fechaSistema, mensajeError;
        DataConsulta dataConsulta = new DataConsulta();
        dataConsulta.obtenerFechaSistema(fechaActual, out fechaSistema, out mensajeError);
        if (mensajeError == "")
        {
            RespuestaFecha fechaSys = new RespuestaFecha();
            fechaSys.fechaSistema = fechaSistema;
            respt.sPayload = fechaSys;
        }

        return respt;
    }
    clsRespuestasJSON<RespuestaPago> IExtremeMediatorEPublicas.GuardarPagosCisnergia(string codigoEntidad, string codigoSocio, string cedulaSocio,
       string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio, string identificacionContribuyente,
       string nombreContribuyente, string telefonoContribuyente, string emailContribuyente, string totalRubros, string valorComision, string totalPagar,
       string idDispositivo, string numeroCuentaNC, List<Rubros> rubros)
    {
        clsRespuestasJSON<RespuestaPago> respt = new clsRespuestasJSON<RespuestaPago>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
            lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC,
            mensajeError, sParametros;
        DataPago dataPago = new DataPago();
        dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
            out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
            out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
            out sMensajeErrorDC, out sEtiquetaDC);
        // Obtiene datos para secuencia 
        string sMensajeErrorSec, sEtiquetaSec;
        // obtener identificacionEmpresaNC para empresa NC
        dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
        // secuencial para reverso
        dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

        DataConsulta dataConsulta = new DataConsulta();
        dataConsulta.ObtenertramaCisnergia(out mensajeError, out sParametros);

        if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
        {
            string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;

            dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                       nombreSocio, identificacionContribuyente, nombreContribuyente,
                                       telefonoContribuyente, emailContribuyente, totalRubros,
                                       valorComision, totalPagar, idDispositivo, rubros,
                                       //Datos Cuenta
                                       lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                       lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                       lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,

                                       //Secuencia
                                       secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10301", sParametros,

                                       // Respuesta
                                       out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                       );

            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);

            List<RespuestaConsultaCisnergia> resp = JsonConvert.DeserializeObject<List<RespuestaConsultaCisnergia>>(res);

            respt.sRespuesta.TipoError = RespuestaReverso;
            respt.sRespuesta.DescripcionError = RespCode;

            if (RespCode == "0")
            {

                dataPago.generaAuditoriaPuntos("LOJA_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                dataPago.sendMailPagos(mailsocio, "Empresa Eléctrica Regional Del Sur S.A", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                         nombreContribuyente, identificacionContribuyente, rubros[0].descripcion.ToString(), rubros[0].DeudaId.ToString());
                respt.sRespuesta.CodigoError = "OK";
                respt.sRespuesta.TipoError = "PAGO EXITOSO";
                respt.sRespuesta.DescripcionError = "El Pago se realizo exitosamente.";
                RespuestaPago respuestaPago = new RespuestaPago();
                respuestaPago.Transaccion = secuenciaPago;
                respuestaPago.Mensaje = MappedRespCode;
                respuestaPago.Comprobante = RespCode;
                respt.sPayload = respuestaPago;
            }
            else
                respt.sRespuesta.CodigoError = "ERROR";
        }
        return respt;
    }


    //Metohd a implmentation for get parameter from Extreme Mediator to Tranvia
    clsRespuestasJSON<RespuestaConsultaTranvia> IExtremeMediatorEPublicas.consultaParametrosTranvia(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        clsRespuestasJSON<RespuestaConsultaTranvia> respt = new clsRespuestasJSON<RespuestaConsultaTranvia>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string MsgErr = "";
        string MappedRespCode = "";
        string Respuesta = "";
        string RetCode = "";
        clsConsultaWSem cls = new clsConsultaWSem();
        cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
        log.Info("RESP_ TRANVIA===> |CODIGO_SOCIO: " + codSocio + " |RETCODE: " + RetCode + " |MSGERR: " + MsgErr + " |MAPPEDRESPCODE: " + MappedRespCode + " |RESPUESTA: " + Respuesta + "\n");
        respt.sRespuesta.CodigoError = MappedRespCode;
        respt.sRespuesta.TipoError = "";
        respt.sRespuesta.DescripcionError = MsgErr;

        if (Respuesta.Length != 0)
        {
            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);
            res = res.Replace("\"{\\", "{");
            res = res.Replace("]}\"", "]}");
            res = res.Replace("}\"", "}");
            res = res.Replace("\\", "");
            log.Info("JSON_PARAMS_TRANVIA: " + res + "\n");
            RespuestaConsultaTranvia resp = JsonConvert.DeserializeObject<RespuestaConsultaTranvia>(res);
            respt.sPayload = resp;
        }
        return respt;
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    clsRespuestasJSON<RespuestaPagoTranvia> IExtremeMediatorEPublicas.pagoTranvia(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros, string totalTickets, string tarifas)
    {
        clsRespuestasJSON<RespuestaPagoTranvia> respt = new clsRespuestasJSON<RespuestaPagoTranvia>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
            lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC;
        DataPago dataPago = new DataPago();
        dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
            out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
            out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
            out sMensajeErrorDC, out sEtiquetaDC);
        // Obtiene datos para secuencia 
        string sMensajeErrorSec, sEtiquetaSec, secuencia;
        string res = "";
        string sMensajeError = "", sPVError = "", sError = "";
        //  dataPago.getSecuencia("TRANVIA", out secuencia, out sMensajeErrorSec, out sEtiquetaSec);
        // obtener identificacionEmpresaNC para empresa NC
        dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
        // secuencial para reverso
        dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

        if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
        {
            string Respuesta = "", MappedRespCode = "", RespCode = "", RespuestaReverso = "", secuenciaPago = "", RespuestaReverso2 = "";
            numeroCuentaNC = "3310023";

            // Comprobamos las fechas que esten dºentro del rango de boletos gratis (Dias promocion)
            string format = "yyyy-MM-dd";
            DateTime dateActual = DateTime.Parse(DateTime.Now.ToString(format));

            DateTime dateFecha1 = DateTime.Parse(rubros[0].fecha.ToString());
            dateFecha1 = DateTime.Parse(dateFecha1.ToString(format));

            DateTime PromoV = DateTime.Parse("26/05/2023");
            PromoV = DateTime.Parse(PromoV.ToString(format));

            DateTime PromoS = DateTime.Parse("28/05/2023");
            PromoS = DateTime.Parse(PromoS.ToString(format));

            int fechasresultado = DateTime.Compare(dateActual, PromoV);
            fechasresultado = fechasresultado + DateTime.Compare(dateActual, PromoS); // --> Minimo debe dar 1
            fechasresultado = fechasresultado + DateTime.Compare(dateFecha1, PromoV);
            fechasresultado = fechasresultado + DateTime.Compare(dateFecha1, PromoS); // --> Minimo debe dar 2

            DataConsulta dataConsulta4 = new DataConsulta();
            String boletosComprados = dataConsulta4.diasmaximocompaBoletosPromo(codigoSocio);
            // pasar a int 

            decimal totalboletos = Convert.ToDecimal(boletosComprados) + Convert.ToDecimal(totalTickets);


            if (totalboletos <= 10)
            {
                if (fechasresultado == -2 || fechasresultado == 0)
                {
                    //Dias de promocion

                    //Consultamos si tiene alguna deuda
                    DataConsulta dataConsulta2 = new DataConsulta();
                    DataConsulta dataConsulta3 = new DataConsulta();
                    DataSet ds = dataConsulta2.DeudaSocio(codigoSocio);

                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        //relizamos update en el caso de tener deuda a la tabla de debito automatico en N
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            dataConsulta3.updateDeudaSocio(ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString(), "0");
                        }

                    }
                    try
                    {
                        dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                      nombreSocio, identificacionContribuyente, nombreContribuyente,
                                      telefonoContribuyente, emailContribuyente, totalRubros,
                                      valorComision, totalPagar, idDispositivo, rubros,
                                      //Datos Cuenta
                                      lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                      lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                      lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                      //Secuencia // cambiar para codigo de empresa
                                      secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10404", "",
                                      // Respuesta
                                      out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago);
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            //relizamos update en el caso de tener deuda a la tabla de debito automatico en N
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                dataConsulta3.updateDeudaSocio(ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString(), "1");
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            //relizamos update en el caso de tener deuda a la tabla de debito automatico en N
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                dataConsulta3.updateDeudaSocio(ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString(), "0");
                            }

                        }
                    }

                }
                else
                {
                    //Normal
                    dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                         nombreSocio, identificacionContribuyente, nombreContribuyente,
                                         telefonoContribuyente, emailContribuyente, totalRubros,
                                         valorComision, totalPagar, idDispositivo, rubros,
                                         //Datos Cuenta
                                         lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                         lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                         lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                         //Secuencia // cambiar para codigo de empresa
                                         secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10401", "",
                                         // Respuesta
                                         out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                         );
                }
            }
            else
            {
                //Normal
                dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                     nombreSocio, identificacionContribuyente, nombreContribuyente,
                                     telefonoContribuyente, emailContribuyente, totalRubros,
                                     valorComision, totalPagar, idDispositivo, rubros,
                                     //Datos Cuenta
                                     lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                     lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                     lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                     //Secuencia // cambiar para codigo de empresa
                                     secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10401", "",
                                     // Respuesta
                                     out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                     );
            }




            byte[] decbuff = Convert.FromBase64String(Respuesta);
            res = System.Text.Encoding.UTF8.GetString(decbuff);
            DataConsulta dataConsulta = new DataConsulta();

            log.Info("|SOCIO: " + codigoSocio + "|RESP_COMPRA_BOLETO_TRANVIA: " + Respuesta + "|RESP_CODE:" + RespCode + "|MAPPEDRESPCODE: " + MappedRespCode + "\n");
            respt.sRespuesta.CodigoError = "ERROR";
            respt.sRespuesta.TipoError = "INFORMAR APP";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de registrar el pago.";

            if (RespuestaReverso != "1")
            {
                if (RespCode == "0" && MappedRespCode == "0")
                {

                    try
                    {

                        // Cambio para 31/03/2023 autorizacion Ing
                        dataPago.generaAuditoriaPuntos("TRANVIA_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                        //Agregar a nuestra tabla de compras la compra del boleto

                        res = res.Replace("\"{\\", "{");
                        res = res.Replace("]}\"", "]}");
                        res = res.Replace("\\", "");
                        res = res.Replace("}\"", "}");
                        RespuestaConsultaPagoTranvia resp = JsonConvert.DeserializeObject<RespuestaConsultaPagoTranvia>(res);

                        dataConsulta.agregarpagoTranvia(rubros, tarifas, totalTickets, totalPagar, "1", res,
                                                       resp.data.fecha_hora_registro, resp.data.fecha_hora_inicio_vigencia, resp.data.fecha_hora_fin_vigencia, resp.data.trama_qr, resp.mensaje, codigoSocio, secuenciaPago, resp.data.Id_transaccion_municipio, resp.data.Id_transaccion_ifi, resp.data.Id_transaccion_municipio_ticket, out sPVError, out sError, out sMensajeError);

                        log.Info("C_RESPONSE TRANVIA ERROR AGREGAR PAGO TRANVOA| USUARIO: " + nombreSocio + " |CODIGO SOCIO: " + codigoSocio + " ERROR: " + RespCode + " |FECHA_HORA:" + System.DateTime.Now + "----" + sMensajeError);


                        if (sMensajeError != "")
                        {
                            //ROLLBACK
                            dataPago.ReversoPagoTranviaExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                        nombreSocio, identificacionContribuyente, nombreContribuyente,
                                        telefonoContribuyente, emailContribuyente, totalRubros,
                                        valorComision, totalPagar, idDispositivo, rubros,
                                        //Datos Cuenta
                                        lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                        lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                        lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                        //Secuencia // cambiar para codigo de empresa
                                        secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10402", "",
                                        // Respuesta
                                        out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso2, out secuenciaPago
                                        );
                            decbuff = Convert.FromBase64String(Respuesta);
                            res = System.Text.Encoding.UTF8.GetString(decbuff);
                            if (RespCode != "0")
                            {
                                dataConsulta.AuditoriaTranvia("TRANVIA", "104", "Codigo de Extreme: " + RespCode.ToString(), "dataPago.ReversoPagoTranviaExtreme REVERSO MANUAL", res, secuenciaPago);
                                dataPago.sendMailPagos("apuzhi@crea.fin.ec", "TRANVIA CUENCA - ERROR REVERSO", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                                             nombreContribuyente, identificacionContribuyente, rubros[0].descripcion, rubros[0].DeudaId);
                                respt.sRespuesta.CodigoError = "REVERSO";
                                respt.sRespuesta.TipoError = "REVERSO";
                                respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realizara la devolucion de su dinero dentro de 24 horas.";
                                log.Info("C_RESPONSE TRANVIA ERROR | USUARIO: " + nombreSocio + " |CODIGO SOCIO: " + codigoSocio + " ERROR: " + RespCode + ";" + res + " |FECHA_HORA:" + System.DateTime.Now);
                                return respt;

                            }
                            dataConsulta.AuditoriaTranvia("TRANVIA", "104", "Codigo de Extreme: agregarpagoTranvia", sMensajeError + ":" + sError, res, secuenciaPago);
                            respt.sRespuesta.CodigoError = "REVERSO";
                            respt.sRespuesta.TipoError = "REVERSO";
                            respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realiza reverso automatico.";
                            log.Info("C_RESPONSE TRANVIA ERROR | USUARIO: " + nombreSocio + " |CODIGO SOCIO: " + codigoSocio + " ERROR: " + RespCode + " |FECHA_HORA:" + System.DateTime.Now);
                            return respt;
                        }

                        //Envio corriente 

                        dataPago.sendMailPagos(mailsocio, "TRANVIA CUENCA", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                                    nombreContribuyente, identificacionContribuyente, "Se realizó la compra de " + totalTickets + " tickets.", secuenciaPago);
                        respt.sRespuesta.CodigoError = "OK";
                        respt.sRespuesta.TipoError = "PAGO EXITOSO";
                        respt.sRespuesta.DescripcionError = "El Pago se realizo exitosamente";
                        RespuestaPagoTranvia respuestaPago = new RespuestaPagoTranvia();
                        respuestaPago.Transaccion = secuenciaPago;
                        respuestaPago.Mensaje = MappedRespCode;
                        // Cambio normativo tranvia 31/05/2023
                        respuestaPago.msg_informativo = "Recordamos, el mal uso de la tarifa diferenciada y el no pago de la tarifa son sancionados con $135 dólares, según el art. 27 de la ordenanza.";
                        respuestaPago.Comprobante = resp;
                        respt.sPayload = respuestaPago;

                    }
                    catch
                    {
                        // AUI DEBO HACEr EL REVERSO
                        dataPago.ReversoPagoTranviaExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                        nombreSocio, identificacionContribuyente, nombreContribuyente,
                                        telefonoContribuyente, emailContribuyente, totalRubros,
                                        valorComision, totalPagar, idDispositivo, rubros,
                                        //Datos Cuenta
                                        lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                        lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                        lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                        //Secuencia // cambiar para codigo de empresa
                                        secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10402", "",
                                        // Respuesta
                                        out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso2, out secuenciaPago
                                        );
                        decbuff = Convert.FromBase64String(Respuesta);
                        res = System.Text.Encoding.UTF8.GetString(decbuff);
                        if (RespCode != "0")
                        {
                            dataConsulta.AuditoriaTranvia("TRANVIA", "104", "Codigo de Extreme: agregarpagoTranvia REVERSO MANUAL :" + RespCode.ToString(), sMensajeError + ":" + sError, res, secuenciaPago);
                            dataPago.sendMailPagos("apuzhi@crea.fin.ec", "TRANVIA CUENCA - ERROR REVERSO", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                                         nombreContribuyente, identificacionContribuyente, rubros[0].descripcion, rubros[0].DeudaId);
                            respt.sRespuesta.CodigoError = "REVERSO";
                            respt.sRespuesta.TipoError = "REVERSO";
                            respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realizara la devolucion de su dinero dentro de 24 horas.";
                            log.Info("C_RESPONSE TRANVIA ERROR | USUARIO: " + nombreSocio + " |CODIGO SOCIO: " + codigoSocio + " ERROR: " + RespCode + ";" + res + " |FECHA_HORA:" + System.DateTime.Now);
                            return respt;

                        }
                        dataConsulta.AuditoriaTranvia("TRANVIA", "104", "Codigo de Extreme: agregarpagoTranvia CATCH :" + RespCode.ToString(), sMensajeError + ":" + sError, res, secuenciaPago);
                        respt.sRespuesta.CodigoError = "REVERSO";
                        respt.sRespuesta.TipoError = "REVERSO";
                        respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realiza reverso automatico.";
                        log.Info("C_RESPONSE TRANVIA ERROR | USUARIO: " + nombreSocio + " |CODIGO SOCIO: " + codigoSocio + " ERROR: " + RespCode + " |FECHA_HORA:" + System.DateTime.Now);
                        return respt;

                    }
                }
            }
            else
            {
                dataConsulta.AuditoriaTranvia("TRANVIA", "104", "Codigo de Extreme: " + RespCode.ToString() + "dataPago.agregarpagoTranvia No IF", sMensajeError + ":" + sError, res, secuenciaPago);
                res = res.Replace("\"{\\", "{");
                res = res.Replace("]}\"", "]}");
                res = res.Replace("\\", "");
                res = res.Replace("}\"", "}");
                RespuestaConsultaPagoTranvia resp = JsonConvert.DeserializeObject<RespuestaConsultaPagoTranvia>(res);
                dataConsulta.agregarpagoTranvia(rubros, tarifas, totalTickets, totalPagar, "0", res,
                                                       resp.data.fecha_hora_registro, resp.data.fecha_hora_inicio_vigencia, resp.data.fecha_hora_fin_vigencia, resp.data.trama_qr, resp.mensaje, codigoSocio, secuenciaPago, resp.data.Id_transaccion_municipio, resp.data.Id_transaccion_ifi, resp.data.Id_transaccion_municipio_ticket, out sPVError, out sError, out sMensajeError);
                respt.sRespuesta.CodigoError = "REVERSO";
                respt.sRespuesta.TipoError = "REVERSO";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realiza reverso automatico.";
                log.Info("C_RESPONSE TRANVIA ERROR AGREGAR PAGO TRANVOA| USUARIO: " + nombreSocio + " |CODIGO SOCIO: " + codigoSocio + " ERROR: " + RespCode + " |FECHA_HORA:" + System.DateTime.Now + "----" + sMensajeError);
            }
        }
        return respt;
    }

    clsRespuestasJSON<RespuestaConsultaCitycom> IExtremeMediatorEPublicas.ConsultaPagosComunes(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        // clsRespuestasJSON<List<RespuestaConsultaCitycom>> respt = new clsRespuestasJSON<List<RespuestaConsultaCitycom>>
        clsRespuestasJSON<RespuestaConsultaCitycom> respt = new clsRespuestasJSON<RespuestaConsultaCitycom>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string MsgErr, MappedRespCode, Respuesta = "", RetCode;
        clsConsultaWSem cls = new clsConsultaWSem();
        cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
        respt.sRespuesta.CodigoError = MappedRespCode;
        respt.sRespuesta.TipoError = "";
        respt.sRespuesta.DescripcionError = MsgErr;

        if (Respuesta.Length != 0)
        {
            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);

            RespuestaConsultaCitycom resp = JsonConvert.DeserializeObject<RespuestaConsultaCitycom>(res);

            respt.sRespuesta.CodigoError = "OK";
            respt.sPayload = resp;
        }
        return respt;
    }

    public clsRespuestasJSON<RespuestaPago> GuardarPagosCityCom(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio, string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente, string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros)
    {
        clsRespuestasJSON<RespuestaPago> respt = new clsRespuestasJSON<RespuestaPago>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
            lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC;
        DataPago dataPago = new DataPago();
        dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
            out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
            out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
            out sMensajeErrorDC, out sEtiquetaDC);
        // Obtiene datos para secuencia 
        string sMensajeErrorSec, sEtiquetaSec;
        // obtener identificacionEmpresaNC para empresa NC
        dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
        // secuencial para reverso
        dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);
        // Obtiene datos para secuencia 
        string secuencia;
        dataPago.getSecuencia("106", out secuencia, out sMensajeErrorSec, out sEtiquetaSec);

        if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
        {
            string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;

            for (int i = 0; i < rubros.Count; i++)
            {
                rubros[i].SolicitudId = secuencia;
            }

            dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                       nombreSocio, identificacionContribuyente, nombreContribuyente,
                                       telefonoContribuyente, emailContribuyente, totalRubros,
                                       valorComision, totalPagar, idDispositivo, rubros,
                                       //Datos Cuenta
                                       lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                       lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                       lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,

                                       //Secuencia
                                       secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10801", "",

                                       // Respuesta
                                       out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                       );
            if (RespuestaReverso != "1")
            {
                if (RespCode == "0" && MappedRespCode == "0")
                {
                    dataPago.generaAuditoriaPuntos("CITYCOM_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                    dataPago.sendMailPagos(mailsocio, "CITYCOM", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
                                nombreContribuyente, identificacionContribuyente, rubros[0].descripcion, rubros[0].DeudaId);
                    respt.sRespuesta.CodigoError = "OK";
                    respt.sRespuesta.TipoError = "PAGO EXITOSO";
                    respt.sRespuesta.DescripcionError = "El Pago se realizo exitosamente";
                    RespuestaPago respuestaPago = new RespuestaPago();
                    respuestaPago.Transaccion = secuenciaPago;
                    respuestaPago.Mensaje = MappedRespCode;
                    respuestaPago.Comprobante = RespCode;
                    respt.sPayload = respuestaPago;
                }
            }
            else
            {
                respt.sRespuesta.CodigoError = "REVERSO";
                respt.sRespuesta.TipoError = "REVERSO";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realiza reverso automatico.";
            }
        }
        return respt;
    }
}