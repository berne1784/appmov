using CapaModelo;
using CapaDeDatosCommons;
using System.Data;
using System;

/// <summary>
/// Descripcion: Matriculacion de dispositivos que permitira tener una sesion.
/// Fecha creacion: 06/03/2023
/// Fecha modificacion: 06/03/2023
/// </summary>
public class RecursoMatriculacionDispositivo : RecursosBaseService
{
    private readonly int numeroSesionesPermitidas = 1;
    private clsRespuestasJSON respuesta = new clsRespuestasJSON();
    public RecursoMatriculacionDispositivo() { }

    /**
     * Guarda los dispositivos en caso de no existir los guarda
     **/
    public clsRespuestasJSON SetDispositivo(RegistroDispositivo registroDispositivo)
    {
        // Busqueda de dispositivos matriculados por usuario
        var connectionDB = DatosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        DataSet registrosDispositivoUser = ps.CargarDatosSql("SELECT * FROM COOPCREA.CONF_MATRICULACION_DISPOSITIVO WHERE USUARIO = '" + registroDispositivo.usuario.ToString() + "' AND ESTADO = 'A' ORDER BY ID_SESION_MATRICULACION ASC", out sError);

        if (sError.Length == 0)
        {
            if (registrosDispositivoUser.Tables[0].Rows.Count < numeroSesionesPermitidas)
            {
                // Registro de Dispositivo
                Boolean respuestaMatricularDisp = RegistrarDispositivo(registroDispositivo);

                if (respuestaMatricularDisp && sError.Length == 0)
                {
                    SetRegistroRespuesta("0", sError, "Registro de dispositivo exitoso");

                } else
                {
                    SetRegistroRespuesta("1", sError, "Error al registrar el dispositivo");
                }
            }
            else
            {
                // Se valida el UUID con los registros que se encuentren activos
                bool dispositivoValido = ValidacionUuid(registrosDispositivoUser, registroDispositivo.uuidDispositivo);
                if (dispositivoValido)
                {
                    SetRegistroRespuesta("0", sError, "Su dispositivo ha sido validado");
                } else
                {
                    // Validar si es nuevo Loguin
                    if (bool.Parse(registroDispositivo.login))
                    {
                        // Caducar registro e ingresar nuevo dispositivo
                        Boolean registroLogin = MatriculacionLogin(registrosDispositivoUser.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), 
                            registrosDispositivoUser.Tables[0].Rows[0]["UUID_DISPOSITIVO"].ToString(), registroDispositivo);
                        if (registroLogin)
                        {
                            SetRegistroRespuesta("0", sError, "Registro de dispositivo exitoso");
                        } else
                        {
                            SetRegistroRespuesta("1", sError, "Error al registrar el dispositivo");
                        }

                    } else
                    {
                        SetRegistroRespuesta("2", sError, "Usted se encuentra registrado con el dispositivo: " + 
                            registrosDispositivoUser.Tables[0].Rows[0]["MODELO_DISPOSITIVO"].ToString());
                    }
                }
                
            }
        }
        else
        {
            SetRegistroRespuesta("3", "sPVError: " + sError + "sPVError: " + sPVError, "Error en la consulta de Registro de Dispositivo");
        }
        return respuesta;
    }

    /**
     * Caduca el dispositivo matriculado y registra el nuevo en caso de ser un login nuevo.
     **/
    public bool MatriculacionLogin(string caducarUser, string caducarUuid, RegistroDispositivo registroDispositivo)
    {
        bool registro = false;
        try
        {
            var datosConexionBD = DatosConexionBD;
            var s = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean caducar = s.CaducarDispositivo(caducarUser, caducarUuid, out sError);
            if (caducar)
            {
                Boolean respuestaMatricularDisp = RegistrarDispositivo(registroDispositivo);
                if (respuestaMatricularDisp)
                {
                    return true;
                } else
                {
                    return registro;
                }
            } else
            {
                return registro;
            }

        } catch (Exception e)
        {
            return registro;
        }
    }

    /**
     * Registrar el dispositivo nuevo en la BD.
     **/
    public bool RegistrarDispositivo(RegistroDispositivo registroDispositivo)
    {
        var datosConexionBD = DatosConexionBD;
        var s = new clsProcedimientosConfiguraciones(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        return s.MatricularDispositivo(registroDispositivo.usuario, registroDispositivo.codigoSocio, 
            registroDispositivo.uuidDispositivo, registroDispositivo.estado, registroDispositivo.plataforma, 
            registroDispositivo.modeloDispositivo, registroDispositivo.ipDispositivo, registroDispositivo.latitud, 
            registroDispositivo.longitud, registroDispositivo.observaciones, out sError);
    }


    /**
     * Compara los UUID de la base con el enviado en la peticion
     **/
    public bool ValidacionUuid(DataSet registrosDispositivoUser, string uuidUser)
    {
        for (int i = 0; i < registrosDispositivoUser.Tables[0].Rows.Count; i++)
        {
            if (registrosDispositivoUser.Tables[0].Rows[i]["UUID_DISPOSITIVO"].ToString() == uuidUser)
            {
                return true;
            }
        }
        return false;
    }

    /**
     * Setea los valores de la respuesta
     **/
    public void SetRegistroRespuesta(string codigoError, string tipoError, string descripcionError){
        respuesta.CodigoError = codigoError;
        respuesta.TipoError = tipoError;
        respuesta.DescripcionError = descripcionError;
    }

}