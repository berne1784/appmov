using System.ServiceModel.Activation;
using CapaModelo;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
      
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using System.Web.Script.Serialization;
using CapaDeDatosExtremeMediator.Modelos.MunicipioMacas;
using CapaDeDatosExtremeMediator.Modelos.MunicipioGualaceo;
using CapaDatos;
using Newtonsoft.Json;
using CapaCorreos;
using CapaDeDatosExtremeMediator.Modelos.Cabecera;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class ExtremeMediatorMunicipios : IExtremeMediatorMunicipios
{

    string[] datosConexionBD = new string[3];
    const string CODIGOIP = "4";
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */ 
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    clsRespuestasJSON<RespuestaConsultaMacas> IExtremeMediatorMunicipios.ConsultaPagosMacas(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {

        clsRespuestasJSON<RespuestaConsultaMacas> respt = new clsRespuestasJSON<RespuestaConsultaMacas>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        try
        {
            // RespuestaConsultaMacas resp = new RespuestaConsultaMacas();
            string MsgErr = "";
            string MappedRespCode = "";
            string Respuesta = "";
            string RetCode = "";
            clsConsultaWSem cls = new clsConsultaWSem();
            cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
            respt.sRespuesta.CodigoError = MappedRespCode;
            respt.sRespuesta.TipoError = "";
            respt.sRespuesta.DescripcionError = MsgErr;

            if (Respuesta.Length != 0)
            {
                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);
                RespuestaConsultaMacas resp = JsonConvert.DeserializeObject<RespuestaConsultaMacas>(res);
                respt.sPayload = resp;
               
            }
            return respt;
        }
        catch (Exception e)
        {
            log.Error("CONSULTA PAGO: Error. " + e.Message);
        }

        return respt;
    }

    clsRespuestasJSON<RespuestaPago> IExtremeMediatorMunicipios.GuardarPagosMacas(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                                  string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                                  string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros)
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
        string sMensajeErrorSec, sEtiquetaSec, secuencia;
        dataPago.getSecuencia("GADMACAS", out secuencia, out sMensajeErrorSec, out sEtiquetaSec);
        // obtener identificacionEmpresaNC para empresa NC
        dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
        // secuencial para reverso
        dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

        if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length ==0)
        {
            string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;
            rubros[0].SolicitudId = secuencia;
            
            dataPago.guardarPagoExtreme (codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                       nombreSocio, identificacionContribuyente, nombreContribuyente,
                                       telefonoContribuyente, emailContribuyente, totalRubros,
                                       valorComision, totalPagar, idDispositivo, rubros,
                                       //Datos Cuenta
                                       lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                       lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                       lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                       //Secuencia // cambiar para codigo de empresa
                                       secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10001", "",
                                       // Respuesta
                                       out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                       );

            byte[] decbuff = Convert.FromBase64String(Respuesta);
            string res = System.Text.Encoding.UTF8.GetString(decbuff);

            respt.sRespuesta.CodigoError = "ERROR";
            respt.sRespuesta.TipoError = "INFORMAR APP";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de registrar el pago.";

            if (RespuestaReverso != "1")
            {
                if (RespCode == "0" && MappedRespCode == "0")
                {
                    dataPago.generaAuditoriaPuntos("MACAS_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                    dataPago.sendMailPagos(mailsocio, "MUNICIPIO DE MACAS", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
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
            } else
            {
                respt.sRespuesta.CodigoError = "REVERSO";
                respt.sRespuesta.TipoError = "REVERSO";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error, se realiza reverso automatico.";
            }
       
        }
        return respt;
    }


    clsRespuestasJSON<RespuestaProceso> IExtremeMediatorMunicipios.ConsultaPagosGualaceo(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        clsRespuestasJSON<RespuestaProceso> respt = new clsRespuestasJSON<RespuestaProceso>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        try
        {
            string MsgErr = "";
            string MappedRespCode = "";
            string Respuesta = "";
            string RetCode = "";
            clsConsultaWSem cls = new clsConsultaWSem();
            cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
            respt.sRespuesta.CodigoError = MappedRespCode;
            respt.sRespuesta.TipoError = "";
            respt.sRespuesta.DescripcionError = MsgErr;


            if (Respuesta.Length != 0)
            {
                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);
                RespuestaProceso resp = JsonConvert.DeserializeObject<RespuestaProceso>(res);
                respt.sPayload = resp;
            }
            return respt;
        }
        catch (Exception e)
        {
            log.Error("CONSULTA PAGO: Error. " + e.Message);
        }
        return respt;


    }




    clsRespuestasJSON<RespuestaPago> IExtremeMediatorMunicipios.GuardarPagosGualaceo(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio,
                                              string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente,
                                              string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros)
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

        try
        {
            string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
            lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC;
            DataPago dataPago = new DataPago();
            dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
                out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
                out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
                out sMensajeErrorDC, out sEtiquetaDC);
            // Obtiene datos para secuencia 
            string sMensajeErrorSec, sEtiquetaSec, secuencia;
            dataPago.getSecuencia(codigoEntidad, out secuencia, out sMensajeErrorSec, out sEtiquetaSec);
            // obtener identificacionEmpresaNC para empresa NC
            dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
            // secuencial para reverso
            dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

            if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
            {
                string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;
                rubros[0].SolicitudId = secuencia;

                dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                           nombreSocio, identificacionContribuyente, nombreContribuyente,
                                           telefonoContribuyente, emailContribuyente, totalRubros,
                                           valorComision, totalPagar, idDispositivo, rubros,
                                           //Datos Cuenta
                                           lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                           lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                           lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                           //Secuencia // cambiar para codigo de empresa
                                           secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "11001", "",
                                           // Respuesta
                                           out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                           );

                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);

                respt.sRespuesta.CodigoError = "ERROR";
                respt.sRespuesta.TipoError = "INFORMAR APP";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de registrar el pago.";

                if (RespuestaReverso != "1")
                {
                    if (RespCode == "0" && MappedRespCode == "0")
                    {
                        dataPago.generaAuditoriaPuntos("GUALACEO_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                        dataPago.sendMailPagos(mailsocio, "MUNICIPIO DE GUALACEO", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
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
        catch (Exception ex)
        {
            log.Info("Error pago Gualaceo--->> "+ ex.Message);
        }

        return respt;
    }

    public clsRespuestasJSON<CabeceraExtreme> ConsultaPagosExtreme(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        clsRespuestasJSON<CabeceraExtreme> respt = new clsRespuestasJSON<CabeceraExtreme>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        try
        {
            string MsgErr = "";
            string MappedRespCode = "";
            string Respuesta = "";
            string RetCode = "";
            clsConsultaWSem cls = new clsConsultaWSem();
            cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
            respt.sRespuesta.CodigoError = MappedRespCode;
            respt.sRespuesta.TipoError = "";
            respt.sRespuesta.DescripcionError = MsgErr;


            if (Respuesta.Length != 0)
            {
                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);
                CabeceraExtreme resp = JsonConvert.DeserializeObject<CabeceraExtreme>(res);
                respt.sPayload = resp;
            }
            return respt;
        }
        catch (Exception e)
        {
            log.Error("ERROR CONSULTA PAGO ENTIDAD EXTREME :  " + e.Message);
        }
        return respt;

    }

    public clsRespuestasJSON<RespuestaPago> GuardarPagos(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio, string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente, string totalRubros, string valorComision, string totalPagar, string idDispositivo, string trnCode, string numeroCuentaNC, List<Rubros> rubros)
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

        try
        {
            string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
            lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC;
            DataPago dataPago = new DataPago();
            dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
                out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
                out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
                out sMensajeErrorDC, out sEtiquetaDC);
            // Obtiene datos para secuencia 
            string sMensajeErrorSec, sEtiquetaSec, secuencia;
            dataPago.getSecuencia(codigoEntidad, out secuencia, out sMensajeErrorSec, out sEtiquetaSec);
            // obtener identificacionEmpresaNC para empresa NC
            dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);
            // secuencial para reverso
            dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);

            if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
            {
                string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;
                rubros[0].SolicitudId = secuencia;

                dataPago.guardarPagoExtreme(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                           nombreSocio, identificacionContribuyente, nombreContribuyente,
                                           telefonoContribuyente, emailContribuyente, totalRubros,
                                           valorComision, totalPagar, idDispositivo, rubros,
                                           //Datos Cuenta
                                           lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                           lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                           lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,
                                           //Secuencia // cambiar para codigo de empresa
                                           secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, trnCode, "",
                                           // Respuesta
                                           out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                           );

                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);

                respt.sRespuesta.CodigoError = "ERROR";
                respt.sRespuesta.TipoError = "INFORMAR APP";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de registrar el pago.";

                if (RespuestaReverso != "1")
                {
                    if (RespCode == "0" && MappedRespCode == "0")
                    {
                        dataPago.generaAuditoriaPuntos("GOBIERNO PROVINCIAL DEL AZUAY_MDT", idDispositivo, codigoSocio, cedulaSocio, numeroCuentaSocio, secuenciaPago, rubros[0].DeudaId);

                        dataPago.sendMailPagos(mailsocio, "GOBIERNO PROVINCIAL DEL AZUAY", codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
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
        catch (Exception ex)
        {
            log.Info("Error Realizar Pago Extreme--->> " + ex.Message);
        }

        return respt;
    }
}
