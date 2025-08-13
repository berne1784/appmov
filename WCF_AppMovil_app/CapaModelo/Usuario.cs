namespace CapaModelo
{
    public class Usuario
    {
        public string SCedulaUsuario { get; set; }
        public string SPassword { get; set; }
        public string infoDispositivo { get; set; }
        public string datosIpString { get; set; }
        public string sNombreSocio { get; set; }
        public string sApellidoNombreSoc { get; set; }
        public string EncriptaDesencripta { get; set; }
        public string CodigoSocio { get; set; }
        public string CodigoImagen { get; set; }
        public string PrimeraVez { get; set; }
        public string Foto { get; set; }
        public string NombreFavorito { get; set; }
        public string CodigoSucursal { get; set; }
        public string JWT { get; set; }
        public string RefreshToken { get; set; }
        public string CodigoSocioDecrypt { get; set; }
        public string canal { get; set; }
        public DataIP dataIP { get; set; }
    }
    public class DataIP
    {
        public int area_code { get; set; }
        public string city { get; set; }
        public string continent { get; set; }
        public string country_code { get; set; }
        public string country_code3 { get; set; }
        public string country_name { get; set; }
        public int dma_code { get; set; }
        public string ip { get; set; }
        public string isp { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public object metro_code { get; set; }
        public object postal_code { get; set; }
        public string region_code { get; set; }
        public object time_zone { get; set; }
    }
}
