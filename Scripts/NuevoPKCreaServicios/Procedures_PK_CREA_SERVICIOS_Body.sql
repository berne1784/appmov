CREATE OR REPLACE PACKAGE BODY COOPCREA.pk_crea_servicios IS
-- Package body

  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 13-01-2023
  -- Purpose : CONTIENE TODO LO REFERENTE A CREA VIRTUAL Y APP
  
  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_estado_economico (
        pn_codigo_empresa     IN NUMBER,
        pn_codigo_socio       IN NUMBER,
        pn_cod_suc_pertenece  OUT NUMBER,
        pv_nom_suc_pertenece  OUT VARCHAR,
        pn_cod_age_pertenece  OUT NUMBER,
        pv_nom_age_pertenece  OUT VARCHAR,
        pv_numero_id          OUT VARCHAR,
        pv_cambia_sucursal    OUT VARCHAR,
        pv_mensaje_cambio_suc OUT VARCHAR,
        pv_nombre_socio       OUT VARCHAR,
        c_cuentas             OUT ref_cursor,
        c_creditos            OUT ref_cursor,
        c_inversiones         OUT ref_cursor,
        c_ahorro_movil        OUT ref_cursor,
        c_garantias           OUT ref_cursor,
        c_tarjetascredito     OUT ref_cursor,
        pv_mensajeria         OUT VARCHAR2
    ) IS

        lv_cedula               VARCHAR2(30) := NULL;
        lv_mensajeria           VARCHAR2(1000) := NULL;
        lv_mensajeria1          VARCHAR2(1000) := NULL;
        ln_num_cred_vigentes    NUMBER := 0;
        ln_num_polizas          NUMBER := 0;
        lv_error                VARCHAR2(200) := NULL;
        lv_continua             VARCHAR2(1) := NULL;
        ln_cod_socio_representa NUMBER := 0;
        lv_id_numero_tarjeta    VARCHAR2(50) := NULL;
        ln_datos_captec         NUMBER := 0;
    BEGIN
        pv_cambia_sucursal := 'S';
        pv_mensaje_cambio_suc := 'No se puede cambiar de Sucursal al Socio por los siguientes motivos:';

    --OBTIENE DATOS GENERALES DEL SOCIOS
        BEGIN
            SELECT
                mcli_numero_id,
                socios.codigo_sucursal,
                socios.codigo_agencia,
                (
                    SELECT
                        descripcion
                    FROM
                        sifv_sucursales
                    WHERE
                        codigo_sucursal = socios.codigo_sucursal
                )   nom_sucursal,
                (
                    SELECT
                        descripcion
                    FROM
                        sifv_agencias
                    WHERE
                            codigo_sucursal = socios.codigo_sucursal
                        AND codigo_agencia = socios.codigo_agencia
                )   nom_agencia,
                CASE
                    WHEN sing_tipopersona = 1 THEN
                        mcli_apellido_pat
                        || ' '
                        || mcli_apellido_mat
                        || ' '
                        || mcli_nombres
                    ELSE
                        mcli_razon_social
                END nombres_socios
            INTO
                lv_cedula,
                pn_cod_suc_pertenece,
                pn_cod_age_pertenece,
                pv_nom_suc_pertenece,
                pv_nom_age_pertenece,
                pv_nombre_socio
            FROM
                socios
            WHERE
                    codigo_socio = pn_codigo_socio
                AND codigo_empresa = pn_codigo_empresa;

        EXCEPTION
            WHEN no_data_found THEN
                NULL;
        END;

        pv_numero_id := lv_cedula;

    --verfica si es representante de algun menor de edad 
        BEGIN
            SELECT
                codigo_socio
            INTO ln_cod_socio_representa
            FROM
                socios_solisoc_pers_natural
            WHERE
                sing_cedula_representante = lv_cedula;

        EXCEPTION
            WHEN OTHERS THEN
                ln_cod_socio_representa := 0;
        END;

        --Obtiene las cuentas del Socio y las del menor de edad en caso ser Representante Legal
        OPEN c_cuentas FOR SELECT
                              *
                          FROM
                              (
                                  SELECT
                                      1   orden,
                                      c.codigo_socio,
                                      c.codigo_estado,
                                      (
                                          SELECT
                                              descripcion
                                          FROM
                                              capta_tipos_estados_cuentas
                                          WHERE
                                              codigo_estado = c.codigo_estado
                                      )   estado,
                                      CASE
                                          WHEN cod_menor_edad IS NOT NULL
                                               AND cod_menor_edad > 0 THEN 
                                              p.descripcion
                                              || ' :'
                                              || (
                                                  SELECT
                                                      coopcrea.f_nombre_socio(ss.codigo_socio)
                                                  FROM
                                                      socios ss
                                                  WHERE
                                                      ss.codigo_socio = c.cod_menor_edad
                                              )
                                          ELSE
                                              p.descripcion
                                      END descripcion,--se modifica en el caso de menores de edad para el proceso actual Lili 09-03-2020
                                      m.descripcion_moneda,
                                      c.cuen_numero_cuenta,
                                      c.cuen_saldo_total,
                                      c.cuen_saldo_disp,
                                      c.cuen_saldo_bloqueado,
                                      p.codigo_producto,
                                      p.codigo_moneda,
                                      p.color
                                  FROM
                                      capta_cuentas_socios c,
                                      conf_monedas         m,
                                      conf_productos       p
                                  WHERE
                                          c.codigo_socio = pn_codigo_socio
                                      AND c.codigo_empresa = pn_codigo_empresa
                                      AND c.codigo_estado NOT IN ( 2 ) --solo no muestra las cerradas
                                      AND c.codigo_act_financiera = 1
                                      AND c.codigo_producto = p.codigo_producto
                                      AND c.codigo_moneda = p.codigo_moneda
                                      AND c.codigo_act_financiera = p.codigo_act_financiera
                                      AND c.codigo_empresa = p.codigo_empresa
                                      AND c.codigo_moneda = m.codigo_moneda
                                      AND c.codigo_empresa = m.codigo_empresa
                                      AND c.codigo_producto
                                          || c.codigo_tipo_cli
                                          || c.codigo_moneda
                                          || c.codigo_empresa NOT IN (
                                          SELECT
                                              codigo_producto
                                              || codigo_tipo_cli
                                              || codigo_moneda
                                              || codigo_empresa
                                          FROM
                                              capta_prod_no_muestra_web
                                      )
                                  -- aqui saca los datos de las cuentas a quien representa el socio
                                  UNION 
                                  SELECT
                                      2 orden,
                                      c.codigo_socio,
                                      c.codigo_estado,
                                      ( SELECT descripcion
                                          FROM capta_tipos_estados_cuentas
                                          WHERE codigo_estado = c.codigo_estado
                                      ) estado,
                                      p.descripcion || ' ' || f_nombre_socio(c.codigo_socio) descripcion,
                                      m.descripcion_moneda,
                                      c.cuen_numero_cuenta,
                                      c.cuen_saldo_total,
                                      c.cuen_saldo_disp,
                                      c.cuen_saldo_bloqueado,
                                      p.codigo_producto,
                                      p.codigo_moneda,
                                      p.color
                                  FROM
                                      capta_cuentas_socios c,
                                      conf_monedas         m,
                                      conf_productos       p
                                  WHERE
                                      c.codigo_socio IN (
                                          SELECT
                                              codigo_socio
                                          FROM
                                              socios_solisoc_pers_natural
                                          WHERE
                                              sing_cedula_representante = lv_cedula
                                      )
                                      AND c.codigo_empresa = pn_codigo_empresa
                                      AND c.codigo_estado NOT IN ( 2 ) --solo no muestra las cerradas
                                      AND c.codigo_act_financiera = 1
                                      AND c.codigo_producto = p.codigo_producto
                                      AND c.codigo_moneda = p.codigo_moneda
                                      AND c.codigo_act_financiera = p.codigo_act_financiera
                                      AND c.codigo_empresa = p.codigo_empresa
                                      AND c.codigo_moneda = m.codigo_moneda
                                      AND c.codigo_empresa = m.codigo_empresa
                                      AND c.codigo_producto
                                          || c.codigo_tipo_cli
                                          || c.codigo_moneda
                                          || c.codigo_empresa NOT IN (
                                          SELECT
                                              codigo_producto
                                              || codigo_tipo_cli
                                              || codigo_moneda
                                              || codigo_empresa
                                          FROM
                                              capta_prod_no_muestra_web
                                      )
                                      and c.cod_menor_edad<>0 and c.tipo_cuenta = 'RP'
                                      
                                      -- proceso para listar cuentas de fondo smart para menores de edad 20/07/2023 dlima
                                     UNION    
	                                  SELECT
	                                      3 orden,
	                                      c.codigo_socio,
	                                      c.codigo_estado,
	                                      ( SELECT descripcion
	                                          FROM capta_tipos_estados_cuentas
	                                          WHERE codigo_estado = c.codigo_estado
	                                      ) estado,
	                                      p.descripcion || ' ' || f_nombre_socio(c.codigo_socio) descripcion,
	                                      m.descripcion_moneda,
	                                      c.cuen_numero_cuenta,
	                                      c.cuen_saldo_total,
	                                      c.cuen_saldo_disp,
	                                      c.cuen_saldo_bloqueado,
	                                      p.codigo_producto,
	                                      p.codigo_moneda,
	                                      p.color
	                                  FROM
	                                      capta_cuentas_socios c,
	                                      conf_monedas         m,
	                                      conf_productos       p
	                                  WHERE
	                                      c.codigo_socio IN (
			                                      	SELECT
				                                      c.codigo_socio
				                                  	FROM
				                                      capta_cuentas_socios c,
				                                      conf_monedas         m,
				                                      conf_productos       p
				                                 	WHERE
				                                      c.codigo_socio IN (
			                                              SELECT codigo_socio
				                                          	FROM socios_solisoc_pers_natural
						                                  WHERE sing_cedula_representante = lv_cedula
							                        )
				                                    AND c.codigo_empresa = 1
				                                    AND c.codigo_estado NOT IN ( 2 ) --solo no muestra las cerradas
				                                    AND c.codigo_act_financiera = 1
				                                    AND c.codigo_producto = p.codigo_producto
				                                    AND c.codigo_moneda = p.codigo_moneda
				                                    AND c.codigo_act_financiera = p.codigo_act_financiera
				                                    AND c.codigo_empresa = p.codigo_empresa
				                                    AND c.codigo_moneda = m.codigo_moneda
				                                    AND c.codigo_empresa = m.codigo_empresa
				                                    AND c.codigo_producto || c.codigo_tipo_cli || c.codigo_moneda || c.codigo_empresa NOT IN (
				                                          SELECT codigo_producto || codigo_tipo_cli || codigo_moneda || codigo_empresa
				                                          FROM capta_prod_no_muestra_web
				                                    ) and c.cod_menor_edad<>0 and c.tipo_cuenta = 'RP'
	                                      )
	                                      AND c.codigo_empresa = pn_codigo_empresa
	                                      AND c.codigo_estado NOT IN ( 2 ) --solo no muestra las cerradas
	                                      AND c.codigo_act_financiera = 1
	                                      AND c.codigo_producto = p.codigo_producto
	                                      AND c.codigo_moneda = p.codigo_moneda
	                                      AND c.codigo_act_financiera = p.codigo_act_financiera
	                                      AND c.codigo_empresa = p.codigo_empresa
	                                      AND c.codigo_moneda = m.codigo_moneda
	                                      AND c.codigo_empresa = m.codigo_empresa
	                                      AND c.codigo_producto
	                                          || c.codigo_tipo_cli
	                                          || c.codigo_moneda
	                                          || c.codigo_empresa NOT IN (
	                                          SELECT
	                                              codigo_producto
	                                              || codigo_tipo_cli
	                                              || codigo_moneda
	                                              || codigo_empresa
	                                          FROM
	                                              capta_prod_no_muestra_web
	                                      )
	                                      and c.CODIGO_PRODUCTO = 14
                              ) tab
                          ORDER BY
                              orden,
                              codigo_producto,
                              cuen_numero_cuenta;
   
        --=====================================================================================
        OPEN c_creditos FOR SELECT
                               c.codigo_producto,
                               p.descripcion,
                               m.codigo_moneda,
                               m.descripcion_moneda,
                               numero_credito,
                               c.fecha_credito,
                               c.monto_real,
                               c.capital_porpag,
                               (
                                   SELECT
                                       nvl(SUM(diasmoracal), 0) dmoras
                                   FROM
                                       cred_tabla_amortiza_variable
                                   WHERE
                                           numero_credito = c.numero_credito
                                       AND diasmoracal > 0
                                       AND estadocal <> 'R'
                               )             tot_dias_mora,
                               estado_cred,
                               CASE
                                   WHEN estado_cred = 'L' THEN
                                       'VIGENTE'
                                       || '('
                                       || estado_cred
                                       || ')'
                                   ELSE
                                       'CANCELADO'
                                       || '('
                                       || estado_cred
                                       || ')'
                               END           desc_estadocred,
                               s.codigo_sucursal,
                               s.descripcion descripcion_suc,
                               c.num_cuotas,
                               c.tasa_interes,
                               c.judicial,
                               c.costo_judicial,
                               c.notificaciones,
                               (
                                   SELECT
                                       round(nvl(SUM(gestion_cobro), 0), 2)
                                   FROM
                                       cred_tabla_amortiza_variable v
                                   WHERE
                                           v.numero_credito = c.numero_credito
                                       AND estadocal = 'P'
                               )             gestion_cobro,
                               (
                                   SELECT
                                       MIN(fecfincal)
                                   FROM
                                       cred_tabla_amortiza_variable v
                                   WHERE
                                           estadocal = 'P'
                                       AND v.numero_credito = c.numero_credito
                               )             fecha_primera_cuota,
                               (
                                   SELECT
                                       nvl(MAX(diasmoracal), 0)
                                   FROM
                                       cred_tabla_amortiza_variable v
                                   WHERE
                                           estadocal = 'P'
                                       AND v.numero_credito = c.numero_credito
                               )             dias_mora,
                               (
                                   SELECT
                                       round(nvl(SUM(moracal), 0), 2)
                                   FROM
                                       cred_tabla_amortiza_variable v
                                   WHERE
                                           v.numero_credito = c.numero_credito
                                       AND estadocal = 'P'
                               )             mora,
                               (
                                   SELECT
                                       MIN(ordencal)
                                   FROM
                                       cred_tabla_amortiza_variable
                                   WHERE
                                           numero_credito = c.numero_credito
                                       AND estadocal = 'P'
                               )             prim_cuota_pendiente,
