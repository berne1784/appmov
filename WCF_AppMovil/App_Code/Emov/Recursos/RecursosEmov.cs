using CapaDatos;
using CapaDeDatosEMOV;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

public static class RecursosEmov
{
    // Agencia 1, Usuario 3
    const string FORMA_OPCION_LOG = "EMOV_WEB";
    const string CODIGO_IP = "5";
    const string AMBIENTE = "2"; //Prod 2 Test 1
    public const string EMOV_OK = "E000";
    static readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

    //***************************Conexion************************************    
    static string[] datosConexionBD = new string[3];
    public static void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }
    public static string GenerarSecuencia()
    {
        string sPVError, sError, sec = "";
        string mensajeError = "";

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.SecuenciaConsulta(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sec = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                    return sec;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un problema al generar la secuencia de consulta.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un problema al generar la secuencia de consulta.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }

        }
        catch (Exception ex)
        {
            if(ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al generar la secuencia de consulta.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);

        }
    }
    public static string GenerarSecuenciaPago()
    {
        string sPVError, sError, sec = "";
        string mensajeError = "";

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.SecuenciaPago(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sec = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                    return sec;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al generar la secuencia de pago.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al generar la secuencia de pago.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                
                throw new FriendlyException(mensajeError);
            }

        }
        catch (Exception ex)
        {
            if(ex is FriendlyException)
            {
                throw;
            }
            
            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al generar la secuencia de pago.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }    
    public static void ObtenerCredenciales(string sucursalSocio, string plataforma, out CredencialesEmov credenciales, out ParametrosEmov paramsEmov, out List<ErrorEmov> listaErrores)
    {        
        // plataforma web o app
        string sPVError, sError;
        string mensajeError = "";
        credenciales = new CredencialesEmov();
        paramsEmov = new ParametrosEmov();
        listaErrores = new List<ErrorEmov>();

        plataforma = plataforma.ToUpper();

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.CargarCredenciales(CODIGO_IP, AMBIENTE, "V", sucursalSocio, out sPVError, out sError);

            if(sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count <= 0)
                        throw new FriendlyException("No se ha podido obtener la informacion de empresa.");
                    if (ds.Tables[0].Rows[0]["sucursal"].ToString() != "S")
                        throw new FriendlyException("Sucursal no autorizada.");

                    credenciales.Url = ds.Tables[0].Rows[0]["URL"].ToString();
                    credenciales.Xkey = ds.Tables[0].Rows[0]["XKEY"].ToString();
                    credenciales.Usuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    
                    paramsEmov.CodigoProductoTN = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                    paramsEmov.CodigoTransaccionTN = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                    paramsEmov.CodigoConceptoTN = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();
                    paramsEmov.CuentaDeposito = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    paramsEmov.Ruc = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                    paramsEmov.CodigoTransaccionOT = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    paramsEmov.CodigoConceptoOT = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();

                    paramsEmov.CodigoProdReverso = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                    paramsEmov.CodigoTransaReverso = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                    paramsEmov.CodigoConceptoReverso = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();

                    paramsEmov.ValorComision = decimal.Parse(ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString());

                    for(int i=0; i<ds.Tables[1].Rows.Count; i++)
                    {
                        listaErrores.Add(new ErrorEmov
                        {
                            Codigo = ds.Tables[1].Rows[i]["CODIGO"].ToString(),
                            Descripcion = ds.Tables[1].Rows[i]["DESCRIPCION"].ToString(),
                            Sugerencia = ds.Tables[1].Rows[i]["SUGERENCIA"].ToString()
                        });
                    }

                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = plataforma,
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un problema al obtener credenciales de transaccion.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;
                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = plataforma,
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un problema al obtener credenciales de transaccion.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }
        }
        catch(Exception ex)
        {
            if(ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un problema al obtener credenciales de transaccion.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static List<TipoBusquedaEmov> ObtenerTiposBusqueda()
    {
        string sPVError, sError;
        string mensajeError = "";
        var tiposBusqueda = new List<TipoBusquedaEmov>();

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.CargarTipoBusqueda(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    for(int i=0; i<ds.Tables[0].Rows.Count; i++)
                    {
                        tiposBusqueda.Add(new TipoBusquedaEmov
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                        });
                    }

                    return tiposBusqueda;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al obtener los tipos de busqueda.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al obtener los tipos de busqueda.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }

        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al obtener los tipos de busqueda.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static List<IVA> ObtenerDatosIVA()
    {
        string sPVError, sError;
        string mensajeError = "";
        var datosIva = new List<IVA>();

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.DatosIVA(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        datosIva.Add(new IVA
                        {
                            Valor = decimal.Parse(ds.Tables[0].Rows[0]["valor"].ToString()),
                            Descripcion = ds.Tables[0].Rows[0]["descrip_cod_secun"].ToString()
                        });
                    }

                    return datosIva;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al obtener los datos del IVA.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al obtener los datos del IVA.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }

        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al obtener los datos del IVA.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static void GrabarTramas(int codigoSocio, string plataforma, TramaEmov trama, string codigoEmpresa, string codigoSucursalSocio, string codigoAgencia, 
        string codigoUsuario, string idDispositivo)
    {
        string sPVError, sError;
        string mensajeError = "";

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var grabar = proc.GuardarTramasPagos(codigoSocio, plataforma, trama.SecuenciaConsulta, trama.SecuenciaPago, trama.Json, codigoEmpresa,
                codigoSucursalSocio, "1", codigoUsuario, idDispositivo, trama.TipoTrama, trama.Codigo, trama.Mensaje,
                trama.DescripcionError, out sPVError, out sError);

            if (sError.Length == 0 && grabar)
            {
                if (sPVError.Length != 0)
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        IdDispositivo = idDispositivo,
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al momento de guardar las tramas.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    IdDispositivo = idDispositivo,
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al momento de guardar las tramas.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }

        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = idDispositivo,
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al momento de guardar las tramas.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static void GuardarInfoConsulta(string secuenciaConsulta, string codigoUsuario, DataTable sdtDatos, DataTable sdtCabServ, DataTable sdtDetServ)
    {
        string sPVError, sError;
        string mensajeError = "";

        try
        {            
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool guardarConsulta = proc.GuardarConsultaRecaudacion(secuenciaConsulta, codigoUsuario, sdtDatos, sdtCabServ, sdtDetServ, out sPVError, out sError);

            if(!guardarConsulta)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al momento de guardar informacion de consulta.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }

            if(sPVError.Length != 0)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sPVError] Ha ocurrido un error al momento de guardar informacion de consulta.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }
        }
        catch(Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al momento de guardar informacion de consulta.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }

    public static List<RubroManual> ObtenerRubrosManuales()
    {
        string sPVError, sError;
        string mensajeError = "";
        var rubrosManuales = new List<RubroManual>();

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.ListaRubrosManuales(out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        rubrosManuales.Add(new RubroManual
                        {
                            Codigo = int.Parse(ds.Tables[0].Rows[i]["codigo"].ToString()),
                            Descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString(),
                            Valor = decimal.Parse(ds.Tables[0].Rows[i]["valor"].ToString()),
                            Cantidad = int.Parse(ds.Tables[0].Rows[i]["cantidad"].ToString()),
                            Total = decimal.Parse(ds.Tables[0].Rows[i]["total"].ToString()),
                            Placa = ds.Tables[0].Rows[i]["placa"].ToString()
                        });
                    }

                    return rubrosManuales;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al obtener los rubros manuales.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;

                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al obtener los rubros manuales.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;

                throw new FriendlyException(mensajeError);
            }

        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al obtener los rubros manuales.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static DatosTransaccionApp ObtenerDatosTransaApp()
    {
        string sPVError, sError;
        string mensajeError = "";

        try
        {
            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = proc.DatosTransaccionesAPP("1", CODIGO_IP, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = sError,
                        Mensaje = "[sPVError] Ha ocurrido un error al momento de obtener los datos para la transaccion.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;
                    throw new FriendlyException(mensajeError);
                }

                if (ds.Tables[0].Rows.Count <= 0)
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = "web-app",
                        Plataforma = "web-app",
                        Error = "No Existe Configurado la Información de la Institucion Publica.",
                        Mensaje = "No Existe Configurado la Información de la Institucion Publica.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;
                    throw new FriendlyException(mensajeError);
                }

                var datosTransaApp = new DatosTransaccionApp
                {
                    CodigoProductoTRXServicio = ds.Tables[0].Rows[0]["codigo_producto_serv"].ToString(),
                    CodigoTransaTRXServcio = ds.Tables[0].Rows[0]["codigo_transaccion_serv"].ToString(),
                    CodigoConceptoTRXServicio = ds.Tables[0].Rows[0]["codigo_concepto_serv"].ToString(),
                    CodigoProductoTRXComision = ds.Tables[0].Rows[0]["codigo_producto_comi"].ToString(),
                    CodigoTransaTRXComision = ds.Tables[0].Rows[0]["codigo_transaccion_comi"].ToString(),
                    CodigoConceptoTRXComision = ds.Tables[0].Rows[0]["codigo_concepto_comi"].ToString(),
                    CodigoProductoTRXEmpresa = ds.Tables[0].Rows[0]["codigo_producto_nc_ee"].ToString(),
                    CodigoTransaTRXEmpresa = ds.Tables[0].Rows[0]["codigo_transaccion_nc_ee"].ToString(),
                    CodigoConceptoTRXEmpresa = ds.Tables[0].Rows[0]["codigo_concepto_nc_ee"].ToString(),
                    IdentificacionEmpresa = ds.Tables[0].Rows[0]["identificacion"].ToString(),
                    ValorComision = decimal.Parse(ds.Tables[0].Rows[0]["valor_comision"].ToString()),
                    ValorPorcentaje = ds.Tables[0].Rows[0]["valor_porcentaje"].ToString(),
                    CuenNumeroCuenta = int.Parse(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString()),
                    CodigoConceptoIngreso = ds.Tables[0].Rows[0]["codigo_concepto_ingreso"].ToString(),
                    HoraRecaudacion = ds.Tables[0].Rows[0]["hora_recaudacion"].ToString()
                };

                return datosTransaApp;
            } 
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sError,
                    Mensaje = "[sError] Ha ocurrido un error al momento de obtener los datos para la transaccion.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }            
        }
        catch (Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "Ha ocurrido un error al momento de obtener los datos para la transaccion.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
    public static clsRootConsulta ConsultarEmov(clsJsonDatosRequest datosConsulta, string url, List<ErrorEmov> listaErrores)
    {
        string sException, sEtiqueta, sResponse;
        string mensajeError = "";
        try
        {
            datosConsulta.xTipoTran = "REC";
            datosConsulta.xReferencia = "";

            string sDatosConsulta = serializer.Serialize(datosConsulta);

            var wsEmov = new clsWSEMOV();
            wsEmov.WSConsulta(url, sDatosConsulta, out sResponse, out sException, out sEtiqueta);
            if(sException.Length != 0)
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = sException,
                    Mensaje = "[WS] Ha ocurrido un error al momento de consultar la informacion.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }

            var response = serializer.Deserialize<clsRootConsulta>(sResponse);
            if(response.xError != EMOV_OK && response.xError != "E005")
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = "web-app",
                    Plataforma = "web-app",
                    Error = response.xError,
                    Mensaje = ErrorMapperEmov.ObtenerSugerencia(response.xError, listaErrores),
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }

            return response;
        }
        catch(Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "[WS] Ha ocurrido un error al momento de consultar la informacion.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }        
    }
    
    public static string ParametrosPagoSerializado(string secuenciaPago, string codigoSucursal, CredencialesEmov creds, Socio socio, List<RequestPagoEmovEmail.RubroEmov> rubros, decimal totalRubrosManuales)
    {
        // La lista de rubros viene tambien con la recaudacion manual
        string mensajeError = "";

        clsParametrosPagoCab paramsPago = new clsParametrosPagoCab
        {
            sdtPersona = null,
            sdtRecServicios = new List<clsSdtRecServicios>(),
            sdtRecManual = new List<clsSdtRecManual>()
        };
        if (rubros.Count <= 0)
            throw new FriendlyException("No ha seleccionado ningun rubro para el pago.");

        try
        {
            paramsPago.xKey = creds.Xkey;
            paramsPago.xNroTransacc = secuenciaPago;
            paramsPago.xUsuario = creds.Usuario;
            paramsPago.xEstablecimiento = int.Parse(codigoSucursal);

            paramsPago.sdtPersona = new clsSdtPersona
            {
                identificacion = socio.Id,
                tipoid = socio.TipoId,
                nombres = socio.Nombres,
                apellidos = socio.Apellidos,
                telefono = socio.Telefono,
                movil = socio.Celular,
                direccion = socio.Direccion,
                mail = socio.Email
            };

            foreach(RequestPagoEmovEmail.RubroEmov rub in rubros)
            {
                // Cuando son rubros manuales
                if(rub.pv_rubro == "RMA")
                {
                    paramsPago.sdtRecManual.Add(new clsSdtRecManual
                    {
                        rubro = "RMA",
                        item = rub.pn_codigo,
                        precio = rub.pn_valor,
                        cantidad = rub.pn_cantidad,
                        total = rub.pn_total,
                        placa = rub.pv_placa
                    });
                } 
                else // Los rubros del servicio
                {
                    paramsPago.sdtRecServicios.Add(new clsSdtRecServicios
                    {
                        lote = rub.pn_codigo,
                        rubro = rub.pv_rubro,
                        total = rub.pn_total_rubros
                    });
                }                               
            }

            if(totalRubrosManuales > 0)
            {
                paramsPago.sdtRecServicios.Add(new clsSdtRecServicios
                {
                    lote = 999,
                    rubro = "RMA",
                    total = totalRubrosManuales
                });
            }

            var sParamsPago = serializer.Serialize(paramsPago);
            return sParamsPago;
        }
        catch(Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "web-app",
                Plataforma = "web-app",
                Ex = ex,
                Mensaje = "[WS] Ha ocurrido un error al momento de obtener los parametros de pago.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }

    public static string PagarEmov(string secuenciaPago,  decimal totalRubros, decimal totalPagar, 
            string idDispositivo, string plataforma, string codigoUsuario, string codigoSocio, string numeroCuentaSocio,
            CredencialesEmov credsEmov, string sParamsPago, string referencia,
            string secuenciaConsulta, List<RequestPagoEmovEmail.RubroEmov> rubros, RequestPagoEmovEmail objRequestPagar)
    {
        string codigoError;
        string sError, sPVError;
        string mensajeError;
        plataforma = plataforma.ToUpper();
        Socio socio = new Socio();
        DatosTransaccionApp datosTransaApp = new DatosTransaccionApp();

        try
        {
            socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);
            datosTransaApp = ObtenerDatosTransaApp();

            string numeroComprobante = "EMOV" + secuenciaPago;
            string observaciones = "Contribuyente: " + socio.Apellidos + " " + socio.Nombres + " ID: " + socio.Id + " Secuencia Pago: " + secuenciaPago;
            string sDevFecha, sDevConcep, sDevNumeTransaccion;
            string sDevFechaSERV, sDevConcepSERV, sDevNumeTransaccionSERV;
            string sDevFechaComi, sDevConcepComi, sDevNumeTransaccionComi;
            string numComprobanteTransaccionOT = "EMOV" + secuenciaPago;
            string observacionesOT = observaciones;

            Conexion();
            var proc = new clsProcedimientosEMOV(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            bool guardarPago = proc.GuardarRecaudacion("1", "1", "1", socio.CodigoSucursal.ToString(), "1", datosTransaApp.CodigoProductoTRXServicio,
                datosTransaApp.CodigoTransaTRXServcio, datosTransaApp.CodigoConceptoTRXServicio, "", numeroCuentaSocio, socio.Id,
                "EMOV-W-" + secuenciaPago, totalRubros, "0", "PAGO EMOV-" + "Nom:" + socio.Apellidos + " " + socio.Nombres + "-Referencia:" + referencia + "-Secuencia:" + secuenciaPago + "-Plataforma:" + "APP",
                idDispositivo, codigoUsuario, socio.Id, socio.Apellidos + " " + socio.Nombres, out sDevFecha, out sDevConcep, out sDevNumeTransaccion,

                /********PARAMETROS PARA EL INGRESO DE LA COMISION******************/
                datosTransaApp.CodigoProductoTRXComision, datosTransaApp.CodigoTransaTRXComision, datosTransaApp.CodigoConceptoTRXComision,
                "COMISION EMOV-" + "Nom:" + socio.Apellidos + " " + socio.Nombres + "-Referencia:" + referencia + "-Secuencia:" + secuenciaPago + "-Plataforma:" + "APP",
                datosTransaApp.ValorComision.ToString(), out sDevFechaComi, out sDevConcepComi, out sDevNumeTransaccionComi,

                //******************************************************************************************
                //********PARAMETROS PARA LA NOTA DE CREDITO SERVICIO*********************
                datosTransaApp.CodigoProductoTRXEmpresa, datosTransaApp.CodigoTransaTRXEmpresa, datosTransaApp.CodigoConceptoTRXEmpresa,
                datosTransaApp.CuenNumeroCuenta.ToString(), datosTransaApp.IdentificacionEmpresa, "N/C EMOV-" + "Nom:" + socio.Apellidos + " " + socio.Nombres + "-Referencia:" + referencia + "-Secuencia:" + secuenciaPago + "-Plataforma:" + "APP",
                out sDevFechaSERV, out sDevConcepSERV, out sDevNumeTransaccionSERV,

                 //**********************PARAMETROS DATOS TRANSA EMOV*********************
                 "GRABAR", secuenciaPago, referencia, socio.TipoId, socio.Id, "S", codigoSocio, socio.Nombres, socio.Apellidos, socio.Celular,
                 socio.Celular, socio.Email, socio.Direccion, totalRubros.ToString(), datosTransaApp.ValorComision.ToString(), totalPagar.ToString(),
                 "A", secuenciaConsulta, "", CODIGO_IP,

                 //*********PARAMETROS DETALLE******
                 Transform.ToDataTable(rubros),

                 //********PARAMETROS WEB SERVICES*****
                 credsEmov.Url + "wsRecaudaServicios", sParamsPago, out codigoError, out mensajeError, out sPVError, out sError,
                 // Objeto para enviar comprobante al correo
                 objRequestPagar);

            if(guardarPago && sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    if(mensajeError.Length != 0)
                    {
                        mensajeError = LogError.LogMessage(new ErrorParams
                        {
                            CodigoSocio = "0",
                            IdDispositivo = idDispositivo,
                            Plataforma = plataforma,
                            Error = sPVError,
                            Mensaje = "[MSG ERROR] Ha ocurrido un error al momento de realizar el pago.",
                            Forma = FORMA_OPCION_LOG
                        }).DescripcionError;
                        throw new FriendlyException(mensajeError);
                    }

                    return codigoError;
                }
                else
                {
                    mensajeError = LogError.LogMessage(new ErrorParams
                    {
                        CodigoSocio = "0",
                        IdDispositivo = idDispositivo,
                        Plataforma = plataforma,
                        Error = sPVError,
                        Mensaje = "[sPVError] Ha ocurrido un error al momento de realizar el pago.",
                        Forma = FORMA_OPCION_LOG
                    }).DescripcionError;
                    throw new FriendlyException(mensajeError);
                }
            }
            else
            {
                mensajeError = LogError.LogMessage(new ErrorParams
                {
                    CodigoSocio = "0",
                    IdDispositivo = idDispositivo,
                    Plataforma = plataforma,
                    Error = sError + "sNumeroCuenta: " + numeroCuentaSocio + " sCodigoProducto: "
                            + datosTransaApp.CodigoProductoTRXServicio + " sCodigoProductoComision: " + datosTransaApp.CodigoProductoTRXComision
                            + " sNumeroCuentaSERV: " + numeroCuentaSocio + " sCodigoProdNCSERV: " + datosTransaApp.CodigoProductoTRXEmpresa,
                    Mensaje = "[sError] Ha ocurrido un error al momento de realizar el pago.",
                    Forma = FORMA_OPCION_LOG
                }).DescripcionError;
                throw new FriendlyException(mensajeError);
            }

        }
        catch(Exception ex)
        {
            if (ex is FriendlyException)
            {
                throw;
            }

            mensajeError = LogError.LogException(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = idDispositivo,
                Plataforma = plataforma,
                Ex = ex,
                Mensaje = "[WS] Ha ocurrido un error al momento de realizar el pago.",
                Forma = FORMA_OPCION_LOG
            }).DescripcionError;
            throw new FriendlyException(mensajeError);
        }
    }
}
