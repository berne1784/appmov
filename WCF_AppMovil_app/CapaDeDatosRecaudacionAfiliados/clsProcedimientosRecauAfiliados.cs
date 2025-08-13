using CapaDatos;
using CapaDeDatosRecaudacionAfiliados.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosRecaudacionAfiliados
{
    public class clsProcedimientosRecauAfiliados : clsConectar
    {
        CultureInfo culture;
        public clsProcedimientosRecauAfiliados(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        {
            culture = new CultureInfo("es-MX");

        }

        public DataSet ListaInstituciones(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_LISTA_INSTITUCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        public DataSet BusquedaNominas(string sFiltro, string sDato, string sCodigoInstitucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_CONSULTA_NOMINA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 100)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("PV_DATO", OracleDbType.NVarchar2, 100)).Value = sDato;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInstitucion;

            OracleParameter parameterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //----Obtiene el listado de clientes con deuda de una Institucion
        public DataSet ListarDeudaInstitucion(string sCodigoInstitucion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                    a.nombres,
                                    a.numero_carga,
                                    SUM(nvl(a.valor_total,0)) valor_total,
                                    a.codigo_institucion,
                                    a.codigo_persona,
                                    a.numero_identificacion,
                                    a.concepto,
                                    a.email,
                                    a.estado,
                                    a.fecha_vigencia_fin,
                                    a.est
                                FROM
                                    (
                                        SELECT
                                            upper(TRIM(r.nombres))                            nombres,
                                            '0'                                               numero_carga,
                                            r.codigo_institucion,
                                            r.codigo_persona,
                                            TRIM(r.numero_identificacion)                     numero_identificacion,
                                            r.valor_total,
                                            ''                                                concepto,
                                            r.email,
                                            r.estado,
                                            r.fecha_vigencia_fin,
                                            decode(r.estado, 'C', 'CANCELADO', 'P', 'PENDIENTE',
                                                   'A', 'ANULADO', 'B', 'DADO DE BAJO', 'ND') est
                                        FROM
                                            recauda_nomina r
                                        WHERE
                                                r.fecha_vigencia_fin = (
                                                    SELECT
                                                        MAX(o.fecha_vigencia_fin) fecha_vigencia_fin
                                                    FROM
                                                        recauda_nomina o
                                                    WHERE
                                                            o.codigo_institucion = r.codigo_institucion
                                                        AND o.codigo_persona = r.codigo_persona
                                                )
                                            AND r.codigo_institucion = :CODIGO_INSTITUCION
                                            AND NOT ( r.estado = 'P'
                                                      AND trunc(r.fecha_vigencia_fin) <= trunc(sysdate) )
                                            AND r.estado = 'P'
                                    ) a
                                GROUP BY
                                    a.nombres,
                                    a.numero_carga,
                                    a.codigo_institucion,
                                    a.codigo_persona,
                                    a.numero_identificacion,
                                    a.concepto,
                                    a.email,
                                    a.estado,
                                    a.fecha_vigencia_fin,
                                    a.est
                                ORDER BY
                                    a.nombres";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("CODIGO_INSTITUCION", sCodigoInstitucion);

            return DevolverDataSet(myCMD, out sError);
        }

        //----Búsqueda de deuda por nombres o apellidos
        public DataSet BusquedaDeudasPorNombres(string sDato, string sCodigoInstitucion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                a.nombres,
                                a.numero_carga,
                                SUM(a.valor_total) valor_total,
                                a.codigo_institucion,
                                a.codigo_persona,
                                a.numero_identificacion,
                                a.concepto,
                                a.email,
                                a.estado,
                                a.fecha_vigencia_fin,
                                a.est
                            FROM
                                (
                                    SELECT r.nombres,
                                        '0'                                               numero_carga,
                                        r.codigo_institucion,
                                        r.codigo_persona,
                                        r.numero_identificacion,
                                        r.valor_total,
                                        ''                                                concepto,
                                        r.email,
                                        r.estado,
                                        r.fecha_vigencia_fin,
                                        decode(r.estado, 'C', 'CANCELADO', 'P', 'PENDIENTE',
                                               'A', 'ANULADO', 'B', 'DADO DE BAJO', 'ND') est
                                    FROM
                                        recauda_nomina r
                                    WHERE
                                            r.fecha_vigencia_fin = (
                                                SELECT
                                                    MAX(o.fecha_vigencia_fin) fecha_vigencia_fin
                                                FROM
                                                    recauda_nomina o
                                                WHERE
                                                        o.codigo_institucion = r.codigo_institucion
                                                    AND o.codigo_persona = r.codigo_persona
                                            )
                                        AND upper(r.nombres) LIKE '%'
                                                                  || upper(:DATO)
                                                                  || '%'
                                        AND r.codigo_institucion = :CODIGO_INSTITUCION
                                        AND NOT ( r.estado = 'P'
                                                  AND trunc(r.fecha_vigencia_fin) <= trunc(sysdate) )
                                        AND r.estado <> 'A'
                                ) a
                            GROUP BY
                                a.nombres,
                                a.numero_carga,
                                a.codigo_institucion,
                                a.codigo_persona,
                                a.numero_identificacion,
                                a.concepto,
                                a.email,
                                a.estado,
                                a.fecha_vigencia_fin,
                                a.est
                            ORDER BY
                                a.nombres";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("DATO", sDato);
            myCMD.Parameters.Add("CODIGO_INSTITUCION", sCodigoInstitucion);

            return DevolverDataSet(myCMD, out sError);
        }

        public string ObtieneEmailInstitucion(string ruc, string codEmpresa)
        {
            string sError;
            string email = "";
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"	SELECT ( select correo_electronico from vimacoop.pers_correos_electronicos
                                     where codigo_persona = p.codigo_persona
                                     and numero_registro = (select max(numero_registro) from vimacoop.pers_correos_electronicos
                                                             where codigo_persona = p.codigo_persona))email
                            FROM VIMACOOP.pers_personas p
                              left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                              left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
                            WHERE p.numero_identificacion = :RUC";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("RUC", ruc);

            DataSet ds = DevolverDataSet(myCMD, out sError);

            if (sError.Length == 0)
                email = ds.Tables[0].Rows[0]["EMAIL"].ToString();

            return email;
        }

        /*************Recaudaciones Varias********/
        public Boolean GuardarTransInternas(string sCodProductoOri, string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                            string ValTrans,
                                            string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                            string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                            string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                            string sErrorDescripcion, string sCliIdentificacionOrigen, string sCliIdentificacionDestino,
                                            string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                            string sCliCodigoCore, string sInOut, string sTipoTransferencia, List<DatosDeudor> rubros,
                                            Instituciones institucion, string NombreSocioOrigen, string CodSucSocio, string secuenciaPago,
                                            int codigoCanal,
                                            out string sPvError, out string sNumTran, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_GRABA_TRANSFER_CUEN", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProductoOri;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_ORI", OracleDbType.Decimal)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO_D", OracleDbType.Decimal)).Value = sCodProDes;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CUENTA_D", OracleDbType.Decimal)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TRANSF", OracleDbType.Decimal)).Value = ValTrans;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("NUMERO_TRANSACCION", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            sNumTran = parameter2.Value.ToString();

            if (!r || sPvError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentaorigen", OracleDbType.NVarchar2, 100)).Value = sNumCuentaOri;
            myCMD.Parameters.Add(new OracleParameter("Pv_cuenumerocuentadestino", OracleDbType.NVarchar2, 100)).Value = sCodNumCuenDes;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranplataforma", OracleDbType.NVarchar2, 200)).Value = sTranPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pd_tranfecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sTranFecha).ToString("dd/MM/yyyy hh:mm:ss")));
            myCMD.Parameters.Add(new OracleParameter("Pv_trandispositivo", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranreferencia", OracleDbType.NVarchar2, 200)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranobservaciones", OracleDbType.NVarchar2, 200)).Value = sTranObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_transubtipo", OracleDbType.NVarchar2, 200)).Value = sTranSubtipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_serid", OracleDbType.NVarchar2, 200)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_sernombre", OracleDbType.NVarchar2, 100)).Value = sSerNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_tranvalor", OracleDbType.Decimal)).Value = ValTrans;
            myCMD.Parameters.Add(new OracleParameter("Pv_estadotransaccion", OracleDbType.NVarchar2, 100)).Value = sEstadoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_trannumeromovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_tranmensaje", OracleDbType.NVarchar2, 200)).Value = sTranMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pn_errorcodigo", OracleDbType.Decimal)).Value = sErrorCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errortipo", OracleDbType.NVarchar2, 200)).Value = sErrorTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_errordescripcion", OracleDbType.NVarchar2, 200)).Value = sErrorDescripcion;

            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionOrigen", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliIdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = sCliIdentificacionDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliNombreCompletoDestino", OracleDbType.NVarchar2, 200)).Value = sCliNombresCompletoDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoInsFinanciera", OracleDbType.NVarchar2, 200)).Value = sCodigoIndFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoTipoCuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cliCodigoCore", OracleDbType.NVarchar2, 200)).Value = sCliCodigoCore;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoMovimiento", OracleDbType.Decimal)).Value = sNumTran;
            myCMD.Parameters.Add(new OracleParameter("Pv_In_Out", OracleDbType.NVarchar2, 200)).Value = sInOut;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Transf", OracleDbType.NVarchar2, 200)).Value = sTipoTransferencia;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            //--Para indicar si envia las notificaciones desde BD
            myCMD.Parameters.Add(new OracleParameter("Pn_envia_mail_sms", OracleDbType.Decimal)).Value = "0";

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            //----Actualiza los rubros de Recaudación

            string sFechaRecaudacion = DateTime.Now.ToString("dd/MM/yyyy");

            for (int i = 0; i < rubros.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_RECAUDACION_INSTITUCIONES.P_GUARDA_RECAUDACION_APP_WEB";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_institucion", OracleDbType.Decimal)).Value = institucion.codigo;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento", OracleDbType.Decimal)).Value = sNumTran;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_carga", OracleDbType.Decimal)).Value = rubros[i].numeroCarga;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_persona", OracleDbType.NVarchar2, 200)).Value = rubros[i].codigoPersona;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_recaudacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecaudacion).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal_recauda", OracleDbType.Decimal)).Value = CodSucSocio; //---Sucursal del Socio
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_recauda", OracleDbType.Decimal)).Value = "3";
                myCMD.Parameters.Add(new OracleParameter("Pv_cedula_realiza_transa", OracleDbType.NVarchar2, 20)).Value = sCliIdentificacionOrigen;
                myCMD.Parameters.Add(new OracleParameter("Pv_persona_realiza_transa", OracleDbType.NVarchar2, 200)).Value = NombreSocioOrigen;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_cancela", OracleDbType.Decimal)).Value = rubros[i].valor;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_recauda", OracleDbType.NVarchar2, 200)).Value = "RECAUDACION_APP";
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTranDispositivo;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_comprobante", OracleDbType.Decimal)).Value = secuenciaPago;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;
                //
                parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
                if (!r || sPvError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }
    }
}
