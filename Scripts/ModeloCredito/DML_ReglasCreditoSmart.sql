
-- Parametrizacion Credito Smart
INSERT INTO coopcrea.analisis_reglas_productos (
    codigo_empresa,
    codigo_producto,
    monto_inicial,
    monto_final,
    codigo_act_financiera,
    descripcion,
    estado
) VALUES (
    1,
    61,
    200,
    15000,
    2,
    'Parametrizacion para validar las reglas de negocio de Credito Smart',
    'A'
);

-- Parametrizacion Credito Tradicional Consumo
INSERT INTO coopcrea.analisis_reglas_productos (
    codigo_empresa,
    codigo_producto,
    monto_inicial,
    monto_final,
    codigo_act_financiera,
    descripcion,
    estado
) VALUES (
    1,
    35,
    200,
    200000,
    2,
    'Parametrizacion para validar las reglas de negocio de Credito Tradicional Consumo',
    'A'
);


-- 1 Crear el id de la regla

INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (21);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (22);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (23);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (25);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (26);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (27);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (36);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (37);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (38);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (48);

-- 2 crear la descripcion de la regla
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (21, 'Socios bloqueados para creditos smart', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (22, 'Certificados de aportacion', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (23, 'Agencias restringidas', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (25, 'Mensajes credito smart', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (26, 'Maximo de operaciones', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (27, 'Historial Crediticio Conyuge', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (36, 'Estabilidad laboral', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (37, 'Maximo de operaciones credito conyuge', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (38, 'Maximo de operaciones credito', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (48, 'Excepcion INFOCOM', NULL);


-- 3 parametrizar para credito smart 
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (1, 1, 61, 21, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (2, 1, 61, 6, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (3, 1, 61, 22, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (4, 1, 61, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (5, 1, 61, 11, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (6, 1, 61, 13, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (7, 1, 61, 5, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (8, 1, 61, 14, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (9, 1, 61, 9, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (10, 1, 61, 18, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (11, 1, 61, 25, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (12, 1, 61, 26, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (13, 1, 61, 23, 'S', 'N', 'I');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (14, 1, 61, 1, 'S', 'N', 'I');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (15, 1, 61, 27, 'S', 'S', 'I');


-- 3 parametrizar para credito tradicional consumo

INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (1, 1, 35, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (2, 1, 35, 11, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (3, 1, 35, 13, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (4, 1, 35, 5, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (5, 1, 35, 9, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (6, 1, 35, 18, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (7, 1, 35, 38, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO) VALUES (8, 1, 35, 37, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (9, 1, 35, 1, 'S', 'N', 'I');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (10, 1, 35, 48, 'S', 'S', 'I');

-- Condiciones credito smart Premodelo

-- Regla 22 Certificados de aportación
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    22,
    61,
    1,
    systimestamp,
    '10',
    NULL,
    'El socio que disponga de saldo en certificados de aportacion menor a 10 dolares no puede acceder al credito smart'
);

-- Regla 2 Edad del socio 18
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    2,
    61,
    1,
    systimestamp,
    '18',
    NULL,
    'Tener una edad minima de 18 anios'
);

-- Regla 2 Edad del socio 85
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    2,
    61,
    2,
    systimestamp,
    '85',
    NULL,
    'Tener como maximo una edad de 85 años'
);

-- Regla 23 Agencias restringidas
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    23,
    61,
    1,
    systimestamp,
    '28,29,3',
    NULL,
    'Agencias de Guayaquil y Macas con monto maximo restringido'
);

-- Regla 5 Calificacion Buro
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    5,
    61,
    1,
    systimestamp,
    '910',
    NULL,
    'Score de Equifax superior a 910'
);


-- Regla 14 Creditos vigentes pagados 6 cuotas
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    14,
    61,
    1,
    systimestamp,
    '6',
    NULL,
    'Socio debe tener pagado un minimo de 6 cuotas'
);

-- Regla 26 Maximo una operacion
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    26,
    61,
    1,
    systimestamp,
    '1',
    NULL,
    'Maximo una operacion de credito smart'
);

-- Regla 1 Historial socio Mora minima 20 dias
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    1,
    61,
    1,
    systimestamp,
    '20',
    NULL,
    'dias de mora'
);

-- Regla 1 Historial socio Mora 8 dias promedio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    1,
    61,
    2,
    systimestamp,
    '8',
    NULL,
    'dias promedio de mora'
);

-- Regla 1 Historial socio 60 meses
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    1,
    61,
    3,
    systimestamp,
    '60',
    NULL,
    'meses para historial'
);

-- Regla 27 Historial conyuge Mora minima 20 dia
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    27,
    61,
    1,
    systimestamp,
    '20',
    NULL,
    'dias de mora'
);

-- Regla 27 Historial conyuge Mora Mora 8 dias promedio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    27,
    61,
    2,
    systimestamp,
    '8',
    NULL,
    'dias promedio de mora'
);

-- Regla 27 Historial conyuge socio 60 meses
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    27,
    61,
    3,
    systimestamp,
    '60',
    NULL,
    'meses para historial'
);


-- Condiciones de reglas para credito tradicional consumo premodelo

-- Regla 2 edad minina
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    2,
    35,
    1,
    systimestamp,
    '18',
    NULL,
    'Tener una edad minima de 18 anios'
);

-- Regla 2 edad maxima
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    2,
    35,
    2,
    systimestamp,
    '80',
    NULL,
    'Tener como maximo una edad de 80 años'
);

-- Regla 5 calificacion score
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    5,
    35,
    1,
    systimestamp,
    '910',
    NULL,
    'Score de Equifax superior a:'
);

-- Regla 38 maximo una operacion de credito por socio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    38,
    35,
    1,
    systimestamp,
    '1',
    NULL,
    'Maximo una operacion de credito por socio'
);

-- Regla 37 maximo operaciones conyuge
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    37,
    35,
    1,
    systimestamp,
    '2',
    NULL,
    'Maximo una operacion de credito conyuge'
);

-- Regla 1 Historial crediticio socio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    1,
    35,
    1,
    systimestamp,
    '8',
    NULL,
    'dias de mora'
);

-- Regla 1 
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    1,
    35,
    2,
    systimestamp,
    '36',
    NULL,
    'meses para historial'
);

-- Regla 48 calificacion score
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion,
    codigo_requisito,
    codigo_producto,
    numero_registro,
    fdesde,
    condicional,
    observaciones,
    descripcion
) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    48,
    35,
    1,
    systimestamp,
    '200',
    NULL,
    'Monto deuda maximo INFOCOM'
);


-- 5 Mensajes de notificiacion creditos smart  

-- Notificacion regla 21 Socios bloqueados
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    21,
    'E',
    'Estimado Socio(a), para acceder a un Crédito Smart por favor acérquese a nuestras oficinas.',
    'A',
    1
);

-- Notificacion regla 22 certificados de aportacion
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    22,
    'E',
    'Estimado Socio(a), su saldo en certificados de aportación no le permite acceder a un Crédito Smart.',
    'A',
    1
);

-- Notificacion regla 2 Edad del socio
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    2,
    'E',
    'Estimado Socio(a), por el momento no puede acceder a un Crédito Smart.',
    'A',
    1
);

-- Notificacion regla 11 cedula de ciudadania vigente
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    11,
    'E',
    'Estimado Socio(a), por el momento no puede acceder a un Crédito Smart.',
    'A',
    0
);

-- Notificacion regla 13 Socios extrangero
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    13,
    'E',
    'Estimado Socio(a), por el momento no puede acceder a un Crédito Smart.',
    'A',
    0
);

-- Notificacion regla 6 Socios vinculados
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    6,
    'E',
    'Estimado Socio(a), Ud. es un socio vinculado. No puede realizar esta operacion.',
    'A',
    1
);

