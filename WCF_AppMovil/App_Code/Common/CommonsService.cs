using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using CapaSeguridadesAPI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Descripción breve de CommonsService
/// </summary>
public class CommonsService : ICommonsService
{
    public CommonsService()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public clsRespuestasJSON<ParametroSistema> ConsultaParametroSistema(string idParametroSistema, string codigoCanal, string codigoProducto)
    {
        var recursosParametroSistema = new RecursosParametrosSistema();
        return recursosParametroSistema.getParametroSistemaWS(idParametroSistema, codigoCanal, codigoProducto);
    }

    private Sesion GetSession()
    {
        var recursosJWT = new RecursosJWT();
        return recursosJWT.ObtenerDatosJWT();
    }

    public VersionAPPResp ObtenerVersionAPP(string versionAPP, string dispositivo, string plataforma)
    {
        var recursos = new RecursosConfiguracionApp(this.GetSession());
        return recursos.getVersionAPPTienda(versionAPP, dispositivo, plataforma);
    }

    public clsRespuestasJSON GuardaVersionAppTienda(string versionAPP, string versionIos, string versionAndroid, string descripcion, string actualizar, string mensaje)
    {
        var recursos = new RecursosConfiguracionApp(this.GetSession());
        return recursos.setVersionTiendaAPP(versionAPP, versionIos, versionAndroid, descripcion, actualizar, mensaje);
    }

    public clsRespuestasJSON<ActualizacionTipoDebitoTC> VerificaModoDebitoTC(string codigoSocio, string codigoEmpresa = "1")
    {
        var recursosCommonsService = new RecursosCommonsService();
        return recursosCommonsService._getActualizacionModoDebitoTCSocio(codigoSocio, codigoEmpresa);
    }

    public clsRespuestasJSON ActualizarTipoPagoTC(string codigoSocio, string codigoTipoPago)
    {
        var recursosCommonsService = new RecursosCommonsService();
        return recursosCommonsService.updateTipoPagoTC(codigoSocio, codigoTipoPago);
    }

    public clsRespuestasJSON MantHistoricoTipoPagoTC(string codigoSocio, string codigoTipoPago, string dispositivo, int codigoCanal, int modificaTipoPago)
    {
        var recursosCommonsService = new RecursosCommonsService();
        return recursosCommonsService.mantHistoricoTipoPagoTC(codigoSocio, codigoTipoPago, dispositivo, codigoCanal, modificaTipoPago);
    }

    public clsRespuestasJSON ObtieneMensajeMantenimiento(string idParametrosSistemaFechas, string idParametrosSistemaMensaje, string canal, string codigoProducto)
    {
        var recursosCommonsService = new RecursosCommonsService();
        return recursosCommonsService.GetMensajeMantenimiento(idParametrosSistemaFechas, idParametrosSistemaMensaje, canal, codigoProducto);
    }

    public clsRespuestasJSON RegistarTerminosCondiciones(string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones)
    {
        var recursos = new RecursosContratoUsoApp(this.GetSession());
        return recursos.setTerminosCondiciones(cedulaSocioEnc, uuidDispositivo, plataformaDispositivo, sLatitud, sLongitud, ipDispositivo, estado, codigoContrato, observaciones);
    }

    public clsRespuestasJSON<TerminosCondiciones> RegistarTerminosCondicionesSinMail(string cedulaSocioEnc, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones)
    {
        var recursos = new RecursosContratoUsoApp(this.GetSession());
        return recursos.setTerminosCondicionesSinMail(cedulaSocioEnc, uuidDispositivo, plataformaDispositivo, sLatitud, sLongitud, ipDispositivo, estado, codigoContrato, observaciones);
    }

    public clsRespuestasJSON ConsultaTerminosCondiciones()
    {
        var recursos = new RecursosContratoUsoApp(this.GetSession());
        return recursos.getConsultaTerminosCondiciones();
    }

    public clsRespuestasJSON<string> GetContratoAppWeb(string sIdentificacion)
    {
        var recursos = new RecursosContratoUsoApp(this.GetSession());
        return recursos.GetContratoAppWeb(sIdentificacion);
    }
    public clsFormaPago ListarFormasPago()
    {
        var recursos = new RecursosCommonsService();
        return recursos.FormasPago();
    }

