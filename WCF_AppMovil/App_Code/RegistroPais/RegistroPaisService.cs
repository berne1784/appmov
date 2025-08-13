using CapaDatos;
using CapaConsultas;
using CapaModelo;
using System;
using System.Data;
using System.Web.Script.Serialization;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "EncuestasService" en el código, en svc y en el archivo de configuración a la vez.
public class RegistroPaisService : IRegistroPaisService
{
    public clsRespuestasJSON<string> ObtenerUltPaisRegistrado(string codigoSocio, string codigoEmpresa)
    {
        var respuesta = new clsRespuestasJSON<string> { sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError="" }, sPayload = null };

        try
        {
            respuesta.sPayload = RecursosRegistroPais.VerificarUltPaisRegistrado(codigoSocio, int.Parse(codigoEmpresa));
            return respuesta;
        }
        catch(Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }
    public clsRespuestasJSON<string> ObtenerContratoSalidaPais(string codigoSocio, string direccionIp)
    {
        var respuesta = new clsRespuestasJSON<string> { sRespuesta = new clsRespuestasJSON() { CodigoError = "0", DescripcionError = "" }, sPayload = null };

        try
        {
            respuesta.sPayload = RecursosRegistroPais.ObtenerContratoSalidaPais(codigoSocio, direccionIp);
            return respuesta;
        }
        catch (Exception ex)
        {
            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }

    public clsRespuestasJSON RegistrarSalidaPais(string codigoSocio, int codigoEmpresa, string direccionIp, string pais)
    {
        var respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = ""  };

        try
        {
            RecursosRegistroPais.RegistrarIp(codigoSocio, codigoEmpresa, direccionIp, pais);
            return respuesta;
        }
        catch (Exception ex)
        {
            respuesta.CodigoError = "1";
            respuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }
}
