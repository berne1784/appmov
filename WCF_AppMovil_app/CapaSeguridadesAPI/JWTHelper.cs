using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Linq;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Web.Configuration;

namespace CapaSeguridadesAPI
{
    public class JWTHelper
    {
        public static readonly string UserSessionClaim = "UserSession";
        private int _tiempoExpiracionJwt;
        private int _tiempoExpiracionRefresh;
        private string _claveCompartida;
        private string _issuer;
        private string _audience;


        public JWTHelper()
        {
            _tiempoExpiracionJwt = int.Parse(WebConfigurationManager.AppSettings["JWT:ExpirationTime"]);
            _tiempoExpiracionRefresh = int.Parse(WebConfigurationManager.AppSettings["JWT:RefreshExpirationTime"]);
            _claveCompartida = WebConfigurationManager.AppSettings["JWT:Key"];
            _issuer = WebConfigurationManager.AppSettings["JWT:Issuer"];
            _audience = WebConfigurationManager.AppSettings["JWT:Audience"];
        }

        public string GenerarJWT(Sesion datos)
        {
            var sesionSerializada = JsonConvert.SerializeObject(datos);
            var base64Enconded = Convert.ToBase64String(Encoding.UTF8.GetBytes(sesionSerializada));

            return GenerarToken(base64Enconded, _tiempoExpiracionJwt);
        }

        public string GenerarRefresh(RefreshToken datos)
        {
            var sesionSerializada = JsonConvert.SerializeObject(datos);
            var base64Enconded = Convert.ToBase64String(Encoding.UTF8.GetBytes(sesionSerializada));

            return GenerarToken(base64Enconded, _tiempoExpiracionRefresh);
        }

        private string GenerarToken(string base64Encoded, int tiempoExpiracion)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_claveCompartida));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            IEnumerable<Claim> claims = new List<Claim>()
            {
                new Claim(JWTHelper.UserSessionClaim, base64Encoded, ""),
            };

            var token = new JwtSecurityToken(_issuer,
                _audience,
                claims,
                expires: DateTime.Now.AddMinutes(tiempoExpiracion),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public Sesion ObtenerSesion(string jwt)
        {
            try
            {
                var payload = new JwtSecurityTokenHandler().ReadToken(jwt) as JwtSecurityToken;
                var userSessionClaim = payload.Claims.First(c => c.Type == JWTHelper.UserSessionClaim).Value;
                var base64Decoded = Convert.FromBase64String(userSessionClaim);
                var sesionSerializada = Encoding.UTF8.GetString(base64Decoded);
                var sesion = JsonConvert.DeserializeObject<Sesion>(sesionSerializada);

                return sesion;
            }
            catch(Exception ex)
            {
                throw new Exception("Token Invalido");
            }
        }

        public RefreshToken ObtenerRefreshToken(string jwt)
        {
            try
            {
                var payload = new JwtSecurityTokenHandler().ReadToken(jwt) as JwtSecurityToken;
                var userSessionClaim = payload.Claims.First(c => c.Type == JWTHelper.UserSessionClaim).Value;
                var base64Decoded = Convert.FromBase64String(userSessionClaim);
                var sesionSerializada = Encoding.UTF8.GetString(base64Decoded);
                var sesion = JsonConvert.DeserializeObject<RefreshToken>(sesionSerializada);

                return sesion;
            }
            catch
            {
                throw new Exception("Token Invalido");
            }
        }

        public bool ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                LifetimeValidator = CustomLifetimeValidator,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_claveCompartida))
            };

            SecurityToken validatedToken;
            try
            {
                tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
            }
            catch (Exception)
            {
                return false;
            }

            return validatedToken != null;
        }

        private bool CustomLifetimeValidator(DateTime? notBefore, DateTime? expires, SecurityToken tokenToValidate, TokenValidationParameters @param)
        {
            if (expires != null)
            {
                return expires > DateTime.UtcNow;
            }
            return false;
        }
    }
}
