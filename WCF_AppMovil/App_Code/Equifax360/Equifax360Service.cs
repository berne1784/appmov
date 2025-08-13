using CapaDatosEquifax360.Models;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Equifax360
/// </summary>
public class Equifax360Service : IEquifax360Service
{
    private readonly RecursosEquifax360 recursosEq360 = new RecursosEquifax360();

    public Equifax360Service()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public clsRespuestasJSON<ModelEquifax360> ConsultaEquifax360(long codigoSocio, string cedula, string tipoDocumento, int canal, long codigoUsuario, int esSocio, int codigoProducto, string nombreDispositivo, bool complete)
    {
        return recursosEq360.EjecutaConsultaEquifax360(codigoSocio, cedula, tipoDocumento, canal, codigoUsuario, esSocio, codigoProducto, nombreDispositivo, complete);
    }

    public clsRespuestasJSON MasivoConsultaEquifax360(int codigoProducto, string nombreArchivo, bool existeArchivo, int numeroLote, int sleep, int cantidadLote, int personalizaBatch, string fechaReproceso)
    {
        return recursosEq360.EjecutaConsultasMasivoEquifax360(codigoProducto, nombreArchivo, existeArchivo, numeroLote, sleep, cantidadLote, personalizaBatch, fechaReproceso);
    }

    public clsRespuestasJSON<List<AuditoriaMasivoEq360>> ObtieneListadoAudEq360(int numeroLote)
    {
        return recursosEq360.getListAuditEq360(numeroLote);
    }

    public clsRespuestasJSON<ModelEquifax360> ReprocesaTramasEquifax360(long codigoSocio, string cedula)
    {
        return recursosEq360.ReprocesaTramasXML(codigoSocio, cedula);
    }

    public clsRespuestasJSON ReprocesaTramasEquifax360Masivo()
    {
        return recursosEq360.ReprocesaTramasXMLMasivo();
    }
}