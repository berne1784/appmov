using System;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;
using System.Collections;

namespace CapaDeDatosSimuladorCredito
{
    public class clsSimuladorCredito : clsConectar
    {
        public clsSimuladorCredito(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //*****16/11/2018--
        //*****
        public DataSet DatosSimular(string sUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DATOS_SIMULADOR_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PERIODICIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPO_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet GeneraTablas(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sCodigoUsuario,
                                     decimal sTasaInteres, string sNumeroCuotas, string sDiasPlazo, string sPlazoMeses, decimal sCantidadSolicitada,
                                     string sCodigoProducto, string sMismoDia, string sNumDias, string sPeriodoGracia, string sTipoTablaAmortizacion,
                                     string sTotalRubros, string sTotalRubrosSV, string sFecha, string sUsuario,
                                     out string OUTsPeriodoGracia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_TABLA_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pn_Num_Cuotas", OracleDbType.Decimal)).Value = sNumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Plazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo_Meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad_Sol", OracleDbType.Decimal)).Value = sCantidadSolicitada;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pv_MismoDia", OracleDbType.NVarchar2, 100)).Value = sMismoDia;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumDias", OracleDbType.Decimal)).Value = sNumDias;
            myCMD.Parameters.Add(new OracleParameter("Pn_Per_Gracia", OracleDbType.Decimal)).Value = sPeriodoGracia;

            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tabla_Amortiza", OracleDbType.NVarchar2, 100)).Value = sTipoTablaAmortizacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Rubros", OracleDbType.Decimal)).Value = sTotalRubros;
            myCMD.Parameters.Add(new OracleParameter("Pn_TotalRub_SV", OracleDbType.Decimal)).Value = sTotalRubrosSV;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add(new OracleParameter("carga_tablas", OracleDbType.Decimal)).Value = sUsuario;

            myCMD.Parameters.Add("C_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterPeriodoGraciasOUT = myCMD.Parameters.Add("Pn_Per_Gracia1", OracleDbType.Decimal);
            paramterPeriodoGraciasOUT.Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            OUTsPeriodoGracia = paramterPeriodoGraciasOUT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPeriodoGraciasOUT.Value.ToString();
            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }


        //***19/11/2018**
        public DataSet CalculaAhorrorProgramado(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoMoneda, string sCodigoProducto,
                                                string sCodigoAhProgramado, string sCodigoPeriodicidad, string sNumeroCuotas, string sAportePeriodico,
                                                out string OUTTasaInteres, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CALCULA_AHORRO_PROGRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ah_programado", OracleDbType.Decimal)).Value = sCodigoAhProgramado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Periodicidad", OracleDbType.NVarchar2)).Value = sCodigoPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuotas", OracleDbType.Decimal)).Value = sNumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_Aporte_Periodico", OracleDbType.Decimal)).Value = sAportePeriodico;

            OracleParameter paramterTasaInteresOUT = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal, 5000);
            paramterTasaInteresOUT.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            OUTTasaInteres = paramterTasaInteresOUT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTasaInteresOUT.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet CargarP_Certificados_Parametros(string sCodigoSocio, string sCodigoMoneda, string sCodigoActFina, string sCodigoEmpresa,
                                   string sCodigoProdCert, string sCodigoTipoCli, string sCodigoUsuario, string dCapital,
                                   string dDiasPlazo, string sTipoFormaPago, string sPorcentajeImpRenta, out ArrayList Arr, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CARGA_PARAMETROS_SIMULADOR_SMART", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Permiso_Cambia_Int", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Pd_fecha_Vencimiento", OracleDbType.Date);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter8 = myCMD.Parameters.Add("pv_dia_vencimiento", OracleDbType.NVarchar2, 200);
            paramter8.Direction = ParameterDirection.Output;

            OracleParameter paramter9 = myCMD.Parameters.Add("Pn_Cert_Aportacion", OracleDbType.Decimal);
            paramter9.Direction = ParameterDirection.Output;
                     
            DataSet dt = DevolverDataSet(myCMD, out sError);
            Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter0.Value));
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            Arr.Add(Convert.ToString(paramter4.Value));
            Arr.Add(Convert.ToString(paramter5.Value));
            Arr.Add(Convert.ToString(paramter6.Value));
            Arr.Add(Convert.ToString(paramter7.Value));
            Arr.Add(Convert.ToString(paramter8.Value));
            Arr.Add(Convert.ToString(paramter9.Value));

            return dt;

        }

        //***11/12/2018**
        public DataSet ValidaValorCredito(string sCodigoGrupo, string sValorCredito, decimal sInputTasaInteres,
                                          out string sOUTTasaInteres, out string sPV_Error, out string sError)
        {
            //Decimal sDecimal;
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.p_valida_valor_credito", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_credito", OracleDbType.Decimal)).Value = sValorCredito;

            OracleParameter paramterTasaInteres = myCMD.Parameters.Add("pn_tasa_interes", OracleDbType.Decimal);
            paramterTasaInteres.Direction = ParameterDirection.InputOutput;
            paramterTasaInteres.Value = sInputTasaInteres;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.Decimal, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sOUTTasaInteres = paramterTasaInteres.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTasaInteres.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
