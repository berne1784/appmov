using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace CapaDeDatosVimaCoopV4
{
    class Model
    {
    }

    public class LoginVimaCoop
    {
        public int codigoRol { get; set; }
        public int codigoAgencia { get; set; }
        public string usuario { get; set; }
        public string codigoPeriodo { get; set; }
        public string clave { get; set; }
        public Boolean forzarCierreSesiones { get; set; }
    }

    public class RespLoginVimaCopp
    {
        public int codigo { get; set; }
        public ResultadoLoginVimaCoop resultado { get; set; }
        public string mensaje { get; set; }
        public Object codigoMensaje { get; set; }
    }


    public class ResultadoLoginVimaCoop
    {
        public string token { get; set; }
        public List<string> mensajes { get; set; }
        public InformacionUsuario informacion { get; set; }
    }

    public class InformacionUsuario
    {
        public int codigoAgencia { get; set; }
        public int codigoUsuario { get; set; }
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string agencia { get; set; }
        public string rol { get; set; }
        public string empresa { get; set; }
        public int codigoPeriodo { get; set; }
    }

    public class RespDocumentologia
    {
        public string codigo { get; set; }
        public ResultadoDocumentologia resultado { get; set; }
        public string mensaje { get; set; }
    }


    public class ResultadoDocumentologia
    {
        public string idFile { get; set; }
        public string bytesFile { get; set; }
        public string format { get; set; }
        public string extension { get; set; }
    }

    public class RespuestaDocumentos
    {
        public string codigo { get; set; }
        public string resultado { get; set; }
        public string mensaje { get; set; }
    }

    public class Documentos
    {
        public int codigoComponente { get; set; }
        public int codigoGrupo { get; set; }
        public int codigoTipoDocumento { get; set; }
        public int codigoPersona { get; set; }
        public int numeroOperacion { get; set; }
        public string idDocumento { get; set; }
        public string tipoArchivo { get; set; }
        public string nombreArchivo { get; set; }
        public string fechaVigencia { get; set; }
        public string observaciones { get; set; }
        public int numeroDocumento { get; set; }
        public int codigoAdicional1 { get; set; }
        public int codigoAdicional2 { get; set; }
    }

    public class GuardarArchivo
    {
        public ByteArrayContent formFile { get; set; }
    }

    public class RespuestaArchivos
    {
        public string codigo { get; set; }
        public string mensaje { get; set; }
        public ResultadoArchivos resultado { get; set; }
    }

    public class ResultadoArchivos
    {
        public string idFile { get; set; }
        public string bytesFile { get; set; }
        public string format { get; set; }
        public string extension { get; set; }
    }

    public class CustomResponse
    {
        public string body { get; set; }
        public string cookie { get; set; }
    }

    public partial class RespuestaLogin
    {
        public int Codigo { get; set; }
        public Resultado Resultado { get; set; }
        public string Mensaje { get; set; }

        public static RespuestaLogin FromJson(string json) => new JavaScriptSerializer().Deserialize<RespuestaLogin>(json);
    }

    public partial class Resultado
    {
        public string Token { get; set; }
        public object[] Mensajes { get; set; }
        public Informacion Informacion { get; set; }
        public static Resultado FromJson(string json) => new JavaScriptSerializer().Deserialize<Resultado>(json);
    }

    public class Informacion
    {
        public long CodigoAgencia { get; set; }
        public long CodigoUsuario { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Agencia { get; set; }
        public string Rol { get; set; }
        public string Empresa { get; set; }

        public static InfoSesion ToInfoSesion(Informacion info)
        {
            return new InfoSesion
            {
                nombres = info.Nombres,
                apellidoPaterno = info.ApellidoPaterno,
                apellidoMaterno = info.ApellidoMaterno,
                codigoAgencia = (int)info.CodigoAgencia,
                codigoUsuario = (int)info.CodigoUsuario,
                agencia = info.Agencia,
                codigoRol = 1,
                rol = info.Rol,
                empresa = info.Empresa,
                codigoPeriodo = 0
            };
        }
    }

    public class InfoSesion
    {
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public int codigoAgencia { get; set; }
        public int codigoUsuario { get; set; }
        public string agencia { get; set; }
        public int codigoRol { get; set; }
        public string rol { get; set; }
        public string empresa { get; set; }
        public int codigoPeriodo { get; set; }
    }
}
