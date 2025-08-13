using CapaCorreos;
using CapaDatosDocumentos;
using CapaDeDatosCredito;
using CapaDeDatosCredito.Modelos;
using CapaModelo;
using CapaProductosSmart;
using CapaSeguridadesAPI;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net.Mime;
using System.Text;

public class RecursosPagosCreditos : RecursosBaseService
{
    private readonly Sesion _sesion; 
    public RecursosPagosCreditos(Sesion sesion) : base() 
    {
        _sesion = sesion;
    }

    public clsRespuestasJSON<ComprobPagoCredito> RealizarPrecancelacionCredito(PrecancelacionCredito request)
    {
        clsRespuestasJSON<ComprobPagoCredito> respuesta = 
            new clsRespuestasJSON<ComprobPagoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        string mensajeValidacion = string.Empty;
        ValidadorPagosCred validador = new ValidadorPagosCred(request);
        bool requestValido = validador.Validar(out mensajeValidacion);
        if (!requestValido)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = mensajeValidacion;
            return respuesta;
        }

        try
        {            
            /// Obtengo nuevamente el documento
            var respTerminos = ObtenerTermsCondPrecancela(request.NumeroCredito);
            if(respTerminos.sRespuesta.CodigoError != "0")
            {
                respuesta.sRespuesta = respTerminos.sRespuesta;
                return respuesta;
            }
            if(string.IsNullOrWhiteSpace(respTerminos.sPayload))
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudo almacenar el documento de los terminos y condiciones.";
                return respuesta;
            }


            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            decimal secuenciaPago = 0;
            pagosCred.GenerarPrecancelacion(request, respTerminos.sPayload, out secuenciaPago, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo realizar la precancelacion del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "PRECANCELACION CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                sMensajeError = "[sPVError] No se pudo realizar la precancelacion del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "PRECANCELACION CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ComprobPagoCredito comprob = pagosCred.ObtenerComprobantePago(true, request.CodigoMoneda, secuenciaPago, request.CodigoSocio, request.NumeroCredito, out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo obtener la informacion del pago. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "ANTICIPO CUOTAS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            var mensjesms = "CREA informa que el " + comprob.FechaPago + " desde CREAmovil registra PAGO DE CREDITO Nro." + comprob.NroCredito + " por " + comprob.ValorPagado + ", si no realizó contáctese al 07 5005500.";
            
            var subject = "PRECANCELACIÓN CRÉDITO";

            var cuotas = "De la cuota " + comprob.CuotasCanceladas[0] + " a la cuota " + comprob.CuotasCanceladas[comprob.CuotasCanceladas.Length - 1];

            var bodyemail = "<html><head> <meta charset = \"utf-8\"/><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><meta name=\"viewport\" content= \"width=device-width, initial-scale=1.0\"></head>" +
                "<body><div class=\"container\"><div class=\"content\"><div style=\"text-align: center\">" +
                "<img src = \"https://ci6.googleusercontent.com/proxy/nLxuRGXDM5vD7fJpGCAxMopIQvD4Ch55g8e8Hp-VGVfiWdkdPJGVeOiWeOpsTf4BCHJJc_m0ZJbT_WT4SuBDR-cu=s0-d-e1-ft#https://app1.crea.fin.ec/CDN/header-correo.jpeg\" style=\"width:50%\" class=\"CToWUd\"><br><br>" +
                "<div style=\"text-align: justify; margin-left: 20%; margin-right: 20%\">Estimado(a) Socio(a): <strong>" + comprob.NombreSocio + "</strong>" +
                "<br><br> COOPERATIVA CREA le informa que se ha registrado un <strong>Pago Total del Crédito Nro:" + comprob.NroCredito +
                "</strong> por el valor de  <strong> $" + comprob.ValorPagado + "</strong> desde el móvil <strong>" + request.CodigoMaquina + " </strong> con fecha  <strong>" + comprob.FechaPago + " </strong>" +
                "<br><br>Si Ud. no realizó <strong>Pago Total del Crédito</strong> comuníquese inmediatamente a nuestro Contact Center: <strong>07 5005500 </strong></div>" +
                "<img src=\"https://ci6.googleusercontent.com/proxy/cl_27UAPXL6y9UqYgy2AKZiPA-GLPqaQ7kv6Otvma73eCRDZzOzG_dMjRKKhv6CfjJNImBkUdrsQKmfFLXcEowI=s0-d-e1-ft#https://app1.crea.fin.ec/CDN/footer-correo.png\" style= \"width:30%\" class=\"CToWUd a6T\" tabindex=\"0\">" +
                "<img src=\"https://ci4.googleusercontent.com/proxy/soXzuIKtnvfYFJMQlGgp7GnhtTmiL8o87gZ1XurCihMFMuHk3qghkRcvGj8g_pSwu6U8Vp364mAQa_Ga6ck79pRwE0Wt=s0-d-e1-ft#https://app1.crea.fin.ec/CDN/tarjeta-animacion.gif\" style=\"width:10%\" class=\"CToWUd\">" +
                "<p style=\"color: blue; font-size: 15px;\"> Llevela a todas partes, pague donde quiera y controle sus consumos de inmediato. </p></div></div></body></html>";


            // Se envia al socio que realiza el pago
            EnviarCorreoTerminosCond(long.Parse(_sesion.CodigoSocio), respTerminos.sPayload, out sPVError);

            generarCorreoNotificacion(subject, bodyemail, comprob, cuotas, mensjesms, out sPVError);

            respuesta.sPayload = comprob;

            return respuesta;
        }
        catch(Exception ex)
        {
            sMensajeError = "Exception: No se pudo realizar la precancelacion del credito. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "PRECANCELACION CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<ComprobPagoCredito> RealizarAnticipoPagoCuotasCredito(PagoCuotasCredito request)
    {
        clsRespuestasJSON<ComprobPagoCredito> respuesta = new clsRespuestasJSON<ComprobPagoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        string mensajeValidacion = string.Empty;
        ValidadorAncitipoCuotasCred validador = new ValidadorAncitipoCuotasCred(request);
        bool requestValido = validador.Validar(out mensajeValidacion);
        if (!requestValido)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = mensajeValidacion;
            return respuesta;
        }

        try
        {
            /// Obtengo nuevamente el documento
            var respTerminos = ObtenerTermsCondAnticipoCuotas(request.NumeroCredito, request.ValorPago);
            if (respTerminos.sRespuesta.CodigoError != "0")
            {
                respuesta.sRespuesta = respTerminos.sRespuesta;
                return respuesta;
            }
            if (string.IsNullOrWhiteSpace(respTerminos.sPayload))
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudo almacenar el documento de los terminos y condiciones.";
                return respuesta;
            }


            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            decimal secuenciaPago = 0;

            pagosCred.RealizarPagoCuotas(request, respTerminos.sPayload, out secuenciaPago, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo realizar el pago de las cuotas del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "ANTICIPO CUOTAS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                sMensajeError = "[sPVError] No se pudo realizar el pago de las cuotas del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "ANTICIPO CUOTAS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ComprobPagoCredito comprob = pagosCred.ObtenerComprobantePago(false, request.CodigoMoneda, secuenciaPago, request.CodigoSocio, request.NumeroCredito, out sError);
            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo obtener la informacion del pago. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "ANTICIPO CUOTAS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }
            var cuotas = "";
            for (int i = 0; i < comprob.CuotasCanceladas.Length; i++)
            {
                cuotas = cuotas + comprob.CuotasCanceladas[i] + ", ";
            }

            cuotas = cuotas.Substring(0, cuotas.Length - 2);
                
            var mensjesms = "CREA informa que el " + comprob.FechaPago + " desde CREAmovil registra PRECANCELACION DE CREDITO Nro. " + comprob.NroCredito + " por $" + comprob.ValorPagado + ", si no realizo contactese al 07 5005500.";
           
            var subject = "ANTICIPO PAGO DE DEUDA";

            var bodyemail = "<html><head> <meta charset = \"utf-8\"/><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><meta name=\"viewport\" content= \"width=device-width, initial-scale=1.0\"></head>" +
                "<body><div class=\"container\"><div class=\"content\"><div style=\"text-align: center\">" +
                "<img src = \"https://ci6.googleusercontent.com/proxy/nLxuRGXDM5vD7fJpGCAxMopIQvD4Ch55g8e8Hp-VGVfiWdkdPJGVeOiWeOpsTf4BCHJJc_m0ZJbT_WT4SuBDR-cu=s0-d-e1-ft#https://app1.crea.fin.ec/CDN/header-correo.jpeg\" style=\"width:50%\" class=\"CToWUd\"><br><br>"+
                "<div style=\"text-align: justify; margin-left: 20%; margin-right: 20%\">Estimado(a) Socio(a): <strong>" + comprob.NombreSocio + "</strong>" +
                "<br><br> COOPERATIVA CREA le informa que se ha registrado un<strong> Pago del Crédito Nro: " + comprob.NroCredito + "</strong> de las cuotas <strong>" + cuotas + "</strong>, por el valor de<strong> $" +
                comprob.ValorPagado + "</strong> desde el móvil <strong>" + request.CodigoMaquina + " </strong> con fecha  <strong>" + comprob.FechaPago + "</strong>. " +
                "<br><br>Si Ud. no realizó el<strong> Pago del Crédito</strong> comuníquese inmediatamente a nuestro Contact Center: <strong>07 5005500 </strong></div>" +
                "<img src=\"https://ci6.googleusercontent.com/proxy/cl_27UAPXL6y9UqYgy2AKZiPA-GLPqaQ7kv6Otvma73eCRDZzOzG_dMjRKKhv6CfjJNImBkUdrsQKmfFLXcEowI=s0-d-e1-ft#https://app1.crea.fin.ec/CDN/footer-correo.png\" style= \"width:30%\" class=\"CToWUd a6T\" tabindex=\"0\">" +
                "<img src=\"https://ci4.googleusercontent.com/proxy/soXzuIKtnvfYFJMQlGgp7GnhtTmiL8o87gZ1XurCihMFMuHk3qghkRcvGj8g_pSwu6U8Vp364mAQa_Ga6ck79pRwE0Wt=s0-d-e1-ft#https://app1.crea.fin.ec/CDN/tarjeta-animacion.gif\" style=\"width:10%\" class=\"CToWUd\">" +
                "<p style=\"color: blue; font-size: 15px;\"> Llevela a todas partes, pague donde quiera y controle sus consumos de inmediato. </p></div></div></div></body></html>";

            // Se envia al socio que realiza el pago
            EnviarCorreoTerminosCond(long.Parse(_sesion.CodigoSocio), respTerminos.sPayload, out sPVError);

            generarCorreoNotificacion(subject, bodyemail, comprob, cuotas, mensjesms, out sPVError);

            respuesta.sPayload = comprob;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo realizar el pago de las cuotas del credito. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "ANTICIPO CUOTAS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<ConceptoPrecancela>> ObtenerConceptosPrecancela()
    {
        clsRespuestasJSON<List<ConceptoPrecancela>> respuesta = new clsRespuestasJSON<List<ConceptoPrecancela>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            List<ConceptoPrecancela> conceptos = pagosCred.ObtenerConceptosPrecancela(out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener los conceptos de precancelacion de credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CONCEPTOS PRECANCELACION CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = conceptos;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los conceptos de precancelacion de credito. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CONCEPTOS PRECANCELACION CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<SubconceptoPrecancela>> ObtenerSubConceptosPrecancela(int codigoConcepto)
    {
        clsRespuestasJSON<List<SubconceptoPrecancela>> respuesta = new clsRespuestasJSON<List<SubconceptoPrecancela>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            List<SubconceptoPrecancela> subconceptos = pagosCred.ObtenerSubConceptosPrecancela(codigoConcepto, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener los subconceptos de precancelacion de credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "SUBCONCEPTOS PRECANCELACION CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = subconceptos;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los subconceptos de precancelacion de credito. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "SUBCONCEPTOS PRECANCELACION CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<CreditoVigente>> ObtenerCreditosVigentes(int codigoMoneda)
    {
        clsRespuestasJSON<List<CreditoVigente>> respuesta = new clsRespuestasJSON<List<CreditoVigente>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            List<CreditoVigente> creditosVigentes = pagosCred.ObtenerCreditosVigentes(codigoSocio, codigoMoneda, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener los creditos vigentes. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITOS VIGENTES PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = creditosVigentes;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los creditos vigentes. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITOS VIGENTES PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<InfoCredPagoCred> ObtenerInfoCredito(long numeroCredito, int codigoMoneda)
    {
        clsRespuestasJSON<InfoCredPagoCred> respuesta = new clsRespuestasJSON<InfoCredPagoCred>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            InfoCredPagoCred infoCredito = pagosCred.ObtenerInfoCredito(codigoSocio, numeroCredito, codigoMoneda, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo obtener la informacion del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "INFO CREDITO PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                sMensajeError = "[sPVError] No se pudo obtener la informacion del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "INFO CREDITO PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = infoCredito;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo obtener la informacion del credito. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "INFO CREDITO PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<DatosCreditoPC> ObtenerDatosCredito(long numeroCredito, int codigoMoneda)
    {
        clsRespuestasJSON<DatosCreditoPC> respuesta = new clsRespuestasJSON<DatosCreditoPC>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        var respCreditos = ObtenerCreditosVigentes(codigoMoneda);
        if(respCreditos.sRespuesta.CodigoError != "0")
        {
            respuesta.sRespuesta = respCreditos.sRespuesta;
            return respuesta;
        }

        var credito = respCreditos.sPayload.Find(c => c.NumeroCredito == numeroCredito);
        if(credito == null)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "No se pudo encontrar el credito #" + numeroCredito + " en la lista de creditos vigentes.";
            return respuesta;
        }

        var respInfoCred = ObtenerInfoCredito(numeroCredito, codigoMoneda);
        if (respInfoCred.sRespuesta.CodigoError != "0")
        {
            respuesta.sRespuesta = respInfoCred.sRespuesta;
            return respuesta;
        }

        var datosCred = new DatosCreditoPC
        {
            NumeroCredito = credito.NumeroCredito,
            NombreDeudor = credito.NombreDeudor,
            CodigoSocioDeudor = credito.CodigoSocioDeudor,
            CodigoSucursalDeudor = credito.CodigoSucursalDeudor,
            RelacionCredito = credito.RelacionCredito,
            CapitalSoli = credito.CapitalSoli,
            FechaCredito = credito.FechaCredito,
            NumeroCuenta = respInfoCred.sPayload.NumeroCuenta,
            CuotaMinimaPendiente = respInfoCred.sPayload.CuotaMinimaPendiente,
            CuotaMaximaPendiente = respInfoCred.sPayload.CuotaMaximaPendiente,
            TotalPendiente = respInfoCred.sPayload.TotalPendiente
        };

        respuesta.sPayload = datosCred;

        return respuesta;
    }


    public clsRespuestasJSON<ValoresCredito> ValoresCredito(long numeroCredito)
    {
        clsRespuestasJSON<ValoresCredito> respuesta = new clsRespuestasJSON<ValoresCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            ValoresCredito valoresCredito = pagosCred.ObtenerValoresCreditoDAT(numeroCredito, out sError);
                
            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo obtener la informacion del credito. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "VALORES CREDITO PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = valoresCredito;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo obtener la informacion del credito. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VALORES CREDITO PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<decimal> ObtenerValorPagarCuotas(long numeroCredito, int nroCuotas, int codigoMoneda)
    {
        clsRespuestasJSON<decimal> respuesta = new clsRespuestasJSON<decimal>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = 0 };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            decimal valorAPagar = pagosCred.ObtenerValorAPagarCuotas(numeroCredito, nroCuotas, codigoMoneda, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo obtener el valor a pagar. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "OBTENER VALOR A PAGAR CUOTAS",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = valorAPagar;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo obtener el valor a pagar. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "OBTENER VALOR A PAGAR CUOTAS",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<string> ObtenerTermsCondPrecancela(long numeroCredito)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);

            DataTable dt = pagosCred.ObtenerDatosTerminosCondiciones(codigoSocio, numeroCredito, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES PRECANCELA PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES PRECANCELA PAGOS CREDITO",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            TerminosCondicionesPagosCredito terminos = new TerminosCondicionesPagosCredito(
                numeroCredito,
                Convert.ToDateTime(dt.Rows[0]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"),
                DateTime.Now.ToString("dd/MM/yyyy"),
                dt.Rows[0]["nombres"].ToString(),
                dt.Rows[0]["apellidos"].ToString(),
                dt.Rows[0]["cedula"].ToString(),
                decimal.Parse(dt.Rows[0]["valor_encaje"].ToString()),
                0
            );

            string base64Pdf = terminos.GenerarTerminosPrecancelacion();
            respuesta.sPayload = base64Pdf;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TERMINOS CONDICIONES PRECANCELA PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<string> ObtenerTermsCondAnticipoCuotas(long numeroCredito, decimal valorAnticipo)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);

            DataTable dt = pagosCred.ObtenerDatosTerminosCondiciones(codigoSocio, numeroCredito, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES ANTICIPO PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES ANTICIPO PAGOS CREDITO",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            TerminosCondicionesPagosCredito terminos = new TerminosCondicionesPagosCredito(
                numeroCredito,
                Convert.ToDateTime(dt.Rows[0]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"),
                DateTime.Now.ToString("dd/MM/yyyy"),
                dt.Rows[0]["nombres"].ToString(),
                dt.Rows[0]["apellidos"].ToString(),
                dt.Rows[0]["cedula"].ToString(),
                decimal.Parse(dt.Rows[0]["valor_encaje"].ToString()),
                valorAnticipo
            );

            string base64Pdf = terminos.GenerarTerminosAnticipoCuotas();
            respuesta.sPayload = base64Pdf;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TERMINOS CONDICIONES ANTICIPO PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public void EnviarCorreoTerminosCond(long codigoSocio, string base64Pdf, out string mensajeError)
    {
        mensajeError = string.Empty;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string correoSocio = pagosCred.ObtenerCorreoSocio(codigoSocio, out sError);
            if (string.IsNullOrEmpty(correoSocio))
            {
                mensajeError = "No se ha podido obtener el email del socio";
                return;
            }

            pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsDatosEmail = pagosCred.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=9", out sError);

            if (sError.Length == 0)
            {
                if (dsDatosEmail.Tables[0].Rows.Count == 0)
                {
                    sMensajeError = "Ha ocurrido un inconveniente al obtener parametros de envio de correo.";
                    return;
                }
            }
            else
            {
                sMensajeError = sError;
                return;
            }

            string sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
            sAsunto = sAsunto.Replace("r¿d", "réd");

            string sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString()
                .Replace("encabezado", dsDatosEmail.Tables[0].Rows[0]["imagen_encabezado_empresa"].ToString())
                .Replace("{{CuerpoMensaje}}", "Estimado(a) Socio(a) en el archivo adjunto encontrará la solicitud del pago de crédito. Gracias por su confianza.");
            sCuerpo = sCuerpo.Replace("pagina_web", dsDatosEmail.Tables[0].Rows[0]["pagina_web"].ToString());
            sCuerpo = sCuerpo.Replace("email_contactenos", dsDatosEmail.Tables[0].Rows[0]["email_contactenos"].ToString());
            sCuerpo = sCuerpo.Replace("pv_titulo", "Solicitud de pago de Crédito");

            EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", correoSocio,
                                                        dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                                        dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), "Solicitud de pago de Crédito",
                                                        sCuerpo, base64Pdf, out sMensajeError);

            // Auditoria de envio de correo
            clsAhorroSmart smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            smart.GrabarAuditoriaEnvioCorreo(correoSocio, sAsunto, "Términos y Condiciones Pagos Crédito Web", sCuerpo, "4", out sPVError, out sError);
            if (sMensajeError.Length != 0)
            {
                return;
            }
        }
        catch
        {
            mensajeError = "Ocurrio un problema al intentar enviar correo electronico.";
        }
    }

    private void EnvioEmail(string sCorreoEnvia, string sRemitente, string sEmailDestino, string sSerCorreoSaliente, string sPuerto,
                                           string sSSL, string sWebMailPass, string sAsunto, string sEstructurasMensaje, string base64pdf,
                                           out string sMensajeError)
    {
        sMensajeError = "";

        try
        {

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.From = new System.Net.Mail.MailAddress(sCorreoEnvia, sRemitente, Encoding.UTF8);

            char[] delimiterCharsD = { ',' };
            string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

            for (int i = 0; i < wordsDes.Length; i++)
            {
                mail.To.Add(wordsDes[i]);
            }

            //Configurando el cliente SMTP
            System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            client.Host = sSerCorreoSaliente;
            client.Port = Convert.ToInt16(sPuerto);
            client.EnableSsl = Convert.ToBoolean(sSSL);
            client.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = true;
            client.Credentials = new System.Net.NetworkCredential(sCorreoEnvia, sWebMailPass);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

            //Enviando correo
            mail.Subject = sAsunto;
            mail.IsBodyHtml = true;

            string IMG = sEstructurasMensaje;

            System.Net.Mail.AlternateView ImageEn = System.Net.Mail.AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Text.Html);
            
            mail.AlternateViews.Add(ImageEn);
            
            if (!string.IsNullOrEmpty(base64pdf))
            {
                byte[] bytes = Convert.FromBase64String(base64pdf);
                mail.Attachments.Add(new System.Net.Mail.Attachment(new MemoryStream(bytes), "DocumentoPdf.pdf", MediaTypeNames.Application.Octet));
            }
            

            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object s, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };

            client.Send(mail);
        }
        catch
        {
            sMensajeError = "Ocurrio un error al intentar enviar correo.";
        }
    }

    public void generarCorreoNotificacion(string subject, string body, ComprobPagoCredito comprobante,  string cuotas, string mensajesms, out string mensajeError)
    {
        mensajeError = string.Empty;
        try
        {
            
            Socio socio = new RecursosSocios().ObtenerDatosSocio(_sesion.CodigoSocio);
            if (string.IsNullOrEmpty(socio.Email))
            {
                mensajeError = "No se ha podido obtener el email del socio";
                return;
            }
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsDatosEmail = pagosCred.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=9", out sError);
            if (sError.Length == 0)
            {
                if (dsDatosEmail.Tables[0].Rows.Count == 0)
                {
                    sMensajeError = "Ha ocurrido un inconveniente al obtener parametros de envio de correo.";
                    return;
                }
            }
            else
            {
                sMensajeError = sError;
                return;
            }

            // genrar comprobante PDf

            string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
            String dir = Path.GetDirectoryName(path);
            string comprobanteTemplate = dir + "\\ComprobantePagoCredito.html";

            if (Directory.Exists(dir))
            {
                FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);

                var sr = new StreamReader(fs, Encoding.UTF8);
                string templatePagoServicios = sr.ReadToEnd();

                fs.Close();
                CultureInfo cultures = new CultureInfo("en-US");

                
                templatePagoServicios = templatePagoServicios.Replace("[socio]", comprobante.NombreSocio);
                templatePagoServicios = templatePagoServicios.Replace("[fechapago]", comprobante.FechaPago);
                templatePagoServicios = templatePagoServicios.Replace("[cuotascanceladas]", cuotas);
                templatePagoServicios = templatePagoServicios.Replace("[numerocredito]", comprobante.NroCredito.ToString());
                templatePagoServicios = templatePagoServicios.Replace("[capital]","$" + comprobante.Capital.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[interes]", "$" + comprobante.Interes.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[interesdistribuido]", "$" + comprobante.InteresDistribuido.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[mora]", "$" + comprobante.Mora.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[rubros]", "$" + comprobante.Rubros.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[notificacion]", "$" + comprobante.Notificacion.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[costojudicial]", "$" + comprobante.CostoJudicial.ToString("#####0.00"));
                templatePagoServicios = templatePagoServicios.Replace("[valorpagado]", "$" + comprobante.ValorPagado.ToString("#####0.00"));

                string tabla = "";
                                
                if (subject == "ANTICIPO PAGO DE DEUDA")
                {
                    templatePagoServicios = templatePagoServicios.Replace("[titulo]", "ANTICIPO PAGO DE CUOTA");
                    tabla = "<tr><th> CUOTAS PENDIENTES:</th><td>" + comprobante.CuotasPendientesTotalString + "</td></tr>" +
                    "<tr><th> CAPITAL PENDIENTE:</th><td>$ " + comprobante.CapitalPendiente.ToString("#####0.00") + "</td></tr>" +
                    "<tr><th> PRIMERA CUOTA VENCE:</th><td>" + comprobante.FechaPrimeraCuotaPendiente + "</td></tr>";
                } else
                {
                    templatePagoServicios = templatePagoServicios.Replace("[titulo]", "PRECANCELACIÓN DE CRÉDITO");
                }

                templatePagoServicios = templatePagoServicios.Replace("[anticipocuotas]", tabla);
                
                // instantiate a html to pdf converter object
                HtmlToPdf converter = new HtmlToPdf();
                // create a new pdf document converting an url
                SelectPdf.PdfDocument doc = converter.ConvertHtmlString(templatePagoServicios);

                byte[] fileContents = null;
                using (MemoryStream stream = new MemoryStream())
                {
                    doc.Save(stream);
                    fileContents = stream.ToArray();
                    doc.Close();
                }

                System.IO.Stream fio = new MemoryStream(fileContents);
                System.IO.BinaryReader br = new System.IO.BinaryReader(fio);
                Byte[] bytes = br.ReadBytes((Int32)fio.Length);
                string documento64String = Convert.ToBase64String(bytes, 0, bytes.Length);

                EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", socio.Email,
                                                        dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                                        dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), subject,
                                                        body, documento64String, out sMensajeError);

                clsAhorroSmart smart = new clsAhorroSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                smart.GrabarAuditoriaEnvioCorreo(socio.Email, subject, "Notificacion Pagos Crédito", body, "4", out sPVError, out sError);

                // envio de SMS
                clsPagosCredito pagosCredSMS = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                pagosCredSMS = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                pagosCredSMS.notificarSMSPagoCredito(mensajesms, socio.Celular);

            }
            else
            {
                throw new Exception("Plantilla de comprobante no encontrada");
            }

        }
        catch
        {
            mensajeError = "Ocurrio un problema al intentar enviar correo electronico.";
        }
    }

    public clsRespuestasJSON<TerminosCredito> ObtenerTermsCondPrecancelaPopUp(long numeroCredito)
    {
        clsRespuestasJSON<TerminosCredito> respuesta = new clsRespuestasJSON<TerminosCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);

            DataTable dt = pagosCred.ObtenerDatosTerminosCondiciones(codigoSocio, numeroCredito, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES PRECANCELA PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES PRECANCELA PAGOS CREDITO",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }
            // Informacion para POPup en terminos y condicones
            TerminosCredito terminos = new TerminosCredito();
            terminos.Titulo = "SOLICITUD DE PRECANCELACIÓN DE CRÉDITO";

            var bodyContrato ="Fecha: "+ DateTime.Now.ToString("dd/MM/yyyy") + "<br><br>" +
                              "GERENTE GENERAL CREA LTDA <br><br>" +
                              "<p> Por medio del presente yo <strong>" + dt.Rows[0]["apellidos"].ToString() + " " + dt.Rows[0]["nombres"].ToString() + "</strong>" +
                              " ante usted, solicito la pre-cancelación del crédito (s) N° <strong>" + numeroCredito.ToString() + "</strong> otorgado en la fecha <strong>" +
                              Convert.ToDateTime(dt.Rows[0]["fecha_credito"].ToString()).ToString("dd/MM/yyyy") + "</strong>" +
                              " que mantengo en esta institución, además solicito la devolución (en caso de tenerlas), de los valores correspondientes a Ahorro Encaje por <strong> $ " +
                              decimal.Parse(dt.Rows[0]["valor_encaje"].ToString()).ToString("#####0.00") + "</strong> </p>" +
                              "<br><br>Atentamente,<br>" +
                              "<strong> " + dt.Rows[0]["nombres"].ToString() + " " + dt.Rows[0]["apellidos"].ToString() + " </strong> <br>" +
                              "<strong> ID: " + dt.Rows[0]["cedula"].ToString() +"</strong>";
            terminos.Texto = bodyContrato;
            respuesta.sPayload = terminos;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TERMINOS CONDICIONES PRECANCELA PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<TerminosCredito> ObtenerTermsCondAnticipoCuotasPopUP(long numeroCredito, decimal valorAnticipo)
    {
        clsRespuestasJSON<TerminosCredito> respuesta = new clsRespuestasJSON<TerminosCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);

            DataTable dt = pagosCred.ObtenerDatosTerminosCondiciones(codigoSocio, numeroCredito, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES ANTICIPO PAGOS CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "TERMINOS CONDICIONES ANTICIPO PAGOS CREDITO",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }
   
            // Informacion para POPup en terminos y condicones
            TerminosCredito terminos = new TerminosCredito();
            terminos.Titulo = "SOLICITUD DE ADELANTO DE CUOTAS DE CRÉDITO";

            var bodyContrato = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy") + "<br><br>" +
                              "GERENTE GENERAL CREA LTDA <br><br>" +
                              "<p> Por medio del presente yo <strong>" + dt.Rows[0]["apellidos"].ToString() + "</strong>" +
                              ". Socio de la Cooperativa de Ahorro y Crédito CREA Ltda., solicito realizar el pago anticipado de $ <strong>" + valorAnticipo.ToString("#####0.00") + "</strong>"+
                              " a mi crédito N° <strong>" + numeroCredito.ToString() + "</strong> que mantengo en la institución." +
                              "<br><br>Atentamente,<br>" +
                              "<strong> " + dt.Rows[0]["apellidos"].ToString() + " </strong> <br>" +
                              "<strong> ID: " + dt.Rows[0]["cedula"].ToString() + "</strong>";
            terminos.Texto = bodyContrato;
            respuesta.sPayload = terminos;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar los terminos y condiciones. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TERMINOS CONDICIONES ANTICIPO PAGOS CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<bool> VerificacionPagoAnticipoCuotasCreditoMes(long nroCredito)
    {
        clsRespuestasJSON<bool> respuesta = new clsRespuestasJSON<bool>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = true };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            int numCuotasPagadas = pagosCred.VerificacionPagoAnticipoCuotasCreditoMes(nroCredito, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo validar si hay anticipos. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "VERIFICACION PAGO ANTICIPO DE CUOTAS CREDITO POR MES",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }
            else
            {
                if (numCuotasPagadas > 0)//si es mayor a cero se bloquea
                {
                    respuesta.sPayload = true;
                }
                else
                {
                    respuesta.sPayload = false;
                }
            }
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo verificar si existen pagos este mes. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VERIFICACION PAGO ANTICIPO DE CUOTAS CREDITO POR MES",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<bool> VerificacionAccesoAnticipoCredito(string codigoSocio)
    {
        clsRespuestasJSON<bool> respuesta = new clsRespuestasJSON<bool>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = false };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsPagosCredito pagosCred = new clsPagosCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            int tieneAcceso = pagosCred.VerificacionAccesoAnticipoCredito(codigoSocio, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudo validar el aceeso.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "VERIFICACION ACCESO ANTICIPO DE CREDITO",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }
            else
            {
                if (tieneAcceso > 0)// si es mayor a cero tiene acceso caso contrario no tiene acceso
                {
                    respuesta.sPayload = true;
                }
                else
                {
                    respuesta.sPayload = false;
                }
            }
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo validar el aceeso.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VERIFICACION ACCESO ANTICIPO DE CREDITO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }


}