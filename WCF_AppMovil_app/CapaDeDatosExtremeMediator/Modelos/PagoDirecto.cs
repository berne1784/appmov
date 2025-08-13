using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosExtremeMediator.Modelos
{
    public class PagoDirectoResp
    {
        public string numTrans { get; set; }
        public string codTRansaccion { get; set; }
        
        public string responseNotif { get; set; }
    }
    public class InstitucionPD
    {
        public string cuenta { get; set; }
        public string desc { get; set; }
        public string codigo { get; set; }
    }

    public class ComisionPD
    {
        public string comision { get; set; }
    }

    public class CuentasTransferenciaPD
    {
        public string sNumId { get; set; }
        public string sCodSocio { get; set; }
        public string sTipo { get; set; }
        public string sAliasCuentaDest { get; set; }
        public string sNomInstExt { get; set; }
        public string sNomBeneficiario { get; set; }
        public string sTipoIdBenefi { get; set; }
        public string iddestino { get; set; }
        public string sTipoCtaBenefi { get; set; }
        public string sNumCuentaBenefi { get; set; }
        public string sEmail { get; set; }
        public string codInsti { get; set; }
        public string txtTelefono { get; set; }
        public string desctipcta { get; set; }
    }

}
