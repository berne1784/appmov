using CapaDeDatosCommons;
using CapaDeDatosVimaCoopV4;
using CapaWebServicesREGCIVIL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosImagenesRegistroCivil
/// </summary>
public class RecursosImagenesRegistroCivil : RecursosBaseService
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public RecursosImagenesRegistroCivil()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    // Obtiene informacion de Personas naturales DB
    public string getPersonaNaturalVimaCoop (string codigoSocio)
    {
        //PersonaNatural persona = new PersonaNatural();
        try
        {
        
            var connectionDB = DatosConexionBD;
            var datosConexionBD = DatosConexionBD;
            var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dataUser = ps.CargarDatosSql(@"SELECT 
                                                    ppn.CODIGO_PERSONA,
                                                    ppn.NOMBRES ,
                                                    ppn.APELLIDO_PATERNO ,
                                                    ppn.APELLIDO_MATERNO ,
                                                    ppn.FECHA_NACIMIENTO ,
                                                    ppn.TIENE_DISCAPACIDAD ,
                                                    ppn.CODIGO_TIPO_DISCAPACIDAD,
                                                    ppn.PORCENTAJE_DISCAPACIDAD ,
                                                    ppn.CODIGO_PAIS_NACIMIENTO ,
                                                    ppn.CODIGO_PROVINCIA_NACIMIENTO ,
                                                    ppn.CODIGO_CIUDAD_NACIMIENTO ,
                                                    ppn.CODIGO_PARROQUIA_NACIMIENTO ,
                                                    ppn.CODIGO_TIPO_SANGRE ,
                                                    ppn.CODIGO_CONYUGE ,
                                                    ppn.CODIGO_ESTADO_CIVIL ,
                                                    ppn.CODIGO_GENERO ,
                                                    ppn.CODIGO_TIPO_ETNIA ,
                                                    ppn.HUELLA_DACTILAR ,
                                                    ppn.VULNERABLE 
                                                    FROM VIMACOOP.PERS_PERSONAS_NATURALES ppn 
                                                    WHERE ppn.CODIGO_PERSONA = " + codigoSocio , out sError);

            if (sError.Length == 0)
            {

                /*        persona.codigoPersona = (int) dataUser.Tables[0].Rows[0]["CODIGO_PERSONA"];
                        persona.nombres = dataUser.Tables[0].Rows[0]["NOMBRES"].ToString();
                        persona.apellidoPaterno = dataUser.Tables[0].Rows[0]["APELLIDO_PATERNO"].ToString();
                        persona.apellidoMaterno = dataUser.Tables[0].Rows[0]["APELLIDO_MATERNO"].ToString();
                        persona.fechaNacimiento = dataUser.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();
                        persona.tieneDiscapacidad = dataUser.Tables[0].Rows[0]["TIENE_DISCAPACIDAD"].ToString();
                        persona.codigoTipoDiscapacidad = (int) dataUser.Tables[0].Rows[0]["CODIGO_TIPO_DISCAPACIDAD"];
                        persona.porcentajeDiscapacidad = (int)dataUser.Tables[0].Rows[0]["PORCENTAJE_DISCAPACIDAD"];
                        persona.codigoPaisNacimiento = (int)dataUser.Tables[0].Rows[0]["CODIGO_PAIS_NACIMIENTO"];
                        persona.codigoProvinciaNacimiento = (int)dataUser.Tables[0].Rows[0]["CODIGO_PROVINCIA_NACIMIENTO"];
                        persona.codigoCiudadNacimiento = (int)dataUser.Tables[0].Rows[0]["CODIGO_CIUDAD_NACIMIENTO"];
                        persona.codigoParroquiaNacimiento = (int)dataUser.Tables[0].Rows[0]["CODIGO_PARROQUIA_NACIMIENTO"];
                        persona.codigoTipoSangre = (int)dataUser.Tables[0].Rows[0]["CODIGO_TIPO_SANGRE"];
                        persona.codigoConyuge = (int) dataUser.Tables[0].Rows[0]["CODIGO_CONYUGE"];
                        persona.codigoEstadoCivil = (int)dataUser.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"];
                        persona.codigoGenero = (int)dataUser.Tables[0].Rows[0]["CODIGO_GENERO"];
                        persona.codigoTipoEtnia = (int)dataUser.Tables[0].Rows[0]["CODIGO_TIPO_ETNIA"];
                        persona.huellaDactilar = dataUser.Tables[0].Rows[0]["HUELLA_DACTILAR"].ToString();
                        persona.esVulnerable = dataUser.Tables[0].Rows[0]["VULNERABLE"].ToString();

                        return persona;*/
                return "";
        
            } else
            {
                log.Error("No encuntra informacion de socio: " + codigoSocio);
                return null;
            }


        } catch (Exception ex)
        {
            log.Error("Exception getPersonaNaturalVimaCoop4 > " + ex.Message);
            return null;
        }
    }

    // Obtiene informacion de Persona Natural
    public RespuestaConsultaPersonaNatural getPersonaNaturalVimaCoop4(int codigoPersona)
    {
        try
        {
            string token, cookie;

            (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
            if (token != "")
            {
                RespuestaConsultaPersonaNatural respuestaConsultaPersonaNatural = (new clsWSVimaCoop()).consultaPersonaNatural("personas/naturales/ObtenerPersonaNatural", token, codigoPersona);
                return respuestaConsultaPersonaNatural;
            }
            else
            {
                log.Error("guardarFoto no genera token");
                return null;
            }

        } catch (Exception ex)
        {
            log.Error("Exception getPersonaNaturalVimaCoop4 > " + ex.Message);
            return null;
        }

    }

    // Obtiene el ID de imagen documentologia
    public string getFotoVimaCoopV4(string codigoPersona)
    {
        string resp = "";

        var connectionDB = DatosConexionBD;
        var datosConexionBD = DatosConexionBD;
        var ps = new clsProcedimientosCommons(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        DataSet ds = ps.CargarDatosSql("SELECT vimacoop.F_NOMBRE_ARCHIVOS_DOCU(" + codigoPersona + ", 'B11_F_PAR11_CLI',3,3) AS foto FROM dual", out sError);

        if (sError.Length == 0)
        {

            var id = ds.Tables[0].Rows[0]["FOTO"].ToString();

            //id = "658614748e10cc6a59d4b177";

            if (id != "")
            {
                var rutaimagen = "documentologia/archivos/" + id;

                string token, cookie;

                (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
                if (token != "")
                {
                    resp = (new clsWSVimaCoop()).ObtenerImagenDocumentologia(rutaimagen, token, cookie);
                }
            }

        }

        return resp;
    }

    // Crea objeto para Actualizar Personas natutales
    public PutPersonaNatural generarPersonaNatural(RespuestaConsultaPersonaNatural respuestaConsultaPersonaNatural, ConsultaRegCivil datosConsulta)
    {
        PutPersonaNatural putPersonaNatural = new PutPersonaNatural();

        putPersonaNatural.codigoPersona = respuestaConsultaPersonaNatural.resultado.codigoPersona;
        putPersonaNatural.nombres = respuestaConsultaPersonaNatural.resultado.nombres;
        putPersonaNatural.apellidoPaterno = respuestaConsultaPersonaNatural.resultado.apellidoPaterno;
        putPersonaNatural.apellidoMaterno = respuestaConsultaPersonaNatural.resultado.apellidoMaterno;
        putPersonaNatural.fechaNacimiento = respuestaConsultaPersonaNatural.resultado.fechaNacimiento;
        putPersonaNatural.tieneDiscapacidad = respuestaConsultaPersonaNatural.resultado.tieneDiscapacidad;
        putPersonaNatural.esVulnerable = respuestaConsultaPersonaNatural.resultado.esVulnerable;
        putPersonaNatural.codigoTipoDiscapacidad = respuestaConsultaPersonaNatural.resultado.codigoTipoDiscapacidad;
        putPersonaNatural.porcentajeDiscapacidad = respuestaConsultaPersonaNatural.resultado.porcentajeDiscapacidad;
        putPersonaNatural.numeroCarnetConadis = respuestaConsultaPersonaNatural.resultado.numeroCarnetConadis;
        putPersonaNatural.codigoPaisNacimiento = respuestaConsultaPersonaNatural.resultado.codigoPaisNacimiento;
        putPersonaNatural.codigoProvinciaNacimiento = respuestaConsultaPersonaNatural.resultado.codigoProvinciaNacimiento.ToString();
        putPersonaNatural.codigoCiudadNacimiento = respuestaConsultaPersonaNatural.resultado.codigoCiudadNacimiento.ToString();
        putPersonaNatural.codigoParroquiaNacimiento = respuestaConsultaPersonaNatural.resultado.codigoParroquiaNacimiento.ToString();
        putPersonaNatural.codigoNacionalidadAdicional = respuestaConsultaPersonaNatural.resultado.codigoNacionalidadAdicional;
        putPersonaNatural.codigoTipoSangre = respuestaConsultaPersonaNatural.resultado.codigoTipoSangre;
        putPersonaNatural.codigoConyuge = respuestaConsultaPersonaNatural.resultado.codigoConyuge;
        putPersonaNatural.codigoEstadoCivil = respuestaConsultaPersonaNatural.resultado.codigoEstadoCivil;
        putPersonaNatural.codigoGenero = respuestaConsultaPersonaNatural.resultado.codigoGenero;
        putPersonaNatural.codigoProfesion = respuestaConsultaPersonaNatural.resultado.codigoProfesion;
        putPersonaNatural.codigoTipoEtnia = respuestaConsultaPersonaNatural.resultado.codigoTipoEtnia;
        putPersonaNatural.codigoNivelInstruccion = respuestaConsultaPersonaNatural.resultado.codigoNivelInstruccion;
        putPersonaNatural.huellaDactilar = respuestaConsultaPersonaNatural.resultado.huellaDactilar;
        putPersonaNatural.nivelDeRiesgoInicial = respuestaConsultaPersonaNatural.resultado.nivelDeRiesgoInicial;
        putPersonaNatural.nivelDeRiesgoMensual = respuestaConsultaPersonaNatural.resultado.nivelDeRiesgoMensual;
        
        LugarNacimiento lugarNacimiento = new LugarNacimiento();
        lugarNacimiento.codigoPais = respuestaConsultaPersonaNatural.resultado.codigoPaisNacimiento;
        lugarNacimiento.codigoProvincia = respuestaConsultaPersonaNatural.resultado.codigoProvinciaNacimiento.ToString();
        lugarNacimiento.codigoCiudad = respuestaConsultaPersonaNatural.resultado.codigoCiudadNacimiento.ToString();
        lugarNacimiento.codigoParroquia = respuestaConsultaPersonaNatural.resultado.codigoParroquiaNacimiento.ToString();

        putPersonaNatural.lugarNacimiento = lugarNacimiento;

        ConsultaRegistroCivil consultaRegistroCivil = new ConsultaRegistroCivil();
        consultaRegistroCivil.calle = datosConsulta.Calle;
        consultaRegistroCivil.codigoError = "0";
        consultaRegistroCivil.condicionCedulado = datosConsulta.CondicionCedulado;
        consultaRegistroCivil.conyuge = datosConsulta.Conyuge;
        consultaRegistroCivil.domicilio = datosConsulta.Domicilio;
        consultaRegistroCivil.error = "";
        consultaRegistroCivil.estadoCivil = datosConsulta.EstadoCivil;
        consultaRegistroCivil.fechaCedulacion = datosConsulta.FechaCedulacion;
        consultaRegistroCivil.fechaFallecimiento = datosConsulta.FechaFallecimiento;
        consultaRegistroCivil.fechaMatrimonio = datosConsulta.FechaMatrimonio;
        consultaRegistroCivil.fechaNacimiento = datosConsulta.FechaNacimiento;
        consultaRegistroCivil.instruccion = datosConsulta.Instruccion;
        consultaRegistroCivil.lugarNacimiento = datosConsulta.LugarNac;
        consultaRegistroCivil.nui = datosConsulta.NUI;
        consultaRegistroCivil.nacionalidad = datosConsulta.Nacionalidad;
        consultaRegistroCivil.nombre = datosConsulta.Nombre;
        consultaRegistroCivil.nombrePadre = datosConsulta.NombrePadre;
        consultaRegistroCivil.nombreMadre = datosConsulta.NombreMadre;
        consultaRegistroCivil.numeroCasa = datosConsulta.NumeroCasa;
        consultaRegistroCivil.profesion = datosConsulta.Profesion;
        consultaRegistroCivil.sexo = datosConsulta.Sexo;

        putPersonaNatural.consultaRegistroCivil = consultaRegistroCivil;

        return putPersonaNatural;
    }

    // Guarda Fotos
    public void guardarFoto(byte[] foto, int codigoPersona)
    {
        if (foto == null)
        {
            return;
        }
        try
        {
            string token, cookie;

            (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
            if (token != "")
            {
                RespuestaArchivos respFoto = (new clsWSVimaCoop()).guardarImagenDocumentologia("documentologia/Archivos", token, foto);
                log.Warn("guardarFoto > RespuestaArchivos " + respFoto.ToString());
                if (respFoto.codigo == "0")
                {
                    Documentos docFoto = new Documentos();
                    docFoto.codigoComponente = 1;
                    docFoto.codigoGrupo = 35;
                    docFoto.codigoTipoDocumento = 174;
                    docFoto.codigoPersona = codigoPersona;
                    docFoto.numeroDocumento = 0;
                    docFoto.idDocumento = respFoto.resultado.idFile;
                    docFoto.tipoArchivo = "I";
                    docFoto.nombreArchivo = "FirmaSocio" + codigoPersona;
                    docFoto.nombreArchivo = "FirmaSocio" + codigoPersona;
                    docFoto.observaciones = "Imagen consultada por APP";
                    docFoto.numeroDocumento = 0;
                    actulizarBaseDatosDocumento(docFoto);
                }
            } else
            {
                log.Error("guardarFoto no genera token");
            }
        }
        catch (Exception ex)
        {
            log.Error("Exception guardarFoto > " + ex.Message);
        }
    }

    // Guarda Firma
    public void guardarFirma(byte[] firma, int codigoPersona)
    {
        if (firma == null)
        {
            return;
        }
        try
        {
            string token, cookie;

            (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
            if (token != "")
            {
                RespuestaArchivos respFirma = (new clsWSVimaCoop()).guardarImagenDocumentologia("documentologia/Archivos", token, firma);
                log.Warn("guardarFirma > RespuestaArchivos " + respFirma.ToString());
                if (respFirma.codigo == "0")
                {
                    Documentos docFirma = new Documentos();
                    docFirma.codigoComponente = 1;
                    docFirma.codigoGrupo = 35;
                    docFirma.codigoTipoDocumento = 174;
                    docFirma.codigoPersona = codigoPersona;
                    docFirma.numeroDocumento = 0;
                    docFirma.idDocumento = respFirma.resultado.idFile;
                    docFirma.tipoArchivo = "I";
                    docFirma.nombreArchivo = "FirmaSocio"+codigoPersona;
                    docFirma.nombreArchivo = "FirmaSocio" + codigoPersona; //fecha
                    docFirma.observaciones = "Imagen consultada por APP"; //fecha
                    docFirma.numeroDocumento = 0;
                    actulizarBaseDatosDocumento(docFirma);
                }
            }
            else
            {
                log.Warn("guardarFirma > no genera token");
                
            }
        }
        catch (Exception ex)
        {
            log.Error("Exception guardarFirma > " + ex.Message);
        }
    }

    public bool actualizarPersonaNatural(PutPersonaNatural putPersonaNatural)
    {
        try
        {
            string token, cookie;

            (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
            if (token != "")
            {
                RespuestaActualizaPersonasNaturales resp = (new clsWSVimaCoop()).actualizaPersonaNatural("personas/naturales", token, putPersonaNatural);
                log.Info("actualizarPersonaNatural> Socio: " + putPersonaNatural.codigoPersona + " RESP >  " + resp.ToString());
                if (resp.codigo == "0")
                {
                    return true;
                }
                return false;
            }
            else
            {
                log.Error("actualizarPersonaNatural no genera token");
                return false;
            }
        }
        catch (Exception ex)
        {
            log.Error("Exception actualizarPersonaNatural > " + ex.Message);
            return false;
        }
    }

    public bool actulizarBaseDatosDocumento(Documentos documento)
    {
        try
        {
            string token, cookie;

            (new clsWSVimaCoop()).ObtenerToken("Autenticacion/iniciar-sesion", out token, out cookie);
            if (token != "")
            {
                RespuestaDocumentos resp = (new clsWSVimaCoop()).actualizaDocumentologia("documentologia/documentos", token, documento);
                log.Info("actulizarBaseDatosDocumento > RESP " + resp);
            }
            else
            {
                log.Error("actualizarPersonaNatural no genera token");
            }
        }
        catch (Exception ex)
        {
            log.Error("Exception actualizarPersonaNatural > " + ex.Message);

        }
        return false;
    }

}