------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 26/06/2024
-- Descripcion: Parametrizacion de URL para consumir el API firma QR
------------------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS FIRMA QR
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    8,
    'FIRMA QR SMART',
    sysdate,
    'A'
);

-------------------------FIRMA QR-------------------------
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
    'FIRMAQR',
    'http://10.50.126.31:2024/api/process',
    '.',
    '.',
    0,
    8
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
    'FIRMAQR',
    'https://srvmlanalitica1.coopcrea.fin.ec:9001/api/predict',
    '.',
    '.',
    1,
    8
);