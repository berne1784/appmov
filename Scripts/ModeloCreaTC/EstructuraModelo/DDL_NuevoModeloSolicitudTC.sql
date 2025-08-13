-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 25-MAYO-2023
-- Descripcion: Modelo para solicitud de TC
------------------------------------------------

spool DDL_NuevoModeloSolicitudTC.log

/*--------------------------------------------------------------------------------------------------------------------------
                                SE CREA TABLA ID DE REQUISITOS PARA LOS MODELOS
*--------------------------------------------------------------------------------------------------------------------------*/
/*
DROP TABLE coopcrea.tc_resultado_modelo;

DROP SEQUENCE coopcrea.seq_analisis_auditoria_reglas_modelo;

DROP TABLE coopcrea.analisis_auditoria_reglas_modelo;

DROP TABLE coopcrea.analisis_reglas_requisitos_productos;

DROP TABLE coopcrea.analisis_reglas_requisitos;

DROP TABLE coopcrea.analisis_reglas_requisitos_condiciones;

DROP TABLE coopcrea.analisis_reglas_requisitos_id;

DROP TABLE coopcrea.analisis_reglas_productos;
*/
create table coopcrea.analisis_reglas_requisitos_id(
 codigo_requisito NUMBER NOT NULL
);
ALTER TABLE coopcrea.analisis_reglas_requisitos_id ADD CONSTRAINT pk_requisitos_id PRIMARY KEY ( codigo_requisito );

/*--------------------------------------------------------------------------------------------------------------------------
                           SE CREAN TABLAS PARA PARAMETRIZAR LOS REQUISITOS POR PRODUCTOS
*--------------------------------------------------------------------------------------------------------------------------*/
---Tabla 1. Productos del Analisis
CREATE TABLE coopcrea.analisis_reglas_productos (
    codigo_empresa        NUMBER NOT NULL,
    codigo_producto       NUMBER NOT NULL,
    monto_inicial         NUMBER,
    monto_final           NUMBER,
    plazo_meses           NUMBER DEFAULT 0,
    codigo_moneda         NUMBER DEFAULT 1,
    codigo_act_financiera NUMBER,
    descripcion           VARCHAR2(100),
    estado                VARCHAR2(1)
);

--Constraints
ALTER TABLE coopcrea.analisis_reglas_productos ADD CONSTRAINT pk_analisis_reglas_productos PRIMARY KEY ( codigo_empresa, codigo_producto );
ALTER TABLE coopcrea.analisis_reglas_productos ADD CONSTRAINT fk_productos_reglas FOREIGN KEY ( codigo_empresa, codigo_moneda, codigo_act_financiera, codigo_producto )REFERENCES coopcrea.conf_productos ( codigo_empresa, codigo_moneda, codigo_act_financiera, codigo_producto );
ALTER TABLE coopcrea.analisis_reglas_productos ADD CONSTRAINT ck_estado_reglas_productos CHECK ( estado IN ( 'A', 'I' ) );

----Comentarios coopcrea.analisis_reglas_productos
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.codigo_empresa IS 'Codigo de empresa';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.codigo_producto IS 'Codigo de producto';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.monto_inicial IS 'Monto inicial del producto';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.monto_final IS 'Monto final del producto';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.plazo_meses IS 'El numero de cuotas, aplica para creditos';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.codigo_moneda IS 'Codigo de moneda. 1=Dolares, 2=Euros';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.codigo_act_financiera IS 'Codigo de actividad financiera del producto. 1=Captaciones, 2=Colocaciones, 3=Captacion inversiones, 4=Colocacion inversiones, 5=Otros servicios.';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.descripcion IS 'Descripcion del producto para el anilisis del modelo';
COMMENT ON COLUMN coopcrea.analisis_reglas_productos.estado IS 'Indica si el producto esta activo. A=Activo, I=Inhabilitado';

---Tabla 2. Requisitos del Analisis
CREATE TABLE coopcrea.analisis_reglas_requisitos (
    codigo_requisito NUMBER NOT NULL,
    descripcion      VARCHAR2(200),
    fdesde           TIMESTAMP DEFAULT systimestamp,
    observaciones    VARCHAR2(200),
    fhasta           TIMESTAMP DEFAULT TO_DATE('31/12/2999', 'dd/mm/yyyy')
);

ALTER TABLE coopcrea.analisis_reglas_requisitos ADD CONSTRAINT pk_analisis_reglas_requisitos PRIMARY KEY ( codigo_requisito, fhasta );
ALTER TABLE coopcrea.analisis_reglas_requisitos ADD CONSTRAINT fk_analisis_reglas_requisitos_id FOREIGN KEY ( codigo_requisito )REFERENCES coopcrea.analisis_reglas_requisitos_id ( codigo_requisito );

