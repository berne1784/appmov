using CapaConsultas;
using CapaDatos;
using CapaDeDatosWSMunicipioCuenca;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Web.Script.Serialization;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "EncuestasService" en el código, en svc y en el archivo de configuración a la vez.
public class MunicipioCuencaService : IMunicipioCuencaService
{
    private string sError, sPVError, mensajeError;
    CultureInfo culture = new CultureInfo("es-MX");
    //***************************Conexion************************************    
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

    #region CONSULTA
    public clsRespuestasJSON<List<clsConsultaDatos>> Consulta(string sIdentificacion, string sMaquina)
    {
        clsRespuestasJSON<List<clsConsultaDatos>> Respuesta = new clsRespuestasJSON<List<clsConsultaDatos>>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        #region Mensaje de Mantenimiento
        var recursosCommonsService = new RecursosCommonsService();
        clsRespuestasJSON respMantenimiento = new clsRespuestasJSON() { CodigoError = "0", TipoError = "" };
        respMantenimiento = recursosCommonsService.GetMensajeMantenimiento("HORA_MANT_MCUENCA", "MANTENIMIENTO_MCUENCA", "1", "103");
        if (respMantenimiento.CodigoError == "0" && respMantenimiento.TipoError == "OK")
        {
            Respuesta.sRespuesta.CodigoError = "666";
            Respuesta.sRespuesta.TipoError = "MANTENIMIENTO";
            Respuesta.sRespuesta.DescripcionError = respMantenimiento.DescripcionError;
            return Respuesta;
        }
        #endregion Mensaje de Mantenimiento

        List<clsConsultaDatos> Datos = new List<clsConsultaDatos>();
        List<clsConsultaRubros> Rubros = new List<clsConsultaRubros>();

        string sURL, sCodigoProductoTRXServicio, sCodigoTransaTRXServcio, sCodigoCoceptoTRXServicio, sCodigoProductoTRSComision,
               sCodigoTransaTRXComision, sCodigoConceptoTRXComision, sValorPorcentaje, sCuenNumeroCuenta, sCodigoConceptoIngreso, sCodigoProductoTRXEmpresaElec,
               sCodigoTransaTRXEmpresaElec, sCodigoConceptoTRXEmpresaElec, sIdentificacionEmpresEletrica, sHoraRecaudacion, sEtiqueta, sStatusCode,
               sResultInfo, sDatos, sSecuencia, sAdquirente, sTerminal, sMensajeError;

        DataSet dsRubros, ds = new DataSet();
        Decimal sValorComision;
        try
        {
            CredencialesWS(out sURL, out sAdquirente, out sTerminal, out sCodigoProductoTRXServicio, out sCodigoTransaTRXServcio, out sCodigoCoceptoTRXServicio,
                            out sCodigoProductoTRSComision, out sCodigoTransaTRXComision, out sCodigoConceptoTRXComision,
                            out sValorPorcentaje, out sCuenNumeroCuenta, out sCodigoConceptoIngreso, out sValorComision,
                            out sCodigoProductoTRXEmpresaElec, out sCodigoTransaTRXEmpresaElec, out sCodigoConceptoTRXEmpresaElec,
                            out sIdentificacionEmpresEletrica, out sHoraRecaudacion, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                (new clsConsumoWS()).ConsultaWS(sURL + "/" + sIdentificacion, out sStatusCode, out sResultInfo, out sDatos, out sMensajeError);
                if (sMensajeError.Length == 0)
                {
                    if (sStatusCode == "OK")
                    {
                        sDatos = @"{ ""clsJson"":" + sDatos + "}";
                        var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsDatosConsulta>(sDatos);

                        DataTable data = ToDataTable(sDatosLDAP.clsJson);

                        GuardarInfoConsulta(sIdentificacion, sMaquina, data, out sSecuencia, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            CargarDatos("CAB", int.Parse(sSecuencia), "", "", data.Rows[0]["indentificacion"].ToString(), out ds, out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length == 0)
                            {
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    CargarDatosDet(ds.Tables[0].Rows[i]["id_consulta"].ToString(), ds.Tables[0].Rows[i]["codigorubro"].ToString(),
                                                       ds.Tables[0].Rows[i]["clavecatastral"].ToString(), out dsRubros, out sMensajeError, out sEtiqueta);
                                    if (sMensajeError.Length == 0)
                                    {
                                        Rubros = new List<clsConsultaRubros>();

                                        for (int j = 0; j < dsRubros.Tables[0].Rows.Count; j++)
                                        {
                                            Rubros.Add(new clsConsultaRubros()
                                            {
                                                id_consulta = int.Parse(dsRubros.Tables[0].Rows[j]["id_consulta"].ToString()),
                                                id_contribuyente = dsRubros.Tables[0].Rows[j]["id_contribuyente"].ToString(),
                                                abonos = decimal.Parse(dsRubros.Tables[0].Rows[j]["abonos"].ToString()),
                                                anio = int.Parse(dsRubros.Tables[0].Rows[j]["anio"].ToString()),
                                                clavecatastral = dsRubros.Tables[0].Rows[j]["clavecatastral"].ToString(),
                                                codgrupo = dsRubros.Tables[0].Rows[j]["codgrupo"].ToString(),
                                                codigorubro = dsRubros.Tables[0].Rows[j]["codigorubro"].ToString(),
                                                descuento = decimal.Parse(dsRubros.Tables[0].Rows[j]["descuento"].ToString()),
                                                direccion = dsRubros.Tables[0].Rows[j]["direccion"].ToString(),
                                                exoneracion = decimal.Parse(dsRubros.Tables[0].Rows[j]["exoneracion"].ToString()),
                                                fechaemision = dsRubros.Tables[0].Rows[j]["fechaemision"].ToString(),
                                                intereses = decimal.Parse(dsRubros.Tables[0].Rows[j]["intereses"].ToString()),
                                                nombre = dsRubros.Tables[0].Rows[j]["nombre"].ToString(),
                                                nombrerubro = dsRubros.Tables[0].Rows[j]["nombrerubro"].ToString(),
                                                porcentajeexoneracion = decimal.Parse(dsRubros.Tables[0].Rows[j]["porcentajeexoneracion"].ToString()),
                                                recargo = decimal.Parse(dsRubros.Tables[0].Rows[j]["recargo"].ToString()),
                                                titulo = dsRubros.Tables[0].Rows[j]["titulo"].ToString(),
                                                totalapagar = decimal.Parse(dsRubros.Tables[0].Rows[j]["totalapagar"].ToString()),
                                                valoremision = decimal.Parse(dsRubros.Tables[0].Rows[j]["valoremision"].ToString()),
                                                id_clave_catastral = dsRubros.Tables[0].Rows[j]["id_clave_catastral"].ToString(),
                                                clave = dsRubros.Tables[0].Rows[j]["clave"].ToString(),
                                                num_registro = int.Parse(dsRubros.Tables[0].Rows[j]["num_registro"].ToString()),
                                            });
                                        }
                                    }
                                    else
                                    {
                                        Respuesta.sRespuesta.CodigoError = "1";
                                        Respuesta.sRespuesta.DescripcionError = sMensajeError;
                                        Respuesta.sRespuesta.TipoError = sEtiqueta;

                                        return Respuesta;
                                    }

                                    Datos.Add(new clsConsultaDatos()
                                    {
                                        id_consulta = int.Parse(ds.Tables[0].Rows[i]["id_consulta"].ToString()),
                                        clavecatastral = ds.Tables[0].Rows[i]["clavecatastral"].ToString(),
                                        codigorubro = ds.Tables[0].Rows[i]["codigorubro"].ToString(),
                                        nombrerubro = ds.Tables[0].Rows[i]["nombrerubro"].ToString(),
                                        total_pagar_rub = Convert.ToDecimal(ds.Tables[0].Rows[i]["total_pagar_rub"].ToString()),
                                        clave = ds.Tables[0].Rows[i]["clave"].ToString(),
                                        nombreContribuyente = data.Rows[0]["nombre"].ToString(),
                                        identificacionContribuyente = data.Rows[0]["indentificacion"].ToString(),
                                        valorComision = sValorComision,
                                        ConsutaRubros = Rubros
                                    });
                                }
                            }
                            else
                            {
                                Respuesta.sRespuesta.CodigoError = "2";
                                Respuesta.sRespuesta.DescripcionError = sMensajeError;
                                Respuesta.sRespuesta.TipoError = sEtiqueta;

                                return Respuesta;
                            }
                        }
                        else
                        {
                            Respuesta.sRespuesta.CodigoError = "6";
                            Respuesta.sRespuesta.DescripcionError = sMensajeError;
                            Respuesta.sRespuesta.TipoError = sEtiqueta;

                            return Respuesta;
                        }

                    }
                    else
                    {
                        var sDatosLDAP = new JavaScriptSerializer().Deserialize<RespuestaError>(sDatos);

                        Respuesta.sRespuesta.CodigoError = "7";
                        Respuesta.sRespuesta.DescripcionError = sStatusCode + " " + sDatosLDAP.mensaje;
                        Respuesta.sRespuesta.TipoError = "MENSAJE";

                        return Respuesta;
                    }
                }
                else
                {
                    Respuesta.sRespuesta.CodigoError = "4";
                    Respuesta.sRespuesta.DescripcionError = sMensajeError;
                    Respuesta.sRespuesta.TipoError = sEtiqueta;

                    return Respuesta;
                }

                Respuesta.sRespuesta.CodigoError = "0";
                Respuesta.sRespuesta.DescripcionError = "";
                Respuesta.sRespuesta.TipoError = "OK";

                Respuesta.sPayload = Datos;

                return Respuesta;
            }
            else
            {
                Respuesta.sRespuesta.CodigoError = "5";
                Respuesta.sRespuesta.DescripcionError = sMensajeError;
                Respuesta.sRespuesta.TipoError = sEtiqueta;

                return Respuesta;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            Respuesta.sRespuesta.CodigoError = "99";
            Respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            Respuesta.sRespuesta.TipoError = "Exception : CONSULTA";

            return Respuesta;
        }
    }

