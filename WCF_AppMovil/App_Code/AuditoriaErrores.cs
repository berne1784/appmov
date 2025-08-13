using CapaDatos;
using CapaProductosSmart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de AuditoriaErrores
/// </summary>
public static class AuditoriaErrores
{
    //***************************Conexion************************************    
    static string[] datosConexionBD = new string[3];
    private static void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public static class FormasSMART
    {
        public const string NUEVO_DPF = "NuevoDpfSmartPage";
        public const string CONSULTA_DOCS = "DocsDpfSmartPage";
        public const string AHORRO_SMART = "AperturaAhorroMovilPage";
    }
    public static void GrabarMensajeErrorDPF(string sCodigoSocio, string sForma, string sDescripcionError, string sMensajeError, string sDispositivo,
            string sPlataforma)
    {
        try
        {
            string sPVError, sError;

            Conexion();
            clsDPFSmart smart = new clsDPFSmart(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            smart.GrabarMensajesErrorDPF(sCodigoSocio, sForma, sDescripcionError, sMensajeError, sDispositivo, sPlataforma, out sPVError, out sError);

        }
        catch { }
    }
}