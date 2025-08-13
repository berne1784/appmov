
-- Reglas post moodelo
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (29);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (30);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (31);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (32);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (33);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (35);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (41);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (42);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (43);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (44);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (45);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (46);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (47);

-- Reglas post modelo
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (29, 'Montos Socios con historial', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (30, 'Montos Socios de agencias restringidas', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (31, 'Cumulos de 75 a dia a 85', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (32, 'Cumulos de 18 a 75', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (33, 'Socios con historial credito smart y buena calificacion', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (35, 'Demandas por dinero', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (41, 'Monto maximo desgravamen', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (42, 'Monto maximo socio', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (43, 'Monto maximo sociedad conyugal', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (44, 'Capacidad de pago', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (45, 'Garantia quirografaria', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (46, 'Garantia real', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (47, 'Garantia patrimonio', NULL);

-- reglas credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (1, 1, 61, 21, 2, 'S', 'N');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (2, 1, 61, 29, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (3, 1, 61, 30, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (4, 1, 61, 31, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (5, 1, 61, 32, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (6, 1, 61, 33, 2, 'S', 'N', 'I');

-- reglas credito tradicional
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (1, 1, 35, 41, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (2, 1, 35, 42, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (3, 1, 35, 43, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (4, 1, 35, 45, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (5, 1, 35, 46, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (6, 1, 35, 47, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (7, 1, 35, 35, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (8, 1, 35, 6, 2, 'S', 'S');
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (9, 1, 35, 44, 2, 'S', 'S', 'I');

-- condiciones de reglas credito smart

-- Regla 29 Monto Maximo Historial
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    29, 61, 1, systimestamp, '10000', NULL,
    'Socio con historial maximo 10000 dolares'
);

-- Regla 29 Monto Maximo Historial
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    29, 61, 2, systimestamp, '5000', NULL,
    'Socio sin historial de agencia restringida maximo 5000 dolares'
);

-- Regla 30 Monto Maximo Sin Hisorial
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    30, 61, 1, systimestamp, '5000', NULL,
    'Socio de agencia restringida con historial maximo 5000 dolares'
);

-- Regla 30 Monto Maximo Sin Hisorial
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    30, 61, 2, systimestamp, '0', NULL,
    'Socio de agencia restringida sin historial maximo 0 dolares'
);

-- Regla 31 Cumulo 75
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    31, 61, 1, systimestamp, '75', NULL,
    'Socio de 75 anios un dia cumulo 25000'
);

-- Regla 31 Cumulo 75
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    31, 61, 2, systimestamp, '1', NULL,
    'Socio de 75 anios 1 dia cumulo 25000'
);

-- Regla 31 Cumulo 75
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    31, 61, 3, systimestamp, '85', NULL,
    'Socio de 75 anios 1 dia a 85 anios cumulo 25000'
);

-- Regla 31 Cumulo 75
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    31, 61, 4, systimestamp, '25000', NULL,
    'Socio de 75 anios 1 dia a 85 anios cumulo maximo de 25000'
);

-- Regla 32 Cumulo 85
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    32, 61, 1, systimestamp, '18', NULL,
    'Socio de 18 anioscumulo 30000'
);

-- Regla 32 Cumulo 85
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    32, 61, 2, systimestamp, '75', NULL,
    'Socio de 18 anios a 75 anios cumulo 30000'
);

-- Regla 32 Cumulo 85
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    32, 61, 3, systimestamp, '1', NULL,
    'Socio de 18 anios a 75 anios justo cumulo 30000'
);

-- Regla 32 Cumulo 85
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    32, 61, 4, systimestamp, '30000', NULL,
    'Socio de 18 anios a 75 anios cumulo maximo 30000'
);

-- Regla 33 Historial Credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    33, 61, 1, systimestamp, '20', NULL,
    'dias de mora credito Smart'
);

-- Regla 33 Historial Credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    33, 61, 2, systimestamp, '8', NULL,
    'dias de mora promedio en credito Smart'
);

-- Regla 33 Historial Credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    33, 61, 3, systimestamp, 'A,AA,AAA', NULL,
    'calificacion de score'
);

-- Regla 33 Historial Credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    33, 61, 4, systimestamp, '5000', NULL,
    'Monto Maximo sin Historial'
);

-- Regla 33 Historial Credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    33, 61, 5, systimestamp, '10000', NULL,
    'monto maximo sin historial'
);

-- Regla 33 Historial Credito smart
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    33, 61, 6, systimestamp, '60', NULL,
    'tiempo de validar historial'
);

-- ********************

-- condicones reglas credito tradicional

-- Regla 41 Monto maximo desgravamen
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    41, 35, 1, systimestamp, '70', NULL,
    'Edad minima seguro desgravamen'
);

-- Regla 41 Monto maximo desgravamen
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    41, 35, 2, systimestamp, '80', NULL,
    'Edad maxima seguro desgravamen'
);

-- Regla 41 Monto maximo desgravamen
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    41, 35, 3, systimestamp, '60', NULL,
    'Plazo maximo meses'
);

-- Regla 41 Monto maximo desgravamen
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    41, 35, 4, systimestamp, '25000', NULL,
    'Monto maximo por seguro'
);
     
-- Regla 42 Monto maximo socio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    42, 35, 1, systimestamp, '200000', NULL,
    'Monto maximo individual'
);

