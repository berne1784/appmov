using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaConsultas.Modelos
{
    public class IngresoSocio
    {
        public string TipoId { get; set; }
        public string NumeroId { get; set; }
        public string TipoResidencia { get; set; }
        public string LugarDireccion { get; set; }
        public string CallePrincipal { get; set; }
        public string CalleSecundaria { get; set; }
        public string NumeroCasa { get; set; }
        public string Sector { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Correo { get; set; }
        public string TipoSector { get; set; }
        public string Observaciones { get; set; }
        public bool CuentasOtrasInst { get; set; }
        public bool FinalidadLucro { get; set; }
        public string ApellidoPat { get; set; }
        public string ApellidoMat { get; set; }
        public string Nombres { get; set; }
        public int EstadoCivil { get; set; }
        public string LugarNac { get; set; }
        public string FechaNac { get; set; }
        public int CodigoInstruccion { get; set; }
        public string CodigoOcupacion { get; set; }
        public string Genero { get; set; }
        public int Estado { get; set; }
        public string DireccionComercial { get; set; }
        public string FuenteIngresos { get; set; }
        //public RepresentanteSocioIngre Representante { get; set; }
        public ConyugeSocioIngre Conyuge { get; set; }
        public int TipoEdad { get; set; }
        public int CodigoProfesion { get; set; }
        public string CodigoOcupacionPrincipal { get; set; }
        public string ObservacionProfesion { get; set; }
        public string CodigoDestinoDetalle { get; set; }
        public bool EsFinanciera { get; set; }

    }

    public class RepresentanteSocioIngre
    {
        public string Id { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPat { get; set; }
        public string ApellidoMat { get; set; }
        public string FechaNac { get; set; }
    }

    public class ConyugeSocioIngre
    {
        public string Id { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPat { get; set; }
        public string ApellidoMat { get; set; }
        public string FechaNac { get; set; }
    }

    public class NivelEducacion
    {
        public int CodigoInstruccion { get; set; }
        public string Descripcion { get; set; }
    }

    public class IndustriaNivelActi
    {
        public string Descripcion { get; set; }
        public string CodigoOcupacion { get; set; }
    }

    public class Lugar
    {
        public string Descripcion { get; set; }
        public string CodigoLugar { get; set; }
    }

    public class Profesion
    {
        public int CodigoProfesion { get; set; }
        public string Descripcion { get; set; }
    }
}
