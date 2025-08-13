using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsDatosComprobante
/// </summary>
public class clsDatosComprobante
{
    public clsDatosComprobante()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public string rutaArchivo { get; set; }
    public string nombreArchivo { get; set; }
    public string comprobanteBase64 { get; set; }
    public string tipoComprobante { get; set; }
}