--
                               (
                                   SELECT
                                       round(nvl(capitalcal, 0), 2) + round(nvl(interescal, 0), 2) + round(nvl(moracal, 0), 2) + round(
                                       nvl(rubroscal, 0), 2) + round(nvl(gestion_cobro, 0), 2) + round(nvl(c.notificaciones, 0), 2) +
                                       round(nvl(c.costo_judicial, 0), 2) + round(nvl(c.gestion_cobro, 0), 2) + round(nvl(interes_1, 0),
                                       2) valor_cuota
                                   FROM
                                       cred_tabla_amortiza_variable
                                   WHERE
                                           numero_credito = c.numero_credito
                                       AND codigo_empresa = c.codigo_empresa
                                       AND estadocal = 'P'
                                       AND ordencal = (
                                           SELECT
                                               MIN(ordencal)
                                           FROM
                                               cred_tabla_amortiza_variable
                                           WHERE
                                                   numero_credito = c.numero_credito
                                               AND estadocal = 'P'
                                       )
                               )             total_primera_cuota    
-- 
                           FROM
                               cred_creditos   c,
                               conf_monedas    m,
                               conf_productos  p,
                               sifv_sucursales s
                           WHERE
                                   c.codigo_socio = pn_codigo_socio
                               AND c.estado_cred IN ( 'L' )
                               AND c.codigo_empresa = pn_codigo_empresa
                               AND c.codigo_act_financiera = 2
                               AND c.codigo_producto = p.codigo_producto
                               AND c.codigo_moneda = p.codigo_moneda
                               AND c.codigo_act_financiera = p.codigo_act_financiera
                               AND c.codigo_empresa = p.codigo_empresa
                               AND c.codigo_moneda = m.codigo_moneda
                               AND c.codigo_empresa = m.codigo_empresa
                               AND c.codigo_sucursal = s.codigo_sucursal
                               AND c.codigo_empresa = s.codigo_empresa
                            --ORDER  BY FECHA_CREDITO DESC;
                           UNION
                           SELECT
                               c.codigo_producto,
                               ' --SOLICITUD CREDITO EN TRAMITE-- ',
                               m.codigo_moneda,
                               m.descripcion_moneda,
                               numero_credito,
                               c.fecha_credito,
                               c.monto_real,
                               c.capital_porpag,
                               (
                                   SELECT
                                       nvl(SUM(diasmoracal), 0) dmoras
                                   FROM
                                       cred_tabla_amortiza_variable
                                   WHERE
                                           numero_credito = c.numero_credito
                                       AND diasmoracal > 0
                                       AND estadocal <> 'R'
                               )             tot_dias_mora,
                               estado_cred,
                               CASE
                                   WHEN estado_cred = 'L' THEN
                                       'VIGENTE'
                                       || '('
                                       || estado_cred
                                       || ')'
                                   ELSE
                                       'CANCELADO'
                                       || '('
                                       || estado_cred
                                       || ')'
                               END           desc_estadocred,
                               s.codigo_sucursal,
                               s.descripcion descripcion_suc,
                               c.num_cuotas,
                               NULL          tasa_interes,
                               c.judicial,
                               c.costo_judicial,
                               c.notificaciones,
                               c.gestion_cobro,
                               (
                                   SELECT
                                       MIN(fecha)
                                   FROM
                                       cred_tabla_amortiza_contratada v
                                   WHERE
                                       v.numero_credito = c.numero_credito
                               )             fecha_primera_cuota,
                               (
                                   SELECT
                                       nvl(MAX(diasmoracal), 0)
                                   FROM
                                       cred_tabla_amortiza_variable v
                                   WHERE
                                           estadocal = 'P'
                                       AND v.numero_credito = c.numero_credito
                               )             dias_mora,
                               (
                                   SELECT
                                       round(nvl(SUM(moracal), 0), 2)
                                   FROM
                                       cred_tabla_amortiza_variable v
                                   WHERE
                                           v.numero_credito = c.numero_credito
                                       AND estadocal = 'P'
                               )             mora,
                               (
                                   SELECT
                                       MIN(orden)
                                   FROM
                                       cred_tabla_amortiza_contratada
                                   WHERE
                                       numero_credito = c.numero_credito
                               )             prim_cuota_pendiente,
