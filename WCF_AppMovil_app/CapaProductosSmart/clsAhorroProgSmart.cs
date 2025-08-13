using CapaDatos;
using CapaProductosSmart.Modelos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaProductosSmart
{
    public class clsAhorroProgSmart : clsConectar
    {
        public clsAhorroProgSmart(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public string GenerarContratoAhorroProg(ContratoAhorroProgParams parametros, out string sPVError, out string sError)
        {
            string contrato = string.Empty;
            
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_PROGRAMADO_SMART.P_CONTRATO_AHORR_PROG_SMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = parametros.CodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = parametros.NumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_APORTE_PERIODICO", OracleDbType.Decimal)).Value = parametros.AportePeriodico;
            myCMD.Parameters.Add(new OracleParameter("PV_APORTE_PERIODICO_LET", OracleDbType.Varchar2, 200)).Value = parametros.AportePeriodicoLetras;
            myCMD.Parameters.Add(new OracleParameter("PN_TASA_INTERES", OracleDbType.Decimal)).Value = parametros.TasaInteres;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUOTAS", OracleDbType.Decimal)).Value = parametros.NumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_MESES", OracleDbType.Decimal)).Value = parametros.TotalMeses;
            myCMD.Parameters.Add(new OracleParameter("PV_DIAS", OracleDbType.Decimal)).Value = parametros.Dias;

            myCMD.Parameters.Add("C_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0 && dt.Tables[0].Rows.Count > 0)
            {
                contrato = dt.Tables[0].Rows[0]["contrato"].ToString();
            }

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
            return contrato;
        }

        public List<Periodicidad> ListarPeriodicidades(int codigoMoneda, out string sError)
        {
            List<Periodicidad> periodicidades = new List<Periodicidad>();

            OracleCommand myCMD = new OracleCommand("PK_AHORRO_PROGRAMADO_SMART.P_ACTIVIDAD_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = codigoMoneda;

            myCMD.Parameters.Add("C_PERIODICIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);            

            if(sError.Length == 0)
            {
                var registros = dt.Tables[0];
                
                for(int i=0; i<registros.Rows.Count; i++)
                {
                    periodicidades.Add(new Periodicidad
                    {
                        Codigo = registros.Rows[i]["CODIGO"].ToString(),
                        Descripcion = registros.Rows[i]["DESCRIPCION"].ToString()
                    });
                }
            }

            return periodicidades;
        }

        public string ObtenerTasaInteres(int codigoMoneda, string codigoPeriodicidad, int numeroCuotas, decimal aportePeriodico,
            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_PROGRAMADO_SMART.P_OBTIENE_TASA_INTERES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = codigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Periodicidad", OracleDbType.NVarchar2, 5)).Value = codigoPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuotas", OracleDbType.Decimal)).Value = numeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_Aporte_Periodico", OracleDbType.Decimal)).Value = aportePeriodico;

            OracleParameter paramterTasa = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal);
            paramterTasa.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            string sTasaInteres = Convert.ToString(paramterTasa.Value);

            return sTasaInteres;
        }

        public bool GrabarAhorroProg(int codigoEmpresa, AhorroProgSmart datosAhorro, BenefiAhorroProgSmart beneficiario, out decimal secuenciaAhorro,
            out string sPVError, out string sError)
        {                            
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_PROGRAMADO_SMART.P_GRABAR", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = datosAhorro.CodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = datosAhorro.CodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = datosAhorro.TasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuotas", OracleDbType.Decimal)).Value = datosAhorro.NumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Periodicidad", OracleDbType.NVarchar2, 5)).Value = datosAhorro.CodigoPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Aporte_Periodico", OracleDbType.Decimal)).Value = datosAhorro.AportePeriodico;
            //myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Primer_Pago", OracleDbType.Decimal)).Value = datosAhorro.DiasPrimerPago;
            DateTime fecha = Convert.ToDateTime(Convert.ToDateTime(datosAhorro.FechaPrimerDebito, ecuadorCulture).ToString("dd/MM/yyyy"), ecuadorCulture);
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Primer_debito", OracleDbType.Date)).Value = new OracleDate(fecha.Year, fecha.Month, fecha.Day);
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = datosAhorro.CodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_cuenta", OracleDbType.Decimal)).Value = datosAhorro.NumeroCuenta;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            secuenciaAhorro = parameter1.Value.ToString().ToUpper().Equals("NULL") ? 0 : decimal.Parse(parameter1.Value.ToString());
            sPVError = parameter3.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter3.Value.ToString();            

            if (!r || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_AHORRO_PROGRAMADO_SMART.P_GRABA_BENEFICIARIOS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal)).Value = secuenciaAhorro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 20)).Value = beneficiario.Cedula;
            myCMD.Parameters.Add(new OracleParameter("Pv_Apellidos", OracleDbType.NVarchar2, 150)).Value = beneficiario.Apellidos.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 150)).Value = beneficiario.Nombres.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("Pv_Parentesco", OracleDbType.NVarchar2, 30)).Value = beneficiario.Parentesco.ToUpper();

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public List<PagoAhorroProgSmart> GenerarTablaAmortiza(int codigoEmpresa, DatosTabAmortizaAhrrProgSmart datosAhorro,
            out string sPVError, out string sError)
        {
            List<PagoAhorroProgSmart> tabAmortiza = new List<PagoAhorroProgSmart>();
            OracleCommand myCMD = new OracleCommand("PK_AHORRO_PROGRAMADO_SMART.P_GENERA_TABLA_AMORTIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = datosAhorro.CodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = datosAhorro.CodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Periodicidad", OracleDbType.NVarchar2, 5)).Value = datosAhorro.CodigoPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuotas", OracleDbType.Decimal)).Value = datosAhorro.NumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_Aporte_Periodico", OracleDbType.Decimal)).Value = datosAhorro.AportePeriodico;
            DateTime fecha = Convert.ToDateTime(Convert.ToDateTime(datosAhorro.FechaPrimerDebito, ecuadorCulture).ToString("dd/MM/yyyy"), ecuadorCulture);
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Primer_debito", OracleDbType.Date)).Value = new OracleDate(fecha.Year, fecha.Month, fecha.Day);
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = datosAhorro.TasaInteres;

            myCMD.Parameters.Add("C_TABLA_AHPROG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameter3.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            
            sPVError = parameter3.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter3.Value.ToString();

            if (sError.Length == 0 && sPVError.Length == 0)
            {
                var registros = ds.Tables[0];

                for (int i = 0; i < registros.Rows.Count; i++)
                {
                    tabAmortiza.Add(new PagoAhorroProgSmart
                    {
                        CodigoMoneda = int.Parse(registros.Rows[i]["CODIGO_MONEDA"].ToString()),
                        OrdenCuota = int.Parse(registros.Rows[i]["ORDEN_CUOTA"].ToString()),
                        ValorCuota = decimal.Parse(registros.Rows[i]["VALOR_CUOTA"].ToString()),
                        Interes = decimal.Parse(registros.Rows[i]["INTERES"].ToString()),
                        ValorRubro = decimal.Parse(registros.Rows[i]["VALOR_RUBRO"].ToString()),
                        ValorAcumulado = decimal.Parse(registros.Rows[i]["VALOR_ACUMULADO"].ToString()),
                        ValorTotal = decimal.Parse(registros.Rows[i]["TOTAL"].ToString()),
                        FechaVence = Convert.ToDateTime(registros.Rows[i]["FECHA_VENCE"].ToString()).ToString("dd/MM/yyyy")
                    });
                }
            }

            return tabAmortiza;
        }        
    }
}
