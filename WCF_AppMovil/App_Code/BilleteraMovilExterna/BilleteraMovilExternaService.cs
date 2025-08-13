using CapaDatos;
using CapaDeDatosBilletera;
using CapaDeDatosWSMunicipioCuenca;
using CapaModelo;
using CapaSeguridades;
using CapaTransferencias;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Web.Script.Serialization;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "EncuestasService" en el código, en svc y en el archivo de configuración a la vez.
public class BilleteraMovilExternaService : IBilleteraMovilExternaService
{
    private string sError, sPVError, mensajeError;
    CultureInfo culture = new CultureInfo("es-MX");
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

    public clsBilleteraExternaJSON GetCodigoQr(string monto, string codigoTransaccion, string codigoInstitucion, string terminal, string identificacionSocio,
                                               string identificacionCajera, string nombreCajera, string ciudad, string direccionSucursal, string nombreSucursal, 
                                               string numeroSucursal, string sucursalCooperativa)
    {
        var recursos = new RecursosBilleteraExterna();
        return recursos.GeneraCodigoQr(monto, codigoTransaccion, codigoInstitucion, terminal, identificacionSocio, identificacionCajera, nombreCajera, ciudad, direccionSucursal, nombreSucursal, numeroSucursal, sucursalCooperativa);

    }

    public InfoResponseReversePaymentQr ReversaPagoCodigoQr(string codigoReverso, string uuidTransaccion, string terminal, string numeroFactura, string identificacionResponsable, string nombreResponsable, string ciudad, string direccionSucursal, string nombreSucursal, string observacion)
    {
        var recursos = new RecursosBilleteraExterna();
        return recursos.ReversaPagoCodigoQr(codigoReverso, uuidTransaccion, terminal, numeroFactura, identificacionResponsable, nombreResponsable, ciudad, direccionSucursal, nombreSucursal, observacion);
    }

    public InfoResponseVerifyPaymentQr ValidaPagoCodigoQr(string codigoTransaccion)
    {
        var recursos = new RecursosBilleteraExterna();
        return recursos.ValidaPagoCodigoQr(codigoTransaccion);
    }
}
