using CapaDatos;
using CapaDeDatosBilletera;
using CapaDeDatosWSMunicipioCuenca;
using CapaModelo;
using CapaSeguridades;
using CapaTransferencias;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Web.Script.Serialization;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "EncuestasService" en el código, en svc y en el archivo de configuración a la vez.
public class BilleteraMovilService : IBilleteraMovilService
{
    private string sError, sPVError, mensajeError;
    CultureInfo culture = new CultureInfo("es-MX");
    //***************************Conexion************************************    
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

    public clsRespuestasJSON<List<MovimientosBilleteraMovil>> ConsultaMovimientos(string codigoProducto, string numeroCuenta, string fechaInicio, string fechaFin)
    {
        var recursos = new RecursosBilletera();
        return recursos.consultaMovimientosBIlletera("1", "1", "1", codigoProducto, numeroCuenta, fechaInicio, fechaFin);
    }

    //*************************COMERCIOS TRANSFERENCIAS INTERNAS
    public clsComerciosJSON ListaComercios(string sCodigoInstitucion)
    {
        clsComerciosJSON result = new clsComerciosJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<Comercio> comercios = new List<Comercio>();
        string sPVError = "", sError = "", mensajeError = "";
        Byte[] bytes1;
        int lengthPhoto = 0;

        try
        {
            Conexion();
            clsBilleteraMovil _trans = new clsBilleteraMovil(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _trans.CargarComercios(sCodigoInstitucion, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        lengthPhoto = ds.Tables[0].Rows[i]["IMAGEN_LOGO"].ToString().Length;
                        bytes1 = lengthPhoto > 0 ? (byte[])(ds.Tables[0].Rows[i]["IMAGEN_LOGO"]) : null;

                        comercios.Add(new Comercio()
                        {
                            CodigoInstitucion = ds.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString(),
                            NombreInstitucion = ds.Tables[0].Rows[i]["NOMBRE_INSTITUCION"].ToString(),
                            ClaveInstitucion = "",//ds.Tables[0].Rows[i]["CLAVE_INSTITUCION"].ToString(),
                            Estado = "",// ds.Tables[0].Rows[i]["ESTADO"].ToString(),
                            FechaVigenciaInicial = "",//Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_VIGINCIA_INCIAL"].ToString()).ToString("dd/MM/yyyy"),
                            FechaVigenciaFinal = "",//Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_VIGENCIA_FINAL"].ToString()).ToString("dd/MM/yyyy"),
                            ResonsableInstitucion = "",//ds.Tables[0].Rows[i]["RESONSABLE_INSITUTICION"].ToString(),
                            CedulaResponsable = ds.Tables[0].Rows[i]["CEDULA_RUC_RESPONSABLE"].ToString(),
                            Observaciones = "",//ds.Tables[0].Rows[i]["OBSERVACIONES"].ToString(),
                            NumeroCuenta = ds.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(),
                            CodigoProducto = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString(),
                            CodigoSocio = "",//ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString()
                            Email = ds.Tables[0].Rows[i]["EMAIL"].ToString(),
                            Imagen = bytes1 != null ? Convert.ToBase64String(bytes1, 0, bytes1.Length) : ""
                        });
                    }

                    sRespuesta.CodigoError = "0";
                    sRespuesta.TipoError = "";
                    sRespuesta.DescripcionError = "";
                    result.comercios = comercios;
                    result.sRespuesta = sRespuesta;

                    return result;
                }

                mensajeError = "sPVError : Ha ocurrido un problema al obtener los comercios";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                sRespuesta.CodigoError = "2";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                sRespuesta.DescripcionError = sPVError;

                result.sRespuesta = sRespuesta;

                return result;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener los comercios";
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
                sRespuesta.DescripcionError = "" + mensajeError;

                result.sRespuesta = sRespuesta;

                return result;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener los comercios";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            result.sRespuesta = sRespuesta;

            return result;
        }
    }

