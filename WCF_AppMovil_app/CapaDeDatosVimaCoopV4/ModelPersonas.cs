using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosVimaCoopV4
{
    class ModelPersonas
    {

    }

    public class ConsultaPersonaNatural
    {
        public int codigoPersona { get; set; }
    }

    public class RespuestaConsultaPersonaNatural
    {
        public string codigo { get; set; }
        public PersonaNatural resultado { get; set; }
        public string mensaje { get; set; }
    }

    public class PersonaNatural
    {
        public int codigoPersona { get; set; }
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string fechaNacimiento { get; set; }
        public string tieneDiscapacidad { get; set; }
        public int codigoTipoDiscapacidad { get; set; }
        public int porcentajeDiscapacidad { get; set; }
        public int codigoPaisNacimiento { get; set; }
        public int codigoProvinciaNacimiento { get; set; }
        public int codigoCiudadNacimiento { get; set; }
        public int codigoParroquiaNacimiento { get; set; }
        public int codigoTipoSangre { get; set; }
        public int codigoConyuge { get; set; }
        public int codigoEstadoCivil { get; set; }
        public int codigoGenero { get; set; }
        public int codigoProfesion { get; set; }
        public int codigoTipoEtnia { get; set; }
        public int codigoNivelInstruccion { get; set; }
        public string esVulnerable { get; set; }
        public string huellaDactilar { get; set; }
        public int codigoNacionalidadAdicional { get; set; }
        public int numeroCarnetConadis { get; set; }
        public int nivelDeRiesgoInicial { get; set; }
        public int nivelDeRiesgoMensual { get; set; }
        public ConsultaRegistroCivil consultaRegistroCivil { get; set; }
    }

    public class ConsultaRegistroCivil
    {
        public string calle { get; set; }
        public string codigoError { get; set; }
        public string condicionCedulado { get; set; }
        public string conyuge { get; set; }
        public string domicilio { get; set; }
        public string error { get; set; }
        public string estadoCivil { get; set; }
        public string fechaCedulacion { get; set; }
        public string fechaFallecimiento { get; set; }
        public string fechaMatrimonio { get; set; }
        public string fechaNacimiento { get; set; }
        public string instruccion { get; set; }
        public string lugarNacimiento { get; set; }
        public string nui { get; set; }
        public string nacionalidad { get; set; }
        public string nombre { get; set; }
        public string nombreMadre { get; set; }
        public string nombrePadre { get; set; }
        public string numeroCasa { get; set; }
        public string profesion { get; set; }
        public string sexo { get; set; }
    }

    public class RespuestaActualizaPersonasNaturales
    {
        public string codigo { get; set; }
        public string resultado { get; set; }
        public string mensaje { get; set; }
    }

    public class PutPersonaNatural
    {
        public int codigoPersona { get; set; }
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string fechaNacimiento { get; set; }
        public string tieneDiscapacidad { get; set; }
        public string esVulnerable { get; set; }
        public int codigoTipoDiscapacidad { get; set; }
        public int porcentajeDiscapacidad { get; set; }
        public int numeroCarnetConadis { get; set; }
        public LugarNacimiento lugarNacimiento { get; set; }
        public int codigoPaisNacimiento { get; set; }
        public string codigoProvinciaNacimiento { get; set; }
        public string codigoCiudadNacimiento { get; set; }
        public string codigoParroquiaNacimiento { get; set; }
        public int codigoNacionalidadAdicional { get; set; }
        public int codigoTipoSangre { get; set; }
        public int codigoConyuge { get; set; }
        public int codigoEstadoCivil { get; set; }
        public int codigoGenero { get; set; }
        public int codigoProfesion { get; set; }
        public int codigoTipoEtnia { get; set; }
        public int codigoNivelInstruccion { get; set; }
        public string huellaDactilar { get; set; }
        public int nivelDeRiesgoInicial { get; set; }
        public int nivelDeRiesgoMensual { get; set; }
        public ConsultaRegistroCivil consultaRegistroCivil { get; set; }

    }

    public class LugarNacimiento
    {
        public int codigoPais { get; set; }
        public string codigoProvincia { get; set; }
        public string codigoCiudad { get; set; }
        public string codigoParroquia { get; set; }
    }

}


