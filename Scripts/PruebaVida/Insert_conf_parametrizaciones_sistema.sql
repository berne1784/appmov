--------------------------------------------------------------------------------
-- Autor: Ing. Andres Guachun
-- Fecha creacion: 30/08/2023
-- Descripcion: Validacion de prueba de vida y registro civil
--------------------------------------------------------------------------------

--------------------------------------------------------------------------------
--     Nuevo Parametro para habilitar la prueba de vida
--------------------------------------------------------------------------------
INSERT INTO coopcrea.conf_parametrizaciones_sistema (
    codigo_parametrizacion_sistema,
    fdesde,
    id_parametro_sistema,
    tipo,
    vtexto,
    vnumero,
    vfecha,
    fhasta,
    descripcion,
    codigo_canal,
    codigo_producto,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera
) VALUES (
    (select nvl(max(codigo_parametrizacion_sistema),0) + 1 from coopcrea.conf_parametrizaciones_sistema),
    systimestamp,
    'PRUEBA_VIDA_HABILITA',
    'T',
    'HABILITA:0',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Parametrizacion para habilitar la prueba de vida',
    1,
    103,
    1,
    1,
    5
);

--------------------------------------------------------------------------------
--     Nuevo Parametro para habilitar registro civil
--------------------------------------------------------------------------------
INSERT INTO coopcrea.conf_parametrizaciones_sistema (
    codigo_parametrizacion_sistema,
    fdesde,
    id_parametro_sistema,
    tipo,
    vtexto,
    vnumero,
    vfecha,
    fhasta,
    descripcion,
    codigo_canal,
    codigo_producto,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera
) VALUES (
    (select nvl(max(codigo_parametrizacion_sistema),0) + 1 from coopcrea.conf_parametrizaciones_sistema),
    systimestamp,
    'REGISTRO_CIVIL_HABILITA',
    'T',
    'HABILITA:0',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Parametrizacion para habilitar la revision con ',
    1,
    103,
    1,
    1,
    5
);


--------------------------------------------------------------------------------
--     Nuevo Meses Para actualizacion Registro Civil
--------------------------------------------------------------------------------

INSERT INTO coopcrea.conf_parametrizaciones_sistema (
    codigo_parametrizacion_sistema,
    fdesde,
    id_parametro_sistema,
    tipo,
    vtexto,
    vnumero,
    vfecha,
    fhasta,
    descripcion,
    codigo_canal,
    codigo_producto,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera
) VALUES (
    (select nvl(max(codigo_parametrizacion_sistema),0) + 1 from coopcrea.conf_parametrizaciones_sistema),
    systimestamp,
    'MESES_REGISTRO_CIVIL',
    'T',
    '',
    1,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Meses de espera para la actualizacion del registro civil',
    1,
    103,
    1,
    1,
    5
);

--------------------------------------------------------------------------------
--     URL de servicio de revision de vida
--------------------------------------------------------------------------------

INSERT INTO coopcrea.conf_parametrizaciones_sistema (
    codigo_parametrizacion_sistema,
    fdesde,
    id_parametro_sistema,
    tipo,
    vtexto,
    vnumero,
    vfecha,
    fhasta,
    descripcion,
    codigo_canal,
    codigo_producto,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera
) VALUES (
    (select nvl(max(codigo_parametrizacion_sistema),0) + 1 from coopcrea.conf_parametrizaciones_sistema),
    systimestamp,
    'URL_PRUEBA_VIDA',
    'T',
    'https://facial-recognition.geektech.com.ec/source/biotech_microservices_irc/login.php',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'URL de security data para la prueba de vida',
    1,
    103,
    1,
    1,
    5
);
