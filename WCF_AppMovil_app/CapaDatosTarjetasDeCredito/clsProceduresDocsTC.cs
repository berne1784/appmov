using CapaDatos;
using CapaDatosObjetos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito
{
    public class clsProceduresDocsTC : clsConectar
    {
        CultureInfo culture;

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public clsProceduresDocsTC(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }

        public DataSet CargarDatosP_RECUPERA_SOCIOS(string sCodigoSocio, string sCodigoEmpresa, out string sMensajeria, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_RECUPERA_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_BUSCA_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CERT_VOTACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_VINCULADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CELULAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CARGAS_FAM", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_PRIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_SECU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RED_RELACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_BANCARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_PERSONALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_COMERCIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DAT_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIR_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOCIOS_VINCULA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOC_BENEFICIARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RELACION_EXT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sMensajeria = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        public DataSet p_obtiene_socios_gen(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_socios_gen", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_obtiene_socios_gen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre_natural(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_natural", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_bsolingre_natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_PRIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_SECU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre_juridica(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_juridica", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_bsolingre_juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_ref_personales(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_ref_personales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_obtiene_ref_personales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_ref_comerciales(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_ref_comerciales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_obtiene_ref_comerciales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_ref_bancarias(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_ref_bancarias", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_obtiene_ref_bancarias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_BSOLINGRE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet recuperaDatosSolicitud(string codigoEmpresa, string codigoSocio, string numeroSolicitud, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_RECUPERA_SOLICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_I", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_E", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_A", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_P", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_ENTREGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFTEC_5C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICA_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            //myCMD.Parameters.Add("C_REF_PERSONALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet CargarDatosCuentasFirmantes(string sCodigoNumeroCuenta, string sCodigoProducto, string sCodigoCodigoMoneda,
                                           string sCodigoTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_FIRMANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sCodigoNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_FIRMANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_FlujoInfoFin(string sCodigoEmpresa, string sCodSocio, out string sTotActivos, out string sTotPasivos,
                               out string sTotPatriminio, out string sTotIngreso, out string sTotEgresos, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_INFORMACION_FINAN_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_activos", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_pasivos", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_patrimonio", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_ingresos", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_egresos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOCIOS_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_PASIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFO_FINAN_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter6 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter6.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sError = paramter6.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter6.Value.ToString();

            sTotActivos = Convert.ToString(paramter1.Value);
            sTotPasivos = Convert.ToString(paramter2.Value);
            sTotPatriminio = Convert.ToString(paramter3.Value);
            sTotIngreso = Convert.ToString(paramter4.Value);
            sTotEgresos = Convert.ToString(paramter5.Value);
            return dt;
        }
    }
}
