using System.IO;

namespace CapaDatos
{
    public class clsVariablesConexion
    {
#if DEBUG
        private static bool PRODUCCION = false;
#else
        private static bool PRODUCCION = false;
#endif

        public static string VariablesConexion(out string User, out string Password, out string Server)
        {

            if (PRODUCCION)
            {
                StreamReader myConfig = new StreamReader(@"C:\server\archi\configuracion.txt");
                string sConfiguracion = myConfig.ReadToEnd();
                sConfiguracion = sConfiguracion.Replace("\n", "");
                sConfiguracion = sConfiguracion.Replace("\r", "");
                myConfig.Close();

                char[] delimiterChars = { '|' };
                string[] words = sConfiguracion.Split(delimiterChars);

                User = clsEncryptAES.DecryptStringAES(words[0]);
                Password = clsEncryptAES.DecryptStringAES(words[1]);
                Server = "192.168.0.36";
            }
            else
            {
				//User = "COOPCREA";
				//Password = "crea.2021#";
				//Server = "10.1.100.32";

				User = "coopcrea";
				Password = "a12345";
				Server = "10.1.198.43/dbdesa";
			}

            return "";
        }        
    }
}
