using CapaModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    public class clsRespuestasJSONModelTC
    {

    }

    public class clsRespuestaJSONRequisitos
    {
        public clsRespuestasJSON sRespuesta { set; get; }
        public List<RequisitosModeloTC> requisitos { set; get; }
    }

}
