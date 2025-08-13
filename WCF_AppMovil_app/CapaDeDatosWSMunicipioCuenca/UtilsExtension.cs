using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosWSMunicipioCuenca
{
    public static class UtilsExtension
    {
        public static string toStrinNumber(this string dato)
        {
            try
            {
                Convert.ToDecimal(dato);
                return dato;
            }
            catch (Exception ex)
            {
                return "0";
            }
        }
    }
}