    private void CredencialesWS(out string sURL, out string sAdquirente, out string sTerminal, out string sCodigoProductoTRXServicio, out string sCodigoTransaTRXServcio, out string sCodigoCoceptoTRXServicio,
                                out string sCodigoProductoTRSComision, out string sCodigoTransaTRXComision, out string sCodigoConceptoTRXComision,
                                out string sValorPorcentaje, out string sCuenNumeroCuenta, out string sCodigoConceptoIngreso, out Decimal sValorComision,
                                out string sCodigoProductoTRXEmpresaElec, out string sCodigoTransaTRXEmpresaElec, out string sCodigoConceptoTRXEmpresaElec,
                                out string sIdentificacionEmpresEletrica, out string sHoraRecaudacion, out string sMensajeError, out string sEtiqueta)
    {
        sURL = "";
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        sCodigoProductoTRXServicio = ""; sCodigoTransaTRXServcio = ""; sCodigoCoceptoTRXServicio = "";
        sCodigoProductoTRSComision = ""; sCodigoTransaTRXComision = ""; sCodigoConceptoTRXComision = "";
        sValorPorcentaje = ""; sCuenNumeroCuenta = ""; sCodigoConceptoIngreso = ""; sAdquirente = "";
        sTerminal = "";

        sCodigoProductoTRXEmpresaElec = "";
        sCodigoTransaTRXEmpresaElec = "";
        sCodigoConceptoTRXEmpresaElec = "";
        sIdentificacionEmpresEletrica = "";
        sHoraRecaudacion = "";
        sValorComision = 0;

        try
        {
            Conexion();
            DataSet ds = (new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).DatosTransaccionesAPP("1", CODIGOIP, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["URL"].ToString().Length != 0 && ds.Tables[0].Rows[0]["ADQUIRIENTE"].ToString().Length != 0 &&
                           ds.Tables[0].Rows[0]["TERMINAL"].ToString().Length != 0)
                        {
                            sURL = ds.Tables[0].Rows[0]["URL"].ToString();
                            sAdquirente = ds.Tables[0].Rows[0]["ADQUIRIENTE"].ToString();
                            sTerminal = ds.Tables[0].Rows[0]["TERMINAL"].ToString();

                            sCodigoProductoTRXServicio = ds.Tables[0].Rows[0]["codigo_producto_serv"].ToString();
                            sCodigoTransaTRXServcio = ds.Tables[0].Rows[0]["codigo_transaccion_serv"].ToString();
                            sCodigoCoceptoTRXServicio = ds.Tables[0].Rows[0]["codigo_concepto_serv"].ToString();

                            sCodigoProductoTRSComision = ds.Tables[0].Rows[0]["codigo_producto_comi"].ToString();
                            sCodigoTransaTRXComision = ds.Tables[0].Rows[0]["codigo_transaccion_comi"].ToString();
                            sCodigoConceptoTRXComision = ds.Tables[0].Rows[0]["codigo_concepto_comi"].ToString();

                            sCodigoProductoTRXEmpresaElec = ds.Tables[0].Rows[0]["codigo_producto_nc_ee"].ToString();
                            sCodigoTransaTRXEmpresaElec = ds.Tables[0].Rows[0]["codigo_transaccion_nc_ee"].ToString();
                            sCodigoConceptoTRXEmpresaElec = ds.Tables[0].Rows[0]["codigo_concepto_nc_ee"].ToString();
                            sIdentificacionEmpresEletrica = ds.Tables[0].Rows[0]["identificacion"].ToString();

                            sValorComision = Decimal.Parse(ds.Tables[0].Rows[0]["valor_comision"].ToString());
                            sValorPorcentaje = ds.Tables[0].Rows[0]["valor_porcentaje"].ToString();
                            sCuenNumeroCuenta = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                            sCodigoConceptoIngreso = ds.Tables[0].Rows[0]["codigo_concepto_ingreso"].ToString();

                            sHoraRecaudacion = ds.Tables[0].Rows[0]["hora_recaudacion"].ToString();
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE 1";
                            sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : CREDENCIALES";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private DataTable ToDataTable<T>(IEnumerable<T> collection)
    {
        DataTable newDataTable = new DataTable();
        Type impliedType = typeof(T);
        PropertyInfo[] _propInfo = impliedType.GetProperties();
        foreach (PropertyInfo pi in _propInfo)
            newDataTable.Columns.Add(pi.Name, pi.PropertyType);

        foreach (T item in collection)
        {
            DataRow newDataRow = newDataTable.NewRow();
            newDataRow.BeginEdit();
            foreach (PropertyInfo pi in _propInfo)
                newDataRow[pi.Name] = pi.GetValue(item, null);
            newDataRow.EndEdit();
            newDataTable.Rows.Add(newDataRow);
        }
        return newDataTable;

    }

    private void GenerarSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).SecuenciaConsulta(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CargarDatos(string sTipoBusqueda, int sIDConsulta, string sCodigoRubro, string sClaveCatastral, string sNumeroIDContri,
                             out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            Conexion();
            DataSet ds = ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosRubros(sTipoBusqueda, Convert.ToString(sIDConsulta), sCodigoRubro, sClaveCatastral, sNumeroIDContri, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dsOUT = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : DATOS RUBROS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS RUBROS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : DATOS RUBROS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CargarDatosDet(string sIDConsulta, string sCodigoRubro, string sClaveCatastral, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            Conexion();
            DataSet ds = ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosRubrosDet(sIDConsulta, sCodigoRubro, sClaveCatastral, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dsOUT = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : DATOS RUBROS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS RUBROS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : DATOS RUBROS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarInfoConsulta(string sIdentificacion, string sMaquina, DataTable dt, out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        DataSet ds = null;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            GenerarSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            if (sSecuencia.Length == 0)
            {
                sMensajeError = "No existe la secuencia de la consulta.";
                return;
            }


            if ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).GuardarInformacionConsulta(sSecuencia, sIdentificacion, "1",
                                                                            "1", "1",
                                                                            "3", sMaquina,
                                                                            dt, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR INFO. CONSULTA";
                    sMensajeError = sPVError;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR INFO. CONSULTA";
                sMensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception :  GUARDAR INFO. CONSULTA";
            sMensajeError = "Ha ocurrido un error al momento de guardar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    #region PAGO
    public clsRespuestasJSON<secuenciaPago> Guardar(string NumeroCuentaSocio, string Referencia, string SecuenciaConsulta, string IdentificacionContribuyente, string NombreContribuyente,
                                                           Decimal TotalRubros, Decimal ValorComision, Decimal TotalPagar, string Maquina, string Plataforma, List<RequestPagoDetalleMunicipio> Detalle)
    {
        string sMensajeErrorFuncion, sMensajeErrorOut, sEtiqueta, sDevFecha, sDevConcep, sDevNumeTransaccion, sDevFechaComi, sDevConcepComi, sDevNumeTransaccionComi,
            sTipoID = "", sDevFechaSERV, sDevConcepSERV, sDevNumeTransaccionSERV, sAutorizacion, sCodigoError, sDescripcionError,
               sPorcentaje, sURL, sCodigoProductoTRXServicio, sCodigoTransaTRXServcio, sCodigoCoceptoTRXServicio, sCodigoProductoTRSComision,
               sCodigoTransaTRXComision, sCodigoConceptoTRXComision, sValorPorcentaje, sCuenNumeroCuenta, sCodigoConceptoIngreso, sCodigoProductoTRXNotaCred,
               sCodigoTransaTRXNotaCred, sCodigoConceptoTRXNotaCred, sIdentificacionEmpresEletrica, sHoraRecaudacion, sAdquirente, sTerminal, sPVError = "", sError = "",
               sSocio, sTelefono, sEmail, sSecuenciaPago, sMensajeError;

        DataSet ds;
        RequestPagoDetalleMunicipio Rubros = new RequestPagoDetalleMunicipio();
        secuenciaPago secuenciaOUT = new secuenciaPago();
        clsRespuestasJSON<secuenciaPago> Respuesta = new clsRespuestasJSON<secuenciaPago>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };

        #region Se obtiene datos del socio por Número de Cta
        string codigoSocio = "";
        string cedula = "";
        
        /*string sql = String.Format(@"SELECT
                                        cs.codigo_socio,
                                        cs.cuen_cedula_bene cedula
                                    FROM
                                        coopcrea.capta_cuentas_socios cs
                                    WHERE
                                            cs.cuen_numero_cuenta = {0}
                                        AND cs.codigo_producto = 1
                                        AND cs.codigo_moneda = 1
                                        AND cs.codigo_estado = 1", NumeroCuentaSocio);*/

        // Cambio 23/05/2024 - Correcion datos socio

        string sql = String.Format(@" SELECT pp.CODIGO_PERSONA ,
				                        pp.NUMERO_IDENTIFICACION 
				                        FROM VIMACOOP.PERS_PERSONAS pp 
				                        WHERE pp.CODIGO_PERSONA IN ( 
												SELECT 
													cs.codigo_socio
                                        FROM
                                            coopcrea.capta_cuentas_socios cs
                                        WHERE
                                                cs.cuen_numero_cuenta = {0}
                                            AND cs.codigo_producto = 1
                                            AND cs.codigo_moneda = 1
                                            AND cs.codigo_estado = 1)", NumeroCuentaSocio);

        Conexion();
        var proc = new clsConsultas(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        DataSet dsInfoSocio = proc.CargarDatosSql(sql, out sError);
        if (sError.Length != 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = "0",
                Forma = "MUNICIPIO CUENCA",
                Mensaje = "[sError] Ha ocurrido un error al momento de obtener la informacion del socio por número de cta.",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            Respuesta.sRespuesta.CodigoError = "1";
            Respuesta.sRespuesta.DescripcionError = "[sError] Ha ocurrido un error al momento de obtener la informacion del socio por número de cta.";
            Respuesta.sRespuesta.TipoError = "MENSAJE";

            return Respuesta;
        }

        if (dsInfoSocio.Tables[0].Rows.Count == 0)
        {

            Respuesta.sRespuesta.CodigoError = "1";
            Respuesta.sRespuesta.DescripcionError = "No existe información del Socio por número de cta.";
            Respuesta.sRespuesta.TipoError = "MENSAJE";

            return Respuesta;
        }

        codigoSocio = dsInfoSocio.Tables[0].Rows[0]["CODIGO_PERSONA"].ToString();
        cedula = dsInfoSocio.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
        #endregion

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        var recursosJWT = new RecursosJWT();
        var ctaValida = recursosSocios.ValidarCuentaSocio(NumeroCuentaSocio, "1", codigoSocio, out sPVError);
        if (!ctaValida)
        {
            Respuesta.sRespuesta.CodigoError = "1";
            Respuesta.sRespuesta.DescripcionError = sPVError;
            return Respuesta;
        }

        if (TotalRubros < 0 || ValorComision < 0 || TotalPagar < 0)
        {
            Respuesta.sRespuesta.CodigoError = "1";
            Respuesta.sRespuesta.DescripcionError = "Los valores del pago no deben ser negativos.";
            return Respuesta;
        }

        try
        {
            CabTitulos sParametrosJSON = new CabTitulos();

            List<Titulo> sParametrosTitulos = new List<Titulo>();

            CargarDatos("CAB", int.Parse(SecuenciaConsulta), "", "", cedula, out ds, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                sSocio = ds.Tables[1].Rows[0]["SOCIO"].ToString();
                sTelefono = ds.Tables[1].Rows[0]["NUMERO"].ToString();
                sEmail = ds.Tables[1].Rows[0]["EMAIL"].ToString();
            }
            else
            {
                Respuesta.sRespuesta.CodigoError = "1";
                Respuesta.sRespuesta.DescripcionError = sMensajeError;
                Respuesta.sRespuesta.TipoError = sEtiqueta;

                return Respuesta;
            }


            if (Referencia.Length == 0 || IdentificacionContribuyente.Length == 0 || sSocio == "0" || sTelefono.Length == 0 || sEmail.Length == 0)
            {
                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = "Los datos del contribuyente no estan completos. Verifique la información.";
                Respuesta.sRespuesta.TipoError = "MENSAJE";

                return Respuesta;
            }

            if (TotalRubros <= 0)
            {
                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = "El valor total de rubros tiene que ser mayor a cero(0).";
                Respuesta.sRespuesta.TipoError = "MENSAJE";

                return Respuesta;
            }

            if (ValorComision <= 0)
            {
                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = "El valor de la comisión tiene que ser mayor a cero(0).";
                Respuesta.sRespuesta.TipoError = "MENSAJE";

                return Respuesta;
            }

            if (TotalPagar <= 0)
            {
                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = "El total a pagar tiene que ser mayor a cero(0)";
                Respuesta.sRespuesta.TipoError = "MENSAJE";

                return Respuesta;
            }

            //---GENERAMOS LA SECUENCIA PARA EL PAGO
            GenerarSecuenciaPago(out sSecuenciaPago, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                Respuesta.sRespuesta.CodigoError = "1";
                Respuesta.sRespuesta.DescripcionError = sMensajeError;
                Respuesta.sRespuesta.TipoError = sEtiqueta;

                return Respuesta;
            }

            if (sSecuenciaPago.Length != 0)
            {
                if (sSecuenciaPago.Length != 6)
                {
                    Respuesta.sRespuesta.CodigoError = "3";
                    Respuesta.sRespuesta.DescripcionError = "La secuencia no tiene el formato correcto. " + sSecuenciaPago;
                    Respuesta.sRespuesta.TipoError = "MENSAJE";

                    return Respuesta;
                }
            }
            else
            {
                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = "No existe la secuencia para el pago.";
                Respuesta.sRespuesta.TipoError = "MENSAJE";

                return Respuesta;
            }
            //---FIN GENERACION DE SECUENCIA 

            //---DATOS DE TRANSACCIONES
            CredencialesWS(out sURL, out sAdquirente, out sTerminal,
                           out sCodigoProductoTRXServicio, out sCodigoTransaTRXServcio, out sCodigoCoceptoTRXServicio,
                           out sCodigoProductoTRSComision, out sCodigoTransaTRXComision, out sCodigoConceptoTRXComision,
                           out sValorPorcentaje, out sCuenNumeroCuenta, out sCodigoConceptoIngreso, out ValorComision,
                           out sCodigoProductoTRXNotaCred, out sCodigoTransaTRXNotaCred, out sCodigoConceptoTRXNotaCred,
                           out sIdentificacionEmpresEletrica, out sHoraRecaudacion, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                Respuesta.sRespuesta.CodigoError = "1";
                Respuesta.sRespuesta.DescripcionError = sMensajeError;
                Respuesta.sRespuesta.TipoError = sEtiqueta;

                return Respuesta;
            }
            //---FIN DATOS TRANSACCIONES

            //---PORCENTAJE IVA
            IVA(out sPorcentaje, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                Respuesta.sRespuesta.CodigoError = "1";
                Respuesta.sRespuesta.DescripcionError = sMensajeError;
                Respuesta.sRespuesta.TipoError = sEtiqueta;

                return Respuesta;
            }
            //--

            //---VERIFICAMOS LOS RUBROS SELECCIONADOS PARA EL PAGO
            DataTable dtRubros = new DataTable();

            dtRubros.Columns.Add("pn_id_consulta");
            dtRubros.Columns.Add("pv_id_contribuyente");
            dtRubros.Columns.Add("pn_num_registro");
            dtRubros.Columns.Add("pn_anio");
            dtRubros.Columns.Add("pv_clavecatastral");
            dtRubros.Columns.Add("pv_titulo");
            dtRubros.Columns.Add("pv_codigorubro");
            dtRubros.Columns.Add("pn_total_rubros");

            sParametrosJSON.fechaHoraLocal = "";
            sParametrosJSON.fechaCompensacion = System.DateTime.Now.ToString("yyyyMMdd");
            sParametrosJSON.adquiriente = sAdquirente;
            sParametrosJSON.secuencia = sSecuenciaPago;
            sParametrosJSON.terminal = sTerminal;

            for (int i = 0; i < Detalle.Count; i++)
            {
                Rubros = Detalle[i];
                DataRow dw = dtRubros.NewRow();

                /*GuardarTramas(SecuenciaConsulta + " - " + IdentificacionContribuyente + " - " + Rubros.num_registro + " - " + Rubros.anio + " - " + Rubros.clavecatastral + " - " + Rubros.titulo + " - " + Rubros.codigorubro + " - " + Rubros.total_rubros, CodigoSocio, IdentificacionContribuyente, NombreContribuyente, TotalRubros, "EP", sSecuenciaPago,
                    "0", "-3", "-3", "-3", "", Maquina, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    Respuesta.sRespuesta.CodigoError = "7";
                    Respuesta.sRespuesta.DescripcionError = sMensajeErrorFuncion;
                    Respuesta.sRespuesta.TipoError = "MENSAJE ERROR2";

                    return Respuesta;
                }*/

                if (Rubros.num_registro.ToString().Length == 0)
                {
                    Respuesta.sRespuesta.CodigoError = "3";
                    Respuesta.sRespuesta.DescripcionError = "No existe el numero de registro." + Rubros.titulo + " " + Rubros.anio + " " + Rubros.codigorubro;
                    Respuesta.sRespuesta.TipoError = "MENSAJE";

                    return Respuesta;
                }

                dw["pn_id_consulta"] = SecuenciaConsulta;
                dw["pv_id_contribuyente"] = IdentificacionContribuyente;
                dw["pn_num_registro"] = Rubros.num_registro;
                dw["pn_anio"] = Rubros.anio;
                dw["pv_clavecatastral"] = Rubros.clavecatastral;
                dw["pv_titulo"] = Rubros.titulo;
                dw["pv_codigorubro"] = Rubros.codigorubro;
                dw["pn_total_rubros"] = Rubros.total_rubros.ToString().Replace(",", ".");

                dtRubros.Rows.Add(dw);

                sParametrosTitulos.Add(new Titulo()
                {
                    titulo = Rubros.titulo,
                    anio = Rubros.anio,
                    rubro = Rubros.codigorubro,
                });

            }
            sParametrosJSON.titulos = sParametrosTitulos;

            var sJsonPago = new JavaScriptSerializer().Serialize(sParametrosJSON);
            //----FIN RUBROS

            if (IdentificacionContribuyente.Length == 10)
                sTipoID = "C";

            if (IdentificacionContribuyente.Length == 13)
                sTipoID = "R";

            if (sTipoID.Length == 0)
            {
                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = "No existe el tipo de identificación del contribuyente.";
                Respuesta.sRespuesta.TipoError = "MENSAJE";

                return Respuesta;
            }

            //---

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(sJsonPago, codigoSocio, IdentificacionContribuyente, NombreContribuyente, TotalRubros, "SP", sSecuenciaPago, "", "", "", "", "", Maquina, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                Respuesta.sRespuesta.CodigoError = "6";
                Respuesta.sRespuesta.DescripcionError = sMensajeErrorFuncion;
                Respuesta.sRespuesta.TipoError = "MENSAJE ERROR";

                return Respuesta;
            }
            //-----

            /*Respuesta.sRespuesta.CodigoError = "0";
            Respuesta.sRespuesta.DescripcionError = "OK";
            Respuesta.sRespuesta.TipoError = "";
            secuenciaOUT.SecuenciaPago = "000022";
            Respuesta.sPayload = secuenciaOUT;

            return Respuesta;*/

            if ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).GuardarRecaudacion("GRABAR", "1", "1", "1", "1",
                                        "1", sCodigoProductoTRXServicio, sCodigoTransaTRXServcio, sCodigoCoceptoTRXServicio,
                                        "", NumeroCuentaSocio, cedula, sSecuenciaPago,
                                        TotalRubros, "Contribuyente: " + NombreContribuyente + " ID: " + IdentificacionContribuyente + " Secuencia Pago: " + sSecuenciaPago, Maquina, "3",
                                        cedula, NombreContribuyente,
                                        out sDevFecha, out sDevConcep, out sDevNumeTransaccion,

                                        //********PARAMETROS PARA EL INGRESO DE LA COMISION******************
                                        sCodigoProductoTRSComision, sCodigoTransaTRXComision, sCodigoConceptoTRXComision,
                                        "Contribuyente: " + NombreContribuyente + " ID: " + IdentificacionContribuyente + " Secuencia Pago: " + sSecuenciaPago, ValorComision,
                                        out sDevFechaComi, out sDevConcepComi, out sDevNumeTransaccionComi,
                                        //******************************************************************************************

                                        //********PARAMETROS PARA LA NOTA DE CREDITO SERVICIO*********************
                                        sCodigoProductoTRXNotaCred, sCodigoTransaTRXNotaCred, sCodigoConceptoTRXNotaCred, sCuenNumeroCuenta, sIdentificacionEmpresEletrica,
                                        "Contribuyente: " + NombreContribuyente + " ID: " + IdentificacionContribuyente + " Secuencia Pago: " + sSecuenciaPago,
                                        out sDevFechaSERV, out sDevConcepSERV, out sDevNumeTransaccionSERV,

                                         //----DATOS WEB SERVICES PAGO
                                         sURL + "/pago", sJsonPago, out sAutorizacion, out sCodigoError,
                                        out sMensajeErrorOut, out sDescripcionError,

                                        //----DATOS TRANSACCIONES
                                        sTipoID, IdentificacionContribuyente, NombreContribuyente, sSocio,
                                        codigoSocio, sPorcentaje, TotalRubros, TotalPagar, Plataforma,
                                        sTelefono, sEmail, dtRubros, "",
                                        "", CODIGOIP,

                                        out sPVError, out sError))
            {
                //----
                GuardarTramas("", codigoSocio, IdentificacionContribuyente, NombreContribuyente, TotalRubros, "EP", sSecuenciaPago,
                              sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, "", Maquina, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    Respuesta.sRespuesta.CodigoError = "6";
                    Respuesta.sRespuesta.DescripcionError = sMensajeErrorFuncion;
                    Respuesta.sRespuesta.TipoError = "MENSAJE ERROR1";

                    return Respuesta;
                }
                //-----

                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorOut.Length == 0 && sDescripcionError.Length == 0)
                    {
                        secuenciaOUT.SecuenciaPago = sSecuenciaPago;

                        Respuesta.sRespuesta.CodigoError = "0";
                        Respuesta.sRespuesta.DescripcionError = "OK";
                        Respuesta.sRespuesta.TipoError = "";

                        Respuesta.sPayload = secuenciaOUT;

                        return Respuesta;
                    }
                    else
                    {
                        Respuesta.sRespuesta.CodigoError = "7";
                        Respuesta.sRespuesta.DescripcionError = sCodigoError + " - " + sMensajeErrorOut;
                        Respuesta.sRespuesta.TipoError = "";

                        return Respuesta;
                    }
                }
                else
                {
                    Respuesta.sRespuesta.CodigoError = "2";
                    Respuesta.sRespuesta.DescripcionError = sPVError;
                    Respuesta.sRespuesta.TipoError = "MENSAJE ERROR : GUARDAR PAGO ";

                    return Respuesta;
                }
            }
            else
            {
                //----
                /*GuardarTramas(sError, CodigoSocio, IdentificacionContribuyente, NombreContribuyente, TotalRubros, "EP", sSecuenciaPago,
                    sAutorizacion, "-1", "-1", "-1", "", Maquina, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    Respuesta.sRespuesta.CodigoError = "7";
                    Respuesta.sRespuesta.DescripcionError = sMensajeErrorFuncion;
                    Respuesta.sRespuesta.TipoError = "MENSAJE ERROR2";

                    return Respuesta;
                }*/
                //-----

                Respuesta.sRespuesta.CodigoError = "3";
                Respuesta.sRespuesta.DescripcionError = sError;
                Respuesta.sRespuesta.TipoError = "ERROR : GUARDAR PAGO";

                return Respuesta;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            Respuesta.sRespuesta.CodigoError = "99";
            Respuesta.sRespuesta.DescripcionError = "Exception : REGISTRA PAGO - Ha ocurrido un error al momento de registrar el pago." + "<br>" +
                                                    "Mensaje de Error: " + ex.Message + "<br>" +
                                                    "Número Línea: " + linea;
            Respuesta.sRespuesta.TipoError = "Exception";

            //----
            GuardarTramas("" + ex + "ER:" + sError + "MENSJAE BD : " + sPVError, codigoSocio, IdentificacionContribuyente, NombreContribuyente, TotalRubros, "EP", "-1",
                "-1", "99", "", "", "-1", Maquina, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                Respuesta.sRespuesta.CodigoError = "7";
                Respuesta.sRespuesta.DescripcionError = sMensajeErrorFuncion;
                Respuesta.sRespuesta.TipoError = "MENSAJE ERROR2";

                return Respuesta;
            }
            //-----

            return Respuesta;
        }
    }
    private void GenerarSecuenciaPago(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            Conexion();
            DataSet ds = ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).SecuenciaPago(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString().PadLeft(6, '0');
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : SECUENCIA PAGO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA PAGO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : SECUENCIA PAGO";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarTramas(string sJsonPago, string sCodigoSocio, string sIdentificacionContribuyente, string sNombreContribuyente, Decimal sTotalRubros,
                              string sTipoTrama, string sSecuenciaPago, string sAutorizacion, string sCodigoError, string sMensajeError,
                              string sDescripcionError, string sSecuencia, string sMaquina, out string sMensajeErrorFuncion, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeErrorFuncion = "";

        try
        {
            Conexion();
            if ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).GuardarTramasPagos(sJsonPago, sCodigoSocio, sIdentificacionContribuyente, sNombreContribuyente, sTotalRubros,
                                                                            "1", "1", "1", "3", sMaquina, sTipoTrama, sSecuenciaPago,
                                                                            sAutorizacion, sCodigoError, sMensajeError, sDescripcionError, sSecuencia, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR TRAMA";
                    sMensajeErrorFuncion = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMA";
                sMensajeErrorFuncion = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception :  GUARDAR TRAMA";
            sMensajeErrorFuncion = "Ha ocurrido un error al momento de guardar las tramas." + "<br>" +
                                   "Mensaje de Error: " + ex.Message + "<br>" +
                                   "Número Línea: " + linea;
        }
    }

    private void IVA(out string sPorcentaje, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";
        sPorcentaje = "";

        try
        {
            DataSet ds = ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosIVA(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sPorcentaje = ds.Tables[0].Rows[0]["valor"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "";
                        sMensajeError = "Falta Parametrización de % IVA tabla.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : IVA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : IVA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : IVA";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    #region DATOS IMPRESION
    public clsRespuestasJSON<DatosComprobante> datosImpresion(string SecuenciaPago)
    {
        DatosComprobante Datos = new DatosComprobante();
        List<DatosDetComprobante> Detalle = new List<DatosDetComprobante>();

        clsRespuestasJSON<DatosComprobante> Respuesta = new clsRespuestasJSON<DatosComprobante>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            },
        };
        try
        {
            Conexion();
            DataSet ds = ((new clsProcedimientosMCUE(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).DatosImpresion(SecuenciaPago, out sPVError, out sError)));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    Respuesta.sRespuesta.CodigoError = "1";
                    Respuesta.sRespuesta.TipoError = "MENSAJE BD : DATOS IMPRESIÓN";
                    Respuesta.sRespuesta.DescripcionError = sPVError;
                    return Respuesta;
                }
            }
            else
            {
                Respuesta.sRespuesta.CodigoError = "1";
                Respuesta.sRespuesta.TipoError = "ERROR : DATOS IMPRESIÓN";
                Respuesta.sRespuesta.DescripcionError = sError;
                return Respuesta;
            }

            Datos.id_contribuyente = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
            Datos.nombre_contribuyente = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
            Datos.autorizacion = ds.Tables[0].Rows[0]["autorizacion"].ToString();
            Datos.total_rubros = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_rubros"].ToString());
            Datos.comision = Convert.ToDecimal(ds.Tables[0].Rows[0]["comision"].ToString());
            Datos.total_pagar = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_pagar"].ToString());
            Datos.fecha_registro = ds.Tables[0].Rows[0]["fecha_registro"].ToString();

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                Detalle.Add(new DatosDetComprobante()
                {
                    clavecatastral = ds.Tables[1].Rows[i]["clavecatastral"].ToString(),
                    codigorubro = ds.Tables[1].Rows[i]["codigorubro"].ToString(),
                    nombrerubro = ds.Tables[1].Rows[i]["nombrerubro"].ToString(),
                    titulo = ds.Tables[1].Rows[i]["titulo"].ToString(),
                    anio = int.Parse(ds.Tables[1].Rows[i]["anio"].ToString()),
                    totalapagar = Convert.ToDecimal(ds.Tables[1].Rows[i]["totalapagar"].ToString())
                });
            }

            Datos.Detalle = Detalle;

            Respuesta.sRespuesta.CodigoError = "0";
            Respuesta.sRespuesta.TipoError = "";
            Respuesta.sRespuesta.DescripcionError = "OK";

            Respuesta.sPayload = Datos;

            return Respuesta;
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            Respuesta.sRespuesta.CodigoError = "99";
            Respuesta.sRespuesta.TipoError = "Exception: DATOS IMPRESION";
            Respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de guardar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

            return Respuesta;
        }
    }
    #endregion
}
