--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 29-septiembre-2022
-- Descripcion: Parametrizacion opciones creditos
---------------------------------------

INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA)
VALUES (47, SYSTIMESTAMP, 'HABILITAROPCIONESCRED', 'T', 'PRECANCELACION:1||ANTICIPO:1||CONSULTAS:1', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Parametrizacion para Habilitar o Deshabilitar los servicios de anticipo y precancelacion de creditos en la APP', 1, 61, 1, 1, 2);

