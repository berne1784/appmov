using CapaCorreos;
using CapaDatosDocumentos;
using CapaDeDatosEMOV;
using CapaModelo;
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

public class EmovService : IEmovService
{
    readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
    private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsEmovJSON<List<TipoBusquedaEmov>> ObtenerTiposBusqueda()
    {
        var respuesta = new clsEmovJSON<List<TipoBusquedaEmov>> { sRespuesta = new clsRespuestasJSON(), sPayload = null };

        try
        {
            respuesta.sPayload = RecursosEmov.ObtenerTiposBusqueda();
            respuesta.sRespuesta.CodigoError = "0";
            return respuesta;
        }
        catch (Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }

    public clsEmovJSON<RespConsultaEmov> Consultar(string codigoSocio, string idDispositivo, string codigoUsuario, string referencia, string tipoBusqueda, string sucursalSocio, string plataforma)
    {
        var respuesta = new clsEmovJSON<RespConsultaEmov> { sRespuesta = new clsRespuestasJSON(), sPayload = null };
        try
        {
            var credenciales = new CredencialesEmov();
            var paramsEmov = new ParametrosEmov();
            var listaErrores = new List<ErrorEmov>();
            RecursosEmov.ObtenerCredenciales(sucursalSocio, plataforma, out credenciales, out paramsEmov, out listaErrores);
            Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);

            var datosTransaApp = RecursosEmov.ObtenerDatosTransaApp();
            string secuencia = RecursosEmov.GenerarSecuencia();
            var datosConsulta = new clsJsonDatosRequest
            {
                xKey = credenciales.Xkey,
                xIdBusqueda = referencia,
                xTipoBusqueda = tipoBusqueda,
                xTipoTran = "REC",
                xReferencia = ""
            };

            var trama = new TramaEmov
            {
                SecuenciaConsulta = secuencia,
                SecuenciaPago = "0",
                Json = serializer.Serialize(datosConsulta),
                TipoTrama = "SC",
                Codigo = "",
                Mensaje = "",
                DescripcionError = "",
            };
            // Tramas entrada
            RecursosEmov.GrabarTramas(int.Parse(codigoSocio), plataforma, trama, socio.CodigoEmpresa.ToString(), sucursalSocio, socio.CodigoAgencia.ToString(), codigoUsuario, idDispositivo);

            var respEmov = RecursosEmov.ConsultarEmov(datosConsulta, credenciales.Url + "wsConsultaServicios", listaErrores);

            trama = new TramaEmov
            {
                SecuenciaConsulta = secuencia,
                SecuenciaPago = "0",
                Json = serializer.Serialize(respEmov),
                TipoTrama = "EC",
                Codigo = "",
                Mensaje = "",
                DescripcionError = "",
            };

            // Grabo trama de salida
            RecursosEmov.GrabarTramas(int.Parse(codigoSocio), plataforma, trama, socio.CodigoEmpresa.ToString(), sucursalSocio, socio.CodigoAgencia.ToString(), codigoUsuario, idDispositivo);

            DataTable dtDatos = respEmov.sdtDatos != null ? Transform.ToDataTableObj(respEmov.sdtDatos) : null;
            DataTable dtCabServ = respEmov.sdtCabServ.Count > 0 ? Transform.ToDataTable(respEmov.sdtCabServ) : null;
            DataTable dtDetServ = respEmov.sdtDetServ.Count > 0 ? Transform.ToDataTable(respEmov.sdtDetServ) : null;
            RecursosEmov.GuardarInfoConsulta(secuencia, codigoUsuario, dtDatos, dtCabServ, dtDetServ);

            var rubrosManuales = RecursosEmov.ObtenerRubrosManuales();

            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sPayload = new RespConsultaEmov
            {
                DatosConsulta = respEmov,
                RubrosManuales = rubrosManuales,
                SecuenciaConsulta = secuencia,
                Comision = datosTransaApp.ValorComision
            };
            return respuesta;
        }
        catch (Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }

    public clsEmovJSON<RespPagoEmov> Pagar(decimal totalRubros, decimal totalRubrosManuales, decimal totalPagar,
            string idDispositivo, string plataforma, string numeroCuentaSocio, string referencia,
            string secuenciaConsulta, List<RequestPagoEmovEmail.RubroEmov> rubros)
    {
        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        var recursosJWT = new RecursosJWT();
        string codigoUsuario = "3";
        string sucursalSocio = recursosJWT.ObtenerDatosJWT().CodigoSucursal.ToString();

        string mensajeValidaCta = string.Empty;
        var ctaValida = recursosSocios.ValidarCuentaSocio(numeroCuentaSocio, "1", recursosJWT.ObtenerDatosJWT().CodigoSocio, out mensajeValidaCta);
        if (!ctaValida)
        {
            return new clsEmovJSON<RespPagoEmov> { sRespuesta = new clsRespuestasJSON { CodigoError = "1", DescripcionError = mensajeValidaCta }, sPayload = null };
        }

        if(totalRubros < 0 || totalRubrosManuales < 0 || totalPagar < 0)
        {
            return new clsEmovJSON<RespPagoEmov> 
            { 
                sRespuesta = new clsRespuestasJSON 
                { 
                    CodigoError = "1", 
                    DescripcionError = "Los valores del pago no pueden ser negativos" 
                }, sPayload = null 
            };
        }

        NumberFormatInfo setPrecision = new NumberFormatInfo();
        setPrecision.NumberDecimalDigits = 2;

        // Objeto para enviar comprobante al correo
        RequestPagoEmovEmail objRequestPagar = new RequestPagoEmovEmail()
        {
            totalRubros = totalRubros.ToString("N", setPrecision),
            totalRubrosManuales = totalRubrosManuales,
            totalPagar = totalPagar.ToString("N", setPrecision),
            sucursalSocio = sucursalSocio,
            idDispositivo = idDispositivo,
            plataforma = plataforma,
            codigoUsuario = codigoUsuario,
            codigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio,
            numeroCuentaSocio = numeroCuentaSocio,
            referencia = referencia,
            secuenciaConsulta = secuenciaConsulta,
            rubros = rubros
        };

        var respuesta = new clsEmovJSON<RespPagoEmov> { sRespuesta = new clsRespuestasJSON(), sPayload = null };
        try
        {
            if (rubros.Count <= 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se ha seleccionado ningun rubro para el pago.";
                return respuesta;
            }

            string secuenciaPago = RecursosEmov.GenerarSecuenciaPago();

            var credenciales = new CredencialesEmov();
            var paramsEmov = new ParametrosEmov();
            var listaErrores = new List<ErrorEmov>();
            RecursosEmov.ObtenerCredenciales(sucursalSocio, plataforma, out credenciales, out paramsEmov, out listaErrores);

            Socio socio = new RecursosSocios().ObtenerDatosSocio(recursosJWT.ObtenerDatosJWT().CodigoSocio);

            string sParamsPago = RecursosEmov.ParametrosPagoSerializado(secuenciaPago, sucursalSocio, credenciales, socio, rubros, totalRubrosManuales);
            var trama = new TramaEmov
            {
                SecuenciaConsulta = "0",
                SecuenciaPago = secuenciaPago,
                Json = sParamsPago,
                TipoTrama = "SP",
                Codigo = "",
                Mensaje = "",
                DescripcionError = "",
            };
            RecursosEmov.GrabarTramas(int.Parse(recursosJWT.ObtenerDatosJWT().CodigoSocio), plataforma, trama, socio.CodigoEmpresa.ToString(), sucursalSocio, socio.CodigoAgencia.ToString(), codigoUsuario, idDispositivo);

            string codigoError = RecursosEmov.PagarEmov(secuenciaPago, totalRubros + totalRubrosManuales, totalPagar, idDispositivo, plataforma,
                codigoUsuario, recursosJWT.ObtenerDatosJWT().CodigoSocio, numeroCuentaSocio, credenciales, sParamsPago, referencia, secuenciaConsulta, rubros, objRequestPagar);

            if (codigoError == RecursosEmov.EMOV_OK)
            {
                trama = new TramaEmov
                {
                    SecuenciaConsulta = "0",
                    SecuenciaPago = secuenciaPago,
                    Json = sParamsPago,
                    TipoTrama = "EP",
                    Codigo = codigoError,
                    Mensaje = "GUARDAR PAGO",
                    DescripcionError = "",
                };
                RecursosEmov.GrabarTramas(int.Parse(recursosJWT.ObtenerDatosJWT().CodigoSocio), plataforma, trama, socio.CodigoEmpresa.ToString(), sucursalSocio, socio.CodigoAgencia.ToString(), codigoUsuario, idDispositivo);

                respuesta.sRespuesta.CodigoError = "0";
                respuesta.sPayload = new RespPagoEmov
                {
                    Referencia = referencia,
                    Nombres = socio.Apellidos + " " + socio.Nombres,
                    Identificacion = socio.Id,
                    TotalRubros = totalRubros,
                    Comision = paramsEmov.ValorComision,
                    TotalCancelado = totalPagar,
                    Detalle = rubros
                };
                return respuesta;
            }
            else
            {
                string sugerencia = ErrorMapperEmov.ObtenerSugerencia(codigoError, listaErrores);
                trama = new TramaEmov
                {
                    SecuenciaConsulta = "0",
                    SecuenciaPago = secuenciaPago,
                    Json = sParamsPago,
                    TipoTrama = "EP",
                    Codigo = codigoError,
                    Mensaje = "GUARDAR PAGO",
                    DescripcionError = sugerencia,
                };
                RecursosEmov.GrabarTramas(int.Parse(recursosJWT.ObtenerDatosJWT().CodigoSocio), plataforma, trama, socio.CodigoEmpresa.ToString(), sucursalSocio, socio.CodigoAgencia.ToString(), codigoUsuario, idDispositivo);

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sugerencia;
                return respuesta;
            }

        }
        catch (Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }

    public Stream ObtenerComprobantePdfBytes(int secuenciaConsulta, string tipo, string referencia)
    {
        try
        {
            if (secuenciaConsulta < 0 || secuenciaConsulta.ToString().Length > 50)
            {
                throw new Exception("Número de secuencia no válido.");
            }

            _log.Info(secuenciaConsulta);
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename="+ "Emov_"+ DateTime.Now.Ticks +".pdf");
            byte[] pdfBytes = ComprobanteEmovPdf.generatePdf(secuenciaConsulta, tipo, referencia);
            return new MemoryStream(pdfBytes);
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }
}