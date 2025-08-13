using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de FechaExpiracionTC
/// </summary>
/// 
public class Mes
{
    public string Id { get; set; }
    public string Name { get; set; }

    public Mes()
    { }

    public Mes(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Anio
{
    public string Id { get; set; }
    public string Name { get; set; }

    public Anio()
    { }

    public Anio(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class FechaExpiracionTC
{
    public List<Mes> meses { get; set; }
    public List<Anio> anios { get; set; }

}

public class DatosFechaExpiracionTC
{
    public string codigoSocio { get; set; }
    public string idNumeroTarjeta { get; set; }
    public string fechaExpira { get; set; }
    public int anioExpira { get; set; }
    public int mesExpira { get; set; }
    public string estadoTarjeta { get; set; }
    public string estadoTarjetaDes { get; set; }
}
