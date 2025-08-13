namespace CapaDeDatosCredito.Modelos
{
    public class InstitucionSPI
    {
        public int CodigoTipoInstitucion { get; set; }
        public string NombreInstitucion { get; set; }
        public string CuentaCorriente { get; set; }
    }

    public class TipoInstitucionSPI
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
