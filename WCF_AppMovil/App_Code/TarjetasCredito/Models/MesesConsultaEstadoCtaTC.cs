using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de MesesConsultaEstadoCtaTC
/// </summary>
public class MesesConsultaEstadoCtaTC
{
    public MesesConsultaEstadoCtaTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public List<MesesConsulta> fechasConsulta { get; set; }
}

public class MesesConsulta
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Year { get; set; }
    public string Mounth { get; set; }
    public string FInicial { get; set; }
    public string FFinal { get; set; }

    public MesesConsulta() { }

    public MesesConsulta(string id, string name, string year, string mounth, string inicial, string ffinal)
    {
        Id = id;
        Name = name;
        Year = year;
        Mounth = mounth;
        FInicial = inicial;
        FFinal = ffinal;
    }
}