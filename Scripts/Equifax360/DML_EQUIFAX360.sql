--------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 10/08/2023
-- Descripcion: Guardar informacion del WS de EQUIFAX 360
--------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS EQUIFAX 360
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    3,
    'EQUIFAX 360',
    sysdate,
    'A'
);

---Ambiente Desarrollo
INSERT INTO coopcrea.productos_credenciales (
    id_credenciales,
    descripcion,
    url,
    usuario,
    contrasena,
    ambiente,
    id_producto
) VALUES (
    (
        SELECT
            nvl(MAX(id_credenciales), 0) + 1
        FROM
            coopcrea.productos_credenciales
    ),
    'EQUIFAX360',
    'https://test.equifax.com.ec/wsReporte360CovidCompleto/wsReporte360CovidCompleto.asmx',
    'ws360CompC',
    'TCP6bo*q',
    0,
    3
);
---Ambiente Productivo
INSERT INTO coopcrea.productos_credenciales (
    id_credenciales,
    descripcion,
    url,
    usuario,
    contrasena,
    ambiente,
    id_producto
) VALUES (
    (
        SELECT
            nvl(MAX(id_credenciales), 0) + 1
        FROM
            coopcrea.productos_credenciales
    ),
    'EQUIFAX360',
    'https://www.equifax.com.ec/wsReporte360CovidCompleto/wsReporte360CovidCompleto.asmx',
    'wsCREALTDA',
    '@n41!t!C42o24',
    1,
    3
);

/*------------------------------------------------------------------------------------------------------------------------
                                       NUEVO CANAL: PROCESO MASIVO
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_canal (
    codigo_canal,
    siglas_canal,
    descripcion_canal
) VALUES (
    5,
    'PMSV',
    'PROCESO MASIVO'
);