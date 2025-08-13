using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosReimpresionComprobantes
{

    public class clsUtilsReimpresionComprobantes
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /**
        * Metodo para enmascarar cuentas bancarias y números de tarjetas
        */
        public string emascararCuentas(string cta)
        {
            string ctaenmascarada = "";
            try
            {
                //Variables Generales
                string ctaAux = cta;
                int tamanioCtaAux = cta.Length;
                string startCta = "";
                string endCta = "";
                int tamanioMainCta = 0;
                string mainCta = "";

                if (tamanioCtaAux >= 14) //--OK
                {
                    startCta = ctaAux.Substring(0, 4);
                    endCta = ctaAux.Substring(ctaAux.Length - 4, 4);
                    tamanioMainCta = tamanioCtaAux - startCta.Length - endCta.Length;
                }
                else if (tamanioCtaAux >= 10 && tamanioCtaAux < 14) //--OK
                {
                    startCta = ctaAux.Substring(0, 3);
                    endCta = ctaAux.Substring(ctaAux.Length - 3, 3);
                    tamanioMainCta = tamanioCtaAux - startCta.Length - endCta.Length;
                }
                else if (tamanioCtaAux >= 6 && tamanioCtaAux < 10) //--OK
                {
                    startCta = ctaAux.Substring(0, 2);
                    endCta = ctaAux.Substring(ctaAux.Length - 2, 2);

                    if (tamanioCtaAux == 6)
                    {
                        tamanioMainCta = tamanioCtaAux - startCta.Length;

                    }
                    else if (tamanioCtaAux == 7)
                    {
                        tamanioMainCta = tamanioCtaAux - startCta.Length - 1;
                    }
                    else if (tamanioCtaAux == 8)
                    {
                        tamanioMainCta = tamanioCtaAux - startCta.Length - endCta.Length;
                    }
                    else if (tamanioCtaAux == 9)
                    {
                        tamanioMainCta = tamanioCtaAux - startCta.Length - 2;
                    }
                }
                else if (tamanioCtaAux >= 4 && tamanioCtaAux < 6) //--OK
                {
                    startCta = ctaAux.Substring(0, 1);
                    endCta = ctaAux.Substring(ctaAux.Length - 2, 2);

                    if (tamanioCtaAux == 4)
                        tamanioMainCta = tamanioCtaAux - startCta.Length + 2;

                    if (tamanioCtaAux == 5)
                        tamanioMainCta = tamanioCtaAux - startCta.Length + 1;
                }
                else if (tamanioCtaAux >= 3 && tamanioCtaAux < 4)//--OK
                {
                    startCta = ctaAux.Substring(0, 2);
                    endCta = ctaAux.Substring(ctaAux.Length - 1, 1);
                    tamanioMainCta = tamanioCtaAux - endCta.Length + 3;
                }
                else if (tamanioCtaAux <= 2 && tamanioCtaAux > 0) //--OK
                {
                    if (tamanioCtaAux == 2)
                    {
                        startCta = ctaAux.Substring(0, 1);
                        endCta = ctaAux.Substring(ctaAux.Length - 1, 1);
                        tamanioMainCta = tamanioCtaAux - endCta.Length + 5;
                    }

                    if (tamanioCtaAux == 1)
                    {
                        tamanioMainCta = 7;
                        for (int j = 0; j < tamanioMainCta; j++)
                        {
                            mainCta += "X";
                        }

                        ctaenmascarada = mainCta + cta;
                        return ctaenmascarada;
                    }
                }
                else
                {
                    ctaenmascarada = "00000000";
                    return ctaenmascarada;
                }

                for (int j = 0; j < tamanioMainCta; j++)
                {
                    mainCta += "X";
                }

                ctaenmascarada = startCta + mainCta + endCta;

                return ctaenmascarada;
            }
            catch (Exception ex)
            {
                string forma = "EXCEPTION : ENMASCARAR CUENTAS";
                string mensaje = "OCURRIO UN ERROR AL MOMENTO DE ENMASCARAR LA CUENTA";

                log.Error("|FORMA: " + forma + " |MENSAJE: " + mensaje + " |ERROR: " + ex + "\n\n");

                return ctaenmascarada;
            }
        }
    }
}