--
                               (
                                   SELECT
                                       total valor_cuota
                                   FROM
                                       cred_tabla_amortiza_contratada
                                   WHERE
                                           numero_credito = c.numero_credito
                                       AND codigo_empresa = c.codigo_empresa
                                       AND orden = 1
                               )             total_primera_cuota    
-- 

                           FROM
                               cred_creditos   c,
                               conf_monedas    m,
                               conf_productos  p,
                               sifv_sucursales s
                           WHERE
                                   c.codigo_socio = pn_codigo_socio
                               AND c.estado_cred IN ( 'P' )
                               AND c.codigo_empresa = pn_codigo_empresa
                               AND c.codigo_act_financiera = 2
                               AND c.codigo_producto = p.codigo_producto
                               AND c.codigo_moneda = p.codigo_moneda
                               AND c.codigo_act_financiera = p.codigo_act_financiera
                               AND c.codigo_empresa = p.codigo_empresa
                               AND c.codigo_moneda = m.codigo_moneda
                               AND c.codigo_empresa = m.codigo_empresa
                               AND c.codigo_sucursal = s.codigo_sucursal
                               AND c.codigo_empresa = s.codigo_empresa
                               AND c.codigo_producto != 61
                               AND numero_credito NOT IN (
                                   SELECT
                                       codigo_referencia
                                   FROM
                                       sifv_audi_transa_web_app
                                   WHERE
                                           codigo_socio = c.codigo_socio
                                       AND servicio = 'CAMBIO_TASA_CRED'
                               )
                           ORDER BY
                               fecha_credito DESC;    
    
        -- Numero de creditos vigentes.
        SELECT
            COUNT(*)
        INTO ln_num_cred_vigentes
        FROM
            cred_creditos cc
        WHERE
                cc.codigo_socio = pn_codigo_socio
            AND cc.estado_cred IN ( 'L' )
            AND cc.codigo_empresa = pn_codigo_empresa;
    
        --=====================================================================================
        OPEN c_inversiones FOR SELECT
                                  cd.codigo_plazo,
                                  cd.capital,
                                  cd.tasa_interes,
                                  case when ctc.fecha_venta is null then cd.interes else cd.interes-(select nvl(sum(interes_acreditado),0) from caja_registra_pago_interes where codigo_plazo=cd.codigo_plazo)  end as interes, 
                                  case when ctc.fecha_venta is null then cd.total else cd.total-(select nvl(sum(interes_acreditado),0) from caja_registra_pago_interes where codigo_plazo=cd.codigo_plazo) end as total,
                                  cd.diasplazo,
                                  cd.retencion_imp_renta,
                                  case when ctc.fecha_venta is null then cd.fecha_captacion else ctc.fecha_venta end as fecha_captacion, 
                                  cd.fecha_vencimiento,
                                  cd.codigo_sucursal,
                                  cd.estado ,
                                  (SELECT DESCRIPCION FROM CRED_PERIODICIDAD WHERE CODIGO=CD.FORMA_PAGO_INTERES)FORMA_PAGO_INTERES,
                                  'INVERSIONES' AS descripcion_prod
                              FROM capta_certificados_deposito cd
                                  left join CAPTA_TRANSFERENCIA_CERTDEP ctc on cd.codigo_plazo=ctc.codigo_plazo and cd.codigo_empresa=ctc.codigo_empresa
                                  INNER JOIN SOCIOS s ON s.codigo_socio = pn_codigo_socio
                              WHERE ((cd.codigo_socio=pn_codigo_socio and ctc.codigo_socio is null) or ctc.codigo_socio=pn_codigo_socio)
                                 AND cd.estado IN ( 'P' ,'T')
                                 AND cd.codigo_empresa = pn_codigo_empresa
                                 AND s.CODIGO_EMPRESA = pn_codigo_empresa
                           	  -- Inversiones Menor de edad      
                              UNION
                              SELECT
                                  cd.codigo_plazo,
                                  cd.capital,
                                  cd.tasa_interes,
                                  case when ctc.fecha_venta is null then cd.interes else cd.interes-(select nvl(sum(interes_acreditado),0) from caja_registra_pago_interes where codigo_plazo=cd.codigo_plazo)  end as interes, 
                                  case when ctc.fecha_venta is null then cd.total else cd.total-(select nvl(sum(interes_acreditado),0) from caja_registra_pago_interes where codigo_plazo=cd.codigo_plazo) end as total,
                                  cd.diasplazo,
                                  cd.retencion_imp_renta,
                                  case when ctc.fecha_venta is null then cd.fecha_captacion else ctc.fecha_venta end as fecha_captacion, 
                                  cd.fecha_vencimiento,
                                  cd.codigo_sucursal,
                                  cd.estado ,
                                  (SELECT DESCRIPCION FROM CRED_PERIODICIDAD WHERE CODIGO=CD.FORMA_PAGO_INTERES)FORMA_PAGO_INTERES,
                                  'INVERSIONES' ||' ' || s.MCLI_APELLIDO_PAT ||' ' || s.MCLI_APELLIDO_MAT ||' ' ||  s.MCLI_NOMBRES  AS descripcion_prod
                              FROM capta_certificados_deposito cd
                                  left join CAPTA_TRANSFERENCIA_CERTDEP ctc on cd.codigo_plazo=ctc.codigo_plazo and cd.codigo_empresa=ctc.codigo_empresa
                                  INNER JOIN ( select DISTINCT(ccs.CODIGO_SOCIO) as CODIGO_MED
								                from capta_cuentas_socios ccs
								                where ccs.COD_MENOR_EDAD = pn_codigo_socio AND ccs.tipo_cuenta = 'RP') cod 
								             ON cd.CODIGO_SOCIO = cod.CODIGO_MED
                                  INNER JOIN SOCIOS s ON s.codigo_socio = cod.CODIGO_MED
                              WHERE ((cd.codigo_socio=cod.CODIGO_MED and ctc.codigo_socio is null) or ctc.codigo_socio=cod.CODIGO_MED)
                                 AND cd.estado IN ( 'P' ,'T')
                                 AND cd.codigo_empresa = pn_codigo_empresa
                                 AND s.CODIGO_EMPRESA = pn_codigo_empresa
                                ORDER BY
                                  fecha_captacion;
                         

    --cuenta el numero de polizas que mantiene el socio
        SELECT
            COUNT(*)
        INTO ln_num_polizas
        FROM
            capta_certificados_deposito cd
        WHERE
                cd.codigo_socio = pn_codigo_socio
            AND cd.estado IN ( 'P' )
            AND cd.codigo_empresa = pn_codigo_empresa;

        IF nvl(ln_num_polizas, 0) > 0 THEN
            pv_cambia_sucursal := 'N';
            pv_mensaje_cambio_suc := pv_mensaje_cambio_suc
                                     || chr(13)
                                     || 'Mantiene '
                                     || ln_num_polizas
                                     || ' Plazos Fijos Vigentes..';

        END IF;
    
       --=====================================================================================
       -- ahorro movil.
        OPEN c_ahorro_movil FOR SELECT
            cam.codigo_ahorro_movil,
            cam.capital,
            cam.tasa_interes,
            cam.interes,
            cam.dias_plazo,
            cam.total,
            cam.valor_retencion,
            cam.fecha_captacion,
            cam.fecha_vencimiento,
            cam.codigo_sucursal,
            round(cam.capital *((cam.tasa_interes / 100) / cam.base_calculo) * cam.dias_plazo, 2) interes_por_ganar,
            s.MCLI_APELLIDO_PAT ||' ' || s.MCLI_APELLIDO_MAT ||' ' ||  s.MCLI_NOMBRES  AS nombre_socio
        FROM  capta_ahorro_movil cam
            INNER JOIN (
                select DISTINCT(ccs.CODIGO_SOCIO) as CODIGO_MED
                    from capta_cuentas_socios ccs
                where ccs.COD_MENOR_EDAD = PN_CODIGO_SOCIO 
                AND ccs.tipo_cuenta = 'RP') cod
                ON cam.codigo_socio = cod.CODIGO_MED
            INNER JOIN SOCIOS s ON
                s.codigo_socio = cod.CODIGO_MED
            WHERE cam.CODIGO_EMPRESA=PN_CODIGO_EMPRESA
            and s.CODIGO_EMPRESA=PN_CODIGO_EMPRESA
            AND cam.ESTADO IN ('P')
        UNION
        SELECT
            c.CODIGO_AHORRO_MOVIL,
            c.CAPITAL,
            c.TASA_INTERES,
            c.INTERES,
            c.DIAS_PLAZO,
            c.TOTAL,
            c.VALOR_RETENCION,
            c.FECHA_CAPTACION,
            c.FECHA_VENCIMIENTO,
            c.CODIGO_SUCURSAL,
            round(c.capital * ((c.tasa_interes/100) / c.base_calculo) * c.dias_plazo,2) interes_por_ganar,
            so.MCLI_APELLIDO_PAT ||' ' || so.MCLI_APELLIDO_MAT ||' ' ||  so.MCLI_NOMBRES  AS nombre_socio
            FROM capta_ahorro_movil c
            INNER JOIN SOCIOS so ON
                so.codigo_socio = c.CODIGO_SOCIO
            WHERE c.CODIGO_SOCIO = PN_CODIGO_SOCIO
            AND c.ESTADO IN ('P')
            AND c.CODIGO_EMPRESA = PN_CODIGO_EMPRESA
            AND so.CODIGO_EMPRESA = PN_CODIGO_EMPRESA
            ORDER BY FECHA_CAPTACION;
    
     --=====================================================================================
     -- Garantias
        OPEN c_garantias FOR SELECT
                                p.numero_credito,
                                p.fecha_credito,
                                (
                                    SELECT
                                        MAX(nombres)
                                    FROM
                                        socios_clientes_cuentas
                                    WHERE
                                            codigo_producto = 1
                                        AND codigo_socio = p.codigo_socio
                                )              deudor,
                                p.monto_real,
                                p.monto_real - (
                                    SELECT
                                        round(SUM(capitalcal), 0)
                                    FROM
                                        cred_tabla_amortiza_variable v
                                    WHERE
                                            estadocal = 'P'
                                        AND v.numero_credito = p.numero_credito
                                )              capital_pagado,
                                (
                                    SELECT
                                        round(SUM(capitalcal), 0)
                                    FROM
                                        cred_tabla_amortiza_variable v
                                    WHERE
                                            estadocal = 'P'
                                        AND v.numero_credito = p.numero_credito
                                )              saldo_capital,
                                (
                                    SELECT
                                        MIN(fecfincal)
                                    FROM
                                        cred_tabla_amortiza_variable v
                                    WHERE
                                            estadocal = 'P'
                                        AND v.numero_credito = p.numero_credito
                                )              fecha_primera_cuota,
                                (
                                    SELECT
                                        nvl(MAX(diasmoracal), 0)
                                    FROM
                                        cred_tabla_amortiza_variable v
                                    WHERE
                                            estadocal = 'P'
                                        AND v.numero_credito = p.numero_credito
                                )              dias_mora,
                                (
                                    SELECT
                                        round(nvl(SUM(moracal), 0), 2)
                                    FROM
                                        cred_tabla_amortiza_variable v
                                    WHERE
                                            estadocal = 'P'
                                        AND v.numero_credito = p.numero_credito
                                )              mora,
                                p.codigo_socio codigo_socio_deudor,
                                estado_cred,
                                (
                                    SELECT
                                        MIN(ordencal)
                                    FROM
                                        cred_tabla_amortiza_variable
                                    WHERE
                                            numero_credito = p.numero_credito
                                        AND estadocal = 'P'
                                )              prim_cuota_pendiente,
