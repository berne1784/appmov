using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.IO;

namespace CapaDeDatosSeguridades
{
    public class clsEncriptacion
    {
        private static RijndaelManaged GetInstance(string strKey)
        {
            RijndaelManaged objProvider = new RijndaelManaged();

            ConfigurarAlgoritmo(objProvider);
            GenerarClave(objProvider);
            GenerarIV(objProvider);

            return objProvider;
        }

        private static void ConfigurarAlgoritmo(SymmetricAlgorithm algoritmo)
        {
            // Cambiamos el valor del tamaño de bloque
            algoritmo.BlockSize = 128;
            // Establecemos el modo de cifrado y con el modo de relleno
            algoritmo.Mode = CipherMode.CBC;
            algoritmo.Padding = PaddingMode.PKCS7;
        }

        private static void GenerarClave(SymmetricAlgorithm algoritmo)
        {
            // Establecemos la longitud que queremos que tenga la clave a generar.
            algoritmo.KeySize = 256;

            // Podemos generar otra nueva
            algoritmo.GenerateKey();
        }

        private static void GenerarIV(SymmetricAlgorithm algoritmo)
        {
            // Si haces lo siguiente se genera un nuevo IV
            algoritmo.GenerateIV();
        }

        public static byte[] Encriptar(string mensajeSinEncriptar, SymmetricAlgorithm algoritmo)
        {
            // La clase SymmetricAlgorithm delega el proceso de encriptación de datos
            // a la interfaz ICryptoTransform, la cual expone los detalles en el manejo de bloques.
            // Una instancia de ICryptoTransform transforma texto plano en texto cifrado o vice versa.
            // Las siguiente sentencia demuestra como crear transformaciones usando CreateEncryptor.
            // Crear una ICryptoTransform que puede ser usada para encriptar datos
            ICryptoTransform encriptador = algoritmo.CreateEncryptor();
            // Las instancias de la interfaz ICryptoTransform no son útiles en si mismas.
            // .NET framework provee la clase CryptoStream para el manejo de instancias de la interfaz ICryptoTransform.
            // La clase CryptoStream actua como un envoltorio sobre un stream y transforma
            // automáticamente bloques de datos usando una interfaz ICryptoTransform.
            // La clase CryptoStream transforma datos leídos de un stream
            // (por ejemplo, desencriptando texto cifrado de un fichero)
            // o escribiendo en un stream (por ejemplo, encriptando datos generados por programa
            // y almacenando el resultado en un fichero).
            // Crear instancias de la clase CryptoStream requiere un stream real,
            // una instancia de la interfaz ICryptoTransform
            // y un valor de la enumeracion CryptoStreamMode
            // Obtenemos los bytes que representan el mensaje a encriptar
            byte[] textoPlano = Encoding.Default.GetBytes(mensajeSinEncriptar);
            // Creamos un MemoryStream
            MemoryStream memoryStream = new MemoryStream();
            // Cualquier operación de encriptación/desencriptación hara que la clase
            // que implemente el algoritmo simétrico genere una nueva clave e IV
            // si dichos valores no han sido establecidos
            // Creamos el CryptoStream
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encriptador, CryptoStreamMode.Write);
            // Escribimos el textoPlano hacia el CryptoStream
            cryptoStream.Write(textoPlano, 0, textoPlano.Length);
            // Terminamos la operación de encriptación.
            cryptoStream.FlushFinalBlock();
            // Liberamos.
            memoryStream.Close();
            cryptoStream.Close();
            // Obtenemos el texto cifrado del MemoryStream
            return memoryStream.ToArray();
        }

        public static byte[] Desencriptar(byte[] mensajeEncriptado, SymmetricAlgorithm algoritmo)
        {
            int numeroBytesDesencriptados = 0;
            // La clase SymmetricAlgorithm delega el proceso de desencriptación de datos
            // Una instancia de ICryptoTransform transforma texto plano en texto cifrado o vice versa.
            // Las siguiente sentencia demuestra como crear transformaciones usando CreateDecryptor.
            byte[] mensajeDesencriptado = new byte[mensajeEncriptado.Length];
            // Crear una ICryptoTransform que puede ser usada para desencriptar datos
            ICryptoTransform desencriptador = algoritmo.CreateDecryptor();
            // Procedemos a descifrar el mensaje
            MemoryStream memoryStream = new MemoryStream(mensajeEncriptado);
            // Creamos el CryptoStream
            CryptoStream cryptoStream = new CryptoStream(memoryStream, desencriptador, CryptoStreamMode.Read);
            // Decrypting data and get the count of plain text bytes.
            numeroBytesDesencriptados = cryptoStream.Read(mensajeDesencriptado, 0, mensajeDesencriptado.Length);
            // Liberamos recursos.
            memoryStream.Close();
            cryptoStream.Close();
            return mensajeDesencriptado;
        }

        public static string Descifrar(byte[] mensajeDesencriptado)
        {
            string mensajeDescifrado = Encoding.UTF8.GetString(mensajeDesencriptado);
            return mensajeDescifrado;
        }
    }
}
