using CapaConsultas.Modelos;
using CapaDatos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaConsultas
{
    public class clsIngresoSocios : clsConectar
    {
        public clsIngresoSocios(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        /// <summary>
        /// En plataforma va APP o WEB
        /// </summary>
        /// <param name="codigoEmpresa"></param>
        /// <param name="codigoSucursal"></param>
        /// <param name="plataforma">APP o WEB</param>
        /// <param name="ingreso"></param>
        /// <param name="sMensajeError"></param>
        /// <param name="sPVError"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public bool GrabarSolicitudIngreso(int codigoEmpresa, int codigoSucursal, string plataforma, string idDispositvo, IngresoSocio ingreso,
            out string sMensajeError, out string sError)
        {
            bool r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_INGRESO_SOCIO_LINEA.P_GRABA_SOLICITUD_SOCIO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal; // Es un combo
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identifica", OracleDbType.NVarchar2, 1)).Value = ingreso.TipoId;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_identifica", OracleDbType.NVarchar2, 20)).Value = ingreso.NumeroId;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_residencia", OracleDbType.NVarchar2, 1)).Value = ingreso.TipoResidencia; //'P' = Propia Hipotecada 'N' = Propia no Hipotecada 'A' = Arrendada 'S' = Prestada 'F' = Vive con Familiares
            myCMD.Parameters.Add(new OracleParameter("Pv_lugar_direccion", OracleDbType.NVarchar2, 50)).Value = ingreso.LugarDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_calle_principal", OracleDbType.NVarchar2, 50)).Value = ingreso.CallePrincipal.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("Pv_calle_secundaria", OracleDbType.NVarchar2, 50)).Value = ingreso.CalleSecundaria.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_casa", OracleDbType.NVarchar2, 5)).Value = ingreso.NumeroCasa;
            myCMD.Parameters.Add(new OracleParameter("Pv_sector", OracleDbType.NVarchar2, 20)).Value = ingreso.Sector.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("Pv_telefono", OracleDbType.NVarchar2, 20)).Value = ingreso.Telefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_celular", OracleDbType.NVarchar2, 20)).Value = ingreso.Celular;
            myCMD.Parameters.Add(new OracleParameter("Pv_correo", OracleDbType.NVarchar2, 50)).Value = ingreso.Correo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_sector", OracleDbType.NVarchar2, 1)).Value = ingreso.TipoSector.ToUpper(); //U = Urbano R = Rural
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 20)).Value = ingreso.Observaciones.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("Pv_tiene_otras_ctas", OracleDbType.NVarchar2, 1)).Value = ingreso.CuentasOtrasInst ? "S" : "N"; //otras cuentas en inst. financieras S=si, N=NO
            myCMD.Parameters.Add(new OracleParameter("Pv_finalidad_lucro", OracleDbType.NVarchar2, 1)).Value = ingreso.FinalidadLucro ? "S" : "N"; //S=si N=No
            myCMD.Parameters.Add(new OracleParameter("PV_id_dispositivo", OracleDbType.NVarchar2, 50)).Value = idDispositvo;

            OracleParameter pCodigoSocio = myCMD.Parameters.Add("Pn_codigo_socio", OracleDbType.Decimal);
            pCodigoSocio.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PAT", OracleDbType.NVarchar2, 100)).Value = ingreso.ApellidoPat.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MAT", OracleDbType.NVarchar2, 100)).Value = ingreso.ApellidoMat.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("P_SING_NOMBRES", OracleDbType.NVarchar2, 100)).Value = ingreso.Nombres.ToUpper();
            myCMD.Parameters.Add(new OracleParameter("P_SING_ESTADO_CIVIL", OracleDbType.Decimal)).Value = ingreso.EstadoCivil;
            myCMD.Parameters.Add(new OracleParameter("P_SING_LUGNACI", OracleDbType.Varchar2, 50)).Value = ingreso.LugarNac;

            OracleDate fecNac = new OracleDate();
            try
            {
                fecNac = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ingreso.FechaNac).ToString("dd/MM/yyyy")));
            }
            catch
            {
                var newDate = Convert.ToDateTime(ingreso.FechaNac);
                fecNac = new OracleDate(newDate);
            }
            myCMD.Parameters.Add(new OracleParameter("P_SING_FECNACI", OracleDbType.Date)).Value = fecNac;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_INSTRUCCION", OracleDbType.Decimal)).Value = ingreso.CodigoInstruccion;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2, 10)).Value = ingreso.CodigoOcupacion; // Combo
            myCMD.Parameters.Add(new OracleParameter("P_SING_SEXO", OracleDbType.NVarchar2, 5)).Value = ingreso.Genero;
            myCMD.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.Decimal)).Value = ingreso.Estado;
            myCMD.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 100)).Value = ingreso.DireccionComercial;
            myCMD.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 100)).Value = ingreso.FuenteIngresos;
            myCMD.Parameters.Add(new OracleParameter("P_SING_CEDULA_REPRESENTANTE", OracleDbType.NVarchar2, 20)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_NOMBRES_REPRESENTANTE", OracleDbType.NVarchar2, 50)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PATERNO_REPRES", OracleDbType.NVarchar2, 50)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MATERNO_REPRES", OracleDbType.NVarchar2, 50)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_CEDULA_CONYUGE", OracleDbType.NVarchar2, 20)).Value = ingreso.Conyuge != null ? ingreso.Conyuge.Id : "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_NOMBRES_CONYUGE", OracleDbType.NVarchar2, 50)).Value = ingreso.Conyuge != null ? ingreso.Conyuge.Nombres.ToUpper() : "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PATERNO_CONYU", OracleDbType.NVarchar2, 50)).Value = ingreso.Conyuge != null ? ingreso.Conyuge.ApellidoPat.ToUpper() : "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MATERNO_CONYU", OracleDbType.NVarchar2, 50)).Value = ingreso.Conyuge != null ? ingreso.Conyuge.ApellidoMat.ToUpper() : "";
            myCMD.Parameters.Add(new OracleParameter("P_SING_TIPO_EDAD_SOCIO", OracleDbType.Decimal)).Value = ingreso.TipoEdad;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_PROFESION", OracleDbType.Decimal)).Value = ingreso.CodigoProfesion;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 20)).Value = ingreso.CodigoOcupacionPrincipal;
            myCMD.Parameters.Add(new OracleParameter("P_SING_OBSERVACION_PROFESION", OracleDbType.NVarchar2, 100)).Value = ingreso.ObservacionProfesion;
            myCMD.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 10)).Value = ingreso.CodigoDestinoDetalle;

            OracleDate fecNacCony = new OracleDate(1900, 1, 1);
            if(ingreso.Conyuge != null)
            try
            {
                fecNacCony = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ingreso.Conyuge.FechaNac).ToString("dd/MM/yyyy")));
            }
            catch
            {
                var newDate = Convert.ToDateTime(ingreso.Conyuge.FechaNac);
                fecNacCony = new OracleDate(newDate);
            }

            myCMD.Parameters.Add(new OracleParameter("P_FECNACI_REPRES_O_CONY", OracleDbType.Date)).Value = fecNacCony;
            myCMD.Parameters.Add(new OracleParameter("P_IDENF_REPRES", OracleDbType.NVarchar2, 20)).Value = "";
            myCMD.Parameters.Add(new OracleParameter("P_GENERO_REPRES", OracleDbType.NVarchar2, 1)).Value = "M";
            myCMD.Parameters.Add(new OracleParameter("P_ES_FINANCIERA", OracleDbType.NVarchar2, 1)).Value = "N";
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 10)).Value = plataforma.ToUpper();


            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("Pv_error_usuario", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;


            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensajeError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
            string sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && string.IsNullOrEmpty(sPVError) && string.IsNullOrEmpty(sError))
            {
                myTrans.Commit();
            }
            else
            {
                sMensajeError = string.IsNullOrEmpty(sPVError) ? sMensajeError : sPVError;
                myTrans.Rollback();
            }

            cn.Close();

            return r;
        }

        public List<NivelEducacion> ObtenerNivelesEducacion(out string sError)
        {
            DataSet ds;

            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_instrucciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_instrucciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            ds = DevolverDataSet(myCMD, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                return null;
            }

            if (ds.Tables[0].Rows.Count <= 0)
            {
                sError = "No se pudieron obtener los niveles de educacion.";
                return null;
            }

            var niveles = new List<NivelEducacion>();

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                niveles.Add(new NivelEducacion
                {
                    CodigoInstruccion = int.Parse(ds.Tables[0].Rows[i]["CODIGO_INSTRUCCION"].ToString()),
                    Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                }); ;
            }

            return niveles;
        }

        public List<IndustriaNivelActi> ObtenerOcupaciones(string descripcion, int offset, int numberOfRows, out string sError)
        {
            List<IndustriaNivelActi> ocupaciones = new List<IndustriaNivelActi>();
            if (string.IsNullOrEmpty(descripcion))
                descripcion = "";

            string sql = $@"
                    SELECT DESCRIPCION, CODIGO codigo_ocupacion
                    FROM CONF_ACTIV_ECO_SOCIO
                    WHERE nivel = 1
                    and lower(descripcion) LIKE '%' || '{descripcion.ToLower()}' || '%'
                    ORDER BY DESCRIPCION
                    OFFSET {offset} ROWS FETCH NEXT {numberOfRows} ROWS ONLY
                ";
            OracleCommand myCMD = new OracleCommand(sql, cn);
            myCMD.CommandType = CommandType.Text;
            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                return null;
            }

            if (ds.Tables[0].Rows.Count <= 0)
            {
                return ocupaciones;
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ocupaciones.Add(new IndustriaNivelActi
                {
                    CodigoOcupacion = ds.Tables[0].Rows[i]["codigo_ocupacion"].ToString(),
                    Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                }); ;
            }

            return ocupaciones;
        }

        public List<IndustriaNivelActi> ObtenerOcupacionesNVn(string codigo, string nivel, out string sError)
        {
            List<IndustriaNivelActi> ocupaciones = new List<IndustriaNivelActi>();
            if (string.IsNullOrEmpty(codigo))
                codigo = "";
            if (string.IsNullOrEmpty(nivel))
                nivel = "1";

            string sql = $@"
                    SELECT DESCRIPCION, CODIGO codigo_ocupacion
                    FROM CONF_ACTIV_ECO_SOCIO
                    WHERE nivel = {nivel}
                    and lower(codigo) LIKE '%' || '{codigo.ToLower()}' || '%'
                    ORDER BY DESCRIPCION
                ";
            OracleCommand myCMD = new OracleCommand(sql, cn);
            myCMD.CommandType = CommandType.Text;
            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                return null;
            }

            if (ds.Tables[0].Rows.Count <= 0)
            {
                return ocupaciones;
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ocupaciones.Add(new IndustriaNivelActi
                {
                    CodigoOcupacion = ds.Tables[0].Rows[i]["codigo_ocupacion"].ToString(),
                    Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                }); ;
            }

            return ocupaciones;
        }

        public List<Lugar> ObtenerLugares(string descripcion, int offset, int numberOfRows, out string sError)
        {
            List<Lugar> lugares = new List<Lugar>();
            if (string.IsNullOrEmpty(descripcion))
                descripcion = "";

            string sql = $@"
                    select* from(
                        Select PAIS|| ' - ' || provincia || ' - ' || CANTON || ' - ' || PARROQUIA descripcion,
                              lpad(codigo_pais, 2, '0') || lpad(codigo_provincia, 2, '0') || lpad(codigo_ciudad, 2, '0') || TRIM(TO_CHAR(codigo_parroquia, '09')) codigo
                        from v_lugares a where codigo_pais = '1'--ecuador
                        union all
                        Select  PAIS, TO_CHAR(codigo_pais)  codigo
                        from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
                    ) where descripcion LIKE '%' || '{descripcion.ToUpper()}' || '%'
                    ORDER BY CODIGO
                    OFFSET {offset} ROWS FETCH NEXT {numberOfRows} ROWS ONLY
                ";
            OracleCommand myCMD = new OracleCommand(sql, cn);
            myCMD.CommandType = CommandType.Text;
            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                return null;
            }

            if (ds.Tables[0].Rows.Count <= 0)
            {
                return lugares;
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                lugares.Add(new Lugar
                {
                    CodigoLugar = ds.Tables[0].Rows[i]["codigo"].ToString(),
                    Descripcion = ds.Tables[0].Rows[i]["descripcion"].ToString()
                }); ;
            }

            return lugares;
        }

        public List<Profesion> ObtenerProfesiones(int codigoEmpresa, out string sError)
        {
            DataSet ds;

            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_profesiones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("c_profesiones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            ds = DevolverDataSet(myCMD, out sError);

            if (!string.IsNullOrEmpty(sError))
            {
                return null;
            }

            if (ds.Tables[0].Rows.Count <= 0)
            {
                return new List<Profesion>();
            }

            var profesiones = new List<Profesion>();

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                profesiones.Add(new Profesion
                {
                    CodigoProfesion = int.Parse(ds.Tables[0].Rows[i]["CODIGO_PROFESION"].ToString()),
                    Descripcion = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString()
                }); ;
            }

            return profesiones;
        }
    }
}
