using CapaDeDatosCredito.Modelos;


public class ValidadorPagosCred
{
    private readonly PrecancelacionCredito _request;
    public ValidadorPagosCred(PrecancelacionCredito request)
    {
        _request = request;
    }

    public bool Validar(out string mensaje)
    {
        mensaje = string.Empty;

        if (_request.CodigoMoneda <= 0)
        {
            mensaje = "El codigo de moneda es requerido";
            return false;
        }

        if (_request.CodigoSocio <= 0)
        {
            mensaje = "El codigo de socio del credito es requerido";
            return false;
        }

        if (_request.NumeroCredito <= 0)
        {
            mensaje = "El numero de credito es requerido";
            return false;
        }

        if (_request.ValorTotal <= 0)
        {
            mensaje = "El valor total del credito es requerido";
            return false;
        }

        if (_request.NumeroCuenta <= 0)
        {
            mensaje = "El numero de cuenta es requerido";
            return false;
        }

        if (_request.CodigoSucursal <= 0)
        {
            mensaje = "El codigo de sucursal es requerido";
            return false;
        }

        if (_request.CodigoConceptoPrecancela <= 0)
        {
            mensaje = "El codigo de concepto de precancelacion es requerido";
            return false;
        }

        if (string.IsNullOrEmpty(_request.Observaciones))
        {
            mensaje = "Las observaciones son requeridas";
            return false;
        }

        if (string.IsNullOrEmpty(_request.CodigoMaquina))
        {
            mensaje = "El id del dispositivo es requerido";
            return false;
        }

        if (string.IsNullOrEmpty(_request.Plataforma))
        {
            mensaje = "La plataforma es requerida";
            return false;
        }

        if (_request.Plataforma != "APP" && _request.Plataforma != "WEB")
        {
            mensaje = "La plataforma debe ser APP o WEB";
            return false;
        }

        if (_request.CodigoConceptoPrecancela == 1
            && (_request.Institucion == null || string.IsNullOrEmpty(_request.Institucion.CuentaCorriente) || _request.Institucion.CodigoTipoInstitucion <= 0))
        {
            mensaje = "La institucion financiera es requerida";
            return false;
        }

        return true;
    }
}

public class ValidadorAncitipoCuotasCred
{
    private readonly PagoCuotasCredito _request;

    public ValidadorAncitipoCuotasCred(PagoCuotasCredito request)
    {
        _request = request;
    }

    public bool Validar(out string mensaje)
    {
        mensaje = string.Empty;

        if(_request.CodigoMoneda <= 0)
        {
            mensaje = "El codigo de moneda es requerido";
            return false;
        }

        if (_request.ValorPago <= 0)
        {
            mensaje = "El valor del pago es requerido";
            return false;
        }

        if (_request.CodigoSocio <= 0)
        {
            mensaje = "El codigo de socio del credito es requerido";
            return false;
        }

        if (_request.NumeroCredito <= 0)
        {
            mensaje = "El numero de credito es requerido";
            return false;
        }

        if (_request.NumeroCuenta <= 0)
        {
            mensaje = "El numero de cuenta es requerido";
            return false;
        }

        if (_request.CodigoSucursal <= 0)
        {
            mensaje = "El codigo de sucursal es requerido";
            return false;
        }

        if (string.IsNullOrEmpty(_request.Observaciones))
        {
            mensaje = "Las observaciones son requeridas";
            return false;
        }

        if (_request.CodigoConceptoPrecancela <= 0)
        {
            mensaje = "El codigo de concepto de precancelacion es requerido";
            return false;
        }       

        if (_request.NumeroCuotasPaga <= 0)
        {
            mensaje = "El numero de cuotas a pagar es requerido";
            return false;
        }

        if (string.IsNullOrEmpty(_request.Plataforma))
        {
            mensaje = "La plataforma es requerida";
            return false;
        }

        if (string.IsNullOrEmpty(_request.CodigoMaquina))
        {
            mensaje = "El id del dispositivo es requerido";
            return false;
        }

        if (_request.Plataforma != "APP" && _request.Plataforma != "WEB")
        {
            mensaje = "La plataforma debe ser APP o WEB";
            return false;
        }

        return true;
    }
} 