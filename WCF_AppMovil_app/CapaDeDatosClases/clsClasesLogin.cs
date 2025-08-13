using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosClases
{
    public class clsLoginUsuario
    {
        public clsRespuesta s1Respuesta { get; set; }
        public clsDatosUsuario sDatosUsuario { get; set; }        
    }
    public class clsRespuesta
    {
        public string CodigoError { get; set; }
        public string Mensaje { get; set; }
    }

    public class clsDatosUsuario
    {
        public string sNombreSocio { get; set; }
        public string EncriptaDesencripta { get; set; }    
        public string CodigoSocio { get; set; }
        public string CodigoImagen { get; set; }
        public string sMensaje { get; set; }
    }
}
