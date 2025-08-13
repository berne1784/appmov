using CapaDatos;
using CapaDeDatosExtremeMediator;
using CapaDeDatosExtremeMediator.Modelos.Cisnergia;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using CapaDeDatosExtremeMediator.Modelos;


/// <summary>
/// Descripción breve de DataConsulta
/// </summary>
public class DataConsulta
{
    string[] datosConexionBD = new string[3];
    public DataConsulta()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
    public void Conexion()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }

    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }

    public void ObtenertramaCisnergia(out string sMensajeError, out string sParametros)
    {

        string cajaExterna, oficinaExterna, grupoExterna;
        sMensajeError = "";
        sParametros = "";
        string sPVError, sError;
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsdb.tramaCisnergia("102", out sPVError, out sError);

            //DataSet ds = (new clsProcedimientosEM((objGeneral)Session["servidor"])).tramaCisnergia(sCodigoIP, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        cajaExterna = ds.Tables[0].Rows[0]["CAJAEXTERNA"].ToString();
                        oficinaExterna = ds.Tables[0].Rows[0]["OFICINAEXTERNA"].ToString();
                        grupoExterna = ds.Tables[0].Rows[0]["GRUPOEXTERNA"].ToString();

                        ParametrosCisnergia sParametrosJson = new ParametrosCisnergia();
                        sParametrosJson.scpCajaReferID = cajaExterna;
                        sParametrosJson.scpOfficeReferID = oficinaExterna;
                        sParametrosJson.scpPayGroupReferID = grupoExterna;

                        sParametros = encriptarJson(sParametrosJson);
                    }
                    else
                        sMensajeError = "No existe configurado la información de oficina y caja externa. Informar a Sistemas";
                }
                else
                    sMensajeError = sPVError;
            }
            else
                sMensajeError = sError;
        }
        catch (Exception ex)
        {
            sMensajeError = "Ocurrio un error al momento de obtener cajas para cisnergia " + ex;            
        }
    }

    public void obtenerFechaSistema(string fechaReal, out string fechaSistema, out string sMensajeError)
    {
        sMensajeError = "";
        fechaSistema = "";
        string sError, sfechaSistema, sPVError;
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);

            DataSet dsFecha = clsdb.obtenerFecha("102", fechaReal, out sfechaSistema, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                    fechaSistema = sfechaSistema;
                else
                    sMensajeError = "Ocurrió un error, por favor inténtelo nuevamente.";
            }
            else
                sMensajeError = "Ocurrió un error en BANRED, por favor inténtelo nuevamente";
        }
        catch (Exception ex)
        {
            sMensajeError = "Ocurrió un error por favor inténtelo nuevamente";
        } 
    }

    public void agregarpagoTranvia(List<Rubros> rubros,string tarifas, string numeroTicket, string total, string estado, string dataTranvia,
            string fechaRegistro, string fechaInicio, string fechaFin, string tramaQr, string mensaje, string codigoSocio, string numeroTransaccion, string Id_transaccion_Municipio, string Id_transaccion_ifi,string Id_transaccion_municipio_ticket, out string sPVError, out string sError,out string sMensajeError)
    {
        sPVError = "";
        sError = "";
        sMensajeError = "";
        string sid = "";
        try
        {
            Conexion();            
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsFecha = clsdb.agregarpagoTranvia(tarifas, numeroTicket,  total,  estado,  dataTranvia,
             fechaRegistro,  fechaInicio,  fechaFin,  tramaQr,  mensaje,  codigoSocio,  numeroTransaccion, Id_transaccion_Municipio, Id_transaccion_ifi, Id_transaccion_municipio_ticket,out sPVError, out sError, out sid);
            
            if (sPVError.Length != 0)
            {
                sMensajeError = "Ocurrió un error en Tranvia, por favor inténtelo nuevamente " + sPVError;
                return;

            }
            if (sError.Length != 0)
            {
                sMensajeError = "Ocurrió un error al Tranvia, por favor inténtelo nuevamente" + sError;
                return;
            }
            if (sid == "0")
            {
                sMensajeError = "Ocurrió un error del Tranvia, por favor inténtelo nuevamente" + sMensajeError;
                return;

            }

            //Aqui se debe gardar el detalle
           
            foreach (Rubros i in rubros)
            {
                clsConsultaDBem clsdb2 = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsFecha2 = clsdb2.agregarpagoTranviaDetalle(i.DeudaId, i.direccion, i.Valor, i.descripcion,i.impuestoNom, sid, out sError, out sPVError);
                if (sPVError.Length != 0)
                {
                    sMensajeError = "Ocurrió un error en Tranvia, por favor inténtelo nuevamente";
                    return;
                }
                if (sError.Length != 0)
                {
                    sMensajeError = "Ocurrió un error en Tranvia, por favor inténtelo nuevamente";
                    return;
                }
                if (sid == "0")
                {
                    sMensajeError = "Ocurrió un error en Tranvia, por favor inténtelo nuevamente";
                    return;

                }
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Ocurrió un error por favor inténtelo nuevamente";
        }
    }

    public void AuditoriaTranvia(string tipo_servicio, string codigo_servicio, string procedimiento, string error_log, string trama,string codigo_movimiento)
    {
        string sPVError = "";
        string sError = "";
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsFecha = clsdb.AuditoriaPagosExtreme(tipo_servicio, codigo_servicio, error_log, procedimiento, trama, codigo_movimiento, out sError, out sPVError);
           
        }
        catch (Exception ex)
        {
            sPVError = "Ocurrió un error por favor inténtelo nuevamente";
            sError = "Ocurrió un error por favor inténtelo nuevamente";
        }
    }


    public DataSet DeudaSocio(string codigo_socio)
    {
        string sPVError = "";
        string sError = "";
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dscreditos = clsdb.deudaSocio(codigo_socio,out sError, out sPVError);
            return dscreditos;
        }
        catch (Exception ex)
        {
            sPVError = "Ocurrió un error por favor inténtelo nuevamente";
            sError = "Ocurrió un error por favor inténtelo nuevamente";
            return null;
        }
    }

    public DataSet updateDeudaSocio(string numCredito,string paramtro )
    {
        string sPVError = "";
        string sError = "";
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsFecha = clsdb.updateSocioDeuda(numCredito, paramtro,out sError, out sPVError);
            return dsFecha;
        }
        catch (Exception ex)
        {
            sPVError = "Ocurrió un error por favor inténtelo nuevamente";
            sError = "Ocurrió un error por favor inténtelo nuevamente";
            return null;
        }
    }


    public string diasmaximocompaBoletosPromo(string codigo_socio)
    {
        string sPVError = "";
        string dias = "";
        try
        {
            Conexion();
            clsConsultaWSem clsws = new clsConsultaWSem();
            clsConsultaDBem clsdb = new clsConsultaDBem(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsFecha = clsdb.diasmaximocompaBoletosPromo(codigo_socio, out dias, out sPVError);
            return dias;
        }
        catch (Exception ex)
        {
            sPVError = "Ocurrió un error por favor inténtelo nuevamente";
            dias = "1";
            return dias;
        }
    }


}