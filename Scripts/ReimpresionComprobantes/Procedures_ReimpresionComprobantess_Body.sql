CREATE OR REPLACE PACKAGE BODY coopcrea.pk_reimpresion_comprobantes AS

  --===========================================================================
  --=========================================================================== 

    PROCEDURE p_consulta_tipo_comprobantes (
        pv_tipo_busqueda IN VARCHAR2,
        pn_filtro        IN NUMBER,
        c_datos          OUT ref_cursor,
        pv_error         OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.conf_tipo_comprobantes
                         WHERE
                                 fhasta = TO_DATE('31/12/2999', 'dd/mm/yyyy')
                             AND estado = 'A'
                             AND (
                                 CASE
                                     WHEN pv_tipo_busqueda = 'N1'
                                          AND codigo_padre = pn_filtro THEN
                                         1
                                     WHEN pv_tipo_busqueda = 'N2'
                                          AND codigo_padre = pn_filtro THEN
                                         1
                                     ELSE
                                         0
                                 END
                             ) = 1;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de comprobantes. ' || sqlerrm;
    END p_consulta_tipo_comprobantes;

  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_consulta_categorias (
        c_datos  OUT ref_cursor,
        pv_error OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             mdt_pagoservicios.categorias_servicios_pagos
                         WHERE
                             estado = 'A';

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Categorías. ' || sqlerrm;
    END p_consulta_categorias;

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_servicios_pagos (
        pv_grupo     IN VARCHAR2,
        pv_tipo_pago IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             lp.nombre,
                             lp.tipo_pago,
                             sc.descripcion,
                             lp.codigo_ref1,
                             lp.codigo_ref2,
                             lp.nombre_referencia,
                             lp.id_entidad
                         FROM
                                  mdt_pagoservicios.lista_servicios_pagos lp
                             INNER JOIN coopcrea.sifv_ciudades sc ON lp.id_ciudad = sc.codigo_ciudad
                                                                     AND lp.id_pais = sc.codigo_pais
                                                                     AND lp.id_provincia = sc.codigo_provincia
                         WHERE
                                 lp.id_grupo = pv_grupo
                             --AND lp.tipo_pago IN ( pv_tipo_pago )
                             AND lp.estado = 1
                         ORDER BY
                             sc.descripcion,
                             lp.nombre ASC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Pagos. ' || sqlerrm;
    END p_consulta_servicios_pagos;

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_socio (
        pn_entidad         IN NUMBER,
        pn_codigo_socio    IN NUMBER,
        pn_codigo_empresa  IN NUMBER,
        pv_finicio         IN VARCHAR2,
        pv_ffinal          IN VARCHAR2,
        pv_filtro_servicio IN VARCHAR2,
        c_datos            OUT ref_cursor,
        pv_error           OUT VARCHAR2
    ) IS
    BEGIN
        IF pn_entidad = 101 THEN
            OPEN c_datos FOR SELECT
                                 tr.tipo_id,
                                 tr.codigo_socio,
                                 tr.id_contribuyente,
                                 tr.nombre_contribuyente,
                                 tr.es_socio,
                                 tr.porcentaje_iva,
                                 tr.total_rubros,
                                 tr.comision,
                                 tr.total_pagar,
                                 tr.codigo_movimiento,
                                 tr.nombre_maquina,
                                 tr.plataforma,
                                 decode(tr.plataforma, 'W', 'CREA VIRTUAL', 'M', 'CREA MOVIL',
                                        'V', 'VENTANILLA') AS canal,
                                 tr.fecha_registro         AS fecha_pago,
                                 tr.telefono,
                                 tr.e_mail,
                                 tr.secuencia_entidad,
                                 tr.id_propietario,
                                 tr.nombre_propietario,
                                 rp.referencia,
                                 e.nombre_entidad          entidad,
                                 e.nombre_entidad
                                 || '/'
                                 || tr.id_propietario
                                 || '/'
                                 || rp.referencia          AS codigo_cliente_pago,
                                 mov.cuen_numero_cuenta    AS ctadebito,
                                 'Pago Servicios'          AS transaccion,
                                 rp.descripcion            AS detalle_pago
                             FROM
                                      mdt_pagoservicios.mdt_transa_recaudacion tr
                                 INNER JOIN mdt_pagoservicios.mdt_srp_entidad  e ON e.id_entidad = tr.id_entidad
                                 INNER JOIN mdt_pagoservicios.mdt_rubro_pagado rp ON rp.secuencia_pago = tr.secuencia_pago
                                 INNER JOIN coopcrea.capta_transacciones_tn    mov ON mov.codigo_movimiento = tr.codigo_movimiento
                             WHERE
                                     tr.id_entidad = pn_entidad
                                 AND tr.estado IN ( 'G', 'N' )
                                 AND tr.codigo_socio = pn_codigo_socio
                                 AND tr.codigo_empresa = pn_codigo_empresa
                                 AND trunc(tr.fecha_registro) BETWEEN to_date(pv_finicio, 'dd/mm/yyyy') AND to_date(pv_ffinal, 'dd/mm/yyyy')
                                 AND rp.descripcion = pv_filtro_servicio
                             ORDER BY
                                 tr.secuencia_entidad;

        ELSE
            OPEN c_datos FOR SELECT
                                 tr.tipo_id,
                                 tr.codigo_socio,
                                 tr.id_contribuyente,
                                 tr.nombre_contribuyente,
                                 tr.es_socio,
                                 tr.porcentaje_iva,
                                 tr.total_rubros,
                                 tr.comision,
                                 tr.total_pagar,
                                 tr.codigo_movimiento,
                                 tr.nombre_maquina,
                                 tr.plataforma,
                                 decode(tr.plataforma, 'W', 'CREA VIRTUAL', 'M', 'CREA MOVIL',
                                        'V', 'VENTANILLA') AS canal,
                                 tr.fecha_registro         AS fecha_pago,
                                 tr.telefono,
                                 tr.e_mail,
                                 tr.secuencia_entidad,
                                 tr.id_propietario,
                                 tr.nombre_propietario,
                                 rp.referencia,
                                 e.nombre_entidad          entidad,
                                 e.nombre_entidad
                                 || '/'
                                 || tr.id_propietario
                                 || '/'
                                 || rp.referencia          AS codigo_cliente_pago,
                                 mov.cuen_numero_cuenta    AS ctadebito,
                                 'Pago Servicios'          AS transaccion,
                                 rp.descripcion            AS detalle_pago
                             FROM
                                      mdt_pagoservicios.mdt_transa_recaudacion tr
                                 INNER JOIN mdt_pagoservicios.mdt_srp_entidad  e ON e.id_entidad = tr.id_entidad
                                 INNER JOIN mdt_pagoservicios.mdt_rubro_pagado rp ON rp.secuencia_pago = tr.secuencia_pago
                                 INNER JOIN coopcrea.capta_transacciones_tn    mov ON mov.codigo_movimiento = tr.codigo_movimiento
                             WHERE
                                     tr.id_entidad = pn_entidad
                                 AND tr.estado IN ( 'G', 'N' )
                                 AND tr.codigo_socio = pn_codigo_socio
                                 AND tr.codigo_empresa = pn_codigo_empresa
                                 AND trunc(tr.fecha_registro) BETWEEN to_date(pv_finicio, 'dd/mm/yyyy') AND to_date(pv_ffinal, 'dd/mm/yyyy')
                             ORDER BY
                                 tr.secuencia_entidad;

        END IF;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de los Pagos del Socio. ' || sqlerrm;
    END p_consulta_pagos_socio;
    
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_transferencias_socio (
        pn_codigo_socio IN NUMBER,
        pv_finicio      IN VARCHAR2,
        pv_ffinal       IN VARCHAR2,
        c_datos         OUT ref_cursor,
        pv_error        OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             (
                                 SELECT
                                     tr.tipo_transferencia,
                                     tr.cuenumerocuentaorigen         AS cta_origen,
                                     tr.cuenumerocuentadestino        AS cta_destino,
                                     tr.tranfecha                     AS ftransaccion,
                                     tr.tranplataforma                AS plataforma,
                                     tr.trandispositivo               AS dispositivo,
                                     tr.tranobservaciones             AS concepto,
                                     tr.tranvalor                     AS valor,
                                     tr.codigo_movimiento             AS movimiento,
                                     tr.clicodigocore                 AS codigo_socio,
                                     tr.cliidentificacionorigen       AS cedula_origen,
                                     f_nombre_socio(tr.clicodigocore) AS nombre_origen,
                                     tr.cliidentificaciondestino      AS cedula_destino,
                                     tr.clinombrecompletodestin       AS nombre_destino,
                                     CASE
                                         WHEN tr.tipo_transferencia = 'TransferenciaInterna' THEN
                                             'COOPERATIVA CREA'
                                         ELSE
                                             (
                                                 SELECT
                                                     upper(nombre)
                                                 FROM
                                                     mdt_pagoservicios.mdt_pd_entidad
                                                 WHERE
                                                         ent = tr.codigoinsfinanciera
                                                     AND ROWNUM < 2
                                             )
                                     END                              entidad
                                 FROM
                                     capta_tramas_transfer_in_out tr
                                 WHERE
                                     tr.tipo_transferencia IN ( 'TransferenciaInterna', 'TransferenciaPD' )
                                     AND tr.clicodigocore = pn_codigo_socio
                                     AND trunc(tr.tranfecha) BETWEEN to_date(pv_finicio, 'dd/MM/yyyy') AND to_date(pv_ffinal, 'dd/MM/yyyy')
                                 UNION ALL
                                 SELECT
                                     tr.tipo_transferencia,
                                     tr.cuenumerocuentaorigen         AS cta_origen,
                                     catt.codigo_banco                AS cta_destino,
                                     tr.tranfecha                     AS ftransaccion,
                                     tr.tranplataforma                AS plataforma,
                                     tr.trandispositivo               AS dispositivo,
                                     tr.tranobservaciones             AS concepto,
                                     tr.tranvalor                     AS valor,
                                     tr.codigo_movimiento             AS movimiento,
                                     tr.clicodigocore                 AS codigo_socio,
                                     tr.cliidentificacionorigen       AS cedula_origen,
                                     f_nombre_socio(tr.clicodigocore) AS nombre_origen,
                                     tr.cliidentificaciondestino      AS cedula_destino,
                                     tr.clinombrecompletodestin       AS nombre_destino,
                                     (
                                         SELECT
                                             nombre_financiera
                                         FROM
                                             capta_spi_t6_inst_financiera
                                         WHERE
                                             cta_corriente = catt.cuenta_dep
                                     )                                AS entidad
                                 FROM
                                     capta_tramas_transfer_in_out tr,
                                     capta_transacciones_transf   catt
                                 WHERE
                                     tr.tipo_transferencia IN ( 'TransferenciaSPI' )
                                     AND tr.codigo_movimiento = catt.codigo_movimiento
                                     AND tr.clicodigocore = pn_codigo_socio
                                     AND trunc(tr.tranfecha) BETWEEN to_date(pv_finicio, 'dd/MM/yyyy') AND to_date(pv_ffinal, 'dd/MM/yyyy')
                             ) a
                         ORDER BY
                             a.ftransaccion DESC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Tramsferencias del Socio. ' || sqlerrm;
    END p_consulta_transferencias_socio;

  
 --===========================================================================
 --===========================================================================    
    PROCEDURE p_consulta_pagos_facilito (
        pv_id_producto    IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             sad.codigo_socio         AS codigo_socio,
                             s.mcli_numero_id         AS id_contribuyente,
                             s.mcli_apellido_pat
                             || ' '
                             || s.mcli_apellido_mat
                             || ' '
                             || s.mcli_nombres        AS nombre_contribuyente,
                             stfr.cedularuc           AS id_titular,
                             stf.nombres              AS nombre_titular,
                             'SI'                     AS es_socio,
                             stf.valor_pagado         AS total_rubros,
                             stf.valor_subtotal       AS comision,
                             stf.valor_total          AS total_pagar,
                             sad.codigo_movimiento    AS codigo_movimiento,
                             sad.id_dispositivo       AS nombre_maquina,
                             sad.plataforma           AS plataforma,
                             decode(sad.plataforma, 'WEB', 'CREA VIRTUAL', 'ANDROID', 'CREA MOVIL',
                                    'APP', 'CREA MOVIL', 'IOS', 'CREA MOVIL', 'VENTANILLA',
                                    'VENTANILLA')     AS canal,
                             stf.fecha_ingreso        AS fecha_pago,
                             stf.secuencia_adquirente AS secuencia_entidad,
                             stf.referencia           AS referencia,
                             prod.nombre_producto     AS entidad,
                             prod.codigo_producto     AS codigiproducto,
                             tran.movi_observac       AS detalle_pago,
                             tran.cuen_numero_cuenta  AS cuen_numero_cuenta,
                             stf.xml_data             AS data_xml
                         FROM
                                  serv_tramas_facilito stf
                             INNER JOIN sifv_audi_transa_web_app sad ON stf.codigo_movimiento = sad.codigo_movimiento
                             INNER JOIN serv_productos           prod ON prod.id_producto = pv_id_producto
                             INNER JOIN capta_transacciones_tn   tran ON tran.codigo_movimiento = sad.codigo_movimiento
                             INNER JOIN serv_tramas_facilito_ret stfr ON stfr.secuencia_adquirente = stf.secuencia_adquirente
                             INNER JOIN coopcrea.socios          s ON s.codigo_socio = sad.codigo_socio
                         WHERE
                                 stf.codigo_producto = prod.codigo_producto
                             AND stf.codigo_transaccion = prod.tipo_trx_pago
                             AND sad.codigo_socio = pn_codigo_socio
                             AND sad.codigo_movimiento <> 0
                             AND prod.estado_producto = 'A'
                             AND stf.tipo_trama = 'P'
                             AND stf.estado_trama = 'A'
                             AND stf.codigo_empresa = pn_codigo_empresa
                             AND trunc(stf.fecha_ingreso) BETWEEN to_date(pv_finicio, 'dd/MM/yyyy') AND to_date(pv_ffinal, 'dd/MM/yyyy')
                         ORDER BY
                             stf.fecha_ingreso DESC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de pagos facilito del Socio. ' || sqlerrm;
    END p_consulta_pagos_facilito;
    
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_mcuenca_emov (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        pn_entidad        IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        ---MUNICIPIO CUENCA
        IF pn_entidad = 1000 THEN
            OPEN c_datos FOR SELECT
                                 mtr.secuencia_pago,
                                 mtr.codigo_socio,
                                 s.mcli_numero_id          AS id_contribuyente,
                                 s.mcli_apellido_pat
                                 || ' '
                                 || s.mcli_apellido_mat
                                 || ' '
                                 || s.mcli_nombres         AS nombre_contribuyente,
                                 mtr.id_contribuyente      AS id_titular,
                                 mtr.nombre_contribuyente  AS nombre_titular,
                                 mtr.porcentaje_iva        AS iva,
                                 mtr.total_rubros,
                                 mtr.comision,
                                 mtr.total_pagar,
                                 ctn.codigo_movimiento,
                                 mtr.nombre_maquina,
                                 mtr.plataforma,
                                 decode(mtr.plataforma, 'W', 'CREA VIRTUAL', 'A', 'CREA MOVIL',
                                        'V', 'VENTANILLA') AS canal,
                                 trunc(mtr.fecha_registro) AS fecha_pago,
                                 mtr.telefono,
                                 mtr.e_mail,
                                 'MCUENCA/'
                                 || decode(mtr.tipo_id, 'C', 'CEDULA', 'R', 'RUC')
                                 || '/'
                                 || mtr.id_contribuyente   AS codigo_cliente_pago,
                                 ctn.cuen_numero_cuenta    AS ctadebito,
                                 'Pago Servicios'          AS transaccion,
                                 ctn.movi_observac         AS detalle_pago,
                                 mtr.id_contribuyente      AS referencia,
                                 mtr.autorizacion
                             FROM
                                      coopcrea.mcue_transa_recaudacion mtr
                                 INNER JOIN coopcrea.capta_transacciones_tn ctn ON ctn.codigo_movimiento = mtr.codigo_movimiento
                                 INNER JOIN coopcrea.socios                 s ON s.codigo_socio = mtr.codigo_socio
                                                                 AND s.codigo_empresa = pn_codigo_empresa
                             WHERE
                                 mtr.estado IN ( 'G', 'N' )
                                 AND mtr.codigo_socio = pn_codigo_socio
                                 AND mtr.codigo_empresa = pn_codigo_empresa
                                 AND trunc(mtr.fecha_registro) BETWEEN to_date(pv_finicio, 'dd/mm/yyyy') AND to_date(pv_ffinal, 'dd/mm/yyyy');

        END IF;
    
        ---EMOV CUENCA
        IF pn_entidad = 1001 THEN
            OPEN c_datos FOR SELECT
                                 etr.secuencia_pago,
                                 etr.codigo_socio,
                                 s.mcli_numero_id          AS id_contribuyente,
                                 s.mcli_apellido_pat
                                 || ' '
                                 || s.mcli_apellido_mat
                                 || ' '
                                 || s.mcli_nombres         AS nombre_contribuyente,
                                 etr.identificacion        AS id_titular,
                                 etr.nombres
                                 || ' '
                                 || etr.apellidos          AS nombre_titular,
                                 0                         AS iva,
                                 etr.total_rubros,
                                 etr.comision,
                                 etr.total_pagar,
                                 etr.codigo_movimiento,
                                 etr.nombre_maquina,
                                 etr.plataforma,
                                 decode(etr.plataforma, 'W', 'CREA VIRTUAL', 'A', 'CREA MOVIL',
                                        'V', 'VENTANILLA') AS canal,
                                 trunc(etr.fecha_registro) AS fecha_pago,
                                 etr.telefono,
                                 etr.e_mail,
                                 'EMOV/'
                                 || etr.identificacion
                                 || '/'
                                 || upper(etr.referencia)  AS codigo_cliente_pago,
                                 ctn.cuen_numero_cuenta    AS ctadebito,
                                 'Pago Servicios'          AS transaccion,
                                 upper(ctn.movi_observac)  AS detalle_pago,
                                 upper(etr.referencia)     AS referencia
                             FROM
                                      coopcrea.emov_transa_recaudacion etr
                                 INNER JOIN coopcrea.capta_transacciones_tn ctn ON ctn.codigo_movimiento = etr.codigo_movimiento
                                 INNER JOIN coopcrea.socios                 s ON s.codigo_socio = etr.codigo_socio
                                                                 AND s.codigo_empresa = pn_codigo_empresa
                             WHERE
                                 etr.estado IN ( 'G', 'N' )
                                 AND etr.codigo_socio = pn_codigo_socio
                                 AND etr.codigo_empresa = pn_codigo_empresa
                                 AND trunc(etr.fecha_registro) BETWEEN to_date(pv_finicio, 'dd/mm/yyyy') AND to_date(pv_ffinal, 'dd/mm/yyyy');

        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de pagos MCUENCA/EMOV. ' || sqlerrm;
    END p_consulta_pagos_mcuenca_emov;

    
    --===========================================================================
  	--===========================================================================    
    PROCEDURE p_consulta_pagos_centro_sur (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             cpt.tipo_identificacion                                 AS tipo_id,
                             cpt.codigo_socio                                        AS codigo_socio,
                             s.mcli_numero_id                                        AS id_contribuyente,
                             s.mcli_apellido_pat
                             || ' '
                             || s.mcli_apellido_mat
                             || ' '
                             || s.mcli_nombres                                       AS nombre_contribuyente,
                             cpt.id_beneficiario                                     AS id_titular,
                             cpt.nombres_beneficiario                                AS nombre_titular,
                             cpt.socio                                               AS es_socio,
                             trn.valor_recaudacion                                   AS total_rubros,
                             trn.valor_comision                                      AS comision,
                             cpt.valor                                               AS total_pagar,
                             cpt.codigo_movimiento                                   AS codigo_movimiento,
                             ctr.codigo_maquina                                      AS nombre_maquina,
                             cpt.item_text                                           AS plataforma,
                             decode(cpt.item_text, 'WEB', 'CREA VIRTUAL', 'ANDROID', 'CREA MOVIL',
                                    'IOS', 'CREA MOVIL', 'VENTANILLA', 'VENTANILLA') AS canal,
                             cpt.fecha                                               AS fecha_pago,
                             cpt.telefono_beneficiario                               AS telefono,
                             cpt.email_beneficiario                                  AS e_mail,
                             cpt.codigo_transaccion_ip                               AS secuencia_entidad,
                             cpt.codigo_contrato                                     AS referencia,
                             'CENTRO SUR'                                            AS entidad,
                             cpt.observaciones                                       AS detalle_pago,
                             cpt.codigo_cliente                                      AS codigo_cliente,
                             ctr.cuen_numero_cuenta                                  AS cuen_numero_cuenta
                         FROM
                                  coopcrea.capta_transa_recauda_pub cpt
                             INNER JOIN coopcrea.capta_srp_det_pago_recaudacion det ON cpt.codigo_movimiento = det.codigo_movimiento
                             INNER JOIN coopcrea.capta_srp_transacciones        trn ON cpt.codigo_movimiento = trn.codigo_movimiento
                             INNER JOIN coopcrea.capta_transacciones_tn         ctr ON ctr.codigo_movimiento = cpt.codigo_movimiento
                             INNER JOIN coopcrea.socios                         s ON s.codigo_socio = cpt.codigo_socio
                         WHERE
                                 cpt.codigo_socio = pn_codigo_socio
                             AND cpt.estado = 'G'
                             AND trn.codigo_empresa = pn_codigo_empresa
                             AND trunc(cpt.fecha) BETWEEN to_date(pv_finicio, 'dd/MM/yyyy') AND to_date(pv_ffinal, 'dd/MM/yyyy')
                         ORDER BY
                             cpt.fecha DESC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de pagos centros sur. ' || sqlerrm;
    END p_consulta_pagos_centro_sur;
   
   
    --===========================================================================
    --===========================================================================    
    PROCEDURE p_consulta_pagos_agua_banios (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             btn.tipo_id_beneficiario    AS tipo_id,
                             btn.codigo_socio            AS codigo_socio,
                             s.mcli_numero_id            AS id_contribuyente,
                             s.mcli_apellido_pat
                             || ' '
                             || s.mcli_apellido_mat
                             || ' '
                             || s.mcli_nombres           AS nombre_contribuyente,
                             btn.id_beneficiario         AS id_titular,
                             btn.nombre_beneficiario     AS nombre_titular,
                             btn.es_socio                AS es_socio,
                             btn.total_rubros            AS total_rubros,
                             btn.comision                AS comision,
                             btn.total_pagado            AS total_pagar,
                             btn.codigo_movimiento       AS codigo_movimiento,
                             ctr.codigo_maquina          AS nombre_maquina,
                             btn.plataforma              AS plataforma,
                             decode(btn.plataforma, 'W', 'CREA VIRTUAL', 'M', 'CREA MOVIL',
                                    'V', 'VENTANILLA')   AS canal,
                             btn.fecha_registro          AS fecha_pago,
                             btn.telefono                AS telefono,
                             btn.e_mail                  AS e_mail,
                             btn.secuencia_pago          AS secuencia_entidad,
                             btn.codcentro               AS referencia,
                             'JUNTA ADM. DE AGUA BAÑOS' AS entidad,
                             btn.direccion_beneficiario  AS detalle_pago,
                             ctr.movi_numero_comprob     AS codigo_cliente,
                             ctr.cuen_numero_cuenta      AS cuen_numero_cuenta
                         FROM
                                  coopcrea.banios_transa_recaudacion btn
                             INNER JOIN coopcrea.capta_transacciones_tn ctr ON ctr.codigo_movimiento = btn.codigo_movimiento
                             INNER JOIN coopcrea.socios                 s ON s.codigo_socio = btn.codigo_socio
                         WHERE
                                 btn.codigo_socio = pn_codigo_socio
                             AND btn.codigo_empresa = pn_codigo_empresa
                             AND trunc(btn.fecha_registro) BETWEEN to_date(pv_finicio, 'dd/MM/yyyy') AND to_date(pv_ffinal, 'dd/MM/yyyy');

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de pagos JUNTA ADM. DE AGUA BAÑOS. ' || sqlerrm;
    END p_consulta_pagos_agua_banios;


      /*************  Generar comprobantes PDF  ***************/

    --===========================================================================
    --===========================================================================    
    PROCEDURE p_consulta_transferencias_interna (
        pn_codigo_socio      IN NUMBER,
        pn_codigo_movimiento IN NUMBER,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
	)
    IS
    BEGIN
        OPEN c_datos FOR SELECT
            SELECT
                tr.tipo_transferencia,
                tr.cuenumerocuentaorigen         AS cta_origen,
                tr.cuenumerocuentadestino        AS cta_destino,
                tr.tranfecha                     AS ftransaccion,
                tr.tranplataforma                AS plataforma,
                tr.trandispositivo               AS dispositivo,
                tr.tranobservaciones             AS observaciones,
                tr.tranvalor                     AS valor,
                tr.codigo_movimiento             AS movimiento,
                tr.clicodigocore                 AS codigo_socio,
                tr.cliidentificacionorigen       AS cedula_origen,
                f_nombre_socio(tr.clicodigocore) AS nombre_origen,
                tr.cliidentificaciondestino      AS cedula_destino,
                tr.clinombrecompletodestin       AS nombre_destino,
                CASE WHEN tr.tipo_transferencia = 'TransferenciaInterna' THEN 'COOPERATIVA CREA'  
                ELSE   (select upper(nombre) from MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD WHERE ent=tr.codigoinsfinanciera AND rownum < 2 ) END  entidad
            FROM
                capta_tramas_transfer_in_out tr
            WHERE
                tr.tipo_transferencia IN ( 'TransferenciaInterna' )
                AND tr.clicodigocore = pn_codigo_socio
                AND tr.codigo_movimiento = pn_codigo_movimiento;
         EXCEPTION
      WHEN OTHERS THEN
            pv_error := 'Error al obtener el comprobante de Transferencia Interna. ' || sqlerrm;
    END p_consulta_transferencias_interna;

END pk_reimpresion_comprobantes;