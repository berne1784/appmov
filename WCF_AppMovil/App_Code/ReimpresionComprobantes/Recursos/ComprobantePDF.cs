using CapaDatos;
using CapaDeDatosReimpresionComprobantes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;

/// <summary>
/// Descripción breve de ComprobantePDF
/// </summary>
public class ComprobantePDF
{

    string[] datosConexionBD = new string[3];
    public void Conexion()
    {
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);



    public TransferenciasSocio transferenciaInterna(string codigoSocio, string movimiento)
    {
        TransferenciasSocio resp = new TransferenciasSocio();
        


        return resp;
    }



    public Stream ObtenerDocumentoTransferenciasBytes(string nomOrdenante, string ctaOrigen, string entidadOrigen, string nomBeneficiario, string ctaDestino, string entidadDestino,
                                                   string monto, string concepto, string fecha, string maquina)
    {
        try
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/pdf";
            WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", "attachment;inline; filename=" + "REIMPRESION_" + DateTime.Now.Ticks + ".pdf");
            byte[] pdfBytes = ComprobantePagoServiciosPDF.generateTransferenciaPdf(nomOrdenante, ctaOrigen, entidadOrigen, nomBeneficiario, ctaDestino, entidadDestino, monto, concepto, fecha, maquina);
            log.Info("PDF BYTES: " + pdfBytes);
            return new MemoryStream(pdfBytes);
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }


}