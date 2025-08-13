using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Oracle.ManagedDataAccess.Client;
using System.Data;
using CapaDatos;

namespace CapaSeguridades
{
    public class clsAutenticacion : clsConectar
    {
        public clsAutenticacion(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //28/06/2018
        //********************Enviar Token Verificacion
        public void EnviarTokenSeguridad(string sCodSocio, string sUsuario, string sOpcion, out string sError)
        {
            sError = "";
            OracleCommand myCMD;
            if (sOpcion.Contains("SMART")) {
                 myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_PIN_RANDOMICOSMART", cn);
            }
            else {
                 myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_PIN_RANDOMICO", cn);
            }           
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2, 200)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Condicion", OracleDbType.NVarchar2, 200)).Value = sOpcion;

            DataSet ds = DevolverDataSet(myCMD, out sError);
        }

        //28/06/2018
        //*********************Validar Pin
        public string ValidarToken(string sPIN, string sUsuario, out string sError)
        {
            string valida_acceso;

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VALIDA_PIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Pin", OracleDbType.Decimal)).Value = sPIN;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;

            //Muestra error Pv_validaAcceso
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_validaAcceso", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            valida_acceso = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return valida_acceso;
        }

        //05/07/2018
        //********************Verificar si existe el Pin de 4 digitos
        public string VerificarPin(string sPIN, string sUsuario, out string sError)
        {
            string sTieneClave = "";

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VERIFICA_CONTRASENAPIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_ContrasenaPin", OracleDbType.Decimal)).Value = sPIN;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_TieneContasenaPin", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sTieneClave = paramter1.Value.ToString().ToUpper();
            return sTieneClave;
        }

        //05/07/2018
        //********************Crea o valida pin
        public string CrearValidarPin(string sPIN, string sUsuario, string sTienePin, string sLat, string sLon, string sPlatform, string sDispostivo, string idDispositivo, out string sError)
        {
            string valida_acceso = "";

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONTRASENAPIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_ContrasenaPin", OracleDbType.Decimal)).Value = sPIN;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_TieneContasenaPin", OracleDbType.NVarchar2)).Value = sTienePin;
            myCMD.Parameters.Add(new OracleParameter("Pv_latitud", OracleDbType.NVarchar2)).Value = sLat;
            myCMD.Parameters.Add(new OracleParameter("Pv_longitud", OracleDbType.NVarchar2)).Value = sLon;
            myCMD.Parameters.Add(new OracleParameter("Pv_dispositivo", OracleDbType.NVarchar2)).Value = sDispostivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2)).Value = sPlatform;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2)).Value = idDispositivo;



            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_validaAcceso", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            valida_acceso = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return valida_acceso;
        }

        public string CrearValidarPin2(string sPIN, string sUsuario, string sTienePin, string sLat, string sLon, string sPlatform, string sDispostivo, string idDispositivo, string validarpin, out string sError)
        {
            string valida_acceso = "";

            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONTRASENAPINV2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_ContrasenaPin", OracleDbType.Decimal)).Value = sPIN;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_TieneContasenaPin", OracleDbType.NVarchar2)).Value = sTienePin;
            myCMD.Parameters.Add(new OracleParameter("Pv_latitud", OracleDbType.NVarchar2)).Value = sLat;
            myCMD.Parameters.Add(new OracleParameter("Pv_longitud", OracleDbType.NVarchar2)).Value = sLon;
            myCMD.Parameters.Add(new OracleParameter("Pv_dispositivo", OracleDbType.NVarchar2)).Value = sDispostivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2)).Value = sPlatform;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2)).Value = idDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_valida_pin", OracleDbType.NVarchar2)).Value = validarpin;



            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_validaAcceso", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            valida_acceso = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return valida_acceso;
        }

        /// <summary>
        /// Metodo para grabar ultimo accedo por huella
        /// </summary>
        /// <param name="sUsuario"></param>
        /// <param name="sLat"></param>
        /// <param name="sLon"></param>
        /// <param name="sPlatform"></param>
        /// <param name="sDispostivo"></param>
        /// <param name="idDispositivo"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public string grabaUltAcceso(string sUsuario, string sLat, string sLon, string sPlatform, string sDispostivo, string idDispositivo, out string sError)
        {
            string valida_acceso = "";

            OracleCommand myCMD = new OracleCommand("p_graba_ultimo_acceso", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_latitud", OracleDbType.NVarchar2)).Value = sLat;
            myCMD.Parameters.Add(new OracleParameter("Pv_longitud", OracleDbType.NVarchar2)).Value = sLon;
            myCMD.Parameters.Add(new OracleParameter("Pv_dispositivo", OracleDbType.NVarchar2)).Value = sDispostivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2)).Value = sPlatform;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2)).Value = idDispositivo;


            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_validaAcceso", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            valida_acceso = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return valida_acceso;
        }

        public void ValidarTokenV2(string sToken, string sUsuario, string sAccion, string sDispositivo, out string sValidaAcceso, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VALIDA_TOKEN_APP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Pin", OracleDbType.Decimal)).Value = sToken;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_dispositivo", OracleDbType.NVarchar2)).Value = sDispositivo;            

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_validaAcceso", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            sValidaAcceso = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return;

        }

        public void GrabarUltimoAcceso(string sUsuario, string sLat, string sLon, string sPlatform, string sDispostivo, string idDispositivo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABA_ULT_ACCESO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_latitud", OracleDbType.NVarchar2)).Value = sLat;
            myCMD.Parameters.Add(new OracleParameter("Pv_longitud", OracleDbType.NVarchar2)).Value = sLon;
            myCMD.Parameters.Add(new OracleParameter("Pv_dispositivo", OracleDbType.NVarchar2)).Value = sDispostivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2)).Value = sPlatform;
            myCMD.Parameters.Add(new OracleParameter("Pv_id_dispositivo", OracleDbType.NVarchar2)).Value = idDispositivo;


            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_validaAcceso", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
        }
    }
}
