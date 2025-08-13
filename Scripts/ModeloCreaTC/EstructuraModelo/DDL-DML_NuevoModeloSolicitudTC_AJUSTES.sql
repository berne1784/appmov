-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 02-OCTUBRE-2023
-- Descripcion: Ajustes Modelo para solicitud de TC
------------------------------------------------

spool DDL_DML_NuevoModeloSolicitudTC_AJUSTES.log


/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZACION TABLA: COOPCREA.TC_SOLICITUD_TC
*--------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE coopcrea.tc_solicitud_tc ADD tipo_solicitud VARCHAR2(1) DEFAULT 'V' NOT NULL;
COMMENT ON COLUMN coopcrea.tc_solicitud_tc.tipo_solicitud IS 'Indica si la solicitud fue realizado a traves del M=Modelo o V=Ventanilla';
ALTER TABLE coopcrea.tc_solicitud_tc ADD CONSTRAINT ck_tipo_solicitud_tc CHECK ( tipo_solicitud IN ( 'M', 'V' ) );

/*--------------------------------------------------------------------------------------------------------------------------
                                   DROP TABLAS POR ACTUALIZACION DE CAMPOS
*--------------------------------------------------------------------------------------------------------------------------*/
DROP TABLE coopcrea.tc_resultado_modelo;
DROP TABLE coopcrea.tc_tramas_in_out_modelo;

