using CapaModelo;
using CapaProductosSmart.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class AhorroProgSmartService : IAhorroProgSmartService
{
    public clsRespuestasJSON<string> ObtenerContrato(long codigoSocio, long numeroCuenta, decimal aportePeriodico, decimal tasaInteres,
        int numeroCuotas, int totalMeses, string sdia)
    {
        var parametros = new ContratoAhorroProgParams
        {
            CodigoSocio = codigoSocio,
            NumeroCuenta = numeroCuenta,
            AportePeriodico = aportePeriodico,
            TasaInteres = tasaInteres,
            NumeroCuotas = numeroCuotas,
            TotalMeses = totalMeses,
            Dias = sdia
        };
        var recursos = new RecursosAhorroProg();
        return recursos.ObtenerContrato(parametros);
    }

    public clsRespuestasJSON<List<Periodicidad>> ListarPeriodicidades()
    {
        var recursos = new RecursosAhorroProg();
        return recursos.ListarPeriodicidades();
    }

    public clsRespuestasJSON<string> ObtenerTasaInteres(string codigoPeriodicidad, int numeroCuotas, decimal aportePeriodico)
    {
        var recursos = new RecursosAhorroProg();
        return recursos.ObtenerTasaInteres(codigoPeriodicidad, numeroCuotas, aportePeriodico);
    }

    public clsSmartJSON<string> GenerarAhorro(long codigoSocio, decimal tasaInteres, int numeroCuotas, string codigoPeriodicidad,
        decimal aportePeriodico, string fechaPrimerDebito, int codigoProducto, long numeroCuenta, string cedulaBenefi, string apellidosBenefi, 
        string nombresBenefi, string parentescoBenefi, string contrato, string sHost)
    {
        var datosAhorro = new AhorroProgSmart
        {
            CodigoMoneda = 1,
            CodigoSocio = codigoSocio,
            TasaInteres = tasaInteres,
            NumeroCuotas = numeroCuotas,
            CodigoPeriodicidad = codigoPeriodicidad,
            AportePeriodico = aportePeriodico,
            FechaPrimerDebito = fechaPrimerDebito,
            CodigoProducto = codigoProducto,
            NumeroCuenta = numeroCuenta
        };

        var beneficiario = new BenefiAhorroProgSmart
        {
            Cedula = cedulaBenefi,
            Apellidos = apellidosBenefi,
            Nombres = nombresBenefi,
            Parentesco = parentescoBenefi
        };

        var recursos = new RecursosAhorroProg();
        return recursos.GenerarAhorro(datosAhorro, beneficiario, sHost);
    }

    public clsRespuestasJSON<List<PagoAhorroProgSmart>> ObtenerTablaAmortiza(long codigoSocio, decimal tasaInteres, int numeroCuotas, string codigoPeriodicidad,
        decimal aportePeriodico, string fechaPrimerDebito)
    {
        var datosAhorro = new DatosTabAmortizaAhrrProgSmart
        {
            CodigoMoneda = 1,
            CodigoSocio = codigoSocio,
            TasaInteres = tasaInteres,
            NumeroCuotas = numeroCuotas,
            CodigoPeriodicidad = codigoPeriodicidad,
            AportePeriodico = aportePeriodico,
            FechaPrimerDebito = fechaPrimerDebito
        };

        var recursos = new RecursosAhorroProg();
        return recursos.ObtenerTabAmortiza(datosAhorro);
    }

}