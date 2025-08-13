using CapaDatos;
using CapaModelo;
using CapaProductosSmart;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de LogError
/// </summary>
public static class LogError
{
	private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
	const string FORMA_OPCION_LOG = "ERROR WS GENERAL";
	//***************************Conexion************************************    
	static string[] datosConexionBD = new string[3];
	public static void Conexion()
	{
		/*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
		clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
	}
	public static clsRespuestasJSON LogException(ExceptionParams ex)
	{
		clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

		StackTrace st = new StackTrace(ex.Ex, true);
		StackFrame frame = st.GetFrame(st.FrameCount - 1);

		string fileName = frame.GetFileName();
		string nombreMetodo = frame.GetMethod().DeclaringType.Name;
		int linea = frame.GetFileLineNumber();
		int columna = frame.GetFileColumnNumber();
		int codigo = frame.GetHashCode();

		string descripcionError = "" + ex.Mensaje + "<br>" +
										  "Mensaje de Error: " + ex.Ex.Message + "<br>" +
										  "Numero Linea: " + linea + "<br>" +
										  "Nombre Metodo: " + nombreMetodo + "<br>" +
										  "Nombre del Archivo: " + fileName;

		sRespuesta.CodigoError = "3";
		sRespuesta.TipoError = "ERROR WEB SERVICES";
		sRespuesta.DescripcionError = ex.Mensaje;

		string sPVError, sError;

		Conexion();
		var procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
		procFondSmart.GuardarErrorFondoSmart(ex.CodigoSocio.ToString(), ex.Forma, descripcionError, ex.Mensaje, ex.IdDispositivo, ex.Plataforma, out sPVError, out sError);

		return sRespuesta;
	}

	public static clsRespuestasJSON LogMessage(ErrorParams err)
	{
		clsRespuestasJSON sRespuesta = new clsRespuestasJSON
		{
			CodigoError = "3",
			TipoError = "ERROR WEB SERVICES",
			DescripcionError = err.Error//err.Mensaje
		};

		string sPVError, sError;

		Conexion();
		var procFondSmart = new clsFondoSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
		procFondSmart.GuardarErrorFondoSmart(err.CodigoSocio.ToString(), err.Forma, err.Error, err.Mensaje, err.IdDispositivo, err.Plataforma, out sPVError, out sError);

		return sRespuesta;
	}

	public static void LogFile(ExceptionParams ex)
	{
		StackTrace st = new StackTrace(ex.Ex, true);
		StackFrame frame = st.GetFrame(st.FrameCount - 1);

		string fileName = frame.GetFileName();
		string nombreMetodo = frame.GetMethod().DeclaringType.Name;
		int linea = frame.GetFileLineNumber();
		int columna = frame.GetFileColumnNumber();
		int codigo = frame.GetHashCode();

		string descripcionError = "" + ex.Mensaje + "<br>" +
										  "Mensaje de Error: " + ex.Ex + "<br>" +
										  "Numero Linea: " + linea + "<br>" +
										  "Nombre Metodo: " + nombreMetodo + "<br>" +
										  "Nombre del Archivo: " + fileName;

		if (ex.Params == null)
		{
			ex.Params = "";
		}

		logger.Info("|SOCIO: " + ex.CodigoSocio + " |FORMA: " + ex.Forma + " |DESC.ERROR: " + descripcionError + "|MENSAJE: " + ex.Mensaje + "|Dispositivo: " + ex.IdDispositivo + "|Params: " + ex.Params + "|Plataforma: " + ex.Plataforma + "|\n\n\n");
	}

	public static void LogFile(ErrorParams err)
	{
		if(err.Params == null)
        {
			err.Params = "";
        }
		logger.Info("|SOCIO: " + err.CodigoSocio + " |FORMA: " + err.Forma + " |DESC.ERROR: " + err.Error + "|MENSAJE: " + err.Mensaje + "|Dispositivo: " + err.IdDispositivo + "|Params: " + err.Params + "|Plataforma: " + err.Plataforma + "|\n\n\n");
	}

	public static void LogFile(Exception ex)
	{
		if (ex != null)
		{
			logger.Error("CODE: " + ex.HResult.ToString() + " |DESC.ERROR: " + ex.Source + "|MENSAJE: " + ex.Message + "|PILA:" + ex.StackTrace + "|\n\n\n");
		}
	}

}