--
                                (
                                    SELECT
                                        round(nvl(capitalcal, 0), 2) + round(nvl(interescal, 0), 2) + round(nvl(moracal, 0), 2) + round(
                                        nvl(rubroscal, 0), 2) + round(nvl(p.notificaciones, 0), 2) + round(nvl(p.costo_judicial, 0), 2) +
                                        round(nvl(p.gestion_cobro, 0), 2) valor_cuota
                                    FROM
                                        cred_tabla_amortiza_variable
                                    WHERE
                                            numero_credito = p.numero_credito
                                        AND codigo_empresa = p.codigo_empresa
                                        AND estadocal = 'P'
                                        AND ordencal = (
                                            SELECT
                                                MIN(ordencal)
                                            FROM
                                                cred_tabla_amortiza_variable
                                            WHERE
                                                    numero_credito = p.numero_credito
                                                AND estadocal = 'P'
                                        )
                                )              total_primera_cuota    

--  
                            FROM
                                cred_creditos p,
                                socios        c
                            WHERE
                                numero_credito IN (
                                    SELECT DISTINCT
                                        ( numero_credito )
                                    FROM
                                        cred_garantias_fiduciarias
                                    WHERE
                                        numero_id = c.mcli_numero_id
                                )
                                AND p.estado_cred = 'L'
                                AND c.mcli_numero_id = lv_cedula
                            ORDER BY
                                numero_credito;

    --Muestra mensajes 22/12/2016 mv.
        p_muestra_mensajes(pn_codigo_empresa, pn_codigo_socio, lv_cedula, pv_mensajeria, lv_continua,
                          lv_error);
       
      --=====================================================================================
      ---TARJETAS DE CREDITO
	   BEGIN
		   SELECT id_numero_tarjeta INTO lv_id_numero_tarjeta
		   FROM (
			   SELECT ta.id_numero_tarjeta 
			   FROM coopcrea.tc_tarjetas_activas ta
			   WHERE ta.codigo_socio = PN_CODIGO_SOCIO
			   AND ta.codigo_empresa = PN_CODIGO_EMPRESA
			   --AND ta.fecha_sistema = (select max(fecha_sistema) from coopcrea.tc_tarjetas_activas where codigo_socio = ta.codigo_socio)
			   --AND ta.estado_tarjeta = 0
			   order by ta.SECUENCIA_TARJETA_COOP DESC
		   ) WHERE rownum = 1
		  ;
	   exception when no_data_found then
	        lv_id_numero_tarjeta:=null;
	   end;
	   
	   if lv_id_numero_tarjeta is not null then
	     begin
	       SELECT count(SECUENCIA_CARGA) INTO ln_datos_captec
	       FROM coopcrea.tc_maestro_tarjetas_credito
	       WHERE ta_tarjeta = lv_id_numero_tarjeta;
	        exception when no_data_found then
	        ln_datos_captec:=0;
	     end;
	   end if;
	
	   
	   IF ln_datos_captec > 0 THEN
	       OPEN C_TARJETASCREDITO FOR
	          SELECT *
	          FROM (
				  SELECT
				    ta.codigo_socio,
				    ta.fecha_sistema,
				    ta.codigo_cliente,
				    ta.código_vendedor,
				    mtc.ta_plnombre1 AS nombre_plastico,
				    ta.bin,
				    ta.codigo_afinidad,
				    ta.cupo,
				    ta.id_numero_tarjeta,
				    ta.estado_tarjeta,
				    ta.codigo_usuario_modifica,
				    ta.fecha_sistema_modifica,
				    ta.forma_pago,
				    ta.cuen_numero_cuenta
				FROM
				         coopcrea.tc_tarjetas_activas ta
				    INNER JOIN coopcrea.tc_maestro_tarjetas_credito mtc ON mtc.ta_tarjeta = ta.id_numero_tarjeta
				WHERE
				        ta.codigo_socio = PN_CODIGO_SOCIO
				    AND ta.codigo_empresa = PN_CODIGO_EMPRESA
				    AND mtc.SECUENCIA_CARGA = (select max(SECUENCIA_CARGA) from coopcrea.tc_maestro_tarjetas_credito where ta_tarjeta = ta.id_numero_tarjeta)
				    --AND ta.fecha_sistema = (select max(fecha_sistema) from tc_tarjetas_activas where codigo_socio = PN_CODIGO_SOCIO and codigo_empresa = PN_CODIGO_EMPRESA)
				    --AND ta.estado_tarjeta = 0
				    order by ta.SECUENCIA_TARJETA_COOP DESC
			  ) where rownum = 1;
			  
	   ELSE
	        OPEN C_TARJETASCREDITO FOR
	           SELECT * 
	           FROM (
				  SELECT
				    ta.codigo_socio,
				    ta.fecha_sistema,
				    ta.codigo_cliente,
				    ta.código_vendedor,
				    ta.nombre_plastico,
				    ta.bin,
				    ta.codigo_afinidad,
				    ta.cupo,
				    ta.id_numero_tarjeta,
				    ta.estado_tarjeta,
				    ta.codigo_usuario_modifica,
				    ta.fecha_sistema_modifica,
				    ta.forma_pago,
				    ta.cuen_numero_cuenta
				FROM
				         coopcrea.tc_tarjetas_activas ta
				WHERE
				        ta.codigo_socio = PN_CODIGO_SOCIO
				    AND ta.codigo_empresa = PN_CODIGO_EMPRESA
				    --AND ta.fecha_sistema = (select max(fecha_sistema) from tc_tarjetas_activas where codigo_socio = PN_CODIGO_SOCIO and codigo_empresa = PN_CODIGO_EMPRESA)
				    --AND ta.estado_tarjeta = 0
				    order by ta.SECUENCIA_TARJETA_COOP DESC
			  ) where rownum = 1;
			   
	   
	    END IF;
    END p_estado_economico;

  --===========================================================================
  --=========================================================================== 
  -- procedimiento para obtener cuentas
    PROCEDURE p_cuentas_transa_web (
        pn_codigo_socio   NUMBER,
        pv_tipo           VARCHAR2, --T=TRANSF. R=RETIROS. O=Otros aplica para obtener las cuentas del menor de edad
        datos_prod_cursor OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN datos_prod_cursor FOR SELECT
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
                                       monto_maximo,
                                       cs.codigo_socio
                                   FROM
                                       capta_cuentas_socios      cs,
                                       conf_productos            p,
                                       conf_productos_transa_web pw
                                   WHERE
                                           cs.cod_menor_edad = pn_codigo_socio
                                       AND codigo_estado NOT IN ( 2 )
                                       AND cs.codigo_producto = p.codigo_producto
                                       AND p.codigo_act_financiera = 1
                                       AND pw.codigo_producto = cs.codigo_producto
                                       AND pw.tipo = pv_tipo
                                 AND nvl(cs.tipo_cuenta, 'PR') = CASE WHEN pw.tipo = 'O' THEN nvl(cs.tipo_cuenta, 'PR')
                              WHEN pw.tipo = 'R'  THEN  nvl(cs.tipo_cuenta, 'PR')
                                                   ELSE 'PR'  END
                                   UNION
                                   SELECT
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
                                       monto_maximo,
                                       cs.codigo_socio
                                   FROM
                                       capta_cuentas_socios      cs,
                                       conf_productos            p,
                                       conf_productos_transa_web pw
                                   WHERE
                                           cs.codigo_socio = pn_codigo_socio
                                       AND codigo_estado NOT IN ( 2 )
                                       AND cs.codigo_producto = p.codigo_producto
                                       AND p.codigo_act_financiera = 1
                                       AND pw.codigo_producto = cs.codigo_producto
                                       AND pw.tipo = pv_tipo;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := '-PK_SERVICIOS_WEB.P_CUENTAS_TRANSA_WEB- Error al tratar de obtener las cuentas para la transaccion. ' || sqlerrm;
    END p_cuentas_transa_web;
  


   --===================================================================
    --===================================================================                                        
    PROCEDURE P_OBTENER_USUARIO_APLICACION(pv_usuario         IN varchar2,
                                           pv_rol             IN varchar2,
                                           --pv_cedula        IN varchar2,
                                           C_DATOS            out ref_cursor,
                                           pv_error           out varchar2)
    IS
        lv_rol varchar2(20) :='';
        --lv_cedula varchar2(13) :='';
        ln_codigo_socio NUMBER :=0;
        ln_codigo_sucursal NUMBER :=0;
        ln_existe_usuario NUMBER:=0;
    BEGIN
        
        --Verifica si existe el usuario
        BEGIN
            select count(*) INTO ln_existe_usuario
            from coopcrea.conf_usuarios_aplicacion
            where usuario = pv_usuario;
        exception when no_data_found then
            ln_existe_usuario :=0;
        END;
    
        IF ln_existe_usuario = 0 THEN 
            pv_error:='Usuario no registrado.';
            RETURN;
        END IF;
    
        --Obtiene los datos del Usuario de Aplicacion
        BEGIN
            select rol INTO lv_rol
            from coopcrea.conf_usuarios_aplicacion
            where usuario = pv_usuario
            and estado = 'A'
            and rol = pv_rol;
        exception when no_data_found then
            pv_error:='Credenciales incorrectas.';
            RETURN;
        END;
    
        --Obtiene los datos del socio
        /*BEGIN
            SELECT codigo_socio, mcli_numero_id, codigo_sucursal
            INTO ln_codigo_socio, lv_cedula, ln_codigo_sucursal
            FROM SOCIOS s 
            WHERE s.MCLI_NUMERO_ID = pv_cedula;
        exception when no_data_found then
            lv_cedula := '';
            ln_codigo_socio :=0;
            ln_codigo_sucursal :=0;
            pv_error:='Ha ocurrido un error al obtener los datos del Usuario.';
            RETURN;
        END;*/
        
        --Validos los roles asignado al Usuario
       IF lv_rol = 'C' THEN
            --pv_error := 'CREATE';
            OPEN c_datos FOR 
            select a.*--, lv_cedula AS cedula, ln_codigo_socio AS codigo_socio, ln_codigo_sucursal AS cod_suc_socio
            from coopcrea.conf_usuarios_aplicacion a
            where a.usuario = pv_usuario
            and a.estado = 'A'
            and a.rol = lv_rol;
       END IF;
      
       IF lv_rol = 'R' THEN
            --pv_error := 'READ';
            OPEN c_datos FOR 
            select a.*--, lv_cedula AS cedula, ln_codigo_socio AS codigo_socio, ln_codigo_sucursal AS cod_suc_socio
            from coopcrea.conf_usuarios_aplicacion a
            where a.usuario = pv_usuario
            and a.estado = 'A'
            and a.rol = lv_rol;
       END IF;
      
       IF lv_rol = 'U' THEN
            --pv_error := 'UPDATE';
            OPEN c_datos FOR 
            select a.*--, lv_cedula AS cedula, ln_codigo_socio AS codigo_socio, ln_codigo_sucursal AS cod_suc_socio
            from coopcrea.conf_usuarios_aplicacion a
            where a.usuario = pv_usuario
            and a.estado = 'A'
            and a.rol = lv_rol;
       END IF;
      
       IF lv_rol = 'D' THEN
            --pv_error := 'DELETE';
            OPEN c_datos FOR 
            select a.*--, lv_cedula AS cedula, ln_codigo_socio AS codigo_socio, ln_codigo_sucursal AS cod_suc_socio
            from coopcrea.conf_usuarios_aplicacion a
            where a.usuario = pv_usuario
            and a.estado = 'A'
            and a.rol = lv_rol;
       END IF;
                                          
    END P_OBTENER_USUARIO_APLICACION;
  
  --===========================================================================
  --=========================================================================== 
   
END pk_crea_servicios;