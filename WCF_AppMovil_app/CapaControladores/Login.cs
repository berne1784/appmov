using System;
using CapaModelo;
using CapaDatosRespuestas;
using System.Data;
using CapaSeguridades;
using CapaSeguridadesAPI;
using CapaCorreos;
using CapaDeDatosVimaCoopV4;

namespace CapaControladores
{
    public class Login
    {
        clsRespuestasLogin sRespuestaLogin = new clsRespuestasLogin();
        clsValidacion _valida, _valida1;
        string latitud = "";
        string longitud = "";
        string infoDispositivo = "";

        private string sCedula, sPassword, ip, canal, datosIpString;
        DataIP dataIP = new DataIP();
        public Login(Usuario user, string[] conexionBD)
        {
            this.sCedula = user.SCedulaUsuario;
            this.sPassword = user.SPassword;
            this.infoDispositivo = user.infoDispositivo;
            this.canal = user.canal;
            this.dataIP = user.dataIP;
            this.datosIpString = user.datosIpString;

            _valida = new clsValidacion(conexionBD[0], conexionBD[1], conexionBD[2]);          
            _valida1 = new clsValidacion(conexionBD[0], conexionBD[1], conexionBD[2]);          
            
        }

        public DatosUsuario login()
        {
            DatosUsuario _datosUser = new DatosUsuario();
            Usuario user = new Usuario();         

            string sError = "";
            string sCodSocioEncrypted = "", sCodImagenEncrypted = "", sEncriptaDesencriptaEncrypted = "";
            string sMensaje = "";
            string fotoSocio = "";
            //Byte[] bytes1;

            try
            {
                
                ip = dataIP.ip;
                latitud = dataIP.latitude.ToString();
                longitud = dataIP.longitude.ToString();


                DataSet ds = _valida.LoginUsuPass(sCedula, sPassword, out sError);
                if (sError.Length == 0)
                {

                    sRespuestaLogin.CodigoError = "0";
                    sRespuestaLogin.Descripcion = "OK";

                    sMensaje = ds.Tables[0].Rows[0]["mensaje"].ToString();
                    sMensaje = sMensaje.Replace('?', 'ñ');
                    sMensaje = sMensaje.Replace('¿', 'ñ');

                    sRespuestaLogin.Mensaje = sMensaje;
                    
                    //Si el usuario no existe o tiene contrasena incorrecta
                    if (sMensaje.Length == 0 || ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString() == "0")
                    {
                        if(canal != "WEB") _valida1.RegistroIntentoFallido(sCedula, null, "MOVIL","Ingreso correcto", ip, latitud, longitud, infoDispositivo, datosIpString, out sError);
                        // Si no hay errores o hay advertencia de cambio de contrasena
                        if (ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString() == "0")
                        {
                            sRespuestaLogin.CodigoError = "0";
                            sRespuestaLogin.Descripcion = ds.Tables[0].Rows[0]["mensaje"].ToString();
                            sRespuestaLogin.Mensaje = ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString();
                        }

                        try
                        {
                            var id = ds.Tables[0].Rows[0]["FOTO"].ToString();

                         //  id = "658614748e10cc6a59d4b177";

                            if (id != "") {
                                var rutaimagen = "documentologia/archivos/" + id;

                                string token, cookie;

                                (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
                                if (token != "")
                                {
                                    fotoSocio = (new clsWSVimaCoop()).ObtenerImagenDocumentologia(rutaimagen, token, cookie);
                                }
                            }
                            
                            
                            // Obtener foto desde API
                            
                            //bytes1 = (byte[])(ds.Tables[0].Rows[0]["FOTO"]);
                        }
                        catch
                        {
                            fotoSocio = "";
                           // bytes1 = null;
                        }

                        user.sApellidoNombreSoc = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                        user.sNombreSocio = ds.Tables[0].Rows[0]["Nombres_socio"].ToString();
                        user.SCedulaUsuario = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                        user.PrimeraVez = ds.Tables[0].Rows[0]["primera_vez"].ToString();
                        user.Foto = fotoSocio;
                        //user.Foto = bytes1 != null ? Convert.ToBase64String(bytes1, 0, bytes1.Length) : "";
                        user.CodigoSucursal = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();

                        try
                        {
                            string[] a = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Split(' ');
                            string[] b = ds.Tables[0].Rows[0]["Nombres_socio"].ToString().Split(' ');
                            user.NombreFavorito = b[0] + " " + a[0];

                        }
                        catch
                        {
                            user.NombreFavorito = ds.Tables[0].Rows[0]["Nombres_socio"].ToString();
                        }
                        
                        sCodSocioEncrypted = clsEncriptacion.EncryptStringAES(ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString());
                        sCodImagenEncrypted = clsEncriptacion.EncryptStringAES(ds.Tables[0].Rows[0]["CODIGO_IMAGEN"].ToString());
                        sEncriptaDesencriptaEncrypted = clsEncriptacion.EncryptStringAES(ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString());
                        //sRespuestaLogin.Mensaje = ds.Tables[0].Rows[0]["MENSAJE"].ToString();

                        user.CodigoSocio = sCodSocioEncrypted;
                        user.CodigoImagen = sCodImagenEncrypted;
                        user.EncriptaDesencripta = sEncriptaDesencriptaEncrypted;

                        var jwtHelper = new JWTHelper();
                        user.JWT = jwtHelper.GenerarJWT(new Sesion
                        {
                            CodigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(),
                            Id = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(),
                            UserID = sCedula,
                            CodigoSucursal = int.Parse(ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString())
                         });
                        user.CodigoSocioDecrypt = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();

                        _datosUser._usuario = user;
                        _datosUser.Respuesta = sRespuestaLogin;

                        return _datosUser;
                    }
                   else
                   {
                        
                        // Registro de intento fallido
                        if (ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString() == "1" && canal != "WEB")
                        {
                            DataSet ds1 = _valida1.RegistroIntentoFallido(sCedula, sPassword, "MOVIL", ds.Tables[0].Rows[0]["mensaje"].ToString(), ip, latitud, longitud, infoDispositivo, datosIpString, out sError);
                        }
                        
                        sRespuestaLogin.CodigoError = "1";
                        sRespuestaLogin.Descripcion = ds.Tables[0].Rows[0]["mensaje"].ToString();
                        sRespuestaLogin.Mensaje = ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString();

                        if (ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString() == "1")
                        {
                            user.CodigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                        }

                        _datosUser.Respuesta = sRespuestaLogin;
                        _datosUser._usuario = user;                        

                        return _datosUser;
                    }
                }
                else
                {
                    sRespuestaLogin.CodigoError = "2";
                    sRespuestaLogin.Descripcion = sError;
                    sRespuestaLogin.Mensaje = "Sin conexion a la cooperativa.";

                    _datosUser.Respuesta = sRespuestaLogin;
                    _datosUser._usuario = null;              

                    return _datosUser;
                }
            }
            catch (Exception ex)
            {
                sRespuestaLogin.CodigoError = "3";
                sRespuestaLogin.Descripcion = "" + ex;

                _datosUser.Respuesta = sRespuestaLogin;
                _datosUser._usuario = null;

                return _datosUser;
            }
        }        
    }

