using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaProductosSmart.Modelos
{
    public class DatosProductoCredito
	{		
		public decimal MontoMinimo { get; set; }
		public decimal MontoMaximo { get; set; }
		public int PlazoMesesMaximo { get; set; }
		public decimal TasaInteres { get; set; }
		public decimal CapacidadPago { get; set; }
		public decimal CapacidadEndeudamiento { get; set; }
	}

	public class DatosProductoSocioCredito
	{
		public decimal MontoMinimo { get; set; }
		public decimal MontoMaximo { get; set; }
		public int PlazoMesesMaximo { get; set; }
		public decimal TasaInteres { get; set; }
		public decimal CapacidadPago { get; set; }
		public decimal CapacidadEndeudamiento { get; set; }
		public String EsAprobado { get; set; }
		public String MensajeAnalisis { get; set; }
	}

	public class DatosMaximosProductoCredito
	{
		public decimal MontoMinimo { get; set; }
		public decimal MontoMaximo { get; set; }
		public int PlazoMesesMaximo { get; set; }
		public decimal TasaInteres { get; set; }
	}

	public class VeredictoRequisitoCreditoSmart
    {
		public List<RequisitoCreditoSmart> Requisitos { get; set; }
		public bool CumpleRequisitos { get; set; }
		public string MensajeNoCumple { get; set; }
    }

	public class RequisitoCreditoSmart
	{
		public string Codigo { get; set; }
		public string Descripcion { get; set; }
		public bool Cumple { get; set; }
		public string Mensaje { get; set; }
		public bool MostrarPantalla { get; set; }
		public bool Restringe { get; set; } // campo que indica si se puede hacer el credito con poliza cuando no cumple requisitos pero tiene poliza
	}
}