-- Notificacion regla 23 Agencias restringidas
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    23,
    'E',
    'Estimado Socio(a), por el momento no puede acceder a un Crédito Smart.',
    'A',
    0
);

-- Notificacion regla 5 Buro de credito
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    5,
    'E',
    'Estimado Socio(a), su calificación  en el Buro de credito es menor a 910.',
    'A',
    1
);

-- Notificacion regla 14 Creditos vigentes 6 cuots
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    14,
    'E',
    'Estimado Socio(a), usted mantiene un crédito vigente',
    'A',
    1
);

--  Notificacion regla 9 Garantias vencidas
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    9,
    'E',
    'Estimado Socio(a), usted mantiene garantías vencidas.',
    'A',
    1
);

-- Notificacion regla 18 Cartera castigada
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    18,
    'E',
    'Estimado Socio(a), usted mantiene deudas pendientes en el sistema financiero.',
    'A',
    1
);

-- Notificacion regla 26 Maximo una operacion
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    61,
    26,
    'E',
    'Estimado Socio(a), Usted mantiene un crédito vigente.',
    'A',
    1
);


-- ********* Notificaciones para credito tradicional

-- Notificacion regla 2 Edad del socio
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    2,
    'E',
    'Estimado Socio(a), por el momento no puede acceder a un Crédito.',
    'A',
    1
);

-- Notificacion regla 11 cedula de ciudadania
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    11,
    'E',
    'Estimado Socio(a), para acceder a un crédito por favor acérquese a nuestras oficinas.',
    'A',
    0
);

-- Notificacion regla 13 Socio extranjero
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    13,
    'E',
    'Estimado Socio(a), para acceder a un crédito por favor acérquese a nuestras oficinas',
    'A',
    0
);

-- Notificacion regla 5 Calificacion de buro
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    5,
    'E',
    'Estimado Socio(a), no pudimos validar su calificación en el buro de crédito.',
    'A',
    1
);

-- Notificacion regla 9 Garantias vencidas 
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    9,
    'E',
    'Estimado Socio(a), usted mantiene garantías vencidas.',
    'A',
    0
);

-- Notificacion regla 18 Cartera castigada
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    18,
    'E',
    'Estimado Socio(a), usted mantiene deudas pendientes en el sistema financiero.',
    'A',
    1
);

-- Notificacion regla 38 Maximo un credito
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    38,
    'E',
    'Estimado Socio(a), Usted mantiene un crédito vigente.',
    'A',
    1
);

-- Notificacion regla 37 Maximo dos credito 
INSERT INTO coopcrea.analisis_reglas_notificaciones (
codigo_notificacion,
codigo_producto,
codigo_requisito,
tipo_notificacion,
mensaje,
estado,
bloqueante
) VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35,
    37,
    'E',
    'Estimado Socio(a), Usted y su conyuge mantienen un créditos vigentes.',
    'A',
    1
);
