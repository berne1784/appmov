using CapaDeDatosRecaudacionAfiliados.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class ComprobanteAppData
{
    public string _title = "Comprobante";
    public string _fecha = DateTime.Now.ToString("yyyy/MM/dd");
    public string fintech { get; set; }
    public string observaciones { get; set; }
    public string fechaHora
    {
        get
        {
            return _fecha;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _fecha = value;
            }
        }
    }
    public Header header { get; set; }
    public List<Message> data { get; set; }
    public Origen origen { get; set; }
    public Destino destino { get; set; }

    public string title
    {
        get
        {
            return _title;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _title = value;
            }
        }
    }

    public List<DatosDeudor> detallePago { get; set; } //Para mostrar el detalle de pago en Recaudaciones Varias

}
public class Header
{
    public string _action = "Transacción exitosa";
    public string _name = "Monto";
    public string _value = "$0.00";
    public string code { get; set; }

    public string action
    {
        get
        {
            return _action;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _action = value;
            }
        }
    }

    public string name
    {
        get
        {
            return _name;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _name = value;
            }
        }
    }

    public string value
    {
        get
        {
            return _value;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _value = value;
            }
        }
    }

}

public class Message
{
    public string name { get; set; }
    public string _value { get; set; }
    public string _marked { get; set; }

    public string value
    {
        get
        {
            return _value;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _value = value;
            }
        }
    }

    public string marked
    {
        get
        {
            return _marked;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _marked = value;
            }
        }
    }

}

public class Origen
{
    public string _title = "";
    public string _name = "";
    public string textreferencia { get; set; }
    public string valuereferencia { get; set; }

    public string title
    {
        get
        {
            return _title;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _title = value;
            }
        }
    }

    public string name
    {
        get
        {
            return _name;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _name = value;
            }
        }
    }
}

public class Destino
{
    public string title { get; set; }
    public string name { get; set; }
    public string institucion { get; set; }
    public string textreferencia { get; set; }
    public string valuereferencia { get; set; }
}


public class ComprobanteTranvia
{
    public string numeroTicket { get; set; }
    public string totalPagar { get; set; }
    public int totalTickets { get; set; }
    public string fechaDesde { get; set; }
    public string fechaHasta { get; set; }
    public List<Tarifa> tarifas { get; set; }
    public string qr { get; set; }
    public string msgInfo { get; set; }
}

public class Tarifa
{
    public int tar_id { get; set; }
    public double tar_valor { get; set; }
    public string tar_descripcion { get; set; }
    public int tar_cantidad { get; set; }
    public double tar_precioTotal { get; set; }
    public string tar_codigoColor { get; set; }
}
