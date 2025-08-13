using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DataTablaComisionAvances
/// </summary>
public class DataTablaComisionAvances
{
    public DataTablaComisionAvances()
    {
    }

    public string tituloHeaderRow1 { get; set; }
    public string tituloHeaderRow21 { get; set; }
    public string tituloHeaderRow22 { get; set; }
    public string tituloHeaderRow23 { get; set; }
    public string nombreServicio { get; set; }
    public List<ValoresComision> valores { get; set; }
}

public class ValoresComision
{
    public string Rango { get; set; }
    public string TipoMoneda { get; set; }
    public string Valor { get; set; }

    public ValoresComision(string rango, string tipomoneda, string valor)
    {
        Rango = rango;
        TipoMoneda = tipomoneda;
        Valor = valor;
    }

    public ValoresComision() { }
}