---Tabla3. Se crea tabla hija de coopcrea.analisis_reglas_requisitos, para almacenar las condiciones que tiene el REQUISITO
CREATE TABLE coopcrea.analisis_reglas_requisitos_condiciones (
    codigo_condicion NUMBER NOT NULL,
    codigo_requisito NUMBER NOT NULL,
    codigo_producto  NUMBER NOT NULL,
    codigo_empresa   NUMBER DEFAULT 1 NOT NULL,
    numero_registro  NUMBER NOT NULL,
    fdesde           TIMESTAMP DEFAULT systimestamp,
    condicional      VARCHAR2(20),
    observaciones    VARCHAR2(200),
    fhasta           TIMESTAMP DEFAULT TO_DATE('31/12/2999', 'dd/mm/yyyy'),
    descripcion      VARCHAR2(3000)
);

--Constraints
ALTER TABLE coopcrea.analisis_reglas_requisitos_condiciones ADD CONSTRAINT pk_condiciones_requisitos PRIMARY KEY ( codigo_condicion, codigo_requisito, codigo_producto, fhasta );
ALTER TABLE coopcrea.analisis_reglas_requisitos_condiciones ADD CONSTRAINT fk_requisitos_id_condiciones FOREIGN KEY ( codigo_requisito )REFERENCES coopcrea.analisis_reglas_requisitos_id ( codigo_requisito );
ALTER TABLE coopcrea.analisis_reglas_requisitos_condiciones ADD CONSTRAINT fk_productos_condiciones FOREIGN KEY ( codigo_empresa, codigo_producto )REFERENCES coopcrea.analisis_reglas_productos ( codigo_empresa, codigo_producto );

--Comentarios
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.codigo_condicion IS 'Id secuencial de la condicion';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.codigo_requisito IS 'Codigo de requisito que aplica las n condiciones';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.codigo_producto IS 'Codigo del producto';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.numero_registro IS 'Indica el numero de registros que tiene las condiciones por regla a validar al socio';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.fdesde IS 'Fecha y hora del registro de la condicion';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.condicional IS 'Id secuencial de la condicion';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.observaciones IS 'Las observaciones cuando se caduca una condicion';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.fhasta IS 'Fecha de vigencia de la condicion';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_condiciones.descripcion IS 'Breve decripcion de la condicion que se parametriza';

---Tabla 4. Parametrizacion de Requisitos por producto
CREATE TABLE coopcrea.analisis_reglas_requisitos_productos (
    orden            NUMBER NOT NULL,
    codigo_empresa   NUMBER NOT NULL,
    codigo_producto  NUMBER NOT NULL,
    codigo_requisito NUMBER NOT NULL,
    paso             NUMBER DEFAULT 1 NOT NULL,
    es_socio         VARCHAR2(1),
    no_socio         VARCHAR2(1),
    estado           VARCHAR2(1) DEFAULT 'A'
);

--Constraints
ALTER TABLE coopcrea.analisis_reglas_requisitos_productos ADD CONSTRAINT pk_analisis_reglas_requisitos_productos PRIMARY KEY ( codigo_empresa, codigo_producto, codigo_requisito, paso );
ALTER TABLE coopcrea.analisis_reglas_requisitos_productos ADD CONSTRAINT fk_analisis_reglas_productos FOREIGN KEY ( codigo_empresa, codigo_producto ) REFERENCES coopcrea.analisis_reglas_productos ( codigo_empresa, codigo_producto );
ALTER TABLE coopcrea.analisis_reglas_requisitos_productos ADD CONSTRAINT fk_requisitos_id_req_prod FOREIGN KEY ( codigo_requisito) REFERENCES coopcrea.analisis_reglas_requisitos_id ( codigo_requisito );
ALTER TABLE coopcrea.analisis_reglas_requisitos_productos ADD CONSTRAINT ck_estado_reglas_req_prod CHECK (estado IN ( 'A', 'I'));
ALTER TABLE coopcrea.analisis_reglas_requisitos_productos ADD CONSTRAINT ck_essocio_reglas_req_prod CHECK (es_socio IN ( 'S', 'N'));

---Comentarios
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_productos.es_socio IS 'Indica el paso en el cual es validado el requisito 1 - 2 - 3 - etc';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_productos.es_socio IS 'Campo que indica si la regla parametrizada aplica a un socio. S=Si, N=No';
COMMENT ON COLUMN coopcrea.analisis_reglas_requisitos_productos.no_socio IS 'Campo que indica si la regla parametrizada aplica a un no socio. S=Si, N=No';

