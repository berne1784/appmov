
	SELECT
    tsd.segd_fecha_aceptacion,
    s.mcli_numero_id,
    coopcrea.f_nombre_socio(s.codigo_socio) nombrecompleto,
    (
        SELECT
            cl.descripcion_canal
        FROM
            coopcrea.conf_canal cl
        WHERE
            codigo_canal = tsd.segd_codigo_canal
    ) canal,
    tsd.segd_sistema_operativo,
    tsd.segd_imei,
    (
        SELECT
            decode(a.estado, 0, 'Normal', 1, 'Cancelada por cliente',
                   2, 'Cancelada por emisor', 3, 'Cliente no desea', 4,
                   'Extraviada', 5, 'Robada', 6, 'Fraude',
                   9, 'Error impresion', 99, 'Bloqueo temporal') estado
        FROM
            (
                SELECT
                    CAST(estado_tarjeta AS INT) estado
                FROM
                    tc_maestro_tarjetas_credito tmtc
                WHERE
                        cl_identifica = s.mcli_numero_id
                    AND tmtc.ta_tarjeta = (
                        SELECT
                            id_numero_tarjeta
                        FROM
                            tc_tarjetas_activas
                        WHERE
                                codigo_socio = s.codigo_socio
                            AND secuencia_tarjeta_coop = (
                                SELECT
                                    MAX(secuencia_tarjeta_coop)
                                FROM
                                    tc_tarjetas_activas
                                WHERE
                                    codigo_socio = s.codigo_socio
                            )
                    )
                    AND ROWNUM = 1
                ORDER BY
                    secuencia_carga DESC
            ) a
    )                 estadotc
FROM
         coopcrea.tc_seguro_desgravamen tsd
    INNER JOIN coopcrea.socios s ON s.codigo_socio = tsd.segd_codigo_socio
                                    AND s.codigo_empresa = 1
WHERE
        tsd.segd_estado_aceptacion = 'A'
    AND segd_codigo_empresa = 1;