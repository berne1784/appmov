using CapaConsultas.Modelos;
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
using System.Threading;
using System.Web.Script.Serialization;
using CapaWebServicesREGCIVIL;
using System.Net;
using System.IO;
using System.Text;
using CapaDeDatosVimaCoopV4;

public class RecursosCreditoSmart : RecursosBaseService
{
    private readonly Sesion _sesion;
    public RecursosCreditoSmart(Sesion sesion) : base()
    {
        _sesion = sesion;
    }

    public clsRespuestasJSON<DatosMaximosProductoCredito> ObtenerDatosMaximosProducto(int codigoProducto)
    {
        clsRespuestasJSON<DatosMaximosProductoCredito> respuesta = new clsRespuestasJSON<DatosMaximosProductoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosProducto = credSmart.ObtenerDatosMaximosProducto(codigoProducto, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                respuesta.sPayload = datosProducto;
                return respuesta;
            }

            if (datosProducto == null)
            {

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

                LogError.LogFile(new ErrorParams { Forma = "DATOS PRODUCTO CREDITO SMART", Mensaje = respuesta.sRespuesta.DescripcionError, IdDispositivo = "APP", Plataforma = "APP", Error = sPVError });

                return respuesta;
            }

            //LogError.LogFile(new ErrorParams {Forma = "DATOS PRODUCTO CREDITO SMART",Mensaje = "Se consulto correctamente los valos máximos para crédito smart",IdDispositivo = "APP",Plataforma = "APP",Error = sPVError});

            // Registro de auditoria credito smart PASO 1 - 1 
            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO 3-1", "Consulta Montos Credito Smart",
               "", "Pantalla Datos Producto", respuesta.sRespuesta.DescripcionError, "", "APP");

            respuesta.sPayload = datosProducto;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los datos del producto Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DATOS PRODUCTO CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<DatosMaximosProductoCredito> ObtenerRangoDatosMaximosCredito(decimal montoSol)
    {
        clsRespuestasJSON<DatosMaximosProductoCredito> respuesta = new clsRespuestasJSON<DatosMaximosProductoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosProducto = credSmart.ObtenerRangoDatosMaximosCredito(montoSol, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                respuesta.sPayload = datosProducto;
                return respuesta;
            }

            if (datosProducto == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta.sRespuesta.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{Forma = "DATOS PRODUCTO CREDITO SMART", Mensaje = "Datos Rangos Maximos Credito Smart consultados correctamente",IdDispositivo = "APP",Plataforma = "APP",Error = sPVError});

            respuesta.sPayload = datosProducto;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los datos del producto Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DATOS PRODUCTO CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<int> ObtenerPlazoMaximo(decimal montoSolicitado, decimal codigoSocio)
    {
        clsRespuestasJSON<int> respuesta = new clsRespuestasJSON<int>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = 0 };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición.";
        return respuesta;


        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosPlazo = credSmart.ObtenerPlazoMaximo(montoSolicitado, codigoSocio, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PLAZO CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
               "Si es empleado 60 meses", "Pantalla Datos del Producto", "", sError, "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PLAZO CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
              "Si es empleado 60 meses", "Pantalla Datos del Producto", "", sPVError, "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                respuesta.sPayload = datosPlazo;
                return respuesta;
            }

            if (datosPlazo == -1)
            {
                respuesta.sPayload = datosPlazo;
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del plazo Credito Smart.";

                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta.sRespuesta.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
                    "Si es empleado 60 meses", "Pantalla Datos del Producto", "", "No se pudieron obtener los datos del plazo Credito Smart.", "APP");

                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{Forma = "DATOS PRODUCTO CREDITO SMART",Mensaje = "Consulta Plazo Máximo consultado correctamente",IdDispositivo = "APP",Plataforma = "APP",Error = sPVError});

            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
                    "Si es empleado 60 meses", "Pantalla Datos del Producto", "Consulta Plazo Máximo consultado correctamente: " + datosPlazo, "", "APP");
            respuesta.sPayload = datosPlazo;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los datos del plazo Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DATOS PLAZO CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<int> ObtenerProdPlazoMaximo(decimal montoSolicitado, decimal codigoSocio, decimal codigoProducto)
    {
        clsRespuestasJSON<int> respuesta = new clsRespuestasJSON<int>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = 0 };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "Petición no procesada";
        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosPlazo = credSmart.ObtenerProdPlazoMaximo(montoSolicitado, codigoSocio, codigoProducto, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PLAZO CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
               "Si es empleado 60 meses", "Pantalla Datos del Producto", "", sError, "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PLAZO CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
              "Si es empleado 60 meses", "Pantalla Datos del Producto", "", sPVError, "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                respuesta.sPayload = datosPlazo;
                return respuesta;
            }

            if (datosPlazo == -1)
            {
                respuesta.sPayload = datosPlazo;
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del plazo Credito Smart.";

                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta.sRespuesta.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
                    "Si es empleado 60 meses", "Pantalla Datos del Producto", "", "No se pudieron obtener los datos del plazo Credito Smart.", "APP");

                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{Forma = "DATOS PRODUCTO CREDITO SMART",Mensaje = "Consulta Plazo Máximo consultado correctamente",IdDispositivo = "APP",Plataforma = "APP",Error = sPVError});

            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO PLAZO MAXIMO", "Consulta Plazo maximo por monto",
                    "Si es empleado 60 meses", "Pantalla Datos del Producto", "Consulta Plazo Máximo consultado correctamente: " + datosPlazo, "", "APP");
            respuesta.sPayload = datosPlazo;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los datos del plazo Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DATOS PLAZO CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON ejecutarAnalisisDatosSocio(string cedulaSocio)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            LogError.LogFile(new ErrorParams
            {
                Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",
                Mensaje = "Calling Python script with arguments: " + cedulaSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = ""
            });
            var resultado = credSmart.ejecutarPython(cedulaSocio, out sMensajeError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sMensajeError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                if (sMensajeError != "DONE CONTROLLER BD\n\nDONE CONTROLLER MACHINE LEARNING\n\n")
                {
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
            }

            if (!resultado)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",
                    Mensaje = "Calling Python script with arguments: " + cedulaSocio,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = "No se pudo procesar los datos del socio para Credito Smart."
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = "No se pudo procesar los datos del socio para Credito Smart.";
                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",Mensaje = "Calling Python script with arguments: " + cedulaSocio,IdDispositivo = "APP",Plataforma = "APP",Error = "Procesado correctamente el analisis de datos para Credito Smart."});

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = "Procesado correctamente el analisis de datos para Credito Smart.";
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo procesar los datos del socio para Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",
            });

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
        return respuesta;
    }

    public clsRespuestasJSON<DatosProductoCredito> ObtenerDatosProducto(int codigoProducto, long codigoSocio, int tipoCredito)
    {


        clsRespuestasJSON<DatosProductoCredito> respuesta = new clsRespuestasJSON<DatosProductoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

        return respuesta;


        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosProducto = credSmart.ObtenerDatosProducto(codigoProducto, codigoSocio, tipoCredito, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                respuesta.sPayload = datosProducto;
                return respuesta;
            }

            if (datosProducto == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta.sRespuesta.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                return respuesta;
            }

            //LogError.LogFile(new ErrorParams {Forma = "DATOS PRODUCTO CREDITO SMART",Mensaje = "Score Socio Interno consultado correctamente",IdDispositivo = "APP",Plataforma = "APP",Error = sPVError});

            respuesta.sPayload = datosProducto;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los datos del producto Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DATOS PRODUCTO CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<DatosProductoSocioCredito> ObtenerDatosProductoSocio(int codigoProducto, long codigoSocio, int tipoCredito)
    {
        clsRespuestasJSON<DatosProductoSocioCredito> respuesta = new clsRespuestasJSON<DatosProductoSocioCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";
        return respuesta;

        try
        {

            //Responder Error para detener Credito Smart



            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosProducto = credSmart.ObtenerDatosProductoSocio(codigoProducto, codigoSocio, tipoCredito, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 4-1", "Validaciones Datos Producto Socio",
                 "validaciones PK_EQUIFAX_CREDITO.P_DATOS_PRODUCTO_V2", "Pantalla Nuevo Credito", "", sError, "APP");

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 4-2", "Validaciones Datos Producto Socio",
                "validaciones PK_EQUIFAX_CREDITO.P_DATOS_PRODUCTO_V2", "Pantalla Nuevo Credito", "", sPVError, "APP");

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                respuesta.sPayload = datosProducto;
                return respuesta;
            }

            if (datosProducto == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta.sRespuesta.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 4-3", "Validaciones Datos Producto Socio",
               "validaciones PK_EQUIFAX_CREDITO.P_DATOS_PRODUCTO_V2", "Pantalla Nuevo Credito", "", "No se pudieron obtener los datos del producto Credito Smart.", "APP");
                return respuesta;
            }

            //LogError.LogFile(new ErrorParams {Forma = "DATOS PRODUCTO CREDITO SMART",Mensaje = "Consulta nuevo score interno socio consultado correctamente",IdDispositivo = "APP",Plataforma = "APP",Error = sPVError});

            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 4-4", "Validaciones Datos Producto Socio",
             "validaciones PK_EQUIFAX_CREDITO.P_DATOS_PRODUCTO_V2", "Parametros: MI" + datosProducto.MontoMinimo + " MX: " + datosProducto.MontoMaximo + " PLM: " + datosProducto.PlazoMesesMaximo + " INT: " + datosProducto.TasaInteres, "Es Aprobado:" + datosProducto.EsAprobado, "Mensaje: " + datosProducto.MensajeAnalisis, "APP");

            respuesta.sPayload = datosProducto;
            return respuesta;


        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los datos del producto Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DATOS PRODUCTO CREDITO SMART",
            });

            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 4-5", "Validaciones Datos Producto Socio",
            "validaciones PK_EQUIFAX_CREDITO.P_DATOS_PRODUCTO_V2", "Pantalla Nuevo Credito", "", sMensajeError, "APP");

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public int getScore(long codigoSocio, string cedulaSocio, decimal montoSolicitado, int plazoMeses, int codigoProducto, decimal tasaInteres, string plataforma,
                        out string sCodigoError, out string sDescripcionError, out string sSegmentacion)
    {
        sCodigoError = "";
        sDescripcionError = "";
        sSegmentacion = "";
        var iScore = 0;
        try
        {


            var recursosEquifax = new RecursosEquifax();
            iScore = recursosEquifax.ObtenerScoreDeudorTablas(codigoSocio, montoSolicitado, out sSegmentacion);
            if (iScore == -1)
            {
                sCodigoError = "1";
                sDescripcionError = "[Tablas] Ha ocurrido un error al consultar score del socio.";

                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = sDescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sCodigoError
                });

                // Registro de auditoria credito smart PASO 1 - 1 
                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 1-1", "Consulta Tabla Equifax LinCRE",
                   "Valida registro existente de 15 dias", "Pantalla Nuevo Credito", sSegmentacion + " - Score: " + iScore, sDescripcionError, plataforma);

                return iScore;
            }
            else
            {
                // Registro de auditoria credito smart PASO 1 - 2 
                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 1-2", "Consulta Tabla Equifax LinCRE",
                 "Valida registro existente de 15 dias", "Pantalla Nuevo Credito", sSegmentacion + " - Score: " + iScore, sDescripcionError, plataforma);
            }

            //Aqui valida que este en la tabla Equi_cred_resumen, caso contrario le envía nuevamente a consultar
            int existe = recursosEquifax.ExisteResumenCliente(codigoSocio);

            // Registro de auditoria credito smart PASO 1 - 3 
            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 1-3", "Verifica resumen de socio equifax e informacion interna",
                 "Si existe resumen de 15 dias", "Pantalla Nuevo Credito", "Total Registros: " + existe.ToString(), "", plataforma);

            // Si no esta registrado el score todavia
            if (iScore == 0 || existe == 0)
            {
                var credenciales = recursosEquifax.ObtenerCredenciales();
                if (credenciales == null)
                {
                    sCodigoError = "1";
                    sDescripcionError = "No se pudieron obtener usuario y clave de equifax.";

                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Mensaje = sDescripcionError + " | Cédula: " + cedulaSocio,
                        Forma = "CONSULTAR SCORE EQUIFAX - CREDITO SMART",

                    });
                    return iScore;
                }

                // Codigo de grupo es 2 porque es el grupo al que pertenece el Credito Smart
                var datosCreditoEquifax = recursosEquifax.ObtenerDatosCreditoEquifax(codigoProducto, 2, codigoSocio);
                if (datosCreditoEquifax == null)
                {
                    sCodigoError = "1";
                    sDescripcionError = "No se pudo obtener los datos del socio para consultar equifax.";

                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Mensaje = sDescripcionError + " | Cédula: " + cedulaSocio,
                        Forma = "CONSULTAR SCORE EQUIFAX - CREDITO SMART",
                    });
                    return iScore;
                }

                string resultadoConsulta = "";
                iScore = recursosEquifax.ObtenerScoreDeudorEquifax(credenciales, cedulaSocio, datosCreditoEquifax, montoSolicitado, plazoMeses,
                    tasaInteres, out resultadoConsulta, codigoSocio.ToString(), out sSegmentacion);

                // Si hay error al consumir equifax
                if (iScore == -1)
                {
                    sCodigoError = "1";
                    sDescripcionError = "No se pudo obtener el score del socio WS Equifax. Vuelva a intentarlo más tarde.";

                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Mensaje = sDescripcionError + " | Cédula: " + cedulaSocio,
                        Forma = "CONSULTAR SCORE EQUIFAX - CREDITO SMART",

                    });

                    // Registro de auditoria credito smart PASO 1 - 4
                    this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 1-4", "Consulta WS Equifax",
                       "Consulta informacion de Socio", "Pantalla Nuevo Credito", sSegmentacion + " - Score: " + iScore, sDescripcionError, plataforma);
                    return iScore;
                }
                else
                {
                    // Registro de auditoria credito smart PASO 1 - 5
                    this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 1-5", "Consulta WS Equifax",
                       "Consulta informacion de Socio", "Pantalla Nuevo Credito", sSegmentacion + " - Score: " + iScore, sDescripcionError, plataforma);
                }

            }

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Mensaje = "Consulta Equifax ejecutada correctamente | Cédula: " + cedulaSocio,
                Forma = "CONSULTAR SCORE EQUIFAX - CREDITO SMART",

            });

            return iScore;
        }
        catch (Exception ex)
        {
            sCodigoError = "1";
            sDescripcionError = "No se pudo obtener el score del socio WS Equifax. Vuelva a intentarlo más tarde.";

            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 1-6", "Consulta Score WS Equifax",
                "Validacion de Exception", "Pantalla Nuevo Credito", "", ex.Message, plataforma);

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sDescripcionError + " | " + sMensajeError,
                Forma = "CONSULTAR SCORE EQUIFAX - CREDITO SMART",
            });

        }
        return iScore;
    }


    public clsRespuestasJSON<DatosScoreCredito> ConsultarScoreEquifax(long codigoSocio, string cedulaSocio, int codigoProducto,
                                                         decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma)
    {
        clsRespuestasJSON<DatosScoreCredito> respuesta = new clsRespuestasJSON<DatosScoreCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        string sCodigoError, sDescripcionError, sSegmentacion = "";
        var score = getScore(codigoSocio, cedulaSocio, montoSolicitado, plazoMeses, codigoProducto, tasaInteres, plataforma, out sCodigoError, out sDescripcionError, out sSegmentacion);

        if (!string.IsNullOrEmpty(sCodigoError))
        {
            respuesta.sRespuesta.CodigoError = sCodigoError;
            respuesta.sRespuesta.DescripcionError = sDescripcionError;
            return respuesta;
        }

        var datosScoreCredito = new DatosScoreCredito();
        datosScoreCredito.MontoMaximo = montoSolicitado; //OLD 5000 quemado
        datosScoreCredito.PlazoMesesMaximo = plazoMeses;
        datosScoreCredito.Score = score.ToString();
        datosScoreCredito.Segmentacion = sSegmentacion;

        respuesta.sPayload = datosScoreCredito;
        return respuesta;
    }


    public clsRespuestasJSON<DatosScoreCredito> ObtenerScoreEquifax(long codigoSocio, string cedulaSocio, int codigoProducto,
                                                         decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma)
    {
        clsRespuestasJSON<DatosScoreCredito> respuesta = new clsRespuestasJSON<DatosScoreCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        string sCodigoError, sDescripcionError, sSegmentacion = "";
        RecursosEquifax equi = new RecursosEquifax();
        var score = equi.getScoreEquifaxNew(codigoSocio.ToString(), out sCodigoError, out sDescripcionError, out sSegmentacion);
        //var score = getScore(codigoSocio, cedulaSocio, montoSolicitado, plazoMeses, codigoProducto, tasaInteres, plataforma, out sCodigoError, out sDescripcionError, out sSegmentacion);

        if (!string.IsNullOrEmpty(sCodigoError))
        {
            LogError.LogFile(new ExceptionParams { CodigoSocio = codigoSocio.ToString(), Forma = "WS_GENERAL", Mensaje = sDescripcionError, IdDispositivo = "APP", Plataforma = "APP" });
            respuesta.sRespuesta.CodigoError = sCodigoError;
            respuesta.sRespuesta.DescripcionError = sDescripcionError;
            return respuesta;
        }

        var datosScoreCredito = new DatosScoreCredito();
        datosScoreCredito.MontoMaximo = montoSolicitado; //quemado
        datosScoreCredito.PlazoMesesMaximo = plazoMeses;
        datosScoreCredito.Score = score.ToString();
        datosScoreCredito.Segmentacion = sSegmentacion;

        respuesta.sPayload = datosScoreCredito;
        return respuesta;
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma)
    {
        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";

        return respuesta;


        string sCodigoError = "", sDescripcionError = "", sSegmentacion = "";

        RecursosEquifax equi = new RecursosEquifax();

        //Realizo una espera hasta obetner el score interno
        int score = getScore(codigoSocio, cedulaSocio, montoSolicitado, plazoMeses, codigoProducto, tasaInteres, plataforma, out sCodigoError, out sDescripcionError, out sSegmentacion);

        if (!string.IsNullOrEmpty(sCodigoError))
        {
            respuesta.sRespuesta.CodigoError = sCodigoError;
            respuesta.sRespuesta.DescripcionError = sDescripcionError;

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",Mensaje = sDescripcionError,IdDispositivo = "APP",Plataforma = "APP",Error = sCodigoError});

            return respuesta;
        }

        // Continua proceso para obtener veredicto y requisitos
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var veredictoRequisitos = credSmart.ObtenerRequisitos(codigoProducto, codigoSocio, tipoCredito, score, montoSolicitado, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",Mensaje = sDescripcionError,IdDispositivo = "APP",Plataforma = "APP",Error = "Veredicto ejecutado correctamente"});

            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sPayload = veredictoRequisitos;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los requisitos del Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma)
    {
        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No proceso petico";
        return respuesta;


        string sCodigoError = "", sDescripcionError = "", sSegmentacion = "";

        RecursosEquifax equi = new RecursosEquifax();

        //Realizo una espera hasta obetner el score interno
        int score = equi.getScoreEquifaxNew(codigoSocio.ToString(), out sCodigoError, out sDescripcionError, out sSegmentacion);

        if (!string.IsNullOrEmpty(sCodigoError))
        {
            respuesta.sRespuesta.CodigoError = sCodigoError;
            respuesta.sRespuesta.DescripcionError = sDescripcionError;

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                Mensaje = sDescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sCodigoError
            });
            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
              "", "Pantalla Datos Producto", "", sDescripcionError, "APP");
            return respuesta;
        }

        // Continua proceso para obtener veredicto y requisitos
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var veredictoRequisitos = credSmart.ObtenerNewRequisitos(codigoProducto, codigoSocio, tipoCredito, score, montoSolicitado, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", "", sError, "APP");

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", "", sPVError, "APP");

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",Mensaje = sDescripcionError,IdDispositivo = "APP",Plataforma = "APP",Error = "Veredicto ejecutado correctamente"});

            RequisitoCreditoSmart[] v1 = veredictoRequisitos.Requisitos.ToArray();

            for (int i = 0; i < v1.Length; i++)
            {
                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", v1[i].Cumple.ToString() + " - " + v1[i].Descripcion.ToString(), v1[i].Mensaje, "APP");
            }



            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                "", "Pantalla Datos Producto", "FINAL: " + veredictoRequisitos.MensajeNoCumple, veredictoRequisitos.CumpleRequisitos.ToString(), "APP");

            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sPayload = veredictoRequisitos;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los requisitos del Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos2(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, string numCredNovado1, string numCredNovado2, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma)
    {
        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        string sCodigoError = "", sDescripcionError = "", sSegmentacion = "";

        RecursosEquifax equi = new RecursosEquifax();

        //Realizo una espera hasta obetner el score interno
        int score = equi.getScoreEquifaxNew(codigoSocio.ToString(), out sCodigoError, out sDescripcionError, out sSegmentacion);

        if (!string.IsNullOrEmpty(sCodigoError))
        {
            respuesta.sRespuesta.CodigoError = sCodigoError;
            respuesta.sRespuesta.DescripcionError = sDescripcionError;

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                Mensaje = sDescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sCodigoError
            });
            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
              "", "Pantalla Datos Producto", "", sDescripcionError, "APP");
            return respuesta;
        }

        // Continua proceso para obtener veredicto y requisitos
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var veredictoRequisitos = credSmart.ObtenerNewRequisitos2(codigoProducto, codigoSocio, tipoCredito, numCredNovado1, numCredNovado2, score, montoSolicitado, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", "", sError, "APP");

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", "", sPVError, "APP");

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",Mensaje = sDescripcionError,IdDispositivo = "APP",Plataforma = "APP",Error = "Veredicto ejecutado correctamente"});

            RequisitoCreditoSmart[] v1 = veredictoRequisitos.Requisitos.ToArray();

            for (int i = 0; i < v1.Length; i++)
            {
                this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", v1[i].Cumple.ToString() + " - " + v1[i].Descripcion.ToString(), v1[i].Mensaje, "APP");
            }



            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                "", "Pantalla Datos Producto", "FINAL: " + veredictoRequisitos.MensajeNoCumple, veredictoRequisitos.CumpleRequisitos.ToString(), "APP");

            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sPayload = veredictoRequisitos;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los requisitos del Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<MensajesMETA> ObtenerMensajesCreditoPreApro(decimal codigoSocio)
    {
        clsRespuestasJSON<MensajesMETA> respuesta = new clsRespuestasJSON<MensajesMETA>()
        {
            sRespuesta = new clsRespuestasJSON { CodigoError = "0" },
            sPayload = new MensajesMETA
            {
                Mensaje = "",
                MostrarMensaje = false,
                MetaData = "https://www.youtube.com/watch?v=YELy2_3xipA",
                MetaName = "Más información"
            }
        };

        // Continua proceso para obtener veredicto y requisitos
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var mensaje = credSmart.ObtenerMensajesCreditoPreAprob(1, codigoSocio, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "MENSAJES CREDITO PREAPROBADO",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "MENSAJES CREDITO PREAPROBADO",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sPayload.MostrarMensaje = mensaje.Length > 0;
            respuesta.sPayload.Mensaje = mensaje;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los mensajes del credito preaprobado.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "MENSAJES CREDITO PREAPROBADO",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    /// <summary>
    /// Obtiene los tipos de garantias para el credito smart. Es obligatorio usar JWT
    /// </summary>
    /// <returns></returns>
    public clsRespuestasJSON<List<CredTipoGarantia>> ObtenerTiposGarantias()
    {
        clsRespuestasJSON<List<CredTipoGarantia>> respuesta = new clsRespuestasJSON<List<CredTipoGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";
        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            List<CredTipoGarantia> tiposGarantia = lineaCredito.ObtenerTiposGarantia(codigoSocio, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener los tipos de garantias. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART TIPOS GARANTIAS",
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
                sMensajeError = "[sPVError] No se pudieron obtener los tipos de garantias. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART TIPOS GARANTIAS",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = tiposGarantia;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los tipos de garantias. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART TIPOS GARANTIAS",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }


    public clsRespuestasJSON<List<CredTipoGarantia>> ObtenerTiposGarantiasSocio(string tipoCredito, decimal sNumeroCredNovado1, decimal sNumeroCredNovado2)
    {
        clsRespuestasJSON<List<CredTipoGarantia>> respuesta = new clsRespuestasJSON<List<CredTipoGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";
        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            List<CredTipoGarantia> tiposGarantia = lineaCredito.ObtenerTiposGarantiasSocio(codigoSocio, tipoCredito, sNumeroCredNovado1, sNumeroCredNovado2, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener los tipos de garantias. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART TIPOS GARANTIAS",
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
                sMensajeError = "[sPVError] No se pudieron obtener los tipos de garantias. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART TIPOS GARANTIAS",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.sPayload = tiposGarantia;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los tipos de garantias. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART TIPOS GARANTIAS",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    /// <summary>
    /// Obtiene las garantias disponibles para el credito smart. Es obligatorio usar JWT
    /// </summary>
    /// <returns></returns>
    public clsRespuestasJSON<List<CredGarantia>> ObtenerGarantiasDisponibles(int codigoProducto)
    {
        clsRespuestasJSON<List<CredGarantia>> respuesta = new clsRespuestasJSON<List<CredGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";
        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            List<CredGarantia> garantias = lineaCredito.ObtenerGarantiasDisponibles(codigoSocio, codigoProducto, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener las garantias. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART GARANTIAS DISPONIBLES",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", sMensajeError, "", "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART GARANTIAS DISPONIBLES",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", sPVError, "", "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", "Lista Garantias disponibles  OK", "", "APP");
            respuesta.sPayload = garantias;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener las garantias. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART GARANTIAS DISPONIBLES",
            });
            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", "", sMensajeError, "APP");
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<CredGarantia>> ObtenerGarantiasDisponiblesTipo(int codigoProducto, int tipoCredito)
    {
        clsRespuestasJSON<List<CredGarantia>> respuesta = new clsRespuestasJSON<List<CredGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };


        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";
        return respuesta;

        try
        {
            var datosConexionBD = DatosConexionBD;
            clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            List<CredGarantia> garantias = lineaCredito.ObtenerGarantiasDisponiblesTipo(codigoSocio, codigoProducto, tipoCredito, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener las garantias. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART GARANTIAS DISPONIBLES",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", sMensajeError, "", "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            if (!string.IsNullOrEmpty(sPVError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "CREDITO SMART GARANTIAS DISPONIBLES",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", sPVError, "", "APP");
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", "Lista Garantias disponibles  OK", "", "APP");
            respuesta.sPayload = garantias;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener las garantias. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART GARANTIAS DISPONIBLES",
            });
            this.guardarRegistroFlujoCreditoSmartSocio(_sesion.CodigoSocio, "1", "", "PASO GARANTIAS", "Consulta Garantias Fisponible",
                    "", "Pantalla Datos Producto", "", sMensajeError, "APP");
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCondicionesGarantia(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, string numCredNovado1, string numCredNovado2, decimal refGarantia, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma)
    {
        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa peticón";
        return respuesta;


        string sCodigoError = "", sDescripcionError = "", sSegmentacion = "";

        RecursosEquifax equi = new RecursosEquifax();

        //Realizo una espera hasta obetner el score interno
        int score = equi.getScoreEquifaxNew(codigoSocio.ToString(), out sCodigoError, out sDescripcionError, out sSegmentacion);

        if (!string.IsNullOrEmpty(sCodigoError))
        {

            /*
            respuesta.sRespuesta.CodigoError = sCodigoError; 
            respuesta.sRespuesta.DescripcionError = sDescripcionError;
            */

            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                Mensaje = sDescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sCodigoError
            });
            this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
              "", "Pantalla Datos Producto", "", sDescripcionError, "APP");
            //return respuesta;
        }

        // Continua proceso para obtener veredicto y requisitos
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var veredictoRequisitos = credSmart.ObtenerNewCondicionesGarantia(codigoProducto, codigoSocio, tipoCredito, numCredNovado1, numCredNovado2, refGarantia, score, montoSolicitado, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                /*this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", "", sError, "APP");*/

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                /*this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                    "", "Pantalla Datos Producto", "", sPVError, "APP");*/

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",Mensaje = sDescripcionError,IdDispositivo = "APP",Plataforma = "APP",Error = "Veredicto ejecutado correctamente"});

            RequisitoCreditoSmart[] v1 = veredictoRequisitos.Requisitos.ToArray();

            for (int i = 0; i < v1.Length; i++)
            {
                /* this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                     "", "Pantalla Datos Producto", v1[i].Cumple.ToString() + " - " + v1[i].Descripcion.ToString(), v1[i].Mensaje, "APP");*/
            }

            /*this.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 5-1", "Consulta Veredicto Cumplimiento Requisitos",
                "", "Pantalla Datos Producto", "FINAL: " + veredictoRequisitos.MensajeNoCumple, veredictoRequisitos.CumpleRequisitos.ToString(), "APP");
            */

            respuesta.sRespuesta.CodigoError = "0";
            respuesta.sPayload = veredictoRequisitos;
            return respuesta;

        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudieron obtener los requisitos del Credito Smart.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "VEREDICTO Y REQUISITOS CREDITO SMART",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON VerificarCondicionCertAporta()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        respuesta.CodigoError = "1";
        respuesta.DescripcionError = "No procesa petición";
        return respuesta;
        try
        {
            var datosConexionBD = DatosConexionBD;
            clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            long codigoSocio = long.Parse(_sesion.CodigoSocio);
            bool cumple = lineaCredito.CumpleCondicionCertificadosAport(codigoSocio, out sPVError, out sMensajeError, out sError);

            if (!cumple)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    sMensajeError = "[sError] No se pudo verificar la condicion de certificados de aportacion. Por favor comunicarse con un asesor.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART VALIDACION CERTIFICADOS APORTACION",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART VALIDACION CERTIFICADOS APORTACION",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo verificar la condicion de certificados de aportacion. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART VALIDACION CERTIFICADOS APORTACION",
            });

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON GenerarCreditoSmartTemp(string codProd, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, out string numeroCred, string dispositivo, string plataforma, string tipoGarantia,
        string codProdGarantia, string refGarantia, string fechaPrimerPago, string cuentaDesembolso, string numCredNovado1, string numCredNovado2)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        numeroCred = string.Empty;

        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

        try
        {
            bool creditoOk = lineaCredito.GenerarCreditoSmartTemp(
                sCodigoProducto: codProd,
                sCodigoSocio: _sesion.CodigoSocio,
                sMontoSolicitado: montoSolicitado,
                sPlazoCuotas: plazoCuotas,
                sObservacionesDestEconomico: obsDestEco,
                sTipoAmortizacion: tipoAmortiza,
                sNumeroCredito: out numeroCred,
                sDispositivo: dispositivo,
                sPlataforma: plataforma,
                tipoGarantia: tipoGarantia,
                codProdGarantia: codProdGarantia,
                refGarantia: refGarantia,
                fechaPrimerPago: fechaPrimerPago,
                cuentaDesembolso: cuentaDesembolso,
                sNumeroCredNovado1: numCredNovado1,
                sNumeroCredNovado2: numCredNovado2,
                sMensajeError: out sMensajeError,
                sPV_Error: out sPVError,
                sError: out sError
            );

            if (!creditoOk)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    sMensajeError = "[sError] No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART TEMP",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, sError, "CREDITO SMART TEMP", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART TEMP",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    string error = sPVError;
                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, error, "CREDITO SMART TEMP", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART TEMP",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "CREDITO SMART TEMP", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON GenerarNewCreditoSmartTemp(string codProd, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, out string numeroCred, string dispositivo, string plataforma, string tipoGarantia,
        string codProdGarantia, string refGarantia, string fechaPrimerPago, string cuentaDesembolso, string numCredNovado1, string numCredNovado2)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        numeroCred = string.Empty;

        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

        try
        {
            bool creditoOk = lineaCredito.GenerarNewCreditoSmartTemp(
                sCodigoProducto: codProd,
                sCodigoSocio: _sesion.CodigoSocio,
                sMontoSolicitado: montoSolicitado,
                sPlazoCuotas: plazoCuotas,
                sObservacionesDestEconomico: obsDestEco,
                sTipoAmortizacion: tipoAmortiza,
                sNumeroCredito: out numeroCred,
                sDispositivo: dispositivo,
                sPlataforma: plataforma,
                tipoGarantia: tipoGarantia,
                codProdGarantia: codProdGarantia,
                refGarantia: refGarantia,
                fechaPrimerPago: fechaPrimerPago,
                cuentaDesembolso: cuentaDesembolso,
                sNumeroCredNovado1: numCredNovado1,
                sNumeroCredNovado2: numCredNovado2,
                sMensajeError: out sMensajeError,
                sPV_Error: out sPVError,
                sError: out sError
            );

            if (!creditoOk)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    sMensajeError = "[sError] No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART TEMP",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, sError, "CREDITO SMART TEMP", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART TEMP",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    string error = sPVError;
                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, error, "CREDITO SMART TEMP", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART TEMP",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "CREDITO SMART TEMP", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON CambiarEstadosCreditos(
        decimal numeroCred,
        string usuario,
        string estado,
        decimal codigoEmpresa,
        decimal codigoAgencia,
        decimal codigoSucursal,
        string nombreMaquina,
        string observaciones)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };

        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

        try
        {
            //Cambia estado
            bool cambioOk = lineaCredito.CambiarEstadosCreditos(
                numeroCred,
                usuario,
                estado,
                codigoEmpresa,
                codigoAgencia,
                codigoSucursal,
                nombreMaquina,
                observaciones,
                sMensajeError: out sMensajeError,
                sPV_Error: out sPVError,
                sError: out sError
            );

            if (!cambioOk)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    sMensajeError = "No se pudo cambiar el estado del credito smart. Por favor comunicarse con un asesor.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred.ToString(), sError, "ERROR CAMBIO ESTADO CREDITO SMART", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    string error = sPVError;
                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred.ToString(), error, "CREDITO SMART TEMP", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo cambiar estado el estado del credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred.ToString(), ex.ToString(), "CREDITO SMART", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }



    public clsRespuestasJSON CompletarProcesoCreditoSmart(string numeroCred, string codProd, string codDestino, string descDestino,
        string montoSolicitado, string plazoNumCuotas, string tipoAmortiza, string obsDestEcon, string numCredNovado1, string numCredNovado2,
        string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia, string fechaPrimerPago,
        string cuentaDesembolso, string documentoPagare)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

        try
        {
            bool creditoOk = lineaCredito.GenerarCreditoSmart(
                sCodSocio: _sesion.CodigoSocio,
                sCodProd: codProd,
                sCodDestino: codDestino,
                sDescDestino: descDestino,
                sMontoSolicitado: montoSolicitado,
                sPlazoNumCuotas: plazoNumCuotas,
                sTipoAmortizacion: tipoAmortiza,
                sObsDesEcon: obsDestEcon,
                sNumeroCreditoNovado1: numCredNovado1,
                sNumeroCreditoNovado2: numCredNovado2,
                sNumCred: numeroCred,
                sDispositivo: dispositivo,
                sPlataforma: plataforma,
                tipoGarantia: tipoGarantia,
                codProdGarantia: codProdGarantia,
                refGarantia: refGarantia,
                fechaPrimerPago: fechaPrimerPago,
                cuentaDesembolso: cuentaDesembolso,
                sMensajeError: out sMensajeError,
                sPVError: out sPVError,
                sError: out sError
            );

            if (!creditoOk)
            {
                if (!string.IsNullOrEmpty(sError))
                {
                    sMensajeError = "[sError] No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, sError, "CREDITO SMART", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                if (!string.IsNullOrEmpty(sPVError))
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        Forma = "CREDITO SMART TEMP",
                        Mensaje = sMensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    string error = sPVError;
                    lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, error, "CREDITO SMART", out sPVError, out sError);

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
            }

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = "Su credito ha sido generado exitosamente con número de crédito: " + numeroCred;
            respuesta.TipoError = documentoPagare;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "CREDITO SMART",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "CREDITO SMART", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public bool guardarRegistroFlujoCreditoSmartSocio(string codigoSocio, string codigoEmpresa, string numeroCredito, string pasoCredito,
               string condicionCredito, string subCondicionCredito, string referenciaCredito, string respuestaCondicion, string errorCondicion, string canal)
    {
        string sPVErrorTraza, sErrorTraza;
        var datosConexionBD = DatosConexionBD;
        var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean ds = ps.GuardarCreditoSamrtFlujoSocio(codigoSocio, codigoEmpresa, numeroCredito, pasoCredito, condicionCredito, subCondicionCredito,
                        referenciaCredito, respuestaCondicion, errorCondicion, canal, out sPVErrorTraza, out sErrorTraza);

        return true;

    }

    public clsRespuestasJSON FirmarDocumentos(string numeroCred, string destinoEco, string codProd,
        string numMeses, string tasaInteres, string tipoGarantia, string codProdGarantia, out string pagareFirmado)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito;
        clsDocumentos documentos;
        pagareFirmado = string.Empty;

        try
        {
            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string nombresSocio = lineaCredito.ObtenerNombresSocio(_sesion.CodigoSocio, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = "No se pudieron obtener los nombres del socio",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, sError, "No se pudieron obtener los nombres del socio", out sPVError, out sError);

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = "No se pudieron obtener los nombres del socio";
                return respuesta;
            }

            documentos = new clsDocumentos();
            documentos.GenerarDocumentos(
                sDesctinoEconomicoDescripcion: destinoEco,
                sNombreSocio: nombresSocio.ToUpper(),
                sCedula: _sesion.Id,
                sCodSocio: _sesion.CodigoSocio,
                sNumCredito: numeroCred,
                sCodProducto: codProd,
                sCodSucursal: _sesion.CodigoSucursal.ToString(),
                sNumMeses: numMeses,
                sTasaInteres: tasaInteres,
                sTipoGarantia: tipoGarantia,
                sCodProdGarantia: codProdGarantia,
                sPagareFirmado: out pagareFirmado,
                sRespuesta: out respuesta
            );

            if (respuesta.CodigoError != "0")
            {
                sMensajeError = "No se pudo generar el crédito Smart. Por favor, valide su información en la agencia más cercana.";

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta.DescripcionError
                });

                lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, respuesta.DescripcionError, respuesta.TipoError, out sPVError, out sError);

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = string.Empty;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DOCUMENTOS CREDITO SMART",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "DOCUMENTOS CREDITO SMART", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON FirmarDocumentosV2(string numeroCred, string destinoEco, string codProd,
        string numMeses, string tasaInteres, string tipoGarantia, string codProdGarantia, out string pagareFirmado, Boolean sinFirmas)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito;
        clsDocumentos documentos;
        pagareFirmado = string.Empty;

        try
        {
            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string nombresSocio = lineaCredito.ObtenerNombresSocio(_sesion.CodigoSocio, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = "No se pudieron obtener los nombres del socio",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, respuesta.DescripcionError, respuesta.TipoError, out sPVError, out sError);

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = "No se pudieron obtener los nombres del socio";
                return respuesta;
            }

            documentos = new clsDocumentos();
            documentos.GenerarDocumentosV2(
                sDesctinoEconomicoDescripcion: destinoEco,
                sNombreSocio: nombresSocio.ToUpper(),
                sCedula: _sesion.Id,
                sCodSocio: _sesion.CodigoSocio,
                sNumCredito: numeroCred,
                sCodProducto: codProd,
                sCodSucursal: _sesion.CodigoSucursal.ToString(),
                sNumMeses: numMeses,
                sTipoGarantia: tipoGarantia,
                scodProdGarantia: codProdGarantia,
                sPagareFirmado: out pagareFirmado,
                sRespuesta: out respuesta,
                sinFirmas: sinFirmas
            );

            if (respuesta.CodigoError != "0")
            {
                sMensajeError = "No se pudo generar el crédito Smart. Por favor, valide su información en la agencia más cercana.";

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta.DescripcionError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = string.Empty;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DOCUMENTOS CREDITO SMART",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "DOCUMENTOS CREDITO SMART", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }


    public clsRespuestasJSON NotificarSocio(string sNumCredito, string sCodProducto, string sCodProdGarantia, string sTipoGarantia, string sCodGarantia,
            string sCodSocio)
    {
        String sMensajeError = "", sTipoError = "";
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito;
        clsDocumentos documentos;

        try
        {
            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string nombresSocio = lineaCredito.ObtenerNombresSocio(_sesion.CodigoSocio, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                sMensajeError = "No se pudieron obtener los nombres del socio";
                sTipoError = "NOTIFICAR DOCUMENTOS CREDITO SMART";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = sTipoError,
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                lineaCredito.GuardarMensajesErrorCredLinea(sNumCredito, respuesta.DescripcionError, respuesta.TipoError, out sPVError, out sError);

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            documentos = new clsDocumentos();
            respuesta = documentos.NotificarSocio(
                sNumCredito: sNumCredito,
                sCodProducto: sCodProducto,
                sCodProdGarantia: sCodProdGarantia,
                sTipoGarantia: sTipoGarantia,
                sCodGarantia: sCodGarantia,
                sCodSocio: sCodSocio
            );

            if (respuesta.CodigoError != "0")
            {
                sMensajeError = "No se pudo generar el crédito Smart. Por favor, valide su información en la agencia más cercana.";
                sTipoError = "NOTIFICAR DOCUMENTOS CREDITO SMART";

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    Forma = sTipoError,
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta.DescripcionError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            sMensajeError = "";
            sTipoError = "NOTIFICAR DOCUMENTOS CREDITO SMART";

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = string.Empty;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            sTipoError = "NOTIFICAR DOCUMENTOS CREDITO SMART";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = sTipoError,
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(sNumCredito, ex.ToString(), sTipoError, out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON FirmarDocsV2(string numeroCred, string destinoEco, string codProd,
        string numMeses, string tasaInteres, string tipoGarantia, string codProdGarantia, out string pagareFirmado, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito;
        clsDocumentos documentos;
        pagareFirmado = string.Empty;

        try
        {
            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string nombresSocio = lineaCredito.ObtenerNombresSocio(codigoSocio, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = "No se pudieron obtener los nombres del socio",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = "No se pudieron obtener los nombres del socio";
                return respuesta;
            }

            documentos = new clsDocumentos();
            documentos.GenerarDocumentosV2(
                sDesctinoEconomicoDescripcion: destinoEco,
                sNombreSocio: nombresSocio.ToUpper(),
                sCedula: identifSocio,
                sCodSocio: codigoSocio,
                sNumCredito: numeroCred,
                sCodProducto: codProd,
                sCodSucursal: codigoSucursal,
                sNumMeses: numMeses,
                sTipoGarantia: tipoGarantia,
                scodProdGarantia: codProdGarantia,
                sPagareFirmado: out pagareFirmado,
                sRespuesta: out respuesta,
                sinFirmas: sinFirmas
            );

            if (respuesta.CodigoError != "0")
            {
                sMensajeError = "No se pudo generar el crédito Smart. Por favor, valide su información en la agencia más cercana.";

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta.DescripcionError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = string.Empty;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DOCUMENTOS CREDITO SMART",
            });

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON FirmarDocSolV2(string numeroCred, string destinoEco, string codProd,
        string numMeses, string tasaInteres, string tipoGarantia, string codProdGarantia, out string pagareFirmado, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito;
        clsDocumentos documentos;
        pagareFirmado = string.Empty;

        try
        {
            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string nombresSocio = lineaCredito.ObtenerNombresSocio(codigoSocio, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = "No se pudieron obtener los nombres del socio",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, respuesta.DescripcionError, respuesta.TipoError, out sPVError, out sError);

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = "No se pudieron obtener los nombres del socio";
                return respuesta;
            }

            documentos = new clsDocumentos();
            documentos.GenerarDocSolV2(
                sDesctinoEconomicoDescripcion: destinoEco,
                sNombreSocio: nombresSocio.ToUpper(),
                sCedula: identifSocio,
                sCodSocio: codigoSocio,
                sNumCredito: numeroCred,
                sCodProducto: codProd,
                sCodSucursal: codigoSucursal,
                sNumMeses: numMeses,
                sTasaInteres: tasaInteres,
                sTipoGarantia: tipoGarantia,
                scodProdGarantia: codProdGarantia,
                sPagareFirmado: out pagareFirmado,
                sRespuesta: out respuesta,
                sinFirmas: sinFirmas
            );

            if (respuesta.CodigoError != "0")
            {
                sMensajeError = "No se pudo generar el crédito Smart. Por favor, valide su información en la agencia más cercana.";

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta.DescripcionError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = string.Empty;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DOCUMENTOS CREDITO SMART",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "DOCUMENTOS CREDITO SMART", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON FirmarDocTablaV2(string numeroCred, string destinoEco, string codProd,
        string numMeses, string tasaInteres, string tipoGarantia, string codProdGarantia, out string pagareFirmado, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        var datosConexionBD = DatosConexionBD;
        clsLineaCredito lineaCredito;
        clsDocumentos documentos;
        pagareFirmado = string.Empty;

        try
        {
            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string nombresSocio = lineaCredito.ObtenerNombresSocio(codigoSocio, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = "No se pudieron obtener los nombres del socio",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, respuesta.DescripcionError, respuesta.TipoError, out sPVError, out sError);

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = "No se pudieron obtener los nombres del socio";
                return respuesta;
            }

            documentos = new clsDocumentos();
            documentos.GenerarDocTablaV2(
                sDesctinoEconomicoDescripcion: destinoEco,
                sNombreSocio: nombresSocio.ToUpper(),
                sCedula: identifSocio,
                sCodSocio: codigoSocio,
                sNumCredito: numeroCred,
                sCodProducto: codProd,
                sCodSucursal: codigoSucursal,
                sNumMeses: numMeses,
                sTasaInteres: tasaInteres,
                sTipoGarantia: tipoGarantia,
                scodProdGarantia: codProdGarantia,
                sPagareFirmado: out pagareFirmado,
                sRespuesta: out respuesta,
                sinFirmas: sinFirmas
            );

            if (respuesta.CodigoError != "0")
            {
                sMensajeError = "No se pudo generar el crédito Smart. Por favor, valide su información en la agencia más cercana.";

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "DOCUMENTOS CREDITO SMART",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta.DescripcionError
                });

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }

            respuesta.CodigoError = "0";
            respuesta.DescripcionError = string.Empty;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: No se pudo generar el credito smart. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "DOCUMENTOS CREDITO SMART",
            });

            lineaCredito = new clsLineaCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            lineaCredito.GuardarMensajesErrorCredLinea(numeroCred, ex.ToString(), "DOCUMENTOS CREDITO SMART", out sPVError, out sError);

            respuesta.CodigoError = "1";
            respuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public bool sociosBloqueados(string codigoSocio, string codigoEmpresa, string codigoProducto)
    {

        return true;
        bool resp = true;
        String bloqueado = "N";
        try
        {

            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ValidarBloqueoSocioProducto(codigoSocio, codigoEmpresa, codigoProducto, out bloqueado, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    resp = bloqueado == "S" ? true : false;
                }
                else
                {
                    LogError.LogFile(new ExceptionParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Mensaje = sError,
                        Forma = "SOCIOS BLOQUEADOS CREDITO SMART",
                    });
                }
            }
            else
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Mensaje = sPVError,
                    Forma = "SOCIOS BLOQUEADOS CREDITO SMART",
                });
            }

        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un error al validar socios bloqueados";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "SOCIOS BLOQUEADOS CREDITO SMART",
            });
        }

        return resp;
    }


    public clsRespuestasJSON<string> ObtenerTokenPV()
    {
        clsRespuestasJSON<String> respuesta = new clsRespuestasJSON<String>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };

        DataSet ds = null;

        var datosConexionBD = DatosConexionBD;

        var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        ds = regCivil.CargarDatosRegistroCivilV2(_sesion.Id, out sPVError, out sError);

        string fotografia = "";

        if (sError.Length == 0)
        {
            if (sPVError.Length == 0)
            {

                if (ds.Tables[0].Rows[0]["CODIGO_DACTILAR"] == null)
                {
                    string mensaje = "No se posee el codigo dactilar";
                    string codigoError = "3";
                    respuesta.sRespuesta.CodigoError = codigoError;
                    respuesta.sRespuesta.DescripcionError = mensaje;
                    return respuesta;
                }
                // Carga de fotografia

                try
                {
                    var id = ds.Tables[0].Rows[0]["CODIGOFOTOGRAFIA"].ToString();
                    //  id = "658614748e10cc6a59d4b177";

                    if (id != "")
                    {
                        var rutaimagen = "documentologia/archivos/" + id;

                        string token, cookie;

                        (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
                        if (token != "")
                        {
                            fotografia = (new clsWSVimaCoop()).ObtenerImagenDocumentologia(rutaimagen, token, cookie);
                        }
                    }
                    // Obtener foto desde API
                    if (fotografia == "")
                    {

                        LogError.LogMessage(new ErrorParams
                        {
                            CodigoSocio = _sesion.CodigoSocio.ToString(),
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Mensaje = "Sin fotografia -*-*-*-*-*-*-*",
                            Forma = "ObtenerTokenPV",
                        });
                        // Llamar a registro civil
                        //clsRespuestasJSON<string>  resp = ActualizaRegistroCivil(ds.Tables[0].Rows[0]["CODIGO_DACTILAR"]);
                        //

                    }

                    //bytes1 = (byte[])(ds.Tables[0].Rows[0]["FOTO"]);
                }
                catch (Exception ex)
                {

                    fotografia = "";
                    LogError.LogFile(new ExceptionParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Ex = ex,
                        Mensaje = sMensajeError,
                        Forma = "TOKEN DE APP",
                    });
                    // bytes1 = null;
                    respuesta.sRespuesta.CodigoError = "3";
                    respuesta.sRespuesta.DescripcionError = "No se a podido realizar la validación de identidad.";
                    return respuesta;
                }

                // Se posee los datos de la persona
                /*if (ds.Tables[0].Rows[0]["FOTOGRAFIA"] != null)
                {
                    fotografia = Convert.ToBase64String((byte[])ds.Tables[0].Rows[0]["FOTOGRAFIA"]);
                }
                else
                {
                    respuesta.sRespuesta.CodigoError = "3";
                    respuesta.sRespuesta.DescripcionError = "No se a podido realizar la validación de identidad.";
                    return respuesta;
                }*/

            }
            else
            {
                LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio.ToString(),
                    IdDispositivo = "App",
                    Plataforma = "App",
                    Error = sPVError,
                    Mensaje = sPVError,
                    Forma = "TOKEN PV CREDITO SMART1",
                });
            }
        }
        else
        {
            LogError.LogMessage(new ErrorParams
            {
                CodigoSocio = _sesion.CodigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Mensaje = sError,
                Forma = "TOKEN PV CREDITO SMART2",
            });
        }

        TimeSpan t = DateTime.UtcNow - new DateTime(1970, 1, 1);
        int secondsSinceEpoch = (int)t.TotalSeconds;
        string codigoVPV = _sesion.CodigoSocio + secondsSinceEpoch.ToString();

        try
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string Method = "POST";

            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsPS = ps.ConsultaParemetroSistema("URL_PRUEBA_VIDA", "1", "1", "103", out sPVError, out sError);

            string uri = @"" + dsPS.Tables[0].Rows[0]["VTEXTO"].ToString() + "";

            HttpWebRequest req = WebRequest.Create(uri) as HttpWebRequest;
            req.KeepAlive = false;
            req.Method = Method.ToUpper();

            string post_json = "{\"username\":\"crea\",\"password\":\"cr34Pr0db1ot3ch\",\"codco\":\"24\",\"tipo\":\"PN\",\"cedula\":\"" + _sesion.Id + "\",\"codigo_id\":" + codigoVPV + ",\"url_salida\":\"http://localhost\",\"img_rcivil\":\"" + fotografia + "\"}";


            byte[] buffer = Encoding.ASCII.GetBytes(post_json);
            req.ContentType = "application/json";
            req.ContentLength = buffer.Length;

            Stream PostData = req.GetRequestStream();

            PostData.Write(buffer, 0, buffer.Length);
            PostData.Close();


            HttpWebResponse resp = req.GetResponse() as HttpWebResponse;

            Encoding enc = System.Text.Encoding.GetEncoding(1252);
            StreamReader loResponseStream = new StreamReader(resp.GetResponseStream(), enc);

            string Response = loResponseStream.ReadToEnd();

            LogError.LogMessage(new ErrorParams
            {
                CodigoSocio = _sesion.CodigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Mensaje = Response,
                Forma = "TOKEN PV CREDITO SMART3",
            });

            var sDatosProductos = new JavaScriptSerializer().Deserialize<RespuestaBiometria>(Response);
            if (sDatosProductos.success == "SI")
            {

                LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio.ToString(),
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Mensaje = "************** Token para socio",
                    Forma = "TOKEN PV CREDITO SMART3",
                });


                respuesta.sPayload = sDatosProductos.token;
            }
            else
            {
                LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = _sesion.CodigoSocio.ToString(),
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Mensaje = sDatosProductos.error,
                    Forma = "TOKEN PV CREDITO SMART4",
                });
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = "No se a podido realizar la validación de identidad";
            }

            return respuesta;

        }
        catch (Exception ex)
        {
            // "Exception: No se pudo comunicar con prueba de vida"

            sMensajeError = ex.Message;
            LogError.LogFile(new ExceptionParams
            {
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "TOKEN PV CREDITO SMART5",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }

    public clsRespuestasJSON<string> ActualizaRegistroCivil(string codigoDactilar)
    {
        clsRespuestasJSON<String> respuesta = new clsRespuestasJSON<String>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };

        string sMensajeError = "";
        string sCodigoError = "";

        DataSet ds = null;
        PersonaRegCivil persona = null;

        var datosConexionBD = DatosConexionBD;

        var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        ds = regCivil.CargarDatosRegistroCivilV3(_sesion.Id, out sPVError, out sError);
        codigoDactilar = codigoDactilar.ToUpper();
        try
        {
            RecursosRegistroCivil recRegCivil = new RecursosRegistroCivil();

            CredencialesWS creds = recRegCivil.ObtenerCredencialesConsumo();
            if (codigoDactilar.Length > 6)
            {
                codigoDactilar = codigoDactilar.Substring(0, 6);
            }
            ConsultaRegCivil consulta = recRegCivil.ConsultarRegistroCivilCompleto(creds, _sesion.Id, codigoDactilar);

            if (ds.Tables[0].Rows.Count == 0)
            {
                // ******************************************************
                // AQUI SE TIENE QUE CAMBIAR EL REGISTRO DE LA FOTOGRAFIA
                // ******************************************************

                /*
                recRegCivil.RegistrarDatosConsulta(consulta, _sesion.Id, codigoDactilar);
                respuesta.sPayload = "Guardado";
                if (consulta.FechaFallecimiento.Length > 4)
                {
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.DescripcionError = "SOCIO FALLECIDO";
                }
                */

                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.DescripcionError = "No se encuntra información del socio acerquece a la agencia mas cercana.";
                return respuesta;
            }
            else
            {
                // ******************************************************
                // AQUI SE TIENE QUE ACTUALIZAR LA FOTOGRAFIA 
                // ******************************************************
                /* recRegCivil.ActualizaDatosConsulta(consulta, _sesion.Id, codigoDactilar);
                 respuesta.sPayload = "OK";
                 if (consulta.FechaFallecimiento.Length > 4)
                 {
                     respuesta.sRespuesta.CodigoError = "1";
                     respuesta.sRespuesta.DescripcionError = "SOCIO FALLECIDO";
                 }
                */
                // Modificado
                recRegCivil.RegistraConsultaRegCivilPersonas(consulta, _sesion.CodigoSocio);
                respuesta.sPayload = "OK";
                if (consulta.FechaFallecimiento.Length > 4)
                {
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.DescripcionError = "SOCIO FALLECIDO";
                }
            }
            return respuesta;

        }
        catch (Exception ex)
        {
            if (ex.Message.ToUpper().Contains("PROBLEMA AL CONSUMIR"))
            {
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.DescripcionError = "Verifique el código dactilar e inténtelo de nuevo más tarde.";
            }
            else
            {
                Console.WriteLine(ex.Message);
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.DescripcionError = ex.Message;
            }
            return respuesta;
        }

        return respuesta;

    }


    public clsRespuestasJSON<string> ValidacionCreditoSmart()
    {
        clsRespuestasJSON<String> respuesta = new clsRespuestasJSON<String>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };

        respuesta.sPayload = "OK";
        return respuesta;

        string sMensajeError = "";
        string sCodigoError = "";

        DataSet ds = null;
        PersonaRegCivil persona = null;

        var datosConexionBD = DatosConexionBD;
        var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        //DataSet dataUser = regCivil.CargarDatosSql("SELECT SC.EMAIL, SNC.NUMERO FROM SOCIOS SC INNER JOIN SOCIOS_NUMEROS_CEL SNC ON SC.CODIGO_SOCIO = SNC.CODIGO_SOCIO WHERE SNC.CODIGO_SOCIO = " + _sesion.CodigoSocio + " OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY", out sError);
        DataSet dataUser = regCivil.CargarDatosSql("select nvl(numero,null) NUMERO," +
                      " (SELECT correo_electronico" +
                      " FROM VIMACOOP.PERS_CORREOS_ELECTRONICOS" +
                      " WHERE CODIGO_PERSONA = " + _sesion.CodigoSocio +
                      " AND numero_registro = (select max(numero_registro) from VIMACOOP.PERS_CORREOS_ELECTRONICOS" +
                      " where codigo_persona = +_sesion.CodigoSocio + and rownum = 1)) EMAIL" +
                      " from  VIMACOOP.PERS_TELEFONOS_MOVIL tf" +
                      " where codigo_persona =" + _sesion.CodigoSocio +
                      " and tf.numero_registro = (select max(numero_registro) from VIMACOOP.PERS_TELEFONOS_MOVIL" +
                      " where codigo_persona = " + _sesion.CodigoSocio + " )" +
                      " and tf.codigo_tipo_pertenece = 1" +
                      " and rownum = 1", out sError);
        // TODO: Validar si no existe correo

        var email = dataUser.Tables[0].Rows[0]["EMAIL"];


        if (email == null || email.ToString().Length < 5)
        {
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = "Socio no dispone de correo electrónico";
            return respuesta;
        }



        datosConexionBD = DatosConexionBD;
        regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

        ds = regCivil.CargarDatosRegistroCivilV3(_sesion.Id, out sPVError, out sError);

        if (sError.Length == 0)
        {
            if (sPVError.Length == 0)
            {
                datosConexionBD = DatosConexionBD;
                var psRC = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

                // Condicion para desactivar validacion de regustro civil socio fallecido
                DataSet dsValidaRC = psRC.ConsultaParemetroSistema("REGISTRO_CIVIL_HABILITA", "1", "1", "103", out sPVError, out sError);

                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        String habilitadoRV = dsValidaRC.Tables[0].Rows[0]["VTEXTO"].ToString();
                        if (habilitadoRV.Contains("0"))
                        {
                            if (ds.Tables[0].Rows[0]["CODIGO_DACTILAR"] is System.DBNull && _sesion.Id.Length == 10)
                            {
                                string mensaje = "No se posee el codigo dactilar";
                                string codigoError = "5";
                                respuesta.sRespuesta.CodigoError = codigoError;
                                respuesta.sRespuesta.DescripcionError = mensaje;
                                return respuesta;
                            }
                            respuesta.sPayload = "OK";
                            return respuesta;
                        }
                    }
                }
                else
                {
                    respuesta.sRespuesta.CodigoError = "7";
                    respuesta.sRespuesta.DescripcionError = "Problemas con la configuración de la validación de registro civil";
                    return respuesta;
                }

                if (ds.Tables[0].Rows.Count == 0 && _sesion.Id.Length == 10)
                {
                    respuesta.sRespuesta.CodigoError = "7";
                    respuesta.sRespuesta.DescripcionError = "No posee informacion Registro Civil";
                    return respuesta;
                }

                //Solo para pruebas puede quedar aqui
                var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsPS = ps.ConsultaParemetroSistema("MESES_REGISTRO_CIVIL", "1", "1", "103", out sPVError, out sError);

                int meses = Int32.Parse(dsPS.Tables[0].Rows[0]["VNUMERO"].ToString());


                var fechaConsulta = (DateTime)ds.Tables[0].Rows[0]["FECHA_CONSULTA"];
                DateTime currentDateTime = DateTime.Today.AddMonths(-1 * (meses));
                Boolean actualizarRegistro = false;
                if (fechaConsulta.CompareTo(currentDateTime) < 0)
                {
                    // Se debe realizar la consulta para actualizar los datos
                    actualizarRegistro = true;
                }
                else
                {

                    if (!(ds.Tables[0].Rows[0]["FECHA_FALLECIMIENTO"] is System.DBNull))
                    {
                        respuesta.sRespuesta.CodigoError = "4";
                        respuesta.sRespuesta.DescripcionError = "Estimado socio, su solicitud no puede ser procesada. Para más información acérquese a nuestras oficinas o comuníquese con nuestro Contac Center 07500-5500";
                        return respuesta;
                    }
                }
                if (ds.Tables[0].Rows[0]["CODIGO_DACTILAR"] is System.DBNull && _sesion.Id.Length == 10)
                {
                    string mensaje = "No se posee el codigo dactilar";
                    string codigoError = "5";
                    if (actualizarRegistro)
                    {
                        codigoError = "6";
                        mensaje = mensaje + "y se requiere actualizar";
                    }
                    respuesta.sRespuesta.CodigoError = codigoError;
                    respuesta.sRespuesta.DescripcionError = mensaje;
                    return respuesta;
                }
                else
                {
                    if (actualizarRegistro)
                    {

                        try
                        {
                            RecursosRegistroCivil recRegCivil = new RecursosRegistroCivil();
                            bool existePersona = recRegCivil.EsPersonaIngresada(_sesion.Id);
                            if (existePersona)
                            {
                                CredencialesWS creds = recRegCivil.ObtenerCredencialesConsumo();
                                ConsultaRegCivil consulta = recRegCivil.ConsultarRegistroCivilCompleto(creds, _sesion.Id, (string)ds.Tables[0].Rows[0]["CODIGO_DACTILAR"]);
                                // Cambia logica para personas 
                                //recRegCivil.ActualizaDatosConsulta(consulta, _sesion.Id, (string)ds.Tables[0].Rows[0]["CODIGO_DACTILAR"]);
                                recRegCivil.RegistraConsultaRegCivilPersonas(consulta, _sesion.CodigoSocio);
                                respuesta.sPayload = "OK";
                                if (consulta.FechaFallecimiento.Length > 4)
                                {
                                    respuesta.sRespuesta.CodigoError = "2";
                                    respuesta.sRespuesta.DescripcionError = "SOCIO FALLECIDO";
                                }
                                return respuesta;
                            }
                            // ds = regCivil.CargarDatosRegistroCivilV2(_sesion.Id, out sPVError, out sError);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                            respuesta.sRespuesta.CodigoError = "1";
                            respuesta.sRespuesta.DescripcionError = ex.Message;
                            return respuesta;
                        }
                        return respuesta;
                    }

                }

            }
        }
        respuesta.sPayload = "OK";
        return respuesta;

    }

    public bool sociosSinValidacionVida(string codigoSocio, string codigoEmpresa, string codigoProducto)
    {
        bool resp = false;
        String existe = "N";
        try
        {

            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = ps.ValidarBloqueoSocioProductoTipo(codigoSocio, codigoEmpresa, codigoProducto, "PRV", out existe, out sPVError, out sError);

            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    resp = existe == "S" ? true : false;
                }
                else
                {
                    LogError.LogFile(new ExceptionParams
                    {
                        CodigoSocio = _sesion.CodigoSocio,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Mensaje = sError,
                        Forma = "SOCIOS SIN VALIDACION DE VIDA",
                    });
                }
            }
            else
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = _sesion.CodigoSocio,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Mensaje = sPVError,
                    Forma = "SOCIOS SIN VALIDACION DE VIDA",
                });
            }

        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un error al validar socios bloqueados";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "SOCIOS SIN VALIDACION DE VIDA",
            });
        }

        return resp;
    }

    public bool ValidarFlujoCaja(string codigoSocio, string primeraCuota, string tipoGarantia)
    {
        bool resp = false;
        string cumple = "";

        if (tipoGarantia == "04") primeraCuota = "0"; // Poliza DPF

        primeraCuota = primeraCuota.Replace(",", ".");

        // Calcular Flujo de caja

        try
        {

            var datosConexionBD = DatosConexionBD;
            clsCreditoSmart credSmart = new clsCreditoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            credSmart.CalcularFlujoCaja(codigoSocio, primeraCuota, out cumple, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "FLUJO DE CAJA CREDITO SMART",
                    Mensaje = sError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                return false;

            }

            if (sPVError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "FLUJO DE CAJA CREDITO SMART",
                    Mensaje = sPVError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                return false;
            }
            // Se valida el flujo de caja
            if (cumple == "S") return true;

        }
        catch (Exception ex)
        {
            string sMensajeError = "Exception : Ha ocurrido un error al validar flujo de caja de socio";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = _sesion.CodigoSocio,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "FLUJO DE CAJA",
            });
        }

        return resp;

    }

}