/*--------------------------------------------------------------------------------------------------------------------------
                SE CREA TABLA TC_MODELO_AUDITORIA_REGLAS: PARA LLEVAR EL CONTROL DE LAS REGLAS EN SOLICITUD DE TC
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE coopcrea.seq_analisis_auditoria_reglas_modelo INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE coopcrea.analisis_auditoria_reglas_modelo (
    codigo_auditoria_reglas NUMBER DEFAULT coopcrea.seq_analisis_auditoria_reglas_modelo.nextval NOT NULL,
    codigo_socio            NUMBER(13) DEFAULT 0 NOT NULL,
    identificacion_socio    VARCHAR2(20) DEFAULT null,
    codigo_referencia       VARCHAR2(25) DEFAULT null,
    codigo_empresa          NUMBER(4),
    codigo_producto         NUMBER(4),
    fecha_hora              DATE,
    codigo_requisito        NUMBER(3), --FK ANALISIS_REGLAS_REQUISITO
    parametros              VARCHAR2(1000), ---PARAMETROS PARA VALIDAR REGLA O REQUISITO
    descripcion_regla       VARCHAR2(1000), ---
    cumple_regla            VARCHAR2(1),
    respuesta_regla         VARCHAR2(3000),
    codigo_canal            NUMBER(1) NOT NULL
);

----Comentarios coopcrea.analisis_auditoria_reglas_modelo
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_auditoria_reglas IS 'Id secuencial del registro de auditoria';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_socio IS 'Codigo del Socio que aplica o solicita un producto';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.identificacion_socio IS 'Numero de identificacion del Socio o persona que aplica o solicita un producto';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_referencia IS 'Codigo de referencia desde canales ejecutados';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_empresa IS 'Codigo de la empresa';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_producto IS 'Codigo del producto que solicita el socio. Se relacion con coopcrea.analisis_reglas_productos';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.fecha_hora IS 'Fecha y hora de registro de la auditoria';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_requisito IS 'Codigo del requisito que se revisa para el producto seleccionado';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.parametros IS 'Parametros que necesita la regla para devolver un resultado';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.descripcion_regla IS 'Descripcion de la regla';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.cumple_regla IS 'Si la regla cumple el socio. S=Si, N=No';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.respuesta_regla IS 'Resolucion de la regla';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_canal IS 'Canal desde el cual se ejecuta 1 MOVIL 2 ATM 3 WEB 4 VENTANILLA';

--------CONSTRAINTS
---PK TABLA coopcrea.analisis_auditoria_reglas_modelo
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT pk_analisis_modelo_audi_regla PRIMARY KEY ( codigo_auditoria_reglas );

---FK TABLA COOPCREA.SOCIOS, no se agrega fk porque puede ser socio o no al aplicar a un producto
--ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT fk_analisis_modelo_audi_regla_socios FOREIGN KEY (codigo_socio, codigo_empresa) REFERENCES coopcrea.socios (codigo_socio, codigo_empresa);

---FK TABLA COOPCREA.ANALISIS_REGLAS_PRODUCTOS
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT fk_analisis_productos_audi_reglas_modelo FOREIGN KEY ( codigo_empresa, codigo_producto ) REFERENCES analisis_reglas_productos ( codigo_empresa, codigo_producto );

---FK TABLA COOPCREA.ANALISIS_REGLAS_REQUISITOS_ID
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT fk_requisitos_id_audi_reglas_modelo FOREIGN KEY ( codigo_requisito) REFERENCES coopcrea.analisis_reglas_requisitos_id ( codigo_requisito );

---Constraint Cumple regla
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT ck_cumple_regla_negocio CHECK ( cumple_regla IN ( 'S', 'N' ) );

---FK TABLA COOPCREA.CONF_CANAL
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT fk_canal_audi_reglas_modelo FOREIGN KEY ( codigo_canal) REFERENCES coopcrea.conf_canal ( codigo_canal );

COMMIT;
prompt Done. 
spool off


/*
Tipos de tarjetas Visa.
    Visa Classic. V_CC
    Visa Gold.  V_GD
    Visa Platinum. V_PM
    Visa Signature. V_SE
    Visa Infinite. V_IE

Tipos de tarjetas Mastercard
    Mastercard Estándar. M_SR
    Mastercard Gold. M_GD
    Mastercard Platinum. M_PM
    Mastercard Black. M_BK


TIPO DE TARJETA QUE SOLICITA. MASTERCARD: M_SR=Mastercard Estándar, M_GD=Mastercard Gold, M_PM=Mastercard Platinum, M_BK=Mastercard Black. VISA: V_CC=Visa Classic, V_GD=Visa Gold, V_PM=Visa Platinum, V_SE=Visa Signature, V_IE=Visa Infinite. 

----Ejemplo para insertar datos en: coopcrea.tc_modelo_auditoria_reglas

INSERT INTO coopcrea.tc_modelo_auditoria_reglas (
    codigo_socio,
    codigo_empresa,
    codigo_producto,
    tipo_tarjeta,
    fecha_hora,
    idconsulta_equifax,
    codigo_consulta_analisis,
    numero_solicitud,
    tipo_regla,
    codigo_regla,
    descripcion_regla,
    parametros,
    cumple_regla,
    respuesta_regla,
    error_regla
) VALUES (
    264043,--pn_codigo_socio,
    1,--pn_codigo_empresa,
    101, --coopcrea.conf_productos
    'M_SR',--pv_tipo_tarjta,
    sysdate,
    NULL,--pn_idconsulta_eq360,
    NULL,--pn_codigo_consulta_analisis,
    NULL,--pv_numero_solicitud,
    'EDAD',--pv_tipo_regla,
    1,--pn_codigo_regla,
    'VALIDA EDAD DEL SOCIO',--pv_descripcion_regla,
    'CODIGO_SOCIO = 264043',--pv_parametros,
    'S',--pv_cumple_regla,
    'Socio cumple con el rango de edada para solicitar la TC',--pv_respuesta_regla,
    'APROBADO'--pv_error_regla
);
*/