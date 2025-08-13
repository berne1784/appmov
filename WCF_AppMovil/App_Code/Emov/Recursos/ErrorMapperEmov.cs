using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ErrorMapperEmov
/// </summary>
public static class ErrorMapperEmov
{
    public static string ObtenerSugerencia(string xError, List<ErrorEmov> listaErrores)
    {
        string sugerencia = "Sin sugerencia.";
        if(listaErrores != null && listaErrores.Count > 0)
        {
            for(int i=0; i<listaErrores.Count; i++)
            {
                if(listaErrores[i].Codigo == xError)
                {
                    sugerencia = listaErrores[i].Sugerencia;
                    break;
                }
            }
        }

        return sugerencia;
    }
}