using CapaDatos;
using CapaDeDatosExtremeMediator;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using CapaDeDatosExtremeMediator.Modelos;
using CapaSeguridades;
using System.Text.RegularExpressions;
using CapaDatosTarjetasDeCredito.Modelos;
using System.ServiceModel.Activation;
using CapaConsultas;
using System.Globalization;
using CapaDeDatosCreaServicios;
using CapaSeguridadesAPI;
using CapaDeDatosCreaServicios.Modelo;

/// <summary>
/// Descripción breve de PagoDirectoService
/// </summary>
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class CreaService : ICreaService
{

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    private RecursosJWT recursosJWT = new RecursosJWT();
//***************************Conexion************************************    
    
    public clsEstadoEconomico UsuarioEstadoEconomico(string CodigoSocio)
    {
        var recursos = new RecursosCuentaCrea(this.GetSession());
        return recursos.getEstadoEconomico(CodigoSocio);
    }



    //**************METODO PARA LISTAR CUENTAS ORIGEN PARA EL RETIRO****************
    public CuentasCreaModel CuentasOrigen(string sTipo)
    {
        var recursos = new RecursosCuentaCrea(this.GetSession());
        return recursos.CuentasOrigenRetiro(sTipo);
    }


    private Sesion GetSession()
    {
        var recursosJWT = new RecursosJWT();
        return recursosJWT.ObtenerDatosJWT();
    }

    public clsEstadoEconomico UsuarioEstadoEconomicoJur(string CodigoSocio)
    {
        var recursos = new RecursosCuentaCrea(this.GetSession());
        return recursos.getEstadoEconomicoJur(CodigoSocio);
    }
}