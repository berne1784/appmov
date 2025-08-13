using CapaDatos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using CapaDeDatosReimpresionComprobantes;
/// <summary>
/// Servicio que contiene la logica para la generacion de los comprobantes
/// </summary>
public class RCompartirComprobantesService : IRCompartirComprobantesService
{
    static string sPVError, sError;
    const int codigoEmpresa = 1;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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

    /*
     * Generacion de Comprobantes para App.
    */
    public Stream ComprobanteSolicitudAtm(string numeroAutorizacion, string apellidosNombres, string identificacion, string valor, string fechahora, string fechahorafin)
    {
        ComprobantePagoServiciosPDF comprobante = new ComprobantePagoServiciosPDF();
        WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
        WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "RECARGA_" + DateTime.Now.Ticks + ".pdf");
        byte[] pdfBytes = comprobante.generatePdfSolicitudAtm(numeroAutorizacion, apellidosNombres, identificacion, valor, fechahora, fechahorafin);
        return new MemoryStream(pdfBytes);
    }

    public Stream getComprobantesApp(ComprobanteAppData comprobanteAppData)
    {
        WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
        WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "RECARGA_" + DateTime.Now.Ticks + ".pdf");
        byte[] pdfBytes = ComprobantePagoServiciosPDF.generarPdfComprobanteApp(comprobanteAppData);
        return new MemoryStream(pdfBytes);
    }

    public Stream GetComprobanteTranvia(ComprobanteTranvia comprobanteTranvia)
    {
        WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
        WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "COMPROBANTE_" + DateTime.Now.Ticks + ".pdf");
        byte[] pdfBytes = ComprobantePagoServiciosPDF.generarPdfComprobanteTranvia(comprobanteTranvia);
        return new MemoryStream(pdfBytes);
    }
}
