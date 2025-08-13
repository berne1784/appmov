using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaWebServicesREGCIVIL
{
    public class PersonaRegCivil
    {
        public string ApellidoPat { get; set; }
        public string ApellidoMat { get; set; }
        public string Nombre1 { get; set; }
        public string Nombre2 { get; set; }
        public string CodigoLugarNac { get; set; }
        public DateTime FechaNac { get; set; }
        public string FechaNacString { get; set; }
        public int TipoEdad { get; set; }
        public int CodigoInstruccion { get; set; }
        public int CodigoProfesion { get; set; }
        public string Genero { get; set; }
        public int CodigoEstadoCivil { get; set; }
        public string CodigoDomicilio { get; set; }
        public string Calle { get; set; }
        public string NumeroCasa { get; set; }
    }

    public class ConsultaRegCivil
    {
        public string Calle { get; set; }
        public string CondicionCedulado { get; set; }
        public string Conyuge { get; set; }
        public string Domicilio { get; set; }
        public string EstadoCivil { get; set; }
        public string FechaCedulacion { get; set; }                                                                            
        public string FechaFallecimiento { get; set; }
        public string FechaMatrimonio { get; set; }
        public string FechaNacimiento { get; set; }
        public byte[] Firma { get; set; }
        public byte[] Foto { get; set; }
        public string Instruccion { get; set; }
        public string LugarNac { get; set; }
        public string NUI { get; set; }
        public string Nacionalidad { get; set; }
        public string Nombre { get; set; }
        public string NombreMadre { get; set; }
        public string NombrePadre { get; set; }
        public string NumeroCasa { get; set; }
        public string Profesion { get; set; }
        public string Sexo { get; set; }              
    }
}
