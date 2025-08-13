------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 28/09/2023
-- Descripcion: Parametrizacion de URL para consumir el API Modelos Productos CREA
------------------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS EQUIFAX 360
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    4,
    'MODELO TC',
    sysdate,
    'A'
);

-------------------------SCORE-------------------------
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
    'SCORE',
    'http://172.25.254.87:8001/api/predict',
    '.',
    '.',
    0,
    4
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
    'SCORE',
    'https://srvmlanalitica1.coopcrea.fin.ec:9001/api/predict',
    '.',
    '.',
    1,
    4
);

-------------------------MONTO-------------------------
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
    'MONTO',
    'http://172.25.254.87:8002/api/predict',
    '.',
    '.',
    0,
    4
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
    'MONTO',
    'https://srvmlanalitica1.coopcrea.fin.ec:9002/api/predict',
    '.',
    '.',
    1,
    4
);
