using CapaDeDatosVimaCoopV4;
using CapaWebServicesREGCIVIL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Web;

/// <summary>
/// Summary description for RecursosRegistroCivil
/// </summary>
public class RecursosRegistroCivil : RecursosBaseService
{
    public RecursosRegistroCivil()
        : base()
    { }

    public bool EsPersonaIngresada(string cedula)
    {
        string sExiste = "", sMensaje = "";

        try
        {
            var datosConexionBD = DatosConexionBD;
            var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            regCivil.ConsultaDatos(cedula, out sExiste, out sMensaje, out sPVError, out sError);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: EXISTENCIA PERSONA BD REG CIVIL",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: EXISTENCIA PERSONA BD REG CIVIL");
        }

        if (!string.IsNullOrEmpty(sError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sError : Ha ocurrido un problema al validar cedula.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sError : Ha ocurrido un problema al validar la cedula.");
        }

        if (!string.IsNullOrEmpty(sPVError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = sPVError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sPVError
            });
            throw new Exception(sPVError);
        }

        return sExiste == "S";
    }

    /// <summary>
    /// Retorna los datos consultados del registro civil
    /// </summary>
    /// <param name="cedula"></param>
    /// <returns>Si hay error, lanza una excepcion. Si hay datos, retorna el objeto con los datos. Si no hay datos retorna null</returns>
    public PersonaRegCivil ObtenerDatosConsultados(string cedula)
    {
        DataSet ds = null;
        PersonaRegCivil persona = null;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ds = regCivil.CargarDatosRegistroCivilV2(cedula, out sPVError, out sError);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: RECUPERAR DATOS CONSULTADOS REG.CIVIL",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: RECUPERAR DATOS CONSULTADOS REG.CIVIL");
        }

        if (!string.IsNullOrEmpty(sError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sError : Ha ocurrido un problema al obtener datos consultados REG.CIVIL.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sError : Ha ocurrido un problema al obtener datos consultados REG.CIVIL.");
        }

        if (!string.IsNullOrEmpty(sPVError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = sPVError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sPVError
            });
            throw new Exception(sPVError);
        }

        if (ds.Tables[0].Rows.Count == 0)
        {
            return persona;
        }

        DateTime fechaNac = new DateTime();
        try
        {
            string fecha = ds.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();
            var date = Convert.ToDateTime(fecha);
            fechaNac = new DateTime(date.Year, date.Month, date.Day);
        }
        catch { }

        int tipoEdad = 0;
        try
        {
            tipoEdad = int.Parse(ds.Tables[0].Rows[0]["TIPO_EDAD"].ToString());
        }
        catch { }

        int codigoInstruc = 0;
        try
        {
            codigoInstruc = int.Parse(ds.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString());
        }
        catch { }

        int codigoProfesion = 0;
        try
        {
            codigoProfesion = int.Parse(ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString());
        }
        catch { }

        int codigoEstadoCivil = 0;
        try
        {
            codigoEstadoCivil = int.Parse(ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString());
        }
        catch { }

        persona = new PersonaRegCivil
        {
            ApellidoPat = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString(),
            ApellidoMat = ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString(),
            Nombre1 = ds.Tables[0].Rows[0]["NOMBRE1"].ToString(),
            Nombre2 = ds.Tables[0].Rows[0]["NOMBRE2"].ToString(),
            CodigoLugarNac = ds.Tables[0].Rows[0]["CODIGO_LUGAR_NACI"].ToString(),
            FechaNac = fechaNac,
            TipoEdad = tipoEdad,
            CodigoInstruccion = codigoInstruc,
            CodigoProfesion = codigoProfesion,
            Genero = ds.Tables[0].Rows[0]["GENERO"].ToString(),
            CodigoEstadoCivil = codigoEstadoCivil,
            CodigoDomicilio = ds.Tables[0].Rows[0]["CODIGO_DOMICILIO"].ToString(),
            Calle = ds.Tables[0].Rows[0]["CALLE"].ToString(),
            NumeroCasa = ds.Tables[0].Rows[0]["NUMERO_CASA"].ToString()
        };

        return persona;
    }

    public CredencialesWS ObtenerCredencialesConsumo()
    {
        DataSet ds = null;
        CredencialesWS credenciales = null;

        try
        {
            var datosConexionBD = DatosConexionBD;
            var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            ds = regCivil.DatosAccesoWebservices(out sPVError, out sError);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Credenciales Web Service Reg.Civil",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: Credenciales Web Service Reg.Civil");
        }

        if (!string.IsNullOrEmpty(sError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sError : Ha ocurrido un problema al obtener credenciales REG.CIVIL.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sError : Ha ocurrido un problema al obtener credenciales REG.CIVIL.");
        }

        if (!string.IsNullOrEmpty(sPVError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = sPVError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sPVError
            });
            throw new Exception(sPVError);
        }

        if (ds.Tables[0].Rows.Count == 0)
        {
            throw new Exception("No se pudo obtener las credenciales para web service Registro Civil.");
        }

        credenciales = new CredencialesWS
        {
            CodigoInstitucion = ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
            CodigoAgencia = ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
            Usuario = ds.Tables[0].Rows[0]["USUARIO"].ToString(),
            Clave = ds.Tables[0].Rows[0]["CONTRASENA"].ToString()
        };

        return credenciales;
    }

    public ConsultaRegCivil ConsultarRegistroCivil(CredencialesWS credenciales, string cedula)
    {
        if (credenciales == null)
        {
            throw new Exception("Las credenciales del web service reg. civil no pueden estar vacias.");
        }

        ConsultaRegCivil consulta = null;
        clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();

        string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                               sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                               sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

        byte[] sFirma, sFotografia;

        try
        {
            ClaseRegistroCIVIL.BusquedaPorCedula(credenciales.CodigoInstitucion,
                                                credenciales.CodigoAgencia,
                                                credenciales.Usuario,
                                                credenciales.Clave, cedula,

                                                out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Error al consumir Web Service Reg.Civil",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: Error al consumir Web Service Reg.Civil");
        }

        if (!string.IsNullOrEmpty(sErrorCapa))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sErrorCapa : Ha ocurrido un problema al consumir web service reg. civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sErrorCapa
            });
            throw new Exception("sErrorCapa : Ha ocurrido un problema al consumir web service reg. civil.");
        }

        if (sCodigoError != "000")
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sCodigoError : Ha ocurrido un problema al consumir web service reg. civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sCodigoError : Ha ocurrido un problema al consumir web service reg. civil.");
        }

        consulta = new ConsultaRegCivil
        {
            Calle = sCalle,
            CondicionCedulado = sCondicionCedulado,
            Conyuge = sConyuge,
            Domicilio = sDomicilio,
            EstadoCivil = sEstadoCivil,
            FechaCedulacion = sFechaCedulacion,
            FechaFallecimiento = sFechaFallecimiento,
            FechaMatrimonio = sFechaMatrimonio,
            FechaNacimiento = sFechaNacimiento,
            Firma = sFirma,
            Foto = sFotografia,
            Instruccion = sInstruccion,
            LugarNac = sLugarNacimiento,
            NUI = sNUI_Out,
            Nacionalidad = sNacionalidad,
            Nombre = sNombre,
            NombreMadre = sNombreMadre,
            NombrePadre = sNombrePadre,
            NumeroCasa = sNumeroCasa,
            Profesion = sProfesion,
            Sexo = sSexo
        };

        return consulta;
    }

    public ConsultaRegCivil ConsultarRegistroCivilCompleto(CredencialesWS credenciales, string cedula, string codigoDactilar)
    {
        if (credenciales == null)
        {
            throw new Exception("Las credenciales del web service reg. civil no pueden estar vacias.");
        }

        ConsultaRegCivil consulta = null;
        clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();

        string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                               sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                               sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

        byte[] sFirma, sFotografia;

        try
        {
            ClaseRegistroCIVIL.BusquedaPorNUIIndividual(credenciales.CodigoInstitucion,
                                                credenciales.CodigoAgencia,
                                                credenciales.Usuario,
                                                credenciales.Clave, cedula,
                                                codigoDactilar,
                                                out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Error al consumir Web Service Reg.Civil",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: Error al consumir Web Service Reg.Civil");
        }

        if (!string.IsNullOrEmpty(sErrorCapa))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sErrorCapa : Ha ocurrido un problema al consumir web service reg. civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sErrorCapa
            });
            throw new Exception("sErrorCapa : Ha ocurrido un problema al consumir web service reg. civil.");
        }

        if (sCodigoError != "000")
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sCodigoError : Ha ocurrido un problema al consumir web service reg. civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sCodigoError : Ha ocurrido un problema al consumir web service reg. civil.");
        }

        consulta = new ConsultaRegCivil
        {
            Calle = sCalle,
            CondicionCedulado = sCondicionCedulado,
            Conyuge = sConyuge,
            Domicilio = sDomicilio,
            EstadoCivil = sEstadoCivil,
            FechaCedulacion = sFechaCedulacion,
            FechaFallecimiento = sFechaFallecimiento,
            FechaMatrimonio = sFechaMatrimonio,
            FechaNacimiento = sFechaNacimiento,
            Firma = sFirma,
            Foto = sFotografia,
            Instruccion = sInstruccion,
            LugarNac = sLugarNacimiento,
            NUI = sNUI_Out,
            Nacionalidad = sNacionalidad,
            Nombre = sNombre,
            NombreMadre = sNombreMadre,
            NombrePadre = sNombrePadre,
            NumeroCasa = sNumeroCasa,
            Profesion = sProfesion,
            Sexo = sSexo
        };

        return consulta;
    }

    // Ya no se utiliza por cambio de modulo personas
    public void RegistrarDatosConsulta(ConsultaRegCivil datosConsulta, string cedula)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            regCivil.GuardarDatosRegistroCivil("3", "1",
                cedula, "", datosConsulta.Nombre, datosConsulta.LugarNac, datosConsulta.FechaNacimiento, datosConsulta.FechaCedulacion,
                datosConsulta.FechaFallecimiento, datosConsulta.FechaMatrimonio, datosConsulta.Instruccion, datosConsulta.Profesion, datosConsulta.Sexo, datosConsulta.EstadoCivil, datosConsulta.Nacionalidad, datosConsulta.Domicilio,
                datosConsulta.Calle, datosConsulta.NumeroCasa, datosConsulta.CondicionCedulado, datosConsulta.Conyuge, datosConsulta.NombreMadre, datosConsulta.NombrePadre, datosConsulta.Firma, datosConsulta.Foto,
                out sPVError, out sError);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: Error al registrar datos de consulta registro civil.");
        }

        if (!string.IsNullOrEmpty(sError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sError : Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sError : Error al registrar datos de consulta registro civil.");
        }

        if (!string.IsNullOrEmpty(sPVError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = sPVError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sPVError
            });
            throw new Exception(sPVError);
        }
    }

    // Genear el V2 para Vima4
    public void RegistrarDatosConsulta(ConsultaRegCivil datosConsulta, string cedula, string codigoDactilar)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            regCivil.GuardarDatosRegistroCivil("3", "1",
                cedula, "", datosConsulta.Nombre, datosConsulta.LugarNac, datosConsulta.FechaNacimiento, datosConsulta.FechaCedulacion,
                datosConsulta.FechaFallecimiento, datosConsulta.FechaMatrimonio, datosConsulta.Instruccion, datosConsulta.Profesion, datosConsulta.Sexo, datosConsulta.EstadoCivil, datosConsulta.Nacionalidad, datosConsulta.Domicilio,
                datosConsulta.Calle, datosConsulta.NumeroCasa, datosConsulta.CondicionCedulado, datosConsulta.Conyuge, datosConsulta.NombreMadre, datosConsulta.NombrePadre, datosConsulta.Firma, datosConsulta.Foto,
                out sPVError, out sError);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: Error al registrar datos de consulta registro civil.");
        }

        if (!string.IsNullOrEmpty(sError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sError : Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sError : Error al registrar datos de consulta registro civil.");
        }

        if (!string.IsNullOrEmpty(sPVError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = sPVError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sPVError
            });
            throw new Exception(sPVError);
        }
    }

    // Generar el V2 para Vima4
    public void ActualizaDatosConsulta(ConsultaRegCivil datosConsulta, string cedula, string codigoDactilar)
    {
        try
        {
            var datosConexionBD = DatosConexionBD;
            var regCivil = new clsRegistroCivilProcedimientos(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            regCivil.ActualizaDatosRegistroCivil("3", "1",
                cedula, codigoDactilar, datosConsulta.Nombre, datosConsulta.LugarNac, datosConsulta.FechaNacimiento, datosConsulta.FechaCedulacion,
                datosConsulta.FechaFallecimiento, datosConsulta.FechaMatrimonio, datosConsulta.Instruccion, datosConsulta.Profesion, datosConsulta.Sexo, datosConsulta.EstadoCivil, datosConsulta.Nacionalidad, datosConsulta.Domicilio,
                datosConsulta.Calle, datosConsulta.NumeroCasa, datosConsulta.CondicionCedulado, datosConsulta.Conyuge, datosConsulta.NombreMadre, datosConsulta.NombrePadre, datosConsulta.Firma, datosConsulta.Foto,
                out sPVError, out sError);
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            throw new Exception("Excepcion: Error al registrar datos de consulta registro civil.");
        }

        if (!string.IsNullOrEmpty(sError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = "sError : Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });
            throw new Exception("sError : Error al registrar datos de consulta registro civil.");
        }

        if (!string.IsNullOrEmpty(sPVError))
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "WS_REGCIVIL",
                Mensaje = sPVError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sPVError
            });
            throw new Exception(sPVError);
        }
    }

    //Personas VimaV4
    public void RegistraConsultaRegCivilPersonas(ConsultaRegCivil datosConsulta, string codigoPersona)
    {
        try
        {
            int codigoSocio = int.Parse(codigoPersona);

            // Recursos para procesar
            RecursosImagenesRegistroCivil recursosImagenesRegistro = new RecursosImagenesRegistroCivil();

            // Obtener informacion de Socio
            RespuestaConsultaPersonaNatural respuestaConsultaPersonaNatural = recursosImagenesRegistro.getPersonaNaturalVimaCoop4(codigoSocio);

            if (respuestaConsultaPersonaNatural != null && respuestaConsultaPersonaNatural.codigo == "0")
            {

                PutPersonaNatural putPersonaNatural = recursosImagenesRegistro.generarPersonaNatural(respuestaConsultaPersonaNatural, datosConsulta);

                // Actualizar en el oracle Personas /api/naturales
                bool respAc = recursosImagenesRegistro.actualizarPersonaNatural(putPersonaNatural);

                if (respAc)
                {
                    // guardar firma
                    recursosImagenesRegistro.guardarFirma(datosConsulta.Firma, codigoSocio);

                    // guradar foto
                    recursosImagenesRegistro.guardarFoto(datosConsulta.Foto, codigoSocio);
                }

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RegistraConsultaRegCivilPersonas",
                    Mensaje = "RESP actualizarPersonaNatural > " +respAc.ToString(),
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = "INFO - Actualiza tabla personas naturales  > " + codigoPersona
                });

            } else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RegistraConsultaRegCivilPersonas",
                    Mensaje = "No se obtiene consulta de persona natural para socio: " + codigoPersona,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = "DATA NOT_FOUND"
                });
            }

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = "Excepcion: Error al registrar datos de consulta registro civil.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });
        }

    }
}
