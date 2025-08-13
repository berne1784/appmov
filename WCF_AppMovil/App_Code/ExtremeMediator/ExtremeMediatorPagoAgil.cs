using CapaDatos;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
using CapaDeDatosExtremeMediator.Modelos.PagoAgil;
using CapaDeDatosFacilito;
using CapaModelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Class1
/// </summary>
public class ExtremeMediatorPagoAgil : IExtremeMediatorPagoAgil
{
    static string[] datosConexionBD = new string[3];
    private static void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsRespuestasJSON<RespuestaConsultaServicios> ConsultaPagoAgil(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, string codSocio)
    {
        clsRespuestasJSON<RespuestaConsultaServicios> respt = new clsRespuestasJSON<RespuestaConsultaServicios>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };

        try
        { 
            string MsgErr, MappedRespCode, Respuesta = "", mensajeError, sParametros, RetCode;
            clsConsultaWSem cls = new clsConsultaWSem();
            cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
            respt.sRespuesta.CodigoError = MappedRespCode;
            respt.sRespuesta.TipoError = "";
            respt.sRespuesta.DescripcionError = MsgErr;

            if (Respuesta.Length != 0)
            {
                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);
                RespuestaConsultaServicios resp = JsonConvert.DeserializeObject<RespuestaConsultaServicios>(res);
                respt.sRespuesta.CodigoError = "OK";
                respt.sPayload = resp;
            }
            return respt;

        }
        catch (Exception e)
        {
            log.Error("PAGO AGIL: Error en la consulta: Ocurrio un error al intentar enviar correo. " + e.Message);
        }
        return respt;
    }

    public clsRespuestasJSON<RespuestaPago> GuardarPagosAgil(string codigoEntidad, string codigoSocio, string cedulaSocio, string numeroCuentaSocio, string sucursalSocio, string nombreSocio, string mailsocio, string cellsocio, string identificacionContribuyente, string nombreContribuyente, string telefonoContribuyente, string emailContribuyente, string totalRubros, string valorComision, string totalPagar, string idDispositivo, string numeroCuentaNC, List<Rubros> rubros)
    {
        clsRespuestasJSON<RespuestaPago> respt = new clsRespuestasJSON<RespuestaPago>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string sError;

        try
        {
            // Obtener celular y mail del socio
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            //DataSet dataUser = clsdb.CargarDatosSql("SELECT SC.EMAIL, SNC.NUMERO FROM SOCIOS SC INNER JOIN SOCIOS_NUMEROS_CEL SNC ON SC.CODIGO_SOCIO = SNC.CODIGO_SOCIO WHERE SNC.CODIGO_SOCIO = " + codigoSocio + " OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY", out sError);
            DataSet dataUser = clsdb.CargarDatosSql(@"select nvl(numero,null) NUMERO,
                                                   (SELECT correo_electronico
                                                   FROM VIMACOOP.PERS_CORREOS_ELECTRONICOS
                                                   WHERE CODIGO_PERSONA = " + codigoSocio +
                                                   @"AND numero_registro = (select max(numero_registro) from VIMACOOP.PERS_CORREOS_ELECTRONICOS
                                                   where codigo_persona = " + codigoSocio +
                                                   @"and rownum = 1)) EMAIL
                                                   from  VIMACOOP.PERS_TELEFONOS_MOVIL tf
                                                   where tf.codigo_persona = " + codigoSocio +
                                                   @"and tf.numero_registro = (select max(numero_registro) from VIMACOOP.PERS_TELEFONOS_MOVIL
                                                   where codigo_persona = " + codigoSocio +
                                                   @")and tf.codigo_tipo_pertenece = 1 and rownum = 1", out sError);
            // TODO: Validar si no existe correo
            mailsocio = dataUser.Tables[0].Rows[0]["EMAIL"].ToString();
            cellsocio = dataUser.Tables[0].Rows[0]["NUMERO"].ToString();

            string sMensajeErrorDC, sEtiquetaDC, secuenciaTran, lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN, lblCodigoTransaccionOT,
                lblCodigoConceptoOT, lblCodigoProductoOT, lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT, identificacionEmpresaNC,
                mensajeError, sParametros;
            DataPago dataPago = new DataPago();
            // Saca datos del cual va ser devitado codigo entidad "105" para pago Agil
            dataPago.getDataCuenta(codigoEntidad, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
                out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
                out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
                out sMensajeErrorDC, out sEtiquetaDC);

            // Obtiene datos para secuencia 
            string sMensajeErrorSec, sEtiquetaSec;
            // obtener datos de la entidad Pago agil
            dataPago.getEntidad(codigoEntidad, out identificacionEmpresaNC, out sMensajeErrorSec, out sEtiquetaSec);

            // secuencial para reverso generar
            dataPago.getSecuencialRecaudacion(out secuenciaTran, out sMensajeErrorSec, out sEtiquetaSec);
            if (sMensajeErrorDC.Length == 0 && sMensajeErrorSec.Length == 0)
            {
                string Respuesta, MappedRespCode, RespCode, RespuestaReverso, secuenciaPago;
                // Hacer el pago 
                dataPago.guardarPagoAgil(codigoEntidad, codigoSocio, cedulaSocio, numeroCuentaSocio,
                                           nombreSocio, identificacionContribuyente, nombreContribuyente,
                                           telefonoContribuyente, mailsocio, totalRubros,
                                           valorComision, totalPagar, idDispositivo, rubros,
                                           //Datos Cuenta
                                           lblCodigoProductoTN, lblCodigoTransaccionTN, lblCodigoConceptoTN,
                                           lblCodigoProductoOT, lblCodigoTransaccionOT, lblCodigoConceptoOT,
                                           lblCodigoProductoDT, lblCodigoTransaccionDT, lblCodigoConceptoDT,

                                           //Secuencia
                                           secuenciaTran, numeroCuentaNC, identificacionEmpresaNC, "10501", "",

                                           // Respuesta
                                           out Respuesta, out MappedRespCode, out RespCode, out RespuestaReverso, out secuenciaPago
                                           );

                byte[] decbuff = Convert.FromBase64String(Respuesta);
                string res = System.Text.Encoding.UTF8.GetString(decbuff);

                RespuestaConsultaServicios resp = JsonConvert.DeserializeObject<RespuestaConsultaServicios>(res);

                respt.sRespuesta.TipoError = RespuestaReverso;
                respt.sRespuesta.DescripcionError = RespCode;



                if (RespCode == "0")
                {
                    var servicioArray = rubros[0].descripcion.ToString().Split(':');
                    string servicioName = servicioArray.Length <= 1 ? "Pago Agil" : servicioArray[1];

                    dataPago.sendMailPagos(mailsocio, servicioName, codigoSocio, cellsocio, nombreSocio, totalRubros.ToString(), valorComision.ToString(), totalPagar.ToString(),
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
        catch (Exception e)
        {
            log.Error("PAGO AGIL: Error en el pago: Ocurrio un error al intentar enviar correo. " + e.Message);
        }
        return respt;
    }

    public clsFacilitoJSON ListaProductosPagoAgil(string sServicio)
    {
        clsFacilitoJSON productos = new clsFacilitoJSON();
        List<clsFacilitoProducto> list;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sError, mensajeError;

        try
        {
            Conexion();
            //clsProcedimientosFACILITO facilito = new clsProcedimientosFACILITO(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            //DataSet ds = facilito.ListaProductosV3(sServicio, out sError);
            clsPagoDirectoDB clsdb = new clsPagoDirectoDB(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.BusquedaProductoBilleteraElectroncia(sServicio, out sError);

            if (sError.Trim().Length == 0)
            {
                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                productos.sRespuesta = sRespuesta;



                list = new List<clsFacilitoProducto>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    list.Add(new clsFacilitoProducto()
                    {
                        Id = ds.Tables[0].Rows[i]["ID"].ToString(),
                        Codigo = ds.Tables[0].Rows[i]["CODIGO_SERVICIO_PAGO_AGIL"].ToString(),
                        Nombre = ds.Tables[0].Rows[i]["NOMBRE"].ToString(),
                        TituloReferencia = ds.Tables[0].Rows[i]["TIPO_PAGO_REFERENCIA"].ToString()
                    });
                }

                productos.productos = list;

                return productos;
            }

            mensajeError = "sError : Ha ocurrido un problema al obtener los productos. Servicio(" + sServicio + ")";
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            sRespuesta.CodigoError = "1";
            sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
            sRespuesta.DescripcionError = mensajeError;

            productos.sRespuesta = sRespuesta;

            return productos;
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los productos. Servicio(" + sServicio + ")";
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

            productos.sRespuesta = sRespuesta;

            return productos;
        }
    }
}