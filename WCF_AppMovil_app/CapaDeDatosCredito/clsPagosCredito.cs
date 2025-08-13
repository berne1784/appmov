using CapaDatos;
using CapaDeDatosCredito.Modelos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace CapaDeDatosCredito
{
    public class clsPagosCredito : clsConectar
    {
        public clsPagosCredito(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public bool GenerarPrecancelacion(PrecancelacionCredito request, string documentoPdfTerminos, out decimal secuenciaPago, out string sPVError, out string sError)
        {
            secuenciaPago = 0;
            sPVError = string.Empty;
            sError = string.Empty;

            // Registramos la solicitud de precancelacion
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_GUARDA_PRECANCELACIONES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = request.NumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_precancela", OracleDbType.Decimal)).Value = request.CodigoConceptoPrecancela;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_subconce_pre", OracleDbType.Decimal)).Value = request.CodigoSubConceptoPrecancela == 0 ? -1 : request.CodigoSubConceptoPrecancela;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = request.Plataforma.ToUpper() + "-" + request.Observaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = request.CodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = request.CodigoMaquina;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!string.IsNullOrEmpty(sError) || !string.IsNullOrEmpty(sPVError))
            {
                myTrans1.Rollback();
                cn.Close();
                return false;
            }

            // Se registra la institucion
            if (request.Institucion != null && !string.IsNullOrEmpty(request.Institucion.CuentaCorriente))
            {
                myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INS_PRENCANCELA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = request.NumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = request.Institucion.CodigoTipoInstitucion;
                myCMD.Parameters.Add(new OracleParameter("pv_cta_corriente", OracleDbType.NVarchar2)).Value = request.Institucion.CuentaCorriente;
                myCMD.Parameters.Add(new OracleParameter("pn_monto_cancelar", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = 1;

                OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter3.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pv_proceso", OracleDbType.NVarchar2)).Value = "P";

                GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                if (!string.IsNullOrEmpty(sError) || !string.IsNullOrEmpty(sPVError))
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return false;
                }
            }

            // grabamos los temrinos y condiciones de la precancelacion
            myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_GRABAR_DATOS_TERMS_COND", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = request.NumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = request.CodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PC_CONTRATO", OracleDbType.Clob)).Value = documentoPdfTerminos;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_soli", OracleDbType.NVarchar2, 1)).Value = "P";
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 100)).Value = request.CodigoMaquina;

            OracleParameter paramterErrorTerms = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorTerms.Direction = ParameterDirection.Output;

            GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterErrorTerms.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTerms.Value.ToString();

            if (!string.IsNullOrEmpty(sError) || !string.IsNullOrEmpty(sPVError))
            {
                myTrans1.Rollback();
                cn.Close();
                return false;
            }


            // realizamos la precancelacion
            myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_GRABA_PAGO_TOTAL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = request.CodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorPagoTotal", OracleDbType.Decimal)).Value = ConvertToDecimal(request.ValorTotal);
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = request.CodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = request.NumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = request.NumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = request.CodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = UsuariosSistema.ProcesosAutomaticos; // procesos automaticos
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_PAGO", OracleDbType.Decimal)).Value = 0;// General
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = request.Plataforma.ToUpper() + "-" + request.Observaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_precancela", OracleDbType.Decimal)).Value = request.CodigoConceptoPrecancela;

            OracleParameter paramterSecuencia = myCMD.Parameters.Add("Pn_SecuenciaPago", OracleDbType.Decimal);
            paramterSecuencia.Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;

            GrabarActualizarEliminarTransaccion(myCMD, out sError);

            secuenciaPago = GetDecimalValue(paramterSecuencia.Value.ToString());
            sPVError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();

            if (!string.IsNullOrEmpty(sError) || !string.IsNullOrEmpty(sPVError))
            {
                myTrans1.Rollback();
                cn.Close();
                return false;
            }

            myTrans1.Commit();
            cn.Close();
            return true;
        }
        
        public bool RealizarPagoCuotas(PagoCuotasCredito pagoCuotas, string documentoPdfTerminos, out decimal secuenciaPago, out string sPVError, out string sError)
        {
            sPVError = string.Empty;
            sError = string.Empty;
            secuenciaPago = 0;

            try
            {
                bool r = false;
                cn.Open();

                OracleTransaction myTrans;
                myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);

                // grabamos los temrinos y condiciones del anticipo
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_GRABAR_DATOS_TERMS_COND", cn);
                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = pagoCuotas.NumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = pagoCuotas.CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("PC_CONTRATO", OracleDbType.Clob)).Value = documentoPdfTerminos;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_soli", OracleDbType.NVarchar2, 1)).Value = "A";
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 100)).Value = pagoCuotas.CodigoMaquina;

                OracleParameter paramterErrorTerms = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorTerms.Direction = ParameterDirection.Output;

                GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorTerms.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTerms.Value.ToString();

                if (!string.IsNullOrEmpty(sError) || !string.IsNullOrEmpty(sPVError))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }
                

                // Realizamos el pago
                myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_GRABA_PAGO", cn);
                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = pagoCuotas.CodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorPago", OracleDbType.Decimal)).Value = ConvertToDecimal(pagoCuotas.ValorPago);
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = pagoCuotas.CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = pagoCuotas.NumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = pagoCuotas.NumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumCuotasPaga", OracleDbType.Decimal)).Value = pagoCuotas.NumeroCuotasPaga;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = pagoCuotas.CodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = UsuariosSistema.ProcesosAutomaticos;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_PAGO", OracleDbType.Decimal)).Value = 0;//General
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = pagoCuotas.Plataforma.ToUpper() + "-" + pagoCuotas.Observaciones;
                myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_precancela", OracleDbType.Decimal)).Value = pagoCuotas.CodigoConceptoPrecancela;

                OracleParameter parameter1 = myCMD.Parameters.Add("Pn_SecuenciaPago", OracleDbType.Decimal);
                parameter1.Direction = ParameterDirection.Output;

                OracleParameter parameter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                parameter3.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                secuenciaPago = parameter1.Value.ToString().ToUpper().Equals("NULL") ? 0 : decimal.Parse(parameter1.Value.ToString());
                sPVError = parameter3.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter3.Value.ToString();

                if (!string.IsNullOrEmpty(sError) || !string.IsNullOrEmpty(sPVError))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                myTrans.Commit();
                cn.Close();
                return true;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return false;
            }
        }
        
        public List<ConceptoPrecancela> ObtenerConceptosPrecancela(out string sError)
        {
            List<ConceptoPrecancela> conceptos = new List<ConceptoPrecancela>();
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.CONSULTA_CONCEP_PRECAN", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add("C_CONCEPTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                DataSet dt = DevolverDataSet(myCMD, out sError);

                if(string.IsNullOrEmpty(sError))
                {
                    foreach(DataRow row in dt.Tables[0].Rows)
                    {
                        conceptos.Add(new ConceptoPrecancela
                        {
                            Codigo = int.Parse(row["codigo"].ToString()),
                            Concepto = row["concepto"].ToString()
                        });
                    }
                }

                return conceptos;
            }
            catch(Exception ex)
            {
                sError = ex.ToString();
                return conceptos;
            }
        }

        public List<SubconceptoPrecancela> ObtenerSubConceptosPrecancela(int codigoConcepto, out string sError)
        {
            List<SubconceptoPrecancela> subconceptos = new List<SubconceptoPrecancela>();
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_LISTA_SUBCONCEP_PRECANCELA", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.Decimal)).Value = codigoConcepto;

                myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                DataSet dt = DevolverDataSet(myCMD, out sError);

                if (string.IsNullOrEmpty(sError))
                {
                    foreach (DataRow row in dt.Tables[0].Rows)
                    {
                        subconceptos.Add(new SubconceptoPrecancela
                        {
                            CodigoConcepto = int.Parse(row["codigo"].ToString()),
                            CodigoSubconcepto = int.Parse(row["codigo_subconce_pre"].ToString()),
                            Descripcion = row["descripcion"].ToString()
                        });
                    }
                }

                return subconceptos;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return subconceptos;
            }
        }

        public List<CreditoVigente> ObtenerCreditosVigentes(long codigoSocio, int codigoMoneda, out string sError)
        {
            List<CreditoVigente> creditos = new List<CreditoVigente>();
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_VERCREDITOS", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = codigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;

                myCMD.Parameters.Add("C_CREDITOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                DataSet dt = DevolverDataSet(myCMD, out sError);

                if(string.IsNullOrEmpty(sError))
                {
                    foreach (DataRow row in dt.Tables[0].Rows)
                    {
                        creditos.Add(new CreditoVigente
                        {
                            NumeroCredito = long.Parse(row["NUMERO_CREDITO"].ToString()),
                            NombreDeudor = row["NOMBRES"].ToString(),
                            CodigoSocioDeudor = long.Parse(row["CODIGO_SOCIO"].ToString()),
                            CodigoSucursalDeudor = long.Parse(row["CODIGO_SUCURSAL"].ToString()),
                            RelacionCredito = row["ESTADO"].ToString(),
                            CapitalSoli = ConvertToDecimal(row["MONTO_ACREDITADO"].ToString()),
                            FechaCredito = row["FECHA_CREDITO"].ToString()
                        });
                    }
                }

                return creditos;
            }
            catch(Exception ex)
            {
                sError = ex.ToString();
                return creditos;
            }
        }

        public InfoCredPagoCred ObtenerInfoCredito(long codigoSocio, long numeroCredito, int codigoMoneda, out string sError)
        {
            InfoCredPagoCred info = new InfoCredPagoCred();
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_DATOS_CREDITOS", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = codigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = numeroCredito;

                myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                DataSet dt = DevolverDataSet(myCMD, out sError);

                if (string.IsNullOrEmpty(sError))
                {
                    if(dt.Tables[0].Rows.Count == 1)
                    {
                        info.NumeroCuenta = GetLongValue(dt.Tables[0].Rows[0]["NUMERO_CUENTA"].ToString());
                        info.CuotaMinimaPendiente = int.Parse(dt.Tables[0].Rows[0]["CUOTA_MINIMA"].ToString());
                        info.CuotaMaximaPendiente = int.Parse(dt.Tables[0].Rows[0]["CUOTA_MAXIMA"].ToString());
                        info.TotalPendiente = GetDecimalValue(dt.Tables[0].Rows[0]["saldo_pendiente"].ToString());
                    }
                }

                return info;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return info;
            }
        }

        public decimal ObtenerValorAPagarCuotas(long numeroCredito, int nroCuotas, int codigoMoneda, out string sError)
        {
            decimal valorPago = 0;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_debe_pagarcal", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = codigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;
                myCMD.Parameters.Add(new OracleParameter("pn_numcuotascalcula", OracleDbType.Decimal)).Value = nroCuotas;

                OracleParameter paramter1 = myCMD.Parameters.Add("pn_valorcal", OracleDbType.Decimal);
                paramter1.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);
                string valorPagar = paramter1.Value.ToString();

                valorPago = string.IsNullOrEmpty(valorPagar) ? 0 : ConvertToDecimal(valorPagar);

                return valorPago;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return valorPago;
            }
        }

        public ComprobPagoCredito ObtenerComprobantePago(bool esPrecancelacion, int codigoMoneda, decimal nroPago, long codigoSocio, long nroCredito, out string sError)
        {
            ComprobPagoCredito comprob = new ComprobPagoCredito();
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_CUOTAS_CREDITO", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = codigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Pago_Numero", OracleDbType.Decimal)).Value = nroPago;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = nroCredito;

                myCMD.Parameters.Add("C_VALOR_CANCELADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                myCMD.Parameters.Add("C_VALOR_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if(ds.Tables.Count > 0)
                {
                    if(ds.Tables[0].Rows.Count == 1)
                    {
                        comprob.NombreSocio = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                        comprob.NroCredito = GetLongValue(ds.Tables[0].Rows[0]["NUMERO_CREDITO"].ToString());
                        comprob.FechaPago = GetDateTimeValue(ds.Tables[0].Rows[0]["FECHA"].ToString()).ToString("dd/MM/yyyy HH:mm");
                        comprob.CuotasCanceladas = GetArrayIntValue(ds.Tables[0].Rows[0]["CUOTAS_CANCELADAS"].ToString());
                        comprob.Capital = GetDecimalValue(ds.Tables[0].Rows[0]["CAPITAL"].ToString());
                        comprob.Interes = GetDecimalValue(ds.Tables[0].Rows[0]["INTERES"].ToString());
                        comprob.InteresDistribuido = GetDecimalValue(ds.Tables[0].Rows[0]["INTERES_1"].ToString());
                        comprob.Mora = GetDecimalValue(ds.Tables[0].Rows[0]["MORA"].ToString());
                        comprob.Rubros = GetDecimalValue(ds.Tables[0].Rows[0]["RUBROS"].ToString());
                        comprob.Notificacion = GetDecimalValue(ds.Tables[0].Rows[0]["NOTIFICACIONES"].ToString());
                        comprob.CostoJudicial = GetDecimalValue(ds.Tables[0].Rows[0]["COSTOS_JUDICIALES"].ToString());
                        comprob.ValorPagado = GetDecimalValue(ds.Tables[0].Rows[0]["VALOR"].ToString());                        
                    }

                    if(!esPrecancelacion)
                    {
                        if(ds.Tables.Count == 2)
                        {
                            if(ds.Tables[1].Rows.Count == 1)
                            {
                                comprob.CuotasPendientesTotalString = ds.Tables[1].Rows[0]["CUOTAS_TOTAL_PENDIENTES"].ToString();
                                comprob.CapitalPendiente = GetDecimalValue(ds.Tables[1].Rows[0]["PAGO_TOTAL_CREDITO"].ToString());
                                comprob.FechaPrimeraCuotaPendiente = ds.Tables[1].Rows[0]["FECHA_CUOTA_PENDIENTE"].ToString();
                            }
                        }
                    }
                }                

                return comprob;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return comprob;
            }

        }

        public DataTable ObtenerDatosTerminosCondiciones(long codigoSocioPaga, long numeroCredito, out string sPVError, out string sError)
        {
            DataTable dt = null;
            sPVError = string.Empty;
            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_DATOS_TERMINOS_CONDICIONES", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO_PAGA", OracleDbType.Decimal)).Value = codigoSocioPaga;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = numeroCredito;

                myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if(ds.Tables.Count == 1)
                {
                    dt = ds.Tables[0];
                }
            }
            catch(Exception ex)
            {
                sError = ex.ToString();
                return dt;
            }

            return dt;
        }

        public ValoresCredito ObtenerValoresCreditoDAT(long numeroCredito, out string sError)
        {

            ValoresCredito resp = new ValoresCredito();
            resp.Interes = 0;
            resp.Mora = 0;
            resp.Gestion = 0;
            resp.Rubros = 0;
            resp.Notificaciones = 0;
            resp.Judicial = 0;

            sError = string.Empty;

            try
            {
                OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO_WEB.P_VALORES_CREDITO", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = numeroCredito;

                OracleParameter paramter1 = myCMD.Parameters.Add("PN_INTERES", OracleDbType.Decimal);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("PN_MORA", OracleDbType.Decimal);
                paramter2.Direction = ParameterDirection.Output;

                OracleParameter paramter3 = myCMD.Parameters.Add("PN_GESTION", OracleDbType.Decimal);
                paramter3.Direction = ParameterDirection.Output;

                OracleParameter paramter4 = myCMD.Parameters.Add("PN_RUBROS", OracleDbType.Decimal);
                paramter4.Direction = ParameterDirection.Output;

                OracleParameter paramter5 = myCMD.Parameters.Add("PN_NOTIFICACIONES", OracleDbType.Decimal);
                paramter5.Direction = ParameterDirection.Output;

                OracleParameter paramter6 = myCMD.Parameters.Add("PN_JUDICIAL", OracleDbType.Decimal);
                paramter6.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                string sInteres = paramter1.Value.ToString();
                string sMora = paramter2.Value.ToString();
                string sGestion = paramter3.Value.ToString();
                string sRubros = paramter4.Value.ToString();
                string sNotificaciones = paramter5.Value.ToString();
                string sJudicial = paramter6.Value.ToString();

                resp.Interes = string.IsNullOrEmpty(sInteres) ? 0 : ConvertToDecimal(sInteres);
                resp.Mora = string.IsNullOrEmpty(sMora) ? 0 : ConvertToDecimal(sMora);
                resp.Gestion = string.IsNullOrEmpty(sGestion) ? 0 : ConvertToDecimal(sGestion);
                resp.Rubros = string.IsNullOrEmpty(sRubros) ? 0 : ConvertToDecimal(sRubros);
                resp.Notificaciones = string.IsNullOrEmpty(sNotificaciones) ? 0 : ConvertToDecimal(sNotificaciones);
                resp.Judicial = string.IsNullOrEmpty(sJudicial) ? 0 : ConvertToDecimal(sJudicial);

                return resp;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return resp;
            }
        }

        public string ObtenerCorreoSocio(long codigoSocio, out string sError)
        {
            sError = string.Empty;
            string correo = string.Empty;

            try
            {
                //OracleCommand myCMD = new OracleCommand("SELECT EMAIL FROM SOCIOS WHERE CODIGO_SOCIO=:CodigoSocio", cn);
                OracleCommand myCMD = new OracleCommand("select vs.email from v_datos_socios vs where vs.codigo_socio=:CodigoSocio", cn);
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("CodigoSocio", codigoSocio);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (ds.Tables.Count == 1 && ds.Tables[0].Rows.Count == 1)
                {
                    correo = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                }

                return correo;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return correo;
            }
        }

        public void notificarSMSPagoCredito (string mensaje, string celular)
        {
            string sError = "";
            try
            {
                OracleCommand myCMD = new OracleCommand("F_SOAP_REQUEST", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO", OracleDbType.NVarchar2)).Value = celular;

                myCMD.Parameters.Add(new OracleParameter("PV_MENSAJE", OracleDbType.NVarchar2)).Value = mensaje;
                
                DataSet dt = DevolverDataSet(myCMD, out sError);

            }
            catch (Exception ex)
            {
                sError = ex.ToString();
            }
        }

        private decimal ConvertToDecimal(string valor, string decimalSeparator = ".")
        {
            if (string.IsNullOrEmpty(valor))
            {
                return 0;
            }

            var cultureInfo = new CultureInfo("es-EC");
            if (valor.IndexOf(decimalSeparator) >= 0)
            {
                cultureInfo.NumberFormat.NumberDecimalSeparator = decimalSeparator;
                return Convert.ToDecimal(valor, cultureInfo);
            }

            if(decimalSeparator == ".")
            {
                valor = valor.Replace(",", decimalSeparator);
            }
            else
            {
                valor = valor.Replace(".", decimalSeparator);
            }
            
            cultureInfo.NumberFormat.NumberDecimalSeparator = decimalSeparator;
            return Convert.ToDecimal(valor, cultureInfo);
        }

        private decimal ConvertToDecimal(decimal valor, string decimalSeparator = ".")
        {
            var cultureInfo = new CultureInfo("es-EC");
            cultureInfo.NumberFormat.NumberDecimalSeparator = decimalSeparator;

            decimal decimalVal = Convert.ToDecimal(valor, cultureInfo);

            return decimalVal;
        }

        private decimal GetDecimalValue(string val)
        {
            try
            {
                if (string.IsNullOrEmpty(val))
                {
                    return 0;
                }

                return decimal.Parse(val);
            }
            catch
            {
                return 0;
            }
        }

        private long GetLongValue(string val)
        {
            try
            {
                if (string.IsNullOrEmpty(val))
                {
                    return 0;
                }

                return long.Parse(val);
            }
            catch
            {
                return 0;
            }
        }

        private int GetIntValue(string val)
        {
            try
            {
                if (string.IsNullOrEmpty(val))
                {
                    return 0;
                }

                return int.Parse(val);
            }
            catch
            {
                return 0;
            }
        }

        private int[] GetArrayIntValue(string val)
        {
            try
            {
                if (string.IsNullOrEmpty(val))
                {
                    return new int[] { };
                }

                val = val.Replace(" ", "");

                string[] split = val.Split(',');
                int[] values = new int[split.Length];
                for(int i=0; i<split.Length; i++)
                {
                    values[i] = int.Parse(split[i]);
                }

                return values;
            }
            catch
            {
                return new int[] { };
            }
        }

        private DateTime GetDateTimeValue(string val)
        {
            try
            {
                if (string.IsNullOrEmpty(val))
                {
                    return DateTime.Now;
                }

                return Convert.ToDateTime(val);
            }
            catch
            {
                return DateTime.Now;
            }
        }

        public int VerificacionPagoAnticipoCuotasCreditoMes(long nroCredit, out string sError)
        {
            sError = string.Empty;
            int registros = 0;

            cn.Open();

            try
            {
                string sql_verificacion = @"SELECT COUNT(*)
                                            FROM COOPCREA.CRED_CABECERA_PAGOS_CREDITO
                                            WHERE EXTRACT(MONTH FROM FECHA) = EXTRACT(MONTH FROM SYSDATE)
                                            AND EXTRACT(YEAR FROM FECHA) = EXTRACT(YEAR FROM SYSDATE)
                                            AND NUMERO_CREDITO = :numeroCredito";

                OracleCommand myCMD = new OracleCommand(sql_verificacion, cn);
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("numeroCredito", nroCredit);

                registros = Convert.ToInt32(myCMD.ExecuteScalar());

                return registros;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return registros;
            }
            finally
            {                
                if (cn.State == System.Data.ConnectionState.Open)
                {
                    cn.Close();
                }
            }
        }

        public int VerificacionAccesoAnticipoCredito(string codigoSocio, out string sError)
        {
            sError = string.Empty;
            int registros = 0;

            cn.Open();

            try
            {
                string sql_verificacion = @"SELECT COUNT(*) FROM COOPCREA.ACCESO_SOCIO_MODULO_APP ASMA
                                            INNER JOIN VIMACOOP.PERS_PERSONAS PP ON
                                            PP.NUMERO_IDENTIFICACION = ASMA.IDENTIFICACION
                                            WHERE PP.CODIGO_PERSONA = :codigoSocio
                                            AND ASMA.ESTADO = '1'
                                            AND ASMA.FECHA_HASTA = TO_DATE('31/12/2999 00:00:00', 'dd/mm/yyyy hh24:mi:ss')
                                            AND DESC_ACCESO = 'ANTICIPO CREDITO'";

                OracleCommand myCMD = new OracleCommand(sql_verificacion, cn);
                myCMD.CommandType = CommandType.Text;

                myCMD.Parameters.Add("codigoSocio", codigoSocio);

                registros = Convert.ToInt32(myCMD.ExecuteScalar());

                return registros;
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return registros;
            }
            finally
            {
                if (cn.State == System.Data.ConnectionState.Open)
                {
                    cn.Close();
                }
            }
        }
    }
}
