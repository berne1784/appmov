using System;

namespace CapaSeguridadesAPI
{
    public class RefreshToken
    {
        public string CodigoSocio { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaExpiracion { get; set; }
    }
}