/*--------------------------------------------------------------------------------------------------------------------------
                                   TABLA ID CONSULTA MODELO TC
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.tc_consulta_modelo_id (
    id_consulta NUMBER NOT NULL
);
ALTER TABLE coopcrea.tc_consulta_modelo_id ADD CONSTRAINT pk_consulta_modelo_id PRIMARY KEY ( id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                   TABLA PARA GUARDAR RESULTADO DEL MODELO DE TC
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.tc_resultado_modelo (
    id_resultado             NUMBER NOT NULL,
    codigo_socio             NUMBER NOT NULL,
    codigo_empresa           NUMBER DEFAULT 1 NOT NULL,
    id_consulta              NUMBER NOT NULL,
    codigo_equifax           NUMBER,
    cupo_asignado            NUMBER NOT NULL,
    score                    NUMBER,
    fecha_registro           DATE DEFAULT sysdate NOT NULL,
    codigo_usuario           NUMBER(5) NOT NULL,
    veredicto                NUMBER(1) NOT NULL,
    codigo_canal             NUMBER(1) NOT NULL,
    rating_code              NUMBER(1) DEFAULT - 1 NOT NULL,
    codigo_terminal          VARCHAR2(120) NOT NULL,
    veredicto_reglas_negocio NUMBER(1) DEFAULT 0 NOT NULL
);

--------COMENTARIOS
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.id_resultado IS 'Identificador del resultado';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.codigo_socio IS 'Codigo del socio';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.codigo_empresa IS 'Codigo de empresa';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.id_consulta IS 'FK con la tabla tc_consulta_modelo_id. Identificador de consulta al Modelo';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.codigo_equifax IS 'Codigo de consulta equifax 360';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.cupo_asignado IS 'Valor del cupo asignado por el modelo';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.score IS 'Score asignado por el modelo';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.veredicto IS 'Indica si el resultado cumple con las parametrizaciones del negocio. Es decir cumple con el cupo y score. 1= Si cumple. 0=No cumple';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.rating_code IS 'Asignado por el modelo. -1: NO DEFINIDO, 0: RECHAZADO, 1: ANALISTA, 2: A, 3: AA, 4: AAA. 5: ANALISTA SIN INFORMACION';
COMMENT ON COLUMN coopcrea.tc_resultado_modelo.veredicto_reglas_negocio IS 'Resultado del analisis de las reglas de negocio. 1= Si cumple. 0=No cumple';

--------CONSTRAINTS
---PK TABLA coopcrea.tc_resultado_modelo
ALTER TABLE coopcrea.tc_resultado_modelo ADD CONSTRAINT pk_resultado_modelo PRIMARY KEY ( id_resultado, codigo_empresa );
ALTER TABLE coopcrea.tc_resultado_modelo ADD CONSTRAINT ck_resultado_modelo_veredicto CHECK (veredicto IN ( 1, 0));
ALTER TABLE coopcrea.tc_resultado_modelo ADD CONSTRAINT fk_consulta_modelo_id_resultado_modelo FOREIGN KEY ( id_consulta ) REFERENCES coopcrea.tc_consulta_modelo_id ( id_consulta );
ALTER TABLE coopcrea.tc_resultado_modelo ADD CONSTRAINT fk_conf_canal_consulta_modelo_id FOREIGN KEY ( codigo_canal) REFERENCES coopcrea.conf_canal ( codigo_canal );
ALTER TABLE coopcrea.tc_resultado_modelo ADD CONSTRAINT ck_resultado_modelo_rating CHECK ( rating_code IN ( -1, 0, 1, 2, 3, 4, 5) );
ALTER TABLE coopcrea.tc_resultado_modelo ADD CONSTRAINT ck_resultado_modelo_veredicto_reglas_negocio CHECK (veredicto_reglas_negocio IN ( 1, 0));

/*--------------------------------------------------------------------------------------------------------------------------
                                TABLA PARA GUARDAR LAS TRAMAS DE ENTRADA Y SALIDA DEL MODELO
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.tc_tramas_in_out_modelo (
    id_trama       NUMBER NOT NULL,
    codigo_socio   NUMBER NOT NULL,
    id_consulta    NUMBER NOT NULL,
    modulo         VARCHAR2(1) NOT NULL,
    trama_request  CLOB NOT NULL,
    trama_response CLOB NOT NULL,
    fecha_sistema  DATE DEFAULT sysdate NOT NULL,
    codigo_usuario NUMBER(5) NOT NULL,
    codigo_canal   NUMBER(1) NOT NULL
);

--------COMENTARIOS
COMMENT ON COLUMN coopcrea.tc_tramas_in_out_modelo.modulo IS 'S=Score, M=Monto asignado por el Modelo de TC';
COMMENT ON COLUMN coopcrea.tc_tramas_in_out_modelo.id_consulta IS 'FK con la tabla tc_consulta_modelo_id. Identificador de consulta al Modelo';

--------CONSTRAINTS
ALTER TABLE coopcrea.tc_tramas_in_out_modelo ADD CONSTRAINT pk_tc_tramas_in_out_modelo PRIMARY KEY ( id_trama, modulo );
ALTER TABLE coopcrea.tc_tramas_in_out_modelo ADD CONSTRAINT ck_tc_tramas_in_out_modelo CHECK ( modulo IN ( 'S', 'M' ) );
ALTER TABLE coopcrea.tc_tramas_in_out_modelo ADD CONSTRAINT fk_conf_canal_tc_tramas_in_out_modelo FOREIGN KEY ( codigo_canal) REFERENCES coopcrea.conf_canal ( codigo_canal );
ALTER TABLE coopcrea.tc_tramas_in_out_modelo ADD CONSTRAINT fk_consulta_modelo_id_tramas_in_out_modelo FOREIGN KEY ( id_consulta ) REFERENCES coopcrea.tc_consulta_modelo_id ( id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZACION TABLA: COOPCREA.TC_SOLICITUD_TC
*--------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE coopcrea.tc_solicitud_tc ADD tipo_solicitud VARCHAR2(1) DEFAULT 'V' NOT NULL;
COMMENT ON COLUMN coopcrea.tc_solicitud_tc.tipo_solicitud IS 'Indica si la solicitud fue realizado a traves del M=Modelo o V=Ventanilla';
ALTER TABLE coopcrea.tc_solicitud_tc ADD CONSTRAINT ck_tipo_solicitud_tc CHECK ( tipo_solicitud IN ( 'M', 'V' ) );
--ALTER TABLE coopcrea.tc_solicitud_tc ADD excepcion NUMBER(1) DEFAULT 0 NOT NULL;
--COMMENT ON COLUMN coopcrea.tc_solicitud_tc.excepcion IS 'Indica si la solicitud tiene excepcion. 1=Si, 0=No';

/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZACION TABLA: COOPCREA.TC_DIRECCIONES_ENTREGA_TAR
*--------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE coopcrea.tc_direcciones_entrega_tar MODIFY mcli_sector VARCHAR2(200);

/*--------------------------------------------------------------------------------------------------------------------------
                        ACTUALIZACION TABLA: COOPCREA.ANALISIS_AUDITORIA_REGLAS_MODELO. EJECUTAR POR PASOS
*--------------------------------------------------------------------------------------------------------------------------*/
/******PASO 1****/
--Respaldo de la tabla
CREATE TABLE coopcrea.analisis_auditoria_reglas_modelo_backup
    AS
        SELECT
            *
        FROM
            coopcrea.analisis_auditoria_reglas_modelo rn
        WHERE
            codigo_producto <> 105;

