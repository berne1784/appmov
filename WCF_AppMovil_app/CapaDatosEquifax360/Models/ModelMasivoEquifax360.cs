using CapaDatosEquifax360.Models;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ModelMasivoEquifax360
/// </summary>
public class ModelMasivoEquifax360
{
    public ModelMasivoEquifax360()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public clsRespuestasJSON<ModelEquifax360> respuestasJSON { get; set; }
    public long CodigoSocio { get; set; }
    public string CedulaSocio { get; set; }
    public int CodigoProducto { get; set; }
}

public class SocioConsultaMasivoEquifax360
{
    public string CodigoSocio { get; set; }
    public string CedulaSocio { get; set; }
    //public string codigoAgencia { get; set; }
    //public string nombreAgencia { get; set; }
    //public string nombreSocio { get; set; }
}

