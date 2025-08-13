using CapaDatos;
using CapaSeguridades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCommons
{
    public class clsProcedimientosConfiguraciones : clsConectar
    {
        CultureInfo culture;
        public clsProcedimientosConfiguraciones(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");
        }


        public DataSet ConsultaPersonalizacionSocio(string codigoSocio, string codigoEmpresa, string codigoCanal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_CONSULTA_PERZONALIZACION_SOCIO_CANAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal, 50)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal, 50)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CANAL", OracleDbType.Decimal, 50)).Value = codigoCanal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();


            return dt;
        }

        public DataSet ConsultaVersionTienda(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_OBTENER_VERSION_APP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ConsultaVersionTiendaSocio(string codigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_OBTENER_VERSION_APP_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal, 50)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public bool GuardarActualizacionAppSocio(string codigoSocio, string codigoEmpresa, string codigoTienda, string plataforma, string dispositivo, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_APP_SOCIO", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIENDA", OracleDbType.Decimal)).Value = codigoTienda;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_DISPOSITIVO", OracleDbType.NVarchar2)).Value = dispositivo;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }


        public bool GuardarVersionAppTienda(string versionAPP, string versionIos, string versionAndroid, string descripcion, string actualizar, string mensaje, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_TIENDA_APP", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_VERSION_CONTROL", OracleDbType.Decimal)).Value = versionAPP;
            myCMD.Parameters.Add(new OracleParameter("PV_VERSION_IOS", OracleDbType.NVarchar2)).Value = versionIos;
            myCMD.Parameters.Add(new OracleParameter("PV_VERSION_ANDROID", OracleDbType.NVarchar2)).Value = versionAndroid;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = descripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_ACTUALIZAR", OracleDbType.NVarchar2)).Value = actualizar;
            myCMD.Parameters.Add(new OracleParameter("PV_MENSAJE", OracleDbType.NVarchar2)).Value = mensaje;
            
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet ConsultaTerminosCondiciones(string codigoSocio, out string sPV_Error, out string sError)
        {
 
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_OBTENER_ACEPTACION_TERMINOS_CONDICIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            return dt;
        }

        public bool MatricularDispositivo(string usuario, string codigoSocio, string uuidDispositivo, string estado, string plataforma, string modeloDispositivo, string ipDispositivo, string latitud, string longitud, string observaciones, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_REGISTRO_MATRICULACION", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.Varchar2)).Value = usuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_UuidDispositivo", OracleDbType.NVarchar2)).Value = uuidDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Plataforma", OracleDbType.NVarchar2)).Value = plataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_ModeloDispositivo", OracleDbType.NVarchar2)).Value = modeloDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_IpDispositivo", OracleDbType.NVarchar2)).Value = ipDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Latitud", OracleDbType.NVarchar2)).Value = latitud;
            myCMD.Parameters.Add(new OracleParameter("Pv_Longitud", OracleDbType.NVarchar2)).Value = longitud;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = observaciones;
            

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


            if (r && sError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool CaducarDispositivo(string codigoSocio, string uuidDispositivo, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_CADUCAR_MATRICULACION", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_UuidDispositivo", OracleDbType.NVarchar2)).Value = uuidDispositivo;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


            if (r && sError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }
        public bool GuardarRegistroTerminosCondiciones(string cedulaSocio, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, string ipDispositivo, string estado, string codigoContrato, string observaciones, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();
            
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES", cn);
            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_SOCIO", OracleDbType.Varchar2)).Value = cedulaSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_UUID_DISPOSITIVO", OracleDbType.NVarchar2)).Value = uuidDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA_DISPOSITIVO", OracleDbType.NVarchar2)).Value = plataformaDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_LATITUD", OracleDbType.NVarchar2)).Value = sLatitud;
            myCMD.Parameters.Add(new OracleParameter("PV_LONGITUD", OracleDbType.NVarchar2)).Value = sLongitud;
            myCMD.Parameters.Add(new OracleParameter("PV_IP_DISPOSITIVO", OracleDbType.NVarchar2)).Value = ipDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONTRATO", OracleDbType.Decimal)).Value = codigoContrato;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = observaciones;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public bool GuardarRegistroTerminosCondicionesAPPWEB(string cedulaSocio, string uuidDispositivo, string plataformaDispositivo, string sLatitud, string sLongitud, 
                                                            string ipDispositivo, string estado, string codigoContrato, string observaciones, out string sIdTerCondi, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES_APPWEB", cn);
            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_SOCIO", OracleDbType.Varchar2)).Value = cedulaSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_UUID_DISPOSITIVO", OracleDbType.NVarchar2)).Value = uuidDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA_DISPOSITIVO", OracleDbType.NVarchar2)).Value = plataformaDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_LATITUD", OracleDbType.NVarchar2)).Value = sLatitud;
            myCMD.Parameters.Add(new OracleParameter("PV_LONGITUD", OracleDbType.NVarchar2)).Value = sLongitud;
            myCMD.Parameters.Add(new OracleParameter("PV_IP_DISPOSITIVO", OracleDbType.NVarchar2)).Value = ipDispositivo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONTRATO", OracleDbType.Decimal)).Value = codigoContrato;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = observaciones;

            OracleParameter id_registro = myCMD.Parameters.Add("pn_id_terminos", OracleDbType.Decimal, 50);
            id_registro.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2, 200);
            parameter1.Direction = ParameterDirection.Output;           

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sIdTerCondi = id_registro.ToString().ToUpper().Equals("NULL") ? "" : id_registro.Value.ToString();

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return false;
        }

        public bool ReversioRegistroTerminosCondiciones(string cedulaSocio, string observaciones, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_DESACTIVAR_TERMINOS_CONDICIONES", cn);
            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_SOCIO", OracleDbType.Varchar2)).Value = cedulaSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = observaciones;
       
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public string GetContratoAppWeb(string sIdentificacion, out string sPVError, out string sError)
        {
            string contrato = string.Empty;

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_CONTRATO_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.Varchar2)).Value = sIdentificacion;


            myCMD.Parameters.Add("c_contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public DataSet ValidarBloqueoSocioProducto(string codigoSocio, string codigoEmpresa, string codigoProducto, out string sPV_Bloqueado, out string sPV_Error, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_SOCIOS_BLOQUEADO_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ES_BLOQUEADO", OracleDbType.NVarchar2, 50);
            p1.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Bloqueado = p1.Value.ToString();
            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet ValidarBloqueoSocioProductoTipo(string codigoSocio, string codigoEmpresa, string codigoProducto, string tipo, out string sPV_Bloqueado, out string sPV_Error, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_SOCIOS_BLOQUEADO_PRODUCTO_TIPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_TIPO", OracleDbType.NVarchar2)).Value = tipo;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ES_BLOQUEADO", OracleDbType.NVarchar2, 50);
            p1.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Bloqueado = p1.Value.ToString();
            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        // Ley proteccion de datos

        public bool GuardarRegistroLeyProteccionDeDatosAPPWEB(string codigoSocio, string canal, out string sPV_Error, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_GUARDAR_LEY_PROTECCION_DATOS_APPWEB", cn);
            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CANAL", OracleDbType.Varchar2)).Value = canal;
         
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (r && sPV_Error.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return false;
        }

        public DataSet ConsultaConsentimientoDatosPersonales (string identificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_CONSENTIMIENTOS_DATOS_PERSONALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_IDENTIFICACION", OracleDbType.NVarchar2)).Value = identificacion;

            myCMD.Parameters.Add("c_contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
