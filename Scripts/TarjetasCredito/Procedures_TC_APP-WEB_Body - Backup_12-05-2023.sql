CREATE OR REPLACE PACKAGE BODY coopcrea.pk_servicios_web_tc AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 09-05-2022
 --===========================================================================
 --=========================================================================== 

    PROCEDURE p_consulta_parametro_sistema_por_canal (
        pn_codigo_empresa       IN NUMBER,
        pv_id_parametro_sistema IN VARCHAR2,
        pn_codigo_canal         IN NUMBER, --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
        pn_codigo_producto      IN NUMBER,
        c_datos                 OUT ref_cursor,
        pv_error                OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.conf_parametrizaciones_sistema
                         WHERE
                                 id_parametro_sistema = pv_id_parametro_sistema
                             AND fhasta = TO_DATE('31-12-2999', 'dd-mm-yyyy')
                             AND codigo_canal = pn_codigo_canal
                             AND codigo_producto = pn_codigo_producto
                             AND codigo_empresa = pn_codigo_empresa;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener la parametrizacion del sistema por canal y producto. ' || sqlerrm;
    END p_consulta_parametro_sistema_por_canal;

 --===========================================================================
 --=========================================================================== 

    PROCEDURE p_verifica_tc_socios (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.tc_tarjetas_activas
                         WHERE
                                 codigo_socio = pn_codigo_socio
                             AND codigo_empresa = pn_codigo_empresa;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos de la Tarjeta de CrÈdito del Socio. ' || sqlerrm;
    END p_verifica_tc_socios;
    
 --===========================================================================
 --=========================================================================== 

    PROCEDURE p_datos_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             codigo_identificacion,
                             mcli_numero_id,
                             mcli_apellido_mat,
                             mcli_apellido_pat,
                             nombre1,
                             nombre2,
                             mcli_fecnaci,
                             email,
                             estado_civil,
                             codigo_profesion,
                             mcli_sexo,
                             total_ingresos,
                             mcli_lugar_dir,
                             codpais,
                             p.descripcion         pais,
                             p.codigo_pais_captec,
                             p.codigo_nacionalidad_captec,
                             codciudad,
                             c.descripcion         ciudad,
                             c.homologacion_captec codigo_ciudad_captec,
                             codprovincia,
                             prv.descripcion       provincia,
                             codparroquia,
                             pa.descripcion        parroquia,
                             celular,
                             operadora,
                             telefono,
                             codigo_actividad_economica,
                             nombre_actividad_economica,
                             codigo_act_eco_captec,
                             direccion_domicilio,
                             mcli_calle_prin,
                             mcli_calle_secu,
                             mcli_numerocasa,
                             mcli_sector,
                             direccion_trabajo
                         FROM
                             (
                                 SELECT
                                     codigo_identificacion,
                                     mcli_numero_id,
                                     mcli_apellido_mat,
                                     mcli_apellido_pat,
                                     f_separa_nombres(TRIM(mcli_nombres), 1) nombre1,
                                     f_separa_nombres(TRIM(mcli_nombres), 2) nombre2,
                                     mcli_fecnaci,
                                     email,
                                     decode(codigo_estado_civil, 1, 'C', 2, 'S',
                                            4, 'V', 3, 'D', 5,
                                            'UL')                            estado_civil,
                                     a.codigo_profesion,
                                     a.mcli_sexo,
                                     (
                                         SELECT
                                             SUM(valor)
                                         FROM
                                             coopcrea.socios_ingresos_egresos_cred
                                         WHERE
                                                 codigo_socio = pn_codigo_socio
                                             AND tipo = 'I'
                                             AND codigo_empresa = pn_codigo_empresa
                                     )                                       total_ingresos,
                                     sd.mcli_lugar_dir,
                                     substr(sd.mcli_lugar_dir, 1, 2)         codpais,
                                     substr(sd.mcli_lugar_dir, 3, 2)         codprovincia,
                                     substr(sd.mcli_lugar_dir, 5, 2)         codciudad,
                                     substr(sd.mcli_lugar_dir, 7, 2)         codparroquia,
                                     snc.numero                              AS celular,
                                     snc.compania                            AS operadora,
                                     spn.codigo_ocupacion                    codigo_actividad_economica,
                                     acts.descripcion                        nombre_actividad_economica,
                                     acts.homologacion_captec                codigo_act_eco_captec,
                                     sd.mcli_calle_prin
                                     || ' - '
                                     || sd.mcli_calle_secu                   direccion_domicilio,
                                     sd.mcli_calle_prin,
                                     sd.mcli_calle_secu,
                                     sd.mcli_numerocasa,
                                     sd.mcli_sector,
                                     stp.direccion                           direccion_trabajo,
                                     sd.mcli_telefonos                       telefono
                                 FROM
                                     socios                               a
                                     LEFT OUTER JOIN coopcrea.socios_direcciones          sd ON sd.codigo_socio = a.codigo_socio
                                     LEFT OUTER JOIN coopcrea.socios_numeros_cel          snc ON snc.codigo_socio = a.codigo_socio
                                                                                        AND snc.num_reg = 1
                                     LEFT OUTER JOIN coopcrea.socios_solisoc_pers_natural spn ON spn.codigo_socio = a.codigo_socio
                                                                                                 AND spn.codigo_empresa = a.codigo_empresa
                                     LEFT OUTER JOIN coopcrea.conf_activ_eco_socio        acts ON acts.codigo = spn.codigo_ocupacion
                                                                                           AND acts.nivel IN ( 1, 2, 3 )
                                     LEFT OUTER JOIN coopcrea.socios_trabajo_principal    stp ON stp.codigo_socio = a.codigo_socio
                                                                                              AND stp.codigo_empresa = a.codigo_empresa
                                 WHERE
                                         a.codigo_socio = pn_codigo_socio
                                     AND a.codigo_empresa = pn_codigo_empresa
                             )                        a
                             LEFT OUTER JOIN coopcrea.sifv_pais       p ON p.codigo_pais = a.codpais
                             LEFT OUTER JOIN coopcrea.sifv_ciudades   c ON c.codigo_pais = a.codpais
                                                                         AND c.codigo_provincia = a.codprovincia
                                                                         AND c.codigo_ciudad = a.codciudad
                             LEFT OUTER JOIN coopcrea.sifv_provincia  prv ON prv.codigo_pais = a.codpais
                                                                            AND prv.codigo_provincia = a.codprovincia
                             LEFT OUTER JOIN coopcrea.sifv_parroquias pa ON pa.codigo_pais = a.codpais
                                                                            AND pa.codigo_provincia = a.codprovincia
                                                                            AND pa.codigo_ciudad = a.codciudad
                                                                            AND pa.codigo_parroquia = a.codparroquia;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos del socio. ' || sqlerrm;
    END p_datos_socio;
    
 --===========================================================================
 --=========================================================================== 

    PROCEDURE p_nombreplastico_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS

        lv_nombre1         VARCHAR2(50) := '';
        lv_nombre2         VARCHAR2(50) := '';
        lv_nombre3         VARCHAR2(50) := '';
        lv_apellido_pat    VARCHAR2(50) := '';
        lv_apellido_mat    VARCHAR2(50) := '';
        ln_tamanio_nombres NUMBER := 0;
    BEGIN
        BEGIN
            SELECT
                f_separa_nombres(TRIM(s.mcli_nombres), 1),
                f_separa_nombres(TRIM(s.mcli_nombres), 2),
                f_separa_nombres(TRIM(s.mcli_nombres), 3),
                f_reemplaza_cadena_translate(TRIM(s.mcli_apellido_pat), 'Ò·ÈÌÛ˙‡ËÏÚ˘„ı‚ÍÓÙÙ‰ÎÔˆ¸Á—¡…Õ”⁄¿»Ã“Ÿ√’¬ Œ‘€ƒÀœ÷‹«.-*', 'naeiouaeiouaoaeiooaeioucNAEIOUAEIOUAOAEIOOAEIOUC'),
                f_reemplaza_cadena_translate(TRIM(s.mcli_apellido_mat), 'Ò·ÈÌÛ˙‡ËÏÚ˘„ı‚ÍÓÙÙ‰ÎÔˆ¸Á—¡…Õ”⁄¿»Ã“Ÿ√’¬ Œ‘€ƒÀœ÷‹«.-*', 'naeiouaeiouaoaeiooaeioucNAEIOUAEIOUAOAEIOOAEIOUC'),
                --length(s.mcli_nombres) - length(replace(s.mcli_nombres, ' ', '')) + 1,
                regexp_count(s.mcli_nombres, '[^ ]+')
            INTO
                lv_nombre1,
                lv_nombre2,
                lv_nombre3,
                lv_apellido_pat,
                lv_apellido_mat,
                ln_tamanio_nombres
            FROM
                socios s
            WHERE
                    s.codigo_socio = pn_codigo_socio
                AND s.codigo_empresa = pn_codigo_empresa;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de obtener los datos del Socio: ' || sqlerrm;
                RETURN;
        END;
       
       /*Verifica si los nombres del socio esta compuesto por 3 palabras*/
        IF
            ln_tamanio_nombres = 3
            AND lv_nombre3 IS NOT NULL
        THEN
            lv_nombre2 := lv_nombre3;
        END IF;
        
        IF lv_apellido_pat IS NULL THEN
            OPEN c_datos FOR SELECT
                                 ROWNUM id,
                                 nombreplastico
                             FROM
                                 (
                                     SELECT
                                         lv_nombre1
                                         || ' '
                                         || lv_apellido_mat AS nombreplastico
                                     FROM
                                         dual
                                     UNION ALL
                                     SELECT
                                         lv_nombre2
                                         || ' '
                                         || lv_apellido_mat AS nombreplastico
                                     FROM
                                         dual
                                 );

        END IF;

        IF lv_apellido_mat IS NULL THEN
            OPEN c_datos FOR SELECT
                                 ROWNUM id,
                                 nombreplastico
                             FROM
                                 (
                                     SELECT
                                         lv_nombre1
                                         || ' '
                                         || lv_apellido_pat AS nombreplastico
                                     FROM
                                         dual
                                     UNION ALL
                                     SELECT
                                         lv_nombre2
                                         || ' '
                                         || lv_apellido_pat AS nombreplastico
                                     FROM
                                         dual
                                 );

        END IF;

        IF
            lv_apellido_pat IS NOT NULL
            AND lv_apellido_mat IS NOT NULL
        THEN
            OPEN c_datos FOR SELECT
                                 ROWNUM id,
                                 nombreplastico
                             FROM
                                 (
                                     SELECT
                                         lv_nombre1
                                         || ' '
                                         || lv_apellido_pat AS nombreplastico
                                     FROM
                                         dual
                                     UNION ALL
                                     SELECT
                                         lv_nombre2
                                         || ' '
                                         || lv_apellido_pat AS nombreplastico
                                     FROM
                                         dual
                                     UNION ALL
                                     SELECT
                                         lv_nombre1
                                         || ' '
                                         || lv_apellido_pat
                                         || ' '
                                         || substr(lv_apellido_mat, 1, 1) AS nombreplastico
                                     FROM
                                         dual
                                     UNION ALL
                                     SELECT
                                         lv_nombre2
                                         || ' '
                                         || lv_apellido_pat
                                         || ' '
                                         || substr(lv_apellido_mat, 1, 1) nombreplastico
                                     FROM
                                         dual
                                 );

        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el nombre del plastico para generar la TC. ' || sqlerrm;
    END p_nombreplastico_tc;
    
 --===========================================================================
 --=========================================================================== 

    PROCEDURE p_direcciones_socio (
        pv_tipo_direccion IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        ---DIRECCION DE DOMICILIO
        IF pv_tipo_direccion = '01' THEN
            OPEN c_datos FOR SELECT
                                 d.codigo_socio,
                                 d.codigo_empresa,
                                 d.mcli_lugar_dir,
                                 d.mcli_calle_prin AS calle_principal,
                                 d.mcli_numerocasa AS numeracion,
                                 d.mcli_calle_secu AS calle_secundaria,
                                 d.mcli_barrio     AS referencia
                             FROM
                                 coopcrea.socios_direcciones d
                             WHERE
                                     codigo_socio = pn_codigo_socio
                                 AND d.fecha_ingreso IN (
                                     SELECT
                                         MAX(fecha_ingreso)
                                     FROM
                                         coopcrea.socios_direcciones
                                     WHERE
                                         codigo_socio = d.codigo_socio
                                 )
                                 AND d.codigo_empresa = pn_codigo_empresa;

        END IF;
        
        ---DIRECCION DE TRABAJO

        IF pv_tipo_direccion = '02' THEN
            OPEN c_datos FOR SELECT
                                 codigo_empresa,
                                 codigo_socio,
                                 tiempo_act_principal,
                                 codigo_sector,
                                 (
                                     SELECT
                                         descripcion
                                     FROM
                                         coopcrea.conf_activ_eco_socio
                                     WHERE
                                             nivel = 1
                                         AND codigo = st.codigo_sector
                                 )                                    nombre_sector,
                                 direccion                            AS calle_principal,
                                 '.'                                  AS calle_secundaria,
                                 '0'                                  AS numeracion,
                                 telefono,
                                 cargo,
                                 to_char(fecha_ingreso, 'dd/MM/YYYY') fecha_ingreso,
                                 razon_social                         AS referencia,
                                 tipo_tiempo,
                                 CASE
                                     WHEN substr(tipo_tiempo, 1, 1) = 'D' THEN
                                         'Dia(s)'
                                     WHEN substr(tipo_tiempo, 1, 1) = 'M' THEN
                                         'Mes(es)'
                                     WHEN substr(tipo_tiempo, 1, 1) = 'A' THEN
                                         'A?o(s)'
                                     WHEN substr(tipo_tiempo, 1, 1) = 'N' THEN
                                         'No reportado'
                                     ELSE
                                         'No reportado'
                                 END                                  nomtipo_tiempo,
                                 observaciones,
                                 num_registro,
                                 codigo_subsector,
                                 (
                                     SELECT
                                         descripcion
                                     FROM
                                         coopcrea.conf_activ_eco_socio
                                     WHERE
                                             nivel = 2 --and substr(codigo,1,3) = st.codigo_sector
                                         AND codigo = st.codigo_subsector
                                 )                                    nombre_subsector,
                                 codigo_industria_nivel1,
                                 (
                                     SELECT
                                         descripcion
                                     FROM
                                         coopcrea.conf_activ_eco_socio
                                     WHERE
                                             nivel = 3
                                         AND codigo = st.codigo_industria_nivel1
                                 )                                    nombre_industria_nivel1
                             FROM
                                 coopcrea.socios_trabajo_principal st
                             WHERE
                                     codigo_socio = pn_codigo_socio
                                 AND st.fecha_ingreso IN (
                                     SELECT
                                         MAX(fecha_ingreso)
                                     FROM
                                         socios_trabajo_principal
                                     WHERE
                                         codigo_socio = st.codigo_socio
                                 )
                                 AND st.codigo_empresa = pn_codigo_empresa;

        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener la direccion del socio. ' || sqlerrm;
    END p_direcciones_socio;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_guardar_lugarentregatc (
        pn_codigo_empresa         IN NUMBER,
        pn_codigo_socio           IN NUMBER,
        pv_codigo_lugar           IN VARCHAR2,
        pv_calle_prin             IN VARCHAR2,
        pv_numero_casa            IN VARCHAR2,
        pv_calle_sec              IN VARCHAR2,
        pv_referencia             IN VARCHAR2,
        pv_codigo_lugar_direccion IN VARCHAR2,
        pn_numero_solicitud       IN NUMBER,
        pv_error                  OUT VARCHAR2
    ) IS
    BEGIN
        INSERT INTO coopcrea.tc_direcciones_entrega_tar (
            codigo_empresa,
            codigo_socio,
            mcli_lugar_dir,
            mcli_calle_prin,
            mcli_calle_secu,
            mcli_numerocasa,
            mcli_sector,
            codigo_lugar_direccion,
            numero_solicitud
        ) VALUES (
            pn_codigo_empresa,
            pn_codigo_socio,
            pv_codigo_lugar,
            pv_calle_prin,
            pv_calle_sec,
            pv_numero_casa,
            pv_referencia,
            pv_codigo_lugar_direccion,
            pn_numero_solicitud
        );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al tratar de guardar direcciones de entrega TC ' || sqlerrm;
            RETURN;
    END p_guardar_lugarentregatc;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_update_codigo_cliente_captec (
        pn_codigo_cliente IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_cedula         IN VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        UPDATE coopcrea.tc_solicitud
        SET
            codigo_cliente_captec = pn_codigo_cliente
        WHERE
                codigo_socio = pn_codigo_socio
            AND numero_identificacion = pv_cedula
            AND codigo_empresa = pn_codigo_empresa
            AND trunc(fecha_sistema) = to_char(sysdate, 'DD/MM/YYYY');

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al actualizar Codigo Cliente. ' || sqlerrm;
    END p_update_codigo_cliente_captec;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_obtener_codigo_cliente_captec (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_cedula         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.tc_solicitud
                         WHERE
                                 codigo_socio = pn_codigo_socio
                             AND numero_identificacion = pv_cedula
                             AND codigo_empresa = pn_codigo_empresa
                             AND trunc(fecha_sistema) = to_char(sysdate, 'DD/MM/YYYY');

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el Codigo Cliente. ' || sqlerrm;
    END p_obtener_codigo_cliente_captec;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_obtener_agencias (
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             s.codigo_sucursal    id,
                             upper(s.descripcion) name,
                             upper(s.direccion)   dir,
                             s.telefono,
                             upper(s.ciudad)      ciu,
                             upper(s.zona)        zona,
                             s.latitud,
                             s.longitud
                         FROM
                             coopcrea.sifv_sucursales s
                         WHERE
                                 s.codigo_sucursal <> 0
                             AND s.codigo_empresa = pn_codigo_empresa
                             AND s.codigo_sucursal NOT IN ( 15, 16, 17, 24 ) --SE OMITE POR PEDIDO DE JESSICA CAGUANA
                         ORDER BY
                             s.descripcion;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Agencias. ' || sqlerrm;
    END p_obtener_agencias;

 --===============================================================
 --===============================================================   

    PROCEDURE p_obtener_nombre_canal (
        pn_codigo_canal IN NUMBER,
        c_datos         OUT ref_cursor,
        pv_error        OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.conf_canal
                         WHERE
                             codigo_canal = pn_codigo_canal;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el nombre del canal. ' || sqlerrm;
    END p_obtener_nombre_canal;
    
  ---SE AGREGA 12/07/2022: PARA SERVICIOS DE TC
 --===============================================================
 --===============================================================

    PROCEDURE p_datos_tarjeta_activa (
        pn_codigo_empresa    IN NUMBER,
        pv_id_numero_tarjeta IN VARCHAR2,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             ta.*,
                             tcs.email,
                             tcs.numero_telefono_1            celular,
                             f_nombre_socio(tcs.codigo_socio) nombresocio,
                             tcs.primer_nombre
                             || ' '
                             || tcs.primer_apellido           nomnotificacionmari,
                             tcs.numero_identificacion        cedula
                         FROM
                             coopcrea.tc_tarjetas_activas ta
                             LEFT OUTER JOIN coopcrea.tc_solicitud        tcs ON tcs.codigo_socio = ta.codigo_socio
                         WHERE
                                 ta.estado_tarjeta = 0
                             AND ta.codigo_empresa = pn_codigo_empresa
                             AND ta.id_numero_tarjeta = pv_id_numero_tarjeta;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos de la Tarjeta de CrÈdito. ' || sqlerrm;
    END p_datos_tarjeta_activa;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_validar_socio (
        pn_codigo_empresa IN NUMBER,
        pv_cedula         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.socios s
                         WHERE
                                 s.codigo_empresa = pn_codigo_empresa
                             AND s.codigo_estado_soli = 1
                             AND s.mcli_numero_id = pv_cedula;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos del Socio. ' || sqlerrm;
    END p_validar_socio;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_valida_consulta_equifax (
        pv_cedula IN VARCHAR2,
        c_datos   OUT ref_cursor,
        pv_error  OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             cab.id_codigo_consulta,
                             cab.numero_id_consultada,
                             cab.tipo_identificacion,
                             cab.es_socio,
                             cab.fecha_consulta,
                             cab.codigo_canal,
                             c.descripcion_canal AS canal,
                             seg.resultadoevaluacion,
                             seg.modelo,
                             seg.segmentacion,
                             seg.tipodeproducto,
                             seg.capacidaddepago,
                             seg.cupoaprobado
                         FROM
                             coopcrea.eq360_cabecera_consultas     cab
                             LEFT OUTER JOIN coopcrea.eq360_resultado_segmentacion seg ON seg.id_codigo_consulta = cab.id_codigo_consulta
                             LEFT OUTER JOIN coopcrea.conf_canal                   c ON c.codigo_canal = cab.codigo_canal
                         WHERE
                                 cab.numero_id_consultada = pv_cedula
                             AND cab.fecha_consulta = (
                                 SELECT
                                     MAX(fecha_consulta)
                                 FROM
                                     coopcrea.eq360_cabecera_consultas
                                 WHERE
                                     numero_id_consultada = pv_cedula
                             )
                             AND c.codigo_canal IN ( 1, 3 );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos del Socio. ' || sqlerrm;
    END p_valida_consulta_equifax;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_contrato_tc (
        pv_codigo_lugar   IN VARCHAR2,
        pv_tipo_direccion IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS

        lv_nombre_socio  VARCHAR2(200) := '';
        lv_id            VARCHAR2(13) := '';
        ln_anio          NUMBER := 0;
        lv_mes           VARCHAR2(10) := '';
        ln_dias          NUMBER := 0;
        lv_provincia     VARCHAR2(100) := '';
        lv_ciudad        VARCHAR2(100) := '';
        lv_cod_pais      VARCHAR2(5) := '';
        lv_cod_provincia VARCHAR2(5) := '';
        lv_cod_ciudad    VARCHAR2(5) := '';
        ld_current_date  DATE := current_date;
        lv_contrato      CLOB := '';
    BEGIN
        SELECT
            contrato
        INTO lv_contrato
        FROM
            web_configuracion
        WHERE
            codigo = 16;

        SELECT
            CASE
                WHEN sing_tipopersona = 1 THEN
                    mcli_apellido_pat
                    || ' '
                    || mcli_apellido_mat
                    || ' '
                    || mcli_nombres
                ELSE
                    mcli_razon_social
            END nombre,
            mcli_numero_id
        INTO
            lv_nombre_socio,
            lv_id
        FROM
            socios
        WHERE
            codigo_socio = pn_codigo_socio;
        
        ---DIRECCION LUGAR ENTREGA: DOMICILIO O TRABAJO

        IF pv_tipo_direccion IN ( 'D', 'T' ) THEN
            SELECT
                substr(pv_codigo_lugar, 1, 2)
            INTO lv_cod_pais
            FROM
                dual;

            SELECT
                substr(pv_codigo_lugar, 3, 2)
            INTO lv_cod_provincia
            FROM
                dual;

            SELECT
                substr(pv_codigo_lugar, 5, 2)
            INTO lv_cod_ciudad
            FROM
                dual;

            SELECT
                descripcion
            INTO lv_provincia
            FROM
                coopcrea.sifv_provincia
            WHERE
                    codigo_pais = lv_cod_pais
                AND codigo_provincia = lv_cod_provincia;

            SELECT
                descripcion
            INTO lv_ciudad
            FROM
                coopcrea.sifv_ciudades
            WHERE
                    codigo_pais = lv_cod_pais
                AND codigo_provincia = lv_cod_provincia
                AND codigo_ciudad = lv_cod_ciudad;

        END IF;
       
       --DIRECCION LUGAR ENTREGA: AGENCIA

        IF pv_tipo_direccion = 'A' THEN
            SELECT
                pr.descripcion,
                upper(s.ciudad)
            INTO
                lv_provincia,
                lv_ciudad
            FROM
                coopcrea.sifv_sucursales s
                LEFT OUTER JOIN coopcrea.sifv_provincia  pr ON pr.codigo_pais = s.codigo_pais
                                                              AND pr.codigo_provincia = s.codigo_provincia
            WHERE
                s.codigo_sucursal = pv_codigo_lugar;

        END IF;

        SELECT
            to_char(ld_current_date, 'DD')
        INTO ln_dias
        FROM
            dual;

        SELECT
            to_char(ld_current_date, 'YYYY')
        INTO ln_anio
        FROM
            dual;

        SELECT
            to_char(ld_current_date, 'Month', 'NLS_DATE_LANGUAGE = spanish')
        INTO lv_mes
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&DIAS&', ln_dias)
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&MES&', lv_mes)
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&ANIO&', to_char(ln_anio))
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&NOMBRE_SOCIO&', to_char(lv_nombre_socio))
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&CEDULA&', to_char(lv_id))
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&CIUDAD&', to_char(lv_ciudad))
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&PROVINCIA&', to_char(lv_provincia))
        INTO lv_contrato
        FROM
            dual;

        OPEN c_contrato FOR SELECT
                               lv_contrato contrato
                           FROM
                               dual;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL.. ' || sqlerrm;
    END p_contrato_tc;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_datos_solicitud_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             coopcrea.tc_solicitud_tc
                         WHERE
                                 codigo_socio = pn_codigo_socio
                             AND codigo_empresa = pn_codigo_empresa;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos de la Solicitud TC ' || sqlerrm;
    END p_datos_solicitud_tc;
    
 --===============================================================
 --===============================================================

    PROCEDURE p_validaciones_presolicitud_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS

        ln_anios_edad    NUMBER := 0;
        ln_meses_edad    NUMBER := 0;
        ln_dias_edad     NUMBER := 0;
        ln_cod_pais      NUMBER := 0;
        ln_dias_mora     NUMBER(16, 0) := 0;
        ln_valor_detcred NUMBER(16, 2) := NULL;
        lv_vinculado     VARCHAR2(1) := '';
        lv_msg_edad      VARCHAR2(300) := '';
        lv_msg_vinculado VARCHAR2(300) := '';
        lv_msg_extrajero VARCHAR2(300) := '';
        lv_msg_deudor    VARCHAR2(300) := '';
        lv_msg_garante   VARCHAR2(300) := '';
        lv_numero_cedula VARCHAR2(13) := '';
        lv_mensajeria    VARCHAR2(2000) := NULL; --MENSAJE QUE ALMACENA VINCULADOS

    BEGIN
        BEGIN
            SELECT
                f_calcula_edad_anios(s.mcli_fecnaci, sysdate),
                f_calcula_edad_meses(s.mcli_fecnaci, sysdate),
                f_calcula_edad_dias(s.mcli_fecnaci, sysdate),
                substr(s.mcli_lugnaci, 1, 2),
                s.mcli_numero_id
            INTO
                ln_anios_edad,
                ln_meses_edad,
                ln_dias_edad,
                ln_cod_pais,
                lv_numero_cedula
            FROM
                socios s
            WHERE
                    s.codigo_estado_soli = 1
                AND s.codigo_socio = pn_codigo_socio
                AND s.codigo_empresa = pn_codigo_empresa;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de obtener los datos del Socio ' || sqlerrm;
                RETURN;
        END;
       
       --/********** VINCULADOS **********\
       --Verifica si el socio es familiar de algun empleado de la Cooperativa
        p_verifica_familiar_empl(pn_codigo_socio, lv_numero_cedula, lv_mensajeria, pv_error);
        IF pv_error IS NULL THEN
            IF lv_mensajeria IS NOT NULL THEN
                lv_msg_vinculado := lv_mensajeria;
            ELSE
                lv_mensajeria := '';
            END IF;
        END IF;

       --Verifica si el conyuge tiene vinculacion
        p_verifica_vincula_conyuge(pn_codigo_socio, 'S', lv_mensajeria, pv_error);
        IF pv_error IS NULL THEN
            IF lv_mensajeria IS NOT NULL THEN
                lv_msg_vinculado := lv_mensajeria;
            ELSE
                lv_mensajeria := '';
            END IF;
        END IF;
       
        ---VALIDACION DEUDOR Y SI EL CREDITO ESTA VENCIDO
        BEGIN
            FOR c IN (
                SELECT
                    numero_credito
                FROM
                    cred_creditos
                WHERE
                        codigo_socio = pn_codigo_socio
                    AND estado_cred = 'L'
                    AND codigo_empresa = pn_codigo_empresa
            ) LOOP
                ln_dias_mora := 0;
 
               ---CALCULA LOS DIAS MORA Y EL VALOR DE LA DEUDA (DEUDOR)
                SELECT
                    MAX(a.diasmoracal),
                    SUM(a.capitalcal + a.interescal + nvl(a.interes_1, 0) + a.moracal + f_valor_seguro_desgravamen(a.numero_credito, a.
                    ordencal, a.rubroscal) + nvl(a.gestion_cobro, 0))
                INTO
                    ln_dias_mora,
                    ln_valor_detcred
                FROM
                    cred_tabla_amortiza_variable a,
                    cred_creditos                b
                WHERE
                        a.numero_credito = b.numero_credito
                    AND a.codigo_empresa = b.codigo_empresa
                    AND a.estadocal = 'P'
                    AND b.codigo_socio = pn_codigo_socio
                    AND a.numero_credito = c.numero_credito
                    AND a.diasmoracal >= 1
                    AND b.estado_cred = 'L'
                    AND a.codigo_empresa = pn_codigo_empresa;

                IF ln_dias_mora >= 1 THEN
                    lv_msg_deudor := 'Estimado socio, su solicitud no puede ser procesada Ud. mantiene deudas pendientes.';
                END IF;
            END LOOP;
        END;
       
       ---VALIDACION GARANTE Y SI EL CREDITO ESTA VENCIDO
        BEGIN
            FOR g IN (
                SELECT
                    a.numero_credito
                FROM
                    cred_creditos              a,
                    cred_garantias_fiduciarias gar
                WHERE
                        gar.codigo_socio_garante = pn_codigo_socio
                    AND a.estado_cred = 'L'
                    AND a.codigo_empresa = pn_codigo_empresa
                    AND gar.numero_credito = a.numero_credito
                    AND gar.codigo_empresa = pn_codigo_empresa
            ) LOOP
                ln_dias_mora := 0;
                SELECT
                    MAX(a.diasmoracal),
                    SUM(a.capitalcal + a.interescal + nvl(a.interes_1, 0) + a.moracal + f_valor_seguro_desgravamen(a.numero_credito, a.
                    ordencal, a.rubroscal) + nvl(a.gestion_cobro, 0))
                INTO
                    ln_dias_mora,
                    ln_valor_detcred
                FROM
                    cred_tabla_amortiza_variable a,
                    cred_creditos                b,
                    cred_garantias_fiduciarias   gar
                WHERE
                        a.numero_credito = b.numero_credito
                    AND a.codigo_empresa = b.codigo_empresa
                    AND a.estadocal = 'P'
                    AND gar.codigo_socio_garante = pn_codigo_socio
                    AND a.numero_credito = g.numero_credito
                    AND a.diasmoracal >= 1
                    AND b.estado_cred = 'L'
                    AND a.codigo_empresa = pn_codigo_empresa
                    AND gar.codigo_empresa = pn_codigo_empresa;

                IF ln_dias_mora >= 1 THEN
                    lv_msg_garante := 'Estimado socio, su solicitud no puede ser procesada Ud. mantiene garantÌas pendientes';
                END IF;
            END LOOP;
        END;

        --VALIDACION EDAD
        IF ln_anios_edad < 18 THEN
            lv_msg_edad := 'Estimado socio, su solicitud no puede ser procesada comunÌquese con nuestro contact center 075005500.';
        ELSIF ( ln_anios_edad >= 70 ) OR (
            ln_anios_edad >= 70
            AND ln_dias_edad >= 1
        ) THEN
            lv_msg_edad := 'Estimado socio, su solicitud no puede ser procesada comunÌquese con nuestro contact center 075005500.';
        END IF;
  
        --VALIDACION VINCULADOS
        IF length(lv_msg_vinculado) > 0 THEN
            lv_msg_vinculado := 'Socio vinculado, por favor acÈrquese a nuestras oficinas.';
        END IF;
  
        --VALIDACION PAIS DE NACIMIENTO
        IF ln_cod_pais <> 01 THEN
            lv_msg_extrajero := 'Su solicitud no puede ser procesada, por favor acÈrquese a nuestras oficinas.';
        END IF;
        
        --RESPUESTA DE VALIDACIONES
        OPEN c_datos FOR SELECT
                             id,
                             mensaje
                         FROM
                             (
                                 SELECT
                                     'EDAD'      AS id,
                                     lv_msg_edad AS mensaje
                                 FROM
                                     dual
                                 UNION ALL
                                 SELECT
                                     'VINCULADO'      AS id,
                                     lv_msg_vinculado AS mensaje
                                 FROM
                                     dual
                                 UNION ALL
                                 SELECT
                                     'EXTRANJERO'     AS id,
                                     lv_msg_extrajero AS mensaje
                                 FROM
                                     dual
                                 UNION ALL
                                 SELECT
                                     'DEUDOR'      AS id,
                                     lv_msg_deudor AS mensaje
                                 FROM
                                     dual
                                 UNION ALL
                                 SELECT
                                     'GARANTE'      AS id,
                                     lv_msg_garante AS mensaje
                                 FROM
                                     dual
                             );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener las validaciones de Presolicitud TC ' || sqlerrm;
    END p_validaciones_presolicitud_tc;
    
 --===============================================================
 --===============================================================
    PROCEDURE p_valida_solicitud_socio (
        pn_codigo_socio    IN NUMBER,
        pn_codigo_empresa  IN NUMBER,
        pn_tiene_solicitud OUT NUMBER
    ) IS
        ln_existe NUMBER := 0;
    BEGIN
        BEGIN
            SELECT
                COUNT(*)
            INTO ln_existe
            FROM
                coopcrea.tc_solicitud_tc
            WHERE
                    codigo_socio = pn_codigo_socio
                AND codigo_empresa = pn_codigo_empresa;

        EXCEPTION
            WHEN OTHERS THEN
                ln_existe := 0;
        END;

        IF ln_existe > 0 THEN
            pn_tiene_solicitud := 1;
        ELSE
            pn_tiene_solicitud := 0;
        END IF;

    END p_valida_solicitud_socio;
    
 --===============================================================
 --===============================================================
    PROCEDURE p_obtiene_fexpiracion_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_id_tarjeta     IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             ta.codigo_socio,
                             ta.id_numero_tarjeta,
                             mtc.fechaexpira,
                             substr(mtc.fechaexpira, 0, 4) AS anio_expira,
                             substr(mtc.fechaexpira, 5, 2) AS mes_expira,
                             mtc.estado_tarjeta,
                             mtc.estado_cuenta,
                             mtc.estadostar_desc,
                             mtc.estadoscta_desc
                         FROM
                                  coopcrea.tc_maestro_tarjetas_credito mtc
                             INNER JOIN coopcrea.tc_tarjetas_activas ta ON ta.id_numero_tarjeta = mtc.ta_tarjeta
                         WHERE
                                 ta.codigo_socio = pn_codigo_socio
                             AND ta.codigo_empresa = pn_codigo_empresa
                             AND ta.estado_tarjeta = 0
                             AND ta.id_numero_tarjeta = pv_id_tarjeta
                             AND mtc.secuencia_carga = (
                                 SELECT
                                     MAX(secuencia_carga)
                                 FROM
                                     tc_maestro_tarjetas_credito
                                 WHERE
                                     ta_tarjeta = ta.id_numero_tarjeta
                             );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener informaciÛn de la Tarjeta de CrÈdito ' || sqlerrm;
    END p_obtiene_fexpiracion_tc;
    
 --===============================================================
 --===============================================================
    PROCEDURE p_obtener_html (
        pn_codigo_doc IN NUMBER,
        c_contrato    OUT ref_cursor,
        pv_error      OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_contrato FOR SELECT
                                contrato
                            FROM
                                web_configuracion
                            WHERE
                                codigo = pn_codigo_doc;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL... ' || sqlerrm;
    END p_obtener_html;
    
 --===============================================================
 --===============================================================
    PROCEDURE p_obtener_paises (
        c_datos  OUT ref_cursor,
        pv_error OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             sifv_pais
                         WHERE
                             codigo_pais <> 1
                         ORDER BY
                             descripcion;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - LISTADO PAISES... ' || sqlerrm;
    END p_obtener_paises;

  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_movimientos_tc (
        pv_finicio      IN VARCHAR2,
        pv_ffinal       IN VARCHAR2,
        pn_codigo_socio IN NUMBER,
        c_datos         OUT ref_cursor,
        pv_error        OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT DISTINCT
                             ( a.num_registro ),
                             a.ftransaccion,
                             a.debitocredito,
                             a.descripcion,
                             a.valor,
                             a.lote,
                             a.secuencia,
                             upper(a.trxrazonnumdoc) AS trxrazonnumdoc,
                             a.abreviatura,
                             a.numcuotaspactadas,
                             a.saldodiferido,
                             a.numcuotascargadas,
                             upper(a.tipodiferido)   AS tipodiferido,
                             a.id_numero_tarjeta,
                             a.estado_tarjeta
                         FROM
                             (
                                 SELECT
                                     to_date(tmdt.fechtrans, 'yyyymmdd') AS ftransaccion,
                                     CASE
                                         WHEN tmdt.abreviatura = 'PAGO'  THEN
                                             'C'
                                         WHEN tmdt.abreviatura = 'CONS.' THEN
                                             'D'
                                         WHEN tmdt.abreviatura = 'N/D'   THEN
                                             'D'
                                         WHEN tmdt.abreviatura = 'N/C'   THEN
                                             'C'
                                         WHEN tmdt.abreviatura = 'DEFE'  THEN
                                             'D'
                                         ELSE
                                             ''
                                     END                                 debitocredito,
                                     tmdt.descripcion,
                                     tmdt.montototaltrx                  AS valor,
                                     '0'                                 AS lote,
                                     '0'                                 AS secuencia,
                                     ta.codigo_socio,
                                     tmdt.trxrazonnumdoc,
                                     tmdt.abreviatura,
                                     tmdt.numcuotaspactadas,
                                     tmdt.saldodiferido,
                                     tmdt.numcuotascargadas,
                                     tmdt.tipodiferido,
                                     tmdt.num_registro,
                                     ta.id_numero_tarjeta,
                                     ta.estado_tarjeta
                                 FROM
                                          coopcrea.tc_maestro_diario_transac tmdt
                                     INNER JOIN coopcrea.tc_tarjetas_activas ta ON ta.id_numero_tarjeta = tmdt.tarjeta
                                                                                   --AND ta.estado_tarjeta = 0
                             ) a
                         WHERE
                             a.ftransaccion BETWEEN to_date(pv_finicio, 'dd/mm/yyyy') AND to_date(pv_ffinal, 'dd/mm/yyyy')
                             AND a.codigo_socio = pn_codigo_socio
                         ORDER BY
                             a.ftransaccion DESC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - LISTADO MOVIMIENTOS TC... ' || sqlerrm;
    END p_obtener_movimientos_tc;

  --===============================================================
  --===============================================================
    PROCEDURE p_graba_calificacion_equifax (
        pn_codigo_empresa         IN NUMBER,
        pn_codigo_socio           IN NUMBER,
        pn_numero_solicitud       IN NUMBER,
        pv_resultado_evaluacion   IN VARCHAR2,
        pv_modelo                 IN VARCHAR2,
        pv_segmentacion           IN VARCHAR2,
        pv_ingresos               IN VARCHAR2,
        pv_resta_gasto_financiero IN VARCHAR2,
        pv_capacidad_pago         IN VARCHAR2,
        pv_modelo_tarjeta         IN VARCHAR2,
        pv_cupo_sugerido          IN VARCHAR2,
        pn_score_deudor           IN NUMBER,
        pv_codigoerror            OUT VARCHAR2
    ) IS
    BEGIN
        DELETE FROM tc_calificacion_equifax
        WHERE
                codigo_socio = pn_codigo_socio
            AND numero_solicitud = pn_numero_solicitud
            AND codigo_empresa = pn_codigo_empresa;

        INSERT INTO tc_calificacion_equifax VALUES (
            pn_numero_solicitud,
            pn_codigo_empresa,
            pn_codigo_socio,
            pv_resultado_evaluacion,
            pv_modelo,
            pv_segmentacion,
            pv_ingresos,
            pv_resta_gasto_financiero,
            pv_capacidad_pago,
            pv_modelo_tarjeta,
            pv_cupo_sugerido,
            pn_score_deudor
        );

    EXCEPTION
        WHEN OTHERS THEN
            pv_codigoerror := 'Error ' || sqlerrm;
    END p_graba_calificacion_equifax;
    
  --===============================================================
  --===============================================================
    PROCEDURE p_datos_solicitud_negada (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             cab.codigo_socio,
                             s.mcli_numero_id,
                             s.mcli_nombres
                             || ' '
                             || s.mcli_apellido_pat
                             || ' '
                             || s.mcli_apellido_mat AS socio,
                             cab.fecha_consulta     AS fecha_consulta_equifax,
                             seg.resultadoevaluacion,
                             seg.segmentacion,
                             tes.fecha_sistema      fecha_negacacion,
                             tes.estado_cred,
                             tes.numero_solicitud
                         FROM
                                  coopcrea.eq360_cabecera_consultas cab
                             INNER JOIN coopcrea.socios                       s ON s.codigo_socio = cab.codigo_socio
                             INNER JOIN coopcrea.eq360_resultado_segmentacion seg ON seg.id_codigo_consulta = cab.id_codigo_consulta
                             INNER JOIN coopcrea.tc_solicitud_tc              tst ON tst.codigo_socio = cab.codigo_socio
                                                                        AND tst.estado_cred = 'N'
                                                                        AND tst.fecha_sistema = (
                                 SELECT
                                     MAX(fecha_sistema)
                                 FROM
                                     coopcrea.tc_solicitud_tc
                                 WHERE
                                         codigo_socio = cab.codigo_socio
                                     AND estado_cred = 'N'
                             )
                             INNER JOIN tc_estados_solicitud_tc               tes ON tes.codigo_socio = cab.codigo_socio
                                                                       AND tes.estado_cred = 'N'
                                                                       AND tes.modulo = 'SO'
                                                                       AND tes.fecha_sistema = (
                                 SELECT
                                     MAX(fecha_sistema)
                                 FROM
                                     tc_estados_solicitud_tc
                                 WHERE
                                         codigo_socio = tst.codigo_socio
                                     AND estado_cred = 'N'
                                     AND modulo = 'SO'
                             )
                         WHERE
                             cab.codigo_canal IN ( 1, 3 )
                             AND cab.fecha_consulta = (
                                 SELECT
                                     MAX(fecha_consulta)
                                 FROM
                                     coopcrea.eq360_cabecera_consultas
                                 WHERE
                                     numero_id_consultada = cab.numero_id_consultada
                             )
                             AND cab.codigo_socio = pn_codigo_socio
                             AND cab.codigo_empresa = pn_codigo_empresa;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - SOLICITUD NEGADA... ' || sqlerrm;
    END p_datos_solicitud_negada;

END pk_servicios_web_tc;