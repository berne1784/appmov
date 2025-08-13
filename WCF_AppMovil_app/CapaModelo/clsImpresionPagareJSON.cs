using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class clsImpresionPagareJSON
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public string monto_real {get; set;}
        public string num_cuotas {get; set;}
        public string fecha_credito {get; set;}
        public string descripcion_dir_socio {get; set;}
        public string ciudad {get; set;}
        public string tasa_interes {get; set;}
    }

    public class clsImpSocioPagare
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public string estado_civil { get; set; }
        public string ape_paterno_cony { get; set; }
        public string ape_materno_cony { get; set; }
        public string nombres_cony { get; set; }
        public string cedula_cony { get; set; }
        public string firma_cony { get; set; }
    }

    public class clsImpGarantesPagare
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public string codigo_estado_civil {get; set;}
        public string firma_cony {get; set;}
        public string apellido_nombre {get; set;}
        public string nombres_apellidos_cony {get; set;}
        public string codigo_num_id {get; set;}
        public string cedula_cony {get; set;}
    }
}
