using CapaDatos;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaDeDatosRecaudacionAfiliados;
using CapaDeDatosRecaudacionAfiliados.Models;
using CapaModelo;
using CapaSeguridades;
using CapaTransferencias;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Descripción breve de clsReimpresionComprobantes
/// </summary>
public class RecaudacionAfiliadosService : IRecaudacionAfiliadosService
{
    static string sPVError, sError;
    const int codigoEmpresa = 1;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    string[] datosConexionBD = new string[3];

    private RecursosJWT recursosJWT = new RecursosJWT();

    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public clsRespuestasJSON<List<Instituciones>> ListarInstituciones()
    {
        clsRespuestasJSON<List<Instituciones>> respt = new clsRespuestasJSON<List<Instituciones>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<Instituciones> lista = null;
        try
        {
            Conexion();
            DataSet ds = (new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ListaInstituciones(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lista = new List<Instituciones>();
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Instituciones institucion = new Instituciones();
                            institucion.codigo = ds.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString();
                            institucion.nombre = ds.Tables[0].Rows[i]["NOMBRE"].ToString();
                            institucion.representante = ds.Tables[0].Rows[i]["REPRESENTANTE"].ToString();
                            institucion.lugarDireccion = ds.Tables[0].Rows[i]["LUGAR_DIR"].ToString();
                            institucion.callePrin = ds.Tables[0].Rows[i]["CALLE_PRIN"].ToString();
                            institucion.calleSecu = ds.Tables[0].Rows[i]["CALLE_SECU"].ToString();
                            institucion.numeroCasa = ds.Tables[0].Rows[i]["NUMEROCASA"].ToString();
                            institucion.sector = ds.Tables[0].Rows[i]["SECTOR"].ToString();
                            institucion.barrio = ds.Tables[0].Rows[i]["BARRIO"].ToString();
                            institucion.referencia = ds.Tables[0].Rows[i]["REFERENCIA"].ToString();
                            institucion.ruc = ds.Tables[0].Rows[i]["RUC"].ToString();
                            institucion.ctaRecaudacion = ds.Tables[0].Rows[i]["NUMERO_CUENTA_COOP"].ToString();
                            institucion.codProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                            institucion.codTransaccion = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                            institucion.codConcepto = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();

                            //---Obtiene el correo electronico de la institucion
                            Conexion();
                            string email = (new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).ObtieneEmailInstitucion(ds.Tables[0].Rows[i]["RUC"].ToString(), "1"));
                            institucion.email = email;
                            lista.Add(institucion);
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
                        Error = sPVError
                    });

                    respt.sRespuesta.CodigoError = "1";
                    respt.sRespuesta.DescripcionError = "Error al consultar los Tipos de Comprobantes";
                    respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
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
                    Error = sError
                });

                respt.sRespuesta.CodigoError = "2";
                respt.sRespuesta.DescripcionError = "Error al consultar los Tipos de Comprobantes";
                respt.sRespuesta.TipoError = "ERROR CONSULTA";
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

    public clsRespuestasJSON<List<DatosDeudor>> ConsultaValoresRecaudacion(string sFiltro, string sDato, string sCodigoInstitucion)
    {
        clsRespuestasJSON<List<DatosDeudor>> respt = new clsRespuestasJSON<List<DatosDeudor>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        List<DatosDeudor> listaDeuda;
        int contCancelados = 0;
        int contPendientes = 0;
        int contNoVigentes = 0;

        CultureInfo cultures = new CultureInfo("en-US");
        DataSet dt1;
        clsProcedimientosRecauAfiliados procRecauda;
        try
        {
            if (sFiltro.Equals("ALL"))//--Devuelve todo el listado
            {
                Conexion();
                procRecauda = new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dt1 = procRecauda.ListarDeudaInstitucion(sCodigoInstitucion, out sError);

                if (sError.Length == 0)
                {
                    if (dt1.Tables[0].Rows.Count > 0)
                    {
                        listaDeuda = new List<DatosDeudor>();
                        for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
                        {
                            if (dt1.Tables[0].Rows[i]["ESTADO"].ToString().Equals("P"))
                            {
                                DatosDeudor datos = new DatosDeudor();
                                datos.numeroCarga = dt1.Tables[0].Rows[i]["NUMERO_CARGA"].ToString();
                                datos.codigoInstitucion = dt1.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString();
                                datos.codigoPersona = dt1.Tables[0].Rows[i]["CODIGO_PERSONA"].ToString();
                                datos.numeroIdentificacion = dt1.Tables[0].Rows[i]["NUMERO_IDENTIFICACION"].ToString();
                                datos.nombres = dt1.Tables[0].Rows[i]["NOMBRES"].ToString();
                                datos.valor = Convert.ToDouble(dt1.Tables[0].Rows[i]["VALOR_TOTAL"], cultures);
                                datos.concepto = dt1.Tables[0].Rows[i]["CONCEPTO"].ToString();
                                datos.email = dt1.Tables[0].Rows[i]["EMAIL"].ToString();
                                datos.idEstado = dt1.Tables[0].Rows[i]["ESTADO"].ToString();
                                datos.estado = dt1.Tables[0].Rows[i]["EST"].ToString();
                                datos.fechaVigencia = Convert.ToDateTime(dt1.Tables[0].Rows[i]["FECHA_VIGENCIA_FIN"].ToString()).ToString("dd/MM/yyyy");
                                listaDeuda.Add(datos);
                                contPendientes++;
                            }
                        }

                        //---Si todo es Correcto
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = listaDeuda;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "2";
                        respt.sRespuesta.DescripcionError = "No se encontraron registros para la Entidad.";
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
                        Mensaje = "ERROR BD: OBTENER DATOS RECAUDACION VARIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "2";
                    respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al consultar los valores a pagar. Intente nuevamente.";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else if (sFiltro.Equals("N"))//----Búsqueda por Nombres
            {
                Conexion();
                procRecauda = new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dt1 = procRecauda.BusquedaDeudasPorNombres(sDato, sCodigoInstitucion, out sError);

                if (sError.Length == 0)
                {
                    if (dt1.Tables[0].Rows.Count > 0)
                    {
                        listaDeuda = new List<DatosDeudor>();
                        for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
                        {
                            if (dt1.Tables[0].Rows[i]["ESTADO"].ToString().Equals("P"))
                            {
                                DatosDeudor datos = new DatosDeudor();
                                datos.numeroCarga = dt1.Tables[0].Rows[i]["NUMERO_CARGA"].ToString();
                                datos.codigoInstitucion = dt1.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString();
                                datos.codigoPersona = dt1.Tables[0].Rows[i]["CODIGO_PERSONA"].ToString();
                                datos.numeroIdentificacion = dt1.Tables[0].Rows[i]["NUMERO_IDENTIFICACION"].ToString();
                                datos.nombres = dt1.Tables[0].Rows[i]["NOMBRES"].ToString();
                                datos.valor = Convert.ToDouble(dt1.Tables[0].Rows[i]["VALOR_TOTAL"], cultures);
                                datos.concepto = dt1.Tables[0].Rows[i]["CONCEPTO"].ToString();
                                datos.email = dt1.Tables[0].Rows[i]["EMAIL"].ToString();
                                datos.idEstado = dt1.Tables[0].Rows[i]["ESTADO"].ToString();
                                datos.estado = dt1.Tables[0].Rows[i]["EST"].ToString();
                                datos.fechaVigencia = Convert.ToDateTime(dt1.Tables[0].Rows[i]["FECHA_VIGENCIA_FIN"].ToString()).ToString("dd/MM/yyyy");
                                listaDeuda.Add(datos);
                                contPendientes++;
                            }
                            else if (dt1.Tables[0].Rows[i]["ESTADO"].ToString().Equals("C"))
                            {
                                contCancelados++;
                            }
                        }

                        log.Info("CONT_PENDIENTES...:" + contPendientes + " CONT_NOVIGENTES...:" + contNoVigentes + " CONT_CANCELADOS...:" + contCancelados + "\n\n");
                        if (contPendientes == 0 && contCancelados == 0)//---Si no existe coincidencias con el filtro de busqueda
                        {
                            respt.sRespuesta.CodigoError = "-1";
                            respt.sRespuesta.TipoError = "NO DATA";
                            respt.sRespuesta.DescripcionError = "No se encontraron coincidencias para los nombres " + sDato.ToUpper();
                            return respt;
                        }
                        else if (contPendientes == 0 && contCancelados > 0)//---Verifica si en la lista no existe registros con Deuda y toda las deudas estan Canceladas
                        {
                            respt.sRespuesta.CodigoError = "1";
                            respt.sRespuesta.DescripcionError = "No existen pagos pendientes";
                            respt.sRespuesta.TipoError = "DATOS OK";
                            respt.sPayload = listaDeuda;
                            return respt;
                        }

                        //---Si todo es Correcto
                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.DescripcionError = "Información Correcta.";
                        respt.sRespuesta.TipoError = "DATOS OK";
                        respt.sPayload = listaDeuda;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "2";
                        respt.sRespuesta.DescripcionError = "No se encontraron registros para el filtro de búsqueda.";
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
                        Mensaje = "ERROR BD: OBTENER DATOS RECAUDACION VARIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "2";
                    respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al consultar los valores a pagar. Intente nuevamente.";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
            else //----Búsqueda por Código y Número de Identificación
            {
                Conexion();
                procRecauda = new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                dt1 = procRecauda.BusquedaNominas(sFiltro, sDato, sCodigoInstitucion, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (dt1.Tables[0].Rows.Count > 0)
                        {
                            listaDeuda = new List<DatosDeudor>();
                            for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
                            {
                                string codigoInstitucion = dt1.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString();
                                string fvigenciafin = dt1.Tables[0].Rows[i]["FECHA_VIGENCIA_FIN"].ToString();
                                string sfechaactual = DateTime.Now.ToString("dd/MM/yyyy");
                                string estadoDeuda = dt1.Tables[0].Rows[i]["ESTADO"].ToString();
                                if (sFiltro.Trim().Equals("C"))//---Filtro por Codigo
                                {
                                    if (estadoDeuda.Equals("P"))//---Pagos pendientes
                                    {
                                        if (sDato.Trim().Equals(dt1.Tables[0].Rows[i]["CODIGO_PERSONA"].ToString().Trim()))
                                        {
                                            DatosDeudor datos = new DatosDeudor();
                                            datos.numeroCarga = dt1.Tables[0].Rows[i]["NUMERO_CARGA"].ToString();
                                            datos.codigoInstitucion = dt1.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString();
                                            datos.codigoPersona = dt1.Tables[0].Rows[i]["CODIGO_PERSONA"].ToString();
                                            datos.numeroIdentificacion = dt1.Tables[0].Rows[i]["NUMERO_IDENTIFICACION"].ToString();
                                            datos.nombres = dt1.Tables[0].Rows[i]["NOMBRES"].ToString();
                                            datos.valor = Convert.ToDouble(dt1.Tables[0].Rows[i]["VALOR_TOTAL"], cultures);
                                            datos.concepto = dt1.Tables[0].Rows[i]["CONCEPTO"].ToString();
                                            datos.email = dt1.Tables[0].Rows[i]["EMAIL"].ToString();
                                            datos.idEstado = dt1.Tables[0].Rows[i]["ESTADO"].ToString();
                                            datos.estado = dt1.Tables[0].Rows[i]["EST"].ToString();
                                            datos.fechaVigencia = Convert.ToDateTime(dt1.Tables[0].Rows[i]["FECHA_VIGENCIA_FIN"].ToString()).ToString("dd/MM/yyyy");
                                            listaDeuda.Add(datos);
                                            contPendientes++;
                                        }
                                    }
                                    else if (estadoDeuda.Equals("P") && Convert.ToDateTime(fvigenciafin) < Convert.ToDateTime(sfechaactual))
                                    {
                                        contNoVigentes++;
                                    }
                                    else if (estadoDeuda.Equals("C"))
                                    {
                                        contCancelados++;
                                    }
                                }
                                else if (sFiltro.Trim().Equals("I"))//---Filtro por Identificacion
                                {
                                    if (dt1.Tables[0].Rows[i]["ESTADO"].ToString().Equals("P"))//---Pagos pendientes
                                    {
                                        if (sDato.Trim().Equals(dt1.Tables[0].Rows[i]["NUMERO_IDENTIFICACION"].ToString().Trim()))
                                        {
                                            DatosDeudor datos = new DatosDeudor();
                                            datos.numeroCarga = dt1.Tables[0].Rows[i]["NUMERO_CARGA"].ToString();
                                            datos.codigoInstitucion = dt1.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString();
                                            datos.codigoPersona = dt1.Tables[0].Rows[i]["CODIGO_PERSONA"].ToString();
                                            datos.numeroIdentificacion = dt1.Tables[0].Rows[i]["NUMERO_IDENTIFICACION"].ToString();
                                            datos.nombres = dt1.Tables[0].Rows[i]["NOMBRES"].ToString();
                                            datos.valor = Convert.ToDouble(dt1.Tables[0].Rows[i]["VALOR_TOTAL"], cultures);
                                            datos.concepto = dt1.Tables[0].Rows[i]["CONCEPTO"].ToString();
                                            datos.email = dt1.Tables[0].Rows[i]["EMAIL"].ToString();
                                            datos.idEstado = dt1.Tables[0].Rows[i]["ESTADO"].ToString();
                                            datos.estado = dt1.Tables[0].Rows[i]["EST"].ToString();
                                            datos.fechaVigencia = Convert.ToDateTime(dt1.Tables[0].Rows[i]["FECHA_VIGENCIA_FIN"].ToString()).ToString("dd/MM/yyyy");
                                            listaDeuda.Add(datos);
                                            contPendientes++;
                                        }
                                    }
                                    else if (estadoDeuda.Equals("P") && Convert.ToDateTime(fvigenciafin) < Convert.ToDateTime(sfechaactual))
                                    {
                                        contNoVigentes++;
                                    }
                                    else if (estadoDeuda.Equals("C"))
                                    {
                                        contCancelados++;
                                    }
                                }
                            }

                            log.Info("CONT_PENDIENTES...:" + contPendientes + " CONT_NOVIGENTES...:" + contNoVigentes + " CONT_CANCELADOS...:" + contCancelados + "\n\n");
                            if (contPendientes > 0 && contNoVigentes > 0)
                            {
                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.DescripcionError = "No registra deudas pendientes.";
                                respt.sRespuesta.TipoError = "DEUDA NO VIGENTE";
                                respt.sPayload = listaDeuda;
                                return respt;
                            }
                            if (contPendientes == 0 && contCancelados == 0)//---Si no existe coincidencias con el filtro de busqueda
                            {
                                respt.sRespuesta.CodigoError = "-1";
                                respt.sRespuesta.TipoError = "NO DATA";

                                if (sFiltro.Trim().Equals("C"))
                                {
                                    respt.sRespuesta.DescripcionError = "No se encontraron coincidencias para el Código " + sDato;
                                    return respt;
                                }
                                else if (sFiltro.Trim().Equals("I"))
                                {
                                    respt.sRespuesta.DescripcionError = "No se encontraron coincidencias para el número de identificación " + sDato;
                                    return respt;
                                }
                            }
                            else if (contPendientes == 0 && contCancelados > 0)//---Verifica si en la lista no existe registros con Deuda y toda las deudas estan Canceladas
                            {
                                respt.sRespuesta.CodigoError = "1";
                                respt.sRespuesta.DescripcionError = "No existen pagos pendientes";
                                respt.sRespuesta.TipoError = "DATOS OK";
                                respt.sPayload = listaDeuda;
                                return respt;
                            }

                            //---Si todo es Correcto
                            respt.sRespuesta.CodigoError = "0";
                            respt.sRespuesta.DescripcionError = "Información Correcta.";
                            respt.sRespuesta.TipoError = "DATOS OK";
                            respt.sPayload = listaDeuda;
                            return respt;
                        }
                        else
                        {
                            respt.sRespuesta.CodigoError = "2";
                            respt.sRespuesta.DescripcionError = "No se encontraron registros para el filtro de búsqueda.";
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
                            Mensaje = "ERROR CONSULTA: OBTENER DATOS RECAUDACION VARIOS",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVError
                        });

                        respt.sRespuesta.CodigoError = "1";
                        respt.sRespuesta.DescripcionError = "sPVError: Ha ocurrido un error al consultar los valores a pagar. Intente nuevamente.";
                        respt.sRespuesta.TipoError = "ERROR BD CONSULTA";
                        return respt;
                    }
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = "ERROR BD: OBTENER DATOS RECAUDACION VARIOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respt.sRespuesta.CodigoError = "2";
                    respt.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al consultar los valores a pagar. Intente nuevamente.";
                    respt.sRespuesta.TipoError = "ERROR CONSULTA";
                    return respt;
                }
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: OBTENER DATOS RECAUDACION VARIOS",
                Mensaje = "OCURRIO UN ERROR AL MOMENTO DE OBTENER DATOS RECAUDACION VARIOS",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar los valores a pagar. Intente nuevamente.";
            respt.sRespuesta.TipoError = "EXCEPTION : OBTENER DATOS RECAUDACION CONVENIO";
            return respt;
        }
    }

    public clsRespuestaGrabaTransInt GrabarPagoVarios(string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes, string sValTrans,
                                                        string sTranPlataforma, string sTranFecha, string sTranDispositivo, string sTranObservaciones,
                                                        string sTranSubtipo, string sSerId, string sSerNombre, string sEstadoTransaccion,
                                                        string sTranMensaje, string sErrorCodigo, string sErrorTipo, string sErrorDescripcion,
                                                        string sCliIdentificacionDestino, string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                        string sCliCodigoCore, string sInOut, string sTipoTransferencia, string sRubros, string sInstitucion,
                                                        string sEmailOpcional, string sCodigoCanal, string sCuentaTarjetaPago, string sFormaPago, string sDatosTC)
    {
        clsRespuestaGrabaTransInt RespuestaGrabaTrans = new clsRespuestaGrabaTransInt();

        string sPVerror, sNumTran, sError, mensajeError;

        //Variables para transaccion
        string CodProductoOri;
        string NumCuentaOri;
        string CodProDes;
        string CodNumCuenDes;
        string ValTrans;
        string TranPlataforma;
        string TranFecha;
        string TranDispositivo;
        string TranObservaciones;
        string TranSubtipo;
        string SerId;
        string SerNombre;
        string EstadoTransaccion;
        string TranMensaje;
        string ErrorCodigo;
        string ErrorTipo;
        string ErrorDescripcion;
        string CliIdentificacionOrigen;
        string CliIdentificacionDestino;
        string CliNombresCompletoDestino;
        string CodigoIndFinanciera;
        string CodigoTipoCuenta;
        string CliCodigoCore;
        string InOut;
        string TipoTransferencia;
        string RubrosJSON;
        string InstitucionJSON;
        string EmailOpcional;
        string CodigoCanal;
        List<DatosDeudor> listRubros;
        Instituciones institucion;
        clsTarjetasActivasPagos dataTCActiva;
        string CuentaTarjetaPago;
        string FormaPago;
        string DatosTCJSON;

        //Desencripta variables
        try
        {
            CodProductoOri = "1";
            NumCuentaOri = clsEncriptacion.DecryptStringAES(sNumCuentaOri);
            CodProDes = clsEncriptacion.DecryptStringAES(sCodProDes);
            CodNumCuenDes = clsEncriptacion.DecryptStringAES(sCodNumCuenDes);
            ValTrans = clsEncriptacion.DecryptStringAES(sValTrans);
            TranPlataforma = clsEncriptacion.DecryptStringAES(sTranPlataforma);
            TranFecha = clsEncriptacion.DecryptStringAES(sTranFecha);
            TranDispositivo = clsEncriptacion.DecryptStringAES(sTranDispositivo);
            TranObservaciones = clsEncriptacion.DecryptStringAES(sTranObservaciones);
            TranSubtipo = clsEncriptacion.DecryptStringAES(sTranSubtipo);
            SerId = clsEncriptacion.DecryptStringAES(sSerId);
            SerNombre = clsEncriptacion.DecryptStringAES(sSerNombre);
            EstadoTransaccion = clsEncriptacion.DecryptStringAES(sEstadoTransaccion);
            TranMensaje = clsEncriptacion.DecryptStringAES(sTranMensaje);
            ErrorCodigo = clsEncriptacion.DecryptStringAES(sErrorCodigo);
            ErrorTipo = clsEncriptacion.DecryptStringAES(sErrorTipo);
            ErrorDescripcion = clsEncriptacion.DecryptStringAES(sErrorDescripcion);
            CliIdentificacionOrigen = recursosJWT.ObtenerDatosJWT().Id;
            CliIdentificacionDestino = clsEncriptacion.DecryptStringAES(sCliIdentificacionDestino);
            CliNombresCompletoDestino = clsEncriptacion.DecryptStringAES(sCliNombresCompletoDestino);
            CodigoIndFinanciera = clsEncriptacion.DecryptStringAES(sCodigoIndFinanciera);
            CodigoTipoCuenta = clsEncriptacion.DecryptStringAES(sCodigoTipoCuenta);
            CliCodigoCore = clsEncriptacion.DecryptStringAES(sCliCodigoCore);
            InOut = clsEncriptacion.DecryptStringAES(sInOut);
            TipoTransferencia = clsEncriptacion.DecryptStringAES(sTipoTransferencia);
            RubrosJSON = clsEncriptacion.DecryptStringJsonAES(sRubros);
            InstitucionJSON = clsEncriptacion.DecryptStringJsonAES(sInstitucion);
            EmailOpcional = clsEncriptacion.DecryptStringAES(sEmailOpcional);
            CodigoCanal = clsEncriptacion.DecryptStringAES(sCodigoCanal);

            log.Info("JSON_RUBROS...:" + RubrosJSON + "\n\n");
            log.Info("JSON_INSTITUCION...:" + InstitucionJSON + "\n\n");
            listRubros = new JavaScriptSerializer().Deserialize<List<DatosDeudor>>(RubrosJSON);
            institucion = new JavaScriptSerializer().Deserialize<Instituciones>(InstitucionJSON);

            CuentaTarjetaPago = clsEncriptacion.DecryptStringAES(sCuentaTarjetaPago);
            FormaPago = clsEncriptacion.DecryptStringAES(sFormaPago);
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar el pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio,
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            RespuestaGrabaTrans.estadoTransaccion = false;
            RespuestaGrabaTrans.tranNumeroMovimiento = "0";
            RespuestaGrabaTrans.tranMensaje = "";
            RespuestaGrabaTrans.CodigoError = "3";
            RespuestaGrabaTrans.TipoError = "ERROR WEB SERVICE";
            RespuestaGrabaTrans.DescripcionError = mensajeError;

            return RespuestaGrabaTrans;
        }

        //---Pago con Debito a la cuenta
        if (FormaPago.Equals("1"))
        {
            // Validacion cuenta socio
            var recursosSocios = new RecursosSocios();
            var ctaValida = recursosSocios.ValidarCuentaSocio(NumCuentaOri, CodProductoOri, recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVerror);
            if (!ctaValida)
            {
                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                RespuestaGrabaTrans.DescripcionError = sPVerror;

                return RespuestaGrabaTrans;
            }

            if (!string.IsNullOrEmpty(ValTrans) && decimal.Parse(ValTrans) < 0)
            {
                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "1";
                RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                RespuestaGrabaTrans.DescripcionError = "El valor a pagar es invalido.";

                return RespuestaGrabaTrans;
            }

            //Proceso de transaccion
            try
            {
                clsProcedimientosRecauAfiliados recuadaciones; ;
                string secuenciaPago = "";

                Conexion();
                recuadaciones = new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsSeq = recuadaciones.CargarDatosSql("select SEC_RECAUDA_INS.NEXTVAL SECUENCIA FROM DUAL", out sError);
                string sFechaRecaudacion = DateTime.Now.ToString("dd/MM/yyyy");
                if (sError.Length == 0)
                {
                    secuenciaPago = dsSeq.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    mensajeError = "Ha ocurrido un error al obtener la secuencia de pago.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    RespuestaGrabaTrans.estadoTransaccion = false;
                    RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                    RespuestaGrabaTrans.tranMensaje = "";
                    RespuestaGrabaTrans.CodigoError = "1";
                    RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                    RespuestaGrabaTrans.DescripcionError = mensajeError;

                    return RespuestaGrabaTrans;
                }

                Socio socio = new RecursosSocios().ObtenerDatosSocio(recursosJWT.ObtenerDatosJWT().CodigoSocio);
                string NombresSocio = socio.Nombres + " " + socio.Apellidos;
                Conexion();
                recuadaciones = new clsProcedimientosRecauAfiliados(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                Boolean grabarTransa = recuadaciones.GuardarTransInternas(CodProductoOri, NumCuentaOri, CodProDes, CodNumCuenDes, ValTrans, TranPlataforma,
                                                                           TranFecha, TranDispositivo, TranObservaciones, TranSubtipo,
                                                                           SerId, SerNombre, EstadoTransaccion, TranMensaje, ErrorCodigo, ErrorTipo,
                                                                           ErrorDescripcion, CliIdentificacionOrigen, CliIdentificacionDestino, CliNombresCompletoDestino, CodigoIndFinanciera,
                                                                           CodigoTipoCuenta, CliCodigoCore, InOut, TipoTransferencia, listRubros, institucion, NombresSocio,
                                                                           socio.CodigoSucursal.ToString(), secuenciaPago, int.Parse(CodigoCanal),
                                                                           out sPVerror, out sNumTran, out sError);

                if (sError.Length == 0 && grabarTransa)
                {
                    if (sPVerror.Length == 0)
                    {
                        RespuestaGrabaTrans.estadoTransaccion = true;
                        RespuestaGrabaTrans.tranNumeroMovimiento = sNumTran;
                        RespuestaGrabaTrans.tranMensaje = "El pago se realizó exitosamente.";
                        RespuestaGrabaTrans.CodigoError = "0";
                        RespuestaGrabaTrans.TipoError = "Sin errores";
                        RespuestaGrabaTrans.DescripcionError = "";

                        RespuestaGrabaTrans.NumTransa = sNumTran;

                        #region Envio de Notificaciones
                        string emailsNotificaciones = socio.Email;

                        if (EmailOpcional != "")
                            emailsNotificaciones = emailsNotificaciones + ";" + EmailOpcional;

                        if (emailsNotificaciones.Length > 0)
                        {
                            string[] emailsArray = emailsNotificaciones.Split(new char[] { ';' });

                            string templateMail = CapaCorreos.Correos.getTemplateGenericoMailCrea();
                            CultureInfo cultures = new CultureInfo("en-US");

                            if (templateMail != null)
                            {
                                string htmlBodyPV = @"<div style='overflow-x: auto;'>
                                                <div
                                                    style='margin-top: 0; padding-bottom: 2%; background: #f8f9f9; border-radius: 8px;'>
                                                    <div style='font-weight: 800; height: 40px; background: #1277bd; color: white; width: 100%;  display: flex; align-items: center; justify-content: center; border-bottom: 3px solid #f7c60a;'
                                                        class='center'>
                                                        ORDENANTE
                                                    </div>
                                                    <div
                                                        style='padding-top: 10px; padding-bottom: 10px; padding-left: 10%; padding-right: 10%; width: 100%; display: flex;'>
                                                        <div style='width: 25%;' class='left'>
                                                            <p style='font-weight: bold;'>Nombres:</p>
                                                        </div>
                                                        <div style='width: 75%;' class='right'>
                                                            <p>[nombreOrdenante]</p>
                                                        </div>
                                                    </div>
                                                    <div
                                                        style='padding-top: 10px; padding-bottom: 10px; padding-left: 10%; padding-right: 10%; width: 100%; display: flex;'>
                                                        <div style='width: 25%;' class='left'>
                                                            <p style='font-weight: bold;'>Referencia:</p>
                                                        </div>
                                                        <div style='width: 75%;' class='right'>
                                                            <p>[refOrdenante]</p>
                                                        </div>
                                                    </div>
                                                    <div
                                                        style='padding-top: 10px; padding-bottom: 0; padding-left: 10%; padding-right: 10%; width: 100%; display: flex;'>
                                                        <div style='width: 25%;' class='left'>
                                                            <p style='font-weight: bold;'>Fecha:</p>
                                                        </div>
                                                        <div style='width: 75%;' class='right'>
                                                            <p>[fechaOrdenante]</p>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div style='margin-top: 5%; padding-bottom: 2%; background:  #f8f9f9; border-radius: 8px;'>
                                                    <div style='font-weight: 800; height: 40px; background:  #1277bd; color: white; width: 100%; display: flex; align-items: center; justify-content: center; border-bottom: 3px solid #f7c60a;'
                                                        class='center'>
                                                        BENEFICIARIO
                                                    </div>
                                                    <div
                                                        style='padding-top: 10px; padding-bottom: 10px; padding-left: 10%; padding-right: 10%; width: 100%; display: flex;'>
                                                        <div style='width: 25%;' class='left'>
                                                            <p style='font-weight: bold;'>Socio:</p>
                                                        </div>
                                                        <div style='width: 75%;' class='right'>
                                                            <p>[nombreBene]</p>
                                                        </div>
                                                    </div>
                                                    <div
                                                        style='padding-top: 10px; padding-bottom: 10px; padding-left: 10%; padding-right: 10%; width: 100%; display: flex;'>
                                                        <div style='width: 25%;' class='left'>
                                                            <p style='font-weight: bold;'>Cuenta:</p>
                                                        </div>
                                                        <div style='width: 75%;' class='right'>
                                                            <p>[ctaBene]</p>
                                                        </div>
                                                    </div>
                                                    <div
                                                        style='padding-top: 10px; padding-bottom: 0; padding-left: 10%; padding-right: 10%; width: 100%; display: flex;'>
                                                        <div style='width: 25%;' class='left'>
                                                            <p style='font-weight: bold;'>Valor:</p>
                                                        </div>
                                                        <div style='width: 75%;' class='right'>
                                                            <p>[valorBene]</p>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>";

                                //---Reemplazo los datos en el diseño de Pagos Varios (Ordenante y Beneficiario) 
                                //***Datos Ordenante
                                htmlBodyPV = htmlBodyPV.Replace("[nombreOrdenante]", NombresSocio);
                                htmlBodyPV = htmlBodyPV.Replace("[refOrdenante]", listRubros[0].concepto.ToUpper());
                                htmlBodyPV = htmlBodyPV.Replace("[fechaOrdenante]", DateTime.Now.ToString("dd-MM-yyyy"));

                                //***Datos Beneficiario
                                htmlBodyPV = htmlBodyPV.Replace("[nombreBene]", institucion.nombre);
                                htmlBodyPV = htmlBodyPV.Replace("[ctaBene]", CodNumCuenDes);
                                htmlBodyPV = htmlBodyPV.Replace("[valorBene]", Convert.ToDouble(ValTrans, cultures).ToString("###,##0.00"));

                                //---Remplazo [title] y [body] de la plantilla generica
                                templateMail = templateMail.Replace("[title]", "<b style='font-size: 16px'>PAGO RECAUDACIONES VARIAS</b>");
                                templateMail = templateMail.Replace("[body]", htmlBodyPV);

                                foreach (string email in emailsArray)
                                {
                                    string toEmail = email;
                                    string Subject = "PAGOS VARIOS";
                                    string Title = "PAGOS VARIOS";
                                    string Body = templateMail;
                                    string nombre = institucion.nombre;
                                    CapaCorreos.Correos.sendBackgroundMailUniversal(toEmail, Subject, Title, Body, nombre);
                                }
                            }
                            else
                            {
                                log.Error("|CODIGO_SOCIO: " + recursosJWT.ObtenerDatosJWT().CodigoSocio + " |FORMA: NOTIFICACIONES PAGOS VARIOS |ERROR: Ocurrio un error al obtener la Plantilla Generica (CreaGenericoTemplateMail.html) \n\n");
                            }
                        }
                        #endregion

                        return RespuestaGrabaTrans;
                    }
                    else
                    {
                        mensajeError = "sPVError : Ha ocurrido un problema al realizar el pago.";
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio,
                            Forma = "WS_GENERAL",
                            Mensaje = mensajeError,
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sPVerror
                        });

                        RespuestaGrabaTrans.estadoTransaccion = false;
                        RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                        RespuestaGrabaTrans.tranMensaje = "";
                        RespuestaGrabaTrans.CodigoError = "2";
                        RespuestaGrabaTrans.TipoError = "ERROR DE INFORMACION";
                        RespuestaGrabaTrans.DescripcionError = sPVerror;

                        return RespuestaGrabaTrans;
                    }
                }
                else
                {
                    mensajeError = "sError : Ha ocurrido un problema al realizar el pago.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio,
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    RespuestaGrabaTrans.estadoTransaccion = false;
                    RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                    RespuestaGrabaTrans.tranMensaje = "";
                    RespuestaGrabaTrans.CodigoError = "1";
                    RespuestaGrabaTrans.TipoError = "ERROR DE BASE DE DATOS";
                    RespuestaGrabaTrans.DescripcionError = mensajeError;

                    return RespuestaGrabaTrans;
                }
            }
            catch (Exception ex)
            {
                mensajeError = "Exception : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = recursosJWT.ObtenerDatosJWT().CodigoSocio,
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex
                });

                RespuestaGrabaTrans.estadoTransaccion = false;
                RespuestaGrabaTrans.tranNumeroMovimiento = "0";
                RespuestaGrabaTrans.tranMensaje = "";
                RespuestaGrabaTrans.CodigoError = "3";
                RespuestaGrabaTrans.TipoError = "ERROR WEB SERVICE";
                RespuestaGrabaTrans.DescripcionError = mensajeError;

                return RespuestaGrabaTrans;
            }
        }

        //Pago con Tarjeta de Crédito
        if (FormaPago.Equals("2"))
        {
            DatosTCJSON = clsEncriptacion.DecryptStringJsonAES(sDatosTC);
            dataTCActiva = new JavaScriptSerializer().Deserialize<clsTarjetasActivasPagos>(DatosTCJSON);
            log.Info("JSON_DATATC...:" + DatosTCJSON + "\n\n");

            RespuestaGrabaTrans.estadoTransaccion = true;
            RespuestaGrabaTrans.tranNumeroMovimiento = "TC";
            RespuestaGrabaTrans.tranMensaje = "El pago se realizó exitosamente.";
            RespuestaGrabaTrans.CodigoError = "0";
            RespuestaGrabaTrans.TipoError = "Sin errores";
            RespuestaGrabaTrans.DescripcionError = "";

            RespuestaGrabaTrans.NumTransa = "TC";

            return RespuestaGrabaTrans;
        }

        return RespuestaGrabaTrans;
    }
}