    public DatosUsuarioAplicacion LoginCipher(string sUser, string sRol)
    {
        var recursosCommonsService = new RecursosCommonsService();
        DatosUsuarioAplicacion respuestaLogin = new DatosUsuarioAplicacion();

        respuestaLogin = recursosCommonsService.loginUsuApp(sUser, sRol);

        if (respuestaLogin.Respuesta.CodigoError != "0")
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "LOGIN",
                Mensaje = respuestaLogin.Respuesta.Mensaje,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = "Usuario Aplicacion: " + sUser + "---" + respuestaLogin.Respuesta.Descripcion
            });
            return respuestaLogin;
        }

        try
        {
            RecursosJWT recursosJWT = new RecursosJWT();
            string refreshToken = recursosJWT.GenerarRefreshToken(respuestaLogin.Usuario.id);
            respuestaLogin.Usuario.RefreshToken = refreshToken;

            // No funcionaron las cookies en ionic
            /*var cookie = Cookies.GetRefreshTokenCookie(refreshToken);
			HttpContext.Current.Response.Cookies.Add(cookie);*/
        }
        catch
        {
            respuestaLogin.Respuesta.CodigoError = "1";
            respuestaLogin.Respuesta.Descripcion = "Ocurrió un error al momento de generar token de acceso, por favor inténtelo nuevamente.";
            respuestaLogin.Respuesta.Mensaje = "Ocurrió un error al momento de generar token de acceso, por favor inténtelo nuevamente.";
            respuestaLogin.Usuario = null;
        }

        return respuestaLogin;
    }

    public clsRespuestasJSON SetDispositivo(RegistroDispositivo registroDispositivo)
    {
        var recurso = new RecursoMatriculacionDispositivo();
        return recurso.SetDispositivo(registroDispositivo);
    }

    public clsRespuestasJSON ConvierteBase64ToPdf(string sql)
    {
        var recursosCommons = new RecursosCommonsService();
        return recursosCommons.ConvertBase64ToPDF(sql);
    }

    public RespConsentimiento ConsultaConsentimientoLeyDatos(string identificacion)
    {
        var recursos = new RecursosConfiguracionApp(this.GetSession());
        return recursos.getConsentimientoLeyProteccionDatos(identificacion);
    }

    public clsRespuestasJSON GuardarConsentimientoLeyDatos(string codigoSocio, string canal, string dispositivo, string contrato)
    {
        var recursos = new RecursosConfiguracionApp(this.GetSession());
        return recursos.setConsentimientoLeyProteccionDatos(codigoSocio, canal, dispositivo, contrato);
    }

    public clsRespuestasJSON<string> ValidaSocioFallecido(string cedula, long codigoSocio)
    {
        var recursosComons = new RecursosCommonsService();
        return recursosComons.ValidacionSocioFallecido(cedula, codigoSocio);
    }
    /**
     * Obtener los cupos de la BD primero en la tabla genericos y
     * y luego en la tabla creada para canales electronicos
     **/
    public List<int> GetCupoTrn(string codigoSocio, string numeroCuenta)
    {
        var recursosCommons = new RecursosCommonsService();
        return recursosCommons.GetCupoTrn(codigoSocio, numeroCuenta);
    }

    /**
     * Caducar los cupos que existan y parametrizar los nuevos
     **/
    public Boolean SetCupos(int codigoSocio, int intValue, int extValue, int numeroCuenta,
        string informacionDisp, string modeloDis, string ip, string uuid, string sistemaOperativo)
    {
        var recursosCommons = new RecursosCommonsService();
        return recursosCommons.SetCuposTrn(codigoSocio, intValue, extValue, numeroCuenta, informacionDisp, modeloDis, ip, uuid, sistemaOperativo);
    }

    public string[] Cupos()
    {
        var recursosCommons = new RecursosCommonsService();
        return recursosCommons.Cupos();
    }

    public clsRespuestasJSON<string> fotoPersonaVimaCoop(string codigoPersona)
    {
        clsRespuestasJSON<string> sRespuesta = new clsRespuestasJSON<string>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = "0" };

        RecursosImagenesRegistroCivil recursos = new RecursosImagenesRegistroCivil();
        string foto = recursos.getFotoVimaCoopV4(codigoPersona);


        sRespuesta.sPayload = foto;

        return sRespuesta;
        
    }

    public clsRespuestasJSON MensajeNuevaAPP()
    {
        var recursos = new RecursosConfiguracionApp(this.GetSession());
        return recursos.usurioAPP();
    }
}