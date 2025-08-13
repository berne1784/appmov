using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito
{
    public class clsProcedimientosConsultaEq360 : clsConectar
    {
        /**
         * @Author: Adrian Carchipulla
         * Clase que contiene la llamada a los Procedimientos que almacena la informacion consultada a Equifax 360
         */
        public clsProcedimientosConsultaEq360(string sUser, string sPass, string sHost) : base(sUser, sPass, sHost)
        {
        }

        public Boolean GuardarConsultaEquifax360(string sIdCodigoConsulta, string sNumeroIDConsultada, string sTipoIDConsultada, string sEsSocio, string sCodigoSocio,
                                         string sCodigoEmpresa, int sCodigoAgencia, int sCodigoSucursal, string sCodigoUsuario, string sNombreMaquina,
                                         DataSet ds, int codigoCanal, string xmlrequest, string xmlresponse, out string sPVError, out string sError)
        {
            int aux = 1;


            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            Decimal sDecimal = 0;

            //Pruebas
            //if (sPVError.Length == 0)
            //    return true;
            //Fin Pruebas

            try
            {
                //log.Info("GUARDAR_CONSULTA_EQUIFAX360 => |CODIGO_SOCIO: " + sCodigoSocio + " |XML_RESPONSE: " + xmlresponse + "\n");
                //Graba tabla cab_consultas
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CAB_CONSULTAS_EQ360";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIDConsultada;
                myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;
                myCMD.Parameters.Add(new OracleParameter("pv_xmlrequest", OracleDbType.Clob)).Value = xmlrequest;
                myCMD.Parameters.Add(new OracleParameter("pv_xmlresponse", OracleDbType.Clob)).Value = xmlresponse;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }



                if (ds.Tables["Score V4_V10"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Score V4_V10"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_SCORE_V4_V10";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_score", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["score"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalacum", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["totalacum"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_tasademalosacum", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["tasademalosacum"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_scoremin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["scoremin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_scoremax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["scoremax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fechainicial", OracleDbType.NVarchar2)).Value = ds.Tables["Score V4_V10"].Rows[i]["fechainicial"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechafinal", OracleDbType.NVarchar2)).Value = ds.Tables["Score V4_V10"].Rows[i]["fechafinal"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["IdentificacionConsultada"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["IdentificacionConsultada"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_IDEN_CONSULTADA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujeto", OracleDbType.NVarchar2)).Value = ds.Tables["IdentificacionConsultada"].Rows[i]["nombresujeto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodocumentodobleinfo", OracleDbType.NVarchar2)).Value = ds.Tables["IdentificacionConsultada"].Rows[i]["TipoDocumento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentodobleinfo", OracleDbType.NVarchar2)).Value = ds.Tables["IdentificacionConsultada"].Rows[i]["NumeroDocumento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["ResultadoSegmentacion"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["ResultadoSegmentacion"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_RESULT_SEGMENTACION";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_resultadoevaluacion", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["ResultadoEvaluacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_modelo", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["Modelo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_segmentacion", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["Segmentacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_ingresos", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["Ingresos"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_restagastofinanciero", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["RestaGastoFinanciero"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_scoredeudor", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["ScoreDeudor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_scoresobreendeudamiento", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["ScoreSobreendeudamiento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_incomepredictor", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["IncomePredictor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_niveldeingreso", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["NiveldeIngreso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_ingresovalidado", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["IngresoValidado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_capacidaddepago", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["CapacidaddePago"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeproducto", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["TipodeProducto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cupoaprobado", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["CupoAprobado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_gastofinanciero", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["GastoFinanciero"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["ResultadoPoliticas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["ResultadoPoliticas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_RESULT_POLITICAS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_politica", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoPoliticas"].Rows[i]["Politica"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_valor", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoPoliticas"].Rows[i]["Valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_decision", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoPoliticas"].Rows[i]["Decision"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Califica Detalle de tarjetas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Califica Detalle de tarjetas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CALI_DET_TARJ";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_emisor", OracleDbType.NVarchar2)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Emisor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_antiguedad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Antiguedad"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Cupo"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldoactual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Califica Detalle de tarjetas"].Rows[i]["SaldoActual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldopromedioultimos6meses", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Califica Detalle de tarjetas"].Rows[i]["SaldoPromedioUltimos6Meses"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porcentajeusotarjeta", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Califica Detalle de tarjetas"].Rows[i]["PorcentajeUsoTarjeta"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porcerelaciondeudatcdeudatotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Califica Detalle de tarjetas"].Rows[i]["PorcentajeRelacionDeudaTCDeudaTotal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_numerotarjetainv", OracleDbType.NVarchar2)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["NumeroTarjetaInv"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["NumeroTarjetaInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["PersonasInhabilitadas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["PersonasInhabilitadas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_MANEJO_CTA_CTE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentoinv", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["NumeroDocumentoInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujetoinv", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["NombreSujetoInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechainhabilitacion", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["FechaInhabilitacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_tiempoinhabilitacion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["PersonasInhabilitadas"].Rows[i]["TiempoInhabilitacion"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["Accion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_motivoinv", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["MotivoInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigoinhabilitado", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["CodigoInhabilitado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_numeroprotestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["PersonasInhabilitadas"].Rows[i]["NumeroProtestos"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DEU_REP_INFOCOM";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["TipoDeudor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["Total"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["PorVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NoDevengaInt"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["Vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_diasvencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["DiasVencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["CodigoInstitucionInv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_codtipodeudorinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["CodTipoDeudorInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NumeroDocumentoInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujetoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NombreSujetoInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Deuda reportada por Seguridad Social"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Deuda reportada por Seguridad Social"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DEUDA_REP_SEG_SOCIAL";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoInstitucionInv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["Institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigotipodeudorinv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoTipoDeudorInv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TipoDeudor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigotipocreditoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoTipoCreditoInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocredito", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TipoCredito"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigocausalvinculacioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoCausalVinculacionInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_causalvinculacion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CausalVinculacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_calificacion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["Calificacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_calificacionhomologada", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CalificacionHomologada"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TotalVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["NoDevengaInt"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TotalVencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["SaldoDeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordato", OracleDbType.NVarchar2)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["AcuerdoConcordato"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Analisis saldos por vencer sistema financiero"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Analisis saldos por vencer sistema financiero"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ANALI_SALDOS_VEN_SF";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["Institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["CodigoInstitucionInv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalporvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["TotalPorVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer0a1", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer0a1"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer1a3", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer1a3"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer3a6", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer3a6"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer6a12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer6a12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_VAL_DEUDA_TOT_3_SEG";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["Titulo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_titulowsinv", OracleDbType.NVarchar2)).Value = ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["TituloWSInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["PorVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["NoDevengaInt"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["Vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["Total"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Cuota estimada Mensual Web"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Cuota estimada Mensual Web"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CUOTA_EST_MEN_WEB";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_pago", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["Pago"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numerocreditoscomercial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["NumeroCreditosComercial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["TotalVencido"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totaldemanda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["TotalDemanda"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalcartera", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["TotalCartera"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numerocreditosiece", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["NumeroCreditosIece"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numerooperacionesexcluidas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["NumeroOperacionesExcluidas"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Mantiene historial crediticio desde"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Mantiene historial crediticio desde"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_MANT_HISTO_CRED";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = ds.Tables["Mantiene historial crediticio desde"].Rows[i]["Titulo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_primerafecha", OracleDbType.NVarchar2)).Value = ds.Tables["Mantiene historial crediticio desde"].Rows[i]["PrimeraFecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Identificador perfil riesgo directo desde 20051"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_IDEN_PER_RIESGO_DIR";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_indicador", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["Indicador"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_valor", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["Valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["Fecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Identificador perfil riesgo directo 6 meses2"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_IDEN_PER_RIES_DIR_6M";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_indicador", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["Indicador"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_valor", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["Valor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["Fecha"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo deuda historica1"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo deuda historica1"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DEUDA_HISTORICA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["FechaCorteParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["PorVencer"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["NoDevengaInt"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido0a1", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido0a1"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido1a2", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido1a2"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido2a3", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido2a3"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido3a6", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido3a6"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido6a9", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido6a9"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido9a12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido9a12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido12a24", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido12a24"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido24", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido24"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido36", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido36"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["SaldoDeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudaparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["tipoDeudaParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_GAR_PER_CODEU_OP_VI";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["TipoDeudor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombretitular", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NombreTitular"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_identificaciontitular", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["IdentificacionTitular"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NumeroOperacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["Institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_deudatotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["DeudaTotal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_codigoinstitucionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["CodigoInstitucionParam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_operacionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["OperacionParam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigotipodeudorparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["CodigoTipoDeudorParam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodocumentotitularparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["TipoDocumentoTitularParam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentotitularparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NumeroDocumentoTitularParam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["FechaCorteParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Garantias personales codeudores operaciones no vigentes"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_GAR_PER_OPE_NO_VIG";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["TipoDeudor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaconcesion", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaconcesion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaeliminacin", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaeliminacin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumento", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["numerodocumento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujeto", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["nombresujeto"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["numerooperacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valoroperacion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["valoroperacion"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacancelacin", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacancelacin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteinv", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacorteinv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Vinculaciones a Instituciones Financieras"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Vinculaciones a Instituciones Financieras"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_VIN_INS_FINAN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["codigoinstitucioninv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_vinculacion", OracleDbType.NVarchar2)).Value = ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["vinculacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_causal", OracleDbType.NVarchar2)).Value = ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["causal"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Entidades que han consultado"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Entidades que han consultado"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ENTIDADES_CONSULTA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombrecliente", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["NombreCliente"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes1", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes1"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes2", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes2"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes3", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes3"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes4", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes4"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes5", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes5"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes6", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes6"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes7", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes7"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes8", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes8"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes9", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes9"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes10", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes10"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes11", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes11"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes12", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes12"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_resaltadainv", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["ResaltadaInv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                /**
                 * Se guarda las tables restantes de la consulta a Equifax 360 para el Modelo de TC
                 * Fecha: 15/02/2023
                 * Agregado por: Adrián Carchipulla
                 */

                if (ds.Tables["Recursivo Composicion estructura de vencimiento 3600"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_re_comp_estructura_ven_3600";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["fechacorte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["porvencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["nodevengaint"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["saldodeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["demandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["carteracastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucionparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["codigoinstitucionparam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordatorio", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["acuerdoconcordatorio"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["institucionparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["opcion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 3600"].Rows[i]["opcionparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }


                if (ds.Tables["Ultima consulta al reporte"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Ultima consulta al reporte"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_ultima_consulta_reporte";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2)).Value = ds.Tables["Ultima consulta al reporte"].Rows[i]["usuario"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaultimaconsulta", OracleDbType.NVarchar2)).Value = ds.Tables["Ultima consulta al reporte"].Rows[i]["fechaultimaconsulta"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mensajeerror", OracleDbType.NVarchar2)).Value = ds.Tables["Ultima consulta al reporte"].Rows[i]["mensajeerror"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Indicador COVID 360 V2"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Indicador COVID 360 V2"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_indicador_covid360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_indicadorcovid", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID 360 V2"].Rows[i]["indicadorcovid"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ingreso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID 360 V2"].Rows[i]["ingreso"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuotafinanciera", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID 360 V2"].Rows[i]["cuotafinanciera"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Score 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Score 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_score";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2, 50)).Value = ds.Tables["Historico Score 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_score", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["score"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_gmin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["gmin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_gmax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["gmax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ymin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["ymin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ymax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["ymax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_rmin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["rmin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_rmax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["rmax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Vencidos Comercial 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Vencidos Comercial 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_vencidos_comercial";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Vencidos Comercial 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldovencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Vencidos Comercial 360"].Rows[i]["saldovencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Endeudamiento Financiero 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Endeudamiento Financiero 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_endeudamiento_financiero";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Endeudamiento Financiero 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldototal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Endeudamiento Financiero 360"].Rows[i]["saldototal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Endeudamiento Comercial 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Endeudamiento Comercial 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_endeudamiento_comercial";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Endeudamiento Comercial 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldototal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Endeudamiento Comercial 360"].Rows[i]["saldototal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Vencidos Financiero 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Vencidos Financiero 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_vencidos_financiero";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Vencidos Financiero 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldovencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Vencidos Financiero 360"].Rows[i]["saldovencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Cuota Estimada 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Cuota Estimada 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_cuota_estimada";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Cuota Estimada 360"].Rows[i]["orden"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Cuota Estimada 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_coutamensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Cuota Estimada 360"].Rows[i]["cuotamensual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Acreedores 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Acreedores 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_historico_acreedores";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Acreedores 360"].Rows[i]["retroactivo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_acreedores", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Acreedores 360"].Rows[i]["acredores"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Analisis de Saldos por Vencer 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Analisis de Saldos por Vencer 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_analisis_saldos_x_vencer";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_periodooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["periodooperacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperaciones", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["cantidadoperaciones"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldosporvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["saldosxvencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Informacion SRI 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Informacion SRI 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_informacion_sri";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["nombre"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_actividad", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["actividad"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_ruc", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["ruc"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["direccion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_estadocontribuyente", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["estadocontribuyente"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_clasecontribuyente", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["clasecontribuyente"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigociiu", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["codigociiu"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechainicioactividades", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["fechainicioactividades"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechasuspencionactividades", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["fechasuspensiondefinitiva"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_numeroestablecimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Informacion SRI 360"].Rows[i]["numeroestablecimiento"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_obligado", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["obligado"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombrefantasiacomercial", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["nombrefantasiacomercial"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Resumen Protestos y Morosidades 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Resumen Protestos y Morosidades 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_resumen_protestos_morosidades";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_morosidades", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["morosidades"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_protestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["protestos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_montototalmorosidades", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["montototalmorosidades"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalnumerooperaciones", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["totalnumerooperaciones"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Datos Resumen Informe 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Datos Resumen Informe 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_datos_resumen_informe";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_montototalopeimpagos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Datos Resumen Informe 360"].Rows[i]["montototalopeimpagos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numtotalopeimpagos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Datos Resumen Informe 360"].Rows[i]["numtotalopeimpagos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2)).Value = ds.Tables["Datos Resumen Informe 360"].Rows[i]["tipo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo Composicion estructura de vencimiento 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_re_comp_estructura_ven";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["fechacorte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["porvencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevangaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["nodevangaint"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["saldodeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["demandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["carteracastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucionparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["codigoinstitucionparam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordatorio", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["acuerdoconcordatorio"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["institucionparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["opcion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento 360"].Rows[i]["opcionparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Ultimas 10 operaciones canceladas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Ultimas 10 operaciones canceladas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_ultimas_10operaciones_canceladas";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["codigoinstitucioninv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerooperaciones", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["numerooperaciones"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_valororiginal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["valororiginal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_codformacancelacioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["codformacancelacioninv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_formacancelacion", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["formacancelacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacancelacion", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["fechacancelacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["WSO Graficar Evolucion Deuda"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["WSO Graficar Evolucion Deuda"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_wso_graficar_evo_deuda";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["WSO Graficar Evolucion Deuda"].Rows[i]["fechacorte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["WSO Graficar Evolucion Deuda"].Rows[i]["total"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencidos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["WSO Graficar Evolucion Deuda"].Rows[i]["vencidos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Sujeto Al Dia Infocom"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Sujeto Al Dia Infocom"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_sujeto_al_dia_infocom";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Sujeto Al Dia Infocom"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Sujeto Al Dia Infocom"].Rows[i]["fechacorte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = ds.Tables["Sujeto Al Dia Infocom"].Rows[i]["mensaje"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Grafico evolucion total y vencida2"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Grafico evolucion total y vencida2"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_grafico_evo_total_vencida";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_mesesatrasparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["mesesatrasparam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudaparam", OracleDbType.NVarchar2)).Value = ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["tipodeudaparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_tienedatos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["tienedatos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_nombrereporte", OracleDbType.NVarchar2)).Value = ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["nombrereporte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombretipodeudorinv", OracleDbType.NVarchar2)).Value = ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["nombretipodeudorinv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["DetalleDeudaActualReportadaRFR360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_det_deuda_act_rep_rfr360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Institución"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_de_corte", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["fecha de corte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_riesgo", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["tipo riesgo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_credito", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["tipo crédito"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo_monto_original", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["cupo / monto original"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_apertura", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["fecha de apertura"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_vencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["fecha de vencimiento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_calif_propia", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["calif. propia"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["total vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["ndi"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["total vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_dem_jud", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["dem. jud."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cart_cast", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["cart. cast"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo_deuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["saldo deuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuota_mensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["cuota mensual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["DetalleDeudaActualReportadaSBS360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_det_deuda_act_rep_sbs360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_de_corte", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["fecha de corte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_riesgo", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["tipo riesgo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_credito", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["tipo credito"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo_monto_original", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["cupo / monto original"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_apertura", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["fecha de apertura"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_vencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["fecha de vencimiento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_calif_propia", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["calif. propia"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["total vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["ndi"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["total vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_dem_jud", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["dem. jud."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cart_cast", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["cart. cast."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo_deuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["saldo deuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuota_mensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["cuota mensual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_re_det_dist_endeudamiento_educativo";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["fechacorte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["fechacorteparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucionparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["codigoinstitucionparam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocreditoparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["tipocreditoparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["saldodeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["demandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["carteracastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["titular"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["garante"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codeudor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["codeudor"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_tarjetacredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["tarjetacredito"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordatorio", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["acuerdoconcordatorio"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_detalle", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["detalle"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_resaltadainv", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["resaltadainv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["opcion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["opcionparam"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_evo_historico_dist_endeudamiento";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["fechacorte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_nom_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["nom_institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_deudor", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["tipo_deudor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_val_x_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_x_vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_ndi"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_dem_judicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_dem_judicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_cart_castigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_cart_castigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_dias_vencido_actualizado", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["num_dias_vencido_actualizado"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Factores que influyen ScoreV4"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Factores que influyen ScoreV4"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_fac_influyen_scorev4";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_segmento", OracleDbType.NVarchar2)).Value = ds.Tables["Factores que influyen ScoreV4"].Rows[i]["segmento"].ToString().Trim();

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("cupotarjetacredito"))
                            myCMD.Parameters.Add(new OracleParameter("pn_cupotarjetacredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["cupotarjetacredito"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_cupotarjetacredito", OracleDbType.Decimal)).Value = "0";

                        myCMD.Parameters.Add(new OracleParameter("pn_tiempodesdeprimercredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["tiempodesdeprimercredito"].ToString(), out sDecimal) ? sDecimal : 0);

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("utilizaciontc"))
                            myCMD.Parameters.Add(new OracleParameter("pn_utilizaciontc", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["utilizaciontc"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_utilizaciontc", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("deudatotal"))
                            myCMD.Parameters.Add(new OracleParameter("pn_deudatotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["deudatotal"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_deudatotal", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("maximomontootrogado"))
                            myCMD.Parameters.Add(new OracleParameter("pn_maximomontootorgado", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["maximomontootrogado"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_maximomontootorgado", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("diadeatraso"))
                            myCMD.Parameters.Add(new OracleParameter("pn_diadeatraso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["diadeatraso"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_diadeatraso", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("ratiodeudareciente"))
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudareciente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["ratiodeudareciente"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudareciente", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("tiemposinoperaciones"))
                            myCMD.Parameters.Add(new OracleParameter("pn_tiemposinoperaciones", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["tiemposinoperaciones"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_tiemposinoperaciones", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("ratiodeudavencida"))
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudavencida", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["ratiodeudavencida"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudavencida", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("presenciaconsultas"))
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciaconsultas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["presenciaconsultas"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciaconsultas", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("presenciamora"))
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciamora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["presenciamora"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciamora", OracleDbType.Decimal)).Value = "0";

                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("CantidadOperacionessinMora"))
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionessinmora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["CantidadOperacionessinMora"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionessinmora", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("CantidadOperacionesconMora"))
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionesconmora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["CantidadOperacionesconMora"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionesconmora", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("Valordeudasvencidas"))
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudasvencidas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Valordeudasvencidas"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudasvencidas", OracleDbType.Decimal)).Value = "0";

                        if (ds.Tables["Factores que influyen ScoreV4"].Columns.Contains("Valordeudascastigadasdemandajudicial"))
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudascastigadasdemandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Valordeudascastigadasdemandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        else
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudascastigadasdemandajudicial", OracleDbType.Decimal)).Value = "0";

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.p_guardar_cred_otgds_12ult_meses_educativo";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codigoinstitucioninv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_estadooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["estadooperacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocredito", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["tipocredito"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_valoroperacion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["valoroperacion"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["titular"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codeudor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codeudor"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["garante"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaconcesion", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["fechaconcesion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechavencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["fechavencimiento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codestadoopinv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codestadoopinv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codtipocreditoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codtipocreditoinv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codtipodeudorinv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codtipodeudorinv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_codcalificacioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codcalificacioninv"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                //--Agregado el 28/03/2023
                if (ds.Tables["DetalleDeudaActualReportadaSICOM360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DET_DEUDA_ACT_REP_SICOM360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Institución"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_de_corte", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["fecha de corte"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_riesgo", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["tipo riesgo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_credito", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["tipo crédito"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo_monto_original", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["cupo / monto original"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_apertura", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["fecha de apertura"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_vencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["fecha de vencimiento"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_calif_propia", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["calif. propia"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["total vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["ndi"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["total vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_dem_jud", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["dem. jud."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cart_cast", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["cart. cast"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo_deuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["saldo deuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuota_mensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["cuota mensual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                // --- Actualiza eq360_tramas_consultas, si la informacion se guarda durante la Consulta.
                var query = "update coopcrea.eq360_tramas_consultas set estado = 1 where id_codigo_consulta= :id_consulta and numero_id_consultada = :cedula and codigo_socio = :cod_socio";
                try
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = query;
                    myCMD.CommandType = CommandType.Text;

                    myCMD.Parameters.Add("id_consulta", sIdCodigoConsulta);
                    myCMD.Parameters.Add("cedula", sNumeroIDConsultada);
                    myCMD.Parameters.Add("cod_socio", sCodigoSocio);
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!r || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                catch (Exception ex)
                {
                    r = false;
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);

                    string fileName = frame.GetFileName();
                    string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                    int linea = frame.GetFileLineNumber();
                    int columna = frame.GetFileColumnNumber();
                    int codigo = frame.GetHashCode();

                    sError = "Exception Actualiza Tramas EQUIFAX 360 : " + ex.Message + " linea: " + linea + " -- " + sError;
                    return r;
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }
    }
}
