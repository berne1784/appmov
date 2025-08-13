using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsDirecciones
    {
        public List<clsSucursales> direccionesSucursales { get; set; }
        public List<clsATMS> direccionesCajerosAuto { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsSucursales
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string RutaImagen { get; set; }
        public string Imagen { get; set; }
        public string Zona { get; set; }
        public string Ciudad { get; set; }
    }

    public class clsATMS
    {
        public string CodigoSucursal { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Direccion { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string Imagen { get; set; }
        public string Zona { get; set; }
        public string Ciudad { get; set; }
    }

}
