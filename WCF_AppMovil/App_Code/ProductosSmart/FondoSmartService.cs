using CapaModelo;

/// <summary>
/// Descripción breve de FondoSmartService
/// </summary>
public class FondoSmartService : IFondoSmartService
{
    public clsSmartJSON<ConfiguracionFondoSmart> ObtenerConfiguracion(int codigoSocio, int cuentaSocio, int plazoMeses, decimal monto)
    {
        return RecursosFondoSmart.ObtenerConfiguracion(codigoSocio, cuentaSocio, plazoMeses, monto);
    }

    public clsSmartJSON<string> GenerarFondoSmart(int codigoProducto, long numeroCuentaAhorros, int plazoMeses, decimal monto, decimal tasaInteres, string fechaVencimiento,
        string host, string plataforma, string observaciones)
    {
        // Validacion cuenta socio
        string mensajeValidaCta = string.Empty;
        var recursosSocios = new RecursosSocios();
        var datosJWT = new RecursosJWT().ObtenerDatosJWT();
        var ctaValida = recursosSocios.ValidarCuentaSocio(numeroCuentaAhorros.ToString(), "1", datosJWT.CodigoSocio, out mensajeValidaCta);
        if (!ctaValida)
        {
            return new clsSmartJSON<string>
            {
                sRespuesta = new clsRespuestasJSON { CodigoError = "1", DescripcionError = mensajeValidaCta },
                sPayload = string.Empty
            };
        }

        if (monto < 0 || tasaInteres < 0)
        {
            return new clsSmartJSON<string>
            {
                sRespuesta = new clsRespuestasJSON { CodigoError = "1", DescripcionError = "Los valores de monto y tasa de interes no deben ser negativos" },
                sPayload = string.Empty
            };
        }

        return RecursosFondoSmart.GenerarFondoSmart(1, datosJWT.CodigoSucursal, 1, 3, long.Parse(datosJWT.CodigoSocio), codigoProducto,
            numeroCuentaAhorros, plazoMeses, monto, tasaInteres, fechaVencimiento, host, plataforma, observaciones, 0);
    }

    public clsSmartJSON<DatoFondoSmart> DatosFondoSmart(string codigoSocio, string numeroCuentaFS)
    {
        return RecursosFondoSmart.ObtenerDatosFondoSmart(codigoSocio, numeroCuentaFS);

    }
}