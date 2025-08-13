--Cambiar usuario y contraseña de correo
/* --------------------------------------------------------
|-- Creado por: Ing. Sergio Pallazhco                       |
|-- Fecha creacion: 05-OCTUBRE-2023                         |
|-- Descripcion: Parametrización de cupos maximos           |
 ---------------------------------------------------------*/



INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA,
                                                     FDESDE,
                                                     ID_PARAMETRO_SISTEMA,
                                                     TIPO,
                                                     VTEXTO,
                                                     VNUMERO,
                                                     VFECHA,
                                                     FHASTA,
                                                     DESCRIPCION,
                                                     CODIGO_CANAL,
                                                     CODIGO_PRODUCTO,
                                                     CODIGO_EMPRESA,
                                                     CODIGO_MONEDA,
                                                     CODIGO_ACT_FINANCIERA) VALUES (79,
                                                                                    TIMESTAMP '2023-09-28 09:52:38.936000',
                                                                                    'CUPOS_WEB_MOVIL',
                                                                                    'T',
                                                                                    'CUPO_INTERNAS=100000|CUPO_EXTERNAS=5000',
                                                                                    null,
                                                                                    null,
                                                                                    DATE '2999-12-31',
                                                                                    'MOVIL: Cupo maximo por dia en las transacciones mediante web y movil.',
                                                                                    1,
                                                                                    103,
                                                                                    1,
                                                                                    1,
                                                                                    5);