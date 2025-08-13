using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaAccesos;
using System.Data;

namespace CapaDeDatosClases
{
    public class LoginUsuario
    {
        clsLogin _login;

        clsRespuesta sRespuestaInput = new clsRespuesta();                       

        private string sCedula, sPassword;
        public LoginUsuario(Usuario user, string [] conexionBD)
        {
            this.sCedula = user.SCedulaUsuario;
            this.sPassword = user.SPassword;

            _login = new clsLogin(conexionBD[0], conexionBD[1], conexionBD[2]);            
        }        

        public clsLoginUsuario AutenticarLogin()
        {
            clsLoginUsuario sRespuestaUsuario = new clsLoginUsuario();
            clsDatosUsuario sDatosUsuarioInput = new clsDatosUsuario();

            string sError = "";

            try
            {                
                DataSet ds = _login.LoginUsuPass(sCedula, sPassword, out sError);
                if (sError.Length == 0)
                {

                    sRespuestaInput.CodigoError = "0";
                    sRespuestaInput.Mensaje = "OK";

                    sDatosUsuarioInput.sNombreSocio = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                    sDatosUsuarioInput.EncriptaDesencripta = ds.Tables[0].Rows[0]["ENCRIPTA_DESENCRIPTA"].ToString();
                    sDatosUsuarioInput.CodigoSocio = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                    sDatosUsuarioInput.CodigoImagen = ds.Tables[0].Rows[0]["CODIGO_IMAGEN"].ToString();
                    sDatosUsuarioInput.sMensaje = ds.Tables[0].Rows[0]["MENSAJE"].ToString();

                    sRespuestaUsuario.s1Respuesta = sRespuestaInput;
                    sRespuestaUsuario.sDatosUsuario = sDatosUsuarioInput;

                    return sRespuestaUsuario;
                }
                else
                {
                    sRespuestaInput.CodigoError = "2";
                    sRespuestaInput.Mensaje = sError;

                    sRespuestaUsuario.s1Respuesta = sRespuestaInput;

                    return sRespuestaUsuario;
                }
            }
            catch (Exception ex)
            {
                sRespuestaInput.CodigoError = "3";
                sRespuestaInput.Mensaje = "" + ex;

                sRespuestaUsuario.s1Respuesta = sRespuestaInput;

                return sRespuestaUsuario;
            }
        }
    }
}
