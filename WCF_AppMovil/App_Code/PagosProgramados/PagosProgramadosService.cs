using CapaDatos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using CapaDatosPagosProgramados;
using System.Linq;
using System.Web;
using CapaDatosPagosProgramados.Modelos;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;
using Newtonsoft.Json;
using CapaDeDatosExtremeMediator.Modelos.MunicipioMacas;
using CapaDatosTarjetasDeCredito;

/// <summary>
/// Descripción breve de PagosProgramados
/// </summary>
public class PagosProgramadosService : IPagosProgramadosService
{

    static string sPVError, sError;
    const int codigoEmpresa = 1;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    string[] datosConexionBD = new string[3];

    public PagosProgramadosService()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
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
            DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoCategoriasPagoServicios(out sPVError, out sError));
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

    public clsRespuestasJSON<List<clsServiciosPagos>> ListarServiciosPagos(string grupo)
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
            DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoServiciosPagos(grupo, out sPVError, out sError));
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


    public clsRespuestasJSON<General> ConsultaGeneral(string terminal, string codTransaccion, string tipoServicio, string tipoConsulta, string referencia, 
        string codSocio, string categoria, string servicio, string empresa)
    {
        clsRespuestasJSON<General> respt = new clsRespuestasJSON<General>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        string MsgErr, MappedRespCode, Respuesta = "", RetCode, mensajeError, sExisteReferencia;


        Conexion();
        new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).referenciaExistente(referencia, categoria, servicio, empresa, out sExisteReferencia, out sError, out sPVError);

        if (sExisteReferencia.Equals("NO"))
        {
            clsConsultaWSem cls = new clsConsultaWSem();

            if (codTransaccion == "10300")
            {
                DataConsulta dataConsulta = new DataConsulta();
                dataConsulta.ObtenertramaCisnergia(out mensajeError, out tipoConsulta);
            }

            cls.consultaPago(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, codSocio, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
            respt.sRespuesta.CodigoError = MappedRespCode;
            respt.sRespuesta.TipoError = "";
            respt.sRespuesta.DescripcionError = MsgErr;

            General general = new General();

            if (Respuesta.Length != 0 && MappedRespCode == "0")
            {
                string deuda = "";
                string tieneDeuda = "NO";
                string nombreDeudor = "";
                string idDeudor = "";

                if (codTransaccion == "10100")
                {
                    byte[] decbuff = Convert.FromBase64String(Respuesta);
                    string res = System.Text.Encoding.UTF8.GetString(decbuff);
                    List<DeudasEtapa> respEtapa = JsonConvert.DeserializeObject<List<DeudasEtapa>>(res);

                    for (int i = 0; i < respEtapa.Count; i++)
                    {
                        deuda = respEtapa[i].deudaActual;
                        nombreDeudor = respEtapa[i].nombreRazonSocial;
                        idDeudor = respEtapa[i].identificacionDeuda;
                    }
                    if (!deuda.Equals("0"))
                        tieneDeuda = "SI";

                    general.deudaTotal = deuda;
                    general.tieneDeuda = tieneDeuda;
                    general.nombrePersona = nombreDeudor;
                    general.idPersona = idDeudor;

                    respt.sRespuesta.CodigoError = "OK";
                    respt.sPayload = general;

                }

                if (codTransaccion == "10000")
                {
                    byte[] decbuff = Convert.FromBase64String(Respuesta);
                    string res = System.Text.Encoding.UTF8.GetString(decbuff);
                    RespuestaConsultaMacas resp = JsonConvert.DeserializeObject<RespuestaConsultaMacas>(res);

                    deuda = resp.valorAPagar;
                    nombreDeudor = resp.contribuyente.razonSocial;
                    idDeudor = resp.contribuyente.identificacion;

                    if (!deuda.Equals("0"))
                        tieneDeuda = "SI";

                    general.deudaTotal = deuda;
                    general.tieneDeuda = tieneDeuda;
                    general.nombrePersona = nombreDeudor;
                    general.idPersona = idDeudor;

                    respt.sRespuesta.CodigoError = "OK";
                    respt.sPayload = general;

                }

                if (codTransaccion == "10300")
                {
                    byte[] decbuff = Convert.FromBase64String(Respuesta);
                    string res = System.Text.Encoding.UTF8.GetString(decbuff);
                    List<RespuestaConsultaCisnergia> respCisnergia = JsonConvert.DeserializeObject<List<RespuestaConsultaCisnergia>>(res);

                    for (int i = 0; i < respCisnergia.Count; i++)
                    {
                        deuda = respCisnergia[i].amountTotalOpen;
                        nombreDeudor = respCisnergia[i].partyFormattedName;
                        idDeudor = respCisnergia[i].partyReference;
                    }
                    if (!deuda.Equals("0.0"))
                        tieneDeuda = "SI";

                    general.deudaTotal = deuda;
                    general.tieneDeuda = tieneDeuda;
                    general.nombrePersona = nombreDeudor;
                    general.idPersona = idDeudor;

                    respt.sRespuesta.CodigoError = "OK";
                    respt.sPayload = general;
                }
            }
            else
            {
                if (codTransaccion == "10300")
                {
                    if (MsgErr.Equals("No tiene deudas pendientes") || RetCode.Equals("10335"))
                    {
                        string nombreDeudor = "";
                        string idDeudor = "";

                        byte[] decbuff = Convert.FromBase64String(Respuesta);
                        string res = System.Text.Encoding.UTF8.GetString(decbuff);
                        List<RespuestaConsultaCisnergia> respCisnergia = JsonConvert.DeserializeObject<List<RespuestaConsultaCisnergia>>(res);

                        for (int i = 0; i < respCisnergia.Count; i++)
                        {
                            nombreDeudor = respCisnergia[i].partyFormattedName;
                            idDeudor = respCisnergia[i].partyReference;
                        }

                        general.deudaTotal = "0";
                        general.tieneDeuda = "NO";
                        general.nombrePersona = nombreDeudor;
                        general.idPersona = idDeudor;

                        respt.sRespuesta.CodigoError = "OK";
                        respt.sPayload = general;
                    }
                }
            }
        }
        else
        {
            respt.sRespuesta.CodigoError = "-2";
            respt.sRespuesta.TipoError = "";
            respt.sRespuesta.DescripcionError = "Estimado/a socio/a: ya existe un contrato de pago para el servicio y código/número seleccionados.";
        }

        return respt;
    }

    public clsRespuestasJSON<List<CodigosMediator>> ListarCodigoMediator(string idEntidad)
    {
        clsRespuestasJSON<List<CodigosMediator>> respt = new clsRespuestasJSON<List<CodigosMediator>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<CodigosMediator> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerCodigosMediator(idEntidad, out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<CodigosMediator>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            CodigosMediator codigos = new CodigosMediator();
                            codigos.codigo_consulta = ds.Tables[0].Rows[i]["CODIGO_CONSULTA"].ToString();
                            codigos.codigo_reverso = ds.Tables[0].Rows[i]["CODIGO_REVERSO"].ToString();
                            codigos.codigo_pago = ds.Tables[0].Rows[i]["CODIGO_PAGO"].ToString();
                            codigos.codigo_conciliacion = ds.Tables[0].Rows[i]["CODIGO_CONCILIACION"].ToString();

                            lista.Add(codigos);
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
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO CODIGOS PAGO DE SERVICIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar las Codigos de Pago de Servicios";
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
                    Mensaje = "ERROR BD: OBTENER LISTADO CODIGOS PAGO DE SERVICIOS",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar las Codigos de Pago de Servicios";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : OBTENER LISTADO CODIGOS PAGO DE SERVICIOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER EL LISTADO DE CODIGOS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Codigos.";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO CODIGOS PAGO DE SERVICIOS";
            return respt;
        }
    }

    //public clsRespuestasJSON<List<clsServiciosPagos>> listaAnio(string grupo, string tipoPago)
    //{
    //    clsRespuestasJSON<List<clsServiciosPagos>> respt = new clsRespuestasJSON<List<clsServiciosPagos>>
    //    {
    //        sRespuesta = new clsRespuestasJSON
    //        {
    //            CodigoError = "ERROR",
    //            DescripcionError = "",
    //            TipoError = ""
    //        },
    //    };
    //    List<clsServiciosPagos> lista = null;
    //    try
    //    {
    //        Conexion();
    //        DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoServiciosPagos(grupo, tipoPago, out sPVError, out sError));
    //        if (sPVError.Length == 0)
    //        {
    //            if (sError.Length == 0)
    //            {
    //                if (ds.Tables[0].Rows.Count > 0)
    //                {
    //                    lista = new List<clsServiciosPagos>();
    //                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
    //                    {
    //                        clsServiciosPagos servicio = new clsServiciosPagos();
    //                        servicio.nombre = ds.Tables[0].Rows[i]["NOMBRE"].ToString();
    //                        servicio.tipoPago = ds.Tables[0].Rows[i]["TIPO_PAGO"].ToString();
    //                        servicio.descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
    //                        servicio.codigoRef1 = ds.Tables[0].Rows[i]["CODIGO_REF1"].ToString();
    //                        servicio.codigoRef2 = ds.Tables[0].Rows[i]["CODIGO_REF2"].ToString();
    //                        servicio.nombreReferencia = ds.Tables[0].Rows[i]["NOMBRE_REFERENCIA"].ToString();
    //                        servicio.idEntidad = Convert.ToInt64(ds.Tables[0].Rows[i]["ID_ENTIDAD"].ToString());
    //                        lista.Add(servicio);
    //                    }
    //                    respt.sRespuesta.CodigoError = "0";
    //                    respt.sRespuesta.DescripcionError = "Información Correcta.";
    //                    respt.sRespuesta.TipoError = "DATOS OK";
    //                    respt.sPayload = lista;
    //                    return respt;
    //                }
    //                else
    //                {
    //                    respt.sRespuesta.CodigoError = "-1";
    //                    respt.sRespuesta.DescripcionError = "No se encontraron resultados";
    //                    respt.sRespuesta.TipoError = "NO DATA";
    //                    return respt;
    //                }
    //            }
    //            else
    //            {
    //                LogError.LogFile(new ErrorParams
    //                {
    //                    CodigoSocio = "0",
    //                    Forma = "WS_GENERAL",
    //                    Mensaje = "ERROR CONSULTA: OBTENER LISTADO SERVICIOS PAGOS",
    //                    IdDispositivo = "APP",
    //                    Plataforma = "APP",
    //                    Error = sError
    //                });

    //                respt.sRespuesta.CodigoError = "1";
    //                respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos";
    //                respt.sRespuesta.TipoError = "ERROR CONSULTA";
    //                return respt;
    //            }
    //        }
    //        else
    //        {
    //            LogError.LogFile(new ErrorParams
    //            {
    //                CodigoSocio = "0",
    //                Forma = "WS_GENERAL",
    //                Mensaje = "ERROR BD: OBTENER LISTADO SERVICIOS PAGOS",
    //                IdDispositivo = "APP",
    //                Plataforma = "APP",
    //                Error = sPVError
    //            });

    //            respt.sRespuesta.CodigoError = "2";
    //            respt.sRespuesta.DescripcionError = "Error al consultar los Servicios Pagos";
    //            respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
    //            return respt;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        LogError.LogFile(new ExceptionParams
    //        {
    //            CodigoSocio = "0",
    //            Forma = "EXCEPTION : CONSULTAR LISTADO DE SERVICIOS PAGOS",
    //            Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CONSULTAR EL LISTADO SERVICIOS PAGOS",
    //            IdDispositivo = "APP",
    //            Plataforma = "APP",
    //            Ex = ex
    //        });

    //        respt.sRespuesta.CodigoError = "3";
    //        respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de obtener el listado de Servicios Pagos";
    //        respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO SERVICIOS PAGOS";
    //        return respt;
    //    }
    //}


    clsRespuestasJSON<respuestaProgramado> IPagosProgramadosService.generarContratoProgramado(string codigoSocio, string formaPago, string cuentaTarjetaDebito, string categoriaId, string servicioId, string empresaId, string referenciaServicio, 
                                                string descripcionServicio, string finicio, string ffinal, string contratoIndefinido, string estado, string emailNotificador, string tipoReferencia, string empresaNombre, string categoriaNombre,
                                                string cuentaTarjeta, string nombreDeudor, string idDeudor, string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo,
                                                    string sLatitud, string sLongitud, string ipDispositivo, string estadoPP, string observaciones)
    {
        clsRespuestasJSON<respuestaProgramado> respt = new clsRespuestasJSON<respuestaProgramado>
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
            DateTime fechaFinal = new DateTime(); 

            bool fechaIlimitada = false;
            int contratoInde = 0;

            if (contratoIndefinido.Equals("true"))
            {
                fechaFinal = DateTime.Parse("2999-12-31");
                contratoInde = 1;
            }
            else
            {
                contratoInde = 0;
                fechaFinal = DateTime.Parse(ffinal);
            }


            var fechaInicio = DateTime.Parse(finicio);

            var pago = new PagoProgramado();

            Conexion();
            Boolean r =  new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).generarContratoProgramado(codigoSocio, formaPago, cuentaTarjetaDebito, categoriaId, servicioId, empresaId,
                                                                                                                                        referenciaServicio, descripcionServicio, fechaInicio, fechaFinal, contratoInde, estado,
                                                                                                                                        emailNotificador, tipoReferencia, cuentaTarjeta, nombreDeudor, idDeudor, cedulaSocioEnc, uuidDispositivo, plataformaDispositivo,
                                                                                                                                        sLatitud, sLongitud, ipDispositivo, estadoPP, observaciones, out sPVError, out sError);

               
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    respt.sRespuesta.CodigoError = "0";
                    respt.sRespuesta.DescripcionError = "Pago Programado Generado";
                    respt.sRespuesta.TipoError = "DATOS GENERADOS";
                    pago.sendMailPagoProgramado(referenciaServicio, categoriaNombre, empresaNombre, formaPago, codigoSocio, emailNotificador);

                    //  public void sendMailPagoProgramado(string codigoContrato, string servicio, string empresa, string formaDePago, string codigoSocio)

                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "EXCEPTION : GENERAR CONTRATO PROGRAMADO",
                        Mensaje = "OCURRIO UN ERROR AL MOMENTO DE GENERAR EL CONTRATO PROGRAMADO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al generar contrato de pago programado";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "EXCEPTION : GENERAR CONTRATO PROGRAMADO",
                    Mensaje = "OCURRIO UN ERROR AL MOMENTO DE GENERAR EL CONTRATO PROGRAMADO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al generar contrato de pago programado";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
            
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : GENERAR CONTRATO PROGRAMADO",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE GENERAR EL CONTRATO PROGRAMADO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de generar contrato de pago programado";
            respt.sRespuesta.TipoError = "EXCEPTION : GENERAR CONTRATO PROGRAMADO";

            return respt;
        }

    }

    public clsRespuestasJSON<List<ListaContratos>> listarPagosContratos(string codigoSocio)
    {
        clsRespuestasJSON<List<ListaContratos>> respt = new clsRespuestasJSON<List<ListaContratos>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<ListaContratos> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtenerListadoContratos(codigoSocio, out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<ListaContratos>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            ListaContratos contratos = new ListaContratos();

                            contratos.codigo_contrato = ds.Tables[0].Rows[i]["CODIGO_CONTRATO"].ToString();
                            contratos.empresa = ds.Tables[0].Rows[i]["EMPRESA"].ToString();
                            contratos.servicio = ds.Tables[0].Rows[i]["SERVICIO"].ToString();
                            contratos.referencia_pago = ds.Tables[0].Rows[i]["REFERENCIA_PAGO"].ToString();
                            contratos.nombre_contribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            contratos.fecha_inicio = ds.Tables[0].Rows[i]["FINICIO"].ToString();
                            contratos.fecha_final = ds.Tables[0].Rows[i]["FFINAL"].ToString();
                            contratos.forma_pago = ds.Tables[0].Rows[i]["FORMA_PAGO"].ToString();
                            contratos.cuenta_tarjeta = ds.Tables[0].Rows[i]["CUENTA_TARJETA_REGISTRO"].ToString();
                            contratos.relacion = ds.Tables[0].Rows[i]["RELACION"].ToString();

                            lista.Add(contratos);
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
                        Mensaje = "ERROR CONSULTA: OBTENER LISTADO CONTRATOS PROGRAMADOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar listado de contratos programados";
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
                    Mensaje = "ERROR BD: OBTENER LISTADO CONTRATOS PROGRAMADO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar listado de contratos programados";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : OBTENER LISTADO CONTRATOS PROGRAMADO",
                Mensaje = "OCURRIO UN al OBTENER LISTADO CONTRATOS PROGRAMADO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Error al consultar listado de contratos programados.";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER LISTADO CONTRATOS PROGRAMADOS";
            return respt;
        }
    }

    public clsRespuestasJSON<respuestaProgramado> eliminarContratoProgramado(string codigo_contrato, string codigoSocio)
    {
        clsRespuestasJSON<respuestaProgramado> respt = new clsRespuestasJSON<respuestaProgramado>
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

            Conexion();
            new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).actualizarEstadoContrato(codigo_contrato, out sPVError, out sError);

            var pago = new PagoProgramado();
               
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    respt.sRespuesta.CodigoError = "0";
                    respt.sRespuesta.DescripcionError = "Pago Programado Cancelado";
                    respt.sRespuesta.TipoError = "PAGO CANCELADO";

                    pago.sendMailCancelacionProgramado(codigo_contrato, codigoSocio);
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "EXCEPTION : CANCELAR CONTRATO PROGRAMADO",
                        Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CANCELAR EL CONTRATO PROGRAMADO",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al cancelar contrato de pago programado";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "EXCEPTION : CANCELAR CONTRATO PROGRAMADO",
                    Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CANCELAR EL CONTRATO PROGRAMADO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al cancelar contrato de pago programado";
                respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                return respt;
            }
            
            return respt;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : CANCELAR CONTRATO PROGRAMADO",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE CANCELAR EL CONTRATO PROGRAMADO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de cancelar contrato de pago programado";
            respt.sRespuesta.TipoError = "EXCEPTION : CANCELAR CONTRATO PROGRAMADO";

            return respt;
        }
    }

    public clsRespuestasJSON<List<historialPagos>> listarHistorialPagos(string codigoSocio, string empresa, string categoria, string finicio, string ffinal)
    {
        clsRespuestasJSON<List<historialPagos>> respt = new clsRespuestasJSON<List<historialPagos>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<historialPagos> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).listarHistorialPagos(codigoSocio, empresa, categoria, "", finicio, ffinal, out sPVError, out sError));
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<historialPagos>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            historialPagos historialPagos = new historialPagos();
                            historialPagos.codigo_contrato = ds.Tables[0].Rows[i]["CODIGO_CONTRATO"].ToString();
                            historialPagos.estado = ds.Tables[0].Rows[i]["ESTADO"].ToString();
                            historialPagos.empresa = ds.Tables[0].Rows[i]["EMPRESA"].ToString();
                            historialPagos.servicio = ds.Tables[0].Rows[i]["SERVICIO"].ToString();
                            historialPagos.referencia_pago = ds.Tables[0].Rows[i]["REFERENCIA_PAGO"].ToString();
                            historialPagos.nombre_contribuyente = ds.Tables[0].Rows[i]["NOMBRE_CONTRIBUYENTE"].ToString();
                            historialPagos.fecha_pago = ds.Tables[0].Rows[i]["FECHAPAGO"].ToString();
                            string valor = ds.Tables[0].Rows[i]["VALOR"].ToString();

                            if (valor.Contains(","))
                            {
                                string[] subs = valor.Split(',');
                                if (subs[1].Length < 2)
                                    valor = valor + "0";
                            }
                            else
                                valor = valor + ",00";
                            
                            historialPagos.valor = valor;
                            historialPagos.forma_pago = ds.Tables[0].Rows[i]["FORMA_PAGO"].ToString();
                            historialPagos.cuenta_tarjeta = ds.Tables[0].Rows[i]["CUENTA_TARJETA_REGISTRO"].ToString();
                            historialPagos.codigo_movimiento = ds.Tables[0].Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            historialPagos.relacion = ds.Tables[0].Rows[i]["RELACION"].ToString();
                            lista.Add(historialPagos);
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

    public clsRespuestasJSON<string> ObtenerContrato(string formaPago, string categoria, string servicio, string referencia, long codigoSocio, string cuentaTarjeta, 
                                                    string fechaFin, long canal)
    {
        clsRespuestasJSON<string> respuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        try
        {
            //CommonsService clase = new CommonsService

            Conexion();
            clsPagosProgramados pp = new clsPagosProgramados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string contrato = pp.GenerarContratoPP(categoria, servicio, referencia, cuentaTarjeta, formaPago, fechaFin, codigoSocio, canal, out sPVError, out sError);

            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "CONTRATO TARJETA DE CREDITO",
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
                    CodigoSocio = "0",
                    Forma = "CONTRATO TARJETA DE CREDITO",
                    Mensaje = "",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sPVError;
                return respuesta;
            }

            respuesta.sPayload = contrato;
            respuesta.sRespuesta.TipoError = "CONTRATO DE RECAUDACIÓN DE PAGOS POR SERVICIOS GENERALES";
            return respuesta;

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = "Exception: Ha ocurrido un error al momento de generar el contrato.",
                Forma = "CONTRATO TARJETA DE CREDITO"
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al momento de generar el contrato.";
            return respuesta;
        }
    }
}