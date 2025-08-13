
using CapaModelo;
using System.Collections.Generic;
using CapaDatosRespuestas;

public class CommonModel
{

}

public class VersionAPP
{
    public string idVersionTienda { get; set; }
    public string versionTienda { get; set; }
    public string actualizar { get; set; }
    public string mensaje { get; set; }
    public string estado { get; set; }
}

public class VersionAPPResp
{
    public string versionTienda { get; set; }
    public string versionSocio { get; set; }
    public string actualizar { get; set; }
    public string mensaje { get; set; }
    public string estado { get; set; }
    public string tituloMensaje { get; set; }
    public string textoMensaje { get; set; }


}

public class DatosPersonalizacion
{
    public string foto { get; set; }
    public string nombrefavorito { get; set; }
    public string descripcion { get; set; }
    public string estado { get; set; }

}

public class ActualizacionTipoDebitoTC
{
    public string nombreSocio { get; set; }
    public string cedula { get; set; }
    public string cupo { get; set; }
    public string idTarjeta { get; set; }
    public string codigoModoDebito { get; set; }
    public string ctaAhorro { get; set; }
    public string formaPago { get; set; }
    public int tieneHistorico { get; set; }
}

public class FechasMantenimiento
{
    public string finicio { get; set; }
    public string horainicio { get; set; }
    public string ffinal { get; set; }
    public string horafinal { get; set; }
}

public class RegistroTerminosCondiciones
{
    public string fechaRegistro { get; set; }
    public string uuidDispositivo { get; set; }
    public string codigoSocio { get; set; }
    public string plataformaDispositivo { get; set; }
    public string latitudLongitud { get; set; }
    public string ipDispositivo { get; set; }
    public string contrato { get; set; }
    public string observaciones { get; set; }
}

public class clsFormaPago
{
    public List<FormasPago> formasPago { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}
public class FormasPago
{
    public string id_formaPago { get; set; }
    public string descripcion { get; set; }
    public string siglas { get; set; }
    public string estado { get; set; }

}

public class TerminosCondiciones
{
    public string idTerminosCondiciones { get; set; }
}
//---Para login de Usuario de Aplicacion para consumir ENDPOINTS desde cualquier canal
public class UsuarioAplicacion
{
    public string id { get; set; }
    public string usuario { get; set; }
    public string codigoSucursal { get; set; }
    public string rol { get; set; }
    public string JWT { get; set; }
    public string RefreshToken { get; set; }
}

public class DatosUsuarioAplicacion
{
    public UsuarioAplicacion Usuario { get; set; }
    public clsRespuestasLogin Respuesta { get; set; }
}

public class clsRespuestasLogin : clsRespuestas
{
    public string Mensaje { get; set; }
}
public class RegistroDispositivo
{
    public string usuario { get; set; }
    public string codigoSocio { get; set; }
    public string uuidDispositivo { get; set; }
    public string estado { get; set; }
    public string plataforma { get; set; }
    public string modeloDispositivo { get; set; }
    public string ipDispositivo { get; set; }
    public string latitud { get; set; }
    public string longitud { get; set; }
    public string observaciones { get; set; }
    public string login { get; set; }
}

// Consientimiento Ley de proteccion datos personales

public class RespConsentimiento
{
    public string registro { get; set; }
    public string contato { get; set; }
    public string tituloContrato { get; set; }
}

