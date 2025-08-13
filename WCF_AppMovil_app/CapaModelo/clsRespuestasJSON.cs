using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsRespuestasJSON
    {
        public string CodigoError { get; set; }
        public string TipoError { get; set; }
        public string DescripcionError { get; set; }

        public static clsRespuestasJSON Build()
        {
            return new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "",
                DescripcionError = ""
            };
        }
    }

    public class clsRespuestasJSON<Type>
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public Type sPayload { get; set; }

        public static clsRespuestasJSON<Type> Build()
        {
            return new clsRespuestasJSON<Type>
            {
                sRespuesta = clsRespuestasJSON.Build(),
                sPayload = default(Type)
            };
        }
    }
}
