using CapaDeDatosEMOV;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsEmovJSON
/// </summary>
public class clsEmovJSON<T>
{
    public clsRespuestasJSON sRespuesta { get; set; }
    public T sPayload { get; set; }
}

public class RespPagoEmov
{
    public string Referencia { get; set; }
    public string Nombres { get; set; }
    public string Identificacion { get; set; }
    public decimal TotalRubros { get; set; }
    public decimal Comision { get; set; }
    public decimal TotalCancelado { get; set; } //Total a pagar o pagado
    public List<RequestPagoEmovEmail.RubroEmov> Detalle { get; set; }
}

public class RespConsultaEmov
{
    public clsRootConsulta DatosConsulta { get; set; }
    public List<RubroManual> RubrosManuales { get; set; }
    public string SecuenciaConsulta { get; set; }
    public decimal Comision { get; set; }
}