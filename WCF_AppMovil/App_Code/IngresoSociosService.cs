using CapaDatos;
using CapaConsultas;
using CapaModelo;
using System;
using System.Data;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using CapaConsultas.Modelos;
using CapaWebServicesREGCIVIL;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "EncuestasService" en el código, en svc y en el archivo de configuración a la vez.
public class IngresoSociosService : IIngresoSociosService
{
    private string sError, sPVError, mensajeError;
    //***************************Conexion************************************    
    string[] datosConexionBD = new string[3];
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public clsRespuestasJSON GrabarSolicitudIngreso(int CodigoSucursal, string Plataforma, string IdDispositivo, string TipoId, string NumeroId, string TipoResidencia, string LugarDireccion, string CallePrincipal, string CalleSecundaria, string NumeroCasa, string Sector, string Telefono, string Celular, string Correo, string TipoSector, string Observaciones, bool CuentasOtrasInst, bool FinalidadLucro, string ApellidoPat, string ApellidoMat, string Nombres, int EstadoCivil, string LugarNac, string FechaNac, int CodigoInstruccion, string CodigoOcupacion, string Genero, int Estado, string DireccionComercial, string FuenteIngresos, string IdCony, string NombresCony, string ApellidoPatCony, string ApellidoMatCony, string FechaNacCony, int TipoEdad, int CodigoProfesion, string CodigoOcupacionPrincipal, string ObservacionProfesion, string CodigoDestinoDetalle, bool EsFinanciera)
    {
        clsRespuestasJSON respuesta = clsRespuestasJSON.Build();
        RecursosRegistroCivil regCivil = new RecursosRegistroCivil();
        //Console.WriteLine("El correo"+ Correo+", intento ser socio pero el servicio se encontro dehabilitado!");
        respuesta.CodigoError = "3";
        respuesta.DescripcionError = "Servicio no disponible";
        return respuesta;
        try
        {
            Conexion();
            clsIngresoSocios ingreSocios = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var datosSoli = new IngresoSocio
            {
                TipoId = TipoId,
                NumeroId = NumeroId,
                TipoResidencia = TipoResidencia,
                LugarDireccion = LugarDireccion,
                CallePrincipal = CallePrincipal,
                CalleSecundaria = CalleSecundaria,
                NumeroCasa = NumeroCasa,
                Sector = Sector,
                Telefono = Telefono,
                Celular = Celular,
                Correo = Correo,
                TipoSector = TipoSector,
                Observaciones = Observaciones,
                CuentasOtrasInst = CuentasOtrasInst,
                FinalidadLucro = FinalidadLucro,
                ApellidoPat = ApellidoPat,
                ApellidoMat = ApellidoMat,
                Nombres = Nombres,
                EstadoCivil = EstadoCivil,
                LugarNac = LugarNac,
                FechaNac = FechaNac,
                CodigoInstruccion = CodigoInstruccion,
                CodigoOcupacion = CodigoOcupacion,
                Genero = Genero,
                Estado = Estado,
                DireccionComercial = DireccionComercial,
                FuenteIngresos = FuenteIngresos,
                Conyuge = new ConyugeSocioIngre
                {
                    Id = string.IsNullOrEmpty(IdCony) ? "" : IdCony,
                    Nombres = string.IsNullOrEmpty(NombresCony) ? "" : NombresCony,
                    ApellidoPat = string.IsNullOrEmpty(ApellidoPatCony) ? "" : ApellidoPatCony,
                    ApellidoMat = string.IsNullOrEmpty(ApellidoMatCony) ? "" : ApellidoMatCony,
                    FechaNac = string.IsNullOrEmpty(FechaNacCony) ? new DateTime(1940, 1, 1).ToString() : FechaNacCony
                },
                TipoEdad = TipoEdad,
                CodigoProfesion = CodigoProfesion,
                CodigoOcupacionPrincipal = CodigoOcupacionPrincipal,
                ObservacionProfesion = ObservacionProfesion,
                CodigoDestinoDetalle = CodigoDestinoDetalle,
                EsFinanciera = EsFinanciera
            };
            bool r = ingreSocios.GrabarSolicitudIngreso(1, CodigoSucursal, Plataforma, IdDispositivo, datosSoli, out mensajeError, out sError);

            if (r && string.IsNullOrEmpty(sError))
            {
                if (!string.IsNullOrEmpty(mensajeError))
                {
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = mensajeError;
                }
            }
            else
            {
                respuesta.CodigoError = "2";
                respuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.CodigoError = "3";
            respuesta.DescripcionError = ex.Message;            
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<Lugar>> ObtenerLugares(string descripcion, int offset = 0, int numberOfRows = 10)
    {
        clsRespuestasJSON<List<Lugar>> respuesta = clsRespuestasJSON<List<Lugar>>.Build();        

        try
        {
            Conexion();
            clsIngresoSocios ingreSocios = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var lugares = ingreSocios.ObtenerLugares(descripcion, offset, numberOfRows, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                respuesta.sPayload = lugares;
            }
            else
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = "[Exception] Ocurrió un error al obtener lugares.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<NivelEducacion>> ObtenerNivelesEducacion()
    {
        clsRespuestasJSON<List<NivelEducacion>> respuesta = clsRespuestasJSON<List<NivelEducacion>>.Build();

        try
        {
            Conexion();
            clsIngresoSocios ingreSocios = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var nivelesEdu = ingreSocios.ObtenerNivelesEducacion(out sError);

            if (string.IsNullOrEmpty(sError))
            {
                respuesta.sPayload = nivelesEdu;
            }
            else
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "2";
            respuesta.sRespuesta.DescripcionError = "[Exception] Ocurrió un error al obtener los niveles de educacion.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<IndustriaNivelActi>> ObtenerOcupaciones(string descripcion, int offset = 0, int numberOfRows = 10)
    {
        clsRespuestasJSON<List<IndustriaNivelActi>> respuesta = clsRespuestasJSON<List<IndustriaNivelActi>>.Build();

        try
        {
            Conexion();
            clsIngresoSocios ingreSocios = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var ocupaciones = ingreSocios.ObtenerOcupaciones(descripcion, offset, numberOfRows, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                respuesta.sPayload = ocupaciones;
            }
            else
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = "[Exception] Ocurrió un error al obtener las ocupaciones.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<IndustriaNivelActi>> ObtenerOcupacionesNvn(string codigo, int nivel = 0)
    {
        clsRespuestasJSON<List<IndustriaNivelActi>> respuesta = clsRespuestasJSON<List<IndustriaNivelActi>>.Build();

        try
        {
            Conexion();
            clsIngresoSocios ingreSocios = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var ocupaciones = ingreSocios.ObtenerOcupacionesNVn(codigo, nivel.ToString(), out sError);

            if (string.IsNullOrEmpty(sError))
            {
                respuesta.sPayload = ocupaciones;
            }
            else
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = "[Exception] Ocurrió un error al obtener las ocupaciones.";
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<Profesion>> ObtenerProfesiones()
    {
        clsRespuestasJSON<List<Profesion>> respuesta = clsRespuestasJSON<List<Profesion>>.Build();

        try
        {
            Conexion();
            clsIngresoSocios ingreSocios = new clsIngresoSocios(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var profesiones = ingreSocios.ObtenerProfesiones(1, out sError);

            if (string.IsNullOrEmpty(sError))
            {
                respuesta.sPayload = profesiones;
            }
            else
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sError;
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = "[Exception] Ocurrió un error al obtener las profesiones.";            
            return respuesta;
        }
    }

    public clsRespuestasJSON<List<Sucursal>> ObtenerSucursales()
    {
        clsRespuestasJSON<List<Sucursal>> respuesta = clsRespuestasJSON<List<Sucursal>>.Build();

        try
        {
            Conexion();
            clsConsultas consultas = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            var sucursales = consultas.ObtenerSucursales();
            respuesta.sPayload = sucursales;

            return respuesta;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }

    public clsRespuestasJSON<PersonaRegCivil> ObtenerDatosRegCivil(string cedula)
    {
        clsRespuestasJSON<PersonaRegCivil> respuesta = clsRespuestasJSON<PersonaRegCivil>.Build();
        RecursosRegistroCivil regCivil = new RecursosRegistroCivil();
        PersonaRegCivil personaRegCivil = null;

        try
        {
            bool existePersona = regCivil.EsPersonaIngresada(cedula);
            // Ya modificado por Andres para personas
            /*
            if (existePersona)
            {
                personaRegCivil = regCivil.ObtenerDatosConsultados(cedula);
            }
            else
            {
                CredencialesWS creds = regCivil.ObtenerCredencialesConsumo();
                ConsultaRegCivil consulta = regCivil.ConsultarRegistroCivil(creds, cedula);
                regCivil.RegistrarDatosConsulta(consulta, cedula);
                personaRegCivil = regCivil.ObtenerDatosConsultados(cedula);
            }
            */
            // Cambios de logica por el dinado Guachun
            
            if (existePersona)
            {
                personaRegCivil = regCivil.ObtenerDatosConsultados(cedula);

            } else
            {
                respuesta.sRespuesta.CodigoError = "3";
                respuesta.sRespuesta.DescripcionError = "No se encuntra información del socio acerquece a la agencia mas cercana.";
                return respuesta;
            }

            personaRegCivil.FechaNacString = personaRegCivil.FechaNac.ToString();
            respuesta.sPayload = personaRegCivil;
            return respuesta;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.DescripcionError = ex.Message;
            return respuesta;
        }
    }
}
