using CapaModelo;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

using CapaDatos;
using CapaCorreos;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class ExtremeMediatorService : IExtremeMediatorService
{

    string[] datosConexionBD = new string[3];
    const string CODIGOIP = "4";
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    clsRespuestasJSON<DataComision> IExtremeMediatorService.ConsultaComision(string entidad)
    {
        clsRespuestasJSON<DataComision> respt = new clsRespuestasJSON<DataComision>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        DataComision resp = new DataComision();
        string sPVError, sError;
        try
        {
            Conexion();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.Cuentas(entidad, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        resp.codCuentas = ds.Tables[0].Rows[0]["cod_cuentas"].ToString();
                        resp.idEdentidad = ds.Tables[0].Rows[0]["id_entidad"].ToString();
                        resp.cuenNumeroCuenta = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                        resp.ctaCteIfi = ds.Tables[0].Rows[0]["cta_cte_ifi"].ToString();
                        resp.ctaCteIp = ds.Tables[0].Rows[0]["cta_cte_ip"].ToString();
                        resp.docAprobacionBce = ds.Tables[0].Rows[0]["documento_aprobacion_bce"].ToString();
                        resp.valorPorcRubro = ds.Tables[0].Rows[0]["valor_porc_rubro"].ToString();
                        resp.valorComision = ds.Tables[0].Rows[0]["valor_comision"].ToString();

                        respt.sRespuesta.CodigoError = "0";
                        respt.sRespuesta.TipoError = sError;
                        respt.sRespuesta.DescripcionError = sPVError;
                        respt.sPayload = resp;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            respt.sRespuesta.CodigoError = "ERROR";
            respt.sRespuesta.TipoError = "Exception : CREDENCIALES";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>";
        }
        return respt;
    }

    clsRespuestasJSON<List<OpcionesPago>> IExtremeMediatorService.ConsultaOpcionesPago(string codigoEntidad)
    {

        clsRespuestasJSON<List<OpcionesPago>> respt = new clsRespuestasJSON<List<OpcionesPago>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };

        #region Mensaje de Mantenimiento Empresa Electrica EERSSA LOJA
        if (codigoEntidad.Equals("102"))
        {
            var recursosCommonsService = new RecursosCommonsService();
            var respMantenimiento = recursosCommonsService.GetMensajeMantenimiento("HORA_MANT_EMPELECTRICA", "MANTENIMIENTO_EMPELECTRICA", "1", "102");
            if (respMantenimiento.CodigoError == "0" && respMantenimiento.TipoError == "OK")
            {
                respt.sRespuesta.CodigoError = "333";
                respt.sRespuesta.TipoError = "INFO";
                respt.sRespuesta.DescripcionError = respMantenimiento.DescripcionError;
                respt.sPayload = null;
                return respt;
            }
        }
        #endregion Mensaje de Mantenimiento Empresa Electrica

        DataPago dataPago = new DataPago();
        List<OpcionesPago> opcionespago = new List<OpcionesPago>();
        string sMensajeError, sEtiqueta;
        dataPago.getProductosEntidad(codigoEntidad, out sMensajeError, out sEtiqueta, out opcionespago);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = "OK";
            respt.sPayload = opcionespago;
        }
        else
        {
            respt.sRespuesta.CodigoError = "ERROR";
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;
    }

    clsRespuestasJSON<List<Favorito>> IExtremeMediatorService.ConsultaFavoritosPago(string codigoSocio, string codigoProducto)
    {
        clsRespuestasJSON<List<Favorito>> respt = new clsRespuestasJSON<List<Favorito>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };
        DataPago dataPago = new DataPago();
        List<Favorito> favoritos = new List<Favorito>();
        string sMensajeError, sEtiqueta;
        dataPago.getFavoritosPago(codigoSocio, codigoProducto, out sMensajeError, out sEtiqueta, out favoritos);

        if (sEtiqueta.Length == 0 && sMensajeError.Length == 0)
        {
            respt.sRespuesta.CodigoError = "OK";
            respt.sPayload = favoritos;
        }
        else
        {
            respt.sRespuesta.CodigoError = "ERROR";
            respt.sRespuesta.DescripcionError = sMensajeError;
            respt.sRespuesta.TipoError = sEtiqueta;
        }
        return respt;

        throw new NotImplementedException();
    }

    clsRespuestasJSON IExtremeMediatorService.MantenimienoFavoritosPago(string codigoFavSocio, string codigoSocio, string codigoProducto, string numSecuencia, string descripcion, string opcion)
    {
        clsRespuestasJSON respt = new clsRespuestasJSON();
        respt.CodigoError = "0";
        respt.DescripcionError = "";
        respt.TipoError = "";

        string sMensajeError, sEtiqueta;

        DataPago dataPago = new DataPago();
        dataPago.mantenimientoFavoritosPago(codigoFavSocio, codigoSocio, codigoProducto, numSecuencia, descripcion, opcion, out sMensajeError, out sEtiqueta);

        if (sMensajeError == "OK")
        {
            respt.CodigoError = "OK";
            respt.DescripcionError = sEtiqueta;
            respt.TipoError = sMensajeError;
        }
        else
        {
            respt.CodigoError = "ERROR";
            respt.DescripcionError = sEtiqueta;
            respt.TipoError = sMensajeError;
        }

        return respt;
    }
}