/******PASO 2****/
---Drop tabla y secuencia
drop sequence coopcrea.seq_analisis_auditoria_reglas_modelo;
drop table coopcrea.analisis_auditoria_reglas_modelo;

----Se vuelve a crear Secuencia y Tabla
CREATE SEQUENCE coopcrea.seq_analisis_auditoria_reglas_modelo INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE coopcrea.analisis_auditoria_reglas_modelo (
    codigo_auditoria_reglas NUMBER DEFAULT coopcrea.seq_analisis_auditoria_reglas_modelo.nextval NOT NULL,
    codigo_socio            NUMBER(13) DEFAULT 0 NOT NULL,
    id_consulta             NUMBER NOT NULL,
    identificacion_socio    VARCHAR2(20) DEFAULT NULL,
    codigo_referencia       VARCHAR2(25) DEFAULT NULL,
    codigo_empresa          NUMBER(4),
    codigo_producto         NUMBER(4),
    fecha_hora              DATE,
    codigo_requisito        NUMBER(3), --FK ANALISIS_REGLAS_REQUISITO
    parametros              VARCHAR2(1000), ---PARAMETROS PARA VALIDAR REGLA O REQUISITO
    descripcion_regla       VARCHAR2(1000), ---
    cumple_regla            VARCHAR2(1),
    respuesta_regla         CLOB,
    codigo_canal            NUMBER(1) NOT NULL
);

----Comentarios coopcrea.analisis_auditoria_reglas_modelo
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_auditoria_reglas IS 'Id secuencial del registro de auditoria';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.codigo_socio IS 'Codigo del Socio que aplica o solicita un producto';
COMMENT ON COLUMN coopcrea.analisis_auditoria_reglas_modelo.id_consulta IS 'FK con la tabla tc_consulta_modelo_id. Identificador de consulta al Modelo';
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
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT fk_conf_canal_audi_reglas_modelo FOREIGN KEY ( codigo_canal) REFERENCES coopcrea.conf_canal ( codigo_canal );

---FK TABLA COOPCREA.TC_CONSULTA_MODELO_ID
ALTER TABLE coopcrea.analisis_auditoria_reglas_modelo ADD CONSTRAINT fk_consulta_modelo_id_audi_reglas_modelo FOREIGN KEY ( id_consulta ) REFERENCES coopcrea.tc_consulta_modelo_id ( id_consulta );

/******PASO 3****/
---Insert respaldo a la Tabla Actualizada(PROCESO MANUAL)
INSERT INTO coopcrea.tc_consulta_modelo_id ( id_consulta ) VALUES ( ( SELECT nvl(MAX(id_consulta), 0) + 1 id FROM coopcrea.tc_consulta_modelo_id ) );
COMMIT;

