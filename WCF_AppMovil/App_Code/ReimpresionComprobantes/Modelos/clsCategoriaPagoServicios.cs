using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class clsCategoriaPagoServicios
{
    public long codigoCategoria { get; set; }
    public string tipo { get; set; }
    public long cantidadAcceso { get; set; }
    public string nombre { get; set; }
    public string descripcion { get; set; }
    public string icono { get; set; }
    public string route { get; set; }
    public string estilos { get; set; }
    public string favorito { get; set; }
    public string titulo { get; set; }
    public string codigoServicio { get; set; }
    public string tituloReferencia { get; set; }
    public string placeHolderReferencia { get; set; }
    public string estado { get; set; }
}

public class CodigosMediator
{
    public string id_codigos { get; set; }
    public string codigo_consulta { get; set; }
    public string codigo_reverso { get; set; }
    public string codigo_pago { get; set; }
    public string id_entidad { get; set; }
    public string codigo_conciliacion { get; set; }
    public string codigo_pago_programado { get; set; }
    public string codigo_transaccion { get; set; }
}

public class ListaContratos
{
    public string codigo_contrato { get; set; }
    public string empresa { get; set; }
    public string servicio { get; set; }
    public string referencia_pago { get; set; }
    public string nombre_contribuyente { get; set; }
    public string fecha_inicio { get; set; }
    public string fecha_final { get; set; }
    public string forma_pago { get; set; }
    public string cuenta_tarjeta { get; set; }
    public string relacion { get; set; }
}


public class historialPagos
{
    public string codigo_contrato { get; set; }
    public string empresa { get; set; }
    public string servicio { get; set; }
    public string referencia_pago { get; set; }
    public string nombre_contribuyente { get; set; }
    public string fecha_pago { get; set; }
    public string valor { get; set; }
    public string forma_pago { get; set; }
    public string cuenta_tarjeta { get; set; }
    public string relacion { get; set; }
    public string estado { get; set; }
    public string codigo_movimiento { get; set; }
}

