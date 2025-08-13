--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 09-MAYO-2022
-- Descripcion: Ejecución de Procedimientos, Implementación de solicitud de TC por APP
---------------------------------------

spool Procedures_SolicitudTC_APP.log

/*--------------------------------------------------------------------------------------------------------------------------
                                    NUEVO PK PARA PROCESO DE TARJETAS DE CREDITO
*--------------------------------------------------------------------------------------------------------------------------*/

/********************************************************************************
                        DECLARACION PK_SERVICIOS_WEB_TC
********************************************************************************/
CREATE OR REPLACE PACKAGE coopcrea.pk_servicios_web_tc AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 09-05-2022
    TYPE ref_cursor IS REF CURSOR;
    
  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_consulta_parametro_sistema_por_canal (
        pn_codigo_empresa       IN NUMBER,
        pv_id_parametro_sistema IN VARCHAR2,
        pn_codigo_canal         IN NUMBER, --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
        pn_codigo_producto      IN NUMBER,
        c_datos                 OUT ref_cursor,
        pv_error                OUT VARCHAR2
    );
 
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_verifica_tc_socios (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_datos_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_nombreplastico_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_direcciones_socio (
        pv_tipo_direccion IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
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
        pv_error                  OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_update_codigo_cliente_captec (
        pn_codigo_cliente IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_cedula         IN VARCHAR2,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_codigo_cliente_captec (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_cedula         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_agencias(
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_nombre_canal (
        pn_codigo_canal   IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
END pk_servicios_web_tc;                      
                   

                   
/********************************************************************************
                        BODY PK_SERVICIOS_WEB_TC
********************************************************************************/
CREATE OR REPLACE PACKAGE BODY coopcrea.pk_servicios_web_tc AS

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
            pv_error := 'Error al obtener los datos de la Tarjeta de Crédito del Socio. ' || sqlerrm;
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
                                     f_separa_nombres(mcli_nombres, 1) nombre1,
                                     f_separa_nombres(mcli_nombres, 2) nombre2,
                                     mcli_fecnaci,
                                     email,
                                     decode(codigo_estado_civil, 1, 'C', 2, 'S',
                                            4, 'V', 3, 'D', 5,
                                            'UL')                      estado_civil,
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
                                     )                                 total_ingresos,
                                     sd.mcli_lugar_dir,
                                     substr(sd.mcli_lugar_dir, 1, 2)   codpais,
                                     substr(sd.mcli_lugar_dir, 3, 2)   codciudad,
                                     substr(sd.mcli_lugar_dir, 5, 2)   codprovincia,
                                     substr(sd.mcli_lugar_dir, 7, 2)   codparroquia,
                                     snc.numero                        AS celular,
                                     snc.compania                      AS operadora,
                                     spn.codigo_ocupacion              codigo_actividad_economica,
                                     acts.descripcion                  nombre_actividad_economica,
                                     acts.homologacion_captec          codigo_act_eco_captec,
                                     sd.mcli_calle_prin
                                     || ' - '
                                     || sd.mcli_calle_secu             direccion_domicilio,
                                     sd.mcli_calle_prin,
                                     sd.mcli_calle_secu,
                                     sd.mcli_numerocasa,
                                     sd.mcli_sector,
                                     stp.direccion                     direccion_trabajo,
                                     sd.mcli_telefonos                 telefono
                                 FROM
                                     socios                               a
                                     LEFT OUTER JOIN coopcrea.socios_direcciones          sd ON sd.codigo_socio = a.codigo_socio
                                     LEFT OUTER JOIN coopcrea.socios_numeros_cel          snc ON snc.codigo_socio = a.codigo_socio
                                                                                        AND snc.num_reg = 1
                                     LEFT OUTER JOIN coopcrea.socios_solisoc_pers_natural spn ON spn.codigo_socio = a.codigo_socio
                                                                                                 AND spn.codigo_empresa = a.codigo_empresa
                                     LEFT OUTER JOIN coopcrea.conf_activ_eco_socio        acts ON acts.codigo = spn.codigo_ocupacion
                                                                                           AND acts.nivel = 1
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
    BEGIN
        OPEN c_datos FOR SELECT
                             ROWNUM id,
                             nombreplastico
                         FROM
                             (
                                 SELECT
                                     f_separa_nombres(mcli_nombres, 1)
                                     || ' '
                                     || mcli_apellido_pat nombreplastico
                                 FROM
                                     coopcrea.socios
                                 WHERE
                                         codigo_socio = pn_codigo_socio
                                     AND codigo_empresa = pn_codigo_empresa
                                 UNION ALL
                                 SELECT
                                     f_separa_nombres(mcli_nombres, 2)
                                     || ' '
                                     || mcli_apellido_pat nombreplastico
                                 FROM
                                     coopcrea.socios
                                 WHERE
                                         codigo_socio = pn_codigo_socio
                                     AND codigo_empresa = pn_codigo_empresa
                                 UNION ALL
                                 SELECT
                                     f_separa_nombres(mcli_nombres, 1)
                                     || ' '
                                     || mcli_apellido_pat
                                     || ' '
                                     || substr(mcli_apellido_mat, 1, 1) nombreplastico
                                 FROM
                                     coopcrea.socios
                                 WHERE
                                         codigo_socio = pn_codigo_socio
                                     AND codigo_empresa = pn_codigo_empresa
                                 UNION ALL
                                 SELECT
                                     f_separa_nombres(mcli_nombres, 2)
                                     || ' '
                                     || mcli_apellido_pat
                                     || ' '
                                     || substr(mcli_apellido_mat, 1, 1) nombreplastico
                                 FROM
                                     coopcrea.socios
                                 WHERE
                                         codigo_socio = pn_codigo_socio
                                     AND codigo_empresa = pn_codigo_empresa
                             );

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
                                 codigo_socio,
                                 codigo_empresa,
                                 mcli_lugar_dir,
                                 mcli_calle_prin AS calle_principal,
                                 mcli_numerocasa AS numeracion,
                                 mcli_calle_secu AS calle_secundaria,
                                 mcli_barrio     AS referencia
                             FROM
                                 coopcrea.socios_direcciones
                             WHERE
                                     codigo_socio = pn_codigo_socio
                                 AND codigo_empresa = pn_codigo_empresa;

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
                                 AND codigo_empresa = pn_codigo_empresa;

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
            codigo_lugar_direccion
        ) VALUES (
            pn_codigo_empresa,
            pn_codigo_socio,
            pv_codigo_lugar,
            pv_calle_prin,
            pv_calle_sec,
            pv_numero_casa,
            pv_referencia,
            pv_codigo_lugar_direccion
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
                             AND s.codigo_sucursal NOT IN ( 30, 15, 34, 33, 31, 16, 17, 32, 24 ) --SE OMITE POR PEDIDO DE JESSICA CAGUANA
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

END pk_servicios_web_tc;
  
prompt Done. 
spool off