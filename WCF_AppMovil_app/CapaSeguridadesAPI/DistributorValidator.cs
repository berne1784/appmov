using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;  

namespace CapaSeguridadesAPI
{
    public class DistributorValidator : ServiceAuthorizationManager
    {
        protected override bool CheckAccessCore(OperationContext operationContext)
        {

            string[] uris = new string[]
            {
                "/service.svc/login",
                "/service.svc/registrasocio",
                "/service.svc/registrousuarioweb",
                "/service.svc/recuperapassword",
                "/service.svc/verificaexistenciasocio",
                "/service.svc/token",
                "/service.svc/validatoken/v2",
                "/service.svc/configuracionweb",
                "/service.svc/contactos",
                "/refreshtokenservice.svc/refresh",
                "/refreshtokenservice.svc/update",
                "/refreshtokenservice.svc/verificar",
                "/ingresosociosservice.svc",
                "/registropaisservice.svc",
                "/creditosmartservice.svc/mensajescreditopreaprobado",
                "/municipiocuencaservice.svc/consultarubros",
                "/municipiocuencaservice.svc/pagos",
                "/commonsservice.svc/versionapp",
                "/commonsservice.svc/guardaversionapptienda",
                "/commonsservice.svc/verificatipopagotc",
                "/commonsservice.svc/actualizatipopagotc",
                "/commonsservice.svc/obtienemensajemantenimiento",
                "/creaservice.svc/estadoecosocjur",
                "/commonsservice.svc/getcontratoappweb",
                "/commonsservice.svc/terminoscondiciones",
                "/commonsservice.svc/loginusrapp"
            };
            string uri = GetURI().ToLower();

            if(uris.Any(uri.Contains))
            {
                return true;
            }


            ValidateToken();
            return true;
        }

        private void ValidateToken()
        {
           

            var authHeader = WebOperationContext.Current.IncomingRequest.Headers["Authorization"];

            //return;
            if (!string.IsNullOrEmpty(authHeader))
            {
                var token = authHeader.Replace("Bearer ", "");

                var jwtHelper = new JWTHelper();

                if (!jwtHelper.ValidateToken(token))
                {
                    throw new WebFaultException(HttpStatusCode.Unauthorized);
                }
            }
            else
            {
                throw new WebFaultException(HttpStatusCode.Unauthorized);
            }
        }

        private string GetURI()
        {
            string absolutePath = WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RequestUri.AbsolutePath;
            var partes = absolutePath.Split('/');

            string URI = "";
            for (int i = 2; i < partes.Length; i++)
            {
                URI += "/" + partes[i];
            }

            return URI;
        }
    }
}
