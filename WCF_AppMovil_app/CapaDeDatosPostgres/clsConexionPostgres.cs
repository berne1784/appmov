using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosPostgres
{
    public class clsConexionPostgres
    {
        protected NpgsqlConnection cn;

        public clsConexionPostgres(string sUser, string sPass, string sHost)
        {
            cn = new NpgsqlConnection("Server=" + sHost + ";User Id=" + sUser + ";" + "Password=" + sPass + ";Database=postgres;Pooling=false;CommandTimeout=2048;");//1024 Connection Timeout=60
        }

        public clsConexionPostgres(clsVarConexion obj)
        {
            cn = new NpgsqlConnection("Server=" + obj.SServer + "; User Id=" + obj.SUser + "; Password=" + obj.SPassword + ";Database=postgres;Pooling=false;CommandTimeout=2048;");
        }

        public DataSet DevolverDataSet(NpgsqlCommand command, out string sError)
        {
            DataSet ds = null;
            NpgsqlTransaction tran;
            try
            {
                cn.Open();
                tran = cn.BeginTransaction();
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(command);
                ds = new DataSet();
                da.Fill(ds);
                da.Dispose();
                tran.Commit();
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                sError = ex.Message;
            }
            finally
            {
                cn.Close();
                cn.Dispose();
            }
            return ds;
        }

        public DataSet DevolverDatasetFunciones(NpgsqlCommand comando, out string sError)
        {
            DataSet dt = null;
            NpgsqlDataReader rdr = null;
            try
            {
                cn.Open();
                comando.ExecuteNonQuery();
                rdr = comando.ExecuteReader();
                dt = new DataSet();
                dt.Tables.Add("Tabla");
                dt.Tables[0].Load(rdr);
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                sError = ex.Message;
            }
            finally
            {
                comando.Dispose();
                cn.Close();
            }
            return dt;
        }

        public Boolean GrabarActualizarEliminar(NpgsqlCommand comando, out string sError)
        {
            Boolean ban;
            try
            {
                cn.Open();
                comando.ExecuteNonQuery();
                ban = true;
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                ban = false;
                sError = ex.Message;
            }
            finally
            {
                comando.Dispose();
                cn.Close();
            }
            return ban;
        }

        public Boolean GrabarActualizarEliminarTransaccion(NpgsqlCommand comando, out string sError)
        {
            Boolean ban;
            try
            {
                comando.ExecuteNonQuery();
                ban = true;
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                ban = false;
                sError = ex.Message;
            }
            finally
            {
                comando.Dispose();
            }
            return ban;
        }
    }
}
