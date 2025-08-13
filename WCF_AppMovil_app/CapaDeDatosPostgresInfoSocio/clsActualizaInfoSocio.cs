using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatosPostgres;
using Npgsql;
using NpgsqlTypes;
using CapaDeValidacion;

namespace CapaDeDatosPostgresInfoSocio
{
    //--Autor: Walter Acevedo
    //--Fecha: 02/12/2021 21:51
    public class clsActualizaInfoSocio : clsConexionPostgres
    {
        public clsActualizaInfoSocio(clsVarConexion obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            NpgsqlCommand myCMD = new NpgsqlCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public int _guardarAudiInfoSocio(int sCodigoSocio, string sUsuarioWeb, string sLugarDireccion, string sCallePrincipal,
                                             string sCalleSecundaria, string sNumeroCasa, string sTelefono, string sPlataforma, string sDispositivo,
                                             string sDescripcion, string sReferencia, string sCorreo,
                                             out string sMensajeError,

                                             out string sPVError, out string sError)
        {
            string sEtiqueta;
            sMensajeError = "";

            cn.Open();
            NpgsqlTransaction myTrans1;
            NpgsqlCommand myCMD = new NpgsqlCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "coopcrea.p_guarda_audi_info_socio";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new NpgsqlParameter("pn_codigo_socio", NpgsqlDbType.Numeric)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_usuario_web", NpgsqlDbType.Varchar)).Value = sUsuarioWeb;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_lugar_dir", NpgsqlDbType.Varchar, 200)).Value = sLugarDireccion;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_calle_prin", NpgsqlDbType.Varchar, 200)).Value = sCallePrincipal;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_calle_secu", NpgsqlDbType.Varchar, 200)).Value = sCalleSecundaria;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_numerocasa", NpgsqlDbType.Varchar, 200)).Value = sNumeroCasa;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_telefono", NpgsqlDbType.Varchar, 200)).Value = sTelefono;//
            myCMD.Parameters.Add(new NpgsqlParameter("pv_plataforma", NpgsqlDbType.Varchar, 200)).Value = sPlataforma;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_id_dispositivo", NpgsqlDbType.Varchar, 200)).Value = sDispositivo.Length > 49 ? sDispositivo.Substring(0,49) : sDispositivo;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_lugar_descripcion", NpgsqlDbType.Varchar, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_referencias", NpgsqlDbType.Varchar, 200)).Value = sReferencia;
            myCMD.Parameters.Add(new NpgsqlParameter("pv_mcli_correo_electronico", NpgsqlDbType.Varchar, 200)).Value = sCorreo;

            NpgsqlParameter parameter2 = myCMD.Parameters.Add("pv_error", NpgsqlDbType.Varchar, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            
            if(sPVError.Equals("REPETIDO"))
            {
                myTrans1.Rollback();
                cn.Close();
                return 5;
            }

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return 1;// r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return 0;// r;
            }
        }
    }
}
