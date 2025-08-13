using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Socio
/// </summary>
public class Socio
{
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public int CodigoSucursal { get; set; }
    public int CodigoAgencia { get; set; }
    public int CodigoEmpresa { get; set; }
    public string Id { get; set; }
    public string TipoId { get; set; }
    public string CodigoSocio { get; set; }
    public string Celular { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }
    public string Direccion { get; set; }

    public override string ToString()
    {
        return "Nombres: " + Nombres
            + " Apellidos: " + Apellidos
            + " CodSucursal: " + CodigoSucursal
            + " CodAgencia: " + CodigoAgencia
            + " CodigoEmp: " + CodigoEmpresa
            + " Id: " + Id
            + " TipoId: " + TipoId
            + " CodSocio: " + CodigoSocio
            + " Celular: " + Celular
            + " Tel: " + Telefono
            + " Email: " + Email
            + " Dir: " + Direccion;
    }
}