-- Regla 42 Monto maximo socio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    42, 35, 2, systimestamp, '1', NULL,
    'Total de operaciones permitidas'
);

INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    42, 35, 3, systimestamp, '25000', NULL,
    'Credito de menor cuantia'
);


-- Regla 43 Monto maximo socio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    43, 35, 4, systimestamp, '300000', NULL,
    'Monto maximo conyugal'
);

-- Regla 43 Monto maximo socio
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    43, 35, 2, systimestamp, '4', NULL,
    'Total de operaciones permitidas sociedad conyugal'
);


INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    43, 35, 3, systimestamp, '1', NULL,
    'Total de operaciones permitidas persona'
);

INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    43, 35, 4, systimestamp, '25000', NULL,
    'Credito de menor cuantia conyuge'
);

-- Regla 44 Monto minimo de capacidad de pago
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    44, 35, 1, systimestamp, '25', NULL,
    'Capacidad de pago minima'
);

-- Regla 44 Monto maximo de credito express
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    44, 35, 2, systimestamp, '200000', NULL,
    'Monto maximo credito express'
);

-- Regla 45 garantia quirografaria
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    45, 35, 1, systimestamp, '30000', NULL,
    'Monto minimo de garantia quirografaria'
);

-- Regla 46 garantia real
INSERT INTO coopcrea.analisis_reglas_requisitos_condiciones 
( codigo_condicion, codigo_requisito, codigo_producto, numero_registro, fdesde, condicional, observaciones, descripcion ) VALUES (
    (select nvl(max(codigo_condicion),0) + 1 from coopcrea.analisis_reglas_requisitos_condiciones),
    46, 35, 1, systimestamp, '40000', NULL,
    'Monto minimo de garantia real'
);

-- Notificaciones credito tradicional

-- Regla 41 Seguro desgravamen
INSERT INTO coopcrea.analisis_reglas_notificaciones 
(codigo_notificacion, codigo_producto, codigo_requisito, tipo_notificacion, mensaje, estado, bloqueante) 
VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35, 41, 'E', 'Estimado Socio(a), para acceder a un crédito consulte con su asesor', 'A', 1 );


-- Regla 42 Monto Maximo Socio
INSERT INTO coopcrea.analisis_reglas_notificaciones 
(codigo_notificacion, codigo_producto, codigo_requisito, tipo_notificacion, mensaje, estado, bloqueante) 
VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35, 42, 'E', 'Estimado Socio(a), usted mantiene operaciones vigentes de crédito.', 'A', 1 );


-- Regla 43 Monto maximo sociedad conyugal
   
   INSERT INTO coopcrea.analisis_reglas_notificaciones 
(codigo_notificacion, codigo_producto, codigo_requisito, tipo_notificacion, mensaje, estado, bloqueante) 
VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35, 43, 'E', 'Estimado Socio(a), usted o su conyuge mantienen operaciones vigentes de crédito.', 'A', 1 );

-- Regla 44 capacidad de pago

 INSERT INTO coopcrea.analisis_reglas_notificaciones 
(codigo_notificacion, codigo_producto, codigo_requisito, tipo_notificacion, mensaje, estado, bloqueante) 
VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35, 44, 'E', 'Estimado Socio(a), para acceder a un crédito consulte con su asesor.', 'A', 1 );
   
   
-- Notificacion regla 35 demandas por deudas
INSERT INTO coopcrea.analisis_reglas_notificaciones 
(codigo_notificacion, codigo_producto, codigo_requisito, tipo_notificacion, mensaje, estado, bloqueante) 
VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35, 35, 'I', 'Verificar función Judicial', 'A', 0
);

-- Notificacion regla 6 socios vinculados
INSERT INTO coopcrea.analisis_reglas_notificaciones 
(codigo_notificacion, codigo_producto, codigo_requisito, tipo_notificacion, mensaje, estado, bloqueante) 
VALUES (
    (select nvl(max(codigo_notificacion),0) + 1 from coopcrea.analisis_reglas_notificaciones),
    35, 6, 'I', 'Socio Vinculado, su crédito debe ser aprobado por Consejo de Administración de Cooperativa CREA', 'A', 0
);
