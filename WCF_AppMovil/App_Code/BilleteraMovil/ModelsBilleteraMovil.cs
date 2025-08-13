using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ModelsBilleteraMovil
/// </summary>
public class ModelsBilleteraMovil
{
    public ModelsBilleteraMovil()
    {
    }

}

public class CategoriasConComercios
{
    public List<CategoriaComercios> ListaCategoriaComercios { get; set; }
    public string CodigoRespuesta { get; set; }
    public string MensajeTecnico { get; set; }
    public string MensajeUsuario { get; set; }
}

public class CategoriaComercios{
    public string idCategoria { get; set; }
    public string descripcion { get; set; }
    public string estilos { get; set; }
    public string icono { get; set; }
    public string iconoWeb { get; set; }
    public string informacion { get; set; }
    public List<Provincias> Provincias { get; set; }

}

public class Comercios
{

        public string CBS_NOMBRE { get; set; }
        public string BENEFICIOS { get; set; }
        public string CBS_CORREOS { get; set;}
        public string CBS_DIRECCION { get; set;}
        public string CBS_NUMERO { get; set;}
        public string CBS_TELEFONO { get; set;}
        public string CLAVE_INSTITUCION { get; set;}
        public string CODIGO_CAT { get; set;}
        public string CODIGO_INSTITUCION { get; set;}
        public string DESCRIPCION { get; set;}
        public string ID_CATEGORIA_SERV { get; set;}
        public string ID_CIUDAD { get; set;}
        public string ID_PROVINCIA { get; set;}
        //public string IMAGEN_LOGO { get; set;}
        public string NOMBRE_ESTABLECIMIENTO { get; set;}
        public string NOMBRE_INSTITUCION { get; set;}
        public string NRO_COMERCIO { get; set;}
        public string NUMERO_SUCURSAL { get; set;}
        public string QR_COLOCADO { get; set;}
        public string REDES { get; set;}
        public string TIPO_SUC { get; set;}
        public string CBS_LATITUD { get; set; }
        public string CBS_LONGITUD { get; set; }
        public string DESCRIPCION_CIUDADES { get; set; }
        public string DESC_ACTIVIDAD { get; set; }
        public string ACT_PRINCIPAL { get; set; }
        public string CBS_CODIGO { get; set; }
        public string URL_FACEBOOK { get; set; }
        public string URL_TIKTOK { get; set; }
        public string URL_TWITTER { get; set; }
        public string URL_INSTRAGRAM { get; set; }
        public string URL_YOUTUBE { get; set; }

    //public string CBS_MENSAJE { get; set;}
    //public string CBS_ESTADO { get; set;}
    //public string CBS_IDENTIFICADOR_QR { get; set;}
    //public string CBS_CONTACTO { get; set;}
    //public string CODIGO_QR { get; set;}
    //public string FECHA_VIGINCIA_INCIAL { get; set;}
    //public string FECHA_VIGENCIA_FINAL { get; set;}
    //public string URL_QR { get; set;}

    //public string ESTADO { get; set;}
    //public string RESONSABLE_INSITUTICION { get; set;}
    //public string CEDULA_RUC_RESPONSABLE { get; set;}
    //public string OBSERVACIONES { get; set;}
    //public string CUEN_NUMERO_CUENTA { get; set;}
    //public string CODIGO_PRODUCTO { get; set;}
    //public string CONTADOR_INTENTOS { get; set;}
    //public string FECHA_INTENTOS { get; set;}
    //public string CODIGO_SOCIO { get; set;}
    //public string LINK_URL { get; set;}
    //public string TIPO_CANAL { get; set;}

    //public string DESC_ACTIVIDAD { get; set;}
}

public class Provincias
{
    public string IdProvincia { get; set; }
    public string NombreProvincia { get; set; }
    public List<Comercios> commercios { get; set; }
}

public class LogosComercios
{
    public string CodigoInstitucion { get; set; }
    public string LogoBase64 { get; set; }
}

public class PremiosObtenidos
{
    public int MaxValoresPromo { get; set; }
    public int MaxValoresPromoBlueDays { get; set; }
    public int NumeroTrxPromo { get; set; }
    public int NumeroTrxPromoBlueDays { get; set; }
    public int DevolucionPromo2 { get; set; }
    public int DevolucionPromo1 { get; set; }
    public bool PrimeraPromo { get; set; }
    public string FechaDesde { get; set; }
    public string FechaHasta { get; set; }

}
