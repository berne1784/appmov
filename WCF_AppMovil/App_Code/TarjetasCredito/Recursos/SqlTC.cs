using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de SqlTC
/// </summary>
public class SqlTC
{
    public SqlTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public static string SQL_SALDO_CTA_AHORRO = @"SELECT
                                       cuen_numero_cuenta,
                                       descripcion,
                                       cuen_nombre,
                                       cuen_saldo_disp,
                                       cuen_saldo_bloqueado,
                                       cuen_saldo_disp,
                                       cs.codigo_producto,
                                       codigo_transaccion,
                                       codigo_concepto,
                                       cs.codigo_moneda,
                                       (
                                           SELECT
                                               descripcion_moneda
                                           FROM
                                               conf_monedas
                                           WHERE
                                               codigo_moneda = pw.codigo_moneda
                                       ) moneda,
                                       cs.codigo_empresa,
                                       monto_maximo
                                   FROM
                                       capta_cuentas_socios      cs,
                                       conf_productos            p,
                                       conf_productos_transa_web pw
                                   WHERE
                                           cs.codigo_socio = {0}
                                       AND cs.cuen_numero_cuenta = {1}
                                       AND codigo_estado NOT IN ( 2 )
                                       AND cs.codigo_producto = p.codigo_producto
                                       AND p.codigo_act_financiera = 1
                                       AND pw.codigo_producto = cs.codigo_producto
                                       AND pw.tipo = 'T'  --T=TRANSFERENCIAS, R=RETIRO
                                       AND nvl(cs.tipo_cuenta, 'PR') = CASE
                                                                           WHEN pw.tipo = 'O' THEN
                                                                               nvl(cs.tipo_cuenta, 'PR')
                                                                           ELSE
                                                                               'PR'
                                                                       END";

    public static string SQL_OBTIENE_CTA_AHORRO_SOCIO =
                                                        @"select 
                                                          ta.cuen_numero_cuenta 
                                                        from 
                                                          coopcrea.tc_tarjetas_activas ta 
                                                        where 
                                                          ta.codigo_socio = {0} 
                                                          and ta.fecha_sistema = (
                                                            select 
                                                              max(fecha_sistema) 
                                                            from 
                                                              coopcrea.tc_tarjetas_activas 
                                                            where 
                                                              codigo_socio = ta.codigo_socio
                                                          ) 
                                                          and exists (
                                                            select 
                                                              1 
                                                            from 
                                                              coopcrea.capta_cuentas_socios cs 
                                                            where 
                                                              cs.codigo_socio = ta.codigo_socio 
                                                              and cs.codigo_producto = 1 
                                                              and cs.codigo_estado = 1 
                                                              and cs.cuen_numero_cuenta = ta.cuen_numero_cuenta
                                                          )";
}