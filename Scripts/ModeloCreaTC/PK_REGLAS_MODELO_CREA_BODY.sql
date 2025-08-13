CREATE OR REPLACE package body COOPCREA.pk_reglas_modelo_crea AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Paquete que contiene los procedimientos referente a los diferentes modelos de analisis de negocio
  -- Created : 31-05-2023
  
  --===========================================================================
  --===========================================================================
    PROCEDURE p_datos_socios_modelo_tc (
        pn_codigo_empresa   IN NUMBER,
        pn_codigo_socio     IN VARCHAR2,
        c_datos_socio       OUT ref_cursor,
        c_socio_vinculado   OUT ref_cursor,
        c_socio_sentenciado OUT ref_cursor,
        pv_error            OUT VARCHAR2
    ) IS

        lv_numero_cedula              VARCHAR2(13) := '';
        lv_mensaje_vinculado          VARCHAR2(300) := '';
        lv_mensaje_vinculado_conyugue VARCHAR2(300) := '';
        lv_error_general              VARCHAR2(300) := '';
        lv_mensaje_socio_setenciado   VARCHAR2(300) := '';
        ln_es_empleado                NUMBER := 0;
        lv_tiene_fondos_cesantia      VARCHAR2(1) := '';
        ln_saldo_fondos_cesantia      NUMBER := 0;
        ln_count_creditos             NUMBER := 0;
        lv_msg_garante                VARCHAR2(300) := '';
        lv_mensajeria                 VARCHAR2(2000) := NULL;
        ln_cod_pais                   NUMBER := 0;
        lv_nom_pais                   VARCHAR2(60) := '';
        ln_saldo_cta_certificados     NUMBER := 0;
        ln_flujo_caja                 NUMBER := 0;
        ln_patrimonio                 NUMBER := 0;
        ln_score_equifax              NUMBER := 0;
        lv_resp_error                 VARCHAR2(1000) := '';
        lv_cumple				      VARCHAR2(10) := '';
    BEGIN
        ---Bloque para obtener datos del socio
        BEGIN
	        ---Se verifica si el socio es empleado de CREA
            SELECT
                COUNT(*)
            INTO ln_es_empleado
            FROM
                coopcrea.nom_empleados
            WHERE
                    codigo_socio = pn_codigo_socio
                AND fecha_salida IS NULL;
               
            --Verifica si el socio es GARANTE de creditos.
            SELECT
                COUNT(a.numero_credito)
            INTO ln_count_creditos
            FROM
                coopcrea.cred_creditos              a,
                coopcrea.cred_garantias_fiduciarias gar
            WHERE
                    gar.codigo_socio_garante = pn_codigo_socio
                AND a.estado_cred = 'L'
                AND a.codigo_empresa = pn_codigo_empresa
                AND gar.numero_credito = a.numero_credito
                AND gar.codigo_empresa = pn_codigo_empresa;
	       
	        --Se obtiene el numero de cedula del socio
            SELECT
                s.NUMERO_IDENTIFICACION
            INTO lv_numero_cedula
            FROM
                VIMACOOP.PERS_PERSONAS s
            WHERE
                    (SELECT COOPCREA.F_SOCIO_ACTIVO_PN(pn_codigo_socio) FROM DUAL) LIKE 'ACTIVO'
                AND s.CODIGO_PERSONA  = pn_codigo_socio;
                
               
               --Obtiene la nacionalidad del socio
            BEGIN
                   select ppn.CODIGO_PAIS_NACIMIENTO, sfp.DESCRIPCION 
                   INTO ln_cod_pais, lv_nom_pais
					from VIMACOOP.PERS_PERSONAS_NATURALES ppn
					INNER JOIN VIMACOOP.SIFV_PAISES sfp ON  ppn.CODIGO_PAIS_NACIMIENTO = sfp.CODIGO_PAIS
					WHERE ppn.CODIGO_PERSONA = pn_codigo_socio;
            EXCEPTION
                WHEN OTHERS THEN
			      --Se asumen Ecuatoriano
                    ln_cod_pais := 1;
                    lv_nom_pais := 'ECUADOR';
            END;
            
            --Se obtiene saldo de la cuenta de certificados
            BEGIN
                SELECT
                    nvl(cuen_saldo_disp, 0)
                INTO ln_saldo_cta_certificados
                FROM
                    coopcrea.capta_cuentas_socios ccs
                WHERE
                        codigo_socio = pn_codigo_socio
                    AND codigo_empresa = pn_codigo_empresa
                    AND codigo_producto = 2
                    AND codigo_estado = 1
                    AND codigo_act_financiera = 1;

            EXCEPTION
                WHEN OTHERS THEN
                    ln_saldo_cta_certificados := 0;
            END;
       
            --Se obtiene flujo de caja
            BEGIN
	              PK_REGLAS_MODELO_CREA.p_calcula_flujo_caja (
							        pn_codigo_socio,
							        0,
							        ln_flujo_caja,
							        lv_cumple,
							        lv_resp_error       
							    );
            EXCEPTION
                WHEN OTHERS THEN
                    ln_flujo_caja := 0;
            END;
           
            
            --Se obtiene Patrimonio
            BEGIN
                PK_REGLAS_MODELO_CREA.p_calcula_patrimonio (
							        pn_codigo_socio,
							        0,
							        ln_patrimonio,
							        lv_cumple,
							        lv_resp_error       
							    );

            EXCEPTION
                WHEN OTHERS THEN
                    ln_patrimonio := 0;
            END;
            
            --Se obtiene el score de EQUIFAX 360
            BEGIN
                SELECT
                    sc.s410_score
                INTO ln_score_equifax
                FROM
                         datacred.datamodel_cab_consulta cab
                    INNER JOIN datacred.datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta
                    INNER JOIN datacred.datamodel_trama_xml_score_v4_v10 sc ON sc.s410_id_tramaxml = det.txml_id_tramaxml
					AND sc.s410_numero_identificacion = cab.ccon_numero_identificacion
                	WHERE
                        cab.ccon_codigo_equifax = (
                            SELECT
                                MAX(ccon_codigo_equifax)
                            FROM
                                datacred.datamodel_cab_consulta
                            WHERE
                                    ccon_numero_identificacion = cab.ccon_numero_identificacion
                                AND ccon_codigosocio = cab.ccon_codigosocio
                        )
                    AND cab.ccon_numero_identificacion = lv_numero_cedula
                    AND det.txml_metodo = 'ObtenerReporte360';

            EXCEPTION
                WHEN OTHERS THEN
                    ln_score_equifax := 0;
            END;
            

            --Cursor datos_socio
            OPEN c_datos_socio FOR SELECT
                                      f_calcula_edad_anios(ppn.FECHA_NACIMIENTO, sysdate) AS anios,
									  f_calcula_edad_meses(ppn.FECHA_NACIMIENTO, sysdate) AS meses,
									  f_calcula_edad_dias(ppn.FECHA_NACIMIENTO, sysdate)  AS dias,
                                      ln_cod_pais                                   AS cod_pais_nac,
                                      lv_nom_pais                                   AS nom_pais_nac,
                                      lv_numero_cedula                              AS cedula,
                                      upper(sti.ABREVIADO)                			AS tipo_identificacion,
                                      CASE
                                          WHEN ln_es_empleado > 0 THEN
                                              'S'
                                          ELSE
                                              'N'
                                      END                                           AS es_empleado_crea,
                                      CASE
                                          WHEN ln_count_creditos > 0 THEN
                                              'S'
                                          ELSE
                                              'N'
                                      END                                           AS es_garante,
                                      CASE
                                          WHEN pp.CODIGO_TIPO_PERSONA = 1 THEN
                                              'N'
                                          ELSE
                                              'J'
                                      END                                           AS tipo_persona,
                                      round(ln_flujo_caja, 2)                       AS flujo_caja,
                                      round(ln_patrimonio, 2)                       AS patrimonio,
                                      round(ln_saldo_cta_certificados, 2)           AS saldo_cta_certificado,
                                      ln_score_equifax                              AS score_equifax
                                FROM VIMACOOP.PERS_PERSONAS pp
								INNER JOIN VIMACOOP.PERS_PERSONAS_NATURALES ppn
								ON ppn.CODIGO_PERSONA = pp.CODIGO_PERSONA 
								INNER JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti
								ON sti.CODIGO_TIPO_IDENTIFICACION = pp.CODIGO_TIPO_IDENTIFICACION 
								where pp.CODIGO_PERSONA = pn_codigo_socio
								AND
								(SELECT COOPCREA.F_SOCIO_ACTIVO_PN(pn_codigo_socio) FROM DUAL) LIKE 'ACTIVO';
                                    

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de obtener los datos del Socio ' || sqlerrm;
                RETURN;
        END;

        ---Bloque para obtener datos del socio vinculado
        BEGIN
            --Verifica si el socio(a) es familiar de algun empleado de la Cooperativa
            coopcrea.p_verifica_familiar_empl(pn_codigo_socio, lv_numero_cedula, lv_mensaje_vinculado, lv_error_general);

            --Verifica si el socio(a) es conyuge de un empleado de la Cooperativa
            coopcrea.p_verifica_vincula_conyuge(pn_codigo_socio, 'S', lv_mensaje_vinculado_conyugue, lv_error_general);
            OPEN c_socio_vinculado FOR SELECT
                                           lv_mensaje_vinculado          vinculado,
                                           lv_mensaje_vinculado_conyugue conyugue_vinculado,
                                           lv_error_general              error_vinculado
                                       FROM
                                           dual;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de obtener datos de socio vinculado ' || sqlerrm;
                RETURN;
        END;

        ---Bloque para obtener datos de socio sentenciado
        BEGIN
            --Verifica si el socio(a) es sentenciado
            coopcrea.p_ver_socios_sentenciados(pn_codigo_socio, lv_numero_cedula, NULL, NULL, lv_mensaje_socio_setenciado,
                                              lv_error_general);
            OPEN c_socio_sentenciado FOR SELECT
                                             lv_mensaje_socio_setenciado socio_sentenciado,
                                             lv_error_general            error_sentenciado
                                         FROM
                                             dual;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de obtener datos de socio sentenciado ' || sqlerrm;
                RETURN;
        END;

    END p_datos_socios_modelo_tc;

  --===========================================================================
  --===========================================================================
    PROCEDURE p_verifica_polizas_disp_socio (
        pn_codigosocio     IN NUMBER,
        pv_dispone_polizas OUT VARCHAR2,
        pv_error           OUT VARCHAR2
    ) IS
        ln_count NUMBER := 0;
    BEGIN
        SELECT
            COUNT(*)
        INTO ln_count
        FROM
            coopcrea.capta_certificados_deposito
        WHERE
                codigo_socio = pn_codigosocio
            AND estado = 'P'
            AND clase_poliza = 'N'; --Polizas NO Desmaterializadas

        IF ln_count = 0 THEN
            pv_dispone_polizas := 'N';
        ELSE
            pv_dispone_polizas := 'S';
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error general.. ' || sqlerrm;
    END p_verifica_polizas_disp_socio;

  --===========================================================================
  --===========================================================================
    PROCEDURE p_valida_prod_capta (
        pn_codigosocio     IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pv_tiene_producto  OUT VARCHAR2,
        pn_saldocuenta     OUT NUMBER,
        pv_error           OUT VARCHAR2
    ) IS
        lv_tiene_producto VARCHAR2(1) := 'N';
    BEGIN    
    -- valida que disponga de certificados de aportacion.
        BEGIN
            SELECT
                SUM(cuen_saldo_total)
            INTO pn_saldocuenta
            FROM
                coopcrea.capta_cuentas_socios
            WHERE
                    codigo_socio = pn_codigosocio
                AND codigo_producto = pn_codigo_producto
                AND codigo_estado IN ( 1 );

            pv_tiene_producto := 'S';
        EXCEPTION
            WHEN OTHERS THEN
                pv_tiene_producto := 'N';
                pv_error := 'No existe producto..';
                RETURN;
        END;

        IF nvl(pn_saldocuenta, 0) <= 0 THEN
            pv_tiene_producto := 'N';
            RETURN;
        END IF;

    END p_valida_prod_capta;
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_guardar_auditoria_reglas_modelo (
        pn_codigo_socio         IN NUMBER,
        pn_codigo_empresa       IN NUMBER,
        pn_codigo_producto      IN NUMBER,
        pn_codigo_requisito     IN NUMBER,
        pv_parametros           IN VARCHAR2,--Parametros de entrada para validar la regla
        pv_descripcion_regla    IN VARCHAR2,
        pv_cumple_regla         IN VARCHAR2,
        pv_respuesta_regla      IN CLOB,
        pn_codigo_canal         IN NUMBER,
        pv_error                OUT VARCHAR2,
        pn_id_consulta          IN NUMBER,
        pv_identificacion_socio IN VARCHAR2 DEFAULT NULL,
        pv_codigo_referencia    IN VARCHAR2 DEFAULT NULL,
        pn_cumple_requisitos    IN NUMBER DEFAULT 0,
        pn_codigo_suc_usuario   IN NUMBER DEFAULT 0,
        pv_modulo               IN VARCHAR DEFAULT NULL,
        pn_contador             IN NUMBER DEFAULT 0
    ) IS
        ln_existe_sol_modelo NUMBER := 0;
    BEGIN
        INSERT INTO coopcrea.analisis_auditoria_reglas_modelo (
            codigo_socio,
            id_consulta,
            identificacion_socio,
            codigo_referencia,
            codigo_empresa,
            codigo_producto,
            fecha_hora,
            codigo_requisito,
            parametros,
            descripcion_regla,
            cumple_regla,
            respuesta_regla,
            codigo_canal
        ) VALUES (
            pn_codigo_socio,
            pn_id_consulta,
            pv_identificacion_socio,
            pv_codigo_referencia,
            pn_codigo_empresa,
            pn_codigo_producto,
            sysdate,
            pn_codigo_requisito,
            pv_parametros,
            pv_descripcion_regla,
            pv_cumple_regla,
            pv_respuesta_regla,
            pn_codigo_canal
        );
       
       	---0=No cumple, 1=Si cumple
        IF
            pn_cumple_requisitos = 0
            AND pv_modulo = 'R'
        THEN
            IF pn_contador = 1 THEN
                INSERT INTO coopcrea.tc_solicitud_modelo (
                    tsolm_codigo_socio,
                    tsolm_codigo_empresa,
                    tsolm_estado,
                    tsolm_fecha_solicitud,
                    tsolm_codigo_canal,
                    tsolm_id_sucursal,
                    tsolm_estado_solicitud,
                    tsolm_tipo_solicitud
                ) VALUES (
                    pn_codigo_socio,
                    pn_codigo_empresa,
                    'NM',
                    sysdate,
                    pn_codigo_canal,
                    pn_codigo_suc_usuario,
                    'X',
                    'M'
                );

            END IF;

        END IF;
	   
	   --Valida Politicas
        IF
            pn_cumple_requisitos = 0
            AND pv_modulo = 'P'
        THEN
            BEGIN
                SELECT
                    COUNT(*)
                INTO ln_existe_sol_modelo
                FROM
                    coopcrea.tc_solicitud_modelo
                WHERE
                        tsolm_codigo_socio = pn_codigo_socio
                    AND tsolm_estado = 'NM'
                    AND tsolm_estado_solicitud = 'X'
                    AND trunc(tsolm_fecha_solicitud) = trunc(sysdate);

            EXCEPTION
                WHEN OTHERS THEN
                    ln_existe_sol_modelo := 0;
            END;

            IF ln_existe_sol_modelo = 0 THEN
                IF pn_contador = 1 THEN
                    INSERT INTO coopcrea.tc_solicitud_modelo (
                        tsolm_codigo_socio,
                        tsolm_codigo_empresa,
                        tsolm_estado,
                        tsolm_fecha_solicitud,
                        tsolm_codigo_canal,
                        tsolm_id_sucursal,
                        tsolm_estado_solicitud,
                        tsolm_tipo_solicitud
                    ) VALUES (
                        pn_codigo_socio,
                        pn_codigo_empresa,
                        'NM',
                        sysdate,
                        pn_codigo_canal,
                        pn_codigo_suc_usuario,
                        'X',
                        'M'
                    );

                END IF;

            END IF;

        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - GUARDAR AUDITORIA REGLAS DE NEGOCIO.. ' || sqlerrm;
    END p_guardar_auditoria_reglas_modelo;
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_valida_credito_tradicional_smart (
        pn_codigoempresa IN NUMBER,
        pn_codigosocio   IN NUMBER,
        c_datos_creditos OUT ref_cursor,
        pv_error         OUT VARCHAR2
    ) IS
        	--Variables Credito Tradicional
        ln_cuotas_pag_trad    NUMBER := 0;
        ln_num_cred_trad      NUMBER := 0;
        ln_numcredvig         NUMBER := 0;
        ln_valorcredotorgado  NUMBER := 0;
        ln_num_cuotas_trad    NUMBER := 0;
        lv_tiene_cred_trad    VARCHAR2(1) := 'N';
         
            --Variables Creditos Smart
        ln_cuotas_pag_smart   NUMBER := 0;
        ln_num_cred_smart     NUMBER := 0;
        ln_numsmartvig        NUMBER := 0;
        ln_valorsmartotorgado NUMBER := 0;
        ln_num_cuotas_smart   NUMBER := 0;
        lv_tiene_cred_smart   VARCHAR2(1) := 'N';
    BEGIN
            --Valida que el primer credito tradicional otorgado en oficina (sin garantias) tenga pagado un x numero de cuotas.
        BEGIN 
        		--Creditos tradicionales vigentes
            SELECT
                COUNT(*),
                SUM(cre.cant_soli)
            INTO
                ln_numcredvig,
                ln_valorcredotorgado
            FROM
                coopcrea.cred_creditos           cre
                LEFT JOIN cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                         AND gar.codigo_empresa = cre.codigo_empresa
            WHERE
                    cre.codigo_socio = pn_codigosocio
                AND cre.estado_cred = 'L' --(L-Liquidado)
                AND cre.codigo_producto NOT IN (
                    SELECT
                        codigo_producto
                    FROM
                        coopcrea.cred_web_param_productos
                    WHERE
                            estado = 'A'
                        AND codigo_empresa = pn_codigoempresa
                )
                AND cre.codigo_empresa = pn_codigoempresa
                AND gar.tiga_codigo = '99'; --SIN GARANTIA
                                                
                --Se obtiene las cuotas pagadas del Credito tradicional
            IF ln_numcredvig > 0 THEN
                lv_tiene_cred_trad := 'S';
                SELECT
                    cre.numero_credito,
                    cre.num_cuotas
                INTO
                    ln_num_cred_trad,
                    ln_num_cuotas_trad
                FROM
                    coopcrea.cred_creditos           cre
                    LEFT JOIN coopcrea.cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                             AND gar.codigo_empresa = cre.codigo_empresa
                WHERE
                        cre.codigo_socio = pn_codigosocio
                    AND cre.estado_cred = 'L' --(L-Liquidado)
                    AND cre.codigo_producto NOT IN (
                        SELECT
                            codigo_producto
                        FROM
                            coopcrea.cred_web_param_productos
                        WHERE
                                estado = 'A'
                            AND codigo_empresa = pn_codigoempresa
                    )
                    AND cre.codigo_empresa = pn_codigoempresa
                    AND gar.tiga_codigo = '99'; --SIN GARANTIA
                
                      --verifica el numero de cuotas pagadas.
                SELECT
                    COUNT(*)
                INTO ln_cuotas_pag_trad
                FROM
                    coopcrea.cred_tabla_amortiza_variable
                WHERE
                        numero_credito = ln_num_cred_trad
                    AND estadocal = 'C';

            END IF;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'ERROR AL VALIDAR CREDITOS TRADICIONALES DEL SOCIO... ' || sqlerrm;
        END;
            
            --Valida que el primer credito smart otorgado tenga pagado un x numero de cuotas.
        BEGIN 
                --Creditos Smart vigentes
            SELECT
                COUNT(*),
                SUM(cre.cant_soli)
            INTO
                ln_numsmartvig,
                ln_valorsmartotorgado
            FROM
                coopcrea.cred_creditos           cre
                LEFT JOIN cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                         AND gar.codigo_empresa = cre.codigo_empresa
            WHERE
                    cre.codigo_socio = pn_codigosocio
                AND cre.estado_cred = 'L' --(L-Liquidado)
                AND cre.codigo_producto IN (
                    SELECT
                        codigo_producto
                    FROM
                        coopcrea.cred_web_param_productos
                    WHERE
                            estado = 'A'
                        AND codigo_empresa = pn_codigoempresa
                )                
                --AND gar.tiga_codigo = '99'--SIN GARANTIA
                AND cre.codigo_empresa = pn_codigoempresa; 
                
                --Se obtiene las cuotas pagadas del Credito smart
            IF ln_numsmartvig > 0 THEN
                lv_tiene_cred_smart := 'S';
                SELECT
                    cre.numero_credito,
                    cre.num_cuotas
                INTO
                    ln_num_cred_smart,
                    ln_num_cuotas_smart
                FROM
                    cred_creditos           cre
                    LEFT JOIN cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                             AND gar.codigo_empresa = cre.codigo_empresa
                WHERE
                        cre.codigo_socio = pn_codigosocio
                    AND cre.estado_cred = 'L' --(L-Liquidado)
                    AND cre.codigo_producto IN (
                        SELECT
                            codigo_producto
                        FROM
                            coopcrea.cred_web_param_productos
                        WHERE
                                estado = 'A'
                            AND codigo_empresa = pn_codigoempresa
                    )                  
                    --AND gar.tiga_codigo = '99' --SIN GARANTIA
                    AND cre.codigo_empresa = pn_codigoempresa;
                
                      --verifica el numero de cuotas pagadas.
                SELECT
                    COUNT(*)
                INTO ln_cuotas_pag_smart
                FROM
                    coopcrea.cred_tabla_amortiza_variable
                WHERE
                        numero_credito = ln_num_cred_smart
                    AND estadocal = 'C';

            END IF;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'ERROR AL VALIDAR CREDITOS SMART DEL SOCIO... ' || sqlerrm;
        END;    
           
              ---Llena el cursor con los datos de los creditos vigentes del socio
        OPEN c_datos_creditos FOR SELECT
                                     ln_numcredvig       cant_creditos_trad,
                                     ln_cuotas_pag_trad  cuotas_pag_trad,
                                     ln_num_cuotas_trad  num_cuotas_trad,
                                     ln_numsmartvig      cant_creditos_smart,
                                     ln_cuotas_pag_smart cuotas_pag_smart,
                                     ln_num_cuotas_smart num_cuotas_smart,
                                     lv_tiene_cred_trad  tiene_cred_trad,
                                     lv_tiene_cred_smart tiene_cred_smart
                                 FROM
                                     dual;

    END p_valida_credito_tradicional_smart;
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_verifica_mora_creditos_smart (
        pn_codigoempresa IN NUMBER,
        pn_codigosocio   IN NUMBER,
        pv_historial     OUT VARCHAR2,
        c_creditos       OUT ref_cursor,
        pv_error         OUT VARCHAR2,
        pn_ultimosmeses  IN NUMBER DEFAULT 60
    ) IS

        ln_dias_mora          NUMBER := 0;
        ln_num_cuotas         NUMBER := 1;
        ln_dias_mora_promedio NUMBER := 0;
        ln_factor             NUMBER := 0;
        ln_fecha_max          DATE;
        ln_num_creditos       NUMBER := 0;
    BEGIN
        pv_error := NULL;
        pv_historial := 'N';
       
       --Verifica si el socio tiene historial crediticio
        SELECT
            COUNT(numero_credito)
        INTO ln_num_creditos
        FROM
            coopcrea.cred_creditos cc
                  --inner join cred_garantias_creditos gar ON
                  --gar.codigo_socio = cc.codigo_socio AND gar.numero_credito = cc.numero_credito
        WHERE
                cc.codigo_socio = pn_codigosocio
            AND cc.codigo_producto IN (
                SELECT
                    codigo_producto
                FROM
                    coopcrea.cred_web_param_productos
                WHERE
                        estado = 'A'
                    AND codigo_empresa = 1
            )
            AND cc.estado_cred IN ( 'L', 'C' )
            AND cc.codigo_empresa = pn_codigoempresa 
                  --and gar.tiga_codigo = '99' --solo creditos sin garantia
            AND cc.fecha_credito >= trunc(add_months(sysdate, - pn_ultimosmeses)); --60 meses (= 5 ultimos anios)

        IF ln_num_creditos > 0 THEN
            pv_historial := 'S';
        END IF;
        OPEN c_creditos FOR SELECT
                                (
                                    SELECT
                                        COUNT(DISTINCT(ordencal))
                                    FROM
                                        coopcrea.cred_tabla_amortiza_variable
                                    WHERE
                                            numero_credito = cs.numero_credito
                                        AND trunc(fecfincal) <= ( cs.fmax )
                                ) cuotas_pagadas,
                                cs.*
                            FROM
                                (
                                    SELECT
                                        cc.*,
                                        pk_reglas_modelo_crea.f_num_historico_cuotas_vencidas(sysdate, cc.numero_credito) num_cuotas_vencidas,
                                        (
                                            SELECT
                                                nvl(trunc(MAX(pag.fecha)), trunc(sysdate))
			                --INTO ln_fecha_max
                                            FROM
                                                     coopcrea.cred_cabecera_pagos_credito pag
                                                INNER JOIN cred_creditos cre ON cre.numero_credito = pag.numero_credito
                                            WHERE
                                                    pag.numero_credito = cc.numero_credito
                                                AND cre.estado_cred = 'C'
                                        )                                                                                 fmax
                                    FROM
                                        cred_creditos cc
			                  --inner join cred_garantias_creditos gar ON
			                  --gar.codigo_socio = cc.codigo_socio AND gar.numero_credito = cc.numero_credito
                                    WHERE
                                            cc.codigo_socio = pn_codigosocio
                                        AND cc.codigo_producto IN (
                                            SELECT
                                                codigo_producto
                                            FROM
                                                coopcrea.cred_web_param_productos
                                            WHERE
                                                    estado = 'A'
                                                AND codigo_empresa = 1
                                        )
                                        AND cc.estado_cred IN ( 'L', 'C' )
                                        AND cc.codigo_empresa = pn_codigoempresa 
			                  --and gar.tiga_codigo = '99' --solo creditos sin garantia
                                        AND cc.fecha_credito >= trunc(add_months(sysdate, - pn_ultimosmeses)) --60 meses (= 5 ultimos anios)
                                    ORDER BY
                                        cc.fecha_credito DESC
                                ) cs
                            WHERE
                                cs.num_cuotas_vencidas > 0;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error para verificar creditos smart..' || sqlerrm;
            pv_historial := 'N';
    END p_verifica_mora_creditos_smart;
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_verifica_mora_creditos (
        pn_codigoempresa IN NUMBER,
        pn_codigosocio   IN NUMBER,
        pv_historial     OUT VARCHAR2,
        c_creditos       OUT ref_cursor,
        pv_error         OUT VARCHAR2,
        pn_ultimosmeses  IN NUMBER DEFAULT 60
    ) IS

        ln_dias_mora          NUMBER := 0;
        ln_num_cuotas         NUMBER := 1;
        ln_dias_mora_promedio NUMBER := 0;
        ln_factor             NUMBER := 0;
        ln_fecha_max          DATE;
        ln_num_creditos       NUMBER := 0;
    BEGIN
        pv_error := NULL;
        pv_historial := 'N';
               
       --Verifica si el socio tiene o ha tenido creditos
        SELECT
            COUNT(numero_credito)
        INTO ln_num_creditos
        FROM
            cred_creditos cc
        WHERE
                codigo_socio = pn_codigosocio
            AND codigo_producto NOT IN ( 15 )
            AND cc.codigo_producto NOT IN (
                SELECT
                    codigo_producto
                FROM
                    coopcrea.cred_web_param_productos
                WHERE
                        estado = 'A'
                    AND codigo_empresa = 1
            )
            AND estado_cred IN ( 'L', 'C' )
            AND codigo_empresa = pn_codigoempresa
            AND cc.fecha_credito >= trunc(add_months(sysdate, - pn_ultimosmeses)) --60 meses (5 ultimos anios)
        ORDER BY
            fecha_credito DESC;

        IF ln_num_creditos > 0 THEN
            pv_historial := 'S';
        END IF;
       
       ---Cursor de Creditos
        OPEN c_creditos FOR SELECT
                                (
                                    SELECT
                                        COUNT(DISTINCT(ordencal)) ordencal
                                    FROM
                                        coopcrea.cred_tabla_amortiza_variable
                                    WHERE
                                            numero_credito = cred.numero_credito --149182    
                                        AND trunc(fecfincal) <= ( cred.fmax )
                                ) cuotas_pagadas,
                                cred.*
                            FROM
                                (
                                    SELECT
                                        cc.*,
                                        pk_reglas_modelo_crea.f_num_historico_cuotas_vencidas(sysdate, cc.numero_credito) num_cuotas_vencidas,
                                        (
                                            SELECT
                                                nvl(trunc(MAX(pag.fecha)), trunc(sysdate)) fecha_max
                                            FROM
                                                     coopcrea.cred_cabecera_pagos_credito pag
                                                INNER JOIN cred_creditos cre ON cre.numero_credito = pag.numero_credito
                                            WHERE
                                                    pag.numero_credito = cc.numero_credito
                                                AND cre.estado_cred = 'C'
                                        )                                                                                 fmax
                                    FROM
                                        coopcrea.cred_creditos cc
                                    WHERE
                                            codigo_socio = pn_codigosocio
                                        AND codigo_producto NOT IN ( 15 )
                                        AND cc.codigo_producto NOT IN (
                                            SELECT
                                                codigo_producto
                                            FROM
                                                coopcrea.cred_web_param_productos
                                            WHERE
                                                    estado = 'A'
                                                AND codigo_empresa = 1
                                        )
                                        AND estado_cred IN ( 'L', 'C' )
                                        AND codigo_empresa = pn_codigoempresa
                                        AND cc.fecha_credito >= trunc(add_months(sysdate, - pn_ultimosmeses)) --60 meses (5 ultimos anios)
                                    ORDER BY
                                        fecha_credito
                                ) cred
                            WHERE
                                cred.num_cuotas_vencidas > 0;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error para verificar creditos..' || sqlerrm;
            pv_historial := 'N';
    END p_verifica_mora_creditos;
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_verifica_mora_tarjetas (
        pn_codigoempresa      IN NUMBER,
        pn_codigosocio        IN NUMBER,
        pn_dias_mora          OUT NUMBER,
        pn_dias_mora_promedio OUT NUMBER,
        pv_historial          OUT VARCHAR2,
        pv_error              OUT VARCHAR2,
        pn_ultimosmeses       IN NUMBER DEFAULT 60
    ) IS
        ln_num_cuotas         NUMBER := 0;
        ln_dias_mora_promedio NUMBER := 0;
    BEGIN
        pv_error := NULL;
        pv_historial := 'N';
        pn_dias_mora_promedio := 0;
        pn_dias_mora := 0;
        FOR lista IN (
            SELECT DISTINCT
                t1.fecha_genera fecha,
                t1.tarjeta,
                t1.secuencia_carga
            FROM
                     tc_tcr1049_tabular t1
                INNER JOIN coopcrea.tc_maestro_tarjetas_credito t2 ON t2.ta_tarjeta = t1.tarjeta
                                                             AND t2.estado_tarjeta = 0 --0 = NORMAL 1=BLOQUEO TEMPORAL 2=BLOQUEO EXTRAVIADA 3=BLOQUEO ROBADO
				INNER JOIN VIMACOOP.PERS_PERSONAS pp ON pp.NUMERO_IDENTIFICACION = t2.CL_IDENTIFICA 
               -- INNER JOIN socios                      t3 ON t3.mcli_numero_id = t2.cl_identifica
            WHERE
                    pp.CODIGO_PERSONA  = pn_codigosocio
                AND t1.fecha_genera >= trunc(add_months(sysdate, - pn_ultimosmeses)) --60 meses (= 5 ultimos anios)
                AND t1.secuencia_carga = (
                    SELECT
                        MAX(secuencia_carga)
                    FROM
                        coopcrea.tc_tcr1049_tabular
                    WHERE
                            tarjeta = t1.tarjeta
                        AND fecha_genera = t1.fecha_genera
                )
        ) LOOP
            pv_historial := 'S';
            ln_num_cuotas := 0;
            pn_dias_mora := 0;
            pn_dias_mora_promedio := 0;
            ln_dias_mora_promedio := 0;
            FOR d IN (
                SELECT
                    nvl(MAX(ta.dias), 0) ln_dias_mora
                FROM
                    coopcrea.tc_tcr1049_tabular ta
                WHERE
                        ta.tarjeta = lista.tarjeta
                    AND to_char(ta.fecha_genera, 'DD/MM/YYYY') = to_char(to_date(lista.fecha, 'DD/MM/YYYY'), 'DD/MM/YYYY') --FECHA_DEL_ARCHIVO
                    AND ta.secuencia_carga = lista.secuencia_carga
            ) LOOP
                IF d.ln_dias_mora > 0 THEN
                    pn_dias_mora := d.ln_dias_mora;
                    RETURN;
                END IF;

                pn_dias_mora := pn_dias_mora + d.ln_dias_mora;
                ln_num_cuotas := ln_num_cuotas + 1;
                IF ( ln_num_cuotas > 0 ) THEN
                    ln_dias_mora_promedio := pn_dias_mora / ln_num_cuotas;
                END IF;
                IF ln_dias_mora_promedio > 0 THEN
                    pn_dias_mora_promedio := ln_dias_mora_promedio;
                    RETURN;
                END IF;
            END LOOP;

        END LOOP;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error para verificar historial de cartera vencida tarjetas de credito..' || sqlerrm;
            pv_historial := 'N';
    END p_verifica_mora_tarjetas;

  --===========================================================================
  --===========================================================================
    PROCEDURE p_verifica_sociedad_conyugal (
        pn_codigosocio           IN NUMBER,
        pn_codigo_socio_conyugue OUT NUMBER,
        pv_error                 OUT VARCHAR2
    ) IS
        ln_codigo_soc_conyuge NUMBER := 0;
        ln_estado_civil       NUMBER := 0;
    BEGIN
	  	-- sociedad conyugal
        SELECT CODIGO_ESTADO_CIVIL INTO ln_estado_civil 
		FROM VIMACOOP.PERS_PERSONAS_NATURALES ppn
        WHERE ppn.CODIGO_PERSONA = pn_codigosocio;

        IF nvl(ln_estado_civil, 0) IN ( 1, 5 ) THEN --1=casado 5=union libre 
		--obtiene el codigo del socio del conyuge
            BEGIN
                
	            SELECT ppn.CODIGO_CONYUGE   INTO ln_codigo_soc_conyuge
				FROM VIMACOOP.PERS_PERSONAS_NATURALES ppn
				WHERE ppn.CODIGO_PERSONA = pn_codigosocio;
	            
	          

            EXCEPTION
                WHEN OTHERS THEN
                    ln_codigo_soc_conyuge := 0;
            END;

            pn_codigo_socio_conyugue := ln_codigo_soc_conyuge;
        ELSE
            pn_codigo_socio_conyugue := 0;
        END IF; --estado civil
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al verificar sociedad conyugal..' || sqlerrm;
    END p_verifica_sociedad_conyugal;     
   
  --===========================================================================
  --===========================================================================
    FUNCTION f_num_historico_cuotas_vencidas (
        pn_fecha_genera   IN DATE,
        pn_numero_credito IN NUMBER
    ) RETURN NUMBER IS
        ln_num_cuotas_vencido NUMBER := 0;
    BEGIN
        SELECT
            COUNT(*)
        INTO ln_num_cuotas_vencido
        FROM
            (
                SELECT DISTINCT
                    ordencal
                FROM
                    cred_tabla_amortiza_variable
                WHERE
                        numero_credito = pn_numero_credito --149182    
                    AND diasmoracal > 0
            ) tab;

        RETURN ln_num_cuotas_vencido;
    END f_num_historico_cuotas_vencidas;

    --===========================================================================
	-- Modelo Credito
    --===========================================================================
                                        
    --===========================================================================
    --===========================================================================
    PROCEDURE p_datos_socios_modelo_credito (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        c_datos_socio     OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS

        ln_es_empleado   NUMBER := 0;
        lv_numero_cedula VARCHAR2(13) := '';
        ln_cod_pais      NUMBER := 0;
    BEGIN
	    ---Se verifica si el socio es empleado de CREA
        SELECT
            COUNT(*)
        INTO ln_es_empleado
        FROM
            coopcrea.nom_empleados
        WHERE
                codigo_socio = pn_codigo_socio
            AND fecha_salida IS NULL;
       
       
        --Se obtiene el numero de cedula del socio
            SELECT
                s.NUMERO_IDENTIFICACION
            INTO lv_numero_cedula
            FROM
                VIMACOOP.PERS_PERSONAS s
            WHERE
                    (SELECT COOPCREA.F_SOCIO_ACTIVO_PN(pn_codigo_socio) FROM DUAL) LIKE 'ACTIVO'
                AND s.CODIGO_PERSONA  = pn_codigo_socio;
               
        --Obtiene la nacionalidad del socio
               
                   BEGIN
                   select ppn.CODIGO_PAIS_NACIMIENTO 
                   INTO ln_cod_pais
					from VIMACOOP.PERS_PERSONAS_NATURALES ppn
					WHERE ppn.CODIGO_PERSONA = pn_codigo_socio;
            EXCEPTION
                WHEN OTHERS THEN
			      --Se asumen Ecuatoriano
                    ln_cod_pais := 1;
         END;

        OPEN c_datos_socio FOR SELECT 
							pp.CODIGO_PERSONA  				AS codigo_socio,
							upper(sti.ABREVIADO)           	AS tipo_identificacion,
							pp.NUMERO_IDENTIFICACION        AS mcli_numero_id,
							ppn.CODIGO_ESTADO_CIVIL   		AS codigo_estado_civil,
							ppn.FECHA_NACIMIENTO 			AS mcli_fecnaci,
							(SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(pn_codigo_socio)) ss) as codigo_agencia,
							(SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(pn_codigo_socio)) ss) as codigo_sucursal,
							ppn.CODIGO_PAIS_NACIMIENTO 		AS cod_pais,
							coopcrea.f_calcula_edad_anios(ppn.FECHA_NACIMIENTO, sysdate) anios,
							coopcrea.f_calcula_edad_meses(ppn.FECHA_NACIMIENTO, sysdate) meses,
							coopcrea.f_calcula_edad_dias(ppn.FECHA_NACIMIENTO, sysdate)  dias,
							CASE WHEN ln_es_empleado > 0 THEN 'S' ELSE 'N' END es_empleado_crea,
							ln_cod_pais   AS codigopais
							FROM 
							VIMACOOP.PERS_PERSONAS pp
							INNER JOIN VIMACOOP.PERS_PERSONAS_NATURALES ppn 
							ON pp.CODIGO_PERSONA = ppn.CODIGO_PERSONA
							INNER JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti
							ON sti.CODIGO_TIPO_IDENTIFICACION = pp.CODIGO_TIPO_IDENTIFICACION 
							WHERE pp.CODIGO_PERSONA = pn_codigo_socio;
        
       
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de obtener los datos del Socio ' || sqlerrm;
            RETURN;
    END p_datos_socios_modelo_credito;
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_datos_personas_modelo_credito (
        pn_codigo_empresa IN NUMBER,
        pv_identificacion IN VARCHAR2,
        c_datos_socio     OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos_socio FOR SELECT
                                   s.codigo_socio,
                                   upper(s.codigo_identificacion)                tipo_identificacion,
                                   s.mcli_numero_id,
                                   s.codigo_estado_civil,
                                   s.mcli_fecnaci,
                                   s.codigo_agencia,
                                   s.codigo_sucursal,
                                   0                                             cod_pais,
                                   coopcrea.f_calcula_edad_anios(s.mcli_fecnaci, sysdate) anios,
                                   coopcrea.f_calcula_edad_meses(s.mcli_fecnaci, sysdate) meses,
                                   coopcrea.f_calcula_edad_dias(s.mcli_fecnaci, sysdate)  dias,
                                   'N'                                           es_empleado_crea,
                                   1                                             codigopais
                               FROM
                                   datacred.socios s
                               WHERE
                                       s.mcli_numero_id = pv_identificacion
                                   AND s.codigo_empresa = pn_codigo_empresa;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de obtener los datos de la persona ' || sqlerrm;
            RETURN;
    END p_datos_personas_modelo_credito;
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_socios_bloqueado_producto (
        pn_codigo_empresa  IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pn_codigo_socio    IN VARCHAR2,
        pv_es_bloqueado    OUT VARCHAR2,
        pv_error           OUT VARCHAR2
    ) IS
        ln_es_bloqueado NUMBER := 0;
    BEGIN
        pv_es_bloqueado := 'S';
        SELECT
            COUNT(*)
        INTO ln_es_bloqueado
        FROM
            coopcrea.analisis_socios_bloqueados b
        WHERE
                b.codigo_socio = pn_codigo_socio
            AND b.estado = 'A'
            AND codigo_empresa = pn_codigo_empresa
            AND codigo_producto = pn_codigo_producto;

        IF ln_es_bloqueado > 0 THEN
            pv_es_bloqueado := 'S';
        ELSE
            pv_es_bloqueado := 'N';
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de obtener los datos del Socio ' || sqlerrm;
            pv_es_bloqueado := 'S';
            RETURN;
    END p_socios_bloqueado_producto;

	--===========================================================================
    --===========================================================================
   --==========================================================================
    PROCEDURE p_requisitos_producto_notificaciones (
        pn_codigo_empresa  IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pn_paso            IN NUMBER,
        pn_subproducto     IN NUMBER DEFAULT 0,
        c_requisitos       OUT ref_cursor,
        pv_error           OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_requisitos FOR SELECT
                                  req.codigo_requisito codigo,
                                  req.descripcion      requisito,
                                  rrp.orden,
                                  rrp.codigo_requisito codigo,
                                  rrp.es_socio         socio,
                                  rrp.no_socio         nosocio,
                                  ars.mensaje,
                                  ars.bloqueante
                              FROM
                                       coopcrea.analisis_reglas_requisitos_productos rrp
                                  INNER JOIN coopcrea.analisis_reglas_requisitos     req ON req.codigo_requisito = rrp.codigo_requisito
                                                                                        AND req.fhasta = TO_DATE('31/12/2999', 'dd/mm/yyyy')
                                  INNER JOIN coopcrea.analisis_reglas_productos      arp ON arp.codigo_producto = pn_codigo_producto
                                                                                       AND arp.codigo_empresa = pn_codigo_empresa
                                  LEFT JOIN coopcrea.analisis_reglas_notificaciones ars ON ars.codigo_requisito = req.codigo_requisito
                                                                                           AND ars.codigo_producto = pn_codigo_producto
                                                                                           AND ars.estado = 'A'
                              WHERE
                                      rrp.codigo_producto = pn_codigo_producto
                                  AND rrp.codigo_empresa = 1
                                  AND rrp.estado = 'A'
                                  AND rrp.paso = pn_paso
                                  AND SUBPRODUCTO in (0, pn_subproducto)
                              ORDER BY
                                  rrp.orden;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de obtener los datos del Socio ' || sqlerrm;
            RETURN;
    END p_requisitos_producto_notificaciones;

	--=========================================================
 	--=========================================================

    PROCEDURE p_valida_credito_tradicional (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pn_cuota_minima   IN NUMBER,
        pv_cumple         OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS

        ln_cuotas_pag_ult_cred NUMBER := 0;
        ln_num_primer_cred     NUMBER := 0;
        ln_estado_cred         VARCHAR2(1);
        ln_numcredvig          NUMBER := 0;
        ln_valorcredotorgado   NUMBER := 0;
    BEGIN
        
          --tenga pagado por lo menos 6 cuotas.
        BEGIN
            SELECT
                COUNT(*),
                SUM(cre.cant_soli)
            INTO
                ln_numcredvig,
                ln_valorcredotorgado
            FROM
                cred_creditos           cre
                LEFT JOIN cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                         AND gar.codigo_empresa = cre.codigo_empresa
            WHERE
                    cre.codigo_socio = pn_codigo_socio
                AND cre.estado_cred = 'L' --(L-Liquidado)
                AND cre.codigo_producto NOT IN (
                    SELECT
                        codigo_producto
                    FROM
                        cred_web_param_productos
                    WHERE
                            estado = 'A'
                        AND codigo_empresa = pn_codigo_empresa
                )
                AND cre.codigo_empresa = pn_codigo_empresa
                AND gar.tiga_codigo = '99'; --SIN GARANTIA

            pv_cumple := 'N';
            pv_error := NULL;
            IF ln_numcredvig > 0 THEN
                FOR creds IN (
                    SELECT
                        cre.numero_credito,
                        cre.estado_cred
                              --into ln_num_primer_cred, ln_estado_cred 
                    FROM
                        cred_creditos           cre
                        LEFT JOIN cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                                 AND gar.codigo_empresa = cre.codigo_empresa
                    WHERE
                            cre.codigo_socio = pn_codigo_socio
                        AND cre.estado_cred = 'L' --(L-Liquidado)
                        AND cre.codigo_producto NOT IN (
                            SELECT
                                codigo_producto
                            FROM
                                cred_web_param_productos
                            WHERE
                                    estado = 'A'
                                AND codigo_empresa = pn_codigo_empresa
                        )
                        AND cre.codigo_empresa = pn_codigo_empresa
                        AND gar.tiga_codigo = '99' --SIN GARANTIA
                ) LOOP
                                    
                      --verifica el numero de cuotas pagadas.
                    SELECT
                        COUNT(*)
                    INTO ln_cuotas_pag_ult_cred
                    FROM
                        cred_tabla_amortiza_variable
                    WHERE
                            numero_credito = creds.numero_credito
                        AND estadocal = 'C';

                    IF ln_cuotas_pag_ult_cred < pn_cuota_minima THEN
                        --pv_error := 'Mantiene un credito vigente que aun no se ha pagado las cuotas minimas.. '
                        pv_cumple := 'N';
                        RETURN;
                    ELSE
                        pv_cumple := 'S';
                        pv_error := NULL;
                    END IF;

                END LOOP;
            ELSE
                pv_cumple := 'S';
                pv_error := NULL;
            END IF;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := NULL;
        END;
    END p_valida_credito_tradicional;
    
    
    --=========================================================
 	--=========================================================

    PROCEDURE p_valida_garantias_socio (
        pn_codigo_socio IN NUMBER,
        pv_cumple       OUT VARCHAR2,
        pv_error        OUT VARCHAR2
    ) IS
    BEGIN
        pv_cumple := 'S';
        FOR garantias IN (
            SELECT
                cre.numero_credito,
                gar.codigo_socio,
                f_num_cuotas_vencidas(sysdate, cre.numero_credito) num_cuotas_vencidas
            FROM
                     cred_garantias_creditos gar
                INNER JOIN cred_creditos cre ON gar.numero_credito = cre.numero_credito
                                                AND cre.estado_cred = 'L'
            WHERE
                gar.codigo_socio = pn_codigo_socio
        ) LOOP
            IF ( garantias.num_cuotas_vencidas > 0 ) THEN
                pv_cumple := 'N';
                EXIT;
            END IF;
        END LOOP;

    EXCEPTION
        WHEN OTHERS THEN
            pv_cumple := 'N';
            pv_error := 'Error al momento de obtener las garantias del socio ' || sqlerrm;
            RETURN;
    END p_valida_garantias_socio;
		
    --=========================================================
 	--=========================================================

    PROCEDURE p_valida_cartera_castigada (
        pn_id_consulta IN NUMBER,
        pv_cumple      OUT VARCHAR2,
        pv_error       OUT VARCHAR2
    ) IS
        ln_deuda_vencida    NUMBER := 0;
        ln_carteracastigada NUMBER := 0;
        ln_demandajudicial  NUMBER := 0;
    BEGIN
        pv_cumple := 'N';
        BEGIN
            SELECT
                vencido,
                carteracastigada,
                demandajudicial
            INTO
                ln_deuda_vencida,
                ln_carteracastigada,
                ln_demandajudicial
            FROM
                (
                    SELECT
                        cons.idconsulta,
                        SUM(nvl(cons.vencido, 0))          vencido,
                        SUM(nvl(cons.carteracastigada, 0)) carteracastigada,
                        SUM(nvl(cons.demandajudicial, 0))  demandajudicial
                    FROM
                        datacred.equi_cred_valor_deuda_total_4segmentos cons
                    WHERE
                            cons.idconsulta = pn_id_consulta
                        AND titulo NOT LIKE '%INFOCOM%'
                        AND titulo IS NOT NULL
                    GROUP BY
                        cons.idconsulta
                    ORDER BY
                        cons.idconsulta DESC
                )
            WHERE
                ROWNUM = 1;

        EXCEPTION
            WHEN no_data_found THEN
                ln_deuda_vencida := 0;
                ln_carteracastigada := 0;
                ln_demandajudicial := 0;
        END;

        IF ( ( ln_deuda_vencida + ln_carteracastigada + ln_demandajudicial ) > 0 ) THEN
            pv_cumple := 'N';
        ELSE
	        --REGISTRA QUE SOCIO NO MANTIENE DEUDAS EN EL SISTEMA FINANCIERO NACIONAL
            pv_cumple := 'S';
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_cumple := 'N';
            pv_error := 'Error al momento de obtener cartera castigada' || sqlerrm;
            RETURN;
    END p_valida_cartera_castigada;
           
           
    --===========================================================================
	--===========================================================================
    PROCEDURE p_creditos_smart_vigentes (
        pn_codigo_empresa    IN NUMBER,
        pn_codigo_socio      IN NUMBER,
        c_creditos_socio     OUT ref_cursor,
        pv_error             OUT VARCHAR2
    ) IS
        
    BEGIN
        
	    OPEN c_creditos_socio FOR SELECT 
	     	cc.NUMERO_CREDITO,
			CGC.TIGA_CODIGO 
			FROM COOPCREA.cred_creditos cc 
			LEFT JOIN COOPCREA.cred_garantias_creditos cgc
			ON cgc.NUMERO_CREDITO = cc.NUMERO_CREDITO 
			WHERE cc.estado_cred = 'L' 
			AND cc.codigo_producto = 61 
			AND cc.CODIGO_EMPRESA = pn_codigo_empresa
			AND cc.codigo_socio = pn_codigo_socio;
	  

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de obtener los creditos smart ' || sqlerrm;
            RETURN;
    END p_creditos_smart_vigentes;
    
    --===========================================================================
    --===========================================================================
    PROCEDURE p_guardar_respuesta_modelo_tc (
        pn_codigo_socio    IN NUMBER,
        pn_solicitud       IN NUMBER, --ID_CONSULTA:
        pn_codigo_equifax  IN NUMBER,
        pn_cupo_asignado   IN NUMBER,
        pn_score           IN NUMBER,
        pn_codigo_usuario  IN NUMBER,
        pn_veredicto       IN NUMBER,
        pn_codigo_canal    IN NUMBER,
        pn_rating_code     IN NUMBER,
        pv_codigo_terminal IN VARCHAR2,
        pv_error           OUT VARCHAR2
    ) IS
    BEGIN
        INSERT INTO tc_resultado_modelo (
            id_resultado,
            codigo_socio,
            id_consulta,
            codigo_equifax,
            cupo_asignado,
            score,
            codigo_usuario,
            veredicto,
            codigo_canal,
            rating_code,
            codigo_terminal
        ) VALUES (
            (
                SELECT
                    nvl(MAX(id_resultado), 0) + 1
                FROM
                    coopcrea.tc_resultado_modelo
            ),
            pn_codigo_socio,
            pn_solicitud,
            pn_codigo_equifax,
            pn_cupo_asignado,
            pn_score,
            pn_codigo_usuario,
            pn_veredicto,
            pn_codigo_canal,
            pn_rating_code,
            pv_codigo_terminal
        );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - GUARDAR RESPUESTA MODELO TC.. ' || sqlerrm;
    END p_guardar_respuesta_modelo_tc;
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_obtiene_cupo_tc_conyuge (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_cupo           OUT NUMBER,
        pv_tiene_tarjeta  OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS

        ln_cupo                 NUMBER := 0;
        ln_cupo_conyuge         NUMBER := 0;
        ln_codigo_socio_conyuge NUMBER := 0;
        lv_error                VARCHAR2(2000) := '';
    BEGIN
	  
	   ---Obtiene cupo del Socio
        /*BEGIN
            SELECT
                nvl(cupo, 0)
            INTO ln_cupo
            FROM
                coopcrea.tc_tarjetas_activas tta
            WHERE
                    tta.codigo_socio = pn_codigo_socio
                AND tta.codigo_empresa = pn_codigo_empresa
                AND tta.estado_tarjeta = 0;

        EXCEPTION
            WHEN no_data_found THEN
                ln_cupo := 0;
        END;*/
	  
	  ---Verifico si el Socio tiene conyuge
        coopcrea.pk_reglas_modelo_crea.p_verifica_sociedad_conyugal(pn_codigo_socio, ln_codigo_socio_conyuge, lv_error);
        IF lv_error IS NULL THEN
            IF ln_codigo_socio_conyuge <> 0 THEN
                BEGIN
                    SELECT
                        nvl(cupo, 0)
                    INTO ln_cupo_conyuge
                    FROM
                        coopcrea.tc_tarjetas_activas tta
                    WHERE
                            tta.codigo_socio = ln_codigo_socio_conyuge
                        AND tta.codigo_empresa = pn_codigo_empresa
                        AND tta.estado_tarjeta = 0;

                EXCEPTION
                    WHEN no_data_found THEN
                        ln_cupo_conyuge := 0;
                END;

            END IF;

        ELSE
            pv_error := lv_error;
            pv_tiene_tarjeta := 'N';
            pn_cupo := 0;
            RETURN;
        END IF;

        IF
            ln_cupo_conyuge <> 0
            AND ln_codigo_socio_conyuge <> 0
        THEN
            pv_tiene_tarjeta := 'S';
            pn_cupo := ln_cupo_conyuge;
        ELSE
            pv_tiene_tarjeta := 'N';
            pn_cupo := 0;
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - AL VALIDAR CUPO DE TC EN SOCIEDAD CONYUGAL. ' || sqlerrm;
    END p_obtiene_cupo_tc_conyuge;
       
  --===========================================================================
  --===========================================================================
    PROCEDURE p_guardar_auditoria_procesos_modelo (
        pv_codigo_referencia    IN VARCHAR2,
        pn_codigo_socio         IN NUMBER DEFAULT 0,
        pv_identificacion_socio IN VARCHAR2 DEFAULT NULL,
        pn_codigo_producto      IN NUMBER,
        pv_trama_input          IN VARCHAR2,
        pv_trama_output         IN VARCHAR2,
        pn_total_score          IN NUMBER,
        pv_calificacion_score   IN VARCHAR2,
        pv_cumple_proceso       IN VARCHAR2,
        pv_es_socio             IN VARCHAR2,
        pv_nombre_proceso       IN VARCHAR2,
        pn_monto_total          IN NUMBER,
        pn_codigo_equifax       IN NUMBER,
        pv_mensaje_respuesta    IN VARCHAR2,
        pv_obervacion           IN VARCHAR2 DEFAULT NULL,
        pv_error                OUT VARCHAR2
    ) IS
        inputtrama  CLOB;
        outputtrama CLOB;
    BEGIN
        inputtrama := pv_trama_input;
        outputtrama := pv_trama_output;
        INSERT INTO coopcrea.auditoria_procesos_modelo (
            codigo_referencia,
            codigo_socio,
            identificacion_socio,
            codigo_producto,
            trama_input,
            trama_output,
            total_score,
            calificacion_score,
            cumple_proceso,
            es_socio,
            nombre_proceso,
            monto_total,
            codigo_equifax,
            mensaje_respuesta,
            obervacion
        ) VALUES (
            pv_codigo_referencia,
            pn_codigo_socio,
            pv_identificacion_socio,
            pn_codigo_producto,
            inputtrama,
            outputtrama,
            pn_total_score,
            pv_calificacion_score,
            pv_cumple_proceso,
            pv_es_socio,
            pv_nombre_proceso,
            pn_monto_total,
            pn_codigo_equifax,
            pv_mensaje_respuesta,
            pv_obervacion
        );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - GUARDAR AUDITORIA PROCESOS MODELO p_guardar_auditoria_procesos_modelo ' || sqlerrm;
    END p_guardar_auditoria_procesos_modelo;
   
   
   --===========================================================================
   --===========================================================================    
    PROCEDURE p_verifica_dias_mora_credito (
        pn_numero_credito      IN NUMBER,
        pn_cuotas_credito      IN NUMBER,
        pn_dias_mora           IN NUMBER,
        pn_total_dias_mora     OUT NUMBER,
        pn_total_dias_promedio OUT NUMBER,
        pn_numero_cuota        OUT NUMBER,
        pv_error               OUT VARCHAR2
    ) IS
        ln_total_dias_mora NUMBER := 0;
        ln_dias_mora       NUMBER := 0;
    BEGIN
	    -- inicio variables de retorno
        pn_total_dias_mora := 0;
        pn_numero_cuota := 0;
        pv_error := NULL;
        ln_dias_mora := 0;
	  	
	   -- Bucle par analizar mora en cada cuota 
        FOR i IN 1..pn_cuotas_credito LOOP
		   -- 
            SELECT
                nvl(MAX(diasmoracal), 0)
            INTO ln_dias_mora
            FROM
                cred_tabla_amortiza_variable
            WHERE
                    numero_credito = pn_numero_credito
                AND ordencal = i;

            IF ln_dias_mora > pn_dias_mora THEN
                pn_total_dias_mora := ln_dias_mora;
                pn_numero_cuota := i;
            END IF;
            ln_total_dias_mora := ln_total_dias_mora + ln_dias_mora;
        END LOOP;
       
       pn_total_dias_promedio:=0;
	   
	   -- calcular cuotas promedio
        IF ( pn_cuotas_credito > 0 ) THEN
            pn_total_dias_promedio := ln_total_dias_mora / pn_cuotas_credito;
            pn_total_dias_promedio := round(pn_total_dias_promedio, 2);
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_verifica_dias_mora_credito ' || sqlerrm;
    END p_verifica_dias_mora_credito;
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_verifica_demandas_dinero (
        pv_identificacion IN VARCHAR2,
        pv_tiene_demanda  OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS
        ln_total_demandas NUMBER := 0;
    BEGIN
        pv_tiene_demanda := 'N';
        SELECT
            COUNT(*)
        INTO ln_total_demandas
        FROM
            datacred.persona_demandas d
        WHERE
                d.numero_identificacion = pv_identificacion
            AND d.tipo_delito = 'DINERO';

        IF ( ln_total_demandas > 0 ) THEN
            pv_tiene_demanda := 'S';
        END IF;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_verifica_demandas_dinero ' || sqlerrm;
    END p_verifica_demandas_dinero;
   
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_creditos_vigentes_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_total_creditos OUT NUMBER,
        pv_error          OUT VARCHAR2
    ) IS
        ln_total_creditos NUMBER := 0;
    BEGIN
        SELECT
            COUNT(*)
        INTO ln_total_creditos
        FROM
            cred_creditos cre
        WHERE
                cre.codigo_socio = pn_codigo_socio
            AND cre.estado_cred = 'L' --(L-Liquidado)
            AND cre.codigo_producto NOT IN ( 33 , 61 ) -- credito con respaldo de poliza y credito smart
            AND cre.codigo_empresa = pn_codigo_empresa;

        pn_total_creditos := ln_total_creditos;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_creditos_vigentes_socio ' || sqlerrm;
    END p_creditos_vigentes_socio;
  
    --===========================================================================
    --===========================================================================
    PROCEDURE p_verifica_capacidad_pago_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_ingreso_total  IN NUMBER,
        pn_cuota_estimada IN NUMBER,
        pn_capacidad_pago OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS

        ln_total_creditos NUMBER := 0;
        ln_total_ingresos NUMBER := 0;
        ln_total_moras    NUMBER := 0;
        ln_total_dias     NUMBER := 0;
        ln_total_supa     NUMBER := 0;
        ln_capacidad      NUMBER := 0;
    BEGIN

	    -- Valores de deuda en SUPA (Cuenta contable 21)
	    BEGIN
	        SELECT   nvl(VALOR, 0) INTO ln_total_supa
	       	FROM VIMACOOP.PERS_ESTADOS_FINANCIEROS 
	      	WHERE CUENTA_CONTABLE = '21' 
	      	and CODIGO_PERSONA = pn_codigo_socio;
        EXCEPTION
            WHEN no_data_found THEN
                ln_total_supa := 0;
        END;
	   
	    -- Socio con buen historial    
        SELECT
            COUNT(numero_credito),
            SUM(tot_dias_mora),
            SUM(tot_num_moras)
        INTO
            ln_total_creditos,
            ln_total_dias,
            ln_total_moras
        FROM
            cred_creditos cc
        WHERE
                codigo_socio = pn_codigo_socio
            AND codigo_producto NOT IN ( 15 )
            AND cc.codigo_producto NOT IN ( 33 ) -- con respaldo de poliza
            AND estado_cred IN ( 'L', 'C' )
            AND codigo_empresa = pn_codigo_empresa;
		
        -- calcula capacidad de pago

        IF
            ln_total_creditos > 2
            AND ln_total_moras = 0
        THEN
            ln_capacidad := ( pn_ingreso_total - ( ln_total_supa + pn_cuota_estimada ) ) * 0.6;
        ELSE
            ln_capacidad := ( pn_ingreso_total - ( ln_total_supa + pn_cuota_estimada ) ) * 0.5;
        END IF;

        pn_capacidad_pago := round(ln_capacidad, 2);
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_verifica_capacidad_pago_socio ' || sqlerrm;
    END p_verifica_capacidad_pago_socio;
  
   
     --===========================================================================
    --===========================================================================
    PROCEDURE p_verifica_capacidad_pago_persona (
        pv_identificacion IN VARCHAR2,
        pn_ingreso_total  IN NUMBER,
        pn_cuota_estimada IN NUMBER,
        pn_capacidad_pago OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS
        ln_codigo_socio NUMBER := 0;
        ln_total_supa   NUMBER := 0;
        ln_capacidad    NUMBER := 0;
    BEGIN
	    
	    -- Obtener codigo socio para gestion
        BEGIN
            SELECT
                codigo_socio
            INTO ln_codigo_socio
            FROM
                datacred.socios s
            WHERE
                s.mcli_numero_id = pv_identificacion;

        EXCEPTION
            WHEN no_data_found THEN
                ln_codigo_socio := 0;
        END;
	   
	    -- Valores de deuda en SUPA
        BEGIN
            SELECT
                valor
            INTO ln_total_supa
            FROM
                datacred.socios_ingresos_egresos_cred --datacred NO cambia
            WHERE
                    codigo_socio = ln_codigo_socio
                AND codigo = '5.12';

        EXCEPTION
            WHEN no_data_found THEN
                ln_total_supa := 0;
        END;

        ln_capacidad := ( pn_ingreso_total - ( ln_total_supa + pn_cuota_estimada ) ) * 0.5;
        pn_capacidad_pago := round(ln_capacidad, 2);
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_verifica_capacidad_pago_persona ' || sqlerrm;
    END p_verifica_capacidad_pago_persona;
 
   	--===========================================================================
    --===========================================================================
    PROCEDURE p_parametros_credito_tradicional (
        pn_codigo_producto IN NUMBER,
        pn_tasa_credito    OUT NUMBER,
        c_plazos           OUT ref_cursor,
        pv_error           OUT VARCHAR2
    ) IS
        ln_tasa NUMBER := 0;
    BEGIN
    
	      -- tasa de interes
        BEGIN
            SELECT
                tasa
            INTO ln_tasa
            FROM
                conf_interes_colocaciones
            WHERE
                    codigo_producto = pn_codigo_producto
                AND fecha_aplica_final > sysdate
                AND ROWNUM = 1;

        EXCEPTION
            WHEN no_data_found THEN
                pv_error := 'ERROR al obtener tasa de interes';
                ln_tasa := 0;
        END;

        pn_tasa_credito := ln_tasa;
        OPEN c_plazos FOR SELECT
                              desde_valor     montominimo,
                              hasta_valor     montomaximo,
                              plazo_meses_fin plazo
                          FROM
                              conf_cupos_colocaciones
                          WHERE
                              codigo_producto = 35
                          ORDER BY
                              plazo_meses_fin ASC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_parametros_credito ' || sqlerrm;
    END p_parametros_credito_tradicional;
   
   
    --=========================================================
 	--=========================================================
    PROCEDURE p_valida_deuda_infocom (
        pn_id_consulta   IN NUMBER,
        pn_monto_maximo  IN NUMBER,
        pn_deuda_infocom OUT NUMBER,
        pv_cumple        OUT VARCHAR2,
        pv_error         OUT VARCHAR2
    ) IS
        ln_deuda_vencida    NUMBER := 0;
        ln_carteracastigada NUMBER := 0;
        ln_demandajudicial  NUMBER := 0;
    BEGIN
        pv_cumple := 'N';
        pn_deuda_infocom := 0;
        BEGIN
            SELECT
                vencido,
                carteracastigada,
                demandajudicial
            INTO
                ln_deuda_vencida,
                ln_carteracastigada,
                ln_demandajudicial
            FROM
                (
                    SELECT
                        cons.idconsulta,
                        SUM(nvl(cons.vencido, 0))          vencido,
                        SUM(nvl(cons.carteracastigada, 0)) carteracastigada,
                        SUM(nvl(cons.demandajudicial, 0))  demandajudicial
                    FROM
                        datacred.equi_cred_valor_deuda_total_4segmentos cons
                    WHERE
                            cons.idconsulta = pn_id_consulta
                        AND titulo LIKE '%INFOCOM%'
                        AND titulo IS NOT NULL
                    GROUP BY
                        cons.idconsulta
                    ORDER BY
                        cons.idconsulta DESC
                )
            WHERE
                ROWNUM = 1;

        EXCEPTION
            WHEN no_data_found THEN
                ln_deuda_vencida := 0;
                ln_carteracastigada := 0;
                ln_demandajudicial := 0;
        END;

        pn_deuda_infocom := ln_deuda_vencida + ln_carteracastigada + ln_demandajudicial;
        IF ( pn_deuda_infocom > pn_monto_maximo ) THEN
            pv_cumple := 'N';
        ELSE
	        --REGISTRA QUE SOCIO NO MANTIENE DEUDAS IFOCOM
            pv_cumple := 'S';
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_cumple := 'N';
            pv_error := 'Error al momento de obtener cartera infocom' || sqlerrm;
            RETURN;
    END p_valida_deuda_infocom;

    --=========================================================
 	--=========================================================
    PROCEDURE p_ver_listas_control (
        pn_codigo_socio IN NUMBER,
        pv_cedula       IN VARCHAR2,
        pv_nombres      IN VARCHAR2,
        pv_apellidos    IN VARCHAR2,
        pv_modulo       IN VARCHAR2,
        pv_mensaje      OUT VARCHAR2,
        pv_error        OUT VARCHAR2
    ) IS
        lv_mensajeria1 VARCHAR2(500) := '';
    BEGIN
        coopcrea.p_ver_listas_control(pn_codigo_socio, pv_cedula, NULL, NULL, pv_modulo,
                                     lv_mensajeria1, pv_error);

        IF pv_error IS NULL THEN
            IF lv_mensajeria1 IS NOT NULL THEN
                pv_mensaje := lv_mensajeria1;
                RETURN;
            END IF;
        END IF; 
      
      --verifica si el socio esta sentenciado
        coopcrea.p_ver_socios_sentenciados(pn_codigo_socio, pv_cedula, NULL,--APELLIDO
         NULL,--NOMBRES
         lv_mensajeria1,
                                          pv_error);
        IF pv_error IS NULL THEN
            IF lv_mensajeria1 IS NOT NULL THEN
                pv_mensaje := 'SOCIO SENTENCIADO: USTED NO PUEDE CONTINUAR CON LA TRANSACCI N, COMUNICARSE CON LA JEFATURA DE AGENCIA';
                RETURN;
            END IF;
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de validar Listas de Control del Socio.' || sqlerrm;
            RETURN;
    END p_ver_listas_control;
    --=========================================================
 	--=========================================================
   
   
    PROCEDURE p_creditos_menor_cuantia (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_creditos_socio  OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
	    OPEN c_creditos_socio FOR SELECT
        	NUMERO_CREDITO , CANT_SOLI 
	    FROM
            cred_creditos cre
        WHERE
                cre.codigo_socio = pn_codigo_socio
            AND cre.estado_cred = 'L' --(L-Liquidado)
            AND cre.codigo_producto NOT IN ( 33 , 61 ) -- credito con respaldo de poliza y credito smart
            AND cre.codigo_empresa = pn_codigo_empresa;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_creditos_menor_cuantia ' || sqlerrm;
    END p_creditos_menor_cuantia;


    --===========================================================================
    --===========================================================================
   
   
 
    PROCEDURE p_generar_id_consulta (
        pn_id_consulta           OUT NUMBER,
        pv_error                 OUT VARCHAR2
    ) IS
        ln_id_consulta    NUMBER := 0;
    BEGIN
	    SELECT max(ID_CONSULTA)+1 INTO ln_id_consulta
	  	FROM TC_CONSULTA_MODELO_ID tcmi ;
	  	
	  	 pn_id_consulta:= ln_id_consulta;
	  	
	    INSERT INTO COOPCREA.TC_CONSULTA_MODELO_ID
		(ID_CONSULTA)
		VALUES(ln_id_consulta);
    
   EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_generar_id_consulta ' || sqlerrm;
           pn_id_consulta:= 0;
    END p_generar_id_consulta;

   
    
   --===========================================================================
      --===========================================================================
    PROCEDURE p_valida_capacidad_pago_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_cedula         IN VARCHAR2,
        pn_rci            OUT NUMBER,
        pv_error          OUT VARCHAR2
    ) IS

        ln_rci                          NUMBER := 0;
        ln_total_operaciones_canceladas NUMBER := 0;
        ln_cuotas_pagadas_por_credito   NUMBER := 0;
        ln_total_cuotas_pagadas         NUMBER := 0;
        ln_pensiones                    NUMBER := 0;
        ln_otros                        NUMBER := 0;
        ln_sueldo_rol                   NUMBER := 0;
        ln_otros_ingresos               NUMBER := 0;
        ln_ingresos                     NUMBER := 0;
        lv_cumple_rubro_otros           VARCHAR2(1) := NULL;
        ln_limite_otros_ingresos        NUMBER := 1000;
        ln_cuotas_pagadas               NUMBER := 24;
        ln_ultimosmeses                 NUMBER := 36;
    BEGIN
              --Se verifica que el socio tenga 2 o mas Operaciones canceladas (Smart y Tradicional)
        SELECT
            COUNT(*)
        INTO ln_total_operaciones_canceladas
        FROM
            cred_creditos cre
        WHERE
                cre.codigo_socio = pn_codigo_socio
            AND cre.estado_cred = 'C' --(L-Canceladas)
                      --AND cre.codigo_producto NOT IN ( 33, 61 ) -- credito con respaldo de poliza y credito smart
            AND cre.codigo_empresa = pn_codigo_empresa
            AND cre.fecha_credito >= trunc(add_months(sysdate, - ln_ultimosmeses)); --36 meses (3 ultimos anios);
                    
          --Verifica cuotas pagadas
        IF ln_total_operaciones_canceladas >= 2 THEN
            FOR creds IN (
                SELECT
                    cre.numero_credito,
                    cre.estado_cred
                FROM
                    coopcrea.cred_creditos           cre
                    LEFT JOIN coopcrea.cred_garantias_creditos gar ON gar.numero_credito = cre.numero_credito
                                                                      AND gar.codigo_empresa = cre.codigo_empresa
                WHERE
                        cre.codigo_socio = pn_codigo_socio
                    AND cre.estado_cred = 'C' --(C-Cancelado)
                        /*AND cre.codigo_producto NOT IN (
                            SELECT
                                codigo_producto
                            FROM
                                cred_web_param_productos
                            WHERE
                                    estado = 'A'
                                AND codigo_empresa = pn_codigo_empresa
                        )*/
                        --AND cre.codigo_producto NOT IN ( 33 )  -- credito con respaldo de poliza y credito smart
                    AND cre.codigo_empresa = pn_codigo_empresa
                    AND gar.tiga_codigo = '99' --SIN GARANTIA                      
            ) LOOP                                    
                --verifica el numero de cuotas pagadas.
                SELECT
                    COUNT(*)
                INTO ln_cuotas_pagadas_por_credito
                FROM
                    coopcrea.cred_tabla_amortiza_variable
                WHERE
                        numero_credito = creds.numero_credito
                    AND estadocal = 'C'
                    AND fechaintcal IS NOT NULL;

                ln_total_cuotas_pagadas := ln_total_cuotas_pagadas + ln_cuotas_pagadas_por_credito;
            END LOOP;

            IF ln_total_cuotas_pagadas >= ln_cuotas_pagadas THEN
                lv_cumple_rubro_otros := 'S';
            ELSE
                lv_cumple_rubro_otros := 'N';
            END IF;

        ELSE
            lv_cumple_rubro_otros := 'N';
        END IF;
              
        --Rubro pensiones
        BEGIN
            -- V3: 4.05  -- V4: C.19C.
	        
	        SELECT
			COALESCE(SUM(pt.INGRESOS_MENSUALES), 0) INTO ln_pensiones
			FROM VIMACOOP.PERS_FUENTES_INGRESO pt
			WHERE
			pt.CODIGO_PERSONA = pn_codigo_socio AND
			pt.ESTADO = '1' AND
			pt.CODIGO_TIPO_INGRESOS = 1;
		
	       /* SELECT
                SUM(nvl(valor, 0))
            INTO ln_pensiones
            FROM
                coopcrea.socios_ingresos_egresos_cred
            WHERE
                    codigo_socio = pn_codigo_socio
                AND codigo_moneda = 1
                AND tipo = 'I'
                AND codigo = 4.05
                AND codigo_empresa = pn_codigo_empresa;*/

        EXCEPTION
            WHEN no_data_found THEN
                ln_pensiones := 0;
        END;

        IF ln_pensiones IS NULL THEN
            ln_pensiones := 0;
        END IF;
               
        ---Rubro sueldos rol
        BEGIN
	        --  4.01 -- V4  C.24 - 6
	        
	        SELECT 
			COALESCE(SUM(pt.INGRESOS_MENSUALES), 0) INTO ln_sueldo_rol
			FROM VIMACOOP.PERS_FUENTES_INGRESO pt
			WHERE
			pt.CODIGO_PERSONA = pn_codigo_socio AND
			pt.ESTADO = '1' AND
			pt.CODIGO_TIPO_INGRESOS = 6;
           /* SELECT
                SUM(nvl(valor, 0))
            INTO ln_sueldo_rol
            FROM
                coopcrea.socios_ingresos_egresos_cred
            WHERE
                    codigo_socio = pn_codigo_socio
                AND codigo_moneda = 1
                AND tipo = 'I'
                AND codigo = 4.01
                AND codigo_empresa = pn_codigo_empresa;*/

        EXCEPTION
            WHEN no_data_found THEN
                ln_sueldo_rol := 0;
        END;

        IF ln_sueldo_rol IS NULL THEN
            ln_sueldo_rol := 0;
        END IF;
                           
       --Rubro otros
        BEGIN
            
	        SELECT
			COALESCE(SUM(pt.INGRESOS_MENSUALES), 0) INTO ln_otros
			FROM VIMACOOP.PERS_FUENTES_INGRESO pt
			WHERE
			pt.CODIGO_PERSONA = pn_codigo_socio AND
			pt.ESTADO = '1' AND
			pt.CODIGO_TIPO_INGRESOS = 9;

	        /*SELECT
                SUM(nvl(valor, 0))
            INTO ln_otros
            FROM
                coopcrea.socios_ingresos_egresos_cred
            WHERE
                    codigo_socio = pn_codigo_socio
                AND codigo_moneda = 1
                AND tipo = 'I'
                AND codigo = 4.09
                AND codigo_empresa = pn_codigo_empresa;*/

        EXCEPTION
            WHEN no_data_found THEN
                ln_otros := 0;
        END;

        IF ln_otros IS NULL THEN
            ln_otros := 0;
        END IF;
           
      --Seteo a 0 si no cumple con las condiciones
        IF lv_cumple_rubro_otros = 'S' THEN
            ln_otros_ingresos := nvl(ln_pensiones, 0) + nvl(ln_otros, 0);
              --Si el valor supera los $1000, se debe asignar un maximo de $1000.
            IF ln_otros_ingresos > ln_limite_otros_ingresos THEN
                ln_otros_ingresos := ln_limite_otros_ingresos;
            END IF;
        ELSE
            ln_otros_ingresos := 0;
        END IF;
        
        --Se valida que los ingresos no sean igual a 0
        ln_ingresos := ln_sueldo_rol + ln_otros_ingresos;
        IF ln_ingresos = 0 THEN
            pn_rci := -1;
            pv_error := 'ERROR_DIVISION';
            RETURN;
        END IF;
       
        /*IF 1=1 THEN
            pv_error := 'TOTAL_INGRESOS:'||ln_ingresos||'.SUELDO_ROL: '||ln_sueldo_rol||'.TOTAL_OTROS_INGRESOS: '||ln_otros_ingresos;
            RETURN;
        END IF;*/
       
    ---Calcula el RCI
        SELECT
            round(b.cuota_mensual / b.ingresos, 2)
        INTO ln_rci
        FROM
            (
                SELECT
                    nvl(a.gasto_interno, 0) + nvl(a.cuota_estimada, 0) AS cuota_mensual,
                    ln_ingresos                                        AS ingresos
                FROM
                    (
                        SELECT
                            (
                             -- 5.12 > v4 21
					            SELECT   nvl(VALOR, 0)
						       	FROM VIMACOOP.PERS_ESTADOS_FINANCIEROS 
						      	WHERE CUENTA_CONTABLE = '21' 
						      	and CODIGO_PERSONA = pn_codigo_socio
                            ) AS gasto_interno,
                            (
                                SELECT
                                    b.hces_cuotamensual
                                FROM
                                         datacred.datamodel_cab_consulta_trama_xml a
                                    INNER JOIN datacred.datamodel_trama_xml_historico_cuota_estimada b ON b.hces_id_tramaxml = a.txml_id_tramaxml
                                                                                                          AND b.hces_retroactivo = 'Actual'
                                WHERE
                                        a.txml_numero_identificacion = pv_cedula
                                    AND a.txml_metodo = 'ObtenerReporte360'
                                    AND a.txml_id_tramaxml = (
                                        SELECT
                                            MAX(txml_id_tramaxml)
                                        FROM
                                            datacred.datamodel_cab_consulta_trama_xml a
                                        WHERE
                                                a.txml_numero_identificacion = b.hces_numero_identificacion
                                            AND a.txml_metodo = 'ObtenerReporte360'
                                        GROUP BY
                                            a.txml_numero_identificacion
                                    )
                            ) cuota_estimada
                        FROM
                            dual
                    ) a
            ) b;

        pn_rci := ln_rci;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - p_generar_id_consulta ' || sqlerrm;
            pn_rci := -1;
    END p_valida_capacidad_pago_tc;

   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_cuentas_socio (
        pn_codigo_persona   IN NUMBER,
        pv_tipo_cuenta		IN VARCHAR2,
        pn_total            OUT NUMBER,
        pv_error            OUT VARCHAR2
    ) IS 
    	ln_total_cuenta NUMBER:= 0;
    BEGIN
	    pv_error:=NULL;
	    -- Suma total de tipo de cuentas
    	  BEGIN
	    	  SELECT NVL(SUM(VALOR_FINAL), 0) INTO ln_total_cuenta
				FROM (SELECT scef.CUENTA_CONTABLE,
				             scef.DESCRIPCION,
				             scef.QUERY,
				             (case
				                  when scef.QUERY is not null then VIMACOOP.F_INFORMACION_FINANCIERA(pn_codigo_persona, scef.QUERY)
				                  else pef.VALOR end) VALOR_FINAL,
				             pef.VALOR,
				             pef.OBSERVACION
				      FROM VIMACOOP.SIFV_CUENTAS_ESTADO_FINANCIERO scef
				               INNER JOIN VIMACOOP.PERS_PERSONAS pp
				                          ON pp.CODIGO_PERSONA = pn_codigo_persona 
				               LEFT JOIN VIMACOOP.PERS_ESTADOS_FINANCIEROS pef ON
				                  pef.CUENTA_CONTABLE = scef.CUENTA_CONTABLE AND
				                  pef.CODIGO_PERSONA = pn_codigo_persona
				      WHERE scef.TIPO_CUENTA = pv_tipo_cuenta
				        AND scef.CODIGO_TIPO_PERSONA = pp.CODIGO_TIPO_PERSONA
				        AND scef.MAYOR_AUXILIAR = 1
				        AND scef.ESTADO = 'A'
				      ORDER BY scef.CUENTA_CONTABLE) DTA
				WHERE DTA.VALOR_FINAL <> 0
				  AND DTA.VALOR_FINAL IS NOT NULL;
	    	  
	    	  
	   	  EXCEPTION
            WHEN OTHERS THEN
              ln_total_cuenta := 0;
              pv_error:='Error al calcular total de cuenta';
          END;
         
         pn_total:=ln_total_cuenta;
	    
        exception when others then
        PV_ERROR:='Error en p_calcula_cuentas_socio ' || SQLERRM;
	END p_calcula_cuentas_socio;    
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_flujo_caja (
        pn_codigo_socio   IN NUMBER,
        pn_minimo		  IN NUMBER,
        pn_total          OUT NUMBER,
        pv_cumple         OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS 
    	ln_total_flujo_caja NUMBER:= 0;
    	lv_resp_error 		VARCHAR2(1000):=null;
    	ln_total_ingreso    NUMBER:= 0;
    	ln_total_gastos     NUMBER:= 0;
    BEGIN
	    pv_cumple:='N';
	   	pn_total:=0;
	    
	     --Se obtiene flujo de caja
            BEGIN
	            -- Obtener ingresos
	            lv_resp_error:=NULL;
	            PK_REGLAS_MODELO_CREA.p_calcula_cuentas_socio(pn_codigo_socio,
           														'I',
           														ln_total_ingreso,
           														lv_resp_error);
				
				if lv_resp_error is not null then
					 pv_error:='Error al obtener ingresos';
					 RETURN;
				end if;
			
			 	-- Obtener egresos
	            lv_resp_error:=NULL;
	            PK_REGLAS_MODELO_CREA.p_calcula_cuentas_socio(pn_codigo_socio,
           														'G',
           														ln_total_gastos,
           														lv_resp_error);
				
				if lv_resp_error is not null then
					 pv_error:='Error al obtener gastos';
					 RETURN;
				end if;
	            
                SELECT ln_total_ingreso - ln_total_gastos
                INTO ln_total_flujo_caja
                FROM dual;

            EXCEPTION
                WHEN OTHERS THEN
                   ln_total_flujo_caja := 0;
                   pv_error:='Error al obtener flujo de caja';
            END;
           
           pn_total:=ln_total_flujo_caja;
           
            IF ln_total_flujo_caja > pn_minimo THEN
	            pv_cumple := 'S';
	        ELSE
	            pv_cumple := 'N';
	        END IF;
	    
     exception when others then
        pv_error:='Error en p_calcula_flujo_caja ' || SQLERRM;
	END p_calcula_flujo_caja;    
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_patrimonio (
        pn_codigo_socio   IN NUMBER,
        pn_minimo		  IN NUMBER,
        pn_total          OUT NUMBER,
        pv_cumple         OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    )IS 
	    ln_total_patrimonio  NUMBER:=0;
	    lv_resp_error 	 	 VARCHAR2(1000):='';
    	ln_total_activos     NUMBER:= 0;
    	ln_total_pasivos     NUMBER:= 0;
    BEGIN
	    pv_cumple:='N';
	   	pn_total:=0;
	    
	     --Se obtiene flujo de caja 
            BEGIN
	            -- Obtener activos
	            lv_resp_error:=NULL;
	            PK_REGLAS_MODELO_CREA.p_calcula_cuentas_socio(pn_codigo_socio,
           														'A',
           														ln_total_activos,
           														lv_resp_error);
				
				if lv_resp_error is not null then
					 pv_error:='Error al obtener activos';
					 RETURN;
				end if;
			
			 	-- Obtener pasivos
	            lv_resp_error:=NULL;
	            PK_REGLAS_MODELO_CREA.p_calcula_cuentas_socio(pn_codigo_socio,
           														'P',
           														ln_total_pasivos,
           														lv_resp_error);
				
				if lv_resp_error is not null then
					 pv_error:='Error al obtener pasivos';
					 RETURN;
				end if;
	            
                SELECT ln_total_activos - ln_total_pasivos
                INTO ln_total_patrimonio
                FROM dual;

            EXCEPTION
                WHEN OTHERS THEN
                   ln_total_patrimonio := 0;
                   pv_error:='Error al obtener flujo de caja';
            END;
           
           pn_total:=ln_total_patrimonio;
	       
           IF ln_total_patrimonio > pn_minimo THEN
	            pv_cumple := 'S';
	        ELSE
	            pv_cumple := 'N';
	        END IF;
           
           
     exception when others then
        pv_error:='Error en p_calcula_patrimonio ' || SQLERRM;
	END p_calcula_patrimonio; 


    --===========================================================================
    --===========================================================================
     PROCEDURE p_calcula_patrimonio_inmuebles (
        pn_codigo_persona   IN NUMBER,
        pn_minimo		  	IN NUMBER,
        pn_total          	OUT NUMBER,
        pv_cumple         	OUT VARCHAR2,
        pv_error          	OUT VARCHAR2
    )IS 
	    ln_total_patrimonio  NUMBER:=0;
    BEGIN
	    pv_error:=NULL;
	    pv_cumple:='N';
	   	pn_total:=0;
	    -- Suma total de tipo de cuentas
    	  BEGIN
	    	  SELECT NVL(SUM(VALOR_FINAL), 0) INTO ln_total_patrimonio
				FROM (SELECT scef.CUENTA_CONTABLE,
				             scef.DESCRIPCION,
				             scef.QUERY,
				             (case
				                  when scef.QUERY is not null then VIMACOOP.F_INFORMACION_FINANCIERA(pn_codigo_persona, scef.QUERY)
				                  else pef.VALOR end) VALOR_FINAL,
				             pef.VALOR,
				             pef.OBSERVACION
				      FROM VIMACOOP.SIFV_CUENTAS_ESTADO_FINANCIERO scef
				               INNER JOIN VIMACOOP.PERS_PERSONAS pp
				                          ON pp.CODIGO_PERSONA = pn_codigo_persona 
				               LEFT JOIN VIMACOOP.PERS_ESTADOS_FINANCIEROS pef ON
				                  pef.CUENTA_CONTABLE = scef.CUENTA_CONTABLE AND
				                  pef.CODIGO_PERSONA = pn_codigo_persona
				      WHERE scef.TIPO_CUENTA = 'A'
				      	AND scef.CUENTA_CONTABLE IN ('C.15', 'C.12', 'C.13', 'C.14')
				        AND scef.CODIGO_TIPO_PERSONA = pp.CODIGO_TIPO_PERSONA
				        AND scef.MAYOR_AUXILIAR = 1
				        AND scef.ESTADO = 'A'
				      ORDER BY scef.CUENTA_CONTABLE) DTA
				WHERE DTA.VALOR_FINAL <> 0
				  AND DTA.VALOR_FINAL IS NOT NULL;
	    	  
	    	  
	   	  EXCEPTION
            WHEN OTHERS THEN
              ln_total_patrimonio := 0;
              pv_error:='Error al calcular total de cuenta';
          END;
         
         pn_total:=ln_total_patrimonio;
        
         IF ln_total_patrimonio > pn_minimo THEN
	            pv_cumple := 'S';
	        ELSE
	            pv_cumple := 'N';
	        END IF;
           
        
	    
        exception when others then
        PV_ERROR:='Error en p_calcula_cuentas_socio ' || SQLERRM;
	END p_calcula_patrimonio_inmuebles;   



   	--===========================================================================
    --===========================================================================
    --***					  Modelo Credio Smart V3						**---
   	--===========================================================================
    --===========================================================================
  
   PROCEDURE p_datos_modelo_credito_smart (
        pn_codigo_persona   IN NUMBER,
        pv_identificacion	IN VARCHAR2,
        c_datos_socio     	OUT ref_cursor,
        c_datos_equifax   	OUT ref_cursor,
        pv_error          	OUT VARCHAR2
    ) IS 
	    ln_es_empleado                NUMBER := 0;
	    ln_es_socio                   NUMBER := 0;
	    ld_fecha_rc					  DATE:=null;
	   BEGIN
	    
		    -- Identifica si es empleado de la cooperativa
		    SELECT COUNT(*) INTO ln_es_empleado
	            FROM coopcrea.nom_empleados
	            WHERE codigo_socio = pn_codigo_persona
	        AND fecha_salida IS NULL;
	
			-- Obtener informacion de socio
	       select  COUNT(*) INTO ln_es_socio
			from VIMACOOP.PERS_PERSONAS_RELACION_INSTITUCION
			WHERE CODIGO_PERSONA = pn_codigo_persona
			AND CODIGO_RELACION = 1  AND ESTADO =1;
		
			-- Consulta fehca registro civil
			SELECT
				CASE WHEN 
				(SELECT rc.FECHA_CONSULTA_USUARIO 
					FROM VIMACOOP.SIFV_CONSULTA_REGISTRO_CIVIL rc 
					where rc.IDENTIFICACION=p.NUMERO_IDENTIFICACION 
					AND rc.numero_registro = (
						SELECT max(numero_registro) 
						FROM VIMACOOP.SIFV_CONSULTA_REGISTRO_CIVIL 
						where IDENTIFICACION = rc.IDENTIFICACION)) IS NOT NULL THEN (
							SELECT rc.FECHA_CONSULTA_USUARIO 
							FROM VIMACOOP.SIFV_CONSULTA_REGISTRO_CIVIL rc 
							where rc.IDENTIFICACION=p.NUMERO_IDENTIFICACION 
							AND rc.numero_registro = (
								SELECT numero_registro  FROM (
								SELECT numero_registro
								FROM VIMACOOP.SIFV_CONSULTA_REGISTRO_CIVIL 
								where IDENTIFICACION = rc.IDENTIFICACION
								ORDER BY FECHA_CONSULTA_USUARIO desc
								) WHERE rownum =1)) 
								else pn.FECHA_USUARIO_ACTUALIZA end as FECHA_CONSULTA INTO ld_fecha_rc
				from VIMACOOP.pers_personas_naturales pn,  VIMACOOP.pers_personas p 
				        where pn.CODIGO_PERSONA=pn_codigo_persona
				         and p.NUMERO_IDENTIFICACION=pv_identificacion;
	       	
	       	-- Datos del socio
	        BEGIN
		    OPEN c_datos_socio FOR SELECT
	      	pp.CODIGO_PERSONA,
			pp.NUMERO_IDENTIFICACION,
			ppn.CODIGO_ESTADO_CIVIL,
			ppn.FECHA_NACIMIENTO,
			ppn.CODIGO_PAIS_NACIMIENTO,
			NVL(ppn.CODIGO_CONYUGE,0) CODIGO_CONYUGE,
			case when pp.codigo_tipo_identificacion = 1 then 'C'
			     when pp.codigo_tipo_identificacion = 2 then 'R'
				 when pp.codigo_tipo_identificacion = 3 then 'P'
				 when pp.codigo_tipo_identificacion = 4 then 'F'
			else 'NN' end CODIGO_IDENTIFICACION,
			(select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(pp.CODIGO_PERSONA)) ag) AS CODIGO_AGENCIA,
			CASE WHEN ln_es_empleado > 0 THEN 'S' ELSE 'N' END AS EMPLEADO,
			CASE WHEN ln_es_socio > 0 THEN 'S' ELSE 'N' END AS SOCIO,
			ld_fecha_rc AS FECHA_REGISTRO_CIVIL,
			CASE WHEN pp.CODIGO_TIPO_PERSONA = 1 THEN 'N' ELSE 'J' END AS tipo_persona
			FROM 
			VIMACOOP.PERS_PERSONAS pp 
			INNER JOIN VIMACOOP.PERS_PERSONAS_NATURALES ppn
			ON ppn.CODIGO_PERSONA = pp.CODIGO_PERSONA 
			INNER JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti
			ON sti.CODIGO_TIPO_IDENTIFICACION = pp.CODIGO_TIPO_IDENTIFICACION
			WHERE 
			pp.CODIGO_PERSONA = pn_codigo_persona;
	       
	       -- Datos de equifax
		   OPEN c_datos_equifax FOR SELECT *
				FROM (
				SELECT 
				eqf.CCON_ID_CONSULTA AS ID_CONSULTA,
				eqf.CCON_CODIGO_EQUIFAX AS CODIGO_EQUIFAX,
				eqf.CCON_FECHACONSULTA AS FECHA_CONSULTA 
				FROM DATACRED.datamodel_cab_consulta eqf 
				WHERE eqf.CCON_CODIGOSOCIO= pn_codigo_persona
				ORDER BY CCON_FECHACONSULTA DESC 
				) WHERE rownum = 1;
		        
		    EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de obtener datos de socio ' || sqlerrm;
                RETURN;
        END;

               
       EXCEPTION WHEN OTHERS THEN
          pv_error := 'Error al momento de obtener datos para credito smart ' || sqlerrm;
    END p_datos_modelo_credito_smart;


    --===========================================================================
    --===========================================================================
   
     PROCEDURE p_dpf_vigente_socio (
        pn_codigo_persona   IN NUMBER,
        c_datos_dpf       OUT ref_cursor,
        pv_error            OUT VARCHAR2
    ) IS
    
    BEGIN
 
	    OPEN c_datos_dpf FOR
			SELECT ccd.CODIGO_PLAZO , ccd.CAPITAL, ccd.NUMERO_CERTIFICADO, ccd.CLASE_POLIZA, ctt.CUEN_NUMERO_CUENTA 
			FROM coopcrea.capta_certificados_deposito ccd 
			INNER JOIN COOPCREA.CAPTA_TRANSACCIONES_TN ctt
			ON ctt.CODIGO_MOVIMIENTO  = ccd.CODIGO_MOVIMIENTO
			WHERE  ccd.ESTADO = 'P'
			AND ccd.CLASE_POLIZA  = 'N'
			AND ccd.CODIGO_EMPRESA = 1
			AND ctt.CODIGO_EMPRESA  = 1
		    AND ccd.CODIGO_SOCIO  = pn_codigo_persona; 
                 
       EXCEPTION WHEN OTHERS THEN
          pv_error := 'Error al momento de obtener polizas socio' || sqlerrm;
    END p_dpf_vigente_socio;

    
   
    --===========================================================================
    --===========================================================================
   
     PROCEDURE p_certificados_vigente_socio (
        pn_codigo_persona   	IN NUMBER,
        c_datos_certificado     OUT ref_cursor,
        pv_error            	OUT VARCHAR2
    ) IS
    
    BEGIN
 
	    OPEN c_datos_certificado FOR
		SELECT ccs.CUEN_NUMERO_CUENTA , ccs.CUEN_SALDO_DISP , ccs.CUEN_SALDO_TOTAL 
            FROM CAPTA_CUENTAS_SOCIOS ccs 
          	WHERE CODIGO_SOCIO = pn_codigo_persona 
          	AND CODIGO_PRODUCTO = 2
          	AND CODIGO_ESTADO IN (1);
                 
       EXCEPTION WHEN OTHERS THEN
          pv_error := 'Error al momento de obtener certificados de aportacion socio' || sqlerrm;
    END p_certificados_vigente_socio;

   --===========================================================================
   --CR DITOS SMART SIN GARANT A: 
   --Pol ticas sobre datos personales y de apertura de cuenta
   --===========================================================================
   
    --===========================================================================
    --===========================================================================
     PROCEDURE p_documento_apertura (
        pn_codigo_persona   IN NUMBER,
        pv_cumple           OUT VARCHAR2,
        pv_error            OUT VARCHAR2
    )IS
    	lv_tipo_documento      VARCHAR2(1) := '';
    	lv_nombre_db		   VARCHAR2(300) := '';
        lv_nombre_rc		   VARCHAR2(300) := '';
        lv_cumple		       VARCHAR2(1) := 'N';
        lv_error		       VARCHAR2(500) := '';
    
    BEGIN
	    
		-- Consulta nombre
			SELECT
			ppn.APELLIDO_PATERNO ||' '|| ppn.APELLIDO_MATERNO||' '|| ppn.NOMBRES  AS nombres INTO lv_nombre_db
			FROM VIMACOOP.PERS_PERSONAS_NATURALES ppn 
			WHERE ppn.CODIGO_PERSONA = pn_codigo_persona;
		
		-- Consulta nombre registro civil
			SELECT
			json_value(ppn.CONSULTA_REGISTRO_CIVIL,'$.nombre') INTO lv_nombre_rc
			FROM VIMACOOP.PERS_PERSONAS_NATURALES ppn 
			WHERE ppn.CODIGO_PERSONA = pn_codigo_persona;
		
			-- Consulta tipo documento
			SELECT sti.ABREVIADO INTO lv_tipo_documento
			FROM VIMACOOP.PERS_PERSONAS pp 
			INNER JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti
			ON pp.CODIGO_TIPO_IDENTIFICACION = sti.CODIGO_TIPO_IDENTIFICACION 
			WHERE pp.CODIGO_PERSONA = pn_codigo_persona;
		    
		IF lv_tipo_documento = 'C' THEN
           	IF TRIM(lv_nombre_rc) = TRIM(lv_nombre_db) THEN
           		lv_cumple := 'S';
           	ELSE
           	lv_cumple := 'N';
           	lv_error := 'No coindide nombre db ' || lv_nombre_db || ' rc ' || lv_nombre_rc;
           END IF;
           
        ELSE
            lv_cumple := 'N';
           	lv_error := 'Tipo de documento ' || lv_tipo_documento;
        END IF;
       
		pv_cumple:=lv_cumple;
		pv_error:=lv_error;
	
	    EXCEPTION WHEN OTHERS THEN
	      pv_cumple:='N';
          pv_error := 'Error al momento de obtener documento de apertura' || sqlerrm;
    END p_documento_apertura;
	   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_historial_Equifax (
        pv_identificacion    IN VARCHAR2,
        pn_id_consulta       IN NUMBER,
        c_datos_score        OUT ref_cursor,
        c_datos_acreedor     OUT ref_cursor,
        pv_error             OUT VARCHAR2
    ) IS
    	ln_id_tramaxml 		   NUMBER:=0;
    BEGIN 
	   
	   -- Obtener id para consultas 
			SELECT TXML_ID_TRAMAXML INTO ln_id_tramaxml
			FROM DATACRED.DATAMODEL_CAB_CONSULTA_TRAMA_XML dcctx 
			WHERE TXML_NUMERO_IDENTIFICACION = pv_identificacion
			AND TXML_ID_CONSULTA = pn_id_consulta AND TXML_METODO = 'ObtenerReporte360';
		
		 OPEN c_datos_score FOR
		SELECT HIST_RETROACTIVO, HIST_SCORE , HIST_NUMERO_IDENTIFICACION  
		FROM datacred.DATAMODEL_TRAMA_XML_HISTORICOSCORE dtxh WHERE 
		HIST_NUMERO_IDENTIFICACION = pv_identificacion AND HIST_ID_TRAMAXML = ln_id_tramaxml;
	
		OPEN c_datos_acreedor FOR
		SELECT HACR_RETROACTIVO , HACR_NUMEROREGISTRO , HACR_ACREDORES 
		FROM DATACRED.DATAMODEL_TRAMA_XML_HISTORICO_ACREEDOR dtxha 
		WHERE HACR_NUMERO_IDENTIFICACION = pv_identificacion
		AND HACR_ID_TRAMAXML = ln_id_tramaxml;

		
	    EXCEPTION WHEN OTHERS THEN
	      pv_error := 'Error al momento de consultar valores' || sqlerrm;
    END p_historial_Equifax;
	   
   
    --===========================================================================
    --===========================================================================
     PROCEDURE p_score_equifax360 (
        pv_identificacion   IN VARCHAR2,
        pn_score            OUT NUMBER,
        pv_error            OUT VARCHAR2
    ) IS
    	ln_score 		   NUMBER:=0;
    BEGIN
	    
			SELECT
                    sc.s410_score INTO ln_score
                FROM
                         datacred.datamodel_cab_consulta cab
                    INNER JOIN datacred.datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta
                    INNER JOIN datacred.datamodel_trama_xml_score_v4_v10 sc ON sc.s410_id_tramaxml = det.txml_id_tramaxml
					AND sc.s410_numero_identificacion = cab.ccon_numero_identificacion
                	WHERE
                        cab.ccon_codigo_equifax = (
                            SELECT
                                MAX(ccon_codigo_equifax)
                            FROM
                                datacred.datamodel_cab_consulta
                            WHERE
                                    ccon_numero_identificacion = cab.ccon_numero_identificacion
                                AND ccon_codigosocio = cab.ccon_codigosocio
                        )
                    AND cab.ccon_numero_identificacion = pv_identificacion
                    AND det.txml_metodo = 'ObtenerReporte360';
	    			
                   IF ln_score IS NULL THEN
                   pn_score:= 0;
                   ELSE
                   pn_score:= ln_score;
                   END IF;
                   
	    
	    EXCEPTION WHEN OTHERS THEN
	      pn_score := 0;
	      pv_error := 'Error al momento de consultar SCORE Equifax360' || sqlerrm;
    END p_score_equifax360;
	   
      --===========================================================================
	--===========================================================================
    PROCEDURE p_cartera_demanda_equifax360 (
        pv_identificacion   IN VARCHAR2,
        c_deudas_socio      OUT ref_cursor,
        pv_error            OUT VARCHAR2
    ) IS
    
    BEGIN
	    
		OPEN c_deudas_socio FOR SELECT
			a.anio,
			a.fechacorte,
			MAX(a.mes)                   mes,
			a.rdhi_opcion                segmento,
			SUM(a.rdhi_porvencer)        por_vencer,
			SUM(a.rdhi_nodevengaint)     no_deven,
			SUM(a.rdhi_vencido0a1)       mes1,
			SUM(a.rdhi_vencido1a2)       mes2,
			SUM(a.rdhi_vencido2a3)       mes3,
			SUM(a.rdhi_vencido3a6)       mes6,
			SUM(a.rdhi_vencido6a9)       mes9,
			SUM(a.rdhi_vencido9a12)      mes12,
			SUM(a.rdhi_vencido12a24)     mes24,
			SUM(a.rdhi_vencido24)        mes36,
			SUM(a.rdhi_vencido36)        mas36meses,
			SUM(a.rdhi_demandajudicial)  dem_jud,
			SUM(a.rdhi_carteracastigada) cart_cast,
			SUM(a.rdhi_saldodeuda)       saldo_deuda
		FROM
			(
				SELECT
					cab.ccon_codigo_equifax,
					cab.ccon_numero_identificacion,
					cab.ccon_codigo_producto,
					to_char(rdhi_fechacorte, 'MON-yyyy')        fechacorte,
					to_char(rdhi_fechacorte, 'MM')              mes,
					to_number(to_char(rdhi_fechacorte, 'YYYY')) anio,
					rdhi_porvencer,
					rdhi_nodevengaint,
					rdhi_vencido0a1,
					rdhi_vencido1a2,
					rdhi_vencido2a3,
					rdhi_vencido3a6,
					rdhi_vencido6a9,
					rdhi_vencido9a12,
					rdhi_vencido12a24,
					rdhi_vencido24,
					rdhi_vencido36,
					rdhi_demandajudicial,
					rdhi_carteracastigada,
					rdhi_saldodeuda,
					rdhi_tipodeudaparam,
					TRIM(rdhi_opcion)                           rdhi_opcion,
					TRIM(rdhi_opcionparam)                      rdhi_opcionparam
				FROM
						 datacred.datamodel_cab_consulta cab
					INNER JOIN datacred.datamodel_cab_consulta_trama_xml              xml ON xml.txml_id_consulta = cab.ccon_id_consulta
					INNER JOIN datacred.datamodel_trama_xml_recursivo_deuda_historica b ON b.rdhi_id_tramaxml = xml.txml_id_tramaxml
																						   AND b.rdhi_numero_identificacion = cab.ccon_numero_identificacion
				WHERE
						cab.ccon_numero_identificacion = pv_identificacion ---CARTERA CASTIGADA: 0106866098
					AND cab.ccon_codigo_equifax = (
						SELECT
							MAX(ccon_codigo_equifax)
						FROM
							datacred.datamodel_cab_consulta
						WHERE
							ccon_numero_identificacion = cab.ccon_numero_identificacion
					)
					AND upper(TRIM(b.rdhi_opcionparam)) = 'CONS'
					AND xml.txml_metodo = 'ObtenerReporte360'
			) a
		--WHERE a.mes = 12 --Se toma registros de Diciembre
		GROUP BY
			a.anio,
			a.fechacorte,
			a.mes,
			a.rdhi_opcion
		ORDER BY
			a.anio,
			a.mes;    	
    
    
       
	    EXCEPTION WHEN OTHERS THEN
	      pv_error := 'Error al momento de consultar valores vencidos Equifax360' || sqlerrm;
    END p_cartera_demanda_equifax360;
   
   
   --===========================================================================
   --==========================================================================_
   
    PROCEDURE p_historial_pagos_crea (
        pn_codigo_persona   IN NUMBER,
        pn_ultimpos_meses   IN NUMBER,
        pn_min_operaciones  IN NUMBER,
        pn_min_cuotas       IN NUMBER,
        pv_cumple           OUT VARCHAR2,
        pv_error            OUT VARCHAR2
    ) IS 
    	ln_total_operaciones_canceladas  NUMBER:=0;
        ln_cuotas_pagadas_por_credito	 NUMBER:=0;
    	lv_cumple 					     VARCHAR2(1) := 'N';
    BEGIN
	    
	    
	    	SELECT
			count (*)  INTO ln_total_operaciones_canceladas
			FROM cred_creditos cre
			INNER JOIN coopcrea.cred_tabla_amortiza_variable amo
			ON amo.NUMERO_CREDITO = cre.NUMERO_CREDITO 
			WHERE cre.codigo_socio =pn_codigo_persona
			AND cre.CODIGO_EMPRESA = 1
			AND cre.estado_cred in ('C', 'L')
			AND amo.FECHAINTCAL  >= trunc(add_months(sysdate, -pn_ultimpos_meses)) 
			AND amo.FECHAINTCAL IS NOT NULL; 
	    
          --Verifica cuotas pagadas
        IF ln_total_operaciones_canceladas >= pn_min_operaciones THEN
            FOR creds IN (
	          	SELECT
				      cre.numero_credito,
	                    	cre.estado_cred
				FROM cred_creditos cre
				INNER JOIN coopcrea.cred_tabla_amortiza_variable amo
				ON amo.NUMERO_CREDITO = cre.NUMERO_CREDITO 
				WHERE cre.codigo_socio =pn_codigo_persona
				AND cre.CODIGO_EMPRESA = 1
				AND cre.estado_cred in ('C', 'L')
				AND amo.FECHAINTCAL  >= trunc(add_months(sysdate, -pn_ultimpos_meses)) 
				AND amo.FECHAINTCAL IS NOT NULL			            
            ) LOOP                                    
                --verifica el numero de cuotas pagadas.
	            SELECT COUNT(*) INTO ln_cuotas_pagadas_por_credito
                FROM coopcrea.cred_tabla_amortiza_variable
                WHERE numero_credito = creds.numero_credito
                    and estadocal in ('C')
					and fechaintcal <= fecfincal
					and diasintcal >=28;
                   
                   	-- Valida que tenga al menos 6 cuotas pagadas
                	IF ln_cuotas_pagadas_por_credito >= pn_min_cuotas THEN
		                lv_cumple := 'S';
		               	pv_cumple :='S'; 
   						pv_error := '';
		               	RETURN;
		            ELSE
		                lv_cumple := 'N';
		            END IF;
               END LOOP;

        ELSE
            lv_cumple := 'N';
        END IF;
	    
        pv_cumple :='N'; 
   		pv_error := '';
	    
   EXCEPTION WHEN OTHERS THEN
	    pv_cumple :='N'; 
   		pv_error := 'Error al momento de consultar historial pagos crea' || sqlerrm;
    END p_historial_pagos_crea;
 
    --===========================================================================
    --===========================================================================
    PROCEDURE p_operaciones_credito_socio (
        pn_codigo_persona   IN NUMBER,
        pn_meses            IN NUMBER,
        c_creditos          OUT ref_cursor,
        pv_error            OUT VARCHAR2
    ) IS
    BEGIN
	    
	    OPEN c_creditos FOR 
	    SELECT
			DISTINCT(cre.NUMERO_CREDITO) NUMERO_CREDITO,
			cre.NUM_CUOTAS,
			cre.FECHA_CREDITO,
			cre.ESTADO_CRED
			FROM cred_creditos cre
			INNER JOIN coopcrea.cred_tabla_amortiza_variable amo
			ON amo.NUMERO_CREDITO = cre.NUMERO_CREDITO 
			WHERE cre.codigo_socio =pn_codigo_persona
			AND cre.CODIGO_PRODUCTO NOT IN (15)
			AND cre.CODIGO_EMPRESA = 1
			AND cre.estado_cred in ('C', 'L')
			AND amo.FECHAINTCAL  >= trunc(add_months(sysdate, -pn_meses)) 
			AND amo.FECHAINTCAL IS NOT NULL; 
	    
	     exception when others then
        pv_error:='Error al obetener operacions de credito socio ' || SQLERRM;
	END p_operaciones_credito_socio;

	    
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_ingresos_gastos_socio (
        pn_codigo_persona   IN NUMBER,
        pv_tipo_cuenta		IN VARCHAR2,
        pv_cuentas   		IN VARCHAR2,
        pn_total            OUT NUMBER,
        pv_error            OUT VARCHAR2
    ) IS 
    	ln_total_cuenta NUMBER:= 0;
    BEGIN
	    pv_error:=NULL;
	    -- Suma total de tipo de cuentas	
    	  BEGIN
	    	  SELECT NVL(SUM(VALOR_FINAL), 0) INTO ln_total_cuenta
				FROM (SELECT scef.CUENTA_CONTABLE,
				             scef.DESCRIPCION,
				             scef.QUERY,
				             (case
				                  when scef.QUERY is not null then VIMACOOP.F_INFORMACION_FINANCIERA(pn_codigo_persona, scef.QUERY)
				                  else pef.VALOR end) VALOR_FINAL,
				             pef.VALOR,
				             pef.OBSERVACION
				      FROM VIMACOOP.SIFV_CUENTAS_ESTADO_FINANCIERO scef
				               INNER JOIN VIMACOOP.PERS_PERSONAS pp
				                          ON pp.CODIGO_PERSONA = pn_codigo_persona 
				               LEFT JOIN VIMACOOP.PERS_ESTADOS_FINANCIEROS pef ON
				                  pef.CUENTA_CONTABLE = scef.CUENTA_CONTABLE AND
				                  pef.CODIGO_PERSONA = pn_codigo_persona
				      WHERE scef.TIPO_CUENTA = pv_tipo_cuenta
				      	AND  scef.CUENTA_CONTABLE IN (pv_cuentas)
				        AND scef.CODIGO_TIPO_PERSONA = pp.CODIGO_TIPO_PERSONA
				        AND scef.MAYOR_AUXILIAR = 1
				        AND scef.ESTADO = 'A'
				      ORDER BY scef.CUENTA_CONTABLE) DTA
				WHERE DTA.VALOR_FINAL <> 0
				  AND DTA.VALOR_FINAL IS NOT NULL;
	    	  
	    	  
	   	  EXCEPTION
            WHEN OTHERS THEN
              ln_total_cuenta := 0;
              pv_error:='Error al calcular total de cuentas';
          END;
         
         pn_total:=ln_total_cuenta;
	    
        exception when others then
        PV_ERROR:='Error en p_calcula_ingresos_gastos_socio ' || SQLERRM;
       END p_calcula_ingresos_gastos_socio;
      
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_otros_ingresos_socio (
        pn_codigo_persona   IN NUMBER,
        pn_total            OUT NUMBER,
        pv_error            OUT VARCHAR2
    ) IS 
    	ln_total_cuenta NUMBER:= 0;
    BEGIN
	    pv_error:=NULL;
	    -- Suma total de tipo de cuentas	
    	  BEGIN
	    	  SELECT NVL(SUM(VALOR_FINAL), 0) INTO ln_total_cuenta
				FROM (SELECT scef.CUENTA_CONTABLE,
				             scef.DESCRIPCION,
				             scef.QUERY,
				             (case
				                  when scef.QUERY is not null then VIMACOOP.F_INFORMACION_FINANCIERA(pn_codigo_persona, scef.QUERY)
				                  else pef.VALOR end) VALOR_FINAL,
				             pef.VALOR,
				             pef.OBSERVACION
				      FROM VIMACOOP.SIFV_CUENTAS_ESTADO_FINANCIERO scef
				               INNER JOIN VIMACOOP.PERS_PERSONAS pp
				                          ON pp.CODIGO_PERSONA = pn_codigo_persona 
				               LEFT JOIN VIMACOOP.PERS_ESTADOS_FINANCIEROS pef ON
				                  pef.CUENTA_CONTABLE = scef.CUENTA_CONTABLE AND
				                  pef.CODIGO_PERSONA = pn_codigo_persona
				      WHERE scef.TIPO_CUENTA = 'I'
				      	AND  scef.CUENTA_CONTABLE IN ('C.29','C.28','C.27','C.26','C.25','C.22','C.20','C.19')
				        AND scef.CODIGO_TIPO_PERSONA = pp.CODIGO_TIPO_PERSONA
				        AND scef.MAYOR_AUXILIAR = 1
				        AND scef.ESTADO = 'A'
				      ORDER BY scef.CUENTA_CONTABLE) DTA
				WHERE DTA.VALOR_FINAL <> 0
				  AND DTA.VALOR_FINAL IS NOT NULL;
	    	  
	    	  
	   	  EXCEPTION
            WHEN OTHERS THEN
              ln_total_cuenta := 0;
              pv_error:='Error al calcular total de cuentas';
          END;
         
         pn_total:=ln_total_cuenta;
	    
        exception when others then
        PV_ERROR:='Error en p_calcula_otros_ingresos_socio ' || SQLERRM;
       END p_calcula_otros_ingresos_socio;
    
        --===========================================================================
    --===========================================================================
    PROCEDURE p_cuota_estimada_equifax360 (
        pv_identificacion    IN VARCHAR2,
        pn_id_consulta       IN NUMBER,
        pn_total            OUT NUMBER,
        pv_error             OUT VARCHAR2
    ) IS
    	ln_id_tramaxml 		   NUMBER:=0;
        ln_total			   NUMBER:= 0;
    BEGIN 
	   
	   -- Obtener id para consultas 
			SELECT TXML_ID_TRAMAXML INTO ln_id_tramaxml
			FROM DATACRED.DATAMODEL_CAB_CONSULTA_TRAMA_XML dcctx 
			WHERE TXML_NUMERO_IDENTIFICACION = pv_identificacion
			AND TXML_ID_CONSULTA = pn_id_consulta AND TXML_METODO = 'ObtenerReporte360';
		
		
		SELECT HCES_CUOTAMENSUAL INTO ln_total
		FROM datacred.datamodel_trama_xml_historico_cuota_estimada 
		WHERE HCES_ID_TRAMAXML = ln_id_tramaxml
		AND HCES_RETROACTIVO = 'Actual';
		
		 pn_total:= ln_total;
		
	    EXCEPTION WHEN OTHERS THEN
	    pn_total:= ln_total;
	      pv_error := 'Error al momento de obtener cuota estima' || sqlerrm;
    END p_cuota_estimada_equifax360;

   
      --===========================================================================
   --==========================================================================_
   
    PROCEDURE p_cuotas_creditos_vigentes (
        pn_codigo_persona   IN NUMBER,
        pn_min_cuotas       IN NUMBER,
        pv_cumple           OUT VARCHAR2,
        pv_error            OUT VARCHAR2
    ) IS 
    	ln_cuotas_pagadas_por_credito	 NUMBER:=0;
    	lv_cumple 					     VARCHAR2(1) := 'N';
    BEGIN
	    lv_cumple:= 'S';
            FOR creds IN (
            	   SELECT
			            cre.numero_credito
			        FROM cred_creditos cre
			        WHERE cre.codigo_socio = pn_codigo_persona
			            AND cre.estado_cred = 'L' 
			            AND cre.CODIGO_PRODUCTO NOT IN (61)
			            AND cre.codigo_empresa = 1
            ) LOOP                                    
                --verifica el numero de cuotas pagadas.
	            SELECT COUNT(*) INTO ln_cuotas_pagadas_por_credito
                FROM coopcrea.cred_tabla_amortiza_variable
                WHERE numero_credito = creds.numero_credito
                    AND estadocal = 'C'
                    and fechaintcal <= fecfincal
					and diasintcal >=28;
                    --AND fechaintcal IS NOT NULL;
                   
                   	-- Valida que tenga al menos 6 cuotas pagadas
                	IF pn_min_cuotas > ln_cuotas_pagadas_por_credito THEN
		                lv_cumple := 'N';
		               	pv_cumple :='N'; 
   						pv_error := '';
		               	RETURN;
		            ELSE
		                lv_cumple := 'S';
		            END IF;
               END LOOP;
              
              pv_cumple:=lv_cumple;
	    
   EXCEPTION WHEN OTHERS THEN
	    pv_cumple :='N'; 
   		pv_error := 'Error al momento de cregistos vigente y cota minima' || sqlerrm;
    END p_cuotas_creditos_vigentes;

END pk_reglas_modelo_crea;