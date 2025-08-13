using CapaDatos;
using CapaDatosEquifax360.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosEquifax360
{
    public class ClsProcedimientosEquifax360 : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ClsProcedimientosEquifax360(string sUser, string sPass, string sHost) : base(sUser, sPass, sHost)
        {
        }

        public DataSet CredencialesEquifax360(int ambiente, out string sError)
        {
            DataSet credenciales = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_CREDENCIALES_EQUIFAX360,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":AMBIENTE", OracleDbType.Int16, ambiente, ParameterDirection.Input);

                credenciales = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (credenciales.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontro las credenciales de Equifax 360";
                    }
                }

                return credenciales;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return credenciales;
            }
        }

        public Boolean GuardarConsultaEquifax360Cab(ResponseEquifax360 responseEquifax360, DataCabConsulta dataCabConsulta, List<TramasXMLEquifax> ListTramasConsulta, long seqCabConsulta, out string sError)
        {
            Boolean insert;
            int aux;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                //--Cabecera Consulta Equifax 360
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_INSERT_EQUIFAX_DATAMODEL_CAB_CONSULTA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":id_consulta", OracleDbType.Decimal, seqCabConsulta, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_equifax", OracleDbType.Decimal, responseEquifax360.CodigoEquifax, ParameterDirection.Input);
                myCMD.Parameters.Add(":tipodocumento", OracleDbType.NVarchar2, dataCabConsulta.TipoDocumento, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, dataCabConsulta.Cedula, ParameterDirection.Input);
                myCMD.Parameters.Add(":essocio", OracleDbType.NVarchar2, dataCabConsulta.EsSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigosocio", OracleDbType.Decimal, dataCabConsulta.CodigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigoempresa", OracleDbType.Decimal, dataCabConsulta.CodigoEmpresa, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigoagencia", OracleDbType.Decimal, dataCabConsulta.CodigoAgencia, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigosucursal", OracleDbType.Decimal, dataCabConsulta.CodigoSucursal, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigousuario", OracleDbType.Decimal, dataCabConsulta.CodigoUsuario, ParameterDirection.Input);
                myCMD.Parameters.Add(":nombremaquina", OracleDbType.NVarchar2, dataCabConsulta.NombreDispositivo, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_canal", OracleDbType.Decimal, dataCabConsulta.CodigoCanal, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_producto", OracleDbType.Decimal, dataCabConsulta.CodigoProducto, ParameterDirection.Input);
                //myCMD.Parameters.Add(":xmlrequest", OracleDbType.Clob, responseEquifax360.RequestXML, ParameterDirection.Input);
                //myCMD.Parameters.Add(":xmlresponse", OracleDbType.Clob, responseEquifax360.ResponseXML, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert && sError.Length != 0)
                {
                    sError = "equifax.datamodel_cab_consulta: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                //--Tramas XML Consulta Equifax 360
                aux = 1;
                for (int i = 0; i < ListTramasConsulta.Count; i++)
                {
                    myCMD = new OracleCommand
                    {
                        Connection = cn,
                        CommandText = Querys.SQL_INSERT_EQUIFAX_DATAMODEL_TRAMAS_XML,
                        CommandType = CommandType.Text,
                        BindByName = true
                    };

                    myCMD.Parameters.Add(":id_consulta", OracleDbType.Decimal, seqCabConsulta, ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, dataCabConsulta.Cedula, ParameterDirection.Input);
                    myCMD.Parameters.Add(":metodo", OracleDbType.NVarchar2, ListTramasConsulta[i].Metodo, ParameterDirection.Input);
                    myCMD.Parameters.Add(":xmlrequest", OracleDbType.Clob, ListTramasConsulta[i].XmlRequest, ParameterDirection.Input);
                    myCMD.Parameters.Add(":xmlresponse", OracleDbType.Clob, ListTramasConsulta[i].XmlResponse, ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_registro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                    insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!insert && sError.Length != 0)
                    {
                        sError = "equifax.datamodel_cab_consulta_trama_xml: " + sError;
                        myTrans.Rollback();
                        cn.Close();
                        return insert;
                    }

                    aux++;
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean GuardaReporte360(DataSet ds, string numeroIdentificacion, long seqTramaXML, out string sError)
        {
            Boolean insert = false;
            int aux;

            sError = "";
            //DataSet ds = responseEquifax360.dsReporte360;
            //DataSet dsNivelDetOpeEntidades = responseEquifax360.dsNivelDetalleOperacionEntidades;

            Decimal outDecimal;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                //--1.- Tabla: Historico Score 360
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_HISTORICOSCORE,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_historicoscore: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                if (ds.Tables["Historico Score 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Score 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_HISTORICOSCORE,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Score 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Score 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":score", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("score") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["score"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":gmin", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("gmin") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["gmin"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":gmax", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("gmax") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["gmax"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ymin", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("ymin") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["ymin"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ymax", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("ymax") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["ymax"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":rmin", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("rmin") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["rmin"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":rmax", OracleDbType.Decimal, ds.Tables["Historico Score 360"].Columns.IndexOf("rmax") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Score 360"].Rows[i]["rmax"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_historicoscore: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--2.- Tabla: Analisis de Saldos por Vencer 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ANALISIS_SALDOS_POR_VENCER,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_analisis_saldos_por_vencer: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Analisis de Saldos por Vencer 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Analisis de Saldos por Vencer 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ANALISIS_SALDOS_POR_VENCER,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":periodooperacion", OracleDbType.NVarchar2, ds.Tables["Analisis de Saldos por Vencer 360"].Columns.IndexOf("PeriodoOperacion") == -1 ? "" : ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["PeriodoOperacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cantidadoperaciones", OracleDbType.Decimal, ds.Tables["Analisis de Saldos por Vencer 360"].Columns.IndexOf("CantidadOperaciones") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["CantidadOperaciones"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldosporvencer", OracleDbType.Decimal, ds.Tables["Analisis de Saldos por Vencer 360"].Columns.IndexOf("SaldosXVencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["SaldosXVencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_analisis_saldos_por_vencer: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--3.- Tabla: Resumen Protestos y Morosidades 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_RESUMEN_PRESTO_MOROSIDAD,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_resumen_presto_morosidad: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Resumen Protestos y Morosidades 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Resumen Protestos y Morosidades 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_RESUMEN_PRESTO_MOROSIDAD,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":morosidades", OracleDbType.Decimal, ds.Tables["Resumen Protestos y Morosidades 360"].Columns.IndexOf("morosidades") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["morosidades"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":prestos", OracleDbType.Decimal, ds.Tables["Resumen Protestos y Morosidades 360"].Columns.IndexOf("prestos") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["prestos"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":montototalmorosidades", OracleDbType.Decimal, ds.Tables["Resumen Protestos y Morosidades 360"].Columns.IndexOf("montototalmorosidades") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["montototalmorosidades"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalnumerooperaciones", OracleDbType.Decimal, ds.Tables["Resumen Protestos y Morosidades 360"].Columns.IndexOf("totalnumerooperaciones") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["totalnumerooperaciones"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_resumen_presto_morosidad: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--4.- Tabla: Historico Acreedores 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_HISTORICO_ACREEDOR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_historico_acreedor: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Historico Acreedores 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Acreedores 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_HISTORICO_ACREEDOR,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Acreedores 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Acreedores 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":acredores", OracleDbType.Decimal, ds.Tables["Historico Acreedores 360"].Columns.IndexOf("Acredores") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Acreedores 360"].Rows[i]["Acredores"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_historico_acreedor: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--5.- Tabla: Historico Cuota Estimada 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_HISTORICO_CUOTA_ESTIMADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_historico_cuota_estimada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Historico Cuota Estimada 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Cuota Estimada 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_HISTORICO_CUOTA_ESTIMADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":orden", OracleDbType.Decimal, ds.Tables["Historico Cuota Estimada 360"].Columns.IndexOf("orden") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Historico Cuota Estimada 360"].Rows[i]["orden"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Cuota Estimada 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Cuota Estimada 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotamensual", OracleDbType.Decimal, ds.Tables["Historico Cuota Estimada 360"].Columns.IndexOf("cuotamensual") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Cuota Estimada 360"].Rows[i]["cuotamensual"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_historico_cuota_estimada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--6.- Tabla: Historico Endeudamiento Comercial 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ENDEUDAMIENTO_COMERCIAL,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_endeudamiento_comercial: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Historico Endeudamiento Comercial 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Endeudamiento Comercial 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ENDEUDAMIENTO_COMERCIAL,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Endeudamiento Comercial 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Endeudamiento Comercial 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldototal", OracleDbType.Decimal, ds.Tables["Historico Endeudamiento Comercial 360"].Columns.IndexOf("saldototal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Endeudamiento Comercial 360"].Rows[i]["saldototal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_endeudamiento_comercial: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--7.- Tabla: Historico Endeudamiento Financiero 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ENDEUDAMIENTO_FINANCIERO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_endeudamiento_financiero: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Historico Endeudamiento Financiero 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Endeudamiento Financiero 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ENDEUDAMIENTO_FINANCIERO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Endeudamiento Financiero 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Endeudamiento Financiero 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldototal", OracleDbType.Decimal, ds.Tables["Historico Endeudamiento Financiero 360"].Columns.IndexOf("saldototal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Endeudamiento Financiero 360"].Rows[i]["saldototal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_endeudamiento_financiero: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--8.- Tabla: Historico Vencidos Comercial 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_VENCIDO_COMERCIAL,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_vencido_comercial: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Historico Vencidos Comercial 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Vencidos Comercial 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_VENCIDO_COMERCIAL,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Vencidos Comercial 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Vencidos Comercial 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldovencido", OracleDbType.Decimal, ds.Tables["Historico Vencidos Comercial 360"].Columns.IndexOf("saldovencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Vencidos Comercial 360"].Rows[i]["SaldoVencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_vencido_comercial: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--9.- Tabla Historico Vencidos Financiero 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_VENCIDO_FINANCIERO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_vencido_financiero: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Historico Vencidos Financiero 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Historico Vencidos Financiero 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_VENCIDO_FINANCIERO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":retroactivo", OracleDbType.NVarchar2, ds.Tables["Historico Vencidos Financiero 360"].Columns.IndexOf("retroactivo") == -1 ? "" : ds.Tables["Historico Vencidos Financiero 360"].Rows[i]["retroactivo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldovencido", OracleDbType.Decimal, ds.Tables["Historico Vencidos Financiero 360"].Columns.IndexOf("saldovencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Vencidos Financiero 360"].Rows[i]["SaldoVencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_vencido_financiero: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--10.- Tabla Informacion SRI 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INFORMACION_SRI,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_informacion_sri: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Informacion SRI 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Informacion SRI 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INFORMACION_SRI,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombre", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("nombre") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["nombre"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":actividad", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("actividad") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["actividad"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ruc", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("ruc") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["ruc"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":direccion", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("direccion") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["direccion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":estadocontribuyente", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("estadocontribuyente") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["estadocontribuyente"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":clasecontribuyente", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("clasecontribuyente") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["clasecontribuyente"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigociiu", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("codigociiu") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["codigociiu"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechainicioactividades", OracleDbType.Date, ds.Tables["Informacion SRI 360"].Columns.IndexOf("fechainicioactividades") == -1 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Informacion SRI 360"].Rows[i]["fechainicioactividades"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechasuspensiondefinitiva", OracleDbType.Date, ds.Tables["Informacion SRI 360"].Columns.IndexOf("fechasuspensiondefinitiva") == -1 || ds.Tables["Informacion SRI 360"].Rows[i]["fechasuspensiondefinitiva"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Informacion SRI 360"].Rows[i]["fechasuspensiondefinitiva"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroestablecimiento", OracleDbType.Decimal, ds.Tables["Informacion SRI 360"].Columns.IndexOf("numeroestablecimiento") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Informacion SRI 360"].Rows[i]["numeroestablecimiento"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":obligado", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("obligado") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["obligado"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombrefantasiacomercial", OracleDbType.NVarchar2, ds.Tables["Informacion SRI 360"].Columns.IndexOf("nombrefantasiacomercial") == -1 ? "" : ds.Tables["Informacion SRI 360"].Rows[i]["nombrefantasiacomercial"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_informacion_sri: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--11.- Tabla Datos Resumen Informe 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DATOS_RESUMEN_INFORME,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_datos_resumen_informe: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Datos Resumen Informe 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Datos Resumen Informe 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DATOS_RESUMEN_INFORME,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":montototalopeimpagos", OracleDbType.Decimal, ds.Tables["Datos Resumen Informe 360"].Columns.IndexOf("montototalopeimpagos") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Datos Resumen Informe 360"].Rows[i]["montototalopeimpagos"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numtotalopeimpagos", OracleDbType.Decimal, ds.Tables["Datos Resumen Informe 360"].Columns.IndexOf("numtotalopeimpagos") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Datos Resumen Informe 360"].Rows[i]["numtotalopeimpagos"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipo", OracleDbType.NVarchar2, ds.Tables["Datos Resumen Informe 360"].Columns.IndexOf("tipo") == -1 ? "" : ds.Tables["Datos Resumen Informe 360"].Rows[i]["tipo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);
                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_datos_resumen_informe: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--12.- Tabla IdentificacionConsultada
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INDENTIFICACION_CONSULTADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_identificacion_consultada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["IdentificacionConsultada"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["IdentificacionConsultada"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INDENTIFICACION_CONSULTADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombresujeto", OracleDbType.NVarchar2, ds.Tables["IdentificacionConsultada"].Columns.IndexOf("nombresujeto") == -1 ? "" : ds.Tables["IdentificacionConsultada"].Rows[i]["nombresujeto"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodocumentodobleinfo", OracleDbType.NVarchar2, ds.Tables["IdentificacionConsultada"].Columns.IndexOf("tipodocumentodobleinfo") == -1 ? "" : ds.Tables["IdentificacionConsultada"].Rows[i]["tipodocumentodobleinfo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consultadobleinfo", OracleDbType.NVarchar2, ds.Tables["IdentificacionConsultada"].Columns.IndexOf("NumeroDocumentoDobleInfo") == -1 ? "" : ds.Tables["IdentificacionConsultada"].Rows[i]["NumeroDocumentoDobleInfo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);
                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_identificacion_consultada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--13.- Tabla PersonasInhabilitadas
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_PERSONA_INHABILITADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_persona_inhabilitada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["PersonasInhabilitadas"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["PersonasInhabilitadas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_PERSONA_INHABILITADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerodocumentoinv", OracleDbType.NVarchar2, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("numerodocumentoinv") == -1 ? "" : ds.Tables["PersonasInhabilitadas"].Rows[i]["numerodocumentoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombresujetoinv", OracleDbType.NVarchar2, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("nombresujetoinv") == -1 ? "" : ds.Tables["PersonasInhabilitadas"].Rows[i]["nombresujetoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechainhabilitacion", OracleDbType.Date, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("fechainhabilitacion") == -1 || ds.Tables["PersonasInhabilitadas"].Rows[i]["fechainhabilitacion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["PersonasInhabilitadas"].Rows[i]["fechainhabilitacion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tiempoinhabilitacion", OracleDbType.Decimal, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("tiempoinhabilitacion") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["PersonasInhabilitadas"].Rows[i]["tiempoinhabilitacion"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":accion", OracleDbType.NVarchar2, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("accion") == -1 ? "" : ds.Tables["PersonasInhabilitadas"].Rows[i]["accion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":motivoinv", OracleDbType.NVarchar2, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("motivoinv") == -1 ? "" : ds.Tables["PersonasInhabilitadas"].Rows[i]["motivoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinhabilitado", OracleDbType.NVarchar2, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("codigoinhabilitado") == -1 ? "" : ds.Tables["PersonasInhabilitadas"].Rows[i]["codigoinhabilitado"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroprotestos", OracleDbType.Decimal, ds.Tables["PersonasInhabilitadas"].Columns.IndexOf("numeroprotestos") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["PersonasInhabilitadas"].Rows[i]["numeroprotestos"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);
                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_persona_inhabilitada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--14.- Tabla Deuda reportada por RFR 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DEUDA_REPORTADA_RFR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_deuda_reportada_rfr: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Deuda reportada por RFR 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Deuda reportada por RFR 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DEUDA_REPORTADA_RFR,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Deuda reportada por RFR 360"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codtipocreditoinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("codtipocreditoinv") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["codtipocreditoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("tipocredito") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["tipocredito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":calificacion", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("calificacion") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["calificacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("porvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["porvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengaint", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("nodevengaint") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["nodevengaint"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":total", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("total") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["total"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":diasvencido", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("diasvencido") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["diasvencido"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mayorplazovencidoinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("mayorplazovencidoinv") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["mayorplazovencidoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldototalinv", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("saldototalinv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["saldototalinv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codtipodeudorinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("codtipodeudorinv") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["codtipodeudorinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerodocumentoinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("NumeroDocumentoInv") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["NumeroDocumentoInv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombresujetoinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("nombresujetoinv") == -1 ? "" : ds.Tables["Deuda reportada por RFR 360"].Rows[i]["nombresujetoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.Decimal, ds.Tables["Deuda reportada por RFR 360"].Columns.IndexOf("codigoinstitucioninv") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Deuda reportada por RFR 360"].Rows[i]["codigoinstitucioninv"].ToString(), out outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_deuda_reportada_rfr: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--15.- Tabla Mantiene historial crediticio desde
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_HISTORIAL_CREDITICIO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_historial_crediticio: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Mantiene historial crediticio desde"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Mantiene historial crediticio desde"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_HISTORIAL_CREDITICIO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":titulo", OracleDbType.NVarchar2, ds.Tables["Mantiene historial crediticio desde"].Columns.IndexOf("titulo") == -1 ? "" : ds.Tables["Mantiene historial crediticio desde"].Rows[i]["titulo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":primerafecha", OracleDbType.Date, ds.Tables["Mantiene historial crediticio desde"].Columns.IndexOf("primerafecha") == -1 || ds.Tables["Mantiene historial crediticio desde"].Rows[i]["primerafecha"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Mantiene historial crediticio desde"].Rows[i]["primerafecha"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_historial_crediticio: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--16.- Tabla Identificador perfil riesgo directo desde 20051
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_PERFIL_RIESGO_20051,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_perfil_riesgo_20051: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Identificador perfil riesgo directo desde 20051"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_PERFIL_RIESGO_20051,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":indicador", OracleDbType.NVarchar2, ds.Tables["Identificador perfil riesgo directo desde 20051"].Columns.IndexOf("indicador") == -1 ? "" : ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["indicador"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valor", OracleDbType.NVarchar2, ds.Tables["Identificador perfil riesgo directo desde 20051"].Columns.IndexOf("valor") == -1 ? "" : ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["valor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fecha", OracleDbType.Date, ds.Tables["Identificador perfil riesgo directo desde 20051"].Columns.IndexOf("fecha") == -1 || ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["fecha"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["fecha"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_perfil_riesgo_20051: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--17.- Tabla Identificador perfil riesgo directo 6 meses2
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_PER_RIESGO_DIRECTO_6MESES,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_per_riesgo_directo_6meses: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Identificador perfil riesgo directo 6 meses2"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_PER_RIESGO_DIRECTO_6MESES,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":indicador", OracleDbType.NVarchar2, ds.Tables["Identificador perfil riesgo directo 6 meses2"].Columns.IndexOf("indicador") == -1 ? "" : ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["indicador"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valor", OracleDbType.NVarchar2, ds.Tables["Identificador perfil riesgo directo 6 meses2"].Columns.IndexOf("valor") == -1 ? "" : ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["valor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fecha", OracleDbType.Date, ds.Tables["Identificador perfil riesgo directo 6 meses2"].Columns.IndexOf("fecha") == -1 || ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["fecha"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["fecha"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_per_riesgo_directo_6meses: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--18.- Tabla Entidades que han consultado
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ENTIDAD_CONSULTA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_entidad_consulta: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Entidades que han consultado"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Entidades que han consultado"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ENTIDAD_CONSULTA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombrecliente", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("nombrecliente") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["nombrecliente"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes1", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes1") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes1"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes2", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes2") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes2"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes3", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes3") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes3"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes4", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes4") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes4"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes5", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes5") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes5"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes6", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes6") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes6"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes7", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes7") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes7"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes8", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes8") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes8"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes9", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes9") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes9"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes10", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes10") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes10"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes11", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes11") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes11"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mes12", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("mes12") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["mes12"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":resultadainv", OracleDbType.NVarchar2, ds.Tables["Entidades que han consultado"].Columns.IndexOf("resultadainv") == -1 ? "" : ds.Tables["Entidades que han consultado"].Rows[i]["resultadainv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_entidad_consulta: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--19.- Tabla Recursivo Detalle distribucion endeudamiento Educativo 3600
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ENDEUDAMIENTO_EDUCATIVO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_det_endeudamiento_educativo: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ENDEUDAMIENTO_EDUCATIVO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorteparam", OracleDbType.Date, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("fechacorteparam") == -1 || ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["fechacorteparam"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["fechacorteparam"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucionparam", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("codigoinstitucionparam") == -1 ? 0 : new OracleDecimal(Int32.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["codigoinstitucionparam"].ToString(), out int outInt) ? outInt : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocreditoparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("tipocreditoparam") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["tipocreditoparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("tipocredito") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["tipocredito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("saldodeuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["saldodeuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":titular", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("titular") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["titular"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":garante", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("garante") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["garante"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codeudor", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("codeudor") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["codeudor"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tarjetacredito", OracleDbType.Decimal, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("tarjetacredito") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["tarjetacredito"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":acuerdoconcordatorio", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("acuerdoconcordatorio") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["acuerdoconcordatorio"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":detalle", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("detalle") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["detalle"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":resaltadainv", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("resaltadainv") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["resaltadainv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcion", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("opcion") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["opcion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Columns.IndexOf("opcionparam") == -1 ? "" : ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["opcionparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_det_endeudamiento_educativo: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--20.- Tabla Recursivo Composicion estructura de vencimiento
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_COMP_ESTRUCTURA_VENCIMIENTO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_comp_estructura_vencimiento: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Recursivo Composicion estructura de vencimiento"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_COMP_ESTRUCTURA_VENCIMIENTO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("porvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["porvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengaint", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("nodevengaint") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["nodevengaint"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("saldodeuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["saldodeuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucionparam", OracleDbType.Decimal, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("codigoinstitucionparam") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["codigoinstitucionparam"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":acuerdoconcordatorio", OracleDbType.NVarchar2, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("acuerdoconcordatorio") == -1 ? "" : ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["acuerdoconcordatorio"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("institucionparam") == -1 ? "" : ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["institucionparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcion", OracleDbType.NVarchar2, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("opcion") == -1 ? "" : ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["opcion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Composicion estructura de vencimiento"].Columns.IndexOf("opcionparam") == -1 ? "" : ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["opcionparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_comp_estructura_vencimiento: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--21.- Tabla Recursivo deuda historica 3601
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_RECURSIVO_DEUDA_HISTORICA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_recursivo_deuda_historica: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Recursivo deuda historica 3601"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Recursivo deuda historica 3601"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_RECURSIVO_DEUDA_HISTORICA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Recursivo deuda historica 3601"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorteparam", OracleDbType.Date, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("fechacorteparam") == -1 || ds.Tables["Recursivo deuda historica 3601"].Rows[i]["fechacorteparam"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["fechacorteparam"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("porvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["porvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengaint", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("nodevengaint") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["nodevengaint"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido0a1", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido0a1") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido0a1"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido1a2", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido1a2") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido1a2"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido2a3", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido2a3") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido2a3"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido3a6", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido3a6") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido3a6"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido6a9", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido6a9") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido6a9"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido9a12", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido9a12") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido9a12"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido12a24", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido12a24") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido12a24"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido24", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido24") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido24"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido36", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("vencido36") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["vencido36"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("saldodeuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica 3601"].Rows[i]["saldodeuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudaparam", OracleDbType.NVarchar2, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("tipodeudaparam") == -1 ? "" : ds.Tables["Recursivo deuda historica 3601"].Rows[i]["tipodeudaparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcion", OracleDbType.NVarchar2, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("opcion") == -1 ? "" : ds.Tables["Recursivo deuda historica 3601"].Rows[i]["opcion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo deuda historica 3601"].Columns.IndexOf("opcionparam") == -1 ? "" : ds.Tables["Recursivo deuda historica 3601"].Rows[i]["opcionparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_recursivo_deuda_historica: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--22.- Tabla Creditos otorgados 12 ultimos meses Educativo 3600
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_CREDITO_EDUCATIVO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_credito_educativo: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_CREDITO_EDUCATIVO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("codigoinstitucioninv") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codigoinstitucioninv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":estadooprecion", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("estadooprecion") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["estadooprecion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("tipocredito") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["tipocredito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valoroperacion", OracleDbType.Decimal, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("valoroperacion") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["valoroperacion"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":titular", OracleDbType.Decimal, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("titular") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["titular"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codeudor", OracleDbType.Decimal, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("codeudor") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codeudor"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":garante", OracleDbType.Decimal, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("garante") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["garante"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaconcesion", OracleDbType.Date, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("fechaconcesion") == -1 || ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["fechaconcesion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["fechaconcesion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechavencimiento", OracleDbType.Date, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("fechavencimiento") == -1 || ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["fechavencimiento"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["fechavencimiento"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codestadoopinv", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("codestadoopinv") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codestadoopinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codtipocreditoinv", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("codtipocreditoinv") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codtipocreditoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codtipodeudorinv", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("codtipodeudorinv") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codtipodeudorinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codcalificacioninv", OracleDbType.NVarchar2, ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Columns.IndexOf("codcalificacioninv") == -1 ? "" : ds.Tables["Creditos otorgados 12 ultimos meses Educativo 3600"].Rows[i]["codcalificacioninv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_credito_educativo: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--23.- Tabla Tarjetas de credito anuladas por mal manejo
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_TARJETA_CREDITO_ANULADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_tarjeta_credito_anulada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Tarjetas de credito anuladas por mal manejo"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_TARJETA_CREDITO_ANULADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Tarjetas de credito anuladas por mal manejo"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Tarjetas de credito anuladas por mal manejo"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_tarjeta_credito_anulada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--24.- Tabla Ultimas 10 operaciones canceladas
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ULTIMA_OPERACION_CANCELADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_ultima_operacion_cancelada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Ultimas 10 operaciones canceladas"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Ultimas 10 operaciones canceladas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ULTIMA_OPERACION_CANCELADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.Decimal, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("codigoinstitucioninv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["codigoinstitucioninv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerooperaciones", OracleDbType.NVarchar2, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("numerooperaciones") == -1 ? "" : ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["numerooperaciones"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valororiginal", OracleDbType.Decimal, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("valororiginal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["valororiginal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codformacancelacioninv", OracleDbType.NVarchar2, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("codformacancelacioninv") == -1 ? "" : ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["codformacancelacioninv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":formacancelacion", OracleDbType.NVarchar2, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("formacancelacion") == -1 ? "" : ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["formacancelacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacancelacion", OracleDbType.Date, ds.Tables["Ultimas 10 operaciones canceladas"].Columns.IndexOf("fechacancelacion") == -1 || ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["fechacancelacion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["fechacancelacion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_ultima_operacion_cancelada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--25.- Tabla Recursivo Garantias personales codeudores operaciones vigentes
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_GARANTIA_PERSONAL_CODEUDOR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_garantia_personal_codeudor: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_GARANTIA_PERSONAL_CODEUDOR,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombretitular", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("nombretitular") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["nombretitular"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":identificaciontitular", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("identificaciontitular") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["identificaciontitular"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerooperacion", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("numerooperacion") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["numerooperacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":deudatotal", OracleDbType.Decimal, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("deudatotal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["deudatotal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucionparam", OracleDbType.Decimal, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("codigoinstitucionparam") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["codigoinstitucionparam"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":operacionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("operacionparam") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["operacionparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigotipodeudorparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("codigotipodeudorparam") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["codigotipodeudorparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodocumentotitularparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("tipodocumentotitularparam") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["tipodocumentotitularparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerodocumentotitularparam", OracleDbType.NVarchar2, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("numerodocumentotitularparam") == -1 ? "" : ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["numerodocumentotitularparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorteparam", OracleDbType.Date, ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Columns.IndexOf("fechacorteparam") == -1 || ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["fechacorteparam"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["fechacorteparam"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_garantia_personal_codeudor: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--26.- Tabla Vinculaciones a Instituciones Financieras
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_VINCULACION_INST_FINANCIERA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_vinculacion_inst_financiera: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Vinculaciones a Instituciones Financieras"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Vinculaciones a Instituciones Financieras"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_VINCULACION_INST_FINANCIERA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.Decimal, ds.Tables["Vinculaciones a Instituciones Financieras"].Columns.IndexOf("codigoinstitucioninv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["codigoinstitucioninv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Vinculaciones a Instituciones Financieras"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vinculacion", OracleDbType.NVarchar2, ds.Tables["Vinculaciones a Instituciones Financieras"].Columns.IndexOf("vinculacion") == -1 ? "" : ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["vinculacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":causal", OracleDbType.NVarchar2, ds.Tables["Vinculaciones a Instituciones Financieras"].Columns.IndexOf("causal") == -1 ? "" : ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["causal"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_vinculacion_inst_financiera: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--27.- Tabla Analisis detalle del vencido
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_ANALISIS_DETALLE_VENCIDO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_analisis_detalle_vencido: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Analisis detalle del vencido"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Analisis detalle del vencido"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_ANALISIS_DETALLE_VENCIDO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Analisis detalle del vencido"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Analisis detalle del vencido"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.NVarchar2, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("codigoinstitucioninv") == -1 ? "" : ds.Tables["Analisis detalle del vencido"].Rows[i]["codigoinstitucioninv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Analisis detalle del vencido"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido0a1", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido0a1") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido0a1"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido1a2", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido1a2") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido1a2"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido2a3", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido2a3") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido2a3"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido3a6", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido3a6") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido3a6"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido6a9", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido6a9") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido6a9"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido9a12", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido9a12") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido9a12"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido12a24", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido12a24") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido12a24"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido24a36", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido24a36") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido24a36"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido36", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("vencido36") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido36"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengainteresesinv", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("nodevengainteresesinv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["nodevengainteresesinv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencidoinv", OracleDbType.Decimal, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("totalvencidoinv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["totalvencidoinv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":acuerdoconcordato", OracleDbType.NVarchar2, ds.Tables["Analisis detalle del vencido"].Columns.IndexOf("acuerdoconcordato") == -1 ? "" : ds.Tables["Analisis detalle del vencido"].Rows[i]["acuerdoconcordato"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_analisis_detalle_vencido: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--28.- Tabla Analisis saldos por vencer sistema financiero
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_SALDOS_POR_VENCER_SIS_FIN,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_saldo_por_vencer_sis_fin: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Analisis saldos por vencer sistema financiero"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Analisis saldos por vencer sistema financiero"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_SALDOS_POR_VENCER_SIS_FIN,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("codigoinstitucioninv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["codigoinstitucioninv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalporvencer", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("totalporvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["totalporvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer0a1", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("porvencer0a1") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["porvencer0a1"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer1a3", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("porvencer1a3") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["porvencer1a3"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer3a6", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("porvencer3a6") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["porvencer3a6"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer6a12", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("porvencer6a12") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["porvencer6a12"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer12", OracleDbType.Decimal, ds.Tables["Analisis saldos por vencer sistema financiero"].Columns.IndexOf("porvencer12") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["porvencer12"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_saldo_por_vencer_sis_fin: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--29.- Tabla Contribuyente especial: Esta informacion ya no es proporcionada por la SBS
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_CONTRIBUYENTE_ESPECIAL,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_contribuyente_especial: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Contribuyente especial"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Contribuyente especial"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_CONTRIBUYENTE_ESPECIAL,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombresujeto", OracleDbType.NVarchar2, ds.Tables["Contribuyente especial"].Columns.IndexOf("nombresujeto") == -1 ? "" : ds.Tables["Contribuyente especial"].Rows[i]["nombresujeto"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":provincia", OracleDbType.NVarchar2, ds.Tables["Contribuyente especial"].Columns.IndexOf("provincia") == -1 ? "" : ds.Tables["Contribuyente especial"].Rows[i]["provincia"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechanotificacion", OracleDbType.NVarchar2, ds.Tables["Contribuyente especial"].Columns.IndexOf("fechanotificacion") == -1 ? "" : ds.Tables["Contribuyente especial"].Rows[i]["fechanotificacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_contribuyente_especial: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--30.- Tabla WSO Graficar Evolucion Deuda 3 Sistemas
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_GRAFICO_EVOLUCION_DEUDA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_grafico_evolucion_deuda: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_GRAFICO_EVOLUCION_DEUDA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":total", OracleDbType.Decimal, ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Columns.IndexOf("total") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Rows[i]["total"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencidos", OracleDbType.Decimal, ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Columns.IndexOf("vencidos") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Rows[i]["vencidos"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":opcion", OracleDbType.NVarchar2, ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Columns.IndexOf("opcion") == -1 ? "" : ds.Tables["WSO Graficar Evolucion Deuda 3 Sistemas"].Rows[i]["opcion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_grafico_evolucion_deuda: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--31.- Tabla Información posterior a Fecha de Corte - Operaciones Canceladas
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INFO_OPERACION_CANCELADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_info_operacion_cancelada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INFO_OPERACION_CANCELADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerooperacion", OracleDbType.NVarchar2, ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Columns.IndexOf("numerooperacion") == -1 ? "" : ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows[i]["numerooperacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacancelacion", OracleDbType.Date, ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Columns.IndexOf("fechacancelacion") == -1 || ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows[i]["fechacancelacion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Información posterior a Fecha de Corte - Operaciones Canceladas"].Rows[i]["fechacancelacion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_info_operacion_cancelada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--32.- Tabla Información posterior a Fecha de Corte - Tarjetas Canceladas
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INFO_TARJETA_CANCELADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_info_tarjeta_cancelada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INFO_TARJETA_CANCELADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerotarjeta", OracleDbType.NVarchar2, ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Columns.IndexOf("numerotarjeta") == -1 ? "" : ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows[i]["numerotarjeta"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacancelacion", OracleDbType.Date, ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Columns.IndexOf("fechacancelacion") == -1 || ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows[i]["fechacancelacion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Información posterior a Fecha de Corte - Tarjetas Canceladas"].Rows[i]["fechacancelacion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_info_tarjeta_cancelada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--33.- Tabla Sujeto Al Dia Infocom
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_SUJETO_AL_DIA_INFOCOM,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_sujeto_al_dia_infocom: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Sujeto Al Dia Infocom"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Sujeto Al Dia Infocom"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_SUJETO_AL_DIA_INFOCOM,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Sujeto Al Dia Infocom"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Sujeto Al Dia Infocom"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.NVarchar2, ds.Tables["Sujeto Al Dia Infocom"].Columns.IndexOf("fechacorte") == -1 ? "" : ds.Tables["Sujeto Al Dia Infocom"].Rows[i]["fechacorte"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mensaje", OracleDbType.NVarchar2, ds.Tables["Sujeto Al Dia Infocom"].Columns.IndexOf("mensaje") == -1 ? "" : ds.Tables["Sujeto Al Dia Infocom"].Rows[i]["mensaje"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_sujeto_al_dia_infocom: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--34.- Tabla MensajeTieneOpEnIfisLiquidadas: No hay como testear en ambiente de DESARROLLO
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_MSJTIENEOPENIFISLIQUIDADA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_msjtieneopenifisliquidada: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["MensajeTieneOpEnIfisLiquidadas"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["MensajeTieneOpEnIfisLiquidadas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_MSJTIENEOPENIFISLIQUIDADA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":column1", OracleDbType.NVarchar2, ds.Tables["MensajeTieneOpEnIfisLiquidadas"].Columns.IndexOf("column1") == -1 ? "" : ds.Tables["MensajeTieneOpEnIfisLiquidadas"].Rows[i]["column1"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_msjtieneopenifisliquidada: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--35.- Tabla Score V4_V10
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_SCORE_V4_V10,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_score_v4_v10: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Score V4_V10"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Score V4_V10"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_SCORE_V4_V10,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":score", OracleDbType.Decimal, ds.Tables["Score V4_V10"].Columns.IndexOf("score") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["score"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalacum", OracleDbType.Decimal, ds.Tables["Score V4_V10"].Columns.IndexOf("totalacum") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["totalacum"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tasademalosacum", OracleDbType.Decimal, ds.Tables["Score V4_V10"].Columns.IndexOf("tasademalosacum") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["tasademalosacum"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":scoremin", OracleDbType.Decimal, ds.Tables["Score V4_V10"].Columns.IndexOf("scoremin") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["scoremin"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":scoremax", OracleDbType.Decimal, ds.Tables["Score V4_V10"].Columns.IndexOf("scoremax") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["scoremax"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechainicial", OracleDbType.Date, ds.Tables["Score V4_V10"].Columns.IndexOf("fechainicial") == -1 || ds.Tables["Score V4_V10"].Rows[i]["fechainicial"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Score V4_V10"].Rows[i]["fechainicial"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechafinal", OracleDbType.Date, ds.Tables["Score V4_V10"].Columns.IndexOf("fechafinal") == -1 || ds.Tables["Score V4_V10"].Rows[i]["fechafinal"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Score V4_V10"].Rows[i]["fechafinal"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_score_v4_v10: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--36.- Tabla Reclamo Sujeto: No hay como testear en ambiente de DESARROLLO
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_RECLAMO_SUJETO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_reclamo_sujeto: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Reclamo Sujeto"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Reclamo Sujeto"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_RECLAMO_SUJETO,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":column1", OracleDbType.NVarchar2, ds.Tables["Reclamo Sujeto"].Columns.IndexOf("column1") == -1 ? "" : ds.Tables["Reclamo Sujeto"].Rows[i]["column1"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_reclamo_sujeto: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--37.- Tabla Deuda reportada por INFOCOM (excluyendo IESS)
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DEUDA_REPORTADA_INFOCOM,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_deuda_reportada_infocom: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DEUDA_REPORTADA_INFOCOM,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":total", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("total") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["total"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("porvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["porvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengaintinv", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("nodevengaintinv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["nodevengaintinv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":diasvencido", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("diasvencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["diasvencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codigoinstitucioninv", OracleDbType.Decimal, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("codigoinstitucioninv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["codigoinstitucioninv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":codtipodeudorinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("codtipodeudorinv") == -1 ? "" : ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["codtipodeudorinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consultainv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("NumeroDocumentoInv") == -1 ? "" : ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NumeroDocumentoInv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombresujetoinv", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Columns.IndexOf("nombresujetoinv") == -1 ? "" : ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["nombresujetoinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_deuda_reportada_infocom: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--38.- Tabla Deuda Refinanciada Infocom: Actualmente el sistema comercial no nos entrega esta informacion
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DEUDA_REFINANCIADA_INFOCOM,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_deuda_refinanciada_infocom: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Deuda Refinanciada Infocom"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Deuda Refinanciada Infocom"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DEUDA_REFINANCIADA_INFOCOM,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Deuda Refinanciada Infocom"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Deuda Refinanciada Infocom"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fecha", OracleDbType.NVarchar2, ds.Tables["Deuda Refinanciada Infocom"].Columns.IndexOf("fecha") == -1 ? "" : ds.Tables["Deuda Refinanciada Infocom"].Rows[i]["fecha"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":observacion", OracleDbType.NVarchar2, ds.Tables["Deuda Refinanciada Infocom"].Columns.IndexOf("observacion") == -1 ? "" : ds.Tables["Deuda Refinanciada Infocom"].Rows[i]["observacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_deuda_refinanciada_infocom: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--39.- Tabla Deuda reportada por Seguridad Social: Segmento no envia informacion, ya que el IESS no esta reportando actualmente
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DEUDA_SEGURIDAD_SOCIAL,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_deuda_seguridad_social: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Deuda reportada por Seguridad Social"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Deuda reportada por Seguridad Social"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DEUDA_SEGURIDAD_SOCIAL,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("tipocredito") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["tipocredito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cupomontooriginal", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("cupomontooriginal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["cupomontooriginal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaapertura", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("fechaapertura") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["fechaapertura"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechavencimiento", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("fechavencimiento") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["fechavencimiento"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":causalvinculacion", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("causalvinculacion") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["causalvinculacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":calificacion", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("calificacion") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["calificacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":calificacionhomologada", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("calificacionhomologada") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["calificacionhomologada"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencer", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("totalvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["totalvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengaint", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("nodevengaint") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["nodevengaint"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencido", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("totalvencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["totalvencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("saldodeuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["saldodeuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":acuerdoconcordato", OracleDbType.NVarchar2, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("acuerdoconcordato") == -1 ? "" : ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["acuerdoconcordato"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotamensual", OracleDbType.Decimal, ds.Tables["Deuda reportada por Seguridad Social"].Columns.IndexOf("cuotamensual") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["cuotamensual"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_deuda_seguridad_social: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--40.- Tabla Informacion SBS-BIESS (Segmento no envia informacion, ya que el IESS no esta reportando actualmente)
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INFORMACION_SBS_BIESS,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_informacion_sbs_biess: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Informacion SBS-BIESS"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Informacion SBS-BIESS"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INFORMACION_SBS_BIESS,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":nrooperacion", OracleDbType.NVarchar2, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("nrooperacion") == -1 ? "" : ds.Tables["Informacion SBS-BIESS"].Rows[i]["nrooperacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":acreedor", OracleDbType.NVarchar2, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("acreedor") == -1 ? "" : ds.Tables["Informacion SBS-BIESS"].Rows[i]["acreedor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Informacion SBS-BIESS"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Informacion SBS-BIESS"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Informacion SBS-BIESS"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("tipocredito") == -1 ? "" : ds.Tables["Informacion SBS-BIESS"].Rows[i]["tipocredito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("saldodeuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Informacion SBS-BIESS"].Rows[i]["saldodeuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valorporvencer", OracleDbType.NVarchar2, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("valorporvencer") == -1 ? "" : ds.Tables["Informacion SBS-BIESS"].Rows[i]["valorporvencer"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valorvencido", OracleDbType.Decimal, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("valorvencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Informacion SBS-BIESS"].Rows[i]["valorvencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotavigente", OracleDbType.Decimal, ds.Tables["Informacion SBS-BIESS"].Columns.IndexOf("cuotavigente") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Informacion SBS-BIESS"].Rows[i]["cuotavigente"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_informacion_sbs_biess: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--41.- Tabla Informacion BIESS HISTORIA (Segmento no envia informacion, ya que el IESS no esta reportando actualmente)
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INFORMACION_BIESS_HISTORIA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_informacion_biess_historia: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Informacion BIESS HISTORIA"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Informacion BIESS HISTORIA"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INFORMACION_BIESS_HISTORIA,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudaparam", OracleDbType.NVarchar2, ds.Tables["Informacion BIESS HISTORIA"].Columns.IndexOf("tipodeudaparam") == -1 ? "" : ds.Tables["Informacion BIESS HISTORIA"].Rows[i]["tipodeudaparam"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":mesesatrasparam", OracleDbType.Decimal, ds.Tables["Informacion BIESS HISTORIA"].Columns.IndexOf("mesesatrasparam") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Informacion BIESS HISTORIA"].Rows[i]["mesesatrasparam"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_informacion_biess_historia: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--42.- Tabla Valor deuda total en los 3 segmentos SIN IESS 360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DEUDA_TOTAL_TRES_SEGMENTOS,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_deuda_total_tres_segmentos: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DEUDA_TOTAL_TRES_SEGMENTOS,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":titulo", OracleDbType.NVarchar2, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("titulo") == -1 ? "" : ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["titulo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":titulowsinv", OracleDbType.NVarchar2, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("titulowsinv") == -1 ? "" : ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["titulowsinv"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":porvencer", OracleDbType.Decimal, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("porvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["porvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nodevengaint", OracleDbType.Decimal, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("nodevengaint") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["nodevengaint"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":vencido", OracleDbType.Decimal, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":total", OracleDbType.Decimal, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("total") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["total"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demandajudicial", OracleDbType.Decimal, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("demandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["demandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":carteracastigada", OracleDbType.Decimal, ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Columns.IndexOf("carteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS 360"].Rows[i]["carteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_deuda_total_tres_segmentos: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--43.- Tabla Cuota estimada Mensual Web
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_CUOTA_ESTIMADA_MENSUAL_WEB,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_cuota_estimada_mensual_web: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Cuota estimada Mensual Web"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Cuota estimada Mensual Web"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_CUOTA_ESTIMADA_MENSUAL_WEB,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":pago", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("pago") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["pago"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerocreditoscomercial", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("numerocreditoscomercial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["numerocreditoscomercial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencido", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("totalvencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["totalvencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totaldemanda", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("totaldemanda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["totaldemanda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalcartera", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("totalcartera") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["totalcartera"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerocreditosiece", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("numerocreditosiece") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["numerocreditosiece"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerooperacionesexcluidas", OracleDbType.Decimal, ds.Tables["Cuota estimada Mensual Web"].Columns.IndexOf("numerooperacionesexcluidas") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["numerooperacionesexcluidas"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_cuota_estimada_mensual_web: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--44.- Tabla Garantias personales codeudores operaciones no vigentes
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_GAR_PERSONALES_NO_VIGENTES,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_gar_personales_no_vigentes: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Garantias personales codeudores operaciones no vigentes"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_GAR_PERSONALES_NO_VIGENTES,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaconcesion", OracleDbType.Date, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("fechaconcesion") == -1 || ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaconcesion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaconcesion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaeliminacin", OracleDbType.Date, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("fechaeliminacin") == -1 || ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaeliminacin"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaeliminacin"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerodocumento", OracleDbType.NVarchar2, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("numerodocumento") == -1 ? "" : ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["numerodocumento"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nombresujeto", OracleDbType.NVarchar2, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("nombresujeto") == -1 ? "" : ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["nombresujeto"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numerooperacion", OracleDbType.NVarchar2, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("numerooperacion") == -1 ? "" : ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["numerooperacion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valoroperacion", OracleDbType.Decimal, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("valoroperacion") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["valoroperacion"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacancelacin", OracleDbType.Date, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("fechacancelacin") == -1 || ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacancelacin"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacancelacin"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorteinv", OracleDbType.Date, ds.Tables["Garantias personales codeudores operaciones no vigentes"].Columns.IndexOf("fechacorteinv") == -1 || ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacorteinv"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacorteinv"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_gar_personales_no_vigentes: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--45.- Tabla Indicador COVID0
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_INDICADOR_COVID,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_indicador_covid: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Indicador COVID0"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Indicador COVID0"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_INDICADOR_COVID,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fecha", OracleDbType.NVarchar2, ds.Tables["Indicador COVID0"].Columns.IndexOf("fecha") == -1 ? "" : ds.Tables["Indicador COVID0"].Rows[i]["fecha"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":escenario1", OracleDbType.Decimal, ds.Tables["Indicador COVID0"].Columns.IndexOf("escenario1") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID0"].Rows[i]["escenario1"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":incomepredictor", OracleDbType.Decimal, ds.Tables["Indicador COVID0"].Columns.IndexOf("incomepredictor") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID0"].Rows[i]["incomepredictor"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotafinanciera", OracleDbType.NVarchar2, ds.Tables["Indicador COVID0"].Columns.IndexOf("cuota financiera") == -1 ? "" : ds.Tables["Indicador COVID0"].Rows[i]["cuota financiera"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":indicadorcovid", OracleDbType.NVarchar2, ds.Tables["Indicador COVID0"].Columns.IndexOf("indicador covid") == -1 ? "" : ds.Tables["Indicador COVID0"].Rows[i]["indicador covid"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_indicador_covid: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--46.- Tabla DetalleDeudaActualReportadaRFR360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DETALLA_DEUDA_REPORTADA_RFR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_detalle_deuda_reportada_rfr: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["DetalleDeudaActualReportadaRFR360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DETALLA_DEUDA_REPORTADA_RFR,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Institución") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Institución"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Fecha de Corte") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Fecha de Corte"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tiporiesgo", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Tipo Riesgo") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Tipo Riesgo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Tipo Crédito") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Tipo Crédito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cupo_montooriginal", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Cupo / Monto Original") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Cupo / Monto Original"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaapertura", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Fecha de Apertura") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Fecha de Apertura"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechavencimiento", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Fecha de Vencimiento") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Fecha de Vencimiento"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":calif_propia", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Calif. Propia") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Calif. Propia"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencer", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Total Vencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Total Vencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ndi", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("ndi") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["ndi"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencido", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Total Vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Total Vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demanda_judicial", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Dem. Jud.") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Dem. Jud."].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cartera_castigada", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Cart. Cast") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Cart. Cast"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Saldo Deuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Saldo Deuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotamensual", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaRFR360"].Columns.IndexOf("Cuota Mensual") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Cuota Mensual"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_detalle_deuda_reportada_rfr: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--47.- Tabla DetalleDeudaActualReportadaSBS360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DETALLA_DEUDA_REPORTADA_SBS,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_detalle_deuda_reportada_sbs: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["DetalleDeudaActualReportadaSBS360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DETALLA_DEUDA_REPORTADA_SBS,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Institucion") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Fecha de Corte") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Fecha de Corte"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tiporiesgo", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Tipo Riesgo") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Tipo Riesgo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Tipo Credito") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Tipo Credito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cupo_montooriginal", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Cupo / Monto Original") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Cupo / Monto Original"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaapertura", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Fecha de Apertura") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Fecha de Apertura"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechavencimiento", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Fecha de Vencimiento") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Fecha de Vencimiento"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":calif_propia", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Calif. Propia") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Calif. Propia"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencer", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Total Vencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Total Vencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ndi", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("ndi") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["ndi"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencido", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Total Vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Total Vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demanda_judicial", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Dem. Jud.") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Dem. Jud."].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cartera_castigada", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Cart. Cast") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Cart. Cast"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Saldo Deuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Saldo Deuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotamensual", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSBS360"].Columns.IndexOf("Cuota Mensual") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Cuota Mensual"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_detalle_deuda_reportada_sbs: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--48.- Tabla DetalleDeudaActualReportadaSICOM360
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_DET_DEUDA_REPORTADA_SICOM,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_det_deuda_reportada_sicom: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["DetalleDeudaActualReportadaSICOM360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_DET_DEUDA_REPORTADA_SICOM,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Institución") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Institución"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Fecha de Corte") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Fecha de Corte"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tiporiesgo", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Tipo Riesgo") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Tipo Riesgo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Tipo Crédito") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Tipo Crédito"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cupo_montooriginal", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Cupo / Monto Original") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Cupo / Monto Original"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechaapertura", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Fecha de Apertura") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Fecha de Apertura"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechavencimiento", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Fecha de Vencimiento") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Fecha de Vencimiento"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":calif_propia", OracleDbType.NVarchar2, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Calif. Propia") == -1 ? "" : ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Calif. Propia"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencer", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Total Vencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Total Vencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ndi", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("ndi") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["ndi"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":totalvencido", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Total Vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Total Vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":demanda_judicial", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Dem. Jud.") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Dem. Jud."].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cartera_castigada", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Cart. Cast") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Cart. Cast"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":saldodeuda", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Saldo Deuda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Saldo Deuda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cuotamensual", OracleDbType.Decimal, ds.Tables["DetalleDeudaActualReportadaSICOM360"].Columns.IndexOf("Cuota Mensual") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSICOM360"].Rows[i]["Cuota Mensual"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_det_deuda_reportada_sicom: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--49.- Tabla Evolucion Historica y Dist Endeudamiento RFR
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_RFR,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_evo_his_endeudamiento_rfr: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_RFR,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("fechacorte") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["fechacorte"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nom_institucion", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("nom_institucion") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["nom_institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nom_tipo_cred", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("nom_tipo_cred") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["nom_tipo_cred"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipo_deudor", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("tipo_deudor") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["tipo_deudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cod_calificacion_origen", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("cod_calificacion_origen") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["cod_calificacion_origen"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_x_vencer", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("val_x_vencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["val_x_vencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_vencido", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("val_vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["val_vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_ndi", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("val_ndi") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["val_ndi"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_dem_judicial", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("val_dem_judicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["val_dem_judicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_cart_castigada", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("val_cart_castigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["val_cart_castigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":num_dias_vencido_actualizado", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Columns.IndexOf("num_dias_vencido_actualizado") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["num_dias_vencido_actualizado"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_evo_his_endeudamiento_rfr: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--50.- Tabla Evolucion Historica y Dist Endeudamiento SICOM
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_SICOM,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_evo_his_endeudamiento_sicom: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_SICOM,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":fechacorte", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("fechacorte") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["fechacorte"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nom_institucion", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("nom_institucion") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["nom_institucion"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tipo_deudor", OracleDbType.NVarchar2, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("tipo_deudor") == -1 ? "" : ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["tipo_deudor"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_x_vencer", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("val_x_vencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_x_vencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_vencido", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("val_vencido") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_vencido"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_ndi", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("val_ndi") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_ndi"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_dem_judicial", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("val_dem_judicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_dem_judicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":val_cart_castigada", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("val_cart_castigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["val_cart_castigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":num_dias_vencido_actualizado", OracleDbType.Decimal, ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Columns.IndexOf("num_dias_vencido_actualizado") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["num_dias_vencido_actualizado"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_evo_his_endeudamiento_sicom: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                //--51.- Tabla Factores que influyen ScoreV4 (IMPORTANTE)
                //--INICIO
                /**
                 * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                 * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                 */
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DELETE_EQUIFAX_FACTORES_INFLUYEN_SCOREV4,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "DELETE equifax.datamodel_trama_xml_factores_influyen_scorev4: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }
                //--FIN

                if (ds.Tables["Factores que influyen ScoreV4"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Factores que influyen ScoreV4"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand
                        {
                            Connection = cn,
                            CommandText = Querys.SQL_INSERT_EQUIFAX_FACTORES_INFLUYEN_SCOREV4,
                            CommandType = CommandType.Text,
                            BindByName = true
                        };

                        myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, seqTramaXML, ParameterDirection.Input);
                        myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                        myCMD.Parameters.Add(":segmento", OracleDbType.NVarchar2, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("segmento") == -1 ? "" : ds.Tables["Factores que influyen ScoreV4"].Rows[i]["segmento"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cupotarjetacredito", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("cupotarjetacredito") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["cupotarjetacredito"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tiempodesdeprimercredito", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("tiempodesdeprimercredito") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["tiempodesdeprimercredito"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":utilizaciontc", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("utilizaciontc") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["utilizaciontc"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":deudatotal", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("deudatotal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["deudatotal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":maximomontootrogado", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("maximomontootrogado") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["maximomontootrogado"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":diadeatraso", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("diadeatraso") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["diadeatraso"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ratiodeudareciente", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("ratiodeudareciente") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["ratiodeudareciente"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":ratiodeudavencida", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("ratiodeudavencida") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["ratiodeudavencida"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":tiemposinoperaciones", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("tiemposinoperaciones") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["tiemposinoperaciones"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":presenciaconsultas", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("presenciaconsultas") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["presenciaconsultas"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":presenciamora", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("presenciamora") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["presenciamora"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cantidadoperacionessinmora", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("cantidadoperacionessinmora") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["cantidadoperacionessinmora"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":presenciacreditoshipotecarios", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("presenciacreditoshipotecarios") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["presenciacreditoshipotecarios"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":nivelriesgo", OracleDbType.NVarchar2, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("nivelriesgo") == -1 ? "" : ds.Tables["Factores que influyen ScoreV4"].Rows[i]["nivelriesgo"].ToString(), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valordeudasvencidas", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("valordeudasvencidas") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["valordeudasvencidas"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":presenciadeudacastigadaodemanda", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("presenciadeudacastigadaodemanda") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["presenciadeudacastigadaodemanda"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":cantidadoperacionesconmora", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("cantidadoperacionesconmora") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["cantidadoperacionesconmora"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":valordeudascastigadasdemandajudicial", OracleDbType.Decimal, ds.Tables["Factores que influyen ScoreV4"].Columns.IndexOf("valordeudascastigadasdemandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["valordeudascastigadasdemandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                        myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                        insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        if (!insert || sError.Trim().Length != 0)
                        {
                            sError = "equifax.datamodel_trama_xml_factores_influyen_scorev4: " + sError;
                            myTrans.Rollback();
                            cn.Close();
                            return insert;
                        }

                        aux++;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean GuardaReporteDetOpeEntidades(DataSet dsTrama, string numeroIdentificacion, out string sError)
        {
            Boolean insert = false;
            int aux;

            sError = "";
            Decimal outDecimal;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                //---Se extrae los XML (SB, SEPS, SICOM)                           
                for (int x = 0; x < dsTrama.Tables[0].Rows.Count; x++)
                {
                    //--Ahora transformo el string en DataSet    
                    DataSet ds = new DataSet();
                    ds.ReadXml(new System.Xml.XmlTextReader(new System.IO.StringReader(dsTrama.Tables[0].Rows[x]["RESPONSE"].ToString())));

                    long idTramaXMLOE = long.Parse(dsTrama.Tables[0].Rows[x]["ID_TRAMAXML"].ToString());

                    /**
                     * Elimino registros en caso de existir datos con el mismo ID_TRAMAXML. Esto se puede dar cuando dan errores al guardar la informacion en la primera consulta
                     * y luego toca reprocesar el XML guardado en esquema.datamodel_cab_consulta_trama_xml
                     */
                    myCMD = new OracleCommand
                    {
                        Connection = cn,
                        CommandText = Querys.SQL_DELETE_EQUIFAX_ANALISIS_OPE_DEUDA_HIST_EDU,
                        CommandType = CommandType.Text,
                        BindByName = true
                    };

                    myCMD.Parameters.Add(":idtrama", OracleDbType.Decimal, idTramaXMLOE, ParameterDirection.Input);
                    myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                    insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!insert || sError.Trim().Length != 0)
                    {
                        sError = "DELETE equifax.datamodel_trama_xml_analisis_ope_deuda_hist_edu: " + sError;
                        myTrans.Rollback();
                        cn.Close();
                        return insert;
                    }

                    //--52.- Tabla Recursivo analisis operaciones deuda historica Educativo 360
                    if (ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"] != null)
                    {
                        aux = 1;

                        for (int i = 0; i < ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand
                            {
                                Connection = cn,
                                CommandText = Querys.SQL_INSERT_EQUIFAX_ANALISIS_OPE_DEUDA_HIST_EDU,
                                CommandType = CommandType.Text,
                                BindByName = true
                            };

                            myCMD.Parameters.Add(":id_tramaxml", OracleDbType.Decimal, idTramaXMLOE, ParameterDirection.Input);
                            myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                            myCMD.Parameters.Add(":fechacorte", OracleDbType.Date, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("fechacorte") == -1 || ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechacorte"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                            myCMD.Parameters.Add(":operacion", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("operacion") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["operacion"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":fechaoperacion", OracleDbType.Date, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("fechaoperacion") == -1 || ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechaoperacion"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechaoperacion"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                            myCMD.Parameters.Add(":institucion", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("institucion") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["institucion"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":tipodeudor", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("tipodeudor") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["tipodeudor"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":tipocredito", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("tipocredito") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["tipocredito"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":calificacion", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("calificacion") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["calificacion"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":calificacionhomologada", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("calificacionhomologada") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["calificacionhomologada"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valortotal", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valortotal") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valortotal"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valortotalporvencer", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valortotalporvencer") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valortotalporvencer"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valortotalndi", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valortotalndi") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valortotalndi"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido0_1", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido0_1") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido0_1"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido1_2", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido1_2") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido1_2"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido2_3", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido2_3") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido2_3"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido3_6", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido3_6") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido3_6"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido6_9", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido6_9") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido6_9"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido9_12", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido9_12") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido9_12"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido12_24", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido12_24") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido12_24"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido24_36", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido24_36") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido24_36"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencido36", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencido36") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencido36"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valordemandajudicial", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valordemandajudicial") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valordemandajudicial"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorcarteracastigada", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorcarteracastigada") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorcarteracastigada"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":valorvencidoinv", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("valorvencidoinv") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["valorvencidoinv"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":operacionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("operacionparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["operacionparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":codigoinstitucionparam", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("codigoinstitucionparam") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["codigoinstitucionparam"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":tipodocumentoparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("tipodocumentoparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["tipodocumentoparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":numerodocumentoparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("numerodocumentoparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["numerodocumentoparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":tiporegistroparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("tiporegistroparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["tiporegistroparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":codigotarjetaparam", OracleDbType.Decimal, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("codigotarjetaparam") == -1 ? 0 : new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["codigotarjetaparam"].ToString(), out outDecimal) ? outDecimal : 0), ParameterDirection.Input);
                            myCMD.Parameters.Add(":codigotcparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("codigotcparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["codigotcparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":fechacorteparam", OracleDbType.Date, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("fechacorteparam") == -1 || ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechacorteparam"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechacorteparam"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                            myCMD.Parameters.Add(":fechainv", OracleDbType.Date, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("fechainv") == -1 || ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechainv"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechainv"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                            myCMD.Parameters.Add(":codigotipodeudorparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("codigotipodeudorparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["codigotipodeudorparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":fechatablainv", OracleDbType.Date, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("fechatablainv") == -1 || ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechatablainv"].ToString().Length == 0 ? OracleDate.Null : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["fechatablainv"].ToString()).ToString("dd/MM/yyyy"))), ParameterDirection.Input);
                            myCMD.Parameters.Add(":acuerdoconcordatorio", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("acuerdoconcordatorio") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["acuerdoconcordatorio"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":opcionparam", OracleDbType.NVarchar2, ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Columns.IndexOf("opcionparam") == -1 ? "" : ds.Tables["Recursivo analisis operaciones deuda historica Educativo 360"].Rows[i]["opcionparam"].ToString(), ParameterDirection.Input);
                            myCMD.Parameters.Add(":numeroregistro", OracleDbType.Decimal, aux, ParameterDirection.Input);

                            insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            if (!insert || sError.Trim().Length != 0)
                            {
                                sError = "equifax.datamodel_trama_xml_analisis_ope_deuda_hist_edu: " + sError;
                                myTrans.Rollback();
                                cn.Close();
                                return insert;
                            }

                            aux++;
                        }
                    }
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean InsertBatchConsultaMasivo(long numeroLote, DataSet dtSocios, int codigoProducto, out string sError)
        {
            Boolean insert;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_INSERT_EQUIFAX_BATCH_CONSULTA_MASIVO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_lote", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);
                myCMD.Parameters.Add(":total_registros", OracleDbType.Decimal, dtSocios.Tables[0].Rows.Count, ParameterDirection.Input);
                //myCMD.Parameters.Add(":fecha_inicio", OracleDbType.Date, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_producto", OracleDbType.Decimal, codigoProducto, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "equifax.datamodel_batch_consulta_masivo: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean UpdateBatchConsultaMasivo(int totalCorrectos, int totalIncorrectos, long numeroLote, int codigoProducto, out string sError)
        {
            Boolean insert;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_UPDATE_EQUIFAX_BATCH_CONSULTA_MASIVO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":total_correctos", OracleDbType.Decimal, totalCorrectos, ParameterDirection.Input);
                myCMD.Parameters.Add(":total_incorrectos", OracleDbType.Decimal, totalIncorrectos, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_lote", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_producto", OracleDbType.Decimal, codigoProducto, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert || sError.Trim().Length != 0)
                {
                    sError = "UPDATE equifax.datamodel_batch_consulta_masivo: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean InsertSociosConsultaMasivo(long numeroLote, DataSet dtSocios, int codigoProducto, out string sError)
        {
            Boolean insert = false;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                for (int i = 0; i < dtSocios.Tables[0].Rows.Count; i++)
                {
                    myCMD = new OracleCommand
                    {
                        Connection = cn,
                        CommandText = Querys.SQL_INSERT_EQUIFAX_BATCH_CONSULTA_MASIVO_AUDITORIA,
                        CommandType = CommandType.Text,
                        BindByName = true
                    };

                    myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, Convert.ToInt64(dtSocios.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString()), ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, dtSocios.Tables[0].Rows[i]["IDENTIFICACION"].ToString(), ParameterDirection.Input);
                    myCMD.Parameters.Add(":codigo_producto", OracleDbType.Decimal, codigoProducto, ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_lote", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);

                    insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!insert || sError.Trim().Length != 0)
                    {
                        sError = "equifax.datamodel_batch_consulta_masivo_auditoria: " + sError;
                        myTrans.Rollback();
                        cn.Close();
                        return insert;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        public Boolean UpdateSociosConsultaMasivo(ModelMasivoEquifax360 modeloMasivo, bool existeError, long numeroLote, out string sError, string sMensajeError = "")
        {
            Boolean insert;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                if (existeError)
                {
                    myCMD = new OracleCommand
                    {
                        Connection = cn,
                        CommandText = @"UPDATE equifax.datamodel_batch_consulta_masivo_auditoria SET cmas_fecha_consulta = sysdate, cmas_codigo_error = 2, cmas_descripcion_error = :descripcion_error WHERE cmas_codigo_socio = :codigo_socio AND cmas_numero_id_consulta = :numero_id_consulta AND cmas_numero_lote = :numero_lote",
                        CommandType = CommandType.Text,
                        BindByName = true
                    };

                    myCMD.Parameters.Add(":descripcion_error", OracleDbType.Clob, sMensajeError, ParameterDirection.Input);
                    myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, Convert.ToInt64(modeloMasivo.CodigoSocio), ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, modeloMasivo.CedulaSocio, ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_lote", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);

                    insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!insert || sError.Trim().Length != 0)
                    {
                        sError = "UPDATE equifax.datamodel_batch_consulta_masivo_auditoria: " + sError;
                        myTrans.Rollback();
                        cn.Close();
                        return insert;
                    }
                }
                else
                {
                    myCMD = new OracleCommand
                    {
                        Connection = cn,
                        CommandText = Querys.SQL_UPDATE_EQUIFAX_BATCH_CONSULTA_MASIVO_AUDITORIA,
                        CommandType = CommandType.Text,
                        BindByName = true
                    };

                    //--Se obtiene el Id Consulta Equifax
                    ModelEquifax360 idConsultaEquifax = modeloMasivo.respuestasJSON.sPayload;
                    //log.Info("IDENTIFICACION...: " + modeloMasivo.CedulaSocio + "\n");
                    //log.Info("JSON_RESP_EQ360...:CODIGO_ERROR: " + modeloMasivo.respuestasJSON.sRespuesta.CodigoError + " TIPO_ERROR: " + modeloMasivo.respuestasJSON.sRespuesta.TipoError + " DESC_ERROR: " + modeloMasivo.respuestasJSON.sRespuesta.DescripcionError + " ID_EQUIFAX: " + idConsultaEquifax.CodigoEquifax + "\n");

                    myCMD.Parameters.Add(":codigoconsulta", OracleDbType.Decimal, idConsultaEquifax.CodigoEquifax, ParameterDirection.Input);
                    myCMD.Parameters.Add(":codigo_error", OracleDbType.Decimal, Convert.ToInt64(modeloMasivo.respuestasJSON.sRespuesta.CodigoError), ParameterDirection.Input);
                    myCMD.Parameters.Add(":descripcion_error", OracleDbType.Clob, modeloMasivo.respuestasJSON.sRespuesta.DescripcionError, ParameterDirection.Input);
                    myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, Convert.ToInt64(modeloMasivo.CodigoSocio), ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_id_consulta", OracleDbType.NVarchar2, modeloMasivo.CedulaSocio, ParameterDirection.Input);
                    myCMD.Parameters.Add(":numero_lote", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);

                    insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    //insert = GrabarActualizarEliminar(myCMD, out sError);

                    if (!insert || sError.Trim().Length != 0)
                    {
                        sError = "UPDATE equifax.datamodel_batch_consulta_masivo_auditoria: " + sError;
                        myTrans.Rollback();
                        cn.Close();
                        return insert;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                insert = false;
                //myTrans.Rollback();
                //cn.Close();

                return insert;
            }
        }

        public long GetSeqExecuteBatch(out string sError)
        {
            long seq = 0;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_SEQ_EQUIFAX_BATCH_CONSULTA_MASIVO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "Ha ocurrido un error al obtener la secuencia para ejecutar el proceso masivo";
                    }
                    else
                    {
                        seq = long.Parse(ds.Tables[0].Rows[0]["NUMERO_LOTE"].ToString());
                    }
                }

                return seq;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;
                seq = 0;
                return seq;
            }
        }

        public void GetTotalsExecuteBatch(out int totalCorrectos, out int totalIncorrectos, int codigoProducto, long numeroLote, out string sError)
        {
            totalCorrectos = 0;
            totalIncorrectos = 0;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_DATA_EQUIFAX_EQUIFAX_BATCH,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_producto", OracleDbType.Decimal, codigoProducto, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_lote", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        totalCorrectos = Convert.ToInt32(ds.Tables[0].Rows[0]["TOTAL_CORRECTOS"].ToString());
                        totalIncorrectos = Convert.ToInt32(ds.Tables[0].Rows[0]["TOTAL_INCORRECTOS"].ToString());
                    }
                }
                else
                {
                    log.Error("ERROR AL OBTENER TOTAL EJECUCION BATCH...:" + sError);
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;
            }
        }

        public long GetSeqCabConsulta(out string sError)
        {
            long seq = 0;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_SEQ_CAB_CONSULTA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "NOTFOUND: Ha ocurrido un error al obtener la secuencia de DATAMODEL_CAB_CONSULTA";
                    }
                    else
                    {
                        seq = long.Parse(ds.Tables[0].Rows[0]["SEQ_CABCONSULTA"].ToString());
                    }
                }

                return seq;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;
                seq = 0;
                return seq;
            }
        }

        public long GetSeqTramaXML(out string sError)
        {
            long seq = 0;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_SEQ_TRAMA_XML,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "NOTFOUND:  Ha ocurrido un error al obtener la secuencia de DATAMODEL_CAB_CONSULTA_TRAMA_XML";
                    }
                    else
                    {
                        seq = long.Parse(ds.Tables[0].Rows[0]["SEQ_TRAMAXML"].ToString());
                    }
                }

                return seq;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;
                seq = 0;
                return seq;
            }
        }

        public DataSet GetTramaXMLProcesar(string numeroIdentificacion, string metodo, out string sError, out int codigoError)
        {
            DataSet credenciales = null;
            sError = "";
            codigoError = 1;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_GET_TRAMA_XML,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":METODO", OracleDbType.NVarchar2, metodo, ParameterDirection.Input);

                credenciales = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (credenciales.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontró la trama XML del método [[" + metodo + "]]";
                        codigoError = 0;
                    }
                }

                return credenciales;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return credenciales;
            }
        }

        public DataSet InfoConsultaEquifax360(string numeroIdentificacion, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_VERIFICA_CONSULTA_EQUIFAX_DIARIO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        public DataSet InfoUltimaConsultaEquifax360(string numeroIdentificacion, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_ULTIMA_CONSULTA_INFO_EQ360,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CEDULA", OracleDbType.NVarchar2, numeroIdentificacion, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        /**
         * Query para reprocesar tramas equiafax 360 de forma masiva
         */
        public DataSet InfoSociosReprocesTramasXmlMasivo(out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        ccon_codigo_equifax        codigo_equifax,
                                        ccon_codigosocio           codigo_socio,
                                        ccon_numero_identificacion cedula,
                                        ccon_fechaconsulta         fecha_consulta,
                                        ccon_codigo_canal          canal
                                    FROM
                                        datacred.datamodel_cab_consulta
                                    WHERE
                                        trunc(ccon_fechaconsulta) <= trunc(TO_DATE('17/11/2023', 'dd/mm/yyyy'))",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        /**
         * Query para ejecutar proceso de consultas masivo controlados
         */
        public DataSet TestMasivoPorLotes(int numeroLote, string sFecha, out string sError)
        {
            DataSet socios = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        a.cmas_codigo_socio       codigo_socio,
                                        a.cmas_numero_id_consulta identificacion,
                                        a.cmas_codigo_error,
                                        a.cmas_fecha_consulta
                                    FROM
                                        datacred.datamodel_batch_consulta_masivo_auditoria a
                                    WHERE
                                            a.cmas_numero_lote = :numero_lote
                                        AND ( a.cmas_codigo_error <> 0
                                              OR a.cmas_codigo_error IS NULL )
                                        AND a.cmas_numero_id_consulta NOT IN (
                                            SELECT
                                                ccon_numero_identificacion
                                            FROM
                                                datacred.datamodel_cab_consulta
                                            WHERE
                                                    ccon_numero_identificacion = a.cmas_numero_id_consulta
                                                AND trunc(ccon_fechaconsulta) = to_date(:fecha,'dd/mm/yyyy')
                                        )
                                        AND trunc(a.cmas_fecha_consulta) = to_date(:fecha,'dd/mm/yyyy')",

                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":NUMERO_LOTE", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);
                myCMD.Parameters.Add(":fecha", OracleDbType.NVarchar2, sFecha, ParameterDirection.Input);

                socios = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (socios.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros para el lote " + numeroLote;
                    }
                }

                return socios;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return socios;
            }
        }

        public DataSet GetAuditoriaMasivo(int numeroLote, out string sError)
        {
            DataSet socios = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        *
                                    FROM
                                        datacred.datamodel_batch_consulta_masivo_auditoria a
                                    WHERE
                                            a.cmas_numero_lote = :NUMERO_LOTE",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":NUMERO_LOTE", OracleDbType.Decimal, numeroLote, ParameterDirection.Input);

                socios = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (socios.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros para el lote " + numeroLote;
                    }
                }

                return socios;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return socios;
            }
        }
    }
}
