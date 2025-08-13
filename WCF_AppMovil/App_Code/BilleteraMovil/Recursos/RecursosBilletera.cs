using CapaConsultas;
using CapaDatos;
using CapaModelo;
using CapaProductosSmart;
using CapaSeguridades;
using CapaTransferencias;
using System;
using System.Collections.Generic;
using CapaDeDatosBilletera;

/// <summary>
/// Descripción breve de RecursosSmart
/// </summary>
public class RecursosBilletera : RecursosBaseService
{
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

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsRespuestasJSON<List<MovimientosBilleteraMovil>> consultaMovimientosBIlletera(string codigoEmpresa, string codigoMoneda, string tipoCliente, string codigoProducto,
                                                                            string numeroCuenta, string fechaInicio, string fechaFin)
    {
        clsRespuestasJSON<List<MovimientosBilleteraMovil>> respuesta = new clsRespuestasJSON<List<MovimientosBilleteraMovil>>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        
        string sPVError, sError;

        try
        {

            var datosConexionBD = DatosConexionBD;
            
            clsBilleteraMovil billetera = new clsBilleteraMovil(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            
            List<MovimientosBilleteraMovil> movimientos = billetera.getMovimientosBilletera(codigoEmpresa, codigoMoneda, tipoCliente, codigoProducto, numeroCuenta, fechaInicio, fechaFin, out sPVError, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                sMensajeError = "[sError] No se pudieron obtener los movimientos de billtera móvil. Por favor comunicarse con un asesor.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = numeroCuenta,
                    Forma = "MOVIMIENTOS BILLETERA NUMERO CUENTA",
                    Mensaje = sMensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
                if (sPVError.Length > 0)
                    sMensajeError = sPVError;
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.DescripcionError = sMensajeError;
                return respuesta;
            }
            respuesta.sPayload = movimientos;
            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "[sError] No se pudieron obtener los movimientos de billtera móvil. Por favor comunicarse con un asesor.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = numeroCuenta,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = "MOVIMIENTOS BILLETERA NUMERO CUENTA",
            });

            respuesta.sRespuesta.CodigoError = "1";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }
    }




}