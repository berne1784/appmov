using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RubrosEmov
/// </summary>

public class RubroEmov
{
    public int pn_secuencia_pago { get; set; }
    public int pn_secuencia_consulta { get; set; }
    public int pn_codigo { get; set; }
    public string pv_rubro { get; set; }
    public decimal pn_total_rubros { get; set; }
    public string pv_descripcion_rubro { get; set; }

    // Rubros manuales
    public string pv_placa { get; set; }
    public decimal pn_valor { get; set; }
    public int pn_cantidad { get; set; }
    public decimal pn_total { get; set; }
}