using CapaConsultas.Modelos;
using CapaModelo;
using CapaProductosSmart.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class ComunesSmartService : IComunesSmartService
{

    public clsRespuestasJSON<MensajesMETA> MostrarMensajeSemillas(string referencia, string productoSmart, decimal codigoSocio, string dispositivo)
    {
        var recursos = new RecursosComunesSmart();
        return recursos.MostrarMensajeSemillas(referencia, productoSmart, codigoSocio, dispositivo);
    }

    public clsRespuestasJSON<DatosRegCivilJson> ObtenerDatosRegCivil(string cedula)
    {
        var recursos = new RecursosComunesSmart();
        return recursos.ObtenerDatosRegCivil(cedula);
    }

    public clsRespuestasJSON procesaMasivo()
    {
        var recursosMasvio = new RecursosCreditoSmartMasivo();
        return recursosMasvio.ProcesarDatosFinal();
    }

    public clsRespuestasJSON datosProcesoCreditoSmart(string fecha)
    {
        var recursosMasvio = new RecursosCreditoSmartMasivo();
        return recursosMasvio.DatosMasivoCreditoSmart(fecha);
    }
}