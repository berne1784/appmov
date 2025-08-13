using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class PagosSocio
{
    public string tipoIdentificacion { get; set; }
    public long codigoSocio { get; set; }
    public string idContribuyente { get; set; }
    public string nombreContribuyente { get; set; }
    public double iva { get; set; }
    public double totalRubros { get; set; }
    public double comision { get; set; }
    public double totalPago { get; set; }
    public string codigoMovimiento { get; set; }
    public string nombreMaquina { get; set; }
    public string plataforma { get; set; }
    public string canal { get; set; }
    public string fechaPago { get; set; }
    public string telefono { get; set; }
    public string email { get; set; }
    public string secuenciaEntidad { get; set; }
    public string idPropietario { get; set; }
    public string nombrePropietario { get; set; }
    public string referencia { get; set; }
    public string entidad { get; set; }
    public string codigoClientePago { get; set; }
    public string ctaDebito { get; set; }
    public string transaccion { get; set; }
    public string detallePago { get; set; }
}


public class PagosSocioFacilito
{
    public long codigoSocio { get; set; }
    public string idContribuyente { get; set; }
    public string nombreContribuyente { get; set; }
    public string idTitular { get; set; }
    public string nombreTitular { get; set; }
    public string esSocio { get; set; }
    public double totalRubros { get; set; }
    public double comision { get; set; }
    public double totalPago { get; set; }
    public string codigoMovimiento { get; set; }
    public string nombreMaquina { get; set; }
    public string plataforma { get; set; }
    public string canal { get; set; }
    public string fechaPago { get; set; }
    public string secuenciaEntidad { get; set; }
    public string referencia { get; set; }
    public string nombreProducto { get; set; }
    public string codigoProducto { get; set; }
    public string detallePago { get; set; }
    public string ctaDebito { get; set; }
    public string codigoClientePago { get; set; }
    public string dataXML { get; set; }
    public string xml_reply_pagos { get; set; }
    public string idProducto { get; set; }
}

public class PagosMCuencaEmovSocio
{

    public long codigoSocio { get; set; }
    public string idContribuyente { get; set; }
    public string nombreContribuyente { get; set; }
    public string idTitularServicio { get; set; }
    public string nombreTitularServicio { get; set; }
    public double iva { get; set; }
    public double totalRubros { get; set; }
    public double comision { get; set; }
    public double totalPago { get; set; }
    public string codigoMovimiento { get; set; }
    public string nombreMaquina { get; set; }
    public string plataforma { get; set; }
    public string canal { get; set; }
    public string fechaPago { get; set; }
    public string telefono { get; set; }
    public string email { get; set; }
    public string codigoClientePago { get; set; }
    public string ctaDebito { get; set; }
    public string transaccion { get; set; }
    public string detallePago { get; set; }
    public string referencia { get; set; }
    public string secuenciaEntidad { get; set; }
    public string autorizacion { get; set; }
}


public class PagosSocioBaniosCentroSur
{
    public string tipoIdentificacion { get; set; }
    public long codigoSocio { get; set; }
    public string idContribuyente { get; set; }
    public string nombreContribuyente { get; set; }
    public string idTitular { get; set; }
    public string nombreTitular { get; set; }
    public string esSocio { get; set; }
    public double totalRubros { get; set; }
    public double comision { get; set; }
    public double totalPago { get; set; }
    public string codigoMovimiento { get; set; }
    public string nombreMaquina { get; set; }
    public string plataforma { get; set; }
    public string canal { get; set; }
    public string fechaPago { get; set; }
    public string telefono { get; set; }
    public string email { get; set; }
    public string secuenciaEntidad { get; set; }
    public string referencia { get; set; }
    public string nombreProducto { get; set; }
    public string ctaDebito { get; set; }
    public string detallePago { get; set; }
    public string codigoClientePago { get; set; }
}

