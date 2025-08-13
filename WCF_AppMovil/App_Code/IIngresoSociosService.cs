using CapaConsultas.Modelos;
using CapaModelo;
using CapaWebServicesREGCIVIL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de interfaz "IEncuestasService" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IIngresoSociosService
{
    [WebGet(UriTemplate = "nivelesEducacion",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<NivelEducacion>> ObtenerNivelesEducacion();

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "ocupaciones")]
    clsRespuestasJSON<List<IndustriaNivelActi>> ObtenerOcupaciones(string descripcion, int offset = 0, int numberOfRows = 10);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "ocupacionesNVn")]
    clsRespuestasJSON<List<IndustriaNivelActi>> ObtenerOcupacionesNvn(string codigo, int nivel = 0);

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "lugares")]
    clsRespuestasJSON<List<Lugar>> ObtenerLugares(string descripcion, int offset = 0, int numberOfRows = 10);

    [WebGet(UriTemplate = "profesiones",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<Profesion>> ObtenerProfesiones();

    [WebGet(UriTemplate = "sucursales",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<List<Sucursal>> ObtenerSucursales();

    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest,
              UriTemplate = "")]
    clsRespuestasJSON GrabarSolicitudIngreso(int CodigoSucursal, string Plataforma, string IdDispositivo, string TipoId, string NumeroId,
       string TipoResidencia, string LugarDireccion, string CallePrincipal, string CalleSecundaria, string NumeroCasa, string Sector,
       string Telefono, string Celular, string Correo, string TipoSector, string Observaciones, bool CuentasOtrasInst, bool FinalidadLucro,
       string ApellidoPat, string ApellidoMat, string Nombres, int EstadoCivil, string LugarNac, string FechaNac, int CodigoInstruccion,
       string CodigoOcupacion, string Genero, int Estado, string DireccionComercial, string FuenteIngresos, string IdCony, string NombresCony,
       string ApellidoPatCony, string ApellidoMatCony, string FechaNacCony, int TipoEdad, int CodigoProfesion, string CodigoOcupacionPrincipal,
       string ObservacionProfesion, string CodigoDestinoDetalle, bool EsFinanciera);

    [WebGet(UriTemplate = "regCivil/{cedula}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<PersonaRegCivil> ObtenerDatosRegCivil(string cedula);
}
