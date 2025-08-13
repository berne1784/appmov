using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosPostgres
{
    public class clsVariablesSession
    {
        public void _conexion(out string sUsuario, out string sContrasena, out string sServidor)
        {
            sUsuario = "usractualizacion";
            sContrasena = ".f08734c59@";
            sServidor = "10.1.100.56";
        }
    }

    public class clsVarConexion
    {
        string sUsuario, sConstrasena, sServidor;

        public clsVarConexion(string pUsuario, string pContrasena, string pServidor)
        {
            sUsuario = pUsuario;
            sConstrasena = pContrasena;
            sServidor = pServidor;
        }

        public string SServer
        {
            get { return sServidor; }
            set { sServidor = value; }
        }

        public string SPassword
        {
            get { return sConstrasena; }
            set { sConstrasena = value; }
        }

        public string SUser
        {
            get { return sUsuario; }
            set { sUsuario = value; }
        }
    }
}
