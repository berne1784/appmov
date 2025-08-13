using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DatosTransaccionApp
/// </summary>
public class DatosTransaccionApp
{
    public string CodigoProductoTRXServicio { get; set; }
    public string CodigoTransaTRXServcio { get; set; }
    public string CodigoConceptoTRXServicio { get; set; }
    public string CodigoProductoTRXComision { get; set; }
    public string CodigoTransaTRXComision { get; set; }
    public string CodigoConceptoTRXComision { get; set; }
    public string CodigoProductoTRXEmpresa { get; set; }
    public string CodigoTransaTRXEmpresa { get; set; }
    public string CodigoConceptoTRXEmpresa { get; set; }
    public string IdentificacionEmpresa { get; set; }
    public decimal ValorComision { get; set; }
    public string ValorPorcentaje { get; set; }
    public int CuenNumeroCuenta { get; set; }
    public string CodigoConceptoIngreso { get; set; }
    public string HoraRecaudacion { get; set; }

    public override string ToString()
    {
        return
        "CodigoProductoTRXServicio: " + CodigoProductoTRXServicio +
        "CodigoTransaTRXServcio: " + CodigoTransaTRXServcio +
        "CodigoConceptoTRXServicio: " + CodigoConceptoTRXServicio +
        "CodigoProductoTRXComision: " + CodigoProductoTRXComision +
        "CodigoTransaTRXComision: " + CodigoTransaTRXComision +
        "CodigoConceptoTRXComision: " + CodigoConceptoTRXComision +
        "CodigoProductoTRXEmpresa: " + CodigoProductoTRXEmpresa +
        "CodigoTransaTRXEmpresa: " + CodigoTransaTRXEmpresa +
        "CodigoConceptoTRXEmpresa: " + CodigoConceptoTRXEmpresa +
        "IdentificacionEmpresa: " + IdentificacionEmpresa +
        "ValorComision: " + ValorComision +
        "ValorPorcentaje: " + ValorPorcentaje +
        "CuenNumeroCuenta: " + CuenNumeroCuenta +
        "CodigoConceptoIngreso: " + CodigoConceptoIngreso +
        "HoraRecaudacion: " + HoraRecaudacion;
    }
}