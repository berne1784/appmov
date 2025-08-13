using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosEquifax360.Models
{
    public class ModelEquifax360
    {
        public int CodigoEquifax { get; set; }
        public int ScoreEquifax { get; set; }
    }

    public class ResponseEquifax360
    {
        public int CodigoEquifax { get; set; }
        public string RequestXML { get; set; }
        public string ResponseXML { get; set; }
        public DataSet dsReporte360 { get; set; }
        public DataSet dsNivelDetalleOperacionEntidades { get; set; }
    }

    public class DataCabConsulta
    {
        public string TipoDocumento { get; set; }
        public string Cedula { get; set; }
        public int EsSocio { get; set; }
        public long CodigoSocio { get; set; }
        public int CodigoEmpresa { get; set; }
        public int CodigoAgencia { get; set; }
        public int CodigoSucursal { get; set; }
        public long CodigoUsuario { get; set; }
        public string NombreDispositivo { get; set; }
        public int CodigoCanal { get; set; }
        public int CodigoProducto { get; set; }
    }

    public class TramasXMLEquifax
    {
        public string XmlRequest { get; set; }
        public string XmlResponse { get; set; }
        public string Metodo { get; set; }
    }

}
