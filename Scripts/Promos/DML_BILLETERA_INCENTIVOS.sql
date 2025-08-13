
-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 11-07-2023
-- Descripcion: Guardar registro de pagos por billetera y promociones
------------------------------------------------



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
                                                     CODIGO_ACT_FINANCIERA)
VALUES (66,
        SYSDATE,
        'PROMOCION_BILLETERA_MOVIL',
        'T',
        'FINICIO=11/07/2023 00:00||HORAINICIO=00:00||FFINAL=30/09/2023 23:59||HORAFINAL=23:59',
        null,
        null,
        '2999-12-31 00:00:00.000000',
        'Promo para premios por la compra por la billetera',
        1,
        103,
        1,
        1,
        5);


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
    'PROMOCION_BILLETERA_HABILITA',
    'T',
    'HABILITA:0',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Parametrizacion de promocion de billetera',
    1,
    103,
    1,
    1,
    5
);