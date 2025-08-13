using CapaDatos;

public class RecursosBaseService
{
    protected string sMensajeUsuario, sPVError, sError, sMensajeError;
    private string[] _datosConexionBD;
    public RecursosBaseService()
    {
        _datosConexionBD = new string[3];
    }    
    public string[] DatosConexionBD 
    { 
        get
        {
            /*
             * datosConexionBD[0] --> sUsuario
             * datosConexionBD[1] --> sContrasena
             * datosConexionBD[2] --> sServer
             */
            clsVariablesConexion.VariablesConexion(out _datosConexionBD[0], out _datosConexionBD[1], out _datosConexionBD[2]);
            return _datosConexionBD;
        }
    }
}