--Obtengo el id consulta
SELECT MAX(id_consulta) id_consulta from coopcrea.tc_consulta_modelo_id;

/******PASO 4****/
--Insert Select
insert into coopcrea.analisis_auditoria_reglas_modelo (codigo_socio, id_consulta, identificacion_socio, codigo_referencia, codigo_empresa, codigo_producto, fecha_hora, codigo_requisito, parametros, descripcion_regla, cumple_regla, respuesta_regla, codigo_canal)
select 
codigo_socio, AQUI_ID_CONSULTA_GENERADO, identificacion_socio, codigo_referencia, codigo_empresa, codigo_producto, fecha_hora, codigo_requisito, parametros, descripcion_regla, cumple_regla, to_clob(respuesta_regla), codigo_canal
from coopcrea.analisis_auditoria_reglas_modelo_backup;

/******PASO 5****/
---Verifico los datos
select * from coopcrea.ANALISIS_AUDITORIA_REGLAS_MODELO rn WHERE CODIGO_PRODUCTO <> 105;

/*--------------------------------------------------------------------------------------------------------------------------
                                   NUEVA TABLA PARA GUARDAR REQUISITOS (PASO 1) QUE NO CUMPLE EL SOCIO
*--------------------------------------------------------------------------------------------------------------------------*/
----Se crea  secuencia
CREATE SEQUENCE coopcrea.seq_tc_nocumple_requisitos  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE coopcrea.tc_nocumple_requisitos (
    codigo         NUMBER DEFAULT coopcrea.seq_tc_nocumple_requisitos.nextval NOT NULL,
    fecha          TIMESTAMP DEFAULT systimestamp NOT NULL,
    id_consulta    NUMBER NOT NULL,
    codigo_socio   NUMBER NOT NULL,
    codigo_empresa NUMBER NOT NULL,
    observacion    VARCHAR2(300),
    codigo_canal   NUMBER NOT NULL
);

----Comentarios coopcrea.tc_nocumple_requisitos
COMMENT ON COLUMN coopcrea.tc_nocumple_requisitos.observacion IS 'Detalle del porque el socio no aplica a la Tarjeta de Crédito';
COMMENT ON COLUMN coopcrea.tc_nocumple_requisitos.id_consulta IS 'FK con la tabla tc_consulta_modelo_id. Identificador de consulta al Modelo';

----CONSTRAINTS
---PK
ALTER TABLE coopcrea.tc_nocumple_requisitos ADD CONSTRAINT pk_tc_nocumple_requisitos PRIMARY KEY ( codigo );

---FK TABLA COOPCREA.CONF_CANAL
ALTER TABLE coopcrea.tc_nocumple_requisitos ADD CONSTRAINT fk_conf_canal_nocumple_requisitos FOREIGN KEY ( codigo_canal) REFERENCES coopcrea.conf_canal ( codigo_canal );

---FK TABLA COOPCREA.TC_CONSULTA_MODELO_ID
ALTER TABLE coopcrea.tc_nocumple_requisitos ADD CONSTRAINT fk_consulta_modelo_id_nocumple_requisitos FOREIGN KEY ( id_consulta ) REFERENCES coopcrea.tc_consulta_modelo_id ( id_consulta );

---FK TABLA COOPCREA.SOCIOS
ALTER TABLE coopcrea.tc_nocumple_requisitos ADD CONSTRAINT fk_socios_nocumple_requisitos FOREIGN KEY ( codigo_socio, codigo_empresa ) REFERENCES coopcrea.socios ( codigo_socio, codigo_empresa );

