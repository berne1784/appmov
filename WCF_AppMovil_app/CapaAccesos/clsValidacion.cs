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
    public class clsValidacion : clsConectar
    {
        public clsValidacion(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        //10/06/2016
        //********Login Usuario y Contraseña*************
        public DataSet LoginUsuPass(string sNumId, string sClave, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.LOGINWEB_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Lv_Numero_Id", OracleDbType.NVarchar2, 200)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("Lv_Clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            // myCMD.Parameters.Add(new OracleParameter("Lv_Ip", OracleDbType.NVarchar2, 200)).Value = ip;
            myCMD.Parameters.Add("Respuesta_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //********Login Usuario y Contraseña*************
        public DataSet RegistroIntentoFallido(string usuario, string sClave, string canal, string observaciones, string ip, string latitud, string longitud, string infoDispositivo, string dataIP, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_REGISTRO_LOGIN_APP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario", OracleDbType.NVarchar2, 200)).Value = usuario;
            myCMD.Parameters.Add(new OracleParameter("Lv_Clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("Lv_Canal", OracleDbType.NVarchar2, 200)).Value = canal;
            myCMD.Parameters.Add(new OracleParameter("Lv_Observaciones", OracleDbType.NVarchar2, 200)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("Lv_Ip", OracleDbType.NVarchar2, 200)).Value = ip;
            myCMD.Parameters.Add(new OracleParameter("Lv_latitud", OracleDbType.NVarchar2, 200)).Value = latitud;
            myCMD.Parameters.Add(new OracleParameter("Lv_longitud", OracleDbType.NVarchar2, 200)).Value = longitud;
            myCMD.Parameters.Add(new OracleParameter("Lv_InfoDispositivo", OracleDbType.NVarchar2, 200)).Value = infoDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Lv_dataIP", OracleDbType.NVarchar2, 2000)).Value = dataIP;

            myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            
            return DevolverDataSet(myCMD, out sError);
        }

        //28/08/2018
        //********************************Registro Usuario*************************
        public DataSet RegistraUsuario(string sCodEmpresa, string sID, string sFechaNac, string sCuentaAH, out string sCodSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_REGISTRA_USUARIO_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 100)).Value = sID;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaNac", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(sFechaNac).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("Pn_CuentaAh", OracleDbType.Decimal)).Value = sCuentaAH;

            OracleParameter p1 = myCMD.Parameters.Add("Pn_codigoSocio", OracleDbType.Decimal);
            p1.Direction = ParameterDirection.Output;

            OracleParameter p2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            p2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodSocio = p1.Value.ToString();
            sPVError = p2.Value.ToString().ToUpper().Equals("NULL") ? "" : p2.Value.ToString();

            return dt;
        }

        //20/09/2018
        //************************************REGISTRO DE USUARIO, CONTRASENA , PIN***************************//
        public bool RegistrarUsuarioWeb(string sCodEmpresa, string sCodSocio, string sNumId, string sUsuarioWeb, string sClave, string sCodImg, string sPin,
                                        out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABA_USUARIO_PERSONAL", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_id", OracleDbType.NVarchar2)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario_Web", OracleDbType.NVarchar2)).Value = sUsuarioWeb;
            myCMD.Parameters.Add(new OracleParameter("Pv_Clave", OracleDbType.NVarchar2)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoImagen", OracleDbType.Decimal)).Value = 99;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pin", OracleDbType.Decimal)).Value = sPin;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
         
            if (!r || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //04/09/2018
        //******************Verificacion de Usuario para CAMBIAR CONTRASENA*****************
        public DataSet VerificarUsuario(string sId, string sFechaNac, string sCuenta, out string sCodSocio, out string sCodImg, out string sUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_VERIFICA_ACTUALIZA_USU_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2)).Value = sId;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaNac", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(sFechaNac).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("Pn_CuentaAh", OracleDbType.Decimal)).Value = sCuenta;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_codigoSocio", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_codigoImagen", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("Pv_nombre_usuario", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodSocio = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sCodImg = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sUsuario = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //10/06/2016
        //************AsignarClaveWeb.aspx
        public Boolean ActualizaUsuario(string sCodigoEmpresa, string sCodSocio, string sClave, string sCodImagen, string sUsuarioWeb, out string sPV_Error, out string sError)
        {          
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ACTUALIZA_USUARIO_WEB", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoImagen", OracleDbType.Decimal)).Value = sCodImagen;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario_Web", OracleDbType.NVarchar2, 200)).Value = sUsuarioWeb;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPV_Error.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public bool VerificarCtaSocio(string numeroCuenta, string codigoProducto, string codigoSocio, out string sPVError, out string sError)
        {
            sPVError = string.Empty;
            sError = string.Empty;

            string query = "SELECT count(*) total_filas FROM capta_cuentas_socios WHERE codigo_socio=:CODIGO_SOCIO AND cuen_numero_cuenta=:NUMERO_CUENTA and codigo_producto=:CODIGO_PRODUCTO";
            OracleCommand command = new OracleCommand(query, cn);
            command.Parameters.Add("CODIGO_SOCIO", codigoSocio);
            command.Parameters.Add("NUMERO_CUENTA", numeroCuenta);
            command.Parameters.Add("CODIGO_PRODUCTO", codigoProducto);
            command.CommandType = CommandType.Text;

            try
            {
                cn.Open();
                OracleDataReader reader = command.ExecuteReader();
                try
                {
                    while (reader.Read())
                    {
                        try
                        {
                            int totalFilas = int.Parse(reader["total_filas"].ToString());

                            if (totalFilas == 0)
                            {
                                sPVError = "El numero de cuenta del socio #" + codigoSocio + " es invalido.";
                                return false;
                            }

                        }
                        catch
                        {
                            sPVError = "No se pudo validar la cuenta del socio.";
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    sError = ex.ToString();
                    return false;
                }
                finally
                {
                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return false;
            }
            finally
            {
                cn.Close();
                cn.Dispose();
            }

            return true;
        }


        public bool VerificarCtaMed(string numeroCuenta, string codigoProducto, string codigoSocio, out string sPVError, out string sError)
        {
            sPVError = string.Empty;
            sError = string.Empty;

            string query = "SELECT count(*) total_filas FROM capta_cuentas_socios WHERE COD_MENOR_EDAD=:CODIGO_SOCIO AND cuen_numero_cuenta=:NUMERO_CUENTA and codigo_producto=:CODIGO_PRODUCTO";
            OracleCommand command = new OracleCommand(query, cn);
            command.Parameters.Add("CODIGO_SOCIO", codigoSocio);
            command.Parameters.Add("NUMERO_CUENTA", numeroCuenta);
            command.Parameters.Add("CODIGO_PRODUCTO", codigoProducto);
            command.CommandType = CommandType.Text;

            try
            {
                cn.Open();
                OracleDataReader reader = command.ExecuteReader();
                try
                {
                    while (reader.Read())
                    {
                        try
                        {
                            int totalFilas = int.Parse(reader["total_filas"].ToString());

                            if (totalFilas == 0)
                            {
                                sPVError = "El numero de cuenta del socio #" + codigoSocio + " es invalido.";
                                return false;
                            }

                        }
                        catch
                        {
                            sPVError = "No se pudo validar la cuenta del socio.";
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    sError = ex.ToString();
                    return false;
                }
                finally
                {
                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                sError = ex.ToString();
                return false;
            }
            finally
            {
                cn.Close();
                cn.Dispose();
            }

            return true;
        }
    }




   

}
