using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class TransferenciasSocio
{
    public string tipoTransferencia { get; set; }
    public long codigoSocio { get; set; }
    public string ctaOrigen { get; set; }
    public string ctaDestino { get; set; }
    public string ftransaccion { get; set; }
    public string plataforma { get; set; }
    public string dispositivo { get; set; }
    public string concepto { get; set; }
    public double valor { get; set; }
    public string nrodocumento { get; set; }
    public string cedulaOrigen { get; set; }
    public string nombreOrigen { get; set; }
    public string cedulaDestino { get; set; }
    public string nombreDestino { get; set; }
    public string entidadOrigen { get; set; }
    public string entidadDestino { get; set; }
    public string ttransferencia { get; set; } //Para devolver el tipo de transferencia (Reimpresion Comprobantes Pagina Web)
    public string movimiento { get; set; }
}
