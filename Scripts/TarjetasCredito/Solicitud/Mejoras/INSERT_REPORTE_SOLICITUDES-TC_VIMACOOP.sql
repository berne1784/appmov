INSERT INTO coopcrea.capta_grupos_reporteador (codigo_grupo, nombre_grupo) VALUES ('972','TARJETAS DE CREDITO');

-- Procedimiento 
declare 
  -- Variable Local
  i clob;
  
begin
  -- Variable
  i := 'SELECT
    fecha_consulta    "FECHA SOLICITUD",
    identificacion,
    nombres,
    estado            "ESTADO DE SOLICITUD",
    telefono,
    descripcion_canal "CANAL DE SOLICITUD",
    sucursal,
    cupoaprobado      "CUPO APROBADO",
    id_numero_tarjeta "ID TARJETA",
    nombre_plastico   "NOMBRE PLASTICO",
    codigo_lugar_direccion,
    mcli_calle_prin   "CALLE PRINCIPAL",
    mcli_calle_secu   "CALLE SECUNDARIA",
    mcli_numerocasa   "NUMERO CASA",
    mcli_sector       "REFERENCIA"
FROM
    (
        SELECT
            cab.fecha_consulta,
            s.mcli_numero_id  "IDENTIFICACION",
            s.mcli_apellido_pat
            || '' ''
            || s.mcli_apellido_mat
            || '' ''
            || s.mcli_nombres nombres,
            CASE
                WHEN seg.resultadoevaluacion = ''0'' THEN
                    ''ANALISTA SIN INFORMACION''
                WHEN seg.resultadoevaluacion = ''1'' THEN
                    ''ANALISTA''
                WHEN seg.resultadoevaluacion = ''2'' THEN
                    ''APROBADO''
                WHEN seg.resultadoevaluacion = ''3'' THEN
                    ''RECHAZADO''
                ELSE
                    ''''
            END               estado,
            snc.numero        telefono,
            c.descripcion_canal,
            suc.descripcion   sucursal,
            seg.cupoaprobado,
            tta.id_numero_tarjeta,
            tta.nombre_plastico,
            tdet.codigo_lugar_direccion,
            tdet.mcli_calle_prin,
            tdet.mcli_calle_secu,
            tdet.mcli_numerocasa,
            tdet.mcli_sector
        FROM
            coopcrea.eq360_cabecera_consultas     cab
            LEFT OUTER JOIN coopcrea.eq360_resultado_segmentacion seg ON seg.id_codigo_consulta = cab.id_codigo_consulta
                                                                         AND seg.numero_id_consultada = cab.numero_id_consultada
            LEFT OUTER JOIN coopcrea.socios                       s ON s.codigo_socio = cab.codigo_socio
                                                 AND s.codigo_empresa = 1
            LEFT OUTER JOIN coopcrea.socios_numeros_cel           snc ON snc.codigo_socio = s.codigo_socio
                                                               AND snc.num_reg = 1
            LEFT OUTER JOIN coopcrea.conf_canal                   c ON c.codigo_canal = cab.codigo_canal
            LEFT OUTER JOIN coopcrea.sifv_sucursales              suc ON suc.codigo_sucursal = cab.codigo_sucursal
                                                            AND suc.codigo_empresa = 1
            LEFT OUTER JOIN coopcrea.tc_tarjetas_activas          tta ON tta.codigo_socio = cab.codigo_socio
                                                                AND tta.codigo_empresa = 1
            LEFT OUTER JOIN coopcrea.tc_direcciones_entrega_tar   tdet ON tdet.codigo_socio = cab.codigo_socio
                                                                        AND tdet.codigo_empresa = 1
        WHERE
            seg.resultadoevaluacion IN ( ''0'', ''1'', ''3'' )
            AND trunc(cab.fecha_consulta) >= &fecha_ini&
            AND trunc(cab.fecha_consulta) <= &fecha_fin&
            
        --APROBADOS
        UNION ALL 
        SELECT
            cab.fecha_consulta,
            s.mcli_numero_id  "IDENTIFICACION",
            s.mcli_apellido_pat
            || '' ''
            || s.mcli_apellido_mat
            || '' ''
            || s.mcli_nombres nombres,
            CASE
                WHEN seg.resultadoevaluacion = ''0'' THEN
                    ''ANALISTA SIN INFORMACION''
                WHEN seg.resultadoevaluacion = ''1'' THEN
                    ''ANALISTA''
                WHEN seg.resultadoevaluacion = ''2'' THEN
                    ''APROBADO''
                WHEN seg.resultadoevaluacion = ''3'' THEN
                    ''RECHAZADO''
                ELSE
                    ''''
            END               estado,
            snc.numero        telefono,
            c.descripcion_canal,
            suc.descripcion   sucursal,
            seg.cupoaprobado,
            tta.id_numero_tarjeta,
            tta.nombre_plastico,
            tdet.codigo_lugar_direccion,
            tdet.mcli_calle_prin,
            tdet.mcli_calle_secu,
            tdet.mcli_numerocasa,
            tdet.mcli_sector
        FROM
            coopcrea.eq360_cabecera_consultas     cab
            LEFT OUTER JOIN coopcrea.eq360_resultado_segmentacion seg ON seg.id_codigo_consulta = cab.id_codigo_consulta
                                                                         AND seg.numero_id_consultada = cab.numero_id_consultada
            LEFT OUTER JOIN coopcrea.socios                       s ON s.codigo_socio = cab.codigo_socio
                                                 AND s.codigo_empresa = 1
            LEFT OUTER JOIN coopcrea.socios_numeros_cel           snc ON snc.codigo_socio = s.codigo_socio
                                                               AND snc.num_reg = 1
            LEFT OUTER JOIN coopcrea.conf_canal                   c ON c.codigo_canal = cab.codigo_canal
            LEFT OUTER JOIN coopcrea.sifv_sucursales              suc ON suc.codigo_sucursal = cab.codigo_sucursal
                                                            AND suc.codigo_empresa = 1
            LEFT OUTER JOIN coopcrea.tc_tarjetas_activas          tta ON tta.codigo_socio = cab.codigo_socio
                                                                AND tta.codigo_empresa = 1
            LEFT OUTER JOIN coopcrea.tc_direcciones_entrega_tar   tdet ON tdet.codigo_socio = cab.codigo_socio
                                                                        AND tdet.codigo_empresa = 1
        WHERE
                seg.resultadoevaluacion = ''2''
            AND tta.cupo <> 0
            AND trunc(cab.fecha_consulta) >= &fecha_ini&
            AND trunc(cab.fecha_consulta) <= &fecha_fin&
    ) a
ORDER BY
    nombres';

INSERT INTO coopcrea.conf_consultas_reporteador (
    nombre_reporte,
    consulta_sql,
    titulo_reporte,
    codigo_grupo,
    orden
) VALUES ('REPORTE DE SOLICITUDES DE TARJETA DE CREDITO', i, 'REPORTE DE SOLICITUDES DE TARJETA DE CREDITO','972', 1);