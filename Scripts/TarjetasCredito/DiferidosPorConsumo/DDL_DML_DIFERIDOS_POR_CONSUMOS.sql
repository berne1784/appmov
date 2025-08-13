------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 23/08/2024
-- Descripcion: Todo lo referente al requerimiento de Diferidos por Consumos.
------------------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            CREACION DE TABLA PARA PARAMETRIZAR PLAZOS POR MONTO
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.tc_plazo_monto_diferido (
    id_monto_plazo NUMBER
        GENERATED ALWAYS AS IDENTITY,
    monto_minimo   NUMBER(16, 2) NOT NULL,
    monto_maximo   NUMBER(16, 2) NOT NULL,
    plazo          VARCHAR2(150) NOT NULL,
    estado         NUMBER(1)
);
--------CONSTRAINTS
ALTER TABLE coopcrea.tc_plazo_monto_diferido ADD CONSTRAINT pk_tc_plazo_monto_diferido PRIMARY KEY ( monto_minimo, monto_maximo );

/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE SISTEMA PARA LISTAR TIPOS DE DIFERIDOS EN FRONT
*------------------------------------------------------------------------------------------------------------------------*/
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
    90,
    systimestamp,
    'TIPOSDIFERIDO',
    'T',
    '0:SELECCIONE...:1||1:CONSUMO DEL MES:0||2:CONSUMO TOTAL:1',
    NULL,
    NULL,
    TO_DATE('31/12/2999', 'DD/MM/YYYY'),
    'Parametrizacion para cargar combo de Tipo de Diferido en Crea Móvil. Estructura: 0=Id, 1=Descripcion, 2=Estado',
    1,
    101,
    1,
    1,
    5
);

/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE PLAZOS POR MONTO (DIFERIDOS)
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (50, 150, '3', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (150.01, 300, '3,6', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (300.01, 750, '3,6,9', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (750.01, 1200, '3,6,9,12', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (1200.01, 2500, '3,6,9,12,18', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (2500.01, 4000, '3,6,9,12,18,24', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (4000.01, 5000, '3,6,9,12,18,24,36', 1);
INSERT INTO coopcrea.tc_plazo_monto_diferido (monto_minimo, monto_maximo, plazo, estado) VALUES (5000.01, 999999999999, '3,6,9,12,18,24,36,48', 1);


/*------------------------------------------------------------------------------------------------------------------------
                            ACTUALIZACIÓN APLICACIÓN MÓVIL (IOS - ANDROID)
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.app_version_tienda (
    codigo_version_app,
    version_control,
    version_ios,
    version_android,
    descripcion,
    estado,
    fecha_hora,
    fecha_hasta,
    actualizar,
    mensaje
) VALUES (
    63,
    63,
    '5.0.13',
    '4.0.206',
    'Diferios por consumos, Tarjetas de Crédito',
    'A',
    sysdate,
    TO_DATE('31-12-2999', 'dd-mm-yyyy'),
    'S',
    'S'
);