    //*************************COMERCIOS - GET SUCURSALES
    public clsComerciosSucJSON ListaSucursales(string sCodSocio, string sCuenta)
    {
        clsComerciosSucJSON result = new clsComerciosSucJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        List<ComercioSuc> comerciosSuc = new List<ComercioSuc>();
        string sPVError = "", sError = "", mensajeError = "";

        try
        {
            string sCodSocioDecrypt = clsEncriptacion.DecryptStringAES(sCodSocio);
            string sCuentaSocioDecrypt = clsEncriptacion.DecryptStringAES(sCuenta);
            Conexion();
            clsBilleteraMovil _trans = new clsBilleteraMovil(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = _trans.PBuscaInst_CE("APP", sCodSocioDecrypt + sCuentaSocioDecrypt, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sRespuesta.CodigoError = "0";
                        sRespuesta.TipoError = "";
                        sRespuesta.DescripcionError = "";
                        result.sRespuesta = sRespuesta;

                        return result;
                    }
                    var sCodigoInstitucion = ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString();
                    DataSet ds2 = (new clsBilleteraMovil(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).
                                  PBuscaInst_CE_SUC(sCodigoInstitucion, out sPVError, out sError);

                    if (string.IsNullOrEmpty(sError) && string.IsNullOrEmpty(sPVError))
                    {
                        for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
                        {
                            comerciosSuc.Add(new ComercioSuc()
                            {
                                CodigoInstitucion = ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                NombreInstitucion = ds2.Tables[0].Rows[i]["CBS_NOMBRE"].ToString(),
                                //Estado =  ds.Tables[0].Rows[i]["ESTADO"].ToString(),
                                FechaVigenciaInicial = Convert.ToDateTime(ds2.Tables[0].Rows[i]["FECHA_VIGINCIA_INCIAL"].ToString()).ToString("dd/MM/yyyy"),
                                FechaVigenciaFinal = Convert.ToDateTime(ds2.Tables[0].Rows[i]["FECHA_VIGENCIA_FINAL"].ToString()).ToString("dd/MM/yyyy"),
                                ResonsableInstitucion = ds.Tables[0].Rows[0]["RESONSABLE_INSITUTICION"].ToString(),
                                CedulaResponsable = ds.Tables[0].Rows[0]["CEDULA_RUC_RESPONSABLE"].ToString(),
                                Observaciones = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString(),
                                CodigoProducto = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString(),
                                Email = (ds2.Tables[0].Rows[i]["CBS_CORREOS"] ?? "").ToString(),
                                QR = (ds2.Tables[0].Rows[i]["CODIGO_QR"] ?? "").ToString(),
                                QRCode = (ds2.Tables[0].Rows[i]["URL_QR"] ?? "").ToString() + (ds2.Tables[0].Rows[i]["CBS_IDENTIFICADOR_QR"] ?? "").ToString(),
                                Direccion = (ds2.Tables[0].Rows[i]["CBS_DIRECCION"] ?? "").ToString(),
                                IdentificadorQr = (ds2.Tables[0].Rows[i]["CBS_IDENTIFICADOR_QR"] ?? "").ToString(),
                                Contacto = (ds2.Tables[0].Rows[i]["CBS_CONTACTO"] ?? "").ToString(),
                                Telefono = (ds2.Tables[0].Rows[i]["CBS_TELEFONO"] ?? "").ToString(),
                                TipoSuc = (ds2.Tables[0].Rows[i]["TIPO_SUC"] ?? "").ToString(),
                                ListaCorreosNot = (ds2.Tables[0].Rows[i]["correos_notificacion"] ?? "").ToString(),
                            });
                        }

                        sRespuesta.CodigoError = "0";
                        sRespuesta.TipoError = "";
                        sRespuesta.DescripcionError = "";
                        result.comerciosSuc = comerciosSuc;
                        result.sRespuesta = sRespuesta;

                        return result;
                    }
                    else
                    {
                        sRespuesta.CodigoError = "0";
                        sRespuesta.TipoError = "";
                        sRespuesta.DescripcionError = "";
                        result.sRespuesta = sRespuesta;

                        return result;
                    }
                }

                mensajeError = "sPVError : Ha ocurrido un problema al obtener datos de la institución";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sPVError
                });
                sRespuesta.CodigoError = "2";
                sRespuesta.TipoError = "ERROR DE INFORMACION";
                sRespuesta.DescripcionError = sPVError;

                result.sRespuesta = sRespuesta;

                return result;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al obtener datos de la institucion";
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
                sRespuesta.DescripcionError = "" + mensajeError;

                result.sRespuesta = sRespuesta;

                return result;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al obtener datos de la institucion";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.DescripcionError = "" + mensajeError;

            result.sRespuesta = sRespuesta;

            return result;
        }
    }

    //************************* AGREGA UN COMERCIO BÁSICO DESDE LA APP
    public clsRespuestasJSON<string> AddComercioApp(string sCodSocio, string sCuenta, string sCedSocio, string sNombreSocio, string sEstEncrypt)
    {
        clsRespuestasJSON<string> sRespuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };
        string sError = "", sMensaje = "", sPV_Error = "", sCodigoInsOUT = "", mensajeError = "";
        try
        {
            string sCodSocioDecrypt = clsEncriptacion.DecryptStringAES(sCodSocio);
            string sCuentaSocioDecrypt = clsEncriptacion.DecryptStringAES(sCuenta);
            string sCedSocioDecrypt = clsEncriptacion.DecryptStringAES(sCedSocio);
            string sNombreSocioDecrypt = clsEncriptacion.DecryptStringAES(sNombreSocio);
            string sEstablecimiento = clsEncriptacion.DecryptStringAES(sEstEncrypt);
            string sCodInstitucion = "-1";

            int anio = Int16.Parse(System.DateTime.Now.ToString("yyyy")) + 1;
            string sFechaVigIni = System.DateTime.Now.ToString("dd/MM/yyyy");
            string sFechaVigFinal = System.DateTime.Now.ToString("dd/MM/") + anio.ToString();

            string sDireccionInst = "";
            string sCorreoInst = "";
            string sTelfInstitucion = "";

            Conexion();
            clsBilleteraMovil _trans = new clsBilleteraMovil(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            if (_trans.GuardarInsBilletera("GRABAR", "3", sCodInstitucion, sNombreSocioDecrypt, "",
                                           "A", sFechaVigIni, sFechaVigFinal, sNombreSocioDecrypt,
                                            sCedSocioDecrypt, "BILLETERA VIRTUAL APP", sCuentaSocioDecrypt, "1",
                                            sCodSocioDecrypt, sEstablecimiento,
                                            sDireccionInst, sCorreoInst,
                                            sTelfInstitucion, "10",
                                            "", "", "",
                                            "", "", "P", "APP",
                                            out sCodigoInsOUT, out sMensaje, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    sRespuesta.sRespuesta.CodigoError = "0";
                    sRespuesta.sRespuesta.TipoError = "";
                    sRespuesta.sRespuesta.DescripcionError = "";
                    sRespuesta.sPayload = sCodigoInsOUT;
                    return sRespuesta;
                }
                sRespuesta.sRespuesta.CodigoError = "2";
                sRespuesta.sRespuesta.TipoError = "ERROR DE DATOS";
                sRespuesta.sRespuesta.DescripcionError = sPV_Error;
                return sRespuesta;
            }
            else
            {
                mensajeError = "sError : Ha ocurrido un problema al GuardarInsBilletera";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                sRespuesta.sRespuesta.CodigoError = "1";
                sRespuesta.sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                sRespuesta.sRespuesta.DescripcionError = mensajeError;
                return sRespuesta;
            }
        }
        catch (Exception e)
        {
            mensajeError = "Exception : Ha ocurrido un problema al ejecutar AddComercioApp";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = e
            });

            sRespuesta.sRespuesta.CodigoError = "3";
            sRespuesta.sRespuesta.TipoError = "ERROR WEB SERVICE";
            sRespuesta.sRespuesta.DescripcionError = "" + mensajeError;
            return sRespuesta;
        }
    }

    /**
     * LISTAR COMERCIOS AFILIADOS, SUS CATEGORIAS Y SUCURSALES
     **/
    public CategoriasConComercios ComerciosAfiliados()
    {
        var recursos = new RecursosComerciosAfiliados();
        return recursos.GetComerciosAfiliados();
    }

    public List<string> ImgComercios(string cbsCodigo)
    {
        var recursos = new RecursosComerciosAfiliados();
        return recursos.GetImagesComercio(cbsCodigo);
    }

    public bool SolicitudAfiliacionComercio(string codeSocio, string store, string nameAffiliated, string cellPhone, string city, string address)
    {
        var recursos = new RecursosComerciosAfiliados();
        return recursos.EnviarSolicitudAfiliacion(codeSocio, store, nameAffiliated, cellPhone, city, address);
    }

    public List<LogosComercios> LogosComercios(string tipo, string codigo)
    {
        var recursos = new RecursosComerciosAfiliados();
        return recursos.GetLogosComercios(tipo, codigo);
    }
    public clsRespuestasJSON PromoBilleteraOnce(string codigoSocio, string numeroCuenta, string infoDispositivo, string valueTrans)
    {
        var recursos = new RecursosPromocionesBilletera();
        return recursos.PromoBilleteraOnce(codigoSocio, numeroCuenta, infoDispositivo, valueTrans);
    }

    public PremiosObtenidos GetPromoBilletera(string codigoSocio)
    {
        var recursos = new RecursosPromocionesBilletera();
        return recursos.PromoBilleteraOnce(codigoSocio);
    }

    public string GetBeneficios(string codigoEntidad, string codigoSucursal)
    {
        var recursos = new RecursosComerciosAfiliados();
        return recursos.GetBeneficios(codigoEntidad, codigoSucursal);
    }

    public string BatchDevolucionPromo()
    {
        var recursos = new RecursosPromocionesBilletera();
        return recursos.BatchDevolucionPromo();
    }
}