/*--------------------------------------------------------------------------------------------------------------------------
                                   ACTUALIZACION NOMBRES REQUISITOS
*--------------------------------------------------------------------------------------------------------------------------*/
update coopcrea.analisis_reglas_requisitos set descripcion = 'Puntaje de buró Equifax' where codigo_requisito = 5;
update coopcrea.analisis_reglas_requisitos set descripcion = 'Nacionalidad Ecuatoriana' where codigo_requisito = 13;
update coopcrea.analisis_reglas_requisitos set descripcion = 'Cartera Castigada y/o Valores Vencidos' where codigo_requisito = 18;

--Actualizacion Condiciones
UPDATE coopcrea.analisis_reglas_requisitos_condiciones SET condicional = '75' WHERE codigo_producto = 105 AND codigo_requisito = 2 AND numero_registro = 2;
UPDATE coopcrea.analisis_reglas_requisitos_condiciones SET condicional = '900' WHERE codigo_producto = 105 AND codigo_requisito = 5 AND numero_registro = 1;

/*--------------------------------------------------------------------------------------------------------------------------
                                   ACTUALIZACION MENSAJES
*--------------------------------------------------------------------------------------------------------------------------*/
UPDATE coopcrea.conf_parametrizaciones_sistema
SET
    vtexto = 'Estimado(a) Socio(a), su solicitud no puede ser procesada, para más información acerquese a nuestras oficinas.'
WHERE
        id_parametro_sistema = 'MSGTC_NO_CUMPLE_REGLAS_NEGOCIO'
    AND fhasta > sysdate;
    
/*--------------------------------------------------------------------------------------------------------------------------
                                       ACTUALIZACION DE CABECERA CONSULTAS EQUIFAX
*--------------------------------------------------------------------------------------------------------------------------*/
UPDATE DATACRED.DATAMODEL_CAB_CONSULTA SET CCON_CODIGOEMPRESA = 1, CCON_ESSOCIO = 1;
    
/*--------------------------------------------------------------------------------------------------------------------------
    INSERT NUEVOS ID REQUISITOS MODELOS CREA copcrea.analisis_reglas_requisitos_id y coopcrea.analisis_reglas_requisitos
*--------------------------------------------------------------------------------------------------------------------------*/
----AJUSTES REGLAS NEGOCIO: MODELO TC (02/10/2023)
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (49); --Persona natural
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (50); --Fondos en cuenta de certificados
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (51); --Flujo de caja
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (52); --Afiliado al IESS
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (53); --Socio fallecido
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (54); --Documento de apertura, cédula
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (55); --Score Interno Modelo
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (56); --Créditos en mora (Socios y Conyuges)
INSERT INTO coopcrea.analisis_reglas_requisitos_id (CODIGO_REQUISITO) VALUES (57); --OFAC, Listas restrictivas

