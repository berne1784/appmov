
-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 11-07-2023
-- Descripcion: Configuraciones para blue days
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
VALUES (81,
        TIMESTAMP '2023-07-10 16:15:37.000000',
        'PROMOCION_BILLETERA_BLUE_DAYS',
        'T',
        'FINICIO=24/11/2023 00:00||HORAINICIO=00:00||FFINAL=27/11/2023 23:59||HORAFINAL=23:59',
        null,
        null,
        DATE '2999-12-31 00:00:00.000000',
        'Promo blue days para premios por la compra por la billetera',
        1,
        103,
        1,
        1,
        5);







alter table COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK
    modify ESTADO NVARCHAR2(2);
	
	
alter table COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK
             add constraint CK_CAPTA_BILLELECT_PROMO_CASHBACK
                 check (ESTADO IN ('A', 'D', 'AA', 'DA'));
