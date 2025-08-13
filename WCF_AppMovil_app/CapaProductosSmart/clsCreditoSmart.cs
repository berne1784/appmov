using CapaDatos;
using CapaProductosSmart.Modelos;
using CapaSeguridades;
using log4net;
using log4net.Core;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace CapaProductosSmart
{
    public class clsCreditoSmart : clsConectar
    {
        public clsCreditoSmart(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DatosMaximosProductoCredito ObtenerDatosMaximosProducto(int codigoProducto,
            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_DATOS_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;

            myCMD.Parameters.Add("C_DATOS_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (sError.Length == 0 && ds.Tables[0].Rows.Count > 0)
            {
                decimal montoMinimo = 0;
                decimal montoMaximo = 0;
                int plazoMaximo = 0;
                decimal tasaInteres = 0;

                return new DatosMaximosProductoCredito
                {
                    MontoMinimo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MINIMO"].ToString(), out montoMinimo) ? montoMinimo : 0,
                    MontoMaximo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MAXIMO"].ToString(), out montoMaximo) ? montoMaximo : 0,
                    PlazoMesesMaximo = int.TryParse(ds.Tables[0].Rows[0]["PLAZO_MAXIMO"].ToString(), out plazoMaximo) ? plazoMaximo : 0,
                    TasaInteres = decimal.TryParse(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString(), out tasaInteres) ? tasaInteres : 0,
                };
            }

            return new DatosMaximosProductoCredito
            {
                MontoMinimo = 0,
                MontoMaximo = 0,
                PlazoMesesMaximo = 0,
                TasaInteres = 0
            };
        }


        public DatosMaximosProductoCredito ObtenerRangoDatosMaximosCredito(decimal montoSolicitado,
            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_CONSULTA_RANGOS_DATOS_MAXIMOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = montoSolicitado;
            myCMD.Parameters.Add("C_DATOS_PLAZO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (sError.Length == 0 && ds.Tables[0].Rows.Count > 0)
            {
                decimal montoMinimo = 0;
                decimal montoMaximo = 0;
                int plazoMaximo = 0;
                decimal tasaInteres = 0;

                return new DatosMaximosProductoCredito
                {
                    MontoMinimo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MINIMO"].ToString(), out montoMinimo) ? montoMinimo : 0,
                    MontoMaximo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MAXIMO"].ToString(), out montoMaximo) ? montoMaximo : 0,
                    PlazoMesesMaximo = int.TryParse(ds.Tables[0].Rows[0]["PLAZO_MAXIMO"].ToString(), out plazoMaximo) ? plazoMaximo : 0,
                    TasaInteres = tasaInteres,
                };
            }

            return new DatosMaximosProductoCredito
            {
                MontoMinimo = 0,
                MontoMaximo = 0,
                PlazoMesesMaximo = 0,
                TasaInteres = 0
            };


        }

        /// <summary>
        /// Obtiene la configuracion del credito smart
        /// </summary>
        /// <returns></returns>
        public int ObtenerPlazoMaximo(decimal montoSolicitado, decimal codigoSocio,
            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_CONSULTA_DATOS_PLAZO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = montoSolicitado;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add("C_DATOS_PLAZO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (sError.Length == 0 && ds.Tables[0].Rows.Count > 0)
            {
                int plazoMaximo = 0;
                int PlazoMesesMaximo = int.TryParse(ds.Tables[0].Rows[0]["PLAZO"].ToString(), out plazoMaximo) ? plazoMaximo : 0;
                return PlazoMesesMaximo;
            }

            return -1;
        }

        public int ObtenerProdPlazoMaximo(decimal montoSolicitado, decimal codigoSocio, decimal codigoProducto,
            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_CONSULTA_DATOS_PLAZO_MAXIMO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_MontoSolicitado", OracleDbType.Decimal)).Value = montoSolicitado;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add("C_DATOS_PLAZO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (sError.Length == 0 && ds.Tables[0].Rows.Count > 0)
            {
                int plazoMaximo = 0;
                int PlazoMesesMaximo = int.TryParse(ds.Tables[0].Rows[0]["PLAZO"].ToString(), out plazoMaximo) ? plazoMaximo : 0;
                return PlazoMesesMaximo;
            }

            return -1;
        }

        /// <summary>
        /// Obtiene la configuracion del credito smart
        /// </summary>
        /// <returns></returns>
        public DatosProductoCredito ObtenerDatosProducto(int codigoProducto, long codigoSocio, int tipoCredito, 
            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DATOS_PRODUCTO_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;

            myCMD.Parameters.Add("C_DATOS_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            if (sError.Length == 0 && ds.Tables[0].Rows.Count > 0)
            {
                decimal montoMinimo = 0;
                decimal montoMaximo = 0;
                int plazoMaximo = 0;
                decimal tasaInteres = 0;
                decimal capacidadPago = 0;
                decimal capacidadEndeudamiento = 0;

                return new DatosProductoCredito
                {
                    MontoMinimo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MINIMO"].ToString(), out montoMinimo) ? montoMinimo : 0,
                    MontoMaximo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MAXIMO"].ToString(), out montoMaximo) ? montoMaximo : 0,
                    PlazoMesesMaximo = int.TryParse(ds.Tables[0].Rows[0]["PLAZO_MAXIMO"].ToString(), out plazoMaximo) ? plazoMaximo : 0,
                    TasaInteres = decimal.TryParse(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString(), out tasaInteres) ? tasaInteres : 0,
                    CapacidadPago = decimal.TryParse(ds.Tables[0].Rows[0]["CAPACIDAD_PAGO"].ToString(), out capacidadPago) ? capacidadPago : 0,
                    CapacidadEndeudamiento = decimal.TryParse(ds.Tables[0].Rows[0]["CAPACIDAD_ENDEUDAMIENTO"].ToString(), out capacidadEndeudamiento) ? capacidadEndeudamiento : 0
                };
            }

            return new DatosProductoCredito
            {
                MontoMinimo = 0,
                MontoMaximo = 0,
                PlazoMesesMaximo = 0,
                TasaInteres = 0,
                CapacidadPago = 0,
                CapacidadEndeudamiento = 0
            };            
        }

        public DatosProductoSocioCredito ObtenerDatosProductoSocio(int codigoProducto, long codigoSocio, int tipoCredito,
            out string sPVError, out string sError)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            try
            {

                OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_DATOS_PRODUCTO_V2", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;

                myCMD.Parameters.Add("C_DATOS_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

                if (sPVError == "RESULTADO MODELO") sPVError = "Estimado(a) Socio(a), su solicitud no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";

                if (sPVError == "SOCIO DEBE ACTUALIZAR SUS DATOS") sPVError = "Estimado socio(a). Para continuar, es necesario actualizar su información de contacto. Por favor, acérquese a nuestra oficina más cercana. Agradecemos su colaboración.";

                if (sPVError == "SOCIO NO CUMPLE CONDICIONES") sPVError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";

                if (sPVError == "SOCIO NO APLICA PARA UN CRÉDITO") sPVError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";

                if (sPVError == "SOCIO MANTIENE DEUDA") sPVError = "Estimado(a) Socio(a), su solicitud no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";

                if (ds.Tables.Count > 0)
                {

                    if (sError.Length == 0 && sPVError.Length==0 && ds.Tables[0].Rows.Count > 0)
                    {
                        decimal montoMinimo = 0;
                        decimal montoMaximo = 0;
                        int plazoMaximo = 0;
                        decimal tasaInteres = 0;
                        decimal capacidadPago = 0;
                        decimal capacidadEndeudamiento = 0;

                        //log.Info("Datos Máximos Socio consultado correctamente - Crédito Smart: Socio " + codigoSocio.ToString());

                        return new DatosProductoSocioCredito
                        {
                            MontoMinimo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MINIMO"].ToString(), out montoMinimo) ? montoMinimo : 0,
                            MontoMaximo = decimal.TryParse(ds.Tables[0].Rows[0]["MONTO_MAXIMO"].ToString(), out montoMaximo) ? montoMaximo : 0,
                            PlazoMesesMaximo = int.TryParse(ds.Tables[0].Rows[0]["PLAZO_MAXIMO"].ToString(), out plazoMaximo) ? plazoMaximo : 0,
                            TasaInteres = decimal.TryParse(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString(), out tasaInteres) ? tasaInteres : 0,
                            CapacidadPago = decimal.TryParse(ds.Tables[0].Rows[0]["CAPACIDAD_PAGO"].ToString(), out capacidadPago) ? capacidadPago : 0,
                            CapacidadEndeudamiento = decimal.TryParse(ds.Tables[0].Rows[0]["CAPACIDAD_ENDEUDAMIENTO"].ToString(), out capacidadEndeudamiento) ? capacidadEndeudamiento : 0,
                            EsAprobado = ds.Tables[0].Rows[0]["ES_APROBADO"].ToString(),
                            MensajeAnalisis = ds.Tables[0].Rows[0]["MENSAJE_ANALISIS"].ToString()
                        };

                    }
                }

                //log.Info("Datos Máximos Socio no encontrados - Crédito Smart: Socio " + codigoSocio.ToString());

                return new DatosProductoSocioCredito
                {
                    MontoMinimo = 0,
                    MontoMaximo = 0,
                    PlazoMesesMaximo = 0,
                    TasaInteres = 0,
                    CapacidadPago = 0,
                    CapacidadEndeudamiento = 0,
                    EsAprobado = "N",
                    MensajeAnalisis=""
                };
            }
            catch (Exception ex)
            {
                //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: " + ex.ToString());
                //Console.Error.WriteLine(ex.ToString());
                sError = ex.ToString();
                sPVError = sError;
                return new DatosProductoSocioCredito
                {
                    MontoMinimo = 0,
                    MontoMaximo = 0,
                    PlazoMesesMaximo = 0,
                    TasaInteres = 0,
                    CapacidadPago = 0,
                    CapacidadEndeudamiento = 0,
                    EsAprobado = "N",
                    MensajeAnalisis = ""
                };
            }
        }

        /// <summary>
        /// Devuelve el veredicto de los requisitos para determinar si el socio puede o no realizar el credito.
        /// </summary>
        /// <param name="codigoProducto"></param>
        /// <param name="codigoSocio"></param>
        /// <param name="tipoCredito">Nuevo o novado</param>
        /// <param name="sPVError"></param>
        /// <param name="sError"></param>
        /// <returns>Veredicto de cumplimiento de los requisitos y los requisitos para listar en pantalla</returns>
        public VeredictoRequisitoCreditoSmart ObtenerRequisitos(int codigoProducto, long codigoSocio, int tipoCredito, int scoreEquifax, decimal montoSolicitado,
            out string sPVError, out string sError)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            
            VeredictoRequisitoCreditoSmart veredicto = new VeredictoRequisitoCreditoSmart
            {
                Requisitos = new List<RequisitoCreditoSmart>(),
                CumpleRequisitos = false,
                MensajeNoCumple = ""
            };

            try
            {

                

                OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VERIFICA_REQUISITOS", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Score", OracleDbType.Decimal)).Value = scoreEquifax;

                myCMD.Parameters.Add("C_APROBACION_REQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterDictamen = myCMD.Parameters.Add("Pv_dictamen", OracleDbType.NVarchar2, 1);
                paramterDictamen.Direction = ParameterDirection.Output;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pn_cant_solicita", OracleDbType.Decimal)).Value = montoSolicitado;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                veredicto.CumpleRequisitos = Convert.ToString(paramterDictamen.Value).ToUpper() != "NULL"
                    && Convert.ToString(paramterDictamen.Value) == "C";
                veredicto.MensajeNoCumple = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

                if (sError.Length == 0 && sPVError.Length == 0 && ds.Tables[0].Rows.Count > 0)
                {
                    for(int i=0; i<ds.Tables[0].Rows.Count; i++)
                    {
                        veredicto.Requisitos.Add(new RequisitoCreditoSmart
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_REQUISITO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Cumple = ds.Tables[0].Rows[i]["CUMPLE"].ToString() == "S",
                            Mensaje = ds.Tables[0].Rows[i]["mensaje"].ToString(),
                            MostrarPantalla = ds.Tables[0].Rows[i]["mostrarPantalla"].ToString() == "S",
                            Restringe = ds.Tables[0].Rows[i]["restringe"].ToString() == "S"
                        });
                    }

                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());

                }
                else
                {
                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());
                }

                return veredicto;
            }
            catch (Exception ex)
            {
                //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: " + ex.ToString());
                //Console.Error.WriteLine(ex.ToString());
                sError = ex.ToString();
                sPVError = sError;
                return veredicto;
            }
        }

        public VeredictoRequisitoCreditoSmart ObtenerNewRequisitos(int codigoProducto, long codigoSocio, int tipoCredito, int scoreEquifax, decimal montoSolicitado,
            out string sPVError, out string sError)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            VeredictoRequisitoCreditoSmart veredicto = new VeredictoRequisitoCreditoSmart
            {
                Requisitos = new List<RequisitoCreditoSmart>(),
                CumpleRequisitos = false,
                MensajeNoCumple = ""
            };

            try
            {


                //Aqui cambiar el paquete y procedure de acuerdo a la version de la app
                OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_VERIFICA_REQUISITOS", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Score", OracleDbType.Decimal)).Value = scoreEquifax;

                myCMD.Parameters.Add("C_APROBACION_REQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterDictamen = myCMD.Parameters.Add("Pv_dictamen", OracleDbType.NVarchar2, 1);
                paramterDictamen.Direction = ParameterDirection.Output;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pn_cant_solicita", OracleDbType.Decimal)).Value = montoSolicitado;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                veredicto.CumpleRequisitos = Convert.ToString(paramterDictamen.Value).ToUpper() != "NULL"
                    && Convert.ToString(paramterDictamen.Value) == "C";
                veredicto.MensajeNoCumple = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

                if (sError.Length == 0 && sPVError.Length == 0 && ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        veredicto.Requisitos.Add(new RequisitoCreditoSmart
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_REQUISITO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Cumple = ds.Tables[0].Rows[i]["CUMPLE"].ToString() == "S",
                            Mensaje = ds.Tables[0].Rows[i]["mensaje"].ToString(),
                            MostrarPantalla = ds.Tables[0].Rows[i]["mostrarPantalla"].ToString() == "S",
                            Restringe = ds.Tables[0].Rows[i]["restringe"].ToString() == "S"
                        });
                    }

                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());

                }
                else
                {
                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());
                }

                return veredicto;
            }
            catch (Exception ex)
            {
                //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: " + ex.ToString());
                //Console.Error.WriteLine(ex.ToString());
                sError = ex.ToString();
                sPVError = sError;
                return veredicto;
            }
        }

        public VeredictoRequisitoCreditoSmart ObtenerNewRequisitos2(int codigoProducto, long codigoSocio, int tipoCredito, string numCredNovado1, string numCredNovado2, int scoreEquifax, decimal montoSolicitado,
            out string sPVError, out string sError)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            VeredictoRequisitoCreditoSmart veredicto = new VeredictoRequisitoCreditoSmart
            {
                Requisitos = new List<RequisitoCreditoSmart>(),
                CumpleRequisitos = false,
                MensajeNoCumple = ""
            };

            try
            {


                //Aqui cambiar el paquete y procedure de acuerdo a la version de la app
                OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_CREDITO.P_VERIFICA_REQUISITOS_V2", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = numCredNovado1;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = numCredNovado2;
                myCMD.Parameters.Add(new OracleParameter("Pn_Score", OracleDbType.Decimal)).Value = scoreEquifax;

                myCMD.Parameters.Add("C_APROBACION_REQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterDictamen = myCMD.Parameters.Add("Pv_dictamen", OracleDbType.NVarchar2, 1);
                paramterDictamen.Direction = ParameterDirection.Output;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pn_cant_solicita", OracleDbType.Decimal)).Value = montoSolicitado;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                veredicto.CumpleRequisitos = Convert.ToString(paramterDictamen.Value).ToUpper() != "NULL"
                    && Convert.ToString(paramterDictamen.Value) == "C";
                veredicto.MensajeNoCumple = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

                if (sError.Length == 0 && sPVError.Length == 0 && ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        veredicto.Requisitos.Add(new RequisitoCreditoSmart
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_REQUISITO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Cumple = ds.Tables[0].Rows[i]["CUMPLE"].ToString() == "S",
                            Mensaje = ds.Tables[0].Rows[i]["mensaje"].ToString(),
                            MostrarPantalla = ds.Tables[0].Rows[i]["mostrarPantalla"].ToString() == "S",
                            Restringe = ds.Tables[0].Rows[i]["restringe"].ToString() == "S"
                        });
                    }

                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());

                }
                else
                {
                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());
                }

                return veredicto;
            }
            catch (Exception ex)
            {
                //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: " + ex.ToString());
                //Console.Error.WriteLine(ex.ToString());
                sError = ex.ToString();
                sPVError = sError;
                return veredicto;
            }
        }

        public VeredictoRequisitoCreditoSmart ObtenerNewCondicionesGarantia(int codigoProducto, long codigoSocio, int tipoCredito, string numCredNovado1, string numCredNovado2, decimal refGarantia, int scoreEquifax, decimal montoSolicitado,
           out string sPVError, out string sError)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            VeredictoRequisitoCreditoSmart veredicto = new VeredictoRequisitoCreditoSmart
            {
                Requisitos = new List<RequisitoCreditoSmart>(),
                CumpleRequisitos = false,
                MensajeNoCumple = ""
            };

            try
            {


                //Aqui cambiar el paquete y procedure de acuerdo a la version de la app
                OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_VERIFICA_CONDICIONES_GARANTIAS", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_TipoCredito", OracleDbType.Decimal)).Value = tipoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior1", OracleDbType.Decimal)).Value = numCredNovado1;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoAnterior2", OracleDbType.Decimal)).Value = numCredNovado2;
                myCMD.Parameters.Add(new OracleParameter("Pn_RefGarantia", OracleDbType.Decimal)).Value = refGarantia;
                myCMD.Parameters.Add(new OracleParameter("Pn_Score", OracleDbType.Decimal)).Value = scoreEquifax;

                myCMD.Parameters.Add("C_APROBACION_REQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterDictamen = myCMD.Parameters.Add("Pv_dictamen", OracleDbType.NVarchar2, 1);
                paramterDictamen.Direction = ParameterDirection.Output;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pn_cant_solicita", OracleDbType.Decimal)).Value = montoSolicitado;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                veredicto.CumpleRequisitos = Convert.ToString(paramterDictamen.Value).ToUpper() != "NULL"
                    && Convert.ToString(paramterDictamen.Value) == "C";
                veredicto.MensajeNoCumple = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

                if (sError.Length == 0 && sPVError.Length == 0 && ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        veredicto.Requisitos.Add(new RequisitoCreditoSmart
                        {
                            Codigo = ds.Tables[0].Rows[i]["CODIGO_REQUISITO"].ToString(),
                            Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                            Cumple = ds.Tables[0].Rows[i]["CUMPLE"].ToString() == "S",
                            Mensaje = ds.Tables[0].Rows[i]["mensaje"].ToString(),
                            MostrarPantalla = ds.Tables[0].Rows[i]["mostrarPantalla"].ToString() == "S",
                            Restringe = ds.Tables[0].Rows[i]["restringe"].ToString() == "S"
                        });
                    }

                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());

                }
                else
                {
                    //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: Socio " + codigoSocio.ToString());
                }

                return veredicto;
            }
            catch (Exception ex)
            {
                //log.Info("Error al consultar Datos Máximos Socio - Crédito Smart: " + ex.ToString());
                //Console.Error.WriteLine(ex.ToString());
                sError = ex.ToString();
                sPVError = sError;
                return veredicto;
            }
        }


        public string ObtenerMensajesCreditoPreAprob(int codigoEmpresa, decimal codigoSocio,
            out string sPVError, out string sError)
        {
            string mensaje = "";

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_MENS_CREDITO_PREAPRO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            mensaje = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);
            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);            

            return mensaje;
        }

        public DataSet ListaOficialesCreditos(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_LISTA_OFICIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_OFICIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public DataSet ListaOficialesCreditosTC(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO_SMART.P_LISTA_OFICIALES_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_OFICIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public Boolean ejecutarPython(string arg, out string sOutput, out string sError)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            try
            {

                // full path of python interpreter 
                string python = @"C:\python310\python.exe";

                // full path of python app
                string myAppPath = @"C:\AnalisisDeDatos\v3\PROYECTO_SCORE\";

                // python app to call 
                string myPythonApp = myAppPath + "Inicio.py";

                //Delimitador salto de línea
                char[] splitter = { '\r' };

                // Create new process start info 
                ProcessStartInfo myProcessStartInfo = new ProcessStartInfo(python);

                // make sure we can read the output from stdout 
                myProcessStartInfo.UseShellExecute = false;
                myProcessStartInfo.RedirectStandardOutput = true;
                myProcessStartInfo.RedirectStandardError  = true;
                myProcessStartInfo.WorkingDirectory = myAppPath;//scriptPath
                myProcessStartInfo.CreateNoWindow = true; // We don't need new window
                myProcessStartInfo.LoadUserProfile = true;

                //Obtener datos del usuario para ejecutar el Python
                /*string domain= clsEncriptacion.DecryptStringAES(WebConfigurationManager.AppSettings["Python:domain"]);
                string user = clsEncriptacion.DecryptStringAES(WebConfigurationManager.AppSettings["Python:user"]);
                string pass = clsEncriptacion.DecryptStringAES(WebConfigurationManager.AppSettings["Python:password"]);

                
                //myProcessStartInfo.Domain = domain;
                //myProcessStartInfo.UserName = user;

                var securePassword = new SecureString();
                //securePassword.AppendChar('s');
                //securePassword.AppendChar('e');
                //securePassword.AppendChar('c');
                //securePassword.AppendChar('r');
                //securePassword.AppendChar('e');
                //securePassword.AppendChar('t');

                foreach (char c in pass)
                    securePassword.AppendChar(c);


                securePassword.MakeReadOnly();
                //myProcessStartInfo.Password = securePassword;


                log.Info("Datos Usuario que ejecuta Python");
                log.Info("Python Domain: " + domain);
                log.Info("Python User: " + user);
                log.Info("Python Pwd: " + pass);*/

                string userName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                //log.Info("Datos Usuario que ejecuta Python: " + userName);

                // start python app with 1 argument
                // 1st argument is identification,  
                myProcessStartInfo.Arguments = "\"" + myPythonApp + "\" \"" + arg + "\"";

                Process myProcess = new Process();
                // assign start information to the process 
                myProcess.StartInfo = myProcessStartInfo;

                /*if (!myProcess.HasExited)
                {
                    myProcess.Kill();
                }*/

                log.Info("Calling Python script with arguments" + arg);
                //Console.WriteLine("Calling Python script with arguments {0}", arg);
                // start the process 
                if (myProcess.Start())
                {
                    //log.Info("Inicio Python script");
                    // Read the standard output of the app we called.  
                    // in order to avoid deadlock we will read output first 
                    // and then wait for process terminate: 
                   
                    /*
                    while (!myProcess.HasExited && myProcess.Responding)
                    {
                        //log.Info("Esperando respuesta Python script");
                        Thread.Sleep(100);
                    }*/

                    myProcess.WaitForExit();
                    var exitCode = myProcess.ExitCode;

                    //log.Info("Termino Python script");

                    /*if you need to read multiple lines, you might use: */
                    //string myString = myStreamReader.ReadToEnd();
                    StreamReader sReader = myProcess.StandardOutput;
                    string[] output = sReader.ReadToEnd().Split(splitter);
                    //log.Info("Leer consola Python script");

                    foreach (string s in output)
                        Console.WriteLine(s);

                    // write the output we got from python app 
                    StreamReader sReaderErr = myProcess.StandardOutput;
                    string[] stderr = sReaderErr.ReadToEnd().Split(splitter);
                    //log.Info("Leer errores de ejecucion Python script");

                    //Console.WriteLine("Error received from script: " + stderr);
                    foreach (string e in stderr)
                        Console.WriteLine(e);

                    //Console.ReadLine();

                    myProcess.Close();
                    log.Info("Cerrar proceso Python script");

                    sOutput = string.Join("\n", output);
                    //log.Info("Salida standard Python script:" + sOutput);
                    sError = string.Join("\n", stderr);
                    //log.Info("Salida errores Python script:" + sError);
                    return true;
                }
                else
                {
                    log.Info("Python script no inicia");
                    Console.Error.WriteLine("Python script no start...");
                    sOutput = "";
                    sError = "Python script no start...";
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.Info("Error en la ejecucion de Python script: " + ex.ToString());
                Console.Error.WriteLine(ex.ToString());
                sOutput = "";
                sError = ex.ToString();
                return false;
            }
        }


        public void CalcularFlujoCaja(string codigoSocio, string cuotaMensual, out string sCumple, out string sPVError, out string sError)
        {
            
            try
            {
                OracleCommand myCMD = new OracleCommand("PK_REGLAS_MODELO_CREA.p_calcula_flujo_caja", cn);

                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_minimo", OracleDbType.Decimal)).Value = cuotaMensual;

                OracleParameter paramterTotal = myCMD.Parameters.Add("pn_total", OracleDbType.Decimal, 5000);
                paramterTotal.Direction = ParameterDirection.Output;

                OracleParameter paramterCumple = myCMD.Parameters.Add("pv_cumple", OracleDbType.NVarchar2, 10);
                paramterCumple.Direction = ParameterDirection.Output;

                OracleParameter paramterPvError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterPvError.Direction = ParameterDirection.Output;

                DataSet ds = DevolverDataSet(myCMD, out sError);

                sPVError = Convert.ToString(paramterPvError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterPvError.Value);
                sCumple = Convert.ToString(paramterCumple.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterCumple.Value);
                
                if (sError.Length != 0 || sPVError.Length != 0 )
                {
                    sCumple = "N";
                }
            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                sPVError = sError;
                sCumple = "N";
            }
        }


    }
}
