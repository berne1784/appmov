-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 25-MAYO-2023
-- Descripcion: Modelo para solicitud de TC
------------------------------------------------

spool DML_NuevoModeloSolicitudTC.log

/*--------------------------------------------------------------------------------------------------------------------------
                                SE CREA NUEVO CANAL PARA PROCESOS MASIVOS
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO COOPCREA.CONF_CANAL (CODIGO_CANAL, SIGLAS_CANAL, DESCRIPCION_CANAL) VALUES ('5', 'PMSV', 'PROCESO MASIVO');

/*--------------------------------------------------------------------------------------------------------------------------
                                SE INSERTA PRODUCTO TAJETAS DE CREDITO
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_productos (
    codigo_producto,
    descripcion,
    codigo_act_financiera,
    codigo_grupo,
    codigo_moneda,
    codigo_empresa,
    estado,
    codigo_equifax,
    color
) VALUES (
    105,
    'TC - MASTERCARD',
    2,
    5,
    1,
    1,
    'A',
    NULL,
    NULL
);

INSERT INTO coopcrea.conf_productos (
    codigo_producto,
    descripcion,
    codigo_act_financiera,
    codigo_grupo,
    codigo_moneda,
    codigo_empresa,
    estado,
    codigo_equifax,
    color
) VALUES (
    106,
    'TC - VISA',
    2,
    5,
    1,
    1,
    'A',
    NULL,
    NULL
);

/*--------------------------------------------------------------------------------------------------------------------------
                                SE INSERTA PRODUCTOS Y REQUISITOS PARA EL MODELO DE TC
*--------------------------------------------------------------------------------------------------------------------------*/
----insert copcrea.tc_web_param_productos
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
    105,
    500,
    15000,
    2,
    'Parametrizacion para validar los requisitos de una Solicitud de Tarjeta MASTERCARD',
    'A'
);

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
    106,
    500,
    15000,
    2,
    'Parametrizacion para validar los requisitos de una Solicitud de Tarjeta VISA',
    'A'
);

----insert copcrea.analisis_reglas_requisitos
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (1);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (2);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (3);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (4);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (5);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (6);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (7);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (8);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (9);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (10);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (11);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (12);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (13);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (14);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (15);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (16);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (17);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (18);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (19);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (20);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (24);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (28);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (34);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (39);
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (40);

INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (1, 'Historial crediticio', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (2, 'Edad del Socio', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (3, 'Vivienda propia', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (4, 'Capacidad de Pago', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (5, 'Calificacion de Buro', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (6, 'Vinculados', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (7, 'Patrimonio', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (8, 'Dias mora Socios y conyuges', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (9, 'Dias mora Garantes', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (10, 'Ser socio de la Cooperativa', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (11, 'Cedula de ciudadania vigente', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (12, 'Socio sentenciado', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (13, 'Socio extranjero', NULL);
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (14, 'Creditos vigentes con primeras cuotas pagadas', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (15, 'Vehiculo', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (16, 'Ultimo credito tenga al menos 4 cuotas pagadas', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (17, 'Credito PreAprobado', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (18, 'Cartera Castigada', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (19, 'Fondos de cesantia', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (20, 'Cupo de tarjeta de credito en sociedad conyugal', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (24, 'Socio tiene Tarjeta de Credito vigente', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (28, 'Cupo de tarjeta asignado por el modelo', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (34, 'Solicitud TC Vigente. Con estado P=Pendiente', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (39, 'Valida consulta al API Modelo, esto tiene que ser 1 por mes', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (40, 'Número de Tarjetas de Crédito', NULL); 

/*--------------------------------------------------------------------------------------------------------------------------
                        REGISTRO DE CONDICIONES PARA EL MODELO DE TC POR REQUISITO
*--------------------------------------------------------------------------------------------------------------------------*/
----insert coopcrea.analisis_reglas_requisitos_condiciones (CONDICIONES DE REQUISITOS)
---Requisito EDAD DEL SOCIO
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
    105,
    1,
    systimestamp,
    '18',
    NULL,
    'Tener una edad mínima de 18 años'
);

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
    105,
    2,
    systimestamp,
    '85',
    NULL,
    'Y como maximo tener una edad de 85 años'
);

----Calificacion del Buro a partir del cual podran solicitar una TC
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
    105,
    1,
    systimestamp,
    '950',
    NULL,
    'Calificacion del buro de credito del socio a partir del cual podra solicitar una TC'
);

----Cantidad de cuotas pagadas por Credito Tradicional o Smart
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
    105,
    1,
    systimestamp,
    '6',
    NULL,
    'Socio debe tener pagado un minimo de 6 cuotas'
);

----Condiciones para validar Historial Crediticio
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
    105,
    1,
    systimestamp,
    '15',
    NULL,
    'Historial Crediticio: se valida que el socio no tenga atrasasos superiores a 15 dias'
);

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
    105,
    2,
    systimestamp,
    '8',
    NULL,
    'Historial Crediticio: se valida que el socio no tenga un promedio de 8 dias de atrasasos en sus creditos'
);

--Condicion para validar el cupo acumulado en una TC con sociedad conyugal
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
    20,
    105,
    1,
    systimestamp,
    '20000',
    NULL,
    'Monto maximo a solicitar en una TC con sociedad conyugal '
);

/*--------------------------------------------------------------------------------------------------------------------------
                                PARAMETRIZACION DE NOTIFICACIONES BLOQUEANTES Y NO BLOQUEANTES
*--------------------------------------------------------------------------------------------------------------------------*/  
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
    105,
    5,
    'E',
    'Estimado Socio(a), su calificación  en el Buro de crédito es menor a 900.',
    'A',
    1
);

/*--------------------------------------------------------------------------------------------------------------------------
                                        MENSAJES  DEL MODELO DE TC
*--------------------------------------------------------------------------------------------------------------------------*/
---Casos Positivos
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
    'MSGTC_MODELO_TC_OK',
    'T',
    'Su solicitud fue aprobada con éxito',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Notificacion cuando el Socio cumple las reglas de negocio y el Modelo de TC',
    1,
    105,
    1,
    1,
    2
);

---No cumple con el Score del Modelo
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
    'MSGTC_NO_CUMPLE_SCORE',
    'T',
    'Su solicitud fue generada correctamente',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Notificacion cuando el Socio no cumple con el Score asignado por el Modelo de TC',
    1,
    105,
    1,
    1,
    2
);

---Socio Vinculado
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
    'MSGTC_SOCIO_VINCULADO',
    'T',
    'Socio Vinculado acercarse a la agencia más cercana',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Notificacion cuando el Socio es vinculado',
    1,
    105,
    1,
    1,
    2
);

---Socio no cumple con Reglas de Negocio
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
    'MSGTC_NO_CUMPLE_REGLAS_NEGOCIO',
    'T',
    'No cumple con requisitos, más información en nuestras agencias',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Notificacion cuando el Socio no cumple con las Reglas de negocio',
    1,
    105,
    1,
    1,
    2
);

---Requisitos con Excepciones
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
    'EXCEPCIONES_REQ_MODELOTC',
    'T',
    '5,6,28',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Excepciones de requisitos para que la solicitud de TC se creen en estado P=Pendiente. Analisis mediante el Modelo de TC',
    1,
    105,
    1,
    1,
    2
);

COMMIT;
prompt Done. 
spool off