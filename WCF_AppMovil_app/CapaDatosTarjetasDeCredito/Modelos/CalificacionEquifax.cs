using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de CalificacionEquifax
/// </summary>
public class CalificacionEquifax
{
    public CalificacionEquifax()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public string resultadoEvaluacion { get; set; }
    public string modelo { get; set; }
    public string segmentacion { get; set; }
    public string ingresos { get; set; }
    public string restaGastoFinanciero { get; set; }
    public string capacidadPago { get; set; }
    public string modeloTarjeta { get; set; }
    public string cupoSugerido { get; set; }
    public long scoreDeudor { get; set; }
}