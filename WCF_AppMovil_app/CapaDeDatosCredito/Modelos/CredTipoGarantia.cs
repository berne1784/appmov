namespace CapaDeDatosCredito.Modelos
{
    public class CredTipoGarantia
    {
        public string TigaCodigo { get; set; }
        public string Descripcion { get; set; }
        public int CodigoProducto { get; set; }
        public string Descripcion2 { get; set; }
    }

    public class CredGarantia
    {
        public string TigaCodigo { get; set; }
        public int CodigoProducto { get; set; }
        public long Referencia { get; set; }
        public decimal Valor { get; set; }
        public decimal MontoMaxCred { get; set; }
        public string FecVen { get; set; }
    }
}