    public class GeneradorToken
    {
        clsAutenticacion _autentica;
        private string sCodSocio, sUsuario;

        public GeneradorToken(Usuario user, string [] conexionBD)
        {
            sCodSocio = user.CodigoSocio;
            sUsuario = user.SCedulaUsuario;
            _autentica = new clsAutenticacion(conexionBD[0], conexionBD[1], conexionBD[2]);
        }

        public string EnviarToken(string sCondicion = "NO")
        {
            string sError = "OK";
            try
            {
                _autentica.EnviarTokenSeguridad(sCodSocio, sUsuario, sCondicion, out sError);
                if (sError.Length != 0)
                {                    
                    return sError;
                }

                sError = "OK";           
            }
            catch (Exception e)
            {
                sError = "" + e;
            }

            return sError;
        }

        public string ValidarToken(string sToken)
        {
            string sError = "";
            string sValidaAcceso = "";
            try
            {
                sValidaAcceso = _autentica.ValidarToken(sToken, sUsuario, out sError);
                if(sError.Length !=0)
                {
                    return sError;
                }

                if(sValidaAcceso.Length != 0)
                {
                    return sValidaAcceso;
                }

                sError = "OK";
            }
            catch (Exception e)
            {
                sError = "" + e;
            }

            return sError;
        }
    }

    public class Pin
    {
        clsAutenticacion _autentica;
        private string sUsuario;

        public Pin(Usuario user, string[] conexionBD)
        {            
            sUsuario = user.SCedulaUsuario;
            _autentica = new clsAutenticacion(conexionBD[0], conexionBD[1], conexionBD[2]);
        }

        public string VerificarPinExiste(string sPin)
        {
            string sError = "";
            string sTienePin = "";
                     
            try
            {
                sTienePin = _autentica.VerificarPin(sPin, sUsuario, out sError);
                if (sError.Length != 0)
                {
                    return sError;
                }

                return sTienePin;                          
            }
            catch (Exception e)
            {
                sError = "" + e;
            }

            return sError;
        }

        public string CrearValidarPin(string sPin, string sTienePin, string Lat, string Lon, string Platform, string Device, string idDevice)
        {
            string sError = "";
            string valida_acceso = "";

            try
            {
                valida_acceso = _autentica.CrearValidarPin(sPin, sUsuario, sTienePin, Lat, Lon, Platform, Device, idDevice, out sError);
                if (sError.Length != 0)
                {
                    return sError;
                }

                if(valida_acceso.Length != 0)
                {
                    return valida_acceso;
                }

                sError = "OK";
            }
            catch (Exception e)
            {
                sError = "" + e;
            }

            return sError;
        }

        public string CrearValidarPin2(string sPin, string sTienePin, string Lat, string Lon, string Platform, string Device, string idDevice, string validarpin)
        {
            string sError = "";
            string valida_acceso = "";

            try
            {
                valida_acceso = _autentica.CrearValidarPin2(sPin, sUsuario, sTienePin, Lat, Lon, Platform, Device, idDevice, validarpin, out sError);
                if (sError.Length != 0)
                {
                    return sError;
                }

                if (valida_acceso.Length != 0)
                {
                    return valida_acceso;
                }

                sError = "OK";
            }
            catch (Exception e)
            {
                sError = "" + e;
            }

            return sError;
        }


        public string grabaUltAcceso(string Lat, string Lon, string Platform, string Device, string idDevice)
        {
            string sError = "";
            string valida_acceso = "";

            try
            {
                valida_acceso = _autentica.grabaUltAcceso(sUsuario, Lat, Lon, Platform, Device, idDevice, out sError);
                if (sError.Length != 0)
                {
                    return sError;
                }

                if (valida_acceso.Length != 0)
                {
                    return valida_acceso;
                }

                sError = "OK";
            }
            catch (Exception e)
            {
                sError = "" + e;
            }

            return sError;
        }

    }
}
