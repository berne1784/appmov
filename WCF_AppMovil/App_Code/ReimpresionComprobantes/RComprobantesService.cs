using CapaDatos;
using CapaDeDatosReimpresionComprobantes;
//using CapaDeDatosReimpresionComprobantes.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Descripción breve de clsReimpresionComprobantes
/// </summary>
public class RComprobantesService : IRComprobantesService
{
    static string sPVError, sError;
    const int codigoEmpresa = 1;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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

    public clsRespuestasJSON<List<clsTipoComprobantes>> ListarTipoComprobantes(string nivel, string codTipoComprobante)
    {
        clsRespuestasJSON<List<clsTipoComprobantes>> respt = new clsRespuestasJSON<List<clsTipoComprobantes>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<clsTipoComprobantes> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoTipoComprobantes(nivel, int.Parse(codTipoComprobante), out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<clsTipoComprobantes>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            clsTipoComprobantes comprobante = new clsTipoComprobantes();
                            comprobante.codigo = ds.Tables[0].Rows[i]["CODIGO_COMPROBANTE"].ToString();
                            comprobante.fdesde = Convert.ToDateTime(ds.Tables[0].Rows[i]["FDESDE"].ToString()).ToString("dd/MM/yyyy");
                            comprobante.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                            comprobante.codigoPadre = ds.Tables[0].Rows[i]["CODIGO_PADRE"].ToString();
                            comprobante.estdado = ds.Tables[0].Rows[i]["ESTADO"].ToString();
                            comprobante.fhasta = Convert.ToDateTime(ds.Tables[0].Rows[i]["FHASTA"].ToString()).ToString("dd/MM/yyyy");
                            lista.Add(comprobante);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO DE TIPO DE COMPROBANTES",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Tipos de Comprobantes";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO DE TIPO DE COMPROBANTES",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Tipos de Comprobantes";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO TIPO DE COMPROBANTES",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CONSULTAR EL LISTADO DE TIPO DE COMPROBANTES",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Tipo de Comprobantes.";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTAR LISTADO TIPO DE COMPROBANTES";
            return respt;
        }
    }

    public clsRespuestasJSON<List<clsCategoriaPagoServicios>> ListarCategoriasPagoServicios()
    {
        clsRespuestasJSON<List<clsCategoriaPagoServicios>> respt = new clsRespuestasJSON<List<clsCategoriaPagoServicios>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<clsCategoriaPagoServicios> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoCategoriasPagoServicios(out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<clsCategoriaPagoServicios>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            clsCategoriaPagoServicios categoria = new clsCategoriaPagoServicios();
                            categoria.codigoCategoria = long.Parse(ds.Tables[0].Rows[i]["CODIGO_CATEGORIA"].ToString());
                            categoria.tipo = ds.Tables[0].Rows[i]["TIPO"].ToString();
                            categoria.cantidadAcceso = long.Parse(ds.Tables[0].Rows[i]["CANTIDAD_ACCESO"].ToString());
                            categoria.nombre = ds.Tables[0].Rows[i]["NOMBRE"].ToString();
                            categoria.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                            categoria.icono = ds.Tables[0].Rows[i]["ICONO"].ToString();
                            categoria.route = ds.Tables[0].Rows[i]["ROUTE"].ToString();
                            categoria.estilos = ds.Tables[0].Rows[i]["ESTILOS"].ToString();
                            categoria.favorito = ds.Tables[0].Rows[i]["FAVORITO"].ToString();
                            categoria.titulo = ds.Tables[0].Rows[i]["TITULO"].ToString();
                            categoria.codigoServicio = ds.Tables[0].Rows[i]["CODIGO_SERVICIO"].ToString();
                            categoria.tituloReferencia = ds.Tables[0].Rows[i]["TITULO_REFERENCIA"].ToString();
                            categoria.placeHolderReferencia = ds.Tables[0].Rows[i]["PLACEHOLDER_REFERENCIA"].ToString();
                            categoria.estado = ds.Tables[0].Rows[i]["ESTADO"].ToString();
                            lista.Add(categoria);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar las Categorías de Pago de Servicios";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar las Categorías de Pago de Servicios";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO DE CATEGORIAS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Categorías.";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO CATEGORIAS PAGO DE SERVICIOS";
            return respt;
        }
    }

    public clsRespuestasJSON<List<clsServiciosPagos>> ListarServiciosPagos(string grupo, string tipoPago)
    {
        clsRespuestasJSON<List<clsServiciosPagos>> respt = new clsRespuestasJSON<List<clsServiciosPagos>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<clsServiciosPagos> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoServiciosPagos(grupo, tipoPago, out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<clsServiciosPagos>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            clsServiciosPagos servicio = new clsServiciosPagos();
                            servicio.nombre = ds.Tables[0].Rows[i]["NOMBRE"].ToString();
                            servicio.tipoPago = ds.Tables[0].Rows[i]["TIPO_PAGO"].ToString();
                            servicio.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                            servicio.codigoRef1 = ds.Tables[0].Rows[i]["CODIGO_REF1"].ToString();
                            servicio.codigoRef2 = ds.Tables[0].Rows[i]["CODIGO_REF2"].ToString();
                            servicio.nombreReferencia = ds.Tables[0].Rows[i]["NOMBRE_REFERENCIA"].ToString();
                            servicio.idEntidad = Convert.ToInt64(ds.Tables[0].Rows[i]["ID_ENTIDAD"].ToString());
                            servicio.id = ds.Tables[0].Rows[i]["ID"].ToString();
                            lista.Add(servicio);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO SERVICIOS PAGOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO SERVICIOS PAGOS",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO DE SERVICIOS PAGOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CONSULTAR EL LISTADO SERVICIOS PAGOS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Servicios Pagos";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO SERVICIOS PAGOS";
            return respt;
        }
    }

    public clsRespuestasJSON<List<PagosSocio>> ListarPagosSocio(long entidad, long codigoSocio, string finicio, string ffinal, string filtroServicio)
    {
        clsRespuestasJSON<List<PagosSocio>> respt = new clsRespuestasJSON<List<PagosSocio>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<PagosSocio> lista = null;
        try
        {
            Conexion();
            clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = prc.ObtenerListadoPagosSocio(entidad, codigoSocio, codigoEmpresa, finicio, ffinal, filtroServicio, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<PagosSocio>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            PagosSocio pago = new PagosSocio();
                            pago.tipoIdentificacion = ds.Tables[0].Rows[i]["TIPO_ID"].ToString();
                            pago.codigoSocio = Convert.ToInt64(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                            pago.idContribuyente = ds.Tables[0].Rows[i]["ID_CONTRIBUYENTE"].ToString();
                            pago.nombreContribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            pago.iva = Convert.ToDouble(ds.Tables[0].Rows[i]["PORCENTAJE_IVA"].ToString());
                            pago.totalRubros = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_RUBROS"].ToString());
                            pago.comision = Convert.ToDouble(ds.Tables[0].Rows[i]["COMISION"].ToString());
                            pago.totalPago = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_PAGAR"].ToString());
                            pago.codigoMovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            pago.nombreMaquina = ds.Tables[0].Rows[i]["NOMBRE_MAQUINA"].ToString();
                            pago.canal = ds.Tables[0].Rows[i]["CANAL"].ToString();
                            pago.fechaPago = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy");
                            pago.telefono = ds.Tables[0].Rows[i]["TELEFONO"].ToString();
                            pago.email = ds.Tables[0].Rows[i]["E_MAIL"].ToString();
                            pago.secuenciaEntidad = ds.Tables[0].Rows[i]["SECUENCIA_ENTIDAD"].ToString();
                            pago.idPropietario = ds.Tables[0].Rows[i]["ID_PROPIETARIO"].ToString();
                            pago.nombrePropietario = ds.Tables[0].Rows[i]["NOMBRE_PROPIETARIO"].ToString().ToUpper();
                            pago.referencia = ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            pago.plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString();
                            pago.entidad = ds.Tables[0].Rows[i]["ENTIDAD"].ToString();
                            pago.codigoClientePago = ds.Tables[0].Rows[i]["CODIGO_CLIENTE_PAGO"].ToString();
                            pago.ctaDebito = ds.Tables[0].Rows[i]["CTADEBITO"].ToString();
                            pago.transaccion = ds.Tables[0].Rows[i]["TRANSACCION"].ToString();
                            pago.detallePago = ds.Tables[0].Rows[i]["DETALLE_PAGO"].ToString().ToUpper();
                            lista.Add(pago);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO PAGOS DEL SOCIO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Pagos del Socio";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO PAGOS DEL SOCIO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO PAGOS DEL PAGOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO PAGOS DEL SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Pagos del Socio";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO PAGOS SOCIO";
            return respt;
        }
    }

    public Stream ObtenerComprobantePdfPagosServiciosBytes(string codigoCliente, string cliente, string titularCta, string plataforma, string subtotal, string comision, string total, string fpago, string detallePago, string canal, string codigoMovimiento, string xml_reply_pagos, string idProducto)
    {
        try
        {
            if (codigoCliente == null)
            {
                throw new Exception("Número de contrato no válido.");
            }

            //--Cambio para agregar número autorización MCUENCA
            string nroAutorizacion = "";
            string[] arrayCodCliente = codigoCliente.Split(new char[] { '/' });
            if (arrayCodCliente[0].Trim().Equals("MCUENCA"))
            {
                Conexion();
                clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                nroAutorizacion = prc.ObtenerNroAutorizacionMCuenca(arrayCodCliente[2], codigoMovimiento);

                if (nroAutorizacion == null)
                {
                    throw new Exception("Ha ocurrido un error al obtener el número de autorización");
                }
            }

            log.Info(codigoCliente);
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "REIMPRESION_" + DateTime.Now.Ticks + ".pdf");
            ComprobantePagoServiciosPDF generaComprobantePDF = new ComprobantePagoServiciosPDF();
            if (idProducto == "e5ff6b97-f4ce-4885-a8e5-97ba3fbc61ef")
            {
                byte[] pdfBytes = ComprobantePagoServiciosPDF.generatePdfVehiculos(codigoCliente, cliente, titularCta, plataforma, subtotal, comision, total, fpago, detallePago, canal, nroAutorizacion, xml_reply_pagos);
                //log.Info("PDF BYTES: " + pdfBytes);
                return new MemoryStream(pdfBytes);
            }
            else
            {
                byte[] pdfBytes = generaComprobantePDF.generatePdf(codigoCliente, cliente, titularCta, plataforma, subtotal, comision, total, fpago, detallePago, canal, nroAutorizacion, codigoMovimiento);
                //log.Info("PDF BYTES: " + pdfBytes);
                return new MemoryStream(pdfBytes);
            }

        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public clsRespuestasJSON<string> ObtenerDocumentoDPF(string codigoSocio, string codigoCliente, string cliente, string titularCta, string plataforma, string subtotal,
                                                         string comision, string total, string fpago, string detallePago, string canal, string codigoMovimiento, string idProducto, string xml_reply_pagos)
    {
        clsRespuestasJSON<string> respt = new clsRespuestasJSON<string>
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
            //--Cambio para agregar número autorización MCUENCA
            string nroAutorizacion = "";
            string[] arrayCodCliente = codigoCliente.Split(new char[] { '/' });
            if (arrayCodCliente[0].Trim().Equals("MCUENCA"))
            {
                Conexion();
                clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                nroAutorizacion = prc.ObtenerNroAutorizacionMCuenca(arrayCodCliente[2], codigoMovimiento);

                if (nroAutorizacion == null)
                {
                    respt.sPayload = null;
                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.TipoError = "MCUENCA";
                    respt.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener el número de autorización";
                    return respt;
                }
            }

            //--Cambio para agregar tipoServicio en EMOV


            //byte[] pdfBytes = ComprobantePagoServiciosPDF.generatePdf(codigoCliente, cliente, titularCta, plataforma, subtotal, comision, total, fpago, detallePago, canal, nroAutorizacion);
            byte[] pdfBytes;
            ComprobantePagoServiciosPDF generaComprobantePDF = new ComprobantePagoServiciosPDF();
            if (idProducto == "e5ff6b97-f4ce-4885-a8e5-97ba3fbc61ef")
            {
                pdfBytes = ComprobantePagoServiciosPDF.generatePdfVehiculos(codigoCliente, cliente, titularCta, plataforma, subtotal, comision, total, fpago, detallePago, canal, nroAutorizacion, xml_reply_pagos);
                //log.Info("PDF BYTES: " + pdfBytes);
                //return new MemoryStream(pdfBytes);
            }
            else
            {
                pdfBytes = generaComprobantePDF.generatePdf(codigoCliente, cliente, titularCta, plataforma, subtotal, comision, total, fpago, detallePago, canal, nroAutorizacion, codigoMovimiento);
                //log.Info("PDF BYTES: " + pdfBytes);
                //return new MemoryStream(pdfBytes);
            }



            System.IO.Stream fs = new MemoryStream(pdfBytes);
            System.IO.BinaryReader br = new System.IO.BinaryReader(fs);
            Byte[] bytes = br.ReadBytes((Int32)fs.Length);
            string documento64String = Convert.ToBase64String(bytes, 0, bytes.Length);

            respt.sPayload = documento64String;
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.DescripcionError = "Documento OK";
            return respt;

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : OBTENER DOCUMENTO PDF",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL DOCUMENTO PDF EN BASE64",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el Documento PDF";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER DOCUMENTO PDF";
            return respt;

        }
    }

    public clsRespuestasJSON<List<TransferenciasSocio>> ListarTransferenciasSocio(long codigoSocio, string finicio, string ffinal)
    {
        clsRespuestasJSON<List<TransferenciasSocio>> respt = new clsRespuestasJSON<List<TransferenciasSocio>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<TransferenciasSocio> lista = null;
        try
        {
            Conexion();
            clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = prc.ObtenerListadoTransferenciasSocio(codigoSocio, finicio, ffinal, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<TransferenciasSocio>();
                        var recursosRC = new RecursosReimpresionComprobantes();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            TransferenciasSocio tran = new TransferenciasSocio();
                            tran.tipoTransferencia = ds.Tables[0].Rows[i]["TIPO_TRANSFERENCIA"].ToString().Equals("TransferenciaInterna") ? "Transferencia Interna" : "Transferencia Interbancaria";
                            tran.codigoSocio = Convert.ToInt64(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                            tran.ctaOrigen = recursosRC.emascararCuentas(ds.Tables[0].Rows[i]["CTA_ORIGEN"].ToString());
                            tran.ctaDestino = recursosRC.emascararCuentas(ds.Tables[0].Rows[i]["CTA_DESTINO"].ToString());
                            tran.ftransaccion = Convert.ToDateTime(ds.Tables[0].Rows[i]["FTRANSACCION"].ToString()).ToString("dd/MM/yyyy");
                            tran.plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString();
                            tran.dispositivo = ds.Tables[0].Rows[i]["DISPOSITIVO"].ToString();
                            tran.concepto = ds.Tables[0].Rows[i]["CONCEPTO"].ToString().ToUpper();
                            tran.valor = Convert.ToDouble(ds.Tables[0].Rows[i]["VALOR"].ToString());
                            tran.nrodocumento = "TRN" + ds.Tables[0].Rows[i]["MOVIMIENTO"].ToString();
                            tran.movimiento = ds.Tables[0].Rows[i]["MOVIMIENTO"].ToString();
                            tran.cedulaOrigen = ds.Tables[0].Rows[i]["CEDULA_ORIGEN"].ToString();
                            tran.nombreOrigen = ds.Tables[0].Rows[i]["NOMBRE_ORIGEN"].ToString().ToUpper();
                            tran.cedulaDestino = ds.Tables[0].Rows[i]["CEDULA_DESTINO"].ToString();
                            tran.nombreDestino = ds.Tables[0].Rows[i]["NOMBRE_DESTINO"].ToString().ToUpper();
                            tran.entidadOrigen = "COOPERATIVA CREA";
                            tran.entidadDestino = ds.Tables[0].Rows[i]["ENTIDAD"].ToString();
                            tran.ttransferencia = ds.Tables[0].Rows[i]["TIPO_TRANSFERENCIA"].ToString();
                            lista.Add(tran);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO TRANSFERENCIAS DEL SOCIO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Pagos del Socio";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER TRANSFERENCIAS DEL SOCIO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar Transferencias del Socio";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "EXCEPTION : CONSULTAR LISTADO TRANSFERENCIAS DEL PAGOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO TRANSFERENCIAS DEL SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Transferencias del Socio";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO TRANSFERENCIAS SOCIO";
            return respt;
        }
    }

    public clsRespuestasJSON<List<PagosSocioFacilito>> ListarPagosSocioFacilito(string idProducto, long codigoSocio, string finicio, string ffinal)
    {
        clsRespuestasJSON<List<PagosSocioFacilito>> respt = new clsRespuestasJSON<List<PagosSocioFacilito>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<PagosSocioFacilito> lista = null;
        try
        {
            Conexion();
            clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = prc.ObtenerListadoPagosSocioFacilito(idProducto, codigoSocio, codigoEmpresa, finicio, ffinal, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<PagosSocioFacilito>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            var codClientePag = ds.Tables[0].Rows[i]["ENTIDAD"].ToString() + "/" + ds.Tables[0].Rows[i]["ID_TITULAR"].ToString() + "/" + ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            PagosSocioFacilito pago = new PagosSocioFacilito();
                            pago.codigoSocio = Convert.ToInt64(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                            pago.idContribuyente = ds.Tables[0].Rows[i]["ID_CONTRIBUYENTE"].ToString();
                            pago.nombreContribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            pago.idTitular = ds.Tables[0].Rows[i]["ID_TITULAR"].ToString();
                            pago.nombreTitular = ds.Tables[0].Rows[i]["NOMBRE_TITULAR"].ToString();
                            pago.esSocio = ds.Tables[0].Rows[i]["ES_SOCIO"].ToString();
                            pago.totalRubros = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_RUBROS"].ToString());
                            pago.comision = Convert.ToDouble(ds.Tables[0].Rows[i]["COMISION"].ToString());
                            pago.totalPago = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_PAGAR"].ToString());
                            pago.codigoMovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            pago.nombreMaquina = ds.Tables[0].Rows[i]["NOMBRE_MAQUINA"].ToString();
                            pago.plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString();
                            pago.canal = ds.Tables[0].Rows[i]["CANAL"].ToString();
                            pago.fechaPago = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy");
                            pago.secuenciaEntidad = ds.Tables[0].Rows[i]["SECUENCIA_ENTIDAD"].ToString();
                            pago.referencia = ds.Tables[0].Rows[i]["REFERENCIA"].ToString().ToUpper();
                            pago.nombreProducto = ds.Tables[0].Rows[i]["ENTIDAD"].ToString();
                            pago.codigoProducto = ds.Tables[0].Rows[i]["CODIGIPRODUCTO"].ToString();
                            pago.detallePago = ds.Tables[0].Rows[i]["DETALLE_PAGO"].ToString().ToUpper();
                            pago.ctaDebito = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                            pago.codigoClientePago = codClientePag;
                            pago.dataXML = ds.Tables[0].Rows[i]["DATA_XML"].ToString();
                            pago.xml_reply_pagos = ds.Tables[0].Rows[i]["XML_REPLY_PAGOS"].ToString();
                            pago.idProducto = idProducto;
                            lista.Add(pago);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO PAGOS DEL SOCIO FACILITO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Pagos del Socio Facilito";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO PAGOS DEL SOCIO FACILITO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos Facilito";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO PAGOS DEL PAGOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO PAGOS FACILITO DEL SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Pagos Facilito del Socio";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO PAGOS FACILITO SOCIO";
            return respt;
        }
    }

    public Stream ObtenerDocumentoTransferenciasBytes(string nomOrdenante, string ctaOrigen, string entidadOrigen, string nomBeneficiario, string ctaDestino, string entidadDestino,
                                                    string monto, string concepto, string fecha, string maquina, string codigoMovimiento)
    {
        try
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "REIMPRESION_" + DateTime.Now.Ticks + ".pdf");
            byte[] pdfBytes = ComprobantePagoServiciosPDF.generateTransferenciaPdf(nomOrdenante, ctaOrigen, entidadOrigen, nomBeneficiario, ctaDestino, entidadDestino, monto, concepto, fecha, maquina);
            log.Info("PDF BYTES: " + pdfBytes);
            return new MemoryStream(pdfBytes);
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public clsRespuestasJSON<string> ObtenerDocumentoTransferenciaPDF(string codigoSocio, string nomOrdenante, string ctaOrigen, string entidadOrigen, string nomBeneficiario, string ctaDestino, string entidadDestino, string monto, string concepto, string fecha, string maquina, string codigoMovimiento)
    {
        clsRespuestasJSON<string> respt = new clsRespuestasJSON<string>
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
            byte[] pdfBytes = ComprobantePagoServiciosPDF.generateTransferenciaPdf(nomOrdenante, ctaOrigen, entidadOrigen, nomBeneficiario, ctaDestino, entidadDestino, monto, concepto, fecha, maquina);
            System.IO.Stream fs = new MemoryStream(pdfBytes);
            System.IO.BinaryReader br = new System.IO.BinaryReader(fs);
            Byte[] bytes = br.ReadBytes((Int32)fs.Length);
            string documento64String = Convert.ToBase64String(bytes, 0, bytes.Length);
            //log.Info("PDF BASE 64: " + documento64String);

            respt.sPayload = documento64String;
            respt.sRespuesta.CodigoError = "0";
            respt.sRespuesta.DescripcionError = "Documento OK";
            return respt;

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : OBTENER DOCUMENTO TRANSFERENCIAS PDF",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL DOCUMENTO PDF EN BASE64",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el Documento PDF";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER DOCUMENTO TRANSFERENCIA PDF ";
            return respt;

        }
    }

    public clsRespuestasJSON<List<PagosMCuencaEmovSocio>> ListarPagosMCuencaSocio(long codigoSocio, string finicio, string ffinal, long entidad)
    {
        clsRespuestasJSON<List<PagosMCuencaEmovSocio>> respt = new clsRespuestasJSON<List<PagosMCuencaEmovSocio>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<PagosMCuencaEmovSocio> lista = null;
        try
        {
            Conexion();
            clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = prc.ObtenerListadoMCuencaEmovSocio(codigoSocio, codigoEmpresa, finicio, ffinal, entidad, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<PagosMCuencaEmovSocio>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            PagosMCuencaEmovSocio mcue = new PagosMCuencaEmovSocio();
                            mcue.codigoSocio = Convert.ToInt64(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                            mcue.idContribuyente = ds.Tables[0].Rows[i]["ID_CONTRIBUYENTE"].ToString();
                            mcue.nombreContribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            mcue.idTitularServicio = ds.Tables[0].Rows[i]["ID_TITULAR"].ToString();
                            mcue.nombreTitularServicio = ds.Tables[0].Rows[i]["NOMBRE_TITULAR"].ToString();
                            mcue.iva = Convert.ToDouble(ds.Tables[0].Rows[i]["IVA"].ToString());
                            mcue.totalRubros = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_RUBROS"].ToString());
                            mcue.comision = Convert.ToDouble(ds.Tables[0].Rows[i]["COMISION"].ToString());
                            mcue.totalPago = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_PAGAR"].ToString());
                            mcue.codigoMovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            mcue.nombreMaquina = ds.Tables[0].Rows[i]["NOMBRE_MAQUINA"].ToString();
                            mcue.plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString();
                            mcue.canal = ds.Tables[0].Rows[i]["CANAL"].ToString();
                            mcue.fechaPago = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy");
                            mcue.telefono = ds.Tables[0].Rows[i]["TELEFONO"].ToString();
                            mcue.email = ds.Tables[0].Rows[i]["E_MAIL"].ToString();
                            mcue.codigoClientePago = ds.Tables[0].Rows[i]["CODIGO_CLIENTE_PAGO"].ToString();
                            mcue.ctaDebito = ds.Tables[0].Rows[i]["CTADEBITO"].ToString();
                            mcue.transaccion = ds.Tables[0].Rows[i]["TRANSACCION"].ToString();
                            mcue.detallePago = entidad.Equals(1000) ? "PAGO MCUENCA CONTRIBUYENTE: " + ds.Tables[0].Rows[i]["NOMBRE_TITULAR"].ToString() + ", PLATAFORMA: " + ds.Tables[0].Rows[i]["CANAL"].ToString() : "PAGO EMOV CONTRIBUYENTE: " + ds.Tables[0].Rows[i]["NOMBRE_TITULAR"].ToString() + ", PLATAFORMA: " + ds.Tables[0].Rows[i]["CANAL"].ToString();
                            mcue.referencia = ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            mcue.secuenciaEntidad = entidad.Equals(1000) ? "MCUE_" + ds.Tables[0].Rows[i]["SECUENCIA_PAGO"].ToString() : "EMOV_" + ds.Tables[0].Rows[i]["SECUENCIA_PAGO"].ToString();
                            mcue.autorizacion = ds.Tables[0].Rows[i]["AUTORIZACION"].ToString();
                            lista.Add(mcue);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER PAGOS MUNICIPIO CUENCA",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Pagos del Socio";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER PAGOS MUNICIPIO CUENCA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar Pagos Municipio Cuenca";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = "EXCEPTION : PAGOS_MUNICIPIO CUENCA",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER LISTADO PAGOS MUNICIPIO CUENCA",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener los Comprobantes";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO PAGOS MUNICIPIO CUENCA";
            return respt;
        }
    }

    clsRespuestasJSON<List<PagosSocioBaniosCentroSur>> IRComprobantesService.ListarPagosSocioCentroSur(long codigoSocio, string finicio, string ffinal)
    {

        clsRespuestasJSON<List<PagosSocioBaniosCentroSur>> respt = new clsRespuestasJSON<List<PagosSocioBaniosCentroSur>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<PagosSocioBaniosCentroSur> lista = null;
        try
        {
            Conexion();
            clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = prc.ObtenerListadoPagosCentroSur(codigoSocio, 1, finicio, ffinal, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<PagosSocioBaniosCentroSur>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            var codClientePag = "CENTRO_SUR/" + ds.Tables[0].Rows[i]["ID_TITULAR"].ToString() + "/" + ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            PagosSocioBaniosCentroSur pago = new PagosSocioBaniosCentroSur();
                            pago.tipoIdentificacion = ds.Tables[0].Rows[i]["TIPO_ID"].ToString();
                            pago.codigoSocio = Convert.ToInt64(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                            pago.idContribuyente = ds.Tables[0].Rows[i]["ID_CONTRIBUYENTE"].ToString();
                            pago.nombreContribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            pago.idTitular = ds.Tables[0].Rows[i]["ID_TITULAR"].ToString();
                            pago.nombreTitular = ds.Tables[0].Rows[i]["NOMBRE_TITULAR"].ToString();
                            pago.esSocio = ds.Tables[0].Rows[i]["ES_SOCIO"].ToString();
                            pago.totalRubros = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_RUBROS"].ToString());
                            pago.comision = Convert.ToDouble(ds.Tables[0].Rows[i]["COMISION"].ToString());
                            pago.totalPago = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_PAGAR"].ToString());
                            pago.codigoMovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            pago.nombreMaquina = ds.Tables[0].Rows[i]["NOMBRE_MAQUINA"].ToString();
                            pago.plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString();
                            pago.canal = ds.Tables[0].Rows[i]["CANAL"].ToString();
                            pago.fechaPago = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy");
                            pago.telefono = ds.Tables[0].Rows[i]["TELEFONO"].ToString();
                            pago.email = ds.Tables[0].Rows[i]["E_MAIL"].ToString();
                            pago.secuenciaEntidad = ds.Tables[0].Rows[i]["SECUENCIA_ENTIDAD"].ToString();
                            pago.referencia = ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            pago.nombreProducto = ds.Tables[0].Rows[i]["ENTIDAD"].ToString();
                            pago.detallePago = ds.Tables[0].Rows[i]["DETALLE_PAGO"].ToString().ToUpper();
                            pago.codigoClientePago = codClientePag;
                            pago.ctaDebito = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                            lista.Add(pago);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO PAGOS DEL SOCIO CENTRO SUR",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Pagos del Socio Centro Sur";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO PAGOS DEL SOCIO Centro Sur",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos Centro Sur";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO PAGOS DEL PAGOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO PAGOS CENTRO SUR DEL SOCIO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Pagos Centro Sur del Socio";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO PAGOS CENTRO SUR SOCIO";
            return respt;
        }
    }

    clsRespuestasJSON<List<PagosSocioBaniosCentroSur>> IRComprobantesService.ListarPagosBanios(long codigoSocio, string finicio, string ffinal)
    {
        clsRespuestasJSON<List<PagosSocioBaniosCentroSur>> respt = new clsRespuestasJSON<List<PagosSocioBaniosCentroSur>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<PagosSocioBaniosCentroSur> lista = null;
        try
        {
            Conexion();
            clsProcedimientosRComprobantes prc = new clsProcedimientosRComprobantes(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = prc.ObtenerListadoPagosAguaBanios(codigoSocio, 1, finicio, ffinal, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<PagosSocioBaniosCentroSur>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            var codClientePag = "JUNTA_ADM_DE_AGUA_BAÑOS/" + ds.Tables[0].Rows[i]["ID_TITULAR"].ToString() + "/" + ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            PagosSocioBaniosCentroSur pago = new PagosSocioBaniosCentroSur();
                            pago.tipoIdentificacion = ds.Tables[0].Rows[i]["TIPO_ID"].ToString();
                            pago.codigoSocio = Convert.ToInt64(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString());
                            pago.idContribuyente = ds.Tables[0].Rows[i]["ID_CONTRIBUYENTE"].ToString();
                            pago.nombreContribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            pago.idTitular = ds.Tables[0].Rows[i]["ID_TITULAR"].ToString();
                            pago.nombreTitular = ds.Tables[0].Rows[i]["NOMBRE_TITULAR"].ToString();
                            pago.esSocio = ds.Tables[0].Rows[i]["ES_SOCIO"].ToString();
                            pago.totalRubros = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_RUBROS"].ToString());
                            pago.comision = Convert.ToDouble(ds.Tables[0].Rows[i]["COMISION"].ToString());
                            pago.totalPago = Convert.ToDouble(ds.Tables[0].Rows[i]["TOTAL_PAGAR"].ToString());
                            pago.codigoMovimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            pago.nombreMaquina = ds.Tables[0].Rows[i]["NOMBRE_MAQUINA"].ToString();
                            pago.plataforma = ds.Tables[0].Rows[i]["PLATAFORMA"].ToString();
                            pago.canal = ds.Tables[0].Rows[i]["CANAL"].ToString();
                            pago.fechaPago = Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy");
                            pago.telefono = ds.Tables[0].Rows[i]["TELEFONO"].ToString();
                            pago.email = ds.Tables[0].Rows[i]["E_MAIL"].ToString();
                            pago.secuenciaEntidad = ds.Tables[0].Rows[i]["SECUENCIA_ENTIDAD"].ToString();
                            pago.referencia = ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            pago.nombreProducto = ds.Tables[0].Rows[i]["ENTIDAD"].ToString();
                            pago.detallePago = ds.Tables[0].Rows[i]["DETALLE_PAGO"].ToString().ToUpper();
                            pago.codigoClientePago = codClientePag;
                            pago.ctaDebito = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                            lista.Add(pago);
                        }
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = lista;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "-1";
                        respt.sRespuesta.DescripcionError = "No se encontraron resultados";
                        respt.sRespuesta.TipoError = "NO DATA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO PAGOS DEL SOCIO BANIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Pagos del Socio Banios";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = "ERROR BD: OBTENER LISTADO PAGOS DEL SOCIO Banios",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos Banios";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CONSULTAR LISTADO PAGOS DEL PAGOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO PAGOS JUNTA BANIOS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Pagos Banios del Socio";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO PAGOS BANIOS SOCIO";
            return respt;
        }
    }

    public clsRespuestasJSON<string> ObtenerDocumentoTransferenciaPDFWeb(string sCodigoSocio, string sCodigoMovimiento, string sTipoTransferencia)
    {
        clsRespuestasJSON<string> respt = new clsRespuestasJSON<string>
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
            var recursosReimComprob = new RecursosReimpresionComprobantes();
            string rutaComprobante = "";
            string documento = "";

            if (sTipoTransferencia.Equals("TransferenciaInterna"))
            {
                clsRespuestasJSON<clsDatosComprobante> comprobanteTrxInt = recursosReimComprob._GenerarComprobanteTrxInterna(sCodigoMovimiento, sCodigoSocio, out rutaComprobante);
                documento = comprobanteTrxInt.sPayload.comprobanteBase64;
            }
            else if (sTipoTransferencia.Equals("TransferenciaSPI"))
            {
                clsRespuestasJSON<clsDatosComprobante> comprobanteTrxSPI = recursosReimComprob._GenerarComprobanteSPI("C", sCodigoMovimiento, sCodigoSocio, out rutaComprobante);
                documento = comprobanteTrxSPI.sPayload.comprobanteBase64;
            }
            else if (sTipoTransferencia.Equals("TransferenciaPD"))
            {
                clsRespuestasJSON<clsDatosComprobante> comprobanteTrxPD = recursosReimComprob._GenerarComprobantePagoDirecto("C", sCodigoMovimiento, out rutaComprobante);
                documento = comprobanteTrxPD.sPayload.comprobanteBase64;
            }

            if (documento == null || documento == "")
            {
                respt.sPayload = documento;
                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.TipoError = "ERROR";
                respt.sRespuesta.DescripcionError = "No se pudo generar el comprobante";
            }
            else
            {
                respt.sPayload = documento;
                respt.sRespuesta.CodigoError = "0";
                respt.sRespuesta.TipoError = "OK";
                respt.sRespuesta.DescripcionError = "Comprobante generado correctamente";
            }

            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = sCodigoSocio,
                Forma = "EXCEPTION : OBTIENE COMPROBANTE DE TRANSFERENCIA WEB",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL COMPROBANTE",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el comprobante";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER COMPROBANTE DE TRANSFERENCIA";
            return respt;
        }
    }

    /**************************************************************
    *       Implementación Reimprimir Comprobantes WEB INICIO 
    ***************************************************************/
    public clsRespuestasJSON<clsDatosComprobante> GeneraComprobanteSPI(string sTipo, string sCodigoMovimiento, string codigoSocio)
    {
        var recursosReimComprob = new RecursosReimpresionComprobantes();
        string rutaComprobante = "";
        return recursosReimComprob._GenerarComprobanteSPI(sTipo, sCodigoMovimiento, codigoSocio, out rutaComprobante);
    }

    public clsRespuestasJSON<clsDatosComprobante> GeneraComprobantePagoTCExterno(string sTipo, string sCodigoMovimiento, string codigoSocio)
    {
        var recursosReimComprob = new RecursosReimpresionComprobantes();
        string rutaComprobante = "";
        return recursosReimComprob._GenerarComprobantePagoTCExterno(sTipo, sCodigoMovimiento, codigoSocio, out rutaComprobante);
    }

    public clsRespuestasJSON<clsDatosComprobante> GeneraComprobantePagoDirecto(string sTipo, string sCodigoMovimiento)
    {
        var recursosCommonsService = new RecursosReimpresionComprobantes();
        string rutaComprobante = "";
        return recursosCommonsService._GenerarComprobantePagoDirecto(sTipo, sCodigoMovimiento, out rutaComprobante);
    }

    public clsRespuestasJSON<clsDatosComprobante> GeneraComprobanteTrxInterna(string sCodigoMovimiento, string sCodigoSocio)
    {
        var recursosReimComprob = new RecursosReimpresionComprobantes();
        string rutaComprobante;
        return recursosReimComprob._GenerarComprobanteTrxInterna(sCodigoMovimiento, sCodigoSocio, out rutaComprobante, "");
    }

    public Stream DownloadComprobanteTransferencia(string sTipo, string sCodigoMovimiento, string codigoSocio, string tipoComprobante)
    {
        try
        {
            var recursosReimComprob = new RecursosReimpresionComprobantes();
            string rutaComprobante = "";

            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            byte[] pdfBytes = null;

            if (sCodigoMovimiento.Length == 0)
            {
                pdfBytes = System.IO.File.ReadAllBytes(rutaComprobante);
                //throw new ArgumentNullException(paramName: sCodigoMovimiento, message: "Ingresa el código del movimiento para generar el comprobante");
                return new MemoryStream(pdfBytes);
            }

            if (tipoComprobante.Trim().Equals("PD"))
            {
                WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "COMPROBANTE_PD_" + sCodigoMovimiento + "_" + DateTime.Now.Ticks + ".pdf");
                recursosReimComprob._GenerarComprobantePagoDirecto(sTipo, sCodigoMovimiento, out rutaComprobante);
                pdfBytes = System.IO.File.ReadAllBytes(rutaComprobante);
            }
            else if (tipoComprobante.Trim().Equals("SPI"))
            {
                WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "COMPROBANTE_SPI_" + sCodigoMovimiento + "_" + DateTime.Now.Ticks + ".pdf");
                recursosReimComprob._GenerarComprobanteSPI(sTipo, sCodigoMovimiento, codigoSocio, out rutaComprobante);
                pdfBytes = System.IO.File.ReadAllBytes(rutaComprobante);
            }
            else if (tipoComprobante.Trim().Equals("TC"))
            {
                WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "COMPROBANTE_TC_" + sCodigoMovimiento + "_" + DateTime.Now.Ticks + ".pdf");
                recursosReimComprob._GenerarComprobantePagoTCExterno(sTipo, sCodigoMovimiento, codigoSocio, out rutaComprobante);
                pdfBytes = System.IO.File.ReadAllBytes(rutaComprobante);
            }

            return new MemoryStream(pdfBytes);
        }
        catch (Exception ex)
        {
            Trace.WriteLine(ex.StackTrace);
            throw ex;
        }
    }

    public clsRespuestasJSON GeneraComprobantesTrxsMasivo(string sCodigoSocio, string sFechaInicio, string sFechaFinal)
    {
        var recursosReimComprob = new RecursosReimpresionComprobantes();
        return recursosReimComprob._GenerarComprobantesMasivo(sCodigoSocio, sFechaInicio, sFechaFinal);
    }

    public clsRespuestasJSON<String> EnmascararCtaBancariaNumTarjeta(string CtaBancariaNumTarjeta)
    {
        string datoEnmascarado = "";
        clsRespuestasJSON<String> respuesta = new clsRespuestasJSON<String> { sRespuesta = new clsRespuestasJSON { CodigoError = "0", TipoError = "" } };
        try
        {
            var utilsRC = new clsUtilsReimpresionComprobantes();
            string ctaEnmascarada = utilsRC.emascararCuentas(CtaBancariaNumTarjeta);
            if (ctaEnmascarada != "")
            {
                datoEnmascarado = ctaEnmascarada;
                respuesta.sPayload = datoEnmascarado;
                respuesta.sRespuesta.CodigoError = "0";
                respuesta.sRespuesta.TipoError = "OK";
                respuesta.sRespuesta.DescripcionError = "Cuenta bancaria y/o número de tarjeta enmascarada correctamente.";
            }
            else
            {
                respuesta.sPayload = datoEnmascarado;
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "No se pudo enmascarar la cuenta bancaria y/o número de tarjeta.";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : ENMASCARAR CUENTAS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE ENMASCARAR LA CUENTA",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respuesta.sPayload = datoEnmascarado;
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "EXCEPTION";
            respuesta.sRespuesta.DescripcionError = "Exception: No se pudo enmascarar la cuenta bancaria y/o número de tarjeta.";

            return respuesta;
        }
    }
}