----AJUSTES REGLAS NEGOCIO: MODELO TC (02/10/2023)
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (49, 'Persona natural', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (50, 'Certificados de aportación', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (51, 'Flujo de caja', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (52, 'Afiliado al IESS', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (53, 'Socio fallecido', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (54, 'Documento de apertura, cédula', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (55, 'Calificación por modelo', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (56, 'Créditos en mora', NULL); 
INSERT INTO coopcrea.analisis_reglas_requisitos (CODIGO_REQUISITO, DESCRIPCION, OBSERVACIONES) VALUES (57, 'Listas restrictivas', NULL); 

/*--------------------------------------------------------------------------------------------------------------------------
                                CONGIGURACIÓN DE REQUISITOS POR PRODUCTO (AJUSTES)
*--------------------------------------------------------------------------------------------------------------------------*/
---Elimino reglas negocio, Modelo TC por ajustes pedido por Servicios Electronicos
DELETE FROM coopcrea.analisis_reglas_requisitos_productos WHERE codigo_producto = 105;

---Paso 1: REQUISITOS SOLICITUD TC
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (1, 1, 105, 49, 1, 'S', 'N'); --Persona natural
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (2, 1, 105, 54, 1, 'S', 'N'); --Documento de apertura, cédula
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (3, 1, 105, 13, 1, 'S', 'N'); --Socio extranjero(Solo EC)
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (4, 1, 105, 2, 1, 'S', 'N'); --Edad del socio
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (5, 1, 105, 53, 1, 'S', 'N'); --Socio fallecido
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (6, 1, 105, 50, 1, 'S', 'N'); --Fondos en cuenta de certificados
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (7, 1, 105, 51, 1, 'S', 'N'); --Flujo de caja
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (8, 1, 105, 7, 1, 'S', 'N'); --Patrimonio
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO, ESTADO) VALUES (9, 1, 105, 52, 1, 'S', 'N', 'I'); --Afiliado al IESS
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (10, 1, 105, 6, 1, 'S', 'N'); --Socios vinculados

---Paso 2: POLITICAS PARA SOLICITAR UNA TC
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (1, 1, 105, 5, 2, 'S', 'N');--Buro equifax
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (2, 1, 105, 55, 2, 'S', 'N');--Buro interno
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (3, 1, 105, 56, 2, 'S', 'N');--Créditos en mora (Socios y Conyuges)
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (4, 1, 105, 44, 2, 'S', 'N');--Capacidad de pago
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (5, 1, 105, 57, 2, 'S', 'N');--Listas restrictivas
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (6, 1, 105, 28, 2, 'S', 'N');--Monto maximo en cupos de TC
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (7, 1, 105, 1, 2, 'S', 'N');--Historial Crediticio
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (8, 1, 105, 18, 2, 'S', 'N'); --Cartera castigada y demanda judicial
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (9, 1, 105, 40, 2, 'S', 'N');--Numero de tarjetas en uso
INSERT INTO coopcrea.analisis_reglas_requisitos_productos (ORDEN, CODIGO_EMPRESA, CODIGO_PRODUCTO, CODIGO_REQUISITO, PASO, ES_SOCIO, NO_SOCIO) VALUES (10, 1, 105, 20, 2, 'S', 'N'); --Cumulo cupo TC en sociedad conyugal

/*--------------------------------------------------------------------------------------------------------------------------
                        REGISTRO DE CONDICIONES PARA EL MODELO DE TC POR REQUISITO
*--------------------------------------------------------------------------------------------------------------------------*/
----AJUSTES REGLAS NEGOCIO: MODELO TC (02/10/2023) NUEVAS CONDICIONES
--**CONDICION PARA SALDOS CTA CERTIFICADOS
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
    50,
    105,
    1,
    systimestamp,
    '10',
    NULL,
    'Monto minimo que debe tener el socio en su cuenta de certificados'
);

--**CONDICION PARA CAPACIDAD DE PAGO: RCI.max = 0.8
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
    44,
    105,
    1,
    systimestamp,
    '0.8',
    NULL,
    'Valor maximo del RCI.max. Para calcular la capacidad de pago'
);

/*--------------------------------------------------------------------------------------------------------------------------
                             PARAMETRIZACION DE REPORTES
*--------------------------------------------------------------------------------------------------------------------------*/
/* SE PARAMETRIZA REPORTE DE TARJETAS RECHAZADAS POR EL MODELO */
INSERT INTO COOPCREA.CONF_CONSULTAS_REPORTEADOR (NOMBRE_REPORTE, CONSULTA_SQL, TITULO_REPORTE, CODIGO_GRUPO, ORDEN)
VALUES('REPORTE DE TARJETAS RECHAZADAS POR EL MODELO', 
'SELECT
    *
FROM
    (
        SELECT
            rm.fecha_registro                             fecha_consulta,
            s.mcli_numero_id                              identificacion,
            s.codigo_socio,
            coopcrea.f_nombre_socio(s.codigo_socio)       nombres,
            coopcrea.f_nombre_sucursal(s.codigo_sucursal) agencia,
            rm.cupo_asignado                              monto_preaprobado,
            (
                SELECT
                    LISTAGG(substr(q.respuesta_regla, 1, 3000), CHR(10)) WITHIN GROUP(
                    ORDER BY
                        q.respuesta_regla
                    )
                FROM
                    coopcrea.analisis_auditoria_reglas_modelo q
                WHERE
                        q.codigo_socio = s.codigo_socio
                    AND q.codigo_empresa = s.codigo_empresa
                    AND q.cumple_regla = 'N'
            )                                             observacion,
            s.email                                       correo_electronico,
            decode(rm.rating_code, 0, 'RECHAZADO', 1, 'ANALISTA',
                   2, 'A', 3, 'AA', 4,
                   'AAA')                                 segmentacion_modelo,
            --rm.score                                      score_modelo,
            sc.numero                                     celular,
            c.descripcion_canal                           AS canal
        FROM
                 coopcrea.socios s
            INNER JOIN coopcrea.socios_numeros_cel  sc ON sc.codigo_socio = s.codigo_socio
                                                         AND sc.codigo_empresa = s.codigo_empresa
                                                         AND sc.num_reg = 1
            LEFT JOIN coopcrea.tc_resultado_modelo rm ON rm.codigo_socio = s.codigo_socio
                                                         AND rm.codigo_empresa = s.codigo_empresa
            INNER JOIN coopcrea.conf_canal          c ON c.codigo_canal = rm.codigo_canal
        WHERE
            s.codigo_socio IN (
                SELECT
                    codigo_socio
                FROM
                    coopcrea.analisis_auditoria_reglas_modelo b
                WHERE
                        b.codigo_socio = s.codigo_socio
                    AND b.codigo_empresa = s.codigo_empresa
                    AND b.codigo_producto = 105
                    AND b.cumple_regla = 'N'
            )
            AND rm.id_consulta = (
                SELECT
                    MAX(id_consulta)
                FROM
                    coopcrea.analisis_auditoria_reglas_modelo b
                WHERE
                        b.codigo_socio = rm.codigo_socio
                    AND b.codigo_empresa = rm.codigo_empresa
            )
            --AND c.codigo_canal = 4
    ) a
WHERE
        trunc(a.fecha_consulta) >= &fecha_ini&
    AND trunc(a.fecha_consulta) <= &fecha_fin&
ORDER BY
    a.nombres'
, 'REPORTE DE TARJETAS RECHAZADAS POR EL MODELO','972', 12);

/* SE PARAMETRIZA REPORTE DE TARJETAS PREAPROBADAS POR EL MODELO Y NO ACEPTADAS POR EL SOCIO */
INSERT INTO COOPCREA.CONF_CONSULTAS_REPORTEADOR (NOMBRE_REPORTE, CONSULTA_SQL, TITULO_REPORTE, CODIGO_GRUPO, ORDEN)
VALUES('REPORTE DE TARJETAS PREAPROBADAS POR EL MODELO Y NO ACEPTADAS POR EL SOCIO', 
'SELECT
    *
FROM
    (
        SELECT
            am.tprem_fecha_modelo                         fecha_carga_modelo,
            am.tprem_fecha_estado                         fecha_gestion,
            decode(am.tprem_estado_solicitud, 'T', 'APROBADO', 'N', 'SOCIO NO ACEPTA',
                   'S', 'SOCIO ACEPTA')                   estado,
            s.mcli_numero_id                              identificacion,
            s.codigo_socio,
            coopcrea.f_nombre_socio(s.codigo_socio)       nombres,
            coopcrea.f_nombre_sucursal(s.codigo_sucursal) agencia,
            rm.cupo_asignado                              monto_preaprobado,
            (
                SELECT
                    tsolm_observacion
                FROM
                    coopcrea.tc_solicitud_modelo
                WHERE
                        tsolm_codigo_socio = s.codigo_socio
                    AND tsolm_estado = 'N'
            )                                             observacion,
            s.email                                       correo_electronico,
            am.tprem_celular_socio                        celular,
            decode(rm.rating_code, 2, 'A', 3, 'AA',
                   4, 'AAA')                              segmentacion_modelo,
            --rm.score                                      score_modelo,
            c.descripcion_canal                           canal
        FROM
                 coopcrea.socios s
            INNER JOIN coopcrea.tc_resultado_modelo    rm ON rm.codigo_socio = s.codigo_socio
                                                          AND rm.codigo_empresa = s.codigo_empresa
            INNER JOIN coopcrea.tc_preaprobadas_modelo am ON am.tprem_codigo_socio = s.codigo_socio
                                                             AND am.tprem_codigo_empresa = s.codigo_empresa
            INNER JOIN coopcrea.conf_canal             c ON c.codigo_canal = rm.codigo_canal
        WHERE
            rm.rating_code IN ( 0, 1, 2, 3, 4 )
    ) a
WHERE
    trunc(a.fecha_gestion) BETWEEN &fecha_ini&  AND &fecha_fin&
ORDER BY
    a.nombres'
, 'REPORTE DE TARJETAS PREAPROBADAS POR EL MODELO Y NO ACEPTADAS POR EL SOCIO','972', 13);

/* SE PARAMETRIZA REPORTE DE SOCIOS QUE NO CUMPLEN CON REQUISITOS Y NO CONSULTA EL MODELO */
INSERT INTO COOPCREA.CONF_CONSULTAS_REPORTEADOR (NOMBRE_REPORTE, CONSULTA_SQL, TITULO_REPORTE, CODIGO_GRUPO, ORDEN)
VALUES('REPORTE SOCIOS QUE NO CUMPLEN REQUISITOS DEL MODELO', 
'SELECT
    *
FROM
    (
        SELECT
            nr.fecha,
            s.codigo_socio,
            s.mcli_numero_id                              identificacion,
            coopcrea.f_nombre_socio(s.codigo_socio)       nombres,
            coopcrea.f_nombre_sucursal(s.codigo_sucursal) agencia,
            (
                SELECT
                    numero
                FROM
                    coopcrea.socios_numeros_cel
                WHERE
                        codigo_socio = s.codigo_socio
                    AND codigo_empresa = s.codigo_empresa
                    AND num_reg = 1
            )                                             celular,
            s.email                                       correo_electronico,
            nr.observacion,
            c.descripcion_canal                           canal
        FROM
                 coopcrea.socios s
            INNER JOIN coopcrea.tc_nocumple_requisitos nr ON nr.codigo_socio = s.codigo_socio
                                                             AND nr.codigo_empresa = s.codigo_empresa
            INNER JOIN coopcrea.conf_canal             c ON c.codigo_canal = nr.codigo_canal
    ) a
WHERE
    trunc(a.fecha) BETWEEN &fecha_ini& AND &fecha_fin&
ORDER BY
    a.nombres'
, 'REPORTE SOCIOS QUE NO CUMPLEN REQUISITOS DEL MODELO','972', 14);

/*--------------------------------------------------------------------------------------------------------------------------
                                       ASIGNACION A REPORTES POR ROLES
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 12, 737);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 13, 737);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 14, 737);

INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 12, 778);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 13, 778);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 14, 778);

INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 12, 979);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 13, 979);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 14, 979);

INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 12, 16);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 13, 16);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 14, 16);

INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 12, 998);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 13, 998);
INSERT INTO coopcrea.conf_permisos_reportes (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES (972, 14, 998);



/*--------------------------------------------------------------------------------------------------------------------------
                             PARAMETRIZACION CONDICION NUMERO DE TARJETAS USADAS: 22/12/2023
*--------------------------------------------------------------------------------------------------------------------------*/
--**CONDICION PARA NUMERO DE TARJETAS EN USUO: TARJETAS=3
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
    40,
    105,
    1,
    systimestamp,
    '3',
    NULL,
    'Numero de tarjetas que el socio tiene usadas'
);



COMMIT;
prompt Done. 
spool off