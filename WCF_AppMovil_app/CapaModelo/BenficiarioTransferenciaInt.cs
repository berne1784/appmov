using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de BenficiarioTransferenciaInt
/// </summary>
public class BenficiarioTransferenciaInt
{
	public String sCodProductoOri { get; set; } // request.codigoProducto),
	public String sNumCuentaOri { get; set; } //(request.numeroCuenta),
	public String sCodProDes { get; set; } //(request.codigoProductoBenefi),
	public String sCodNumCuenDes { get; set; } //(request.numeroCuentaBenefi),
	public String sValTrans { get; set; } //(request.valorTransaccion),
	public String sTranObservaciones { get; set; } //(request.observaciones),
	public String sCliIdentificacionDestino { get; set; } //(request.cedulaBenefi),
	public String sCliNombresCompletoDestino { get; set; } //(request.nombreCompletoBenefi.toUpperCase()),

	public BenficiarioTransferenciaInt()
    